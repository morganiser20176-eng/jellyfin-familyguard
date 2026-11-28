using Jellyfin.Plugin.FamilyGuard.Api;
using Jellyfin.Plugin.FamilyGuard.Models;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Tasks;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.FamilyGuard.ScheduledTasks;

/// <summary>
/// Periodically classifies newly indexed Jellyfin media for every enabled FamilyGuard profile.
/// Existing libraries are never reconciled by this task; that remains an explicit parent action.
/// </summary>
public sealed class ScanNewMediaTask : IScheduledTask
{
    private readonly ILibraryManager _libraryManager;
    private readonly IUserManager _userManager;
    private readonly ILogger<ScanNewMediaTask> _logger;

    /// <summary>Initializes a new instance of the scheduled scanner.</summary>
    public ScanNewMediaTask(ILibraryManager libraryManager, IUserManager userManager, ILogger<ScanNewMediaTask> logger)
    {
        _libraryManager = libraryManager;
        _userManager = userManager;
        _logger = logger;
    }

    /// <inheritdoc />
    public string Name => "FamilyGuard: scan new child media";

    /// <inheritdoc />
    public string Description => "Checks newly indexed movies and series for every enabled child profile. Safe matches follow each profile's automatic-approval setting; all others remain in the parent review queue.";

    /// <inheritdoc />
    public string Category => "FamilyGuard";

    /// <inheritdoc />
    public string Key => "FamilyGuardScanNewMedia";

    /// <inheritdoc />
    public IEnumerable<TaskTriggerInfo> GetDefaultTriggers() =>
    [
        new TaskTriggerInfo
        {
            Type = TaskTriggerInfoType.IntervalTrigger,
            IntervalTicks = TimeSpan.FromMinutes(10).Ticks
        }
    ];

    /// <inheritdoc />
    public async Task ExecuteAsync(IProgress<double> progress, CancellationToken cancellationToken)
    {
        var profiles = (Plugin.Instance?.Configuration.Profiles ?? [])
            .Where(profile => profile.Rules?.Enabled == true)
            .ToList();
        if (profiles.Count == 0)
        {
            progress.Report(100);
            return;
        }

        var controller = new FamilyGuardController(_libraryManager, _userManager);
        var changed = 0;
        for (var index = 0; index < profiles.Count; index++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var profile = profiles[index];
            var outcome = await controller.ScanRecent(
                new ScanRequest
                {
                    Profile = profile.Name,
                    Apply = true,
                    FullLibrary = false,
                    Automatic = true
                },
                cancellationToken).ConfigureAwait(false);
            changed += outcome.Value?.Updated ?? 0;
            progress.Report((index + 1) * 100d / profiles.Count);
        }

        if (changed > 0)
        {
            _logger.LogInformation("FamilyGuard scheduled scan updated {Changed} media item(s) across {Profiles} child profile(s).", changed, profiles.Count);
        }
    }
}
