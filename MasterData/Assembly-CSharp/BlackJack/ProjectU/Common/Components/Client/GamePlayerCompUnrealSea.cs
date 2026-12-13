using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompUnrealSea : GamePlayerCompUnrealSeaBase, IGamePlayerCompUnrealSea, IGamePlayerCompUnrealSeaBase, IGamePlayerUnrealSeaBase, IGamePlayerComp, IGamePlayerUnrealSea
{
	private IGamePlayerCompBattle _0024hDb;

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
		_0024hDb = _0024kPB()._0024ikD<IGamePlayerCompBattle>("Battle");
		return true;
	}

	public void _0024iYd(int _1, bool _1, BattleRecord _1)
	{
		BattleResultStatInfo battleResultStatInfo = _0024hDb._0024Kpd();
		if (_1)
		{
			BattleStatisticsInfo battleStatisticsInfo = battleResultStatInfo._0024lEb();
			string key = m_compBasicBase._0024PeD();
			if (!battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(key, out var value))
			{
				_0024mPB("UnrealSeaBattleFinishReq, Unreal finish failed,LevelId={0}", _1);
			}
			_0024AuD(_1, _1: true, value, battleResultStatInfo.m_completedAchievementIds, _1, battleStatisticsInfo);
		}
		else
		{
			_0024AuD(_1, _1: false, null, null, _1, null);
		}
	}

	public void _0024IYd(int _1, int _1)
	{
		m_dcBase._0024tdE(_1);
	}

	public void _0024jYd(int _1, int _1)
	{
		m_dcBase._0024TdE(_1);
	}

	public void _0024JYd(int _1, int _1)
	{
		m_dcBase._0024UdE(_1);
	}

	public void _0024kYd(int _1, out int _1, out int _1)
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
			if (_0024xTD(i))
			{
				_1++;
			}
		}
	}
}
