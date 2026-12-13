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

	public override void _0024Vrd()
	{
		base._0024Vrd();
		if (m_compResourceBase == null)
		{
			return;
		}
		m_compBasicCtxBase.EventOnDailyRefresh -= () =>
		{
			if (m_compFuncOpenBase._0024LpD(GameFunctionType.GameFunctionType_JiuruTower))
			{
				if (m_dc._0024gve(JiuruTowerType.JiuruTowerType_Main) < _0024qvD(JiuruTowerType.JiuruTowerType_Main))
				{
					m_dc._0024Gve(JiuruTowerType.JiuruTowerType_Main, _0024qvD(JiuruTowerType.JiuruTowerType_Main));
				}
				if (m_dc._0024gve(JiuruTowerType.JiuruTowerType_Fire) < _0024qvD(JiuruTowerType.JiuruTowerType_Fire))
				{
					m_dc._0024Gve(JiuruTowerType.JiuruTowerType_Fire, _0024qvD(JiuruTowerType.JiuruTowerType_Fire));
				}
			}
		};
		m_compResourceBase.MonthCardValidEvent -= (int num2, bool flag) =>
		{
			if (!flag)
			{
				int num = m_compResourceBase._0024AEe(MonthCardEffectType.MonthCardEffectType_JiuruTowerMainTowerSweepTimes, num2);
				if (num != 0)
				{
					m_dc._0024Gve(JiuruTowerType.JiuruTowerType_Main, m_dc._0024gve(JiuruTowerType.JiuruTowerType_Main) + num);
				}
				num = m_compResourceBase._0024AEe(MonthCardEffectType.MonthCardEffectType_JiuruTowerPropertyTowerSweepTimes, num2);
				if (num != 0)
				{
					m_dc._0024Gve(JiuruTowerType.JiuruTowerType_Fire, m_dc._0024gve(JiuruTowerType.JiuruTowerType_Fire) + num);
				}
			}
		};
		m_compFuncOpenBase.EventGameFuncOpen -= (GameFunctionType gameFunctionType) =>
		{
			if (gameFunctionType == GameFunctionType.GameFunctionType_JiuruTower)
			{
				m_dc._0024Gve(JiuruTowerType.JiuruTowerType_Main, _0024qvD(JiuruTowerType.JiuruTowerType_Main));
				m_dc._0024Gve(JiuruTowerType.JiuruTowerType_Fire, _0024qvD(JiuruTowerType.JiuruTowerType_Fire));
				m_dc._0024Fve(JiuruTowerType.JiuruTowerType_Main, int.MinValue);
				m_dc._0024Fve(JiuruTowerType.JiuruTowerType_Fire, int.MinValue);
			}
		};
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		IGamePlayerCompOwner gamePlayerCompOwner = _0024kPB();
		m_dc = gamePlayerCompOwner._0024tLd();
		m_compBasicCtxBase = gamePlayerCompOwner._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBattleBase = gamePlayerCompOwner._0024ikD<IGamePlayerCompBattleBase>("Battle");
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compDataStatisticsBase = gamePlayerCompOwner._0024ikD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		m_compBagBase = gamePlayerCompOwner._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compResourceBase = _0024kPB()._0024ikD<IGamePlayerCompResourceBase>("Resource");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBackFlowBase = _0024kPB()._0024ikD<IGamePlayerCompBackFlowBase>("BackFlow");
		m_operateLog = gamePlayerCompOwner._0024jkD().GetOperateLog();
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		m_compBattleBase._0024gFd(this);
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			if (m_compFuncOpenBase._0024LpD(GameFunctionType.GameFunctionType_JiuruTower))
			{
				if (m_dc._0024gve(JiuruTowerType.JiuruTowerType_Main) < _0024qvD(JiuruTowerType.JiuruTowerType_Main))
				{
					m_dc._0024Gve(JiuruTowerType.JiuruTowerType_Main, _0024qvD(JiuruTowerType.JiuruTowerType_Main));
				}
				if (m_dc._0024gve(JiuruTowerType.JiuruTowerType_Fire) < _0024qvD(JiuruTowerType.JiuruTowerType_Fire))
				{
					m_dc._0024Gve(JiuruTowerType.JiuruTowerType_Fire, _0024qvD(JiuruTowerType.JiuruTowerType_Fire));
				}
			}
		};
		m_compFuncOpenBase.EventGameFuncOpen += (GameFunctionType gameFunctionType) =>
		{
			if (gameFunctionType == GameFunctionType.GameFunctionType_JiuruTower)
			{
				m_dc._0024Gve(JiuruTowerType.JiuruTowerType_Main, _0024qvD(JiuruTowerType.JiuruTowerType_Main));
				m_dc._0024Gve(JiuruTowerType.JiuruTowerType_Fire, _0024qvD(JiuruTowerType.JiuruTowerType_Fire));
				m_dc._0024Fve(JiuruTowerType.JiuruTowerType_Main, int.MinValue);
				m_dc._0024Fve(JiuruTowerType.JiuruTowerType_Fire, int.MinValue);
			}
		};
		m_compResourceBase.MonthCardValidEvent += (int num2, bool flag) =>
		{
			if (!flag)
			{
				int num = m_compResourceBase._0024AEe(MonthCardEffectType.MonthCardEffectType_JiuruTowerMainTowerSweepTimes, num2);
				if (num != 0)
				{
					m_dc._0024Gve(JiuruTowerType.JiuruTowerType_Main, m_dc._0024gve(JiuruTowerType.JiuruTowerType_Main) + num);
				}
				num = m_compResourceBase._0024AEe(MonthCardEffectType.MonthCardEffectType_JiuruTowerPropertyTowerSweepTimes, num2);
				if (num != 0)
				{
					m_dc._0024Gve(JiuruTowerType.JiuruTowerType_Fire, m_dc._0024gve(JiuruTowerType.JiuruTowerType_Fire) + num);
				}
			}
		};
		return true;
	}

	public override string GetName()
	{
		return "JiuruTower";
	}

	private IEnumerable<int> _0024UXB(int _1)
	{
		return m_dc._0024Kve(_1);
	}

	public bool _0024LvD()
	{
		return m_dc._0024Hve(JiuruTowerType.JiuruTowerType_Main) == 0;
	}

	public bool _0024mvD(JiuruTowerType _1)
	{
		return true;
	}

	public bool _0024MvD(JiuruTowerType _1, int _1, int _1, out int _1)
	{
		if (!_0024vXB(_1, _1, out _1))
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
		if (!_0024ovD(_1))
		{
			_1 = 10043;
			return false;
		}
		int num = m_dc._0024Hve(_1);
		if (configDataJiuruTowerLevelInfo.Level == num + 1 && !m_compBasicCtxBase._0024bDD(configDataJiuruTowerLevelInfo.EnergyCost))
		{
			_1 = 2005;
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

	public bool _0024nvD(int _1, out int _1)
	{
		_1 = 0;
		if (!m_dc._0024lve().TryGetValue(_1, out var _))
		{
			_1 = 10046;
			return false;
		}
		return true;
	}

	public bool _0024NvD(JiuruTowerType _1, int _1, out int _1)
	{
		_1 = 0;
		int num = m_dc._0024Hve(_1);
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
		if (!_0024vXB(_1, jiuruTowerLevelInfo.ID, out _1))
		{
			return false;
		}
		if (!m_compBasicCtxBase._0024bDD(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_JiuruTowerSweepEnergyCost)))
		{
			_1 = 2005;
			return false;
		}
		return true;
	}

	public bool _0024ovD(int _1)
	{
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(_1);
		if (configDataJiuruTowerLevelInfo == null)
		{
			return false;
		}
		return configDataJiuruTowerLevelInfo.UnlockType switch
		{
			JiuruTowerUnlockType.JiuruTowerUnlockType_None => true, 
			JiuruTowerUnlockType.JiuruTowerUnlockType_MainTowerPass => m_dc._0024Hve(JiuruTowerType.JiuruTowerType_Main) >= configDataJiuruTowerLevelInfo.UnlockParam, 
			JiuruTowerUnlockType.JiuruTowerUnlockType_PropertyTowerTotalPass => m_dc._0024ive() >= configDataJiuruTowerLevelInfo.UnlockParam, 
			_ => false, 
		};
	}

	public int _0024OvD(JiuruTowerType _1)
	{
		return m_dc._0024Hve(_1);
	}

	public int _0024pvD(JiuruTowerType _1)
	{
		return m_dc._0024gve(_1);
	}

	public Dictionary<int, JiuruTowerFormationInfo> _0024PvD()
	{
		return m_dc._0024lve();
	}

	public int _0024qvD(JiuruTowerType _1)
	{
		if (_1 == JiuruTowerType.JiuruTowerType_Main)
		{
			return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_JiuruTowerMainTowerDailyTimes) + m_compResourceBase._0024JuD(MonthCardEffectType.MonthCardEffectType_JiuruTowerMainTowerSweepTimes);
		}
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_JiuruTowerPropertyTowerDailyTimes) + m_compResourceBase._0024JuD(MonthCardEffectType.MonthCardEffectType_JiuruTowerPropertyTowerSweepTimes);
	}

	public int _0024QvD()
	{
		return m_dc._0024Lve();
	}

	public void _0024zAe(JiuruTowerType _1, int _1)
	{
		m_dc._0024Gve(_1, m_dc._0024gve(_1) + _1);
	}

	protected bool _0024vXB(JiuruTowerType _1, int _1, out int _1)
	{
		_1 = 0;
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(_1);
		if (configDataJiuruTowerLevelInfo == null || configDataJiuruTowerLevelInfo.TowerType != _1)
		{
			_1 = 10040;
			return false;
		}
		if (!_0024mvD(_1))
		{
			_1 = 10041;
			return false;
		}
		if (m_compBagBase._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		return true;
	}

	protected void _0024VXB(JiuruTowerType _1, int _1, int _1)
	{
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(_1);
		if (_1 == 0 && m_dc._0024lve().Count != 0)
		{
			int num = m_dc._0024Hve(JiuruTowerType.JiuruTowerType_Main);
			ConfigDataJiuruTowerLevelInfo jiuruTowerLevelInfo = ConfigDataLoader.Instance.GetJiuruTowerLevelInfo(JiuruTowerType.JiuruTowerType_Main, num);
			if (jiuruTowerLevelInfo != null && jiuruTowerLevelInfo.SubLevelList.Count == m_dc._0024lve().Count)
			{
				m_dc._0024hve();
			}
		}
		int num2 = configDataJiuruTowerLevelInfo.BattleSceneId;
		if (_1 > 0)
		{
			num2 = ConfigDataLoader.Instance.GetConfigDataJiuruSubLevelInfo(_1)?.BattleSceneId ?? (-1);
		}
		m_compBattleBase._0024Hfd(BattleType.BattleType_JiuruTower, (int)_1, _1, _1, num2);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_JiuruTower, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	protected void _0024wXB(JiuruTowerType _1, int _1, int _1, bool _1, List<int> _1, List<int> _1)
	{
		if (_1)
		{
			ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(_1);
			int num = m_dc._0024Hve(_1);
			if (configDataJiuruTowerLevelInfo.Level == num + 1)
			{
				string text = ((_1 == 0) ? _1.ToString() : (_1 + "-" + _1));
				m_compBasicCtxBase._0024deD(-configDataJiuruTowerLevelInfo.EnergyCost, GameFunctionType.GameFunctionType_JiuruTower, _1: true, text);
				m_compBasicCtxBase._0024CeD(configDataJiuruTowerLevelInfo.PlayerExp, GameFunctionType.GameFunctionType_JiuruTower, text);
				if (_1 != null && _1.Count > 0)
				{
					foreach (int item in _1)
					{
						m_compCharacterBase._0024chD(item, configDataJiuruTowerLevelInfo.CharExp, GameFunctionType.GameFunctionType_JiuruTower);
					}
				}
				bool flag = m_dc._0024kve(_1);
				if (_1 > 0)
				{
					m_dc._0024jve(_1, _1);
				}
				if ((_1 == 0) | flag)
				{
					if (_1 != null)
					{
						foreach (int item2 in _1)
						{
							m_compBattleBase._0024Ufd(item2);
						}
					}
					m_dc._0024Ive(_1);
				}
				_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024AnD(new GameEventDefault(GameEventIdDefine.JiuruTowerVictory, (int)_1, _1, _1));
			}
		}
		m_operateLog.OutputWebActivityPveBattleInfo(WebActivityEventId.WebActivityEventId_FinishJiuruTower, _1);
		m_compBattleBase._0024nfd();
	}

	protected void _0024WXB(int _1)
	{
		m_dc._0024Jve(_1);
	}

	protected void _0024xXB(JiuruTowerType _1, int _1)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_JiuruTowerSweepEnergyCost);
		m_compBasicCtxBase._0024deD(-configDataConfigableConstInt, GameFunctionType.GameFunctionType_JiuruTowerSweep);
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_JiuruTowerSweepPlayerExp);
		m_compBasicCtxBase._0024CeD(configDataConfigableConstInt2, GameFunctionType.GameFunctionType_JiuruTowerSweep);
		_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024AnD(new EnumableGameEvent(GameEventIdDefine.JiuruTowerSweepFinished, (int)_1, _1));
		m_dc._0024Gve(_1, m_dc._0024gve(_1) - 1);
		m_operateLog.OutputWebActivityPveBattleInfo(WebActivityEventId.WebActivityEventId_FinishJiuruTower, true);
	}

	protected virtual void _0024ZAe()
	{
		if (m_compFuncOpenBase._0024LpD(GameFunctionType.GameFunctionType_JiuruTower))
		{
			if (m_dc._0024gve(JiuruTowerType.JiuruTowerType_Main) < _0024qvD(JiuruTowerType.JiuruTowerType_Main))
			{
				m_dc._0024Gve(JiuruTowerType.JiuruTowerType_Main, _0024qvD(JiuruTowerType.JiuruTowerType_Main));
			}
			if (m_dc._0024gve(JiuruTowerType.JiuruTowerType_Fire) < _0024qvD(JiuruTowerType.JiuruTowerType_Fire))
			{
				m_dc._0024Gve(JiuruTowerType.JiuruTowerType_Fire, _0024qvD(JiuruTowerType.JiuruTowerType_Fire));
			}
		}
	}

	protected void _0024XXB(GameFunctionType _1)
	{
		if (_1 == GameFunctionType.GameFunctionType_JiuruTower)
		{
			m_dc._0024Gve(JiuruTowerType.JiuruTowerType_Main, _0024qvD(JiuruTowerType.JiuruTowerType_Main));
			m_dc._0024Gve(JiuruTowerType.JiuruTowerType_Fire, _0024qvD(JiuruTowerType.JiuruTowerType_Fire));
			m_dc._0024Fve(JiuruTowerType.JiuruTowerType_Main, int.MinValue);
			m_dc._0024Fve(JiuruTowerType.JiuruTowerType_Fire, int.MinValue);
		}
	}

	protected void _0024yXB(int _1, bool _1)
	{
		if (!_1)
		{
			int num = m_compResourceBase._0024AEe(MonthCardEffectType.MonthCardEffectType_JiuruTowerMainTowerSweepTimes, _1);
			if (num != 0)
			{
				m_dc._0024Gve(JiuruTowerType.JiuruTowerType_Main, m_dc._0024gve(JiuruTowerType.JiuruTowerType_Main) + num);
			}
			num = m_compResourceBase._0024AEe(MonthCardEffectType.MonthCardEffectType_JiuruTowerPropertyTowerSweepTimes, _1);
			if (num != 0)
			{
				m_dc._0024Gve(JiuruTowerType.JiuruTowerType_Fire, m_dc._0024gve(JiuruTowerType.JiuruTowerType_Fire) + num);
			}
		}
	}

	public bool _0024abe(JiuruTowerType _1, int _1, int _1)
	{
		if (m_compBattleBase._0024gfd() != BattleType.BattleType_JiuruTower)
		{
			return false;
		}
		if (m_compBattleBase._0024Gfd(0) != (int)_1)
		{
			return false;
		}
		int num = m_compBattleBase._0024Gfd(1);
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

	private IEnumerable<BattleType> _0024Abe()
	{
		return new List<BattleType> { BattleType.BattleType_JiuruTower };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024nFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Abe
		return this._0024Abe();
	}

	private bool _0024bbe(BattleType _1, out int _1)
	{
		if (_1 == BattleType.BattleType_JiuruTower)
		{
			_1 = 0;
			return true;
		}
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024NFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bbe
		return this._0024bbe(_1, out _1);
	}

	private IEnumerable<int> _0024Bbe(BattleType _1)
	{
		JiuruTowerType jiuruTowerType = (JiuruTowerType)m_compBattleBase._0024Gfd(0);
		int num = m_compBattleBase._0024Gfd(1);
		int num2 = m_compBattleBase._0024Gfd(2);
		if (jiuruTowerType != JiuruTowerType.JiuruTowerType_Main || num2 == 0)
		{
			return null;
		}
		int num3 = m_dc._0024Hve(jiuruTowerType);
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(num);
		if (configDataJiuruTowerLevelInfo == null)
		{
			return null;
		}
		if (configDataJiuruTowerLevelInfo.Level != num3 + 1)
		{
			return null;
		}
		return _0024UXB(num2);
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024oFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Bbe
		return this._0024Bbe(_1);
	}

	private BattleBase _0024cbe(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024OFd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cbe
		return this._0024cbe(_1, _1);
	}

	private void _0024Cbe(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024pFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Cbe
		this._0024Cbe(_1);
	}

	private void _0024dbe(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024PFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dbe
		this._0024dbe(_1, out _1);
	}

	private BattleCamp _0024Dbe(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024qFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Dbe
		return this._0024Dbe(_1);
	}

	private bool _0024ebe(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024QFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ebe
		return this._0024ebe(_1);
	}

	private bool _0024Ebe(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ebe
		return this._0024Ebe(_1, _1, out _1);
	}

	public bool _0024uEd(BattleType _1)
	{
		return false;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024fbe(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fbe
		this._0024fbe(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024Fbe(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Fbe
		this._0024Fbe(_1, ref _1, ref _1, _1);
	}

	private void _0024gbe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gbe
		this._0024gbe(_1, _1, ref _1, ref _1);
	}

	private void _0024Gbe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		int num = m_compBattleBase._0024Gfd(1);
		int num2 = m_compBattleBase._0024Gfd(2);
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
		List<int> list2 = m_compBackFlowBase._0024kcD(BackFlowBlessFunType.BackFlowBlessFunType_JiuruTower);
		if (list2 != null && list2.Count > 0)
		{
			_0024lPB("GetBattleCustomizedAssists - backflow.bless:{0} supported", list2);
			_1.AddRange(list2);
		}
	}

	void ICustomizedProviderForBattle._0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Gbe
		this._0024Gbe(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024hbe(BattleType _1)
	{
		int[] array = m_compBattleBase._0024hfd();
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

	IEnumerable<int> ICustomizedProviderForBattle._0024TFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hbe
		return this._0024hbe(_1);
	}
}
