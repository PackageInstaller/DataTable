using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompTalent4MonsterRefiner(IBattleActorCompOwner p1) : BattleActorCompTalent(p1)
{
	private readonly List<int> _0024pn = new List<int>();

	public override IEnumerable<int> _0024JoC()
	{
		foreach (int item in base._0024JoC())
		{
			yield return item;
		}
		foreach (int item2 in _0024pn)
		{
			yield return item2;
		}
		int fatigueBufId = ConfigDataSouShenCardGameRuleInfo.Instance.FatigueBufId;
		if (!_0024pn.Contains(fatigueBufId))
		{
			yield return fatigueBufId;
		}
		BattleTeamBase battleTeamBase = m_owner._0024PtC()._0024cGC();
		if (battleTeamBase == null)
		{
			yield break;
		}
		ControllerId p = battleTeamBase._0024CiA();
		IEnumerable<int> enumerable = m_owner._0024OtC()._0024Ugd(p);
		foreach (int item3 in enumerable)
		{
			yield return item3;
		}
	}

	public override void _0024ORC(IEnumerable<int> p1)
	{
		_0024pn.Clear();
		_0024pn.AddRange(p1);
	}

	protected override int _0024PRC()
	{
		return 0;
	}
}
