using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.Storage;
using Windows.Storage.FileProperties;

namespace App5
{
    internal class MediaLibrary
    {
        public string Name { get; set; }

        public string Path { get; set; }

        public MediaFileCollection MediaFiles { get; set; }

        private MediaLibrary()
        {
            
        }

        internal static async Task<MediaLibrary> CreateLibrary(string path)
        {
            MediaLibrary ml = new MediaLibrary();
            ml.Path = path;
            StorageFolder fld = await StorageFolder.GetFolderFromPathAsync(path);
            ml.Name = fld.Name;
            ml.MediaFiles = await MediaFileCollection.CreateFileCollection(fld);
            return ml;
        }
    }
}
