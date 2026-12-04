namespace JL.TerrainVT;

public class LoadRequest
{
	public int NodeIndex;

	public TileNode Node;

	public int PageX { get; }

	public int PageY { get; }

	public int MipLevel { get; }

	public LoadRequest(int x, int y, int mip, int nodeIndex, TileNode node)
	{
		PageX = x;
		PageY = y;
		MipLevel = mip;
		NodeIndex = nodeIndex;
		Node = node;
	}
}
