namespace CSnap.Client;

public struct RewardData(uint cfgId, long count, bool isGet = false, bool showFx = false, int itemState = 0, int itemTag = 0)
{
	public uint id = cfgId;

	public long count = count;

	public bool isGet = isGet;

	public bool showFx = showFx;

	public int itemState = itemState;

	public int itemTag = itemTag;
}
