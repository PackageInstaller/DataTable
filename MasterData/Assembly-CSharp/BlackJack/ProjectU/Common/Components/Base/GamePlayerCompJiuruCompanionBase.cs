using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompJiuruCompanionBase : GamePlayerCompBase, IGamePlayerCompJiuruCompanionBase, IGamePlayerComp, IGamePlayerJiuruCompanionBase, ICustomizedProviderForBattle
{
	private IJiuruCompanionDataContainerBase _0024gMb;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	private IGamePlayerCompBattleBase _0024GMb;

	private IOperateLog _0024hMb;

	protected GamePlayerCompJiuruCompanionBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "JiuruCompanion";
	}

	public override void _0024ZVd()
	{
		base._0024ZVd();
		if (m_compOperationalActivityBase == null)
		{
			return;
		}
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_JiuruCompanion)
			{
				_0024gMb._0024YbE();
			}
		};
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024gMb = _0024fQB()._0024KQd();
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		_0024GMb = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		_0024hMb = _0024fQB()._0024zpD().GetOperateLog();
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_JiuruCompanion)
			{
				_0024gMb._0024YbE();
			}
		};
		_0024GMb._0024Ikd(this);
		return true;
	}

	public bool _0024bCe(int _1, out int _1)
	{
		if (!_0024sYB(_1, out _1, null))
		{
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024aae())
		{
			_1 = 8946;
			return false;
		}
		return true;
	}

	public bool _0024BCe(int _1, out int _1)
	{
		JiuruCompanionEnterInfo jiuruCompanionEnterInfo = new JiuruCompanionEnterInfo();
		if (!_0024sYB(_1, out _1, jiuruCompanionEnterInfo))
		{
			return false;
		}
		JiuruCompanionEnterInfo jiuruCompanionEnterInfo2 = _0024gMb._0024XbE(jiuruCompanionEnterInfo.EnterType);
		if (jiuruCompanionEnterInfo2 == null || JiuruCompanionEnterInfo._0024ijb(jiuruCompanionEnterInfo2, jiuruCompanionEnterInfo))
		{
			_1 = 14677;
			return false;
		}
		return true;
	}

	public bool _0024cCe(out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_JiuruCompanion, out _1))
		{
			return false;
		}
		if (!m_compOperationalActivityBase._0024kAe(OperationalActivityType.OperationalActivityType_JiuruCompanion, out _1, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		return true;
	}

	private void _0024RYB(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_JiuruCompanion)
		{
			_0024gMb._0024YbE();
		}
	}

	private bool _0024sYB(int _1, out int _1, JiuruCompanionEnterInfo _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_JiuruCompanion, out _1))
		{
			return false;
		}
		ConfigDataJiuruCompanionLevelInfo configDataJiuruCompanionLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionLevelInfo(_1);
		if (configDataJiuruCompanionLevelInfo == null)
		{
			_1 = 14670;
			return false;
		}
		if (_0024gMb._0024WbE((int)configDataJiuruCompanionLevelInfo.EnterType))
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
		if (_0024gMb._0024VbE() < configDataJiuruCompanionDifficultyInfo.Level)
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
		if (_0024gMb._0024wbE(configDataJiuruCompanionGradeInfo.ID))
		{
			_1 = 14675;
			return false;
		}
		if (configDataJiuruCompanionGradeInfo.PreGradeId != 0 && !_0024gMb._0024wbE(configDataJiuruCompanionGradeInfo.PreGradeId))
		{
			_1 = 14676;
			return false;
		}
		if (!m_compOperationalActivityBase._0024KAe(configDataJiuruCompanionGradeInfo.ActivityId, out _1, ActivtyOpenLimitFlag.InOperation))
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

	protected void _0024SYB(int _1)
	{
		ConfigDataJiuruCompanionLevelInfo configDataJiuruCompanionLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruCompanionLevelInfo(_1);
		_0024GMb._0024JJd(BattleType.BattleType_JiuruCompanion, _1, configDataJiuruCompanionLevelInfo.BattleSceneId);
		_0024hMb.OutputFightOperateLog(_1, BattleType.BattleType_JiuruCompanion, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	protected void _0024tYB(int _1, int _1, int _1, int _1, bool _1, List<int> _1, BattleRecord _1, BattleStatisticsInfo _1)
	{
		if (_1)
		{
			_0024gMb._0024xbE(_1, _1, _1, _1);
		}
		_0024GMb._0024pJd();
		if (_1)
		{
			_0024GMb._0024Ckd(BattleType.BattleType_JiuruCompanion, _1, _1);
		}
		_0024hMb.OutputFightOperateLog(_1, BattleType.BattleType_JiuruCompanion, _1.m_controlTypes.get_Item(0), _1 ? BattleResult.Win : BattleResult.Fail, _1, _1);
	}

	protected void _0024TYB(int _1, int _1, int _1, int _1, List<int> _1)
	{
		_0024gMb._0024xbE(_1, _1, _1, _1);
		_0024hMb.OutputFightOperateLog(_1, BattleType.BattleType_JiuruCompanion, BattleControlType.BattleControlType_Raid, BattleResult.Win);
	}

	protected void _0024uYB()
	{
		_0024gMb._0024ybE();
	}

	public IEnumerable<BattleType> _0024Pkd()
	{
		yield return BattleType.BattleType_JiuruCompanion;
	}

	public bool _0024qkd(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	public IEnumerable<int> _0024Qkd(BattleType _1)
	{
		return null;
	}

	public BattleBase _0024rkd(BattleType _1, IPropertiesCalculaterPool _1 = null)
	{
		return new Battle4SinglePlayer(_1);
	}

	public void _0024Rkd(BattleType _1)
	{
	}

	public void _0024skd(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	public BattleCamp _0024Skd(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	public bool _0024tkd(BattleType _1)
	{
		return false;
	}

	public bool _0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	public bool _0024wjd(BattleType _1)
	{
		return false;
	}

	public bool _0024Wjd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	public void _0024ukd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	public void _0024Ukd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	public void _0024vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	public void _0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		int num = _0024GMb._0024IJd(0);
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

	public IEnumerable<int> _0024wkd(BattleType _1)
	{
		int num = _0024GMb._0024IJd(0);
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
