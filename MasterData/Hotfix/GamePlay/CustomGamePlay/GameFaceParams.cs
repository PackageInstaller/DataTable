namespace CustomGamePlay;

public struct GameFaceParams
{
	public uint DSVersion;

	public uint ClientVersion;

	public uint battleMapID;

	public uint extendModeID;

	public int mapGroupID;

	public int towerFloorID;

	public int memberCount;

	public bool IsStandaloneFormal;

	public bool IsAITestMode;

	public int WarmGameWay;

	public override string ToString()
	{
		return $"[GameFaceParams]:DSVersion->{DSVersion},ClientVersion->{ClientVersion}BattleMapID:{battleMapID},extendModeID:{extendModeID},mapGroupID:{mapGroupID}，IsStandaloneFormal：{IsStandaloneFormal} memberCount : {memberCount},IsAITestMode :{IsAITestMode}, WarmGameWay: {WarmGameWay}";
	}
}
