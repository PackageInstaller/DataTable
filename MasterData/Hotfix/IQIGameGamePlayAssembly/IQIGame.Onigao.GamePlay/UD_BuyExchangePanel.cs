using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_BuyExchangePanel : UIBaseData
{
	public int cid { get; set; }

	public UD_BuyExchangePanel Sync(int cid)
	{
		this.cid = cid;
		return this;
	}

	public void Clear()
	{
		cid = 0;
	}

	public override void OnPoolReset()
	{
		Clear();
	}

	public static UD_BuyExchangePanel NewFromPool()
	{
		return ClassPool<UD_BuyExchangePanel>.Get();
	}
}
