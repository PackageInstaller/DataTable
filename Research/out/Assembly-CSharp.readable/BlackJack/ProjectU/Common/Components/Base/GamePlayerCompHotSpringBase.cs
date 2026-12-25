using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompHotSpringBase : GamePlayerCompBase, IGamePlayerCompHotSpringBase, IGamePlayerComp, IGamePlayerHotSpringBase
{
	private IHotSpringDataContainerBase _0024uMb;

	protected IGamePlayerCompOperationalActivityBase m_compActivityBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompConditionBase m_compConditionBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected GamePlayerCompHotSpringBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "HotSpring";
	}

	public override void _0024Bxd()
	{
		base._0024Bxd();
		if (m_compActivityBase == null)
		{
			return;
		}
		m_compActivityBase.EventOnRuntimeRemoveOperationActivity -= (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_HotSpring)
			{
				_0024uMb._0024dcE();
			}
		};
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024uMb = _0024NrB()._0024QRd();
		m_compActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compConditionBase = _0024NrB()._0024aQD<IGamePlayerCompConditionBase>("Condition");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_HotSpring)
			{
				_0024uMb._0024dcE();
			}
		};
		return true;
	}

	public ConfigDataHotSpringGameInfo _0024vde()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compActivityBase._0024WZD(OperationalActivityType.OperationalActivityType_HotSpring, ActivtyOpenLimitFlag.InOperation);
		if (iLBOperationalActivityBase == null)
		{
			return null;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBOperationalActivityBase._0024Fke();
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

	public bool _0024Vde(int p1, out int p2)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_HotSpring, out p2))
		{
			return false;
		}
		ConfigDataHotSpringGameInfo configDataHotSpringGameInfo = _0024vde();
		if (configDataHotSpringGameInfo == null)
		{
			p2 = 15050;
			return false;
		}
		if (!configDataHotSpringGameInfo.LevelList.Contains(p1))
		{
			p2 = 15051;
			return false;
		}
		ConfigDataHotSpringLevelInfo configDataHotSpringLevelInfo = ConfigDataLoader.Instance.GetConfigDataHotSpringLevelInfo(p1);
		if (configDataHotSpringLevelInfo == null)
		{
			p2 = 15051;
			return false;
		}
		if (configDataHotSpringLevelInfo.PreId != 0)
		{
			ConfigDataHotSpringLevelInfo configDataHotSpringLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataHotSpringLevelInfo(configDataHotSpringLevelInfo.PreId);
			if (configDataHotSpringLevelInfo2 == null || _0024uMb._0024DcE(configDataHotSpringLevelInfo2.ID) < configDataHotSpringLevelInfo2.PassSocre)
			{
				p2 = 15052;
				return false;
			}
		}
		if (configDataHotSpringLevelInfo.SpringFestivalLevel > 0 && (!(m_compActivityBase._0024WZD(OperationalActivityType.OperationalActivityType_SpringFestival, ActivtyOpenLimitFlag.RewardEnd) is ILBSpringFestivalOperationalBase iLBSpringFestivalOperationalBase) || iLBSpringFestivalOperationalBase._0024hKe() < configDataHotSpringLevelInfo.SpringFestivalLevel))
		{
			p2 = 15053;
			return false;
		}
		if (!m_compConditionBase._0024cQD(configDataHotSpringLevelInfo.UnlockConditions, out p2))
		{
			return false;
		}
		if (_0024SzB(configDataHotSpringLevelInfo.GetNextLevelId()) && _0024uMb._0024DcE(p1) >= configDataHotSpringLevelInfo.PassSocre)
		{
			p2 = 15062;
			return false;
		}
		return true;
	}

	public bool _0024wde(int p1, int p2, HotSpringGameStatisticInfo p3, out int p4)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_HotSpring, out p4))
		{
			return false;
		}
		ConfigDataHotSpringGameInfo configDataHotSpringGameInfo = _0024vde();
		if (configDataHotSpringGameInfo == null)
		{
			p4 = 15050;
			return false;
		}
		if (p1 != _0024uMb._0024HcE() || p2 != _0024uMb._0024icE())
		{
			p4 = -33;
			return false;
		}
		if (p3 == null)
		{
			p4 = 15054;
			return false;
		}
		if (p3.Score < 0 || p3.Score > configDataHotSpringGameInfo.LevelScoreLimit)
		{
			p4 = 15055;
			return false;
		}
		foreach (HotSpringRoleInteractInfo roleInfo in p3.RoleInfos)
		{
			if (!_0024uMb._0024IcE(roleInfo.RoleId))
			{
				p4 = 15056;
				return false;
			}
			if (roleInfo.Feeling > configDataHotSpringGameInfo.LevelFeelingLimit)
			{
				p4 = 15057;
				return false;
			}
		}
		return true;
	}

	public bool _0024Wde(out int p1)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_HotSpring, out p1))
		{
			return false;
		}
		if (_0024vde() == null)
		{
			p1 = 15050;
			return false;
		}
		return true;
	}

	public bool _0024xde(int p1, int p2, out int p3)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_HotSpring, out p3))
		{
			return false;
		}
		if (_0024vde() == null)
		{
			p3 = 15050;
			return false;
		}
		ConfigDataHotSpringRoleInfo configDataHotSpringRoleInfo = ConfigDataLoader.Instance.GetConfigDataHotSpringRoleInfo(p1);
		if (configDataHotSpringRoleInfo == null)
		{
			p3 = 15059;
			return false;
		}
		if (p2 < 0 || p2 >= configDataHotSpringRoleInfo.FeelingRewards.Count)
		{
			p3 = -33;
			return false;
		}
		if (_0024uMb._0024EcE(p1) < configDataHotSpringRoleInfo.FeelingRewards.get_Item(p2).Key)
		{
			p3 = 15060;
			return false;
		}
		if (_0024uMb._0024gcE(p1, p2))
		{
			p3 = 15061;
			return false;
		}
		return true;
	}

	public bool _0024Xde(out int p1)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_HotSpring, out p1))
		{
			return false;
		}
		if (_0024vde() == null)
		{
			p1 = 15050;
			return false;
		}
		return true;
	}

	public int _0024yde(int p1)
	{
		return _0024uMb._0024EcE(p1);
	}

	public int _0024Yde(int p1)
	{
		return _0024uMb._0024hcE(p1);
	}

	private void _0024szB(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_HotSpring)
		{
			_0024uMb._0024dcE();
		}
	}

	private bool _0024SzB(int p1)
	{
		ConfigDataHotSpringLevelInfo configDataHotSpringLevelInfo = ConfigDataLoader.Instance.GetConfigDataHotSpringLevelInfo(p1);
		if (configDataHotSpringLevelInfo == null)
		{
			return false;
		}
		if (configDataHotSpringLevelInfo.SpringFestivalLevel > 0 && (!(m_compActivityBase._0024WZD(OperationalActivityType.OperationalActivityType_SpringFestival, ActivtyOpenLimitFlag.RewardEnd) is ILBSpringFestivalOperationalBase iLBSpringFestivalOperationalBase) || iLBSpringFestivalOperationalBase._0024hKe() < configDataHotSpringLevelInfo.SpringFestivalLevel))
		{
			return false;
		}
		int p2;
		return m_compConditionBase._0024cQD(configDataHotSpringLevelInfo.UnlockConditions, out p2);
	}

	protected void _0024tzB(int p1, int p2, List<int> p3)
	{
		_0024uMb._0024jcE(p1, p2, p3);
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.HotSpringStartGame));
	}

	protected void _0024TzB(int p1, HotSpringGameStatisticInfo p2)
	{
		_0024uMb._0024JcE();
		if (p2 == null)
		{
			return;
		}
		ConfigDataHotSpringGameInfo configDataHotSpringGameInfo = _0024vde();
		if (configDataHotSpringGameInfo == null)
		{
			return;
		}
		if (p2.Score > _0024uMb._0024DcE(p1))
		{
			_0024uMb._0024ecE(p1, p2.Score);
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
		foreach (HotSpringRoleInteractInfo roleInfo in p2.RoleInfos)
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
			HotSpringRoleInfo hotSpringRoleInfo = _0024uMb._0024fcE(roleInfo.RoleId);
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
			_0024uMb._0024FcE(roleInfo.RoleId, val4, val5, val6, val7);
		}
		GameEventDefault p3 = new GameEventDefault(GameEventIdDefine.HotSpringFinishGame, p1, p2.Score, num4, num5);
		m_compEventPipeBase._0024StD(p3);
	}

	protected void _0024uzB()
	{
		_0024uMb._0024JcE();
	}

	protected void _0024UzB(int p1, int p2)
	{
		_0024uMb._0024GcE(p1, p2);
	}
}
