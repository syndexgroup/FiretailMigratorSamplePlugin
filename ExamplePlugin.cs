using Firetail.NET.Models;
using Syndex.Firetail.Migrator.Core;
using Syndex.Firetail.Migrator.Core.Enums;
using Syndex.Firetail.Migrator.Core.Interfaces;
using Syndex.Firetail.Migrator.Core.Models;
using Syndex.Firetail.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FiretailMigratorSamplePlugin {
    public class ExamplePlugin : IPlugin {
        /// <summary>
        /// The plugin's name
        /// </summary>
        public string PluginName => "Example Migrator Plugin";

        /// <summary>
        /// The plugin's display name (what's showed in the migrator source selection)
        /// </summary>
        public string SourceDisplayName => "Example Migrator Plugin";

        /// <summary>
        /// The plugin's description
        /// </summary>
        public string Description => "This is a sample for developing plugins for the SYNDEX Firetail Migrator";

        /// <summary>
        /// The author of the plugin
        /// </summary>
        public string Author => "John Doe";

        /// <summary>
        /// The author/company's website
        /// </summary>
        public string Url => "https://example.com";

        /// <summary>
        /// The plugin's version
        /// </summary>
        public PluginVersion Version => new PluginVersion(1, 0, 0);

        /// <summary>
        /// If the plugin is in beta
        /// </summary>
        public bool IsBeta => true;

        /// <summary>
        /// If the plugin is included with Firetail out of the box
        /// </summary>
        public bool IsStockPlugin => false;

        /// <summary>
        /// The plugin's type
        /// </summary>
        public EPluginType PluginType => EPluginType.MediaSource;

        /// <summary>
        /// Check if the plugin can be used (e.g. for license validation)
        /// </summary>
        /// <returns>If the plugin can be used</returns>
        public EUsageScenario CanUse() {
            return EUsageScenario.Allowed;
        }

        /// <summary>
        /// Executes when the plugin is loaded
        /// </summary>
        public void OnLoad() {
            ConsoleUtils.Debug("Loaded sample plugin");
        }

        /// <summary>
        /// Executes when the plugin is unloaded
        /// </summary>
        public void OnUnload() {
            ConsoleUtils.Debug("Unloaded sample plugin");
        }

        /// <summary>
        /// Executes the migration process. This method is called by the Firetail Migrator when the user starts a migration.
        /// </summary>
        /// <param name="outputPath"></param>
        /// <param name="progress"></param>
        /// <param name="folder"></param>
        /// <param name="library"></param>
        /// <param name="storageLocation"></param>
        /// <param name="status"></param>
        /// <param name="canDownload"></param>
        /// <param name="canShare"></param>
        /// <param name="contentTypeAssignMode"></param>
        /// <returns></returns>
        public Task<MigrationResult> RunMigrationAsync(string outputPath, IProgress<int> progress, Folder folder, Library library, int storageLocation, EAssetStatus status, bool canDownload, bool canShare, EContentTypeAssignMode contentTypeAssignMode) {
            return new MigrationRunner().Run(outputPath, progress, folder, library, storageLocation, status, canDownload, canShare, contentTypeAssignMode);
        }
    }
}
