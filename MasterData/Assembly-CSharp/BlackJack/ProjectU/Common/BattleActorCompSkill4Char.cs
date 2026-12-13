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

	public override bool _0024hIC()
	{
		m_compBufContainer = ((IBattleActorCharCompOwner)m_owner)._0024WNC();
		m_compEventPipe = m_owner._0024TNC();
		if (!_0024rX())
		{
			DebugUtility._0024Pdb("CreateNormalSkill fail");
			return false;
		}
		if (!base._0024hIC())
		{
			return false;
		}
		return true;
	}

	private bool _0024rX()
	{
		int num = m_owner._0024Rcd()._0024NCC();
		if (num == 0)
		{
			return true;
		}
		if (ConfigDataLoader.Instance.GetConfigDataSkillInfo(num) == null)
		{
			DebugUtility._0024Pdb("normalSkillId:{0} not exist", num);
			return false;
		}
		m_normalSkill = ActorSkillFactory._0024zfA(num, m_owner._0024xNC()) as ActorSkillNormalAttackBase;
		m_skills.Add(m_normalSkill);
		return true;
	}

	public override bool _0024AdC(int _1, out int _1, List<int> _1 = null)
	{
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			_1 = 0;
			return true;
		}
		if (!base._0024AdC(_1, out _1, _1))
		{
			return false;
		}
		if (m_compBasicCtx._0024MbC() && m_compBasicCtx._0024nbC().Count == 0)
		{
			_1 = 1022;
			return false;
		}
		if (m_compBufContainer._0024cLC())
		{
			_1 = 1023;
			return false;
		}
		return true;
	}

	public ActorSkillBase _0024ZeC(int _1, ActorBufBase _1)
	{
		bool flag = _1._0024BgC();
		PropertiesCache propertiesCache = null;
		if (flag)
		{
			propertiesCache = _1._0024xl();
			if (propertiesCache == null && m_normalSkill != null)
			{
				propertiesCache = m_normalSkill._0024VCA();
			}
			if (_1._0024cgC() && _1._0024yl() != null)
			{
				propertiesCache = _1._0024yl();
			}
		}
		FakeSkillEnv fakeSkillEnv = new FakeSkillEnv((BattleActorChar)m_owner, propertiesCache, flag);
		ActorSkillBase actorSkillBase = ActorSkillFactory._0024zfA(_1, fakeSkillEnv);
		actorSkillBase._0024KCA(_1._0024wK());
		actorSkillBase.SrcBufActor = _1._0024bl();
		actorSkillBase.DirectSrcBuf = _1;
		return actorSkillBase;
	}

	public BattleActorChar _0024aEC(BattleActorBase _1)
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
		foreach (BattleActorChar item in m_owner._0024tNC()._0024NqC())
		{
			if (item == battleActorBase || !BattleTeamTypeRelationship._0024gyA(item._0024kbC(), battleActorBase._0024kbC()) || item._0024ti())
			{
				continue;
			}
			foreach (ActorBufCooperateAttack item2 in item._0024YBC(ActorSkillBase.CooperateAttackBufFuncTypes))
			{
				if (item2 == null || !item2._0024YgC())
				{
					continue;
				}
				bool flag = item2._0024Vm();
				bool flag2 = item2._0024wm();
				bool? flag3 = null;
				if (flag2)
				{
					if (item2._0024Xm(_1._0024WbC()))
					{
						flag3 = false;
					}
				}
				else if (flag && item2._0024Xm(battleActorBase._0024WbC()))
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
					int num4 = Grid2D._0024YEb(battleActorBase._0024pbC(), item._0024pbC());
					if (num4 < num)
					{
						num = num4;
						result = item2._0024al();
						num2 = Grid2D._0024YEb(item._0024pbC(), _1._0024pbC());
					}
					else if (num4 == num)
					{
						int num5 = Grid2D._0024YEb(item._0024pbC(), _1._0024pbC());
						if (num5 < num2)
						{
							num2 = num5;
							result = item2._0024al();
						}
					}
				}
				else
				{
					int num6 = Grid2D._0024YEb(_1._0024pbC(), item._0024pbC());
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

	public BattleActorChar _0024AEC(BattleActorBase _1, bool _1)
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
		foreach (BattleActorChar item in m_owner._0024tNC()._0024NqC())
		{
			if (item == battleActorBase || !BattleTeamTypeRelationship._0024gyA(item._0024kbC(), battleActorBase._0024kbC()) || item._0024ti())
			{
				continue;
			}
			foreach (ActorBufCooperateAttack item2 in item._0024YBC(ActorSkillBase.CooperateAttackBufFuncTypes))
			{
				if (item2 == null || !item2._0024YgC())
				{
					continue;
				}
				bool flag = item2._0024Vm();
				bool flag2 = item2._0024wm();
				if ((_1 && (!flag | flag2)) || (!_1 && !flag2) || ((!_1 || !item2._0024Xm(battleActorBase._0024WbC())) && (_1 || !item2._0024Xm(_1._0024WbC()))) || item2.Priority >= num3)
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
					int num4 = Grid2D._0024YEb(battleActorBase._0024pbC(), item._0024pbC());
					if (num4 < num)
					{
						num = num4;
						result = item2._0024al();
						num2 = Grid2D._0024YEb(item._0024pbC(), _1._0024pbC());
					}
					else if (num4 == num)
					{
						int num5 = Grid2D._0024YEb(item._0024pbC(), _1._0024pbC());
						if (num5 < num2)
						{
							num2 = num5;
							result = item2._0024al();
						}
					}
				}
				else
				{
					int num6 = Grid2D._0024YEb(_1._0024pbC(), item._0024pbC());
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

	public BattleActorChar _0024RX(BattleActorBase _1)
	{
		if (_1 == null)
		{
			return null;
		}
		BattleActorChar result = null;
		BattleActorBase battleActorBase = (BattleActorBase)m_owner;
		foreach (BattleActorChar item in m_owner._0024tNC()._0024NqC())
		{
			if (!BattleTeamTypeRelationship._0024gyA(item._0024kbC(), battleActorBase._0024kbC()))
			{
				continue;
			}
			foreach (ActorBufDamageByTargetLocationAfterOtherCastSkill item2 in item._0024YBC(_0024lL))
			{
				if (item2 != null)
				{
					if (item == battleActorBase && !item2._0024JGC())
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

	public CooperateAttackInfo _0024bEC()
	{
		ActorBufCooperateAttack actorBufCooperateAttack = null;
		foreach (ActorBufCooperateAttack item in m_compBufContainer._0024YBC(ActorSkillBase.CooperateAttackBufFuncTypes))
		{
			if (item != null && item._0024YgC())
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

	public BattleActorChar _0024BEC(BattleActorChar _1, ActorSkillBase _1, out ActorBufCooperateBase _1)
	{
		m_env._0024iAd(null);
		BattleActorChar battleActorChar = (BattleActorChar)m_owner;
		if (_1 == null || battleActorChar == null)
		{
			_1 = null;
			return null;
		}
		if (_1._0024FcC(FightLogicFlag.FightLogicFlag_IgnoreProtect))
		{
			_1 = null;
			return null;
		}
		if (battleActorChar._0024FcC(FightLogicFlag.FightLogicFlag_UnableToBeProtected))
		{
			_1 = null;
			return null;
		}
		BattleActorChar battleActorChar2 = _0024sX(_1, _1, out _1);
		if (battleActorChar2 == null)
		{
			battleActorChar2 = _0024SX<ActorBufCooperateDefend>(_1, _1, BufFuncType.BufFuncType_CooperateDefend, out _1);
		}
		if (battleActorChar2 == null)
		{
			_1 = null;
		}
		return battleActorChar2;
	}

	protected BattleActorChar _0024sX(BattleActorChar _1, ActorSkillBase _1, out ActorBufCooperateBase _1)
	{
		BattleActorChar battleActorChar = (BattleActorChar)m_owner;
		BattleActorChar battleActorChar2 = null;
		_1 = null;
		int num = int.MaxValue;
		int num2 = int.MaxValue;
		foreach (ActorBufExclusiveCooperateDefend item in battleActorChar._0024WBC<ActorBufExclusiveCooperateDefend>(BufFuncType.BufFuncType_ExclusiveCooperateDefend))
		{
			if (!item._0024CgC() || !item._0024YgC() || !item._0024Ym(_1))
			{
				continue;
			}
			BattleActorChar battleActorChar3 = item._0024bl();
			if (battleActorChar3 != battleActorChar && BattleTeamTypeRelationship._0024gyA(battleActorChar3._0024kbC(), battleActorChar._0024kbC()) && !battleActorChar3._0024FcC(FightLogicFlag.FightLogicFlag_ProtectDisable) && item._0024Xm(battleActorChar3._0024WbC()) && battleActorChar3._0024oEC(battleActorChar._0024WbC()))
			{
				int num3 = Grid2D._0024YEb(battleActorChar._0024pbC(), battleActorChar3._0024pbC());
				if (num3 < num)
				{
					num = num3;
					battleActorChar2 = battleActorChar3;
					_1 = item;
					num2 = Grid2D._0024YEb(battleActorChar3._0024pbC(), _1._0024pbC());
				}
				else if (num3 == num && Grid2D._0024YEb(battleActorChar3._0024pbC(), _1._0024pbC()) < num2)
				{
					battleActorChar2 = battleActorChar3;
					_1 = item;
				}
			}
		}
		if (battleActorChar2 != null && _1 != null)
		{
			m_env._0024iAd(battleActorChar2);
			return battleActorChar2;
		}
		return null;
	}

	protected BattleActorChar _0024SX<T>(BattleActorChar _1, ActorSkillBase _1, BufFuncType _1, out ActorBufCooperateBase _1) where T : ActorBufBase
	{
		BattleActorChar battleActorChar = (BattleActorChar)m_owner;
		BattleActorChar battleActorChar2 = null;
		_1 = null;
		int num = int.MaxValue;
		int num2 = int.MaxValue;
		foreach (BattleActorChar item in m_owner._0024tNC()._0024NqC())
		{
			if (item == null || item == battleActorChar || !BattleTeamTypeRelationship._0024gyA(item._0024kbC(), battleActorChar._0024kbC()) || item._0024FcC(FightLogicFlag.FightLogicFlag_ProtectDisable))
			{
				continue;
			}
			foreach (T item2 in item._0024WBC<T>(_1))
			{
				if (item2._0024CgC() && item2 is ActorBufCooperateDefend actorBufCooperateDefend && actorBufCooperateDefend._0024YgC() && actorBufCooperateDefend._0024Ym(_1) && actorBufCooperateDefend._0024Xm(battleActorChar._0024WbC()) && item._0024oEC(battleActorChar._0024WbC()))
				{
					int num3 = Grid2D._0024YEb(battleActorChar._0024pbC(), item._0024pbC());
					if (num3 < num)
					{
						num = num3;
						battleActorChar2 = actorBufCooperateDefend._0024al();
						_1 = actorBufCooperateDefend;
						num2 = Grid2D._0024YEb(item._0024pbC(), _1._0024pbC());
					}
					else if (num3 == num && Grid2D._0024YEb(item._0024pbC(), _1._0024pbC()) < num2)
					{
						battleActorChar2 = actorBufCooperateDefend._0024al();
						_1 = actorBufCooperateDefend;
					}
				}
			}
		}
		if (battleActorChar2 != null && _1 != null)
		{
			m_env._0024iAd(battleActorChar2);
			return battleActorChar2;
		}
		return null;
	}

	public void _0024cEC(int _1)
	{
		int num = m_normalSkill._0024AoC();
		if (num == _1)
		{
			return;
		}
		ActorSkillNormalAttackBase actorSkillNormalAttackBase = (m_normalSkill = ActorSkillFactory._0024zfA(_1, m_owner._0024xNC()) as ActorSkillNormalAttackBase);
		for (int i = 0; i < m_skills.Count; i++)
		{
			if (m_skills.get_Item(i)._0024AoC() == num)
			{
				_0024HX(i, actorSkillNormalAttackBase);
				break;
			}
		}
	}

	public ActorSkillNormalAttackBase _0024UeC()
	{
		return m_normalSkill;
	}

	public List<BattleGridInfo4Select> _0024veC(Grid2D _1)
	{
		return _0024weC(_1, m_normalSkill);
	}

	public List<BattleGridInfo4Attack> _0024VeC(Grid2D _1)
	{
		return _0024WeC(_1, m_normalSkill);
	}

	public List<BattleGridInfo4Select> _0024weC(Grid2D _1, ActorSkillBase _1)
	{
		if (_1 == null)
		{
			return EnumerableEmptyRefs.Empty4SelGridLst;
		}
		return _1._0024MOC(m_env._0024rad(_1));
	}

	public List<BattleGridInfo4Attack> _0024WeC(Grid2D _1, ActorSkillBase _1)
	{
		List<BattleGridInfo4Attack> allAttackGrids = m_allAttackGrids;
		allAttackGrids.Clear();
		foreach (BattleGridInfo4Select item in _0024weC(_1, _1))
		{
			foreach (BattleGridInfo4Attack item2 in _1._0024KoC(item.m_battleGrid))
			{
				if (!allAttackGrids.Contains(item2))
				{
					allAttackGrids.Add(item2);
				}
			}
		}
		return allAttackGrids;
	}

	public override ActorSkillBase _0024XCC(int _1)
	{
		if (m_normalSkill != null && _1 == m_normalSkill._0024AoC())
		{
			return m_normalSkill;
		}
		return base._0024XCC(_1);
	}

	public override bool _0024VLC()
	{
		return m_compBufContainer._0024CLC();
	}

	public bool _0024ImC(int _1, ref Grid2D _1)
	{
		ActorSkillBase actorSkillBase = _0024XCC(_1);
		if (actorSkillBase == null)
		{
			return false;
		}
		if (_0024KL.ContainsForSkillFuncType(actorSkillBase._0024ICA()))
		{
			return false;
		}
		foreach (ActorBufDirectionalChaos item in m_compBufContainer._0024wBC<ActorBufDirectionalChaos>(BufFuncType.BufFuncType_DirectionalChaos))
		{
			if (!item._0024bo())
			{
				continue;
			}
			BattleGrid battleGrid = m_owner._0024vNC()._0024WbC();
			List<BattleGridInfo4Select> list = actorSkillBase._0024MOC(battleGrid);
			List<Grid2D> list2 = new List<Grid2D>();
			foreach (BattleGridInfo4Select item2 in list)
			{
				if (item2.m_selectable && item2.m_battleGrid != null)
				{
					list2.Add(item2.m_battleGrid._0024dH());
				}
			}
			if (list2.Count > 0)
			{
				int index = m_owner._0024tNC()._0024NAd(list2.Count);
				Grid2D grid2D = _1;
				_1 = list2.get_Item(index);
				BattleGrid battleGrid2 = m_owner._0024tNC()._0024rad(_1);
				List<BattleGridInfo4Attack> list3 = actorSkillBase._0024KoC(battleGrid2);
				m_owner._0024tNC()._0024FAb(_1, grid2D, (BattleActorBase)m_owner, actorSkillBase, list3);
				return true;
			}
		}
		return false;
	}

	public bool _0024jmC(int _1, ref Grid2D _1)
	{
		ActorSkillBase actorSkillBase = _0024XCC(_1);
		if (actorSkillBase == null)
		{
			return false;
		}
		if (actorSkillBase._0024fEA() != SkillFormType.SkillFormType_Dir)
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
		Grid2D grid2D = battleActorChar._0024pbC();
		Grid2D? grid2D2 = battleActorChar._0024qbC(_1)._0024Ff();
		if (!grid2D2.HasValue)
		{
			return false;
		}
		_1 = Grid2D._0024Cfb(grid2D, grid2D2.Value);
		return true;
	}

	public override int _0024NCC()
	{
		if (m_normalSkill != null)
		{
			return m_normalSkill._0024AoC();
		}
		return base._0024NCC();
	}

	public override void _0024LdC()
	{
		base._0024LdC();
		m_useableSkills.Add(_0024UeC());
	}

	protected override void _0024WLC(ISkill _1, ISkill _1)
	{
		if (_1 == m_normalSkill)
		{
			if (!(_1 is ActorSkillNormalAttackBase))
			{
				DebugUtility._0024Pdb("BattleActorCompSkill4Char::OnSkillSwap srcSkill:{0} is normal, but destSkill:{1} is not", _1._0024AoC(), _1._0024AoC());
				return;
			}
			m_normalSkill = _1 as ActorSkillNormalAttackBase;
		}
		_1._0024ioC(_1);
		base._0024WLC(_1, _1);
	}
}
