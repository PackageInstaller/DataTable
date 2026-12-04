using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class TowerLayerData : IReusableClass
{
	public int cfgCid;

	public uint MaxStore => 10u;

	public TowerLayerData Update(int cid)
	{
		cfgCid = cid;
		return this;
	}

	public CfgTowerFloor GetCfgData()
	{
		return TableCenter.towerFloor.Get(cfgCid);
	}

	public bool IsCanChallenge()
	{
		return Singleton<TowerModule>.Instance.GetChallengeMaxLayer(GetCfgData().Tower) >= GetCfgData().Floor;
	}

	public bool IsPass()
	{
		return Singleton<TowerModule>.Instance.IsPass(GetCfgData().Tower, GetCfgData().Floor);
	}

	public void OnReset()
	{
		cfgCid = 0;
	}
}
