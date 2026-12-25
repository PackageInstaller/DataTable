using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompFish(IGamePlayerCompOwner p1) : GamePlayerCompFishBase(p1), IGamePlayerCompFish, IGamePlayerCompFishBase, IGamePlayerComp, IGamePlayerFishBase, IGamePlayerFish
{
	private IFishDataContainer _0024WDb;

	private LinkedList<FishScoreInfo> _0024xDb = new LinkedList<FishScoreInfo>();

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024WDb = _0024NrB()._0024FRd() as IFishDataContainer;
		return true;
	}

	public void _0024xxd(int p1, int p2, List<int> p3)
	{
		_0024RuB(p1, p2, p3);
		if (p1 == ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_FishKingLevelId) && p2 >= ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_FishKingShowMinScore) && p2 <= ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_FishKingShowMaxScore))
		{
			_0024xDb.AddFirst(new FishScoreInfo
			{
				UserId = m_compBasicCtxBase._0024qkD(),
				Name = m_compBasicCtxBase._0024vjD(),
				Score = p2
			});
		}
	}

	public void _0024Xxd(List<FishScoreInfo> p1)
	{
		_0024xDb = new LinkedList<FishScoreInfo>(p1);
	}

	public int _0024yxd(int p1)
	{
		return _0024WDb._0024daE(p1);
	}

	public bool _0024Yxd(int p1)
	{
		ConfigDataFishLevelInfo configDataFishLevelInfo = ConfigDataLoader.Instance.GetConfigDataFishLevelInfo(p1);
		if (configDataFishLevelInfo == null)
		{
			return false;
		}
		return _0024WDb._0024daE(p1) >= configDataFishLevelInfo.AimScore;
	}

	public bool _0024zxd()
	{
		return _0024xDb.Count > 0;
	}

	public FishScoreInfo _0024Zxd()
	{
		if (_0024xDb.Count == 0)
		{
			return null;
		}
		FishScoreInfo value = _0024xDb.First.Value;
		_0024xDb.RemoveFirst();
		return value;
	}
}
