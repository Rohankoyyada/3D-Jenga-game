using System;
public static class BlockTypeResolver
{
    public static BlockType GetBlockType(int stackIndex, int blockIndex)
    {
        blockIndex += 1; // make it 1-based index

        switch (stackIndex)
        {
            case 0: // Stack 1
                return (blockIndex % 3) switch
                {
                    1 => BlockType.Glass,
                    2 => BlockType.Wood,
                    _ => BlockType.Stone
                };

            case 1: // Stack 2
                return ((blockIndex - 1) / 2) switch
                {
                    0 => BlockType.Glass,
                    1 => BlockType.Wood,
                    _ => BlockType.Stone
                };

            case 2: // Stack 3
                return ((blockIndex - 1) / 3) switch
                {
                    0 => BlockType.Glass,
                    1 => BlockType.Wood,
                    _ => BlockType.Stone
                };

            default:
                return BlockType.Wood;
        }
    }
}
