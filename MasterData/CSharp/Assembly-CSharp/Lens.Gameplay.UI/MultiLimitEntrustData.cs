namespace Lens.Gameplay.UI;

public struct MultiLimitEntrustData(int id, int status, ulong startTime, ulong endTime, int star, int score, int sceneId, uint enableEndTime)
{
	public int Id = id;

	public int Status = status;

	public ulong StartTime = startTime;

	public ulong EndTime = endTime;

	public int Star = star;

	public int Score = score;

	public int SceneId = sceneId;

	public uint EnableEndTime = enableEndTime;
}
