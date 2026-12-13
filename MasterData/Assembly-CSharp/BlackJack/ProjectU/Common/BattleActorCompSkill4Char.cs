using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompSkill4Char(IBattleActorCompOwner _1) : BattleActorCompSkill(_1), IBattleActorCompSkill4Char, IBattleActorSkill4Char, IBattleActorSkill, IBattleActorCompSkill, IBattleActorComp, ICommonActorComp
{
	protected new IBattleActorCompEventPipe m_compEventPipe;

	protected IBattleActorCompCharCtx m_compCharCtx;

	protected ActorSkillNormalAttackBase m_normalSkill;

	protected List<BattleGridInfo4Attack> m_allAttackGrids = new List<BattleGridInfo4Attack>(32);

	private static readonly List<SkillFuncType> _0024KL = new List<SkillFuncType>
	{
		SkillFuncType.SkillFuncType_Teleport,
		SkillFuncType.SkillFuncType_TeleportFacilitie,
		SkillFuncType.SkillFuncType_SummonOnTwoPos,
		SkillFuncType.SkillFuncType_AttachBufOnTwoPos,
		SkillFuncType.SkillFuncType_PurchaseItem,
		SkillFuncType.SkillFuncType_TeleportAndCastDirSkill,
		SkillFuncType.SkillFuncType_TeleportAndSummonRush,
		SkillFuncType.SkillFuncType_DoubleNonNormal,
		SkillFuncType.SkillFuncType_SummonFacilitieOnTwoPos,
		SkillFuncType.SkillFuncType_SelectTargetAndDir,
		SkillFuncType.SkillFuncType_DisplaceToFacilitie,
		SkillFuncType.SkillFuncType_NorNormalLine
	};

	private static readonly List<BufFuncType> _0024lL = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_DamageByTargetLocationAfterOtherCastSkill,
		BufFuncType.BufFuncType_DamageByFixedLocationAfterOtherCastSkill,
		BufFuncType.BufFuncType_DamageByTargetLocationWithSwitchAfterOtherCastSkill
	};

	public override bool _0024DnC()
	{
		m_compBufContainer = ((IBattleActorCharCompOwner)m_owner)._0024TsC();
		m_compEventPipe = m_owner._0024QsC();
		if (!_0024QX())
		{
			DebugUtility._0024rdb("CreateNormalSkill fail");
			return false;
		}
		if (!base._0024DnC())
		{
			return false;
		}
		return true;
	}

	private bool _0024QX()
	{
		int num = m_owner._0024TGd()._0024jhC();
		if (num == 0)
		{
			return true;
		}
		if (ConfigDataLoader.Instance.GetConfigDataSkillInfo(num) == null)
		{
			DebugUtility._0024rdb("normalSkillId:{0} not exist", num);
			return false;
		}
		m_normalSkill = ActorSkillFactory._0024xfA(num, m_owner._0024usC()) as ActorSkillNormalAttackBase;
		m_skills.Add(m_normalSkill);
		return true;
	}

	public override bool _0024whC(int _1, out int _1, List<int> _1 = null)
	{
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			_1 = 0;
			return true;
		}
		if (!base._0024whC(_1, out _1, _1))
		{
			return false;
		}
		if (m_compBasicCtx._0024IFC() && m_compBasicCtx._0024jFC().Count == 0)
		{
			_1 = 1022;
			return false;
		}
		if (m_compBufContainer._0024YPC())
		{
			_1 = 1023;
			return false;
		}
		return true;
	}

	public ActorSkillBase _0024VIC(int _1, ActorBufBase _1)
	{
		bool flag = _1._0024ykC();
		PropertiesCache propertiesCache = null;
		if (flag)
		{
			propertiesCache = _1._0024xl();
			if (propertiesCache == null && m_normalSkill != null)
			{
				propertiesCache = m_normalSkill._0024tCA();
			}
			if (_1._0024YkC() && _1._0024yl() != null)
			{
				propertiesCache = _1._0024yl();
			}
		}
		FakeSkillEnv fakeSkillEnv = new FakeSkillEnv((BattleActorChar)m_owner, propertiesCache, flag);
		ActorSkillBase actorSkillBase = ActorSkillFactory._0024xfA(_1, fakeSkillEnv);
		actorSkillBase._0024iCA(_1._0024wK());
		actorSkillBase.SrcBufActor = _1._0024bl();
		actorSkillBase.DirectSrcBuf = _1;
		return actorSkillBase;
	}

	public BattleActorChar _0024wIC(BattleActorBase _1)
	{
		if (_1 == null)
		{
			return null;
		}
		BattleActorChar result = null;
		int num = int.MaxValue;
		int num2 = int.MaxValue;
		int num3 = int.MaxValue;
		BattleActorBase battleActorBase = (BattleActorBase)m_owner;
		foreach (BattleActorChar item in m_owner._0024qsC()._0024qUC())
		{
			if (item == battleActorBase || !BattleTeamTypeRelationship._0024HyA(item._0024gFC(), battleActorBase._0024gFC()) || item._0024ti())
			{
				continue;
			}
			foreach (ActorBufCooperateAttack item2 in item._0024ugC(ActorSkillBase.CooperateAttackBufFuncTypes))
			{
				if (item2 == null || !item2._0024vKC())
				{
					continue;
				}
				bool flag = item2._0024Vm();
				bool flag2 = item2._0024wm();
				bool? flag3 = null;
				if (flag2)
				{
					if (item2._0024Xm(_1._0024SFC()))
					{
						flag3 = false;
					}
				}
				else if (flag && item2._0024Xm(battleActorBase._0024SFC()))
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
					int num4 = Grid2D._0024afb(battleActorBase._0024lFC(), item._0024lFC());
					if (num4 < num)
					{
						num = num4;
						result = item2._0024al();
						num2 = Grid2D._0024afb(item._0024lFC(), _1._0024lFC());
					}
					else if (num4 == num)
					{
						int num5 = Grid2D._0024afb(item._0024lFC(), _1._0024lFC());
						if (num5 < num2)
						{
							num2 = num5;
							result = item2._0024al();
						}
					}
				}
				else
				{
					int num6 = Grid2D._0024afb(_1._0024lFC(), item._0024lFC());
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

	public BattleActorChar _0024WIC(BattleActorBase _1, bool _1)
	{
		if (_1 == null)
		{
			return null;
		}
		BattleActorChar result = null;
		int num = int.MaxValue;
		int num2 = int.MaxValue;
		int num3 = int.MaxValue;
		BattleActorBase battleActorBase = (BattleActorBase)m_owner;
		foreach (BattleActorChar item in m_owner._0024qsC()._0024qUC())
		{
			if (item == battleActorBase || !BattleTeamTypeRelationship._0024HyA(item._0024gFC(), battleActorBase._0024gFC()) || item._0024ti())
			{
				continue;
			}
			foreach (ActorBufCooperateAttack item2 in item._0024ugC(ActorSkillBase.CooperateAttackBufFuncTypes))
			{
				if (item2 == null || !item2._0024vKC())
				{
					continue;
				}
				bool flag = item2._0024Vm();
				bool flag2 = item2._0024wm();
				if ((_1 && (!flag | flag2)) || (!_1 && !flag2) || ((!_1 || !item2._0024Xm(battleActorBase._0024SFC())) && (_1 || !item2._0024Xm(_1._0024SFC()))) || item2.Priority >= num3)
				{
					continue;
				}
				if (num3 != item2.Priority)
				{
					num = int.MaxValue;
					num2 = int.MaxValue;
				}
				num3 = item2.Priority;
				if (_1)
				{
					int num4 = Grid2D._0024afb(battleActorBase._0024lFC(), item._0024lFC());
					if (num4 < num)
					{
						num = num4;
						result = item2._0024al();
						num2 = Grid2D._0024afb(item._0024lFC(), _1._0024lFC());
					}
					else if (num4 == num)
					{
						int num5 = Grid2D._0024afb(item._0024lFC(), _1._0024lFC());
						if (num5 < num2)
						{
							num2 = num5;
							result = item2._0024al();
						}
					}
				}
				else
				{
					int num6 = Grid2D._0024afb(_1._0024lFC(), item._0024lFC());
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

	public BattleActorChar _0024rX(BattleActorBase _1)
	{
		if (_1 == null)
		{
			return null;
		}
		BattleActorChar result = null;
		BattleActorBase battleActorBase = (BattleActorBase)m_owner;
		foreach (BattleActorChar item in m_owner._0024qsC()._0024qUC())
		{
			if (!BattleTeamTypeRelationship._0024HyA(item._0024gFC(), battleActorBase._0024gFC()))
			{
				continue;
			}
			foreach (ActorBufDamageByTargetLocationAfterOtherCastSkill item2 in item._0024ugC(_0024lL))
			{
				if (item2 != null)
				{
					if (item == battleActorBase && !item2._0024glC())
					{
						break;
					}
					if (!item2._0024Ol() && !item2._0024pl() && !item2._0024Pl() && item2._0024cN(_1 as BattleActorChar))
					{
						result = item;
					}
				}
			}
		}
		return result;
	}

	public CooperateAttackInfo _0024xIC()
	{
		ActorBufCooperateAttack actorBufCooperateAttack = null;
		foreach (ActorBufCooperateAttack item in m_compBufContainer._0024ugC(ActorSkillBase.CooperateAttackBufFuncTypes))
		{
			if (item != null && item._0024vKC())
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

	public BattleActorChar _0024XIC(BattleActorChar _1, ActorSkillBase _1, out ActorBufCooperateBase _1)
	{
		m_env._0024kfd(null);
		BattleActorChar battleActorChar = (BattleActorChar)m_owner;
		if (_1 == null || battleActorChar == null)
		{
			_1 = null;
			return null;
		}
		if (_1._0024bGC(FightLogicFlag.FightLogicFlag_IgnoreProtect))
		{
			_1 = null;
			return null;
		}
		if (battleActorChar._0024bGC(FightLogicFlag.FightLogicFlag_UnableToBeProtected))
		{
			_1 = null;
			return null;
		}
		BattleActorChar battleActorChar2 = _0024RX(_1, _1, out _1);
		if (battleActorChar2 == null)
		{
			battleActorChar2 = _0024sX<ActorBufCooperateDefend>(_1, _1, BufFuncType.BufFuncType_CooperateDefend, out _1);
		}
		if (battleActorChar2 == null)
		{
			_1 = null;
		}
		return battleActorChar2;
	}

	protected BattleActorChar _0024RX(BattleActorChar _1, ActorSkillBase _1, out ActorBufCooperateBase _1)
	{
		BattleActorChar battleActorChar = (BattleActorChar)m_owner;
		BattleActorChar battleActorChar2 = null;
		_1 = null;
		int num = int.MaxValue;
		int num2 = int.MaxValue;
		foreach (ActorBufExclusiveCooperateDefend item in battleActorChar._0024sgC<ActorBufExclusiveCooperateDefend>(BufFuncType.BufFuncType_ExclusiveCooperateDefend))
		{
			if (!item._0024zkC() || !item._0024vKC() || !item._0024Ym(_1))
			{
				continue;
			}
			BattleActorChar battleActorChar3 = item._0024bl();
			if (battleActorChar3 != battleActorChar && BattleTeamTypeRelationship._0024HyA(battleActorChar3._0024gFC(), battleActorChar._0024gFC()) && !battleActorChar3._0024bGC(FightLogicFlag.FightLogicFlag_ProtectDisable) && item._0024Xm(battleActorChar3._0024SFC()) && battleActorChar3._0024kjC(battleActorChar._0024SFC()))
			{
				int num3 = Grid2D._0024afb(battleActorChar._0024lFC(), battleActorChar3._0024lFC());
				if (num3 < num)
				{
					num = num3;
					battleActorChar2 = battleActorChar3;
					_1 = item;
					num2 = Grid2D._0024afb(battleActorChar3._0024lFC(), _1._0024lFC());
				}
				else if (num3 == num && Grid2D._0024afb(battleActorChar3._0024lFC(), _1._0024lFC()) < num2)
				{
					battleActorChar2 = battleActorChar3;
					_1 = item;
				}
			}
		}
		if (battleActorChar2 != null && _1 != null)
		{
			m_env._0024kfd(battleActorChar2);
			return battleActorChar2;
		}
		return null;
	}

	protected BattleActorChar _0024sX<T>(BattleActorChar _1, ActorSkillBase _1, BufFuncType _1, out ActorBufCooperateBase _1) where T : ActorBufBase
	{
		BattleActorChar battleActorChar = (BattleActorChar)m_owner;
		BattleActorChar battleActorChar2 = null;
		_1 = null;
		int num = int.MaxValue;
		int num2 = int.MaxValue;
		foreach (BattleActorChar item in m_owner._0024qsC()._0024qUC())
		{
			if (item == null || item == battleActorChar || !BattleTeamTypeRelationship._0024HyA(item._0024gFC(), battleActorChar._0024gFC()) || item._0024bGC(FightLogicFlag.FightLogicFlag_ProtectDisable))
			{
				continue;
			}
			foreach (T item2 in item._0024sgC<T>(_1))
			{
				if (item2._0024zkC() && item2 is ActorBufCooperateDefend actorBufCooperateDefend && actorBufCooperateDefend._0024vKC() && actorBufCooperateDefend._0024Ym(_1) && actorBufCooperateDefend._0024Xm(battleActorChar._0024SFC()) && item._0024kjC(battleActorChar._0024SFC()))
				{
					int num3 = Grid2D._0024afb(battleActorChar._0024lFC(), item._0024lFC());
					if (num3 < num)
					{
						num = num3;
						battleActorChar2 = actorBufCooperateDefend._0024al();
						_1 = actorBufCooperateDefend;
						num2 = Grid2D._0024afb(item._0024lFC(), _1._0024lFC());
					}
					else if (num3 == num && Grid2D._0024afb(item._0024lFC(), _1._0024lFC()) < num2)
					{
						battleActorChar2 = actorBufCooperateDefend._0024al();
						_1 = actorBufCooperateDefend;
					}
				}
			}
		}
		if (battleActorChar2 != null && _1 != null)
		{
			m_env._0024kfd(battleActorChar2);
			return battleActorChar2;
		}
		return null;
	}

	public void _0024yIC(int _1)
	{
		int num = m_normalSkill._0024XsC();
		if (num == _1)
		{
			return;
		}
		ActorSkillNormalAttackBase actorSkillNormalAttackBase = (m_normalSkill = ActorSkillFactory._0024xfA(_1, m_owner._0024usC()) as ActorSkillNormalAttackBase);
		for (int i = 0; i < m_skills.Count; i++)
		{
			if (m_skills.get_Item(i)._0024XsC() == num)
			{
				_0024hX(i, actorSkillNormalAttackBase);
				break;
			}
		}
	}

	public ActorSkillNormalAttackBase _0024QIC()
	{
		return m_normalSkill;
	}

	public List<BattleGridInfo4Select> _0024rIC(Grid2D _1)
	{
		return _0024sIC(_1, m_normalSkill);
	}

	public List<BattleGridInfo4Attack> _0024RIC(Grid2D _1)
	{
		return _0024SIC(_1, m_normalSkill);
	}

	public List<BattleGridInfo4Select> _0024sIC(Grid2D _1, ActorSkillBase _1)
	{
		if (_1 == null)
		{
			return EnumerableEmptyRefs.Empty4SelGridLst;
		}
		return _1._0024jtC(m_env._0024tEd(_1));
	}

	public List<BattleGridInfo4Attack> _0024SIC(Grid2D _1, ActorSkillBase _1)
	{
		List<BattleGridInfo4Attack> allAttackGrids = m_allAttackGrids;
		allAttackGrids.Clear();
		foreach (BattleGridInfo4Select item in _0024sIC(_1, _1))
		{
			foreach (BattleGridInfo4Attack item2 in _1._0024HSC(item.m_battleGrid))
			{
				if (!allAttackGrids.Contains(item2))
				{
					allAttackGrids.Add(item2);
				}
			}
		}
		return allAttackGrids;
	}

	public override ActorSkillBase _0024thC(int _1)
	{
		if (m_normalSkill != null && _1 == m_normalSkill._0024XsC())
		{
			return m_normalSkill;
		}
		return base._0024thC(_1);
	}

	public override bool _0024sqC()
	{
		return m_compBufContainer._0024zPC();
	}

	public bool _0024fQC(int _1, ref Grid2D _1)
	{
		ActorSkillBase actorSkillBase = _0024thC(_1);
		if (actorSkillBase == null)
		{
			return false;
		}
		if (_0024KL.ContainsForSkillFuncType(actorSkillBase._0024gCA()))
		{
			return false;
		}
		foreach (ActorBufDirectionalChaos item in m_compBufContainer._0024RgC<ActorBufDirectionalChaos>(BufFuncType.BufFuncType_DirectionalChaos))
		{
			if (!item._0024bo())
			{
				continue;
			}
			BattleGrid battleGrid = m_owner._0024ssC()._0024SFC();
			List<BattleGridInfo4Select> list = actorSkillBase._0024jtC(battleGrid);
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
				int index = m_owner._0024qsC()._0024Pfd(list2.Count);
				Grid2D grid2D = _1;
				_1 = list2.get_Item(index);
				BattleGrid battleGrid2 = m_owner._0024qsC()._0024tEd(_1);
				List<BattleGridInfo4Attack> list3 = actorSkillBase._0024HSC(battleGrid2);
				m_owner._0024qsC()._0024hAb(_1, grid2D, (BattleActorBase)m_owner, actorSkillBase, list3);
				return true;
			}
		}
		return false;
	}

	public bool _0024FQC(int _1, ref Grid2D _1)
	{
		ActorSkillBase actorSkillBase = _0024thC(_1);
		if (actorSkillBase == null)
		{
			return false;
		}
		if (actorSkillBase._0024dEA() != SkillFormType.SkillFormType_Dir)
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
		Grid2D grid2D = battleActorChar._0024lFC();
		Grid2D? grid2D2 = battleActorChar._0024mFC(_1)._0024gf();
		if (!grid2D2.HasValue)
		{
			return false;
		}
		_1 = Grid2D._0024efb(grid2D, grid2D2.Value);
		return true;
	}

	public override int _0024jhC()
	{
		if (m_normalSkill != null)
		{
			return m_normalSkill._0024XsC();
		}
		return base._0024jhC();
	}

	public override void _0024hHC()
	{
		base._0024hHC();
		m_useableSkills.Add(_0024QIC());
	}

	protected override void _0024tqC(ISkill _1, ISkill _1)
	{
		if (_1 == m_normalSkill)
		{
			if (!(_1 is ActorSkillNormalAttackBase))
			{
				DebugUtility._0024rdb("BattleActorCompSkill4Char::OnSkillSwap srcSkill:{0} is normal, but destSkill:{1} is not", _1._0024XsC(), _1._0024XsC());
				return;
			}
			m_normalSkill = _1 as ActorSkillNormalAttackBase;
		}
		_1._0024fSC(_1);
		base._0024tqC(_1, _1);
	}
}
