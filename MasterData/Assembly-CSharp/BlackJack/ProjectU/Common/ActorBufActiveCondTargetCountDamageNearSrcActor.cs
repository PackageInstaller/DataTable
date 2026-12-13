using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondTargetCountDamageNearSrcActor : ActorBufActiveCondWithActionCtx
{
	private readonly int _0024vh;

	private readonly int _0024Vh;

	private readonly int _0024wh;

	public ActorBufActiveCondTargetCountDamageNearSrcActor(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024vh = _1.CondParam1;
		_0024Vh = _1.CondParam2;
		_0024wh = _1.CondParam3;
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		if (!base._0024EkC(_1))
		{
			return false;
		}
		FightCtx fightCtx = _0024tj();
		if (fightCtx.ActiveSkillAttackInfo == null)
		{
			return false;
		}
		BattleActorChar battleActorChar = ((_1._0024bl() != null) ? _1._0024bl() : _1._0024al());
		List<BattleActorBase> list = new List<BattleActorBase>();
		foreach (AttackEffectInfo item in fightCtx.ActiveSkillAttackInfo._0024wyA())
		{
			if (item.m_damageInfo != null && item.m_damageInfo.AllDamage != 0 && item.m_destActor != null && item.m_destActor._0024tFC()._0024Cf(battleActorChar._0024tFC()) <= _0024Vh && (_0024wh == 0 || ActorBufTargetFilter._0024vT(_1._0024al(), item.m_destActor, _0024wh, _1)) && !list.Contains(item.m_destActor))
			{
				list.Add(item.m_destActor);
			}
		}
		return list.Count >= _0024vh;
	}
}
