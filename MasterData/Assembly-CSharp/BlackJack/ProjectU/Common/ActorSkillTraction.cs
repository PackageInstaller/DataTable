using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillTraction : ActorSkillNonNormalAttackBase
{
	protected int SkillRange => m_conf.FuncParams.get_Item(0);

	protected int TargetRange => m_conf.FuncParams.get_Item(1);

	protected ActorGender? ExceptTargetGender
	{
		get
		{
			if (m_conf.FuncParams.Count > 2 && Enum.IsDefined(typeof(ActorGender), m_conf.FuncParams.get_Item(2)))
			{
				return (ActorGender)m_conf.FuncParams.get_Item(2);
			}
			return null;
		}
	}

	protected int GetBufTargetFilterId
	{
		get
		{
			if (m_conf.FuncParams.Count > 3)
			{
				return m_conf.FuncParams.get_Item(3);
			}
			return 0;
		}
	}

	protected bool IsIncludeFacilitie
	{
		get
		{
			if (m_conf.FuncParams.Count > 4)
			{
				return m_conf.FuncParams.get_Item(4) > 0;
			}
			return false;
		}
	}

	public ActorSkillTraction(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override bool _0024JoC(BattleGrid _1)
	{
		return _0024MOC(m_owner._0024WbC()).Exists((BattleGridInfo4Select battleGridInfo4Select) => battleGridInfo4Select.m_battleGrid == _1);
	}

	public override List<BattleGridInfo4Select> _0024MOC(BattleGrid _1, bool _1 = false, bool _1 = true)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item2 in _0024YgA())
		{
			if (item2 != m_owner && _0024zgA(item2, _1) && (BattleTeamTypeRelationship._0024FyA(item2, m_owner) || m_owner._0024BCC(item2)) && m_owner._0024cCC(item2))
			{
				ActorGender? exceptTargetGender = ExceptTargetGender;
				if ((!exceptTargetGender.HasValue || item2._0024HbC() != exceptTargetGender) && (GetBufTargetFilterId <= 0 || ActorBufTargetFilter._0024VT(m_owner, item2, GetBufTargetFilterId, null, false)))
				{
					list.Add(item2);
				}
			}
		}
		List<Grid2D> list2 = new List<Grid2D>();
		foreach (BattleActorChar item3 in list)
		{
			List<GridOffset> list3 = null;
			list3 = ((!item3._0024LI()) ? SkillFormHelper._0024Cy(SkillFormType.SkillFormType_Square1, null) : SkillFormHelper._0024Cy(SkillFormType.SkillFormType_Square2, null));
			foreach (GridOffset item4 in list3)
			{
				Grid2D item = new Grid2D(item3._0024pbC().m_x + item4.X, item3._0024pbC().m_y + item4.Y);
				if (!list2.Contains(item))
				{
					list2.Add(item);
				}
			}
		}
		IBattleCompMap battleCompMap = ((IBattleCompOwner)_0024TdA())._0024OyC();
		List<BattleGridInfo4Select> list4 = new List<BattleGridInfo4Select>();
		foreach (Grid2D item5 in list2)
		{
			BattleGrid battleGrid = m_env._0024CPC(item5);
			if (battleGrid != null && (!battleCompMap._0024MZc() || m_charOwner._0024xI(battleGrid, battleCompMap)) && (battleGrid._0024jH() == null || battleGrid._0024jH() != m_charOwner) && battleGrid._0024fH(m_charOwner))
			{
				list4.Add(new BattleGridInfo4Select
				{
					m_battleGrid = battleGrid,
					m_selectable = true
				});
			}
		}
		return list4;
	}

	protected List<BattleActorChar> _0024YgA()
	{
		if (IsIncludeFacilitie)
		{
			return m_env._0024JmC()._0024oqC();
		}
		return m_env._0024JmC()._0024NqC();
	}

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		ActionProcessAttackBase actionProcessAttackBase = _0024xOC();
		BattleActorBase owner = m_owner;
		actionProcessAttackBase._0024KZA(owner._0024EbC());
		m_owner._0024zZA(owner, _1._0024dH(), _1: false, actionProcessAttackBase?.m_id ?? 0, 0);
		m_env._0024JmC()._0024dZC(owner as BattleActorChar, _1._0024dH());
		_0024KeA(owner);
		m_charOwner._0024nDC(owner as BattleActorChar);
		m_charOwner._0024NDC(owner._0024EbC());
	}

	private bool _0024zgA(BattleActorBase _1, BattleGrid _1)
	{
		int num = (int)(long)_0024sdA();
		if (SkillRange > 0)
		{
			return _1._0024WbC()._0024cf(_1) <= SkillRange + num;
		}
		SkillFormType skillFormType = m_conf.GridSelectFormType;
		if (skillFormType == SkillFormType.SkillFormType_All)
		{
			return true;
		}
		bool result = false;
		if (num != 0)
		{
			skillFormType = SkillRangeInfoHelper.GetUnCommonSkillSelectFormByAdditionalRange(skillFormType, num);
		}
		ListUsePool<BattleGrid> listUsePool = _0024JEA(_1, skillFormType, null);
		foreach (BattleGrid item in listUsePool)
		{
			if (_1._0024CI(item))
			{
				result = true;
				break;
			}
		}
		listUsePool._0024Hf();
		return result;
	}
}
