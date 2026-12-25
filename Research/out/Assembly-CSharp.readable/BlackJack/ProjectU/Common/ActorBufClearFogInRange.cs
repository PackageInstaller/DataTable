using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufClearFogInRange : ActorBufBase
{
	public ActorBufClearFogInRange(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		_0024sm();
	}

	protected bool _0024Qm()
	{
		return m_confInfo.FuncParams.get_Item(0) > 0;
	}

	protected SkillFormType _0024rm()
	{
		return (SkillFormType)m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024Rm()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected void _0024sm()
	{
		if (!(_0024El() is BattleBase battleBase))
		{
			return;
		}
		List<BattleGrid> list = null;
		if (_0024Qm())
		{
			ActorSkillBase activeSkill = battleBase._0024Wed().ActiveSkill;
			if (activeSkill != null)
			{
				list = activeSkill._0024EEA();
			}
		}
		else
		{
			BattleGrid p = m_owner._0024oGC();
			SkillFormType p2 = _0024rm();
			list = SkillFormHelper._0024Dy(battleBase, p, p2);
		}
		if (list == null || list.Count == 0)
		{
			return;
		}
		int p3 = battleBase._0024jad() + _0024Rm();
		IBattleCompMap battleCompMap = battleBase._0024SDd();
		foreach (BattleGrid item in list)
		{
			battleCompMap._0024hfC(item, p3);
		}
	}
}
