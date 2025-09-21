using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App5
{
    internal class MediaLibraryCollection : ReadOnlyObservableCollection<MediaLibrary>
    {

        private MediaLibraryCollection(ObservableCollection<MediaLibrary> lib) :
            base(lib)
        {

        }


        internal static async Task<MediaLibraryCollection> CreateCollection(IEnumerable<string> Paths)
        {
            MediaLibraryCollection coll = new MediaLibraryCollection(new ObservableCollection<MediaLibrary>());
            for (int i = 0; i < Paths.Count(); i++)
            {
                coll.Items.Add(await MediaLibrary.CreateLibrary(Paths.ElementAt(i)));
            }
            return coll;
        }
        
    }
}
