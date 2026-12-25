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

	public GamePlayerCompJiuruTowerBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override void _0024Bxd()
	{
		base._0024Bxd();
		if (m_compResourceBase == null)
		{
			return;
		}
		m_compBasicCtxBase.EventOnDailyRefresh -= () =>
		{
			if (m_compFuncOpenBase._0024DVD(GameFunctionType.GameFunctionType_JiuruTower))
			{
				if (m_dc._0024pCE(JiuruTowerType.JiuruTowerType_Main) < _0024JBe(JiuruTowerType.JiuruTowerType_Main))
				{
					m_dc._0024PCE(JiuruTowerType.JiuruTowerType_Main, _0024JBe(JiuruTowerType.JiuruTowerType_Main));
				}
				if (m_dc._0024pCE(JiuruTowerType.JiuruTowerType_Fire) < _0024JBe(JiuruTowerType.JiuruTowerType_Fire))
				{
					m_dc._0024PCE(JiuruTowerType.JiuruTowerType_Fire, _0024JBe(JiuruTowerType.JiuruTowerType_Fire));
				}
			}
		};
		m_compResourceBase.MonthCardValidEvent -= (int p1, bool p2) =>
		{
			if (!p2)
			{
				int num = m_compResourceBase._0024Bme(MonthCardEffectType.MonthCardEffectType_JiuruTowerMainTowerSweepTimes, p1);
				if (num != 0)
				{
					m_dc._0024PCE(JiuruTowerType.JiuruTowerType_Main, m_dc._0024pCE(JiuruTowerType.JiuruTowerType_Main) + num);
				}
				num = m_compResourceBase._0024Bme(MonthCardEffectType.MonthCardEffectType_JiuruTowerPropertyTowerSweepTimes, p1);
				if (num != 0)
				{
					m_dc._0024PCE(JiuruTowerType.JiuruTowerType_Fire, m_dc._0024pCE(JiuruTowerType.JiuruTowerType_Fire) + num);
				}
			}
		};
		m_compFuncOpenBase.EventGameFuncOpen -= (GameFunctionType p1) =>
		{
			if (p1 == GameFunctionType.GameFunctionType_JiuruTower)
			{
				m_dc._0024PCE(JiuruTowerType.JiuruTowerType_Main, _0024JBe(JiuruTowerType.JiuruTowerType_Main));
				m_dc._0024PCE(JiuruTowerType.JiuruTowerType_Fire, _0024JBe(JiuruTowerType.JiuruTowerType_Fire));
				m_dc._0024OCE(JiuruTowerType.JiuruTowerType_Main, int.MinValue);
				m_dc._0024OCE(JiuruTowerType.JiuruTowerType_Fire, int.MinValue);
			}
		};
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		IGamePlayerCompOwner gamePlayerCompOwner = _0024NrB();
		m_dc = gamePlayerCompOwner._0024yrd();
		m_compBasicCtxBase = gamePlayerCompOwner._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBattleBase = gamePlayerCompOwner._0024aQD<IGamePlayerCompBattleBase>("Battle");
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compDataStatisticsBase = gamePlayerCompOwner._0024aQD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		m_compBagBase = gamePlayerCompOwner._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compResourceBase = _0024NrB()._0024aQD<IGamePlayerCompResourceBase>("Resource");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBackFlowBase = _0024NrB()._0024aQD<IGamePlayerCompBackFlowBase>("BackFlow");
		m_operateLog = gamePlayerCompOwner._0024bQD().GetOperateLog();
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_compBattleBase._0024Kld(this);
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			if (m_compFuncOpenBase._0024DVD(GameFunctionType.GameFunctionType_JiuruTower))
			{
				if (m_dc._0024pCE(JiuruTowerType.JiuruTowerType_Main) < _0024JBe(JiuruTowerType.JiuruTowerType_Main))
				{
					m_dc._0024PCE(JiuruTowerType.JiuruTowerType_Main, _0024JBe(JiuruTowerType.JiuruTowerType_Main));
				}
				if (m_dc._0024pCE(JiuruTowerType.JiuruTowerType_Fire) < _0024JBe(JiuruTowerType.JiuruTowerType_Fire))
				{
					m_dc._0024PCE(JiuruTowerType.JiuruTowerType_Fire, _0024JBe(JiuruTowerType.JiuruTowerType_Fire));
				}
			}
		};
		m_compFuncOpenBase.EventGameFuncOpen += (GameFunctionType p1) =>
		{
			if (p1 == GameFunctionType.GameFunctionType_JiuruTower)
			{
				m_dc._0024PCE(JiuruTowerType.JiuruTowerType_Main, _0024JBe(JiuruTowerType.JiuruTowerType_Main));
				m_dc._0024PCE(JiuruTowerType.JiuruTowerType_Fire, _0024JBe(JiuruTowerType.JiuruTowerType_Fire));
				m_dc._0024OCE(JiuruTowerType.JiuruTowerType_Main, int.MinValue);
				m_dc._0024OCE(JiuruTowerType.JiuruTowerType_Fire, int.MinValue);
			}
		};
		m_compResourceBase.MonthCardValidEvent += (int p1, bool p2) =>
		{
			if (!p2)
			{
				int num = m_compResourceBase._0024Bme(MonthCardEffectType.MonthCardEffectType_JiuruTowerMainTowerSweepTimes, p1);
				if (num != 0)
				{
					m_dc._0024PCE(JiuruTowerType.JiuruTowerType_Main, m_dc._0024pCE(JiuruTowerType.JiuruTowerType_Main) + num);
				}
				num = m_compResourceBase._0024Bme(MonthCardEffectType.MonthCardEffectType_JiuruTowerPropertyTowerSweepTimes, p1);
				if (num != 0)
				{
					m_dc._0024PCE(JiuruTowerType.JiuruTowerType_Fire, m_dc._0024pCE(JiuruTowerType.JiuruTowerType_Fire) + num);
				}
			}
		};
		return true;
	}

	public override string GetName()
	{
		return "JiuruTower";
	}

	private IEnumerable<int> _0024gZB(int p1)
	{
		return m_dc._0024TCE(p1);
	}

	public bool _0024fBe()
	{
		return m_dc._0024QCE(JiuruTowerType.JiuruTowerType_Main) == 0;
	}

	public bool _0024FBe(JiuruTowerType p1)
	{
		return true;
	}

	public bool _0024gBe(JiuruTowerType p1, int p2, int p3, out int p4)
	{
		if (!_0024GZB(p1, p2, out p4))
		{
			return false;
		}
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(p2);
		if (p3 == 0)
		{
			if (configDataJiuruTowerLevelInfo.SubLevelList.Count > 0)
			{
				p4 = 10040;
				return false;
			}
		}
		else if (!configDataJiuruTowerLevelInfo.SubLevelList.Contains(p3))
		{
			p4 = 10040;
			return false;
		}
		if (!_0024HBe(p2))
		{
			p4 = 10043;
			return false;
		}
		int num = m_dc._0024QCE(p1);
		if (configDataJiuruTowerLevelInfo.Level == num + 1 && !m_compBasicCtxBase._0024BJD(configDataJiuruTowerLevelInfo.EnergyCost))
		{
			p4 = 2005;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p4 = 8946;
			return false;
		}
		return true;
	}

	public bool _0024GBe(int p1, out int p2)
	{
		p2 = 0;
		if (!m_dc._0024uCE().TryGetValue(p1, out var _))
		{
			p2 = 10046;
			return false;
		}
		return true;
	}

	public bool _0024hBe(JiuruTowerType p1, int p2, out int p3)
	{
		p3 = 0;
		int num = m_dc._0024QCE(p1);
		if (num <= 0)
		{
			p3 = 10040;
			return false;
		}
		ConfigDataJiuruTowerLevelInfo jiuruTowerLevelInfo = ConfigDataLoader.Instance.GetJiuruTowerLevelInfo(p1, num);
		if (jiuruTowerLevelInfo == null)
		{
			p3 = 10040;
			return false;
		}
		if (p2 < 0 || jiuruTowerLevelInfo.SweepDropList.Count <= p2)
		{
			p3 = 10040;
			return false;
		}
		if (!_0024GZB(p1, jiuruTowerLevelInfo.ID, out p3))
		{
			return false;
		}
		if (!m_compBasicCtxBase._0024BJD(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_JiuruTowerSweepEnergyCost)))
		{
			p3 = 2005;
			return false;
		}
		return true;
	}

	public bool _0024HBe(int p1)
	{
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(p1);
		if (configDataJiuruTowerLevelInfo == null)
		{
			return false;
		}
		return configDataJiuruTowerLevelInfo.UnlockType switch
		{
			JiuruTowerUnlockType.JiuruTowerUnlockType_None => true, 
			JiuruTowerUnlockType.JiuruTowerUnlockType_MainTowerPass => m_dc._0024QCE(JiuruTowerType.JiuruTowerType_Main) >= configDataJiuruTowerLevelInfo.UnlockParam, 
			JiuruTowerUnlockType.JiuruTowerUnlockType_PropertyTowerTotalPass => m_dc._0024rCE() >= configDataJiuruTowerLevelInfo.UnlockParam, 
			_ => false, 
		};
	}

	public int _0024iBe(JiuruTowerType p1)
	{
		return m_dc._0024QCE(p1);
	}

	public int _0024IBe(JiuruTowerType p1)
	{
		return m_dc._0024pCE(p1);
	}

	public Dictionary<int, JiuruTowerFormationInfo> _0024jBe()
	{
		return m_dc._0024uCE();
	}

	public int _0024JBe(JiuruTowerType p1)
	{
		if (p1 == JiuruTowerType.JiuruTowerType_Main)
		{
			return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_JiuruTowerMainTowerDailyTimes) + m_compResourceBase._0024dAe(MonthCardEffectType.MonthCardEffectType_JiuruTowerMainTowerSweepTimes);
		}
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_JiuruTowerPropertyTowerDailyTimes) + m_compResourceBase._0024dAe(MonthCardEffectType.MonthCardEffectType_JiuruTowerPropertyTowerSweepTimes);
	}

	public int _0024kBe()
	{
		return m_dc._0024UCE();
	}

	public void _0024hie(JiuruTowerType p1, int p2)
	{
		m_dc._0024PCE(p1, m_dc._0024pCE(p1) + p2);
	}

	protected bool _0024GZB(JiuruTowerType p1, int p2, out int p3)
	{
		p3 = 0;
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(p2);
		if (configDataJiuruTowerLevelInfo == null || configDataJiuruTowerLevelInfo.TowerType != p1)
		{
			p3 = 10040;
			return false;
		}
		if (!_0024FBe(p1))
		{
			p3 = 10041;
			return false;
		}
		if (m_compBagBase._0024TiD())
		{
			p3 = 3001;
			return false;
		}
		return true;
	}

	protected void _0024hZB(JiuruTowerType p1, int p2, int p3)
	{
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(p2);
		if (p3 == 0 && m_dc._0024uCE().Count != 0)
		{
			int p4 = m_dc._0024QCE(JiuruTowerType.JiuruTowerType_Main);
			ConfigDataJiuruTowerLevelInfo jiuruTowerLevelInfo = ConfigDataLoader.Instance.GetJiuruTowerLevelInfo(JiuruTowerType.JiuruTowerType_Main, p4);
			if (jiuruTowerLevelInfo != null && jiuruTowerLevelInfo.SubLevelList.Count == m_dc._0024uCE().Count)
			{
				m_dc._0024qCE();
			}
		}
		int num = configDataJiuruTowerLevelInfo.BattleSceneId;
		if (p3 > 0)
		{
			num = ConfigDataLoader.Instance.GetConfigDataJiuruSubLevelInfo(p3)?.BattleSceneId ?? (-1);
		}
		m_compBattleBase._0024LKd(BattleType.BattleType_JiuruTower, (int)p1, p2, p3, num);
		m_operateLog.OutputFightOperateLog(p2, BattleType.BattleType_JiuruTower, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	protected void _0024HZB(JiuruTowerType p1, int p2, int p3, bool p4, List<int> p5, List<int> p6)
	{
		if (p4)
		{
			ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(p2);
			int num = m_dc._0024QCE(p1);
			if (configDataJiuruTowerLevelInfo.Level == num + 1)
			{
				string text = ((p3 == 0) ? p2.ToString() : (p2 + "-" + p3));
				m_compBasicCtxBase._0024DkD(-configDataJiuruTowerLevelInfo.EnergyCost, GameFunctionType.GameFunctionType_JiuruTower, p3: true, text);
				m_compBasicCtxBase._0024dkD(configDataJiuruTowerLevelInfo.PlayerExp, GameFunctionType.GameFunctionType_JiuruTower, text);
				if (p5 != null && p5.Count > 0)
				{
					foreach (int item in p5)
					{
						m_compCharacterBase._0024unD(item, configDataJiuruTowerLevelInfo.CharExp, GameFunctionType.GameFunctionType_JiuruTower);
					}
				}
				bool flag = m_dc._0024tCE(p3);
				if (p3 > 0)
				{
					m_dc._0024sCE(p3, p5);
				}
				if ((p3 == 0) | flag)
				{
					if (p6 != null)
					{
						foreach (int item2 in p6)
						{
							m_compBattleBase._0024YKd(item2);
						}
					}
					m_dc._0024RCE(p1);
				}
				_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024StD(new GameEventDefault(GameEventIdDefine.JiuruTowerVictory, (int)p1, p2, p3));
			}
		}
		m_operateLog.OutputWebActivityPveBattleInfo(WebActivityEventId.WebActivityEventId_FinishJiuruTower, p4);
		m_compBattleBase._0024rKd();
	}

	protected void _0024iZB(int p1)
	{
		m_dc._0024SCE(p1);
	}

	protected void _0024IZB(JiuruTowerType p1, int p2)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_JiuruTowerSweepEnergyCost);
		m_compBasicCtxBase._0024DkD(-configDataConfigableConstInt, GameFunctionType.GameFunctionType_JiuruTowerSweep);
		int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_JiuruTowerSweepPlayerExp);
		m_compBasicCtxBase._0024dkD(configDataConfigableConstInt2, GameFunctionType.GameFunctionType_JiuruTowerSweep);
		_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024StD(new EnumableGameEvent(GameEventIdDefine.JiuruTowerSweepFinished, (int)p1, p2));
		m_dc._0024PCE(p1, m_dc._0024pCE(p1) - 1);
		m_operateLog.OutputWebActivityPveBattleInfo(WebActivityEventId.WebActivityEventId_FinishJiuruTower, p2: true);
	}

	protected virtual void _0024Hie()
	{
		if (m_compFuncOpenBase._0024DVD(GameFunctionType.GameFunctionType_JiuruTower))
		{
			if (m_dc._0024pCE(JiuruTowerType.JiuruTowerType_Main) < _0024JBe(JiuruTowerType.JiuruTowerType_Main))
			{
				m_dc._0024PCE(JiuruTowerType.JiuruTowerType_Main, _0024JBe(JiuruTowerType.JiuruTowerType_Main));
			}
			if (m_dc._0024pCE(JiuruTowerType.JiuruTowerType_Fire) < _0024JBe(JiuruTowerType.JiuruTowerType_Fire))
			{
				m_dc._0024PCE(JiuruTowerType.JiuruTowerType_Fire, _0024JBe(JiuruTowerType.JiuruTowerType_Fire));
			}
		}
	}

	protected void _0024jZB(GameFunctionType p1)
	{
		if (p1 == GameFunctionType.GameFunctionType_JiuruTower)
		{
			m_dc._0024PCE(JiuruTowerType.JiuruTowerType_Main, _0024JBe(JiuruTowerType.JiuruTowerType_Main));
			m_dc._0024PCE(JiuruTowerType.JiuruTowerType_Fire, _0024JBe(JiuruTowerType.JiuruTowerType_Fire));
			m_dc._0024OCE(JiuruTowerType.JiuruTowerType_Main, int.MinValue);
			m_dc._0024OCE(JiuruTowerType.JiuruTowerType_Fire, int.MinValue);
		}
	}

	protected void _0024JZB(int p1, bool p2)
	{
		if (!p2)
		{
			int num = m_compResourceBase._0024Bme(MonthCardEffectType.MonthCardEffectType_JiuruTowerMainTowerSweepTimes, p1);
			if (num != 0)
			{
				m_dc._0024PCE(JiuruTowerType.JiuruTowerType_Main, m_dc._0024pCE(JiuruTowerType.JiuruTowerType_Main) + num);
			}
			num = m_compResourceBase._0024Bme(MonthCardEffectType.MonthCardEffectType_JiuruTowerPropertyTowerSweepTimes, p1);
			if (num != 0)
			{
				m_dc._0024PCE(JiuruTowerType.JiuruTowerType_Fire, m_dc._0024pCE(JiuruTowerType.JiuruTowerType_Fire) + num);
			}
		}
	}

	public bool _0024iie(JiuruTowerType p1, int p2, int p3)
	{
		if (m_compBattleBase._0024kKd() != BattleType.BattleType_JiuruTower)
		{
			return false;
		}
		if (m_compBattleBase._0024KKd(0) != (int)p1)
		{
			return false;
		}
		int num = m_compBattleBase._0024KKd(1);
		if (num <= 0)
		{
			return false;
		}
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(num);
		if (configDataJiuruTowerLevelInfo == null)
		{
			return false;
		}
		if (configDataJiuruTowerLevelInfo.Level < p2 || configDataJiuruTowerLevelInfo.Level > p3)
		{
			return false;
		}
		return true;
	}

	private IEnumerable<BattleType> _0024Iie()
	{
		return new List<BattleType> { BattleType.BattleType_JiuruTower };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Rld()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Iie
		return this._0024Iie();
	}

	private bool _0024jie(BattleType p1, out int p2)
	{
		if (p1 == BattleType.BattleType_JiuruTower)
		{
			p2 = 0;
			return true;
		}
		p2 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024sld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jie
		return this._0024jie(p1, out p2);
	}

	private IEnumerable<int> _0024Jie(BattleType p1)
	{
		JiuruTowerType jiuruTowerType = (JiuruTowerType)m_compBattleBase._0024KKd(0);
		int p2 = m_compBattleBase._0024KKd(1);
		int num = m_compBattleBase._0024KKd(2);
		if (jiuruTowerType != JiuruTowerType.JiuruTowerType_Main || num == 0)
		{
			return null;
		}
		int num2 = m_dc._0024QCE(jiuruTowerType);
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(p2);
		if (configDataJiuruTowerLevelInfo == null)
		{
			return null;
		}
		if (configDataJiuruTowerLevelInfo.Level != num2 + 1)
		{
			return null;
		}
		return _0024gZB(num);
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Sld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Jie
		return this._0024Jie(p1);
	}

	private BattleBase _0024kie(BattleType p1, IPropertiesCalculaterPool p2)
	{
		return new Battle4SinglePlayer(p2);
	}

	BattleBase ICustomizedProviderForBattle._0024tld(BattleType p1, IPropertiesCalculaterPool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kie
		return this._0024kie(p1, p2);
	}

	private void _0024Kie(BattleType p1)
	{
	}

	void ICustomizedProviderForBattle._0024Tld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Kie
		this._0024Kie(p1);
	}

	private void _0024lie(BattleType p1, out int p2)
	{
		p2 = 0;
	}

	void ICustomizedProviderForBattle._0024uld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lie
		this._0024lie(p1, out p2);
	}

	private BattleCamp _0024Lie(BattleType p1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Uld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Lie
		return this._0024Lie(p1);
	}

	private bool _0024mie(BattleType p1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024vld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mie
		return this._0024mie(p1);
	}

	private bool _0024Mie(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Mie
		return this._0024Mie(p1, p2, out p3);
	}

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		throw new NotImplementedException();
	}

	private void _0024nie(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
	}

	void ICustomizedProviderForBattle._0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nie
		this._0024nie(p1, ref p2, ref p3, ref p4, ref p5);
	}

	private void _0024Nie(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
	}

	void ICustomizedProviderForBattle._0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Nie
		this._0024Nie(p1, ref p2, ref p3, p4);
	}

	private void _0024oie(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
	}

	void ICustomizedProviderForBattle._0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $oie
		this._0024oie(p1, p2, ref p3, ref p4);
	}

	private void _0024Oie(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		int p5 = m_compBattleBase._0024KKd(1);
		int num = m_compBattleBase._0024KKd(2);
		List<int> list = new List<int>();
		if (num == 0)
		{
			ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(p5);
			if (configDataJiuruTowerLevelInfo != null)
			{
				list.AddRange(configDataJiuruTowerLevelInfo.AffixIdList);
			}
		}
		else
		{
			ConfigDataJiuruSubLevelInfo configDataJiuruSubLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruSubLevelInfo(num);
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
						p3.AddRange(configDataJiuruAffixInfo.ParamList);
						p4.AddRange(configDataJiuruAffixInfo.ParamList);
					}
					else if (configDataJiuruAffixInfo.EffectTarget == JiuruAffixEffectTarget.JiuruAffixEffectTarget_Side)
					{
						p3.AddRange(configDataJiuruAffixInfo.ParamList);
					}
					else if (configDataJiuruAffixInfo.EffectTarget == JiuruAffixEffectTarget.JiuruAffixEffectTarget_Enemy)
					{
						p4.AddRange(configDataJiuruAffixInfo.ParamList);
					}
				}
			}
		}
		List<int> list2 = m_compBackFlowBase._0024KiD(BackFlowBlessFunType.BackFlowBlessFunType_JiuruTower);
		if (list2 != null && list2.Count > 0)
		{
			_0024OrB("GetBattleCustomizedAssists - backflow.bless:{0} supported", list2);
			p3.AddRange(list2);
		}
	}

	void ICustomizedProviderForBattle._0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Oie
		this._0024Oie(p1, p2, ref p3, ref p4);
	}

	private IEnumerable<int> _0024pie(BattleType p1)
	{
		int[] array = m_compBattleBase._0024lKd();
		if (array.Length < 3)
		{
			return EnumerableEmptyRefs.EmptyInts;
		}
		int p2 = array[1];
		int num = array[2];
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		if (num == 0)
		{
			ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(p2);
			if (configDataJiuruTowerLevelInfo != null)
			{
				list2.AddRange(configDataJiuruTowerLevelInfo.AffixIdList);
			}
		}
		else
		{
			ConfigDataJiuruSubLevelInfo configDataJiuruSubLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruSubLevelInfo(num);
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

	IEnumerable<int> ICustomizedProviderForBattle._0024yld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pie
		return this._0024pie(p1);
	}
}
