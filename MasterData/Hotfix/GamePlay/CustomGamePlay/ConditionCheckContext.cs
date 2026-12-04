namespace CustomGamePlay;

public struct ConditionCheckContext
{
	public uint SelfId;

	public uint OpponentId;

	public uint CasterId;

	public int HintId;

	public EConditionCheckSource Source;

	public string GetDebugString()
	{
		return $"[ConditionCheckContext]-{SelfId}|{OpponentId}|{CasterId}|{HintId}|{Source}";
	}
}
