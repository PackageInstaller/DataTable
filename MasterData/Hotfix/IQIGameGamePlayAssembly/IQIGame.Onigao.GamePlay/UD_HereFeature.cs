using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class UD_HereFeature : IReusableClass
{
	public int nCurrBigStar { get; private set; } = -2;

	public int starCid { get; private set; }

	public int nBigStarInCfg { get; private set; } = -1;

	public CfgHeroStar cfgStar => TableCenter.heroStar.Get(starCid);

	public bool isUnlock => nCurrBigStar >= nBigStarInCfg;

	public uint MaxStore => 5u;

	public UD_HereFeature Sync(int heroBigStar, int starCid)
	{
		nCurrBigStar = heroBigStar;
		this.starCid = starCid;
		nBigStarInCfg = cfgStar.BigStar;
		return this;
	}

	public void Clear()
	{
		starCid = 0;
		nCurrBigStar = -2;
		nBigStarInCfg = -1;
	}

	public void OnReset()
	{
		Clear();
	}

	public void Put2Pool()
	{
		ClassPool.Put(this);
	}

	public static UD_HereFeature NewFromPool()
	{
		return ClassPool.Get<UD_HereFeature>();
	}
}
