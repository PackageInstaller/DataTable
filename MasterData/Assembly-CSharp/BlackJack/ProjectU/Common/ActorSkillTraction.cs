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

	public ActorSkillTraction(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	protected override bool _0024fTC(BattleGrid p1)
	{
		return _0024juC(m_owner._0024oGC()).Exists((BattleGridInfo4Select battleGridInfo4Select) => battleGridInfo4Select.m_battleGrid == p1);
	}

	public override List<BattleGridInfo4Select> _0024juC(BattleGrid p1, bool p2 = false, bool p3 = true)
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item2 in _0024kGA())
		{
			if (item2 != m_owner && _0024KGA(item2, p1) && (BattleTeamTypeRelationship._0024bYA(item2, m_owner) || m_owner._0024tHC(item2)) && m_owner._0024THC(item2))
			{
				ActorGender? exceptTargetGender = ExceptTargetGender;
				if ((!exceptTargetGender.HasValue || item2._0024zgC() != exceptTargetGender) && (GetBufTargetFilterId <= 0 || ActorBufTargetFilter._0024vx(m_owner, item2, GetBufTargetFilterId, null, p5: false)))
				{
					list.Add(item2);
				}
			}
		}
		List<Grid2D> list2 = new List<Grid2D>();
		foreach (BattleActorChar item3 in list)
		{
			List<GridOffset> list3 = null;
			list3 = ((!item3._0024LI()) ? SkillFormHelper._0024Ey(SkillFormType.SkillFormType_Square1, null) : SkillFormHelper._0024Ey(SkillFormType.SkillFormType_Square2, null));
			foreach (GridOffset item4 in list3)
			{
				Grid2D item = new Grid2D(item3._0024GGC().m_x + item4.X, item3._0024GGC().m_y + item4.Y);
				if (!list2.Contains(item))
				{
					list2.Add(item);
				}
			}
		}
		IBattleCompMap battleCompMap = ((IBattleCompOwner)_0024wdA())._0024SDd();
		List<BattleGridInfo4Select> list4 = new List<BattleGridInfo4Select>();
		foreach (Grid2D item5 in list2)
		{
			BattleGrid battleGrid = m_env._0024ZUC(item5);
			if (battleGrid != null && (!battleCompMap._0024DfC() || m_charOwner._0024xI(battleGrid, battleCompMap)) && (battleGrid._0024JH() == null || battleGrid._0024JH() != m_charOwner) && battleGrid._0024FH(m_charOwner))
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

	protected List<BattleActorChar> _0024kGA()
	{
		if (IsIncludeFacilitie)
		{
			return m_env._0024ERC()._0024rVC();
		}
		return m_env._0024ERC()._0024QVC();
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		ActionProcessAttackBase actionProcessAttackBase = _0024TuC();
		BattleActorBase owner = m_owner;
		actionProcessAttackBase._0024Qab(owner._0024wgC());
		m_owner._0024fAb(owner, p1._0024DH(), p4: false, actionProcessAttackBase?.m_id ?? 0, 0);
		m_env._0024ERC()._0024hfd(owner as BattleActorChar, p1._0024DH());
		_0024neA(owner);
		m_charOwner._0024EjC(owner as BattleActorChar);
		m_charOwner._0024fjC(owner._0024wgC());
	}

	private bool _0024KGA(BattleActorBase p1, BattleGrid p2)
	{
		int num = (int)(long)_0024UdA();
		int num2 = (int)(long)_0024VdA();
		if (SkillRange > 0)
		{
			int num3 = SkillRange + num;
			if (num2 > 0)
			{
				num3 = Math.Min(num3, num2 - 1);
			}
			return p1._0024oGC()._0024Cf(p2) <= num3;
		}
		SkillFormType skillFormType = m_conf.GridSelectFormType;
		bool result = false;
		if (num != 0)
		{
			skillFormType = SkillRangeInfoHelper.GetUnCommonSkillSelectFormByAdditionalRange(skillFormType, num);
		}
		if (num2 > 0)
		{
			int p3 = 0;
			skillFormType = SkillRangeInfoHelper.GetSkillSelectFormByFixedSelectRange(skillFormType, num2, ref p3);
		}
		if (skillFormType == SkillFormType.SkillFormType_All)
		{
			return true;
		}
		ListUsePool<BattleGrid> listUsePool = _0024mEA(p2, skillFormType, null);
		foreach (BattleGrid item in listUsePool)
		{
			if (p1._0024CI(item))
			{
				result = true;
				break;
			}
		}
		listUsePool._0024if();
		return result;
	}
}
