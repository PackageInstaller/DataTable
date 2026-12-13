using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufClearFogInRange : ActorBufBase
{
	public ActorBufClearFogInRange(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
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
			ActorSkillBase activeSkill = battleBase._0024Udd().ActiveSkill;
			if (activeSkill != null)
			{
				list = activeSkill._0024aEA();
			}
		}
		else
		{
			BattleGrid battleGrid = m_owner._0024SFC();
			SkillFormType skillFormType = _0024rm();
			list = SkillFormHelper._0024by(battleBase, battleGrid, skillFormType);
		}
		if (list == null || list.Count == 0)
		{
			return;
		}
		int num = battleBase._0024izC() + _0024Rm();
		IBattleCompMap battleCompMap = battleBase._0024QCd();
		foreach (BattleGrid item in list)
		{
			battleCompMap._0024LeC(item, num);
		}
	}
}
