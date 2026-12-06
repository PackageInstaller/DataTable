using System.Collections.Generic;

public class MissionData
{
	public string Id;

	public string Name;

	public MissionType Type;

	public MissionConditionType ConditionType;

	public string Desc;

	public string Award;

	public bool Complete;

	public string Param;

	public List<int> Progress;

	public long GetTime;

	public string[] ActiveMissionOnGetAward;

	public GotoType GotoType;

	public string GotoParam;
}
