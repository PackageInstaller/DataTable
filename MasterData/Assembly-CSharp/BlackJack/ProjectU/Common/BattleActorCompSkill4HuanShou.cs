using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompSkill4HuanShou : BattleActorCompSkill4Char
{
	protected BattleActorCompAction4HuanShou m_compAction4HuanShou;

	public BattleActorCompSkill4HuanShou(IBattleActorCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		m_compAction4HuanShou = ((IBattleActorCharCompOwner)m_owner)._0024RNC() as BattleActorCompAction4HuanShou;
		return true;
	}

	public override bool _0024AdC(int _1, out int _1, List<int> _1 = null)
	{
		if (!base._0024AdC(_1, out _1, _1))
		{
			return false;
		}
		ConfigDataHuanShouSkillInfo configDataHuanShouSkillInfo = ConfigDataLoader.Instance.GetConfigDataHuanShouSkillInfo(_1);
		if (configDataHuanShouSkillInfo != null && m_compAction4HuanShou._0024jz() < configDataHuanShouSkillInfo.SkillActionPoint)
		{
			_1 = 13658;
			return false;
		}
		return true;
	}
}
