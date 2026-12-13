using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompJiuruTowerBase : GamePlayerCompBase, IGamePlayerCompJiuruTowerBase, IGamePlayerComp, IGamePlayerJiuruTowerBase, ICustomizedProviderForBattle
{
	protected IJiuruTowerDataContainerBase m_dc;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompDataStatisticsBase m_compDataStatisticsBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompResourceBase m_compResourceBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompBackFlowBase m_compBackFlowBase;

	protected IOperateLog m_operateLog;

	public GamePlayerCompJiuruTowerBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override void _0024ZVd()
	{
		base._0024ZVd();
		if (m_compResourceBase == null)
		{
			return;
		}
		m_compBasicCtxBase.EventOnDailyRefresh -= () =>
		{
			if (m_compFuncOpenBase._0024BUD(GameFunctionType.GameFunctionType_JiuruTower))
			{
				if (m_dc._0024aBE(JiuruTowerType.JiuruTowerType_Main) < _0024HAe(JiuruTowerType.JiuruTowerType_Main))
				{
					m_dc._0024ABE(JiuruTowerType.JiuruTowerType_Main, _0024HAe(JiuruTowerType.JiuruTowerType_Main));
				}
				if (m_dc._0024aBE(JiuruTowerType.JiuruTowerType_Fire) < _0024HAe(JiuruTowerType.JiuruTowerType_Fire))
				{
					m_dc._0024ABE(JiuruTowerType.JiuruTowerType_Fire, _0024HAe(JiuruTowerType.JiuruTowerType_Fire));
				}
			}
		};
		m_compResourceBase.MonthCardValidEvent -= (int num2, bool flag) =>
		{
			if (!flag)
			{
				int num = m_compResourceBase._0024MKe(MonthCardEffectType.MonthCardEffectType_JiuruTowerMainTowerSweepTimes, num2);
				if (num != 0)
				{
					m_dc._0024ABE(JiuruTowerType.JiuruTowerType_Main, m_dc._0024aBE(JiuruTowerType.JiuruTowerType_Main) + num);
				}
				num = m_compResourceBase._0024MKe(MonthCardEffectType.MonthCardEffectType_JiuruTowerPropertyTowerSweepTimes, num2);
				if (num != 0)
				{
					m_dc._0024ABE(JiuruTowerType.JiuruTowerType_Fire, m_dc._0024aBE(JiuruTowerType.JiuruTowerType_Fire) + num);
				}
			}
		};
		m_compFuncOpenBase.EventGameFuncOpen -= (GameFunctionType gameFunctionType) =>
		{
			if (gameFunctionType == GameFunctionType.GameFunctionType_JiuruTower)
			{
				m_dc._0024ABE(JiuruTowerType.JiuruTowerType_Main, _0024HAe(JiuruTowerType.JiuruTowerType_Main));
				m_dc._0024ABE(JiuruTowerType.JiuruTowerType_Fire, _0024HAe(JiuruTowerType.JiuruTowerType_Fire));
				m_dc._0024ZbE(JiuruTowerType.JiuruTowerType_Main, int.MinValue);
				m_dc._0024ZbE(JiuruTowerType.JiuruTowerType_Fire, int.MinValue);
			}
		};
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		IGamePlayerCompOwner gamePlayerCompOwner = _0024fQB();
		m_dc = gamePlayerCompOwner._0024wqd();
		m_compBasicCtxBase = gamePlayerCompOwner._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBattleBase = gamePlayerCompOwner._0024ypD<IGamePlayerCompBattleBase>("Battle");
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compDataStatisticsBase = gamePlayerCompOwner._0024ypD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		m_compBagBase = gamePlayerCompOwner._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compResourceBase = _0024fQB()._0024ypD<IGamePlayerCompResourceBase>("Resource");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBackFlowBase = _0024fQB()._0024ypD<IGamePlayerCompBackFlowBase>("BackFlow");
		m_operateLog = gamePlayerCompOwner._0024zpD().GetOperateLog();
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		m_compBattleBase._0024Ikd(this);
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			if (m_compFuncOpenBase._0024BUD(GameFunctionType.GameFunctionType_JiuruTower))
			{
				if (m_dc._0024aBE(JiuruTowerType.JiuruTowerType_Main) < _0024HAe(JiuruTowerType.JiuruTowerType_Main))
				{
					m_dc._0024ABE(JiuruTowerType.JiuruTowerType_Main, _0024HAe(JiuruTowerType.JiuruTowerType_Main));
				}
				if (m_dc._0024aBE(JiuruTowerType.JiuruTowerType_Fire) < _0024HAe(JiuruTowerType.JiuruTowerType_Fire))
				{
					m_dc._0024ABE(JiuruTowerType.JiuruTowerType_Fire, _0024HAe(JiuruTowerType.JiuruTowerType_Fire));
				}
			}
		};
		m_compFuncOpenBase.EventGameFuncOpen += (GameFunctionType gameFunctionType) =>
		{
			if (gameFunctionType == GameFunctionType.GameFunctionType_JiuruTower)
			{
				m_dc._0024ABE(JiuruTowerType.JiuruTowerType_Main, _0024HAe(JiuruTowerType.JiuruTowerType_Main));
				m_dc._0024ABE(JiuruTowerType.JiuruTowerType_Fire, _0024HAe(JiuruTowerType.JiuruTowerType_Fire));
				m_dc._0024ZbE(JiuruTowerType.JiuruTowerType_Main, int.MinValue);
				m_dc._0024ZbE(JiuruTowerType.JiuruTowerType_Fire, int.MinValue);
			}
		};
		m_compResourceBase.MonthCardValidEvent += (int num2, bool flag) =>
		{
			if (!flag)
			{
				int num = m_compResourceBase._0024MKe(MonthCardEffectType.MonthCardEffectType_JiuruTowerMainTowerSweepTimes, num2);
				if (num != 0)
				{
					m_dc._0024ABE(JiuruTowerType.JiuruTowerType_Main, m_dc._0024aBE(JiuruTowerType.JiuruTowerType_Main) + num);
				}
				num = m_compResourceBase._0024MKe(MonthCardEffectType.MonthCardEffectType_JiuruTowerPropertyTowerSweepTimes, num2);
				if (num != 0)
				{
					m_dc._0024ABE(JiuruTowerType.JiuruTowerType_Fire, m_dc._0024aBE(JiuruTowerType.JiuruTowerType_Fire) + num);
				}
			}
		};
		return true;
	}

	public override string GetName()
	{
		return "JiuruTower";
	}

	private IEnumerable<int> _0024UYB(int _1)
	{
		return m_dc._0024EBE(_1);
	}

	public bool _0024dAe()
	{
		return m_dc._0024BBE(JiuruTowerType.JiuruTowerType_Main) == 0;
	}

	public bool _0024DAe(JiuruTowerType _1)
	{
		return true;
	}

	public bool _0024eAe(JiuruTowerType _1, int _1, int _1, out int _1)
	{
		if (!_0024vYB(_1, _1, out _1))
		{
			return false;
		}
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(_1);
		if (_1 == 0)
		{
			if (configDataJiuruTowerLevelInfo.SubLevelList.Count > 0)
			{
				_1 = 10040;
				return false;
			}
		}
		else if (!configDataJiuruTowerLevelInfo.SubLevelList.Contains(_1))
		{
			_1 = 10040;
			return false;
		}
		if (!_0024FAe(_1))
		{
			_1 = 10043;
			return false;
		}
		int num = m_dc._0024BBE(_1);
		if (configDataJiuruTowerLevelInfo.Level == num + 1 && !m_compBasicCtxBase._0024ZiD(configDataJiuruTowerLevelInfo.EnergyCost))
		{
			_1 = 2005;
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

	public bool _0024EAe(int _1, out int _1)
	{
		_1 = 0;
		if (!m_dc._0024fBE().TryGetValue(_1, out var _))
		{
			_1 = 10046;
			return false;
		}
		return true;
	}

	public bool _0024fAe(JiuruTowerType _1, int _1, out int _1)
	{
		_1 = 0;
		int num = m_dc._0024BBE(_1);
		if (num <= 0)
		{
			_1 = 10040;
			return false;
		}
		ConfigDataJiuruTowerLevelInfo jiuruTowerLevelInfo = ConfigDataLoader.Instance.GetJiuruTowerLevelInfo(_1, num);
		if (jiuruTowerLevelInfo == null)
		{
			_1 = 10040;
			return false;
		}
		if (_1 < 0 || jiuruTowerLevelInfo.SweepDropList.Count <= _1)
		{
			_1 = 10040;
			return false;
		}
		if (!_0024vYB(_1, jiuruTowerLevelInfo.ID, out _1))
		{
			return false;
		}
		if (!m_compBasicCtxBase._0024ZiD(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_JiuruTowerSweepEnergyCost)))
		{
			_1 = 2005;
			return false;
		}
		return true;
	}

	public bool _0024FAe(int _1)
	{
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(_1);
		if (configDataJiuruTowerLevelInfo == null)
		{
			return false;
		}
		return configDataJiuruTowerLevelInfo.UnlockType switch
		{
			JiuruTowerUnlockType.JiuruTowerUnlockType_None => true, 
			JiuruTowerUnlockType.JiuruTowerUnlockType_MainTowerPass => m_dc._0024BBE(JiuruTowerType.JiuruTowerType_Main) >= configDataJiuruTowerLevelInfo.UnlockParam, 
			JiuruTowerUnlockType.JiuruTowerUnlockType_PropertyTowerTotalPass => m_dc._0024cBE() >= configDataJiuruTowerLevelInfo.UnlockParam, 
			_ => false, 
		};
	}

	public int _0024gAe(JiuruTowerType _1)
	{
		return m_dc._0024BBE(_1);
	}

	public int _0024GAe(JiuruTowerType _1)
	{
		return m_dc._0024aBE(_1);
	}

	public Dictionary<int, JiuruTowerFormationInfo> _0024hAe()
	{
		return m_dc._0024fBE();
	}

	public int _0024HAe(JiuruTowerType _1)
	{
		if (_1 == JiuruTowerType.JiuruTowerType_Main)
		{
			return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_JiuruTowerMainTowerDailyTimes) + m_compResourceBase._0024bZD(MonthCardEffectType.MonthCardEffectType_JiuruTowerMainTowerSweepTimes);
		}
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_JiuruTowerPropertyTowerDailyTimes) + m_compResourceBase._0024bZD(MonthCardEffectType.MonthCardEffectType_JiuruTowerPropertyTowerSweepTimes);
	}

	public int _0024iAe()
	{
		return m_dc._0024FBE();
	}

	public void _0024WGe(JiuruTowerType _1, int _1)
	{
		m_dc._0024ABE(_1, m_dc._0024aBE(_1) + _1);
	}

	protected bool _0024vYB(JiuruTowerType _1, int _1, out int _1)
	{
		_1 = 0;
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(_1);
		if (configDataJiuruTowerLevelInfo == null || configDataJiuruTowerLevelInfo.TowerType != _1)
		{
			_1 = 10040;
			return false;
		}
		if (!_0024DAe(_1))
		{
			_1 = 10041;
			return false;
		}
		if (m_compBagBase._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		return true;
	}

	protected void _0024VYB(JiuruTowerType _1, int _1, int _1)
	{
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(_1);
		if (_1 == 0 && m_dc._0024fBE().Count != 0)
		{
			int num = m_dc._0024BBE(JiuruTowerType.JiuruTowerType_Main);
			ConfigDataJiuruTowerLevelInfo jiuruTowerLevelInfo = ConfigDataLoader.Instance.GetJiuruTowerLevelInfo(JiuruTowerType.JiuruTowerType_Main, num);
			if (jiuruTowerLevelInfo != null && jiuruTowerLevelInfo.SubLevelList.Count == m_dc._0024fBE().Count)
			{
				m_dc._0024bBE();
			}
		}
		int num2 = configDataJiuruTowerLevelInfo.BattleSceneId;
		if (_1 > 0)
		{
			num2 = ConfigDataLoader.Instance.GetConfigDataJiuruSubLevelInfo(_1)?.BattleSceneId ?? (-1);
		}
		m_compBattleBase._0024JJd(BattleType.BattleType_JiuruTower, (int)_1, _1, _1, num2);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_JiuruTower, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	protected void _0024wYB(JiuruTowerType _1, int _1, int _1, bool _1, List<int> _1, List<int> _1)
	{
		if (_1)
		{
			ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(_1);
			int num = m_dc._0024BBE(_1);
			if (configDataJiuruTowerLevelInfo.Level == num + 1)
			{
				string text = ((_1 == 0) ? _1.ToString() : (_1 + "-" + _1));
				m_compBasicCtxBase._0024BjD(-configDataJiuruTowerLevelInfo.EnergyCost, GameFunctionType.GameFunctionType_JiuruTower, _1: true, text);
				m_compBasicCtxBase._0024bjD(configDataJiuruTowerLevelInfo.PlayerExp, GameFunctionType.GameFunctionType_JiuruTower, text);
				if (_1 != null && _1.Count > 0)
				{
					foreach (int item in _1)
					{
						m_compCharacterBase._0024smD(item, configDataJiuruTowerLevelInfo.CharExp, GameFunctionType.GameFunctionType_JiuruTower);
					}
				}
				bool flag = m_dc._0024eBE(_1);
				if (_1 > 0)
				{
					m_dc._0024dBE(_1, _1);
				}
				if ((_1 == 0) | flag)
				{
					if (_1 != null)
					{
						foreach (int item2 in _1)
						{
							m_compBattleBase._0024WJd(item2);
						}
					}
					m_dc._0024CBE(_1);
				}
				_0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe")._0024QsD(new GameEventDefault(GameEventIdDefine.JiuruTowerVictory, (int)_1, _1, _1));
			}
		}
		m_operateLog.OutputWebActivityPveBattleInfo(WebActivityEventId.WebActivityEventId_FinishJiuruTower, _1);
		m_compBattleBase._0024pJd();
	}

	protected void _0024WYB(int _1)
	{
		m_dc._0024DBE(_1);
	}

	protected void _0024xYB(JiuruTowerType _1, int _1)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_JiuruTowerSweepEnergyCost);
		m_compBasicCtxBase._0024BjD(-configDataConfigableConstInt, GameFunctionType.GameFunctionType_JiuruTowerSweep);
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_JiuruTowerSweepPlayerExp);
		m_compBasicCtxBase._0024bjD(configDataConfigableConstInt2, GameFunctionType.GameFunctionType_JiuruTowerSweep);
		_0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe")._0024QsD(new EnumableGameEvent(GameEventIdDefine.JiuruTowerSweepFinished, (int)_1, _1));
		m_dc._0024ABE(_1, m_dc._0024aBE(_1) - 1);
		m_operateLog.OutputWebActivityPveBattleInfo(WebActivityEventId.WebActivityEventId_FinishJiuruTower, true);
	}

	protected virtual void _0024xGe()
	{
		if (m_compFuncOpenBase._0024BUD(GameFunctionType.GameFunctionType_JiuruTower))
		{
			if (m_dc._0024aBE(JiuruTowerType.JiuruTowerType_Main) < _0024HAe(JiuruTowerType.JiuruTowerType_Main))
			{
				m_dc._0024ABE(JiuruTowerType.JiuruTowerType_Main, _0024HAe(JiuruTowerType.JiuruTowerType_Main));
			}
			if (m_dc._0024aBE(JiuruTowerType.JiuruTowerType_Fire) < _0024HAe(JiuruTowerType.JiuruTowerType_Fire))
			{
				m_dc._0024ABE(JiuruTowerType.JiuruTowerType_Fire, _0024HAe(JiuruTowerType.JiuruTowerType_Fire));
			}
		}
	}

	protected void _0024XYB(GameFunctionType _1)
	{
		if (_1 == GameFunctionType.GameFunctionType_JiuruTower)
		{
			m_dc._0024ABE(JiuruTowerType.JiuruTowerType_Main, _0024HAe(JiuruTowerType.JiuruTowerType_Main));
			m_dc._0024ABE(JiuruTowerType.JiuruTowerType_Fire, _0024HAe(JiuruTowerType.JiuruTowerType_Fire));
			m_dc._0024ZbE(JiuruTowerType.JiuruTowerType_Main, int.MinValue);
			m_dc._0024ZbE(JiuruTowerType.JiuruTowerType_Fire, int.MinValue);
		}
	}

	protected void _0024yYB(int _1, bool _1)
	{
		if (!_1)
		{
			int num = m_compResourceBase._0024MKe(MonthCardEffectType.MonthCardEffectType_JiuruTowerMainTowerSweepTimes, _1);
			if (num != 0)
			{
				m_dc._0024ABE(JiuruTowerType.JiuruTowerType_Main, m_dc._0024aBE(JiuruTowerType.JiuruTowerType_Main) + num);
			}
			num = m_compResourceBase._0024MKe(MonthCardEffectType.MonthCardEffectType_JiuruTowerPropertyTowerSweepTimes, _1);
			if (num != 0)
			{
				m_dc._0024ABE(JiuruTowerType.JiuruTowerType_Fire, m_dc._0024aBE(JiuruTowerType.JiuruTowerType_Fire) + num);
			}
		}
	}

	public bool _0024XGe(JiuruTowerType _1, int _1, int _1)
	{
		if (m_compBattleBase._0024iJd() != BattleType.BattleType_JiuruTower)
		{
			return false;
		}
		if (m_compBattleBase._0024IJd(0) != (int)_1)
		{
			return false;
		}
		int num = m_compBattleBase._0024IJd(1);
		if (num <= 0)
		{
			return false;
		}
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(num);
		if (configDataJiuruTowerLevelInfo == null)
		{
			return false;
		}
		if (configDataJiuruTowerLevelInfo.Level < _1 || configDataJiuruTowerLevelInfo.Level > _1)
		{
			return false;
		}
		return true;
	}

	private IEnumerable<BattleType> _0024yGe()
	{
		return new List<BattleType> { BattleType.BattleType_JiuruTower };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Pkd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yGe
		return this._0024yGe();
	}

	private bool _0024YGe(BattleType _1, out int _1)
	{
		if (_1 == BattleType.BattleType_JiuruTower)
		{
			_1 = 0;
			return true;
		}
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024qkd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $YGe
		return this._0024YGe(_1, out _1);
	}

	private IEnumerable<int> _0024zGe(BattleType _1)
	{
		JiuruTowerType jiuruTowerType = (JiuruTowerType)m_compBattleBase._0024IJd(0);
		int num = m_compBattleBase._0024IJd(1);
		int num2 = m_compBattleBase._0024IJd(2);
		if (jiuruTowerType != JiuruTowerType.JiuruTowerType_Main || num2 == 0)
		{
			return null;
		}
		int num3 = m_dc._0024BBE(jiuruTowerType);
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(num);
		if (configDataJiuruTowerLevelInfo == null)
		{
			return null;
		}
		if (configDataJiuruTowerLevelInfo.Level != num3 + 1)
		{
			return null;
		}
		return _0024UYB(num2);
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Qkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $zGe
		return this._0024zGe(_1);
	}

	private BattleBase _0024ZGe(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024rkd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ZGe
		return this._0024ZGe(_1, _1);
	}

	private void _0024ahe(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024Rkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ahe
		this._0024ahe(_1);
	}

	private void _0024Ahe(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024skd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ahe
		this._0024Ahe(_1, out _1);
	}

	private BattleCamp _0024bhe(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Skd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bhe
		return this._0024bhe(_1);
	}

	private bool _0024Bhe(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024tkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Bhe
		return this._0024Bhe(_1);
	}

	private bool _0024che(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $che
		return this._0024che(_1, _1, out _1);
	}

	public bool _0024wjd(BattleType _1)
	{
		return false;
	}

	public bool _0024Wjd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024Che(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024ukd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Che
		this._0024Che(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024dhe(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024Ukd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dhe
		this._0024dhe(_1, ref _1, ref _1, _1);
	}

	private void _0024Dhe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Dhe
		this._0024Dhe(_1, _1, ref _1, ref _1);
	}

	private void _0024ehe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		int num = m_compBattleBase._0024IJd(1);
		int num2 = m_compBattleBase._0024IJd(2);
		List<int> list = new List<int>();
		if (num2 == 0)
		{
			ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(num);
			if (configDataJiuruTowerLevelInfo != null)
			{
				list.AddRange(configDataJiuruTowerLevelInfo.AffixIdList);
			}
		}
		else
		{
			ConfigDataJiuruSubLevelInfo configDataJiuruSubLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruSubLevelInfo(num2);
			if (configDataJiuruSubLevelInfo != null)
			{
				list.AddRange(configDataJiuruSubLevelInfo.AffixIdList);
			}
		}
		if (list.Count > 0)
		{
			foreach (int item in list)
			{
				ConfigDataJiuruAffixInfo configDataJiuruAffixInfo = ConfigDataLoader.Instance.GetConfigDataJiuruAffixInfo(item);
				if (configDataJiuruAffixInfo != null && configDataJiuruAffixInfo.Type == JiuruAffixType.JiuruAffixType_Buff)
				{
					if (configDataJiuruAffixInfo.EffectTarget == JiuruAffixEffectTarget.JiuruAffixEffectTarget_Both)
					{
						_1.AddRange(configDataJiuruAffixInfo.ParamList);
						_1.AddRange(configDataJiuruAffixInfo.ParamList);
					}
					else if (configDataJiuruAffixInfo.EffectTarget == JiuruAffixEffectTarget.JiuruAffixEffectTarget_Side)
					{
						_1.AddRange(configDataJiuruAffixInfo.ParamList);
					}
					else if (configDataJiuruAffixInfo.EffectTarget == JiuruAffixEffectTarget.JiuruAffixEffectTarget_Enemy)
					{
						_1.AddRange(configDataJiuruAffixInfo.ParamList);
					}
				}
			}
		}
		List<int> list2 = m_compBackFlowBase._0024IhD(BackFlowBlessFunType.BackFlowBlessFunType_JiuruTower);
		if (list2 != null && list2.Count > 0)
		{
			_0024gQB("GetBattleCustomizedAssists - backflow.bless:{0} supported", list2);
			_1.AddRange(list2);
		}
	}

	void ICustomizedProviderForBattle._0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ehe
		this._0024ehe(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024Ehe(BattleType _1)
	{
		int[] array = m_compBattleBase._0024jJd();
		if (array.Length < 3)
		{
			return EnumerableEmptyRefs.EmptyInts;
		}
		int num = array[1];
		int num2 = array[2];
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		if (num2 == 0)
		{
			ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(num);
			if (configDataJiuruTowerLevelInfo != null)
			{
				list2.AddRange(configDataJiuruTowerLevelInfo.AffixIdList);
			}
		}
		else
		{
			ConfigDataJiuruSubLevelInfo configDataJiuruSubLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruSubLevelInfo(num2);
			if (configDataJiuruSubLevelInfo != null)
			{
				list2.AddRange(configDataJiuruSubLevelInfo.AffixIdList);
			}
		}
		if (list2.Count > 0)
		{
			foreach (int item in list2)
			{
				ConfigDataJiuruAffixInfo configDataJiuruAffixInfo = ConfigDataLoader.Instance.GetConfigDataJiuruAffixInfo(item);
				if (configDataJiuruAffixInfo != null && configDataJiuruAffixInfo.Type == JiuruAffixType.JiuruAffixType_EventTrigger)
				{
					list.AddRange(configDataJiuruAffixInfo.ParamList);
				}
			}
		}
		return list;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024wkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ehe
		return this._0024Ehe(_1);
	}
}
