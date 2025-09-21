using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.Storage;
using Windows.Storage.Search;

namespace App5
{
    internal class MediaFileCollection : ReadOnlyObservableCollection<MediaFile>
    {

        internal string Path { get; set; }

        private MediaFileCollection(ObservableCollection<MediaFile> fls) 
            : base(fls)
        {
            
        }

        internal static async Task<MediaFileCollection> CreateFileCollection(StorageFolder Folder)
        {

            MediaFileCollection retColl = new MediaFileCollection(new ObservableCollection<MediaFile>());
            StorageFileQueryResult res = Folder.CreateFileQueryWithOptions(
                new QueryOptions(CommonFileQuery.OrderByTitle, Variables.Extensions));
            IReadOnlyList<StorageFile> fls = await res.GetFilesAsync();
            for (int i = 0; i < fls.Count; i++)
            {
                retColl.Items.Add(await MediaFile.GetMediaFile(fls[i]));
            }
            retColl.Path = Folder.Path;
            return retColl;
        }
        
    }
}
