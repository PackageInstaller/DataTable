using Unity.Mathematics;

namespace VirtualTexture;

public class AddressBlock
{
	public uint vAddress;

	public int logSize;

	public BlockState State;

	public int Parent;

	public int FirstChild;

	public int NextSibling;

	public uint TileNum
	{
		get
		{
			uint num = (uint)(math.pow(2f, logSize) + 0.5f);
			return num * num;
		}
	}

	public AddressBlock(uint addr, int logSize)
	{
		vAddress = addr;
		this.logSize = logSize;
		State = BlockState.Free;
		Parent = -1;
		FirstChild = -1;
		NextSibling = -1;
	}
}
