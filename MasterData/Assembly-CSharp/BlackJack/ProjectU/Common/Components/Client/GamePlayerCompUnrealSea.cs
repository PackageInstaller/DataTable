using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompUnrealSea : GamePlayerCompUnrealSeaBase, IGamePlayerCompUnrealSea, IGamePlayerCompUnrealSeaBase, IGamePlayerUnrealSeaBase, IGamePlayerComp, IGamePlayerUnrealSea
{
	private IGamePlayerCompBattle _0024Cgb;

	public GamePlayerCompUnrealSea(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Cgb = _0024NrB()._0024aQD<IGamePlayerCompBattle>("Battle");
		return true;
	}

	public void _0024HED(int p1, bool p2, BattleRecord p3)
	{
		BattleResultStatInfo battleResultStatInfo = _0024Cgb._0024QUd();
		if (p2)
		{
			BattleStatisticsInfo p4 = battleResultStatInfo._0024Sfb();
			string key = m_compBasicBase._0024qkD();
			if (!battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(key, out var value))
			{
				_0024PrB("UnrealSeaBattleFinishReq, Unreal finish failed,LevelId={0}", p1);
			}
			_0024uae(p1, p2: true, value, battleResultStatInfo.m_completedAchievementIds, p3, p4);
		}
		else
		{
			_0024uae(p1, p2: false, null, null, p3, null);
		}
	}

	public void _0024iED(int p1, int p2)
	{
		m_dcBase._0024bmE(p2);
	}

	public void _0024IED(int p1, int p2)
	{
		m_dcBase._0024BmE(p2);
	}

	public void _0024jED(int p1, int p2)
	{
		m_dcBase._0024CmE(p2);
	}

	public void _0024JED(int p1, out int p2, out int p3)
	{
		p2 = 0;
		p3 = 0;
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(p1);
		if (configDataUnrealSeaSetting == null)
		{
			return;
		}
		for (int i = configDataUnrealSeaSetting.StartID; i <= configDataUnrealSeaSetting.EndID; i++)
		{
			p3++;
			if (_0024Qae(i))
			{
				p2++;
			}
		}
	}
}
