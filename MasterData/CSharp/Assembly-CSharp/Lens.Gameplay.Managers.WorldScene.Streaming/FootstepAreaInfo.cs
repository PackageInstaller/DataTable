namespace Lens.Gameplay.Managers.WorldScene.Streaming;

public class FootstepAreaInfo
{
	public int blockID;

	public int xCount;

	public int zCount;

	public CellInfo[] cellInfos;

	public float baseY;

	public byte[] idIndices;

	public ushort[] heightDm;

	public uint[] footPalette;

	public uint[] grassPalette;

	public RuntimeCellInfo[] runtimeCellInfos;
}
