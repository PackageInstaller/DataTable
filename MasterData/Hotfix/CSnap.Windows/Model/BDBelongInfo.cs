namespace Model;

public struct BDBelongInfo(int _bdId, EBDBelongType _belongType, int _belongId)
{
	public readonly int bdId = _bdId;

	public readonly int belongId = _belongId;

	public readonly EBDBelongType belongType = _belongType;
}
