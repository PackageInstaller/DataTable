using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompSkill4HuanShou : BattleActorCompSkill4Char
{
	protected BattleActorCompAction4HuanShou m_compAction4HuanShou;

	public BattleActorCompSkill4HuanShou(IBattleActorCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		m_compAction4HuanShou = ((IBattleActorCharCompOwner)m_owner)._0024ntC() as BattleActorCompAction4HuanShou;
		return true;
	}

	public override bool _0024siC(int p1, out int p2, List<int> p3 = null)
	{
		if (!base._0024siC(p1, out p2, p3))
		{
			return false;
		}
		ConfigDataHuanShouSkillInfo configDataHuanShouSkillInfo = ConfigDataLoader.Instance.GetConfigDataHuanShouSkillInfo(p1);
		if (configDataHuanShouSkillInfo != null && m_compAction4HuanShou._0024Lz() < configDataHuanShouSkillInfo.SkillActionPoint)
		{
			p2 = 13658;
			return false;
		}
		return true;
	}
}
