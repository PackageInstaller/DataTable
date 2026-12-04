namespace CSnap.Client;

public struct ConvertItemData(uint cfgId, long count, uint convertId, long convertCount)
{
	public uint id = cfgId;

	public long count = count;

	public uint convertId = convertId;

	public long convertCount = convertCount;
}
