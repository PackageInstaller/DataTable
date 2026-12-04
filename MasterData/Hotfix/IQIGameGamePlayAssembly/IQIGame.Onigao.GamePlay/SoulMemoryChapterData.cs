using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class SoulMemoryChapterData : IReusableClass
{
	public int cid;

	public bool isGetReward;

	public uint MaxStore => 5u;

	public void OnReset()
	{
		cid = 0;
		isGetReward = false;
	}

	public void Update(int cid, bool isGetReward)
	{
		this.cid = cid;
		this.isGetReward = isGetReward;
	}
}
