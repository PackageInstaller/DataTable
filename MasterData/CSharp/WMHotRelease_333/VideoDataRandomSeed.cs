public class VideoDataRandomSeed : VideoEventData
{
	private int _seed;

	public override void Init(string[] strArr)
	{
		base.Init(strArr);
		_seed = int.Parse(strArr[3]);
	}

	public int GetSeed()
	{
		return _seed;
	}
}
