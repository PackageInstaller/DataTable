using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class CooperateAttackInfo
{
	private readonly int _0024wv;

	private readonly CooperateAttackEffect _0024Wv;

	private readonly List<BattleGrid> _0024xv = new List<BattleGrid>();

	public CooperateAttackInfo(int _1, IEnumerable<BattleGrid> _1, CooperateAttackEffect _1)
	{
		_0024wv = _1;
		_0024xv.AddRange(_1);
		_0024Wv = _1;
	}

	public IEnumerable<BattleGrid> _0024xyA()
	{
		return _0024xv;
	}

	public int _0024XyA()
	{
		return _0024wv;
	}

	public CooperateAttackEffect _0024yyA()
	{
		return _0024Wv;
	}

	public bool _0024YyA()
	{
		if (_0024Wv != CooperateAttackEffect.CooperateAttackEffect_Enhance2Friend)
		{
			return _0024Wv == CooperateAttackEffect.CooperateAttackEffect_Enhance2FriendAfterSkill;
		}
		return true;
	}

	public bool _0024zyA()
	{
		if (_0024Wv != CooperateAttackEffect.CooperateAttackEffect_Hit2Enemy && _0024Wv != CooperateAttackEffect.CooperateAttackEffect_EnhanceAndAttack)
		{
			return _0024Wv == CooperateAttackEffect.CooperateAttackEffect_Weak2Enemy;
		}
		return true;
	}
}
