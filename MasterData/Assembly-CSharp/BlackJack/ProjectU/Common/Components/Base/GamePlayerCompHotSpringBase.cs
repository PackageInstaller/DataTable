using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompHotSpringBase : GamePlayerCompBase, IGamePlayerCompHotSpringBase, IGamePlayerComp, IGamePlayerHotSpringBase
{
	private IHotSpringDataContainerBase _0024vkb;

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

	public override void _0024Vrd()
	{
		base._0024Vrd();
		if (m_compActivityBase == null)
		{
			return;
		}
		m_compActivityBase.EventOnRuntimeRemoveOperationActivity -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_HotSpring)
			{
				_0024vkb._0024uue();
			}
		};
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024vkb = _0024kPB()._0024Lmd();
		m_compActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compConditionBase = _0024kPB()._0024ikD<IGamePlayerCompConditionBase>("Condition");
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_HotSpring)
			{
				_0024vkb._0024uue();
			}
		};
		return true;
	}

	public ConfigDataHotSpringGameInfo _0024BxD()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compActivityBase._0024dTD(OperationalActivityType.OperationalActivityType_HotSpring, ActivtyOpenLimitFlag.InOperation);
		if (iLBOperationalActivityBase == null)
		{
			return null;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBOperationalActivityBase._0024ECe();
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

	public bool _0024cxD(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_HotSpring, out _1))
		{
			return false;
		}
		ConfigDataHotSpringGameInfo configDataHotSpringGameInfo = _0024BxD();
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
			if (configDataHotSpringLevelInfo2 == null || _0024vkb._0024Uue(configDataHotSpringLevelInfo2.ID) < configDataHotSpringLevelInfo2.PassSocre)
			{
				_1 = 15052;
				return false;
			}
		}
		if (configDataHotSpringLevelInfo.SpringFestivalLevel > 0 && (!(m_compActivityBase._0024dTD(OperationalActivityType.OperationalActivityType_SpringFestival, ActivtyOpenLimitFlag.RewardEnd) is ILBSpringFestivalOperationalBase iLBSpringFestivalOperationalBase) || iLBSpringFestivalOperationalBase._0024gde() < configDataHotSpringLevelInfo.SpringFestivalLevel))
		{
			_1 = 15053;
			return false;
		}
		if (!m_compConditionBase._0024kkD(configDataHotSpringLevelInfo.UnlockConditions, out _1))
		{
			return false;
		}
		if (_0024hXB(configDataHotSpringLevelInfo.GetNextLevelId()) && _0024vkb._0024Uue(_1) >= configDataHotSpringLevelInfo.PassSocre)
		{
			_1 = 15062;
			return false;
		}
		return true;
	}

	public bool _0024CxD(int _1, int _1, HotSpringGameStatisticInfo _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_HotSpring, out _1))
		{
			return false;
		}
		ConfigDataHotSpringGameInfo configDataHotSpringGameInfo = _0024BxD();
		if (configDataHotSpringGameInfo == null)
		{
			_1 = 15050;
			return false;
		}
		if (_1 != _0024vkb._0024Yue() || _1 != _0024vkb._0024zue())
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
			if (!_0024vkb._0024Zue(roleInfo.RoleId))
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

	public bool _0024dxD(out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_HotSpring, out _1))
		{
			return false;
		}
		if (_0024BxD() == null)
		{
			_1 = 15050;
			return false;
		}
		return true;
	}

	public bool _0024DxD(int _1, int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_HotSpring, out _1))
		{
			return false;
		}
		if (_0024BxD() == null)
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
		if (_0024vkb._0024Vue(_1) < configDataHotSpringRoleInfo.FeelingRewards.get_Item(_1).Key)
		{
			_1 = 15060;
			return false;
		}
		if (_0024vkb._0024xue(_1, _1))
		{
			_1 = 15061;
			return false;
		}
		return true;
	}

	public bool _0024exD(out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_HotSpring, out _1))
		{
			return false;
		}
		if (_0024BxD() == null)
		{
			_1 = 15050;
			return false;
		}
		return true;
	}

	public int _0024ExD(int _1)
	{
		return _0024vkb._0024Vue(_1);
	}

	public int _0024fxD(int _1)
	{
		return _0024vkb._0024yue(_1);
	}

	private void _0024GXB(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() == OperationalActivityType.OperationalActivityType_HotSpring)
		{
			_0024vkb._0024uue();
		}
	}

	private bool _0024hXB(int _1)
	{
		ConfigDataHotSpringLevelInfo configDataHotSpringLevelInfo = ConfigDataLoader.Instance.GetConfigDataHotSpringLevelInfo(_1);
		if (configDataHotSpringLevelInfo == null)
		{
			return false;
		}
		if (configDataHotSpringLevelInfo.SpringFestivalLevel > 0 && (!(m_compActivityBase._0024dTD(OperationalActivityType.OperationalActivityType_SpringFestival, ActivtyOpenLimitFlag.RewardEnd) is ILBSpringFestivalOperationalBase iLBSpringFestivalOperationalBase) || iLBSpringFestivalOperationalBase._0024gde() < configDataHotSpringLevelInfo.SpringFestivalLevel))
		{
			return false;
		}
		int _2;
		return m_compConditionBase._0024kkD(configDataHotSpringLevelInfo.UnlockConditions, out _2);
	}

	protected void _0024HXB(int _1, int _1, List<int> _1)
	{
		_0024vkb._0024aUe(_1, _1, _1);
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.HotSpringStartGame));
	}

	protected void _0024iXB(int _1, HotSpringGameStatisticInfo _1)
	{
		_0024vkb._0024AUe();
		if (_1 == null)
		{
			return;
		}
		ConfigDataHotSpringGameInfo configDataHotSpringGameInfo = _0024BxD();
		if (configDataHotSpringGameInfo == null)
		{
			return;
		}
		if (_1.Score > _0024vkb._0024Uue(_1))
		{
			_0024vkb._0024vue(_1, _1.Score);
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
			HotSpringRoleInfo hotSpringRoleInfo = _0024vkb._0024wue(roleInfo.RoleId);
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
			_0024vkb._0024Wue(roleInfo.RoleId, val4, val5, val6, val7);
		}
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.HotSpringFinishGame, _1, _1.Score, num4, num5);
		m_compEventPipeBase._0024AnD(gameEventDefault);
	}

	protected void _0024IXB()
	{
		_0024vkb._0024AUe();
	}

	protected void _0024jXB(int _1, int _1)
	{
		_0024vkb._0024Xue(_1, _1);
	}
}
