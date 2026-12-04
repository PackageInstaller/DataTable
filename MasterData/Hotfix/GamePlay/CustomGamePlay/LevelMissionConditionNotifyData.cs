namespace CustomGamePlay;

public struct LevelMissionConditionNotifyData(LevelMissionConditionBase _condition)
{
	public long Id = _condition.Id;

	public uint Index = _condition.Index;

	public int GroupIndex = _condition.GroupIndex;

	public uint LevelMissionIndex = _condition.MissionIndex;

	public bool IsSuccessCondition = _condition.IsSuccessCondition;

	public int TargetNum = _condition.TargetNum;

	public int CurNum = _condition.CurNum;

	public float CreateTime = _condition.CreateTime;

	public float TotalTime = _condition.TotalTime;

	public int ConditionType = (int)_condition.ConditionType;

	public uint TargetEntityId = _condition.TargetEntityId;

	public bool Finished = _condition.Finished;
}
