using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompSwordCompetition : GamePlayerCompSwordCompetitionBase, IGamePlayerCompSwordCompetition, IGamePlayerCompSwordCompetitionBase, IGamePlayerComp, IGamePlayerSwordCompetitionBase, IGamePlayerSwordCompetition
{
	private IGamePlayerCompBattle _0024tfb;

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
		_0024tfb = _0024fQB()._0024ypD<IGamePlayerCompBattle>("Battle");
		return true;
	}

	public void _0024ACD(int _1)
	{
		m_dcBase._0024ZiE(_1);
	}

	public void _0024bCD(int _1, bool _1, BattleRecord _1, List<int> _1)
	{
		BattleResultStatInfo battleResultStatInfo = _0024tfb._0024OTd();
		if (_1)
		{
			BattleStatisticsInfo battleStatisticsInfo = battleResultStatInfo._0024MEb();
			string key = m_compBasicBase._0024ojD();
			if (!battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(key, out var value))
			{
				_0024hQB("SwordCompetitionBattleFinishReq failed,pointId={0}", _1);
			}
			_0024pNe(_1, _1: true, value, _1, battleStatisticsInfo, _1);
		}
		else
		{
			_0024pNe(_1, _1: false, null, _1, null, _1);
		}
	}

	public void _0024BCD(out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		foreach (KeyValuePair<int, ConfigDataSwordCompetitionChapterInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSwordCompetitionChapterInfo())
		{
			ConfigDataSwordCompetitionChapterInfo value = item.Value;
			_1 += value.SwordCompetitionPointIds.Count;
			foreach (int swordCompetitionPointId in value.SwordCompetitionPointIds)
			{
				if (_0024QBe(swordCompetitionPointId))
				{
					_1++;
				}
			}
		}
	}
}
