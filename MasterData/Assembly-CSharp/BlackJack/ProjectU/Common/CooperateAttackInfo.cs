using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class CooperateAttackInfo
{
	private readonly int _0024Zv;

	private readonly CooperateAttackEffect _0024aV;

	private readonly List<BattleGrid> _0024AV = new List<BattleGrid>();

	public CooperateAttackInfo(int _1, IEnumerable<BattleGrid> _1, CooperateAttackEffect _1)
	{
		_0024Zv = _1;
		_0024AV.AddRange(_1);
		_0024aV = _1;
	}

	public IEnumerable<BattleGrid> _0024YyA()
	{
		return _0024AV;
	}

	public int _0024zyA()
	{
		return _0024Zv;
	}

	public CooperateAttackEffect _0024ZyA()
	{
		return _0024aV;
	}

	public bool _0024aYA()
	{
		if (_0024aV != CooperateAttackEffect.CooperateAttackEffect_Enhance2Friend)
		{
			return _0024aV == CooperateAttackEffect.CooperateAttackEffect_Enhance2FriendAfterSkill;
		}
		return true;
	}

	public bool _0024AYA()
	{
		if (_0024aV != CooperateAttackEffect.CooperateAttackEffect_Hit2Enemy && _0024aV != CooperateAttackEffect.CooperateAttackEffect_EnhanceAndAttack)
		{
			return _0024aV == CooperateAttackEffect.CooperateAttackEffect_Weak2Enemy;
		}
		return true;
	}
}
