using Firetail.NET.Models;
using Syndex.Firetail.Migrator.Core.Enums;
using Syndex.Firetail.Migrator.Core.Models;
using Syndex.Firetail.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FiretailMigratorSamplePlugin {
    internal class MigrationRunner {
        public async Task<MigrationResult> Run(string outputPath, IProgress<int> progress, Folder folder, Library library, int storageLocation, EAssetStatus status, bool canDownload, bool canShare, EContentTypeAssignMode contentTypeAssignMode) {
            var result = new MigrationResult();
            progress?.Report(0); // initialize progress

            // Your migration logic goes here

            progress?.Report(100); // set progress
            return result;
        }
    }
}
