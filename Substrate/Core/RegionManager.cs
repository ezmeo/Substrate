using System.Collections;
using System.Text.RegularExpressions;

namespace Substrate.Core
{
    /// <summary>
    /// Manages the regions of a Beta-compatible world.
    /// </summary>
    /// <remarks>
    /// Creates a new instance of a <see cref="RegionManager"/> for the given region directory and chunk cache.
    /// </remarks>
    /// <param name="regionDir">The path to a directory containing region files.</param>
    /// <param name="cache">The shared chunk cache to hold chunk data in.</param>
    public abstract partial class RegionManager(string regionDir, ChunkCache cache) : IRegionManager
    {
        protected string _regionPath = regionDir;

        protected Dictionary<RegionKey, IRegion> _cache = new Dictionary<RegionKey, IRegion>();

        protected ChunkCache _chunkCache = cache;


        protected abstract IRegion CreateRegionCore(int rx, int rz);

        protected abstract RegionFile CreateRegionFileCore(int rx, int rz);

        protected abstract void DeleteRegionCore(IRegion region);

        public abstract IRegion GetRegion(string filename);

        /// <inherits />
        public IRegion GetRegion(int rx, int rz)
        {
            RegionKey k = new(rx, rz);

            try
            {
                if (_cache.TryGetValue(k, out IRegion r) == false)
                {
                    r = CreateRegionCore(rx, rz);
                    _cache.Add(k, r);
                }
                return r;
            }
            catch (FileNotFoundException)
            {
                _cache.Add(k, null);
                return null;
            }
        }

        /// <inherits />
        public bool RegionExists(int rx, int rz)
        {
            IRegion r = GetRegion(rx, rz);
            return r != null;
        }

        /// <inherits />
        public IRegion CreateRegion(int rx, int rz)
        {
            IRegion r = GetRegion(rx, rz);
            if (r == null)
            {
                //string rp = "r." + rx + "." + rz + ".mca";
                using (RegionFile rf = CreateRegionFileCore(rx, rz))
                {

                }

                r = CreateRegionCore(rx, rz);

                RegionKey k = new(rx, rz);
                _cache[k] = r;
            }

            return r;
        }

        /// <summary>
        /// Get the current region directory path.
        /// </summary>
        /// <returns>The path to the region directory.</returns>
        public string GetRegionPath()
        {
            return _regionPath;
        }

        // XXX: Exceptions
        /// <inherits />
        public bool DeleteRegion(int rx, int rz)
        {
            IRegion r = GetRegion(rx, rz);
            if (r == null)
            {
                return false;
            }

            RegionKey k = new(rx, rz);
            _cache.Remove(k);

            DeleteRegionCore(r);

            try
            {
                File.Delete(r.GetFilePath());
            }
            catch (Exception e)
            {
                Console.WriteLine("NOTICE: " + e.Message);
                return false;
            }

            return true;
        }

        #region IEnumerable<IRegion> Members

        /// <summary>
        /// Returns an enumerator that iterates over all of the regions in the underlying dimension.
        /// </summary>
        /// <returns>An enumerator instance.</returns>
        public IEnumerator<IRegion> GetEnumerator()
        {
            return new Enumerator(this);
        }

        #endregion

        #region IEnumerable Members

        /// <summary>
        /// Returns an enumerator that iterates over all of the regions in the underlying dimension.
        /// </summary>
        /// <returns>An enumerator instance.</returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return new Enumerator(this);
        }

        #endregion


        private partial struct Enumerator : IEnumerator<IRegion>
        {
            private readonly List<IRegion> _regions;
            private int _pos;

            public Enumerator(RegionManager rm)
            {
                _regions = [];
                _pos = -1;

                if (!Directory.Exists(rm.GetRegionPath()))
                {
                    throw new DirectoryNotFoundException();
                }

                List<string> files = [.. Directory.GetFiles(rm.GetRegionPath())];
                _regions.Capacity = files.Count;

                files.Sort(RegionSort);

                foreach (string file in files)
                {
                    try
                    {
                        IRegion r = rm.GetRegion(file);
                        _regions.Add(r);
                    }
                    catch (ArgumentException)
                    {
                        continue;
                    }
                }
            }

            public bool MoveNext()
            {
                _pos++;
                return _pos < _regions.Count;
            }

            public void Reset()
            {
                _pos = -1;
            }

            void IDisposable.Dispose() { }

            object IEnumerator.Current
            {
                get
                {
                    return Current;
                }
            }

            IRegion IEnumerator<IRegion>.Current
            {
                get
                {
                    return Current;
                }
            }

            public IRegion Current
            {
                get
                {
                    try
                    {
                        return _regions[_pos];
                    }
                    catch (IndexOutOfRangeException)
                    {
                        throw new InvalidOperationException();
                    }
                }
            }

            private readonly int RegionSort(string A, string B)
            {
                Regex R = RegionFileName();
                Match MC = R.Match(A);
                if (!MC.Success)
                    return 0;

                int AX = int.Parse(MC.Groups["x"].Value);
                int AZ = int.Parse(MC.Groups["y"].Value);

                MC = R.Match(B);
                if (!MC.Success)
                    return 0;

                int BX = int.Parse(MC.Groups["x"].Value);
                int BZ = int.Parse(MC.Groups["y"].Value);

                if (AZ < BZ)
                    return -1;
                if (AZ > BZ)
                    return 1;
                if (AX < BX)
                    return -1;
                if (AX > BX)
                    return 1;

                return 0;
            }

            [GeneratedRegex(".+r\\.(?<x>-?\\d+)\\.(?<y>-?\\d+)\\.(mca|mcr)", RegexOptions.None)]
            private static partial Regex RegionFileName();
        }

    }
}
