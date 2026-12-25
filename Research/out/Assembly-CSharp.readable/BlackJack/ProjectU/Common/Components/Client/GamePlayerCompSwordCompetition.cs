using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompSwordCompetition : GamePlayerCompSwordCompetitionBase, IGamePlayerCompSwordCompetition, IGamePlayerCompSwordCompetitionBase, IGamePlayerComp, IGamePlayerSwordCompetitionBase, IGamePlayerSwordCompetition
{
	private IGamePlayerCompBattle _0024QFb;

	public GamePlayerCompSwordCompetition(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024QFb = _0024NrB()._0024aQD<IGamePlayerCompBattle>("Battle");
		return true;
	}

	public void _0024CDD(int p1)
	{
		m_dcBase._0024qJE(p1);
	}

	public void _0024dDD(int p1, bool p2, BattleRecord p3, List<int> p4)
	{
		BattleResultStatInfo battleResultStatInfo = _0024QFb._0024QUd();
		if (p2)
		{
			BattleStatisticsInfo p5 = battleResultStatInfo._0024Sfb();
			string key = m_compBasicBase._0024qkD();
			if (!battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(key, out var value))
			{
				_0024PrB("SwordCompetitionBattleFinishReq failed,pointId={0}", p1);
			}
			_0024epe(p1, p2: true, value, p3, p5, p4);
		}
		else
		{
			_0024epe(p1, p2: false, null, p3, null, p4);
		}
	}

	public void _0024DDD(out int p1, out int p2)
	{
		p1 = 0;
		p2 = 0;
		foreach (KeyValuePair<int, ConfigDataSwordCompetitionChapterInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSwordCompetitionChapterInfo())
		{
			ConfigDataSwordCompetitionChapterInfo value = item.Value;
			p2 += value.SwordCompetitionPointIds.Count;
			foreach (int swordCompetitionPointId in value.SwordCompetitionPointIds)
			{
				if (_0024SCe(swordCompetitionPointId))
				{
					p1++;
				}
			}
		}
	}
}
