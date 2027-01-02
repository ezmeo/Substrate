namespace Substrate.Core
{
    public class IntArray : IDataArray, ICopyable<IntArray>
    {
        protected readonly int[] dataArray;

        public IntArray(int length)
        {
            dataArray = new int[length];
        }

        public IntArray(int[] data)
        {
            dataArray = data;
        }

        public int this[int i]
        {
            get { return dataArray[i]; }
            set { dataArray[i] = value; }
        }

        public int Length
        {
            get { return dataArray.Length; }
        }

        public int DataWidth
        {
            get { return 32; }
        }

        public void Clear()
        {
            for (int i = 0; i < dataArray.Length; i++)
            {
                dataArray[i] = 0;
            }
        }

        #region ICopyable<ByteArray> Members

        public virtual IntArray Copy()
        {
            int[] data = new int[dataArray.Length];
            dataArray.CopyTo(data, 0);

            return new IntArray(data);
        }

        #endregion
    }

    public sealed class ZXIntArray : IntArray, IDataArray2
    {
        private readonly int _xdim;
        private readonly int _zdim;

        public ZXIntArray(int xdim, int zdim)
            : base(xdim * zdim)
        {
            _xdim = xdim;
            _zdim = zdim;
        }

        public ZXIntArray(int xdim, int zdim, int[] data)
            : base(data)
        {
            _xdim = xdim;
            _zdim = zdim;

            if (xdim * zdim != data.Length)
            {
                throw new ArgumentException("Product of dimensions must equal length of data");
            }
        }

        public int this[int x, int z]
        {
            get
            {
                int index = z * _xdim + x;
                return dataArray[index];
            }

            set
            {
                int index = z * _xdim + x;
                dataArray[index] = value;
            }
        }

        public int XDim
        {
            get { return _xdim; }
        }

        public int ZDim
        {
            get { return _zdim; }
        }

        #region ICopyable<ZXByteArray> Members

        public override IntArray Copy()
        {
            int[] data = new int[dataArray.Length];
            dataArray.CopyTo(data, 0);

            return new ZXIntArray(_xdim, _zdim, data);
        }

        #endregion
    }
}
