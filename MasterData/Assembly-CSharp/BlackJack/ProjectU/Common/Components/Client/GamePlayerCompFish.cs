using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompFish(IGamePlayerCompOwner _1) : GamePlayerCompFishBase(_1), IGamePlayerCompFish, IGamePlayerCompFishBase, IGamePlayerComp, IGamePlayerFishBase, IGamePlayerFish
{
	private IFishDataContainer _0024zdb;

	private LinkedList<FishScoreInfo> _0024Zdb = new LinkedList<FishScoreInfo>();

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024zdb = _0024fQB()._0024DQd() as IFishDataContainer;
		return true;
	}

	public void _0024vwd(int _1, int _1, List<int> _1)
	{
		_0024jTB(_1, _1, _1);
		if (_1 == ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_FishKingLevelId) && _1 >= ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_FishKingShowMinScore) && _1 <= ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_FishKingShowMaxScore))
		{
			_0024Zdb.AddFirst(new FishScoreInfo
			{
				UserId = m_compBasicCtxBase._0024ojD(),
				Name = m_compBasicCtxBase._0024tiD(),
				Score = _1
			});
		}
	}

	public void _0024Vwd(List<FishScoreInfo> _1)
	{
		_0024Zdb = new LinkedList<FishScoreInfo>(_1);
	}

	public int _0024wwd(int _1)
	{
		return _0024zdb._0024oYe(_1);
	}

	public bool _0024Wwd(int _1)
	{
		ConfigDataFishLevelInfo configDataFishLevelInfo = ConfigDataLoader.Instance.GetConfigDataFishLevelInfo(_1);
		if (configDataFishLevelInfo == null)
		{
			return false;
		}
		return _0024zdb._0024oYe(_1) >= configDataFishLevelInfo.AimScore;
	}

	public bool _0024xwd()
	{
		return _0024Zdb.Count > 0;
	}

	public FishScoreInfo _0024Xwd()
	{
		if (_0024Zdb.Count == 0)
		{
			return null;
		}
		FishScoreInfo value = _0024Zdb.First.Value;
		_0024Zdb.RemoveFirst();
		return value;
	}
}
