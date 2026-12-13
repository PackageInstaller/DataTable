using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompTalent4MonsterRefiner(IBattleActorCompOwner _1) : BattleActorCompTalent(_1)
{
	private readonly List<int> _0024kn = new List<int>();

	public override IEnumerable<int> _0024lnC()
	{
		foreach (int item in base._0024lnC())
		{
			yield return item;
		}
		foreach (int item2 in _0024kn)
		{
			yield return item2;
		}
		int fatigueBufId = ConfigDataSouShenCardGameRuleInfo.Instance.FatigueBufId;
		if (!_0024kn.Contains(fatigueBufId))
		{
			yield return fatigueBufId;
		}
		BattleTeamBase battleTeamBase = m_owner._0024rsC()._0024GFC();
		if (battleTeamBase == null)
		{
			yield break;
		}
		ControllerId controllerId = battleTeamBase._0024oHA();
		IEnumerable<int> enumerable = m_owner._0024qsC()._0024Sfd(controllerId);
		foreach (int item3 in enumerable)
		{
			yield return item3;
		}
	}

	public override void _0024qQC(IEnumerable<int> _1)
	{
		_0024kn.Clear();
		_0024kn.AddRange(_1);
	}

	protected override int _0024rQC()
	{
		return 0;
	}
}
