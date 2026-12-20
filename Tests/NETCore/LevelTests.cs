using Substrate.Core;
using Substrate.Nbt;

namespace Substrate.Tests
{
    [TestClass]
    public class LevelTests
    {
        static NbtTree LoadLevelTree(string path)
        {
            NBTFile nf = new(path);
            NbtTree? tree = null;

            using (Stream nbtstr = nf.GetDataInputStream())
            {
                if (nbtstr == null)
                {
                    return null;
                }

                tree = new NbtTree(nbtstr);
            }

            return tree;
        }

        [TestMethod]
        public void LoadTreeTest_1_6_4_survival()
        {
            NbtTree levelTree = LoadLevelTree(@"../../../../Data/1_6_4-survival/level.dat");

            Level level = new(null);
            level = level.LoadTreeSafe(levelTree.Root);
            Assert.IsNotNull(level);
        }

        [TestMethod]
        public void LoadTreeTest_1_7_2_survival()
        {
            NbtTree levelTree = LoadLevelTree(@"../../../../Data/1_7_2-survival/level.dat");

            Level level = new(null);
            level = level.LoadTreeSafe(levelTree.Root);
            Assert.IsNotNull(level);
        }

        [TestMethod]
        public void LoadTreeTest_1_7_10_survival()
        {
            NbtTree levelTree = LoadLevelTree(@"../../../../Data/1_7_10-survival/level.dat");

            Level level = new(null);
            level = level.LoadTreeSafe(levelTree.Root);
            Assert.IsNotNull(level);
        }

        [TestMethod]
        public void LoadTreeTest_1_8_3_survival()
        {
            NbtTree levelTree = LoadLevelTree(@"../../../../Data/1_8_3-survival/level.dat");

            Level level = new(null);
            level = level.LoadTreeSafe(levelTree.Root);
            Assert.IsNotNull(level);
        }
    }
}
