using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompSkill4Char(IBattleActorCompOwner p1) : BattleActorCompSkill(p1), IBattleActorCompSkill4Char, IBattleActorSkill4Char, IBattleActorSkill, IBattleActorCompSkill, IBattleActorComp, ICommonActorComp
{
	protected new IBattleActorCompEventPipe m_compEventPipe;

	protected IBattleActorCompCharCtx m_compCharCtx;

	protected ActorSkillNormalAttackBase m_normalSkill;

	protected List<BattleGridInfo4Attack> m_allAttackGrids = new List<BattleGridInfo4Attack>(32);

	private static readonly List<SkillFuncType> _0024lL = new List<SkillFuncType>
	{
		SkillFuncType.SkillFuncType_Teleport,
		SkillFuncType.SkillFuncType_TeleportFacilitie,
		SkillFuncType.SkillFuncType_SummonOnTwoPos,
		SkillFuncType.SkillFuncType_AttachBufOnTwoPos,
		SkillFuncType.SkillFuncType_PurchaseItem,
		SkillFuncType.SkillFuncType_TeleportAndCastDirSkill,
		SkillFuncType.SkillFuncType_TeleportAndSummonRush,
		SkillFuncType.SkillFuncType_DoubleNonNormal,
		SkillFuncType.SkillFuncType_DivertBufBetweenTwoSelect,
		SkillFuncType.SkillFuncType_SummonFacilitieOnTwoPos,
		SkillFuncType.SkillFuncType_SelectTargetAndDir,
		SkillFuncType.SkillFuncType_SelectTargetAndDirWithOtherCharacter,
		SkillFuncType.SkillFuncType_DisplaceToFacilitie,
		SkillFuncType.SkillFuncType_NorNormalLine
	};

	private static readonly List<BufFuncType> _0024LL = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_DamageByTargetLocationAfterOtherCastSkill,
		BufFuncType.BufFuncType_DamageByFixedLocationAfterOtherCastSkill,
		BufFuncType.BufFuncType_DamageByTargetLocationWithSwitchAfterOtherCastSkill
	};

	public override bool _0024coC()
	{
		m_compBufContainer = ((IBattleActorCharCompOwner)m_owner)._0024stC();
		m_compEventPipe = m_owner._0024ptC();
		if (!_0024tX())
		{
			DebugUtility._0024WDb("CreateNormalSkill fail");
			return false;
		}
		if (!base._0024coC())
		{
			return false;
		}
		return true;
	}

	private bool _0024tX()
	{
		int num = m_owner._0024VHd()._0024fiC();
		if (num == 0)
		{
			return true;
		}
		if (ConfigDataLoader.Instance.GetConfigDataSkillInfo(num) == null)
		{
			DebugUtility._0024WDb("normalSkillId:{0} not exist", num);
			return false;
		}
		m_normalSkill = ActorSkillFactory._0024CFA(num, m_owner._0024StC()) as ActorSkillNormalAttackBase;
		m_skills.Add(m_normalSkill);
		return true;
	}

	public override bool _0024siC(int p1, out int p2, List<int> p3 = null)
	{
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			p2 = 0;
			return true;
		}
		if (!base._0024siC(p1, out p2, p3))
		{
			return false;
		}
		if (m_compBasicCtx._0024eGC() && m_compBasicCtx._0024EGC().Count == 0)
		{
			p2 = 1022;
			return false;
		}
		if (m_compBufContainer._0024xQC())
		{
			p2 = 1023;
			return false;
		}
		return true;
	}

	public ActorSkillBase _0024RJC(int p1, ActorBufBase p2)
	{
		bool flag = p2._0024VlC();
		PropertiesCache propertiesCache = null;
		if (flag)
		{
			propertiesCache = p2._0024xl();
			if (propertiesCache == null && m_normalSkill != null)
			{
				propertiesCache = m_normalSkill._0024yCA();
			}
			if (p2._0024wlC() && p2._0024yl() != null)
			{
				propertiesCache = p2._0024yl();
			}
		}
		FakeSkillEnv p3 = new FakeSkillEnv((BattleActorChar)m_owner, propertiesCache, flag);
		ActorSkillBase actorSkillBase = ActorSkillFactory._0024CFA(p1, p3);
		actorSkillBase._0024nCA(p2._0024wK());
		actorSkillBase.SrcBufActor = p2._0024bl();
		actorSkillBase.DirectSrcBuf = p2;
		return actorSkillBase;
	}

	public BattleActorChar _0024sJC(BattleActorBase p1)
	{
		if (p1 == null)
		{
			return null;
		}
		BattleActorChar result = null;
		int num = int.MaxValue;
		int num2 = int.MaxValue;
		int num3 = int.MaxValue;
		BattleActorBase battleActorBase = (BattleActorBase)m_owner;
		foreach (BattleActorChar item in m_owner._0024OtC()._0024QVC())
		{
			if (item == battleActorBase || !BattleTeamTypeRelationship._0024BYA(item._0024BGC(), battleActorBase._0024BGC()) || item._0024ti())
			{
				continue;
			}
			foreach (ActorBufCooperateAttack item2 in item._0024qhC(ActorSkillBase.CooperateAttackBufFuncTypes))
			{
				if (item2 == null || !item2._0024SLC())
				{
					continue;
				}
				bool flag = item2._0024Vm();
				bool flag2 = item2._0024wm();
				bool? flag3 = null;
				if (flag2)
				{
					if (item2._0024Xm(p1._0024oGC()))
					{
						flag3 = false;
					}
				}
				else if (flag && item2._0024Xm(battleActorBase._0024oGC()))
				{
					flag3 = true;
				}
				if (!flag3.HasValue || item2.Priority >= num3)
				{
					continue;
				}
				if (num3 != item2.Priority)
				{
					num = int.MaxValue;
					num2 = int.MaxValue;
				}
				num3 = item2.Priority;
				if (flag3.Value)
				{
					int num4 = Grid2D._0024gFb(battleActorBase._0024GGC(), item._0024GGC());
					if (num4 < num)
					{
						num = num4;
						result = item2._0024al();
						num2 = Grid2D._0024gFb(item._0024GGC(), p1._0024GGC());
					}
					else if (num4 == num)
					{
						int num5 = Grid2D._0024gFb(item._0024GGC(), p1._0024GGC());
						if (num5 < num2)
						{
							num2 = num5;
							result = item2._0024al();
						}
					}
				}
				else
				{
					int num6 = Grid2D._0024gFb(p1._0024GGC(), item._0024GGC());
					if (num6 < num2)
					{
						num2 = num6;
						result = item2._0024al();
					}
				}
			}
		}
		return result;
	}

	public BattleActorChar _0024SJC(BattleActorBase p1, bool p2)
	{
		if (p1 == null)
		{
			return null;
		}
		BattleActorChar result = null;
		int num = int.MaxValue;
		int num2 = int.MaxValue;
		int num3 = int.MaxValue;
		BattleActorBase battleActorBase = (BattleActorBase)m_owner;
		foreach (BattleActorChar item in m_owner._0024OtC()._0024QVC())
		{
			if (item == battleActorBase || !BattleTeamTypeRelationship._0024BYA(item._0024BGC(), battleActorBase._0024BGC()) || item._0024ti())
			{
				continue;
			}
			foreach (ActorBufCooperateAttack item2 in item._0024qhC(ActorSkillBase.CooperateAttackBufFuncTypes))
			{
				if (item2 == null || !item2._0024SLC())
				{
					continue;
				}
				bool flag = item2._0024Vm();
				bool flag2 = item2._0024wm();
				if ((p2 && (!flag | flag2)) || (!p2 && !flag2) || ((!p2 || !item2._0024Xm(battleActorBase._0024oGC())) && (p2 || !item2._0024Xm(p1._0024oGC()))) || item2.Priority >= num3)
				{
					continue;
				}
				if (num3 != item2.Priority)
				{
					num = int.MaxValue;
					num2 = int.MaxValue;
				}
				num3 = item2.Priority;
				if (p2)
				{
					int num4 = Grid2D._0024gFb(battleActorBase._0024GGC(), item._0024GGC());
					if (num4 < num)
					{
						num = num4;
						result = item2._0024al();
						num2 = Grid2D._0024gFb(item._0024GGC(), p1._0024GGC());
					}
					else if (num4 == num)
					{
						int num5 = Grid2D._0024gFb(item._0024GGC(), p1._0024GGC());
						if (num5 < num2)
						{
							num2 = num5;
							result = item2._0024al();
						}
					}
				}
				else
				{
					int num6 = Grid2D._0024gFb(p1._0024GGC(), item._0024GGC());
					if (num6 < num2)
					{
						num2 = num6;
						result = item2._0024al();
					}
				}
			}
		}
		return result;
	}

	public BattleActorChar _0024TX(BattleActorBase p1)
	{
		if (p1 == null)
		{
			return null;
		}
		BattleActorChar result = null;
		BattleActorBase battleActorBase = (BattleActorBase)m_owner;
		foreach (BattleActorChar item in m_owner._0024OtC()._0024QVC())
		{
			if (!BattleTeamTypeRelationship._0024BYA(item._0024BGC(), battleActorBase._0024BGC()))
			{
				continue;
			}
			foreach (ActorBufDamageByTargetLocationAfterOtherCastSkill item2 in item._0024qhC(_0024LL))
			{
				if (item2 != null)
				{
					if (item == battleActorBase && !item2._0024DmC())
					{
						break;
					}
					if (!item2._0024Ol() && !item2._0024pl() && !item2._0024Pl() && item2._0024cN(p1 as BattleActorChar))
					{
						result = item;
					}
				}
			}
		}
		return result;
	}

	public CooperateAttackInfo _0024tJC()
	{
		ActorBufCooperateAttack actorBufCooperateAttack = null;
		foreach (ActorBufCooperateAttack item in m_compBufContainer._0024qhC(ActorSkillBase.CooperateAttackBufFuncTypes))
		{
			if (item != null && item._0024SLC())
			{
				actorBufCooperateAttack = item;
				break;
			}
		}
		if (actorBufCooperateAttack != null)
		{
			return new CooperateAttackInfo(actorBufCooperateAttack.SkillId, actorBufCooperateAttack._0024ym(), actorBufCooperateAttack.Effect);
		}
		return null;
	}

	public BattleActorChar _0024TJC(BattleActorChar p1, ActorSkillBase p2, out ActorBufCooperateBase p3)
	{
		m_env._0024mgd(null);
		BattleActorChar battleActorChar = (BattleActorChar)m_owner;
		if (p1 == null || battleActorChar == null)
		{
			p3 = null;
			return null;
		}
		if (p1._0024xhC(FightLogicFlag.FightLogicFlag_IgnoreProtect))
		{
			p3 = null;
			return null;
		}
		if (battleActorChar._0024xhC(FightLogicFlag.FightLogicFlag_UnableToBeProtected))
		{
			p3 = null;
			return null;
		}
		BattleActorChar battleActorChar2 = _0024uX(p1, p2, out p3);
		if (battleActorChar2 == null)
		{
			battleActorChar2 = _0024UX<ActorBufCooperateDefend>(p1, p2, BufFuncType.BufFuncType_CooperateDefend, out p3);
		}
		if (battleActorChar2 == null)
		{
			p3 = null;
		}
		return battleActorChar2;
	}

	protected BattleActorChar _0024uX(BattleActorChar p1, ActorSkillBase p2, out ActorBufCooperateBase p3)
	{
		BattleActorChar battleActorChar = (BattleActorChar)m_owner;
		BattleActorChar battleActorChar2 = null;
		p3 = null;
		int num = int.MaxValue;
		int num2 = int.MaxValue;
		foreach (ActorBufExclusiveCooperateDefend item in battleActorChar._0024ohC<ActorBufExclusiveCooperateDefend>(BufFuncType.BufFuncType_ExclusiveCooperateDefend))
		{
			if (!item._0024WlC() || !item._0024SLC() || !item._0024Ym(p2))
			{
				continue;
			}
			BattleActorChar battleActorChar3 = item._0024bl();
			if (battleActorChar3 != battleActorChar && BattleTeamTypeRelationship._0024BYA(battleActorChar3._0024BGC(), battleActorChar._0024BGC()) && !battleActorChar3._0024xhC(FightLogicFlag.FightLogicFlag_ProtectDisable) && item._0024Xm(battleActorChar3._0024oGC()) && battleActorChar3._0024gkC(battleActorChar._0024oGC()))
			{
				int num3 = Grid2D._0024gFb(battleActorChar._0024GGC(), battleActorChar3._0024GGC());
				if (num3 < num)
				{
					num = num3;
					battleActorChar2 = battleActorChar3;
					p3 = item;
					num2 = Grid2D._0024gFb(battleActorChar3._0024GGC(), p1._0024GGC());
				}
				else if (num3 == num && Grid2D._0024gFb(battleActorChar3._0024GGC(), p1._0024GGC()) < num2)
				{
					battleActorChar2 = battleActorChar3;
					p3 = item;
				}
			}
		}
		if (battleActorChar2 != null && p3 != null)
		{
			m_env._0024mgd(battleActorChar2);
			return battleActorChar2;
		}
		return null;
	}

	protected BattleActorChar _0024UX<T>(BattleActorChar p1, ActorSkillBase p2, BufFuncType p3, out ActorBufCooperateBase p4) where T : ActorBufBase
	{
		BattleActorChar battleActorChar = (BattleActorChar)m_owner;
		BattleActorChar battleActorChar2 = null;
		p4 = null;
		int num = int.MaxValue;
		int num2 = int.MaxValue;
		foreach (BattleActorChar item in m_owner._0024OtC()._0024QVC())
		{
			if (item == null || item == battleActorChar || !BattleTeamTypeRelationship._0024BYA(item._0024BGC(), battleActorChar._0024BGC()) || item._0024xhC(FightLogicFlag.FightLogicFlag_ProtectDisable))
			{
				continue;
			}
			foreach (T item2 in item._0024ohC<T>(p3))
			{
				if (item2._0024WlC() && item2 is ActorBufCooperateDefend actorBufCooperateDefend && actorBufCooperateDefend._0024SLC() && actorBufCooperateDefend._0024Ym(p2) && actorBufCooperateDefend._0024Xm(battleActorChar._0024oGC()) && item._0024gkC(battleActorChar._0024oGC()))
				{
					int num3 = Grid2D._0024gFb(battleActorChar._0024GGC(), item._0024GGC());
					if (num3 < num)
					{
						num = num3;
						battleActorChar2 = actorBufCooperateDefend._0024al();
						p4 = actorBufCooperateDefend;
						num2 = Grid2D._0024gFb(item._0024GGC(), p1._0024GGC());
					}
					else if (num3 == num && Grid2D._0024gFb(item._0024GGC(), p1._0024GGC()) < num2)
					{
						battleActorChar2 = actorBufCooperateDefend._0024al();
						p4 = actorBufCooperateDefend;
					}
				}
			}
		}
		if (battleActorChar2 != null && p4 != null)
		{
			m_env._0024mgd(battleActorChar2);
			return battleActorChar2;
		}
		return null;
	}

	public void _0024uJC(int p1)
	{
		int num = m_normalSkill._0024wtC();
		if (num == p1)
		{
			return;
		}
		ActorSkillNormalAttackBase p2 = (m_normalSkill = ActorSkillFactory._0024CFA(p1, m_owner._0024StC()) as ActorSkillNormalAttackBase);
		for (int i = 0; i < m_skills.Count; i++)
		{
			if (m_skills.get_Item(i)._0024wtC() == num)
			{
				_0024JX(i, p2);
				break;
			}
		}
	}

	public ActorSkillNormalAttackBase _0024MJC()
	{
		return m_normalSkill;
	}

	public List<BattleGridInfo4Select> _0024nJC(Grid2D p1)
	{
		return _0024oJC(p1, m_normalSkill);
	}

	public List<BattleGridInfo4Attack> _0024NJC(Grid2D p1)
	{
		return _0024OJC(p1, m_normalSkill);
	}

	public List<BattleGridInfo4Select> _0024oJC(Grid2D p1, ActorSkillBase p2)
	{
		if (p2 == null)
		{
			return EnumerableEmptyRefs.Empty4SelGridLst;
		}
		return p2._0024juC(m_env._0024vFd(p1));
	}

	public List<BattleGridInfo4Attack> _0024OJC(Grid2D p1, ActorSkillBase p2)
	{
		List<BattleGridInfo4Attack> allAttackGrids = m_allAttackGrids;
		allAttackGrids.Clear();
		foreach (BattleGridInfo4Select item in _0024oJC(p1, p2))
		{
			foreach (BattleGridInfo4Attack item2 in p2._0024gTC(item.m_battleGrid))
			{
				if (!allAttackGrids.Contains(item2))
				{
					allAttackGrids.Add(item2);
				}
			}
		}
		return allAttackGrids;
	}

	public override ActorSkillBase _0024piC(int p1)
	{
		if (m_normalSkill != null && p1 == m_normalSkill._0024wtC())
		{
			return m_normalSkill;
		}
		return base._0024piC(p1);
	}

	public override bool _0024QrC()
	{
		return m_compBufContainer._0024XQC();
	}

	public bool _0024DRC(int p1, ref Grid2D p2)
	{
		ActorSkillBase actorSkillBase = _0024piC(p1);
		if (actorSkillBase == null)
		{
			return false;
		}
		if (_0024lL.ContainsForSkillFuncType(actorSkillBase._0024lCA()))
		{
			return false;
		}
		foreach (ActorBufDirectionalChaos item in m_compBufContainer._0024NhC<ActorBufDirectionalChaos>(BufFuncType.BufFuncType_DirectionalChaos))
		{
			if (!item._0024bo())
			{
				continue;
			}
			BattleGrid p3 = m_owner._0024QtC()._0024oGC();
			List<BattleGridInfo4Select> list = actorSkillBase._0024juC(p3);
			List<Grid2D> list2 = new List<Grid2D>();
			foreach (BattleGridInfo4Select item2 in list)
			{
				if (item2.m_selectable && item2.m_battleGrid != null)
				{
					list2.Add(item2.m_battleGrid._0024DH());
				}
			}
			if (list2.Count > 0)
			{
				int index = m_owner._0024OtC()._0024Rgd(list2.Count);
				Grid2D p4 = p2;
				p2 = list2.get_Item(index);
				BattleGrid p5 = m_owner._0024OtC()._0024vFd(p2);
				List<BattleGridInfo4Attack> p6 = actorSkillBase._0024gTC(p5);
				m_owner._0024OtC()._0024mbb(p2, p4, (BattleActorBase)m_owner, actorSkillBase, p6);
				return true;
			}
		}
		return false;
	}

	public bool _0024eRC(int p1, ref Grid2D p2)
	{
		ActorSkillBase actorSkillBase = _0024piC(p1);
		if (actorSkillBase == null)
		{
			return false;
		}
		if (actorSkillBase._0024HEA() != SkillFormType.SkillFormType_Dir)
		{
			return false;
		}
		BattleActorChar battleActorChar = (BattleActorChar)m_owner;
		if (battleActorChar == null)
		{
			return false;
		}
		if (!battleActorChar._0024LI())
		{
			return false;
		}
		Grid2D p3 = battleActorChar._0024GGC();
		Grid2D? grid2D = battleActorChar._0024HGC(p2)._0024gf();
		if (!grid2D.HasValue)
		{
			return false;
		}
		p2 = Grid2D._0024kFb(p3, grid2D.Value);
		return true;
	}

	public override int _0024fiC()
	{
		if (m_normalSkill != null)
		{
			return m_normalSkill._0024wtC();
		}
		return base._0024fiC();
	}

	public override void _0024dIC()
	{
		base._0024dIC();
		m_useableSkills.Add(_0024MJC());
	}

	protected override void _0024RrC(ISkill p1, ISkill p2)
	{
		if (p1 == m_normalSkill)
		{
			if (!(p2 is ActorSkillNormalAttackBase))
			{
				DebugUtility._0024WDb("BattleActorCompSkill4Char::OnSkillSwap srcSkill:{0} is normal, but destSkill:{1} is not", p1._0024wtC(), p2._0024wtC());
				return;
			}
			m_normalSkill = p2 as ActorSkillNormalAttackBase;
		}
		p1._0024DTC(p2);
		base._0024RrC(p1, p2);
	}
}
