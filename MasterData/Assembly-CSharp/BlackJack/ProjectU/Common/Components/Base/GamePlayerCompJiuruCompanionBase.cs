using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompJiuruCompanionBase : GamePlayerCompBase, IGamePlayerCompJiuruCompanionBase, IGamePlayerComp, IGamePlayerJiuruCompanionBase, ICustomizedProviderForBattle
{
	private IJiuruCompanionDataContainerBase _0024EKb;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	private IGamePlayerCompBattleBase _0024fKb;

	private IOperateLog _0024FKb;

	protected GamePlayerCompJiuruCompanionBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "JiuruCompanion";
	}

	public override void _0024Vrd()
	{
		base._0024Vrd();
		if (m_compOperationalActivityBase == null)
		{
			return;
		}
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_JiuruCompanion)
			{
				_0024EKb._0024Eve();
			}
		};
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024EKb = _0024kPB()._0024Hmd();
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		_0024fKb = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		_0024FKb = _0024kPB()._0024jkD().GetOperateLog();
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_JiuruCompanion)
			{
				_0024EKb._0024Eve();
			}
		};
		_0024fKb._0024gFd(this);
		return true;
	}

	public bool _0024JxD(int _1, out int _1)
	{
		if (!_0024sXB(_1, out _1, null))
		{
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		return true;
	}

	public bool _0024kxD(int _1, out int _1)
	{
		JiuruCompanionEnterInfo jiuruCompanionEnterInfo = new JiuruCompanionEnterInfo();
		if (!_0024sXB(_1, out _1, jiuruCompanionEnterInfo))
		{
			return false;
		}
		JiuruCompanionEnterInfo jiuruCompanionEnterInfo2 = _0024EKb._0024Dve(jiuruCompanionEnterInfo.EnterType);
		if (jiuruCompanionEnterInfo2 == null || JiuruCompanionEnterInfo._0024Fjb(jiuruCompanionEnterInfo2, jiuruCompanionEnterInfo))
		{
			_1 = 14677;
			return false;
		}
		return true;
	}

	public bool _0024KxD(out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_JiuruCompanion, out _1))
		{
			return false;
		}
		if (!m_compOperationalActivityBase._0024SvD(OperationalActivityType.OperationalActivityType_JiuruCompanion, out _1, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		return true;
	}

	private void _0024RXB(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() == OperationalActivityType.OperationalActivityType_JiuruCompanion)
		{
			_0024EKb._0024Eve();
		}
	}

	private bool _0024sXB(int _1, out int _1, JiuruCompanionEnterInfo _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_JiuruCompanion, out _1))
		{
			return false;
		}
		ConfigDataJiuruCompanionLevelInfo configDataJiuruCompanionLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionLevelInfo(_1);
		if (configDataJiuruCompanionLevelInfo == null)
		{
			_1 = 14670;
			return false;
		}
		if (_0024EKb._0024Cve((int)configDataJiuruCompanionLevelInfo.EnterType))
		{
			_1 = 14671;
			return false;
		}
		ConfigDataJiuruCompanionDifficultyInfo configDataJiuruCompanionDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionDifficultyInfo(configDataJiuruCompanionLevelInfo.DifficultyId);
		if (configDataJiuruCompanionDifficultyInfo == null)
		{
			_1 = 14672;
			return false;
		}
		if (_0024EKb._0024Bve() < configDataJiuruCompanionDifficultyInfo.Level)
		{
			_1 = 14673;
			return false;
		}
		ConfigDataJiuruCompanionGradeInfo configDataJiuruCompanionGradeInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionGradeInfo(configDataJiuruCompanionDifficultyInfo.GradeId);
		if (configDataJiuruCompanionGradeInfo == null)
		{
			_1 = 14674;
			return false;
		}
		if (_0024EKb._0024cve(configDataJiuruCompanionGradeInfo.ID))
		{
			_1 = 14675;
			return false;
		}
		if (configDataJiuruCompanionGradeInfo.PreGradeId != 0 && !_0024EKb._0024cve(configDataJiuruCompanionGradeInfo.PreGradeId))
		{
			_1 = 14676;
			return false;
		}
		if (!m_compOperationalActivityBase._0024tvD(configDataJiuruCompanionGradeInfo.ActivityId, out _1, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		if (_1 != null)
		{
			_1.EnterType = (int)configDataJiuruCompanionLevelInfo.EnterType;
			_1.Grade = configDataJiuruCompanionDifficultyInfo.GradeId;
			_1.DifficultyLevel = configDataJiuruCompanionDifficultyInfo.Level;
		}
		return true;
	}

	protected void _0024SXB(int _1)
	{
		ConfigDataJiuruCompanionLevelInfo configDataJiuruCompanionLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionLevelInfo(_1);
		_0024fKb._0024Hfd(BattleType.BattleType_JiuruCompanion, _1, configDataJiuruCompanionLevelInfo.BattleSceneId);
		_0024FKb.OutputFightOperateLog(_1, BattleType.BattleType_JiuruCompanion, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	protected void _0024tXB(int _1, int _1, int _1, int _1, bool _1, List<int> _1, BattleRecord _1, BattleStatisticsInfo _1)
	{
		if (_1)
		{
			_0024EKb._0024dve(_1, _1, _1, _1);
		}
		_0024fKb._0024nfd();
		if (_1)
		{
			_0024fKb._0024aFd(BattleType.BattleType_JiuruCompanion, _1, _1);
		}
		_0024FKb.OutputFightOperateLog(_1, BattleType.BattleType_JiuruCompanion, _1.m_controlTypes.get_Item(0), _1 ? BattleResult.Win : BattleResult.Fail, _1, _1);
	}

	protected void _0024TXB(int _1, int _1, int _1, int _1, List<int> _1)
	{
		_0024EKb._0024dve(_1, _1, _1, _1);
		_0024FKb.OutputFightOperateLog(_1, BattleType.BattleType_JiuruCompanion, BattleControlType.BattleControlType_Raid, BattleResult.Win);
	}

	protected void _0024uXB()
	{
		_0024EKb._0024eve();
	}

	public IEnumerable<BattleType> _0024nFd()
	{
		yield return BattleType.BattleType_JiuruCompanion;
	}

	public bool _0024NFd(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	public IEnumerable<int> _0024oFd(BattleType _1)
	{
		return null;
	}

	public BattleBase _0024OFd(BattleType _1, IPropertiesCalculaterPool _1 = null)
	{
		return new Battle4SinglePlayer(_1);
	}

	public void _0024pFd(BattleType _1)
	{
	}

	public void _0024PFd(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	public BattleCamp _0024qFd(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	public bool _0024QFd(BattleType _1)
	{
		return false;
	}

	public bool _0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	public bool _0024uEd(BattleType _1)
	{
		return false;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	public void _0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	public void _0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	public void _0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	public void _0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		int num = _0024fKb._0024Gfd(0);
		ConfigDataJiuruCompanionLevelInfo configDataJiuruCompanionLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionLevelInfo(num);
		if (configDataJiuruCompanionLevelInfo == null)
		{
			return;
		}
		foreach (int affix in configDataJiuruCompanionLevelInfo.AffixList)
		{
			ConfigDataJiuruCompanionAffixInfo configDataJiuruCompanionAffixInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionAffixInfo(affix);
			if (configDataJiuruCompanionAffixInfo != null && configDataJiuruCompanionAffixInfo.Type == AffixType.AffixType_Buff)
			{
				switch (configDataJiuruCompanionAffixInfo.EffectTarget)
				{
				case AffixEffectTarget.AffixEffectTarget_Side:
					_1.AddRange(configDataJiuruCompanionAffixInfo.ParamList);
					break;
				case AffixEffectTarget.AffixEffectTarget_Enemy:
					_1.AddRange(configDataJiuruCompanionAffixInfo.ParamList);
					break;
				case AffixEffectTarget.AffixEffectTarget_Both:
					_1.AddRange(configDataJiuruCompanionAffixInfo.ParamList);
					_1.AddRange(configDataJiuruCompanionAffixInfo.ParamList);
					break;
				}
			}
		}
	}

	public IEnumerable<int> _0024TFd(BattleType _1)
	{
		int num = _0024fKb._0024Gfd(0);
		ConfigDataJiuruCompanionLevelInfo configDataJiuruCompanionLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionLevelInfo(num);
		if (configDataJiuruCompanionLevelInfo == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		List<int> list = new List<int>();
		foreach (int affix in configDataJiuruCompanionLevelInfo.AffixList)
		{
			ConfigDataJiuruCompanionAffixInfo configDataJiuruCompanionAffixInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionAffixInfo(affix);
			if (configDataJiuruCompanionAffixInfo != null && configDataJiuruCompanionAffixInfo.Type == AffixType.AffixType_EventTrigger)
			{
				list.AddRange(configDataJiuruCompanionAffixInfo.ParamList);
			}
		}
		return list;
	}
}
