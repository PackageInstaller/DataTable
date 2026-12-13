using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompSwordCompetition : GamePlayerCompSwordCompetitionBase, IGamePlayerCompSwordCompetition, IGamePlayerCompSwordCompetitionBase, IGamePlayerComp, IGamePlayerSwordCompetitionBase, IGamePlayerSwordCompetition
{
	private IGamePlayerCompBattle _0024Wdb;

	public GamePlayerCompSwordCompetition(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Wdb = _0024kPB()._0024ikD<IGamePlayerCompBattle>("Battle");
		return true;
	}

	public void _0024QXd(int _1)
	{
		m_dcBase._0024rBE(_1);
	}

	public void _0024rXd(int _1, bool _1, BattleRecord _1, List<int> _1)
	{
		BattleResultStatInfo battleResultStatInfo = _0024Wdb._0024Kpd();
		if (_1)
		{
			BattleStatisticsInfo battleStatisticsInfo = battleResultStatInfo._0024lEb();
			string key = m_compBasicBase._0024PeD();
			if (!battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(key, out var value))
			{
				_0024mPB("SwordCompetitionBattleFinishReq failed,pointId={0}", _1);
			}
			_0024dHe(_1, _1: true, value, _1, battleStatisticsInfo, _1);
		}
		else
		{
			_0024dHe(_1, _1: false, null, _1, null, _1);
		}
	}

	public void _0024RXd(out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		foreach (KeyValuePair<int, ConfigDataSwordCompetitionChapterInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSwordCompetitionChapterInfo())
		{
			ConfigDataSwordCompetitionChapterInfo value = item.Value;
			_1 += value.SwordCompetitionPointIds.Count;
			foreach (int swordCompetitionPointId in value.SwordCompetitionPointIds)
			{
				if (_0024zwD(swordCompetitionPointId))
				{
					_1++;
				}
			}
		}
	}
}
