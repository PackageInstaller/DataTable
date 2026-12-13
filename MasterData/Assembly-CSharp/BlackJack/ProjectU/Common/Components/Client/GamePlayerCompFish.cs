using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompFish(IGamePlayerCompOwner _1) : GamePlayerCompFishBase(_1), IGamePlayerCompFish, IGamePlayerCompFishBase, IGamePlayerComp, IGamePlayerFishBase, IGamePlayerFish
{
	private IFishDataContainer _0024DBb;

	private LinkedList<FishScoreInfo> _0024eBb = new LinkedList<FishScoreInfo>();

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024DBb = _0024kPB()._0024Amd() as IFishDataContainer;
		return true;
	}

	public void _0024rRd(int _1, int _1, List<int> _1)
	{
		_0024oSB(_1, _1, _1);
		if (_1 == ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_FishKingLevelId) && _1 >= ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_FishKingShowMinScore) && _1 <= ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_FishKingShowMaxScore))
		{
			_0024eBb.AddFirst(new FishScoreInfo
			{
				UserId = m_compBasicCtxBase._0024PeD(),
				Name = m_compBasicCtxBase._0024UdD(),
				Score = _1
			});
		}
	}

	public void _0024RRd(List<FishScoreInfo> _1)
	{
		_0024eBb = new LinkedList<FishScoreInfo>(_1);
	}

	public int _0024sRd(int _1)
	{
		return _0024DBb._0024use(_1);
	}

	public bool _0024SRd(int _1)
	{
		ConfigDataFishLevelInfo configDataFishLevelInfo = ConfigDataLoader.Instance.GetConfigDataFishLevelInfo(_1);
		if (configDataFishLevelInfo == null)
		{
			return false;
		}
		return _0024DBb._0024use(_1) >= configDataFishLevelInfo.AimScore;
	}

	public bool _0024tRd()
	{
		return _0024eBb.Count > 0;
	}

	public FishScoreInfo _0024TRd()
	{
		if (_0024eBb.Count == 0)
		{
			return null;
		}
		FishScoreInfo value = _0024eBb.First.Value;
		_0024eBb.RemoveFirst();
		return value;
	}
}
