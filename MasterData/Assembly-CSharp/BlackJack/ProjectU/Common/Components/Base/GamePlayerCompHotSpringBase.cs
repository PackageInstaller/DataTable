using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompHotSpringBase : GamePlayerCompBase, IGamePlayerCompHotSpringBase, IGamePlayerComp, IGamePlayerHotSpringBase
{
	private IHotSpringDataContainerBase _0024Wmb;

	protected IGamePlayerCompOperationalActivityBase m_compActivityBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompConditionBase m_compConditionBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected GamePlayerCompHotSpringBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "HotSpring";
	}

	public override void _0024ZVd()
	{
		base._0024ZVd();
		if (m_compActivityBase == null)
		{
			return;
		}
		m_compActivityBase.EventOnRuntimeRemoveOperationActivity -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_HotSpring)
			{
				_0024Wmb._0024oAE();
			}
		};
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Wmb = _0024fQB()._0024OQd();
		m_compActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compConditionBase = _0024fQB()._0024ypD<IGamePlayerCompConditionBase>("Condition");
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_HotSpring)
			{
				_0024Wmb._0024oAE();
			}
		};
		return true;
	}

	public ConfigDataHotSpringGameInfo _0024tce()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compActivityBase._0024UYD(OperationalActivityType.OperationalActivityType_HotSpring, ActivtyOpenLimitFlag.InOperation);
		if (iLBOperationalActivityBase == null)
		{
			return null;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBOperationalActivityBase._0024QIe();
		if (configDataOperationalActivityInfo == null)
		{
			return null;
		}
		if (configDataOperationalActivityInfo.OperationalActivityParms.Count == 0)
		{
			return null;
		}
		int p = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
		return ConfigDataLoader.Instance.GetConfigDataHotSpringGameInfo(p);
	}

	public bool _0024Tce(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_HotSpring, out _1))
		{
			return false;
		}
		ConfigDataHotSpringGameInfo configDataHotSpringGameInfo = _0024tce();
		if (configDataHotSpringGameInfo == null)
		{
			_1 = 15050;
			return false;
		}
		if (!configDataHotSpringGameInfo.LevelList.Contains(_1))
		{
			_1 = 15051;
			return false;
		}
		ConfigDataHotSpringLevelInfo configDataHotSpringLevelInfo = ConfigDataLoader.Instance.GetConfigDataHotSpringLevelInfo(_1);
		if (configDataHotSpringLevelInfo == null)
		{
			_1 = 15051;
			return false;
		}
		if (configDataHotSpringLevelInfo.PreId != 0)
		{
			ConfigDataHotSpringLevelInfo configDataHotSpringLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataHotSpringLevelInfo(configDataHotSpringLevelInfo.PreId);
			if (configDataHotSpringLevelInfo2 == null || _0024Wmb._0024OAE(configDataHotSpringLevelInfo2.ID) < configDataHotSpringLevelInfo2.PassSocre)
			{
				_1 = 15052;
				return false;
			}
		}
		if (configDataHotSpringLevelInfo.SpringFestivalLevel > 0 && (!(m_compActivityBase._0024UYD(OperationalActivityType.OperationalActivityType_SpringFestival, ActivtyOpenLimitFlag.RewardEnd) is ILBSpringFestivalOperationalBase iLBSpringFestivalOperationalBase) || iLBSpringFestivalOperationalBase._0024sje() < configDataHotSpringLevelInfo.SpringFestivalLevel))
		{
			_1 = 15053;
			return false;
		}
		if (!m_compConditionBase._0024aPD(configDataHotSpringLevelInfo.UnlockConditions, out _1))
		{
			return false;
		}
		if (_0024hYB(configDataHotSpringLevelInfo.GetNextLevelId()) && _0024Wmb._0024OAE(_1) >= configDataHotSpringLevelInfo.PassSocre)
		{
			_1 = 15062;
			return false;
		}
		return true;
	}

	public bool _0024uce(int _1, int _1, HotSpringGameStatisticInfo _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_HotSpring, out _1))
		{
			return false;
		}
		ConfigDataHotSpringGameInfo configDataHotSpringGameInfo = _0024tce();
		if (configDataHotSpringGameInfo == null)
		{
			_1 = 15050;
			return false;
		}
		if (_1 != _0024Wmb._0024SAE() || _1 != _0024Wmb._0024tAE())
		{
			_1 = -33;
			return false;
		}
		if (_1 == null)
		{
			_1 = 15054;
			return false;
		}
		if (_1.Score < 0 || _1.Score > configDataHotSpringGameInfo.LevelScoreLimit)
		{
			_1 = 15055;
			return false;
		}
		foreach (HotSpringRoleInteractInfo roleInfo in _1.RoleInfos)
		{
			if (!_0024Wmb._0024TAE(roleInfo.RoleId))
			{
				_1 = 15056;
				return false;
			}
			if (roleInfo.Feeling > configDataHotSpringGameInfo.LevelFeelingLimit)
			{
				_1 = 15057;
				return false;
			}
		}
		return true;
	}

	public bool _0024Uce(out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_HotSpring, out _1))
		{
			return false;
		}
		if (_0024tce() == null)
		{
			_1 = 15050;
			return false;
		}
		return true;
	}

	public bool _0024vce(int _1, int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_HotSpring, out _1))
		{
			return false;
		}
		if (_0024tce() == null)
		{
			_1 = 15050;
			return false;
		}
		ConfigDataHotSpringRoleInfo configDataHotSpringRoleInfo = ConfigDataLoader.Instance.GetConfigDataHotSpringRoleInfo(_1);
		if (configDataHotSpringRoleInfo == null)
		{
			_1 = 15059;
			return false;
		}
		if (_1 < 0 || _1 >= configDataHotSpringRoleInfo.FeelingRewards.Count)
		{
			_1 = -33;
			return false;
		}
		if (_0024Wmb._0024PAE(_1) < configDataHotSpringRoleInfo.FeelingRewards.get_Item(_1).Key)
		{
			_1 = 15060;
			return false;
		}
		if (_0024Wmb._0024rAE(_1, _1))
		{
			_1 = 15061;
			return false;
		}
		return true;
	}

	public bool _0024Vce(out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_HotSpring, out _1))
		{
			return false;
		}
		if (_0024tce() == null)
		{
			_1 = 15050;
			return false;
		}
		return true;
	}

	public int _0024wce(int _1)
	{
		return _0024Wmb._0024PAE(_1);
	}

	public int _0024Wce(int _1)
	{
		return _0024Wmb._0024sAE(_1);
	}

	private void _0024GYB(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_HotSpring)
		{
			_0024Wmb._0024oAE();
		}
	}

	private bool _0024hYB(int _1)
	{
		ConfigDataHotSpringLevelInfo configDataHotSpringLevelInfo = ConfigDataLoader.Instance.GetConfigDataHotSpringLevelInfo(_1);
		if (configDataHotSpringLevelInfo == null)
		{
			return false;
		}
		if (configDataHotSpringLevelInfo.SpringFestivalLevel > 0 && (!(m_compActivityBase._0024UYD(OperationalActivityType.OperationalActivityType_SpringFestival, ActivtyOpenLimitFlag.RewardEnd) is ILBSpringFestivalOperationalBase iLBSpringFestivalOperationalBase) || iLBSpringFestivalOperationalBase._0024sje() < configDataHotSpringLevelInfo.SpringFestivalLevel))
		{
			return false;
		}
		int _2;
		return m_compConditionBase._0024aPD(configDataHotSpringLevelInfo.UnlockConditions, out _2);
	}

	protected void _0024HYB(int _1, int _1, List<int> _1)
	{
		_0024Wmb._0024uAE(_1, _1, _1);
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.HotSpringStartGame));
	}

	protected void _0024iYB(int _1, HotSpringGameStatisticInfo _1)
	{
		_0024Wmb._0024UAE();
		if (_1 == null)
		{
			return;
		}
		ConfigDataHotSpringGameInfo configDataHotSpringGameInfo = _0024tce();
		if (configDataHotSpringGameInfo == null)
		{
			return;
		}
		if (_1.Score > _0024Wmb._0024OAE(_1))
		{
			_0024Wmb._0024pAE(_1, _1.Score);
		}
		int val = 1000;
		int num = 99999;
		int val2 = 1000;
		int num2 = 99999;
		int val3 = 1000;
		int num3 = 99999;
		int levelFeelingLimit = configDataHotSpringGameInfo.LevelFeelingLimit;
		int maxFeeling = configDataHotSpringGameInfo.MaxFeeling;
		int num4 = 0;
		int num5 = 0;
		foreach (HotSpringRoleInteractInfo roleInfo in _1.RoleInfos)
		{
			int val4 = Math.Min(roleInfo.HeartCount, val);
			int val5 = Math.Min(roleInfo.FinishWishCount, val2);
			int val6 = Math.Min(roleInfo.FinishTimeLimitWishCount, val3);
			int val7 = Math.Min(roleInfo.Feeling, levelFeelingLimit);
			val4 = Math.Max(0, val4);
			val5 = Math.Max(0, val5);
			val6 = Math.Max(0, val6);
			val7 = Math.Max(0, val7);
			num4 += val5;
			num5 += val7;
			HotSpringRoleInfo hotSpringRoleInfo = _0024Wmb._0024qAE(roleInfo.RoleId);
			if (hotSpringRoleInfo != null)
			{
				val4 += hotSpringRoleInfo.HeartCount;
				val5 += hotSpringRoleInfo.FinishWishCount;
				val6 += hotSpringRoleInfo.FinishTimeLimitWishCount;
				val7 += hotSpringRoleInfo.Feeling;
			}
			if (val4 > num)
			{
				val4 = num;
			}
			if (val5 > num2)
			{
				val5 = num2;
			}
			if (val6 > num3)
			{
				val6 = num3;
			}
			if (val7 > maxFeeling)
			{
				val7 = maxFeeling;
			}
			_0024Wmb._0024QAE(roleInfo.RoleId, val4, val5, val6, val7);
		}
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.HotSpringFinishGame, _1, _1.Score, num4, num5);
		m_compEventPipeBase._0024QsD(gameEventDefault);
	}

	protected void _0024IYB()
	{
		_0024Wmb._0024UAE();
	}

	protected void _0024jYB(int _1, int _1)
	{
		_0024Wmb._0024RAE(_1, _1);
	}
}
