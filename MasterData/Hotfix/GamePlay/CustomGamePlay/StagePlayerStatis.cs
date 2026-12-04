namespace CustomGamePlay;

public class StagePlayerStatis
{
	public uint smId;

	public float score;

	public int passTime;

	public bool isPass;

	public float levelParam = 1f;

	public float rangeMin;

	public float rangeMax;

	public bool isTowerBoss;

	public void Clear()
	{
		smId = 0u;
		score = 0f;
		passTime = 0;
		levelParam = 1f;
		rangeMin = 0f;
		rangeMax = 0f;
		isPass = false;
		isTowerBoss = false;
	}
}
