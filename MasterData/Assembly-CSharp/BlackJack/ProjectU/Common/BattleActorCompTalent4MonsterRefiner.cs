using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompTalent4MonsterRefiner(IBattleActorCompOwner _1) : BattleActorCompTalent(_1)
{
	private readonly List<int> _0024On = new List<int>();

	public override IEnumerable<int> _0024OIC()
	{
		foreach (int item in base._0024OIC())
		{
			yield return item;
		}
		foreach (int item2 in _0024On)
		{
			yield return item2;
		}
		int fatigueBufId = ConfigDataSouShenCardGameRuleInfo.Instance.FatigueBufId;
		if (!_0024On.Contains(fatigueBufId))
		{
			yield return fatigueBufId;
		}
		BattleTeamBase battleTeamBase = m_owner._0024uNC()._0024KbC();
		if (battleTeamBase == null)
		{
			yield break;
		}
		ControllerId controllerId = battleTeamBase._0024rHA();
		IEnumerable<int> enumerable = m_owner._0024tNC()._0024QAd(controllerId);
		foreach (int item3 in enumerable)
		{
			yield return item3;
		}
	}

	public override void _0024TmC(IEnumerable<int> _1)
	{
		_0024On.Clear();
		_0024On.AddRange(_1);
	}

	protected override int _0024UmC()
	{
		return 0;
	}
}
