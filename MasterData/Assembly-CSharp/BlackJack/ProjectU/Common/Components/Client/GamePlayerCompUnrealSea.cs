using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompUnrealSea : GamePlayerCompUnrealSeaBase, IGamePlayerCompUnrealSea, IGamePlayerCompUnrealSeaBase, IGamePlayerUnrealSeaBase, IGamePlayerComp, IGamePlayerUnrealSea
{
	private IGamePlayerCompBattle _0024fFb;

	public GamePlayerCompUnrealSea(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024fFb = _0024fQB()._0024ypD<IGamePlayerCompBattle>("Battle");
		return true;
	}

	public void _0024FDD(int _1, bool _1, BattleRecord _1)
	{
		BattleResultStatInfo battleResultStatInfo = _0024fFb._0024OTd();
		if (_1)
		{
			BattleStatisticsInfo battleStatisticsInfo = battleResultStatInfo._0024MEb();
			string key = m_compBasicBase._0024ojD();
			if (!battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(key, out var value))
			{
				_0024hQB("UnrealSeaBattleFinishReq, Unreal finish failed,LevelId={0}", _1);
			}
			_0024szD(_1, _1: true, value, battleResultStatInfo.m_completedAchievementIds, _1, battleStatisticsInfo);
		}
		else
		{
			_0024szD(_1, _1: false, null, null, _1, null);
		}
	}

	public void _0024gDD(int _1, int _1)
	{
		m_dcBase._0024JKE(_1);
	}

	public void _0024GDD(int _1, int _1)
	{
		m_dcBase._0024kKE(_1);
	}

	public void _0024hDD(int _1, int _1)
	{
		m_dcBase._0024lKE(_1);
	}

	public void _0024HDD(int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(_1);
		if (configDataUnrealSeaSetting == null)
		{
			return;
		}
		for (int i = configDataUnrealSeaSetting.StartID; i <= configDataUnrealSeaSetting.EndID; i++)
		{
			_1++;
			if (_0024OzD(i))
			{
				_1++;
			}
		}
	}
}
