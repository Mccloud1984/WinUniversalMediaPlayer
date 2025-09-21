using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.Storage;
using Windows.Storage.FileProperties;

namespace App5
{
    internal class MediaFile
    {
        public string Name { get; set; }

        public TimeSpan Duration { get; set; }

        public string Path { get; set; }

        private MediaFile()
        {
            
        }

        internal static async Task<MediaFile> GetMediaFile(StorageFile fle)
        {
            MediaFile mFle = new MediaFile();
            MusicProperties musicProp = await fle.Properties.GetMusicPropertiesAsync();
            mFle.Name = musicProp.Title;
            mFle.Duration = musicProp.Duration;
            mFle.Path = fle.Path;
            return mFle;
        }

        
    }
}
