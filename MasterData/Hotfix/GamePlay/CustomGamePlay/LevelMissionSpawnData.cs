namespace CustomGamePlay;

public readonly struct LevelMissionSpawnData(long _instanceId, bool _isInsert)
{
	public readonly long InstanceId = _instanceId;

	public readonly bool IsInsertMission = _isInsert;
}
