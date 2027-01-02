using Substrate.Nbt;
using System.Diagnostics;

namespace Substrate.Core
{
    public delegate BlockKey BlockCoordinateHandler(int lx, int ly, int lz);

    public class BlockTileEntities
    {
        private readonly IDataArray3 _blocks;
        private readonly TagNodeList _tileEntities;

        private Dictionary<BlockKey, TagNodeCompound> _tileEntityTable;

        [field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public event BlockCoordinateHandler TranslateCoordinates;

        public BlockTileEntities(IDataArray3 blocks, TagNodeList tileEntities)
        {
            _blocks = blocks;
            _tileEntities = tileEntities;

            BuildTileEntityCache();
        }

        public BlockTileEntities(BlockTileEntities bte)
        {
            _blocks = bte._blocks;
            _tileEntities = bte._tileEntities;

            BuildTileEntityCache();
        }

        public TileEntity? GetTileEntity(int x, int y, int z)
        {
            BlockKey key = (TranslateCoordinates != null)
                ? TranslateCoordinates(x, y, z)
                : new BlockKey(x, y, z);

            if (!_tileEntityTable.TryGetValue(key, out TagNodeCompound te))
            {
                return null;
            }

            return TileEntityFactory.CreateGeneric(te);
        }

        public void SetTileEntity(int x, int y, int z, TileEntity te)
        {
            if (BlockInfo.BlockTable[_blocks[x, y, z]] is BlockInfoEx info)
            {
                if (te.GetType() != TileEntityFactory.Lookup(info.TileEntityName))
                    throw new ArgumentException("The TileEntity type is not valid for this block.", "te");
            }

            BlockKey key = (TranslateCoordinates != null)
                ? TranslateCoordinates(x, y, z)
                : new BlockKey(x, y, z);

            if (_tileEntityTable.TryGetValue(key, out TagNodeCompound oldte))
            {
                _tileEntities.Remove(oldte);
            }

            te.X = key.x;
            te.Y = key.y;
            te.Z = key.z;

            TagNodeCompound tree = te.BuildTree() as TagNodeCompound;

            _tileEntities.Add(tree);
            _tileEntityTable[key] = tree;
        }

        public void CreateTileEntity(int x, int y, int z)
        {
            if (BlockInfo.BlockTable[_blocks[x, y, z]] is not BlockInfoEx info)
            {
                throw new InvalidOperationException("The given block is of a type that does not support TileEntities.");
            }

            TileEntity te = TileEntityFactory.Create(info.TileEntityName) ?? throw new UnknownTileEntityException("The TileEntity type '" + info.TileEntityName + "' has not been registered with the TileEntityFactory.");
            BlockKey key = (TranslateCoordinates != null)
                ? TranslateCoordinates(x, y, z)
                : new BlockKey(x, y, z);

            if (_tileEntityTable.TryGetValue(key, out TagNodeCompound oldte))
            {
                _tileEntities.Remove(oldte);
            }

            te.X = key.x;
            te.Y = key.y;
            te.Z = key.z;

            TagNodeCompound tree = te.BuildTree() as TagNodeCompound;

            _tileEntities.Add(tree);
            _tileEntityTable[key] = tree;
        }

        public void ClearTileEntity(int x, int y, int z)
        {
            BlockKey key = (TranslateCoordinates != null)
                ? TranslateCoordinates(x, y, z)
                : new BlockKey(x, y, z);

            if (!_tileEntityTable.TryGetValue(key, out TagNodeCompound te))
            {
                return;
            }

            _tileEntities.Remove(te);
            _tileEntityTable.Remove(key);
        }

        private void BuildTileEntityCache()
        {
            _tileEntityTable = [];

            foreach (TagNodeCompound te in _tileEntities.Cast<TagNodeCompound>())
            {
                int tex = te["x"].ToTagInt();
                int tey = te["y"].ToTagInt();
                int tez = te["z"].ToTagInt();

                BlockKey key = new(tex, tey, tez);
                _tileEntityTable[key] = te;
            }
        }
    }
}
