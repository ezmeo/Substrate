namespace Substrate.Core
{
    public interface IDataArray
    {
        int this[int i] { get; set; }
        int Length { get; }
        int DataWidth { get; }

        void Clear();
    }

    public interface IDataArray2 : IDataArray
    {
        int this[int x, int z] { get; set; }

        int XDim { get; }
        int ZDim { get; }
    }

    public interface IDataArray3 : IDataArray
    {
        int this[int x, int y, int z] { get; set; }

        int XDim { get; }
        int YDim { get; }
        int ZDim { get; }

        int GetIndex(int x, int y, int z);
        void GetMultiIndex(int index, out int x, out int y, out int z);
    }
}
