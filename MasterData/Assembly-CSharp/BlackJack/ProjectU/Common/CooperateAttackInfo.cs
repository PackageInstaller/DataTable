using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class CooperateAttackInfo
{
	private readonly int _0024lV;

	private readonly CooperateAttackEffect _0024LV;

	private readonly List<BattleGrid> _0024mV = new List<BattleGrid>();

	public CooperateAttackInfo(int p1, IEnumerable<BattleGrid> p2, CooperateAttackEffect p3)
	{
		_0024lV = p1;
		_0024mV.AddRange(p2);
		_0024LV = p3;
	}

	public IEnumerable<BattleGrid> _0024SYA()
	{
		return _0024mV;
	}

	public int _0024tYA()
	{
		return _0024lV;
	}

	public CooperateAttackEffect _0024TYA()
	{
		return _0024LV;
	}

	public bool _0024uYA()
	{
		if (_0024LV != CooperateAttackEffect.CooperateAttackEffect_Enhance2Friend)
		{
			return _0024LV == CooperateAttackEffect.CooperateAttackEffect_Enhance2FriendAfterSkill;
		}
		return true;
	}

	public bool _0024UYA()
	{
		if (_0024LV != CooperateAttackEffect.CooperateAttackEffect_Hit2Enemy && _0024LV != CooperateAttackEffect.CooperateAttackEffect_EnhanceAndAttack)
		{
			return _0024LV == CooperateAttackEffect.CooperateAttackEffect_Weak2Enemy;
		}
		return true;
	}
}
