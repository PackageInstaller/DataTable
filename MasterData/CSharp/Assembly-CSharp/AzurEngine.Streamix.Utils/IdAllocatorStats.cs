namespace AzurEngine.Streamix.Utils;

public struct IdAllocatorStats
{
	public int Active;

	public int Free;

	public int Pending;

	public int NextId;

	public int FlagCapacity;
}
