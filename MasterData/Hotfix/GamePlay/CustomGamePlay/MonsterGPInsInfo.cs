namespace CustomGamePlay;

public struct MonsterGPInsInfo
{
	public string EventName;

	public int MonsID;

	public float SpawnTime;

	public float DeadTime;

	public MonsterGPInsInfo(string _eventName, int _monsID, float spawnTime)
	{
		SpawnTime = -1f;
		DeadTime = -1f;
		EventName = _eventName;
		MonsID = _monsID;
		SpawnTime = spawnTime;
		DeadTime = -1f;
	}

	public MonsterGPInsInfo(string _eventName, int _monsID)
	{
		SpawnTime = -1f;
		DeadTime = -1f;
		EventName = _eventName;
		MonsID = _monsID;
		SpawnTime = -1f;
		DeadTime = -1f;
	}

	public void SetDeadData(float deadTime)
	{
		DeadTime = deadTime;
	}
}
