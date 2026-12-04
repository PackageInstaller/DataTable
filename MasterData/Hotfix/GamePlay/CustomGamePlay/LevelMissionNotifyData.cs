namespace CustomGamePlay;

public struct LevelMissionNotifyData(LevelMissionData _levelMission)
{
	public long Id = _levelMission.Id;

	public uint Index = _levelMission.Index;

	public int Depth = _levelMission.Depth;

	public int Priority = _levelMission.Priority;

	public bool IsInsertMission = _levelMission.IsInsertMission;

	public float CreateTime = _levelMission.CreateTime;

	public ELevelMissionState State = _levelMission.State;
}
