using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompSecretsDailyCopyBase : GamePlayerCompBase, IGamePlayerCompSecretsDailyCopyBase, IGamePlayerComp, IGamePlayerSecretsDailyCopyBase, ICustomizedProviderForBattle
{
	protected ISecretsDailyCopyDataContainerBase m_dc;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompDataStatisticsBase m_compDataStatisticsBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompCliqueManualBase m_compCliqueManualBase;

	protected IGamePlayerCompResourceBase m_compResourceBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IOperateLog m_operateLog;

	public GamePlayerCompSecretsDailyCopyBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override void _0024Bxd()
	{
		base._0024Bxd();
		if (m_compBasicCtxBase != null)
		{
			m_compBasicCtxBase.EventOnDailyRefresh -= () =>
			{
				m_dc._0024bGE(0);
				foreach (SecretsDailyCopyInfo item in m_dc._0024fGE())
				{
					_0024Sme(item.m_copyType);
					m_dc._0024dGE(item.m_copyType, 0);
				}
				_0024ZFc();
			};
		}
		if (m_compResourceBase != null)
		{
			m_compResourceBase.MonthCardValidEvent -= (int p1, bool p2) =>
			{
				_0024ZFc(p1: true);
			};
		}
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dc = _0024NrB()._0024Grd();
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBattleBase = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compDataStatisticsBase = _0024NrB()._0024aQD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compCliqueManualBase = _0024NrB()._0024aQD<IGamePlayerCompCliqueManualBase>("CliqueManual");
		m_compResourceBase = _0024NrB()._0024aQD<IGamePlayerCompResourceBase>("Resource");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compMissionBase = _0024NrB()._0024aQD<IGamePlayerCompMissionBase>("Mission");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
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
			m_dc._0024bGE(0);
			foreach (SecretsDailyCopyInfo item in m_dc._0024fGE())
			{
				_0024Sme(item.m_copyType);
				m_dc._0024dGE(item.m_copyType, 0);
			}
			_0024ZFc();
		};
		m_compResourceBase.MonthCardValidEvent += (int p1, bool p2) =>
		{
			_0024ZFc(p1: true);
		};
		return true;
	}

	public override string GetName()
	{
		return "SecretsDailyCopy";
	}

	public bool _0024XYD(SecretsCopyType p1)
	{
		return (int)p1 / 100 == 1;
	}

	public List<int> _0024yYD(SecretsCopyType p1)
	{
		if (!_0024XYD(p1))
		{
			return null;
		}
		List<int> list = new List<int>();
		DayOfWeek dayOfWeek = m_compBasicCtxBase._0024fJD();
		int item = (int)((dayOfWeek == DayOfWeek.Sunday) ? ((DayOfWeek)7) : dayOfWeek);
		switch (p1)
		{
		case SecretsCopyType.SecretsCopyType_CreateLife:
			foreach (KeyValuePair<int, ConfigDataCreateLifeInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataCreateLifeInfo())
			{
				if (item2.Value.StartTimeList.Contains(item))
				{
					list.AddRange(item2.Value.LevelList);
				}
			}
			break;
		case SecretsCopyType.SecretsCopyType_SpiritLight:
			foreach (KeyValuePair<int, ConfigDataSpiritLightInfo> item3 in ConfigDataLoader.Instance.GetAllConfigDataSpiritLightInfo())
			{
				if (item3.Value.StartTimeList.Contains(item))
				{
					list.AddRange(item3.Value.LevelList);
				}
			}
			break;
		case SecretsCopyType.SecretsCopyType_ArrestWarrant:
			foreach (KeyValuePair<int, ConfigDataArrestWarrantLevelInfo> item4 in ConfigDataLoader.Instance.GetAllConfigDataArrestWarrantLevelInfo())
			{
				list.Add(item4.Value.ID);
			}
			break;
		case SecretsCopyType.SecretsCopyType_ExpInstance:
			foreach (KeyValuePair<int, ConfigDataExpInstanceLevelInfo> item5 in ConfigDataLoader.Instance.GetAllConfigDataExpInstanceLevelInfo())
			{
				list.Add(item5.Key);
			}
			break;
		}
		return list;
	}

	public bool _0024YYD(SecretsCopyType p1, int p2)
	{
		if (!_0024XYD(p1))
		{
			return false;
		}
		List<int> list = _0024yYD(p1);
		if (list == null || !list.Contains(p2))
		{
			return false;
		}
		switch (p1)
		{
		case SecretsCopyType.SecretsCopyType_CreateLife:
		{
			ConfigDataCreateLifeLevelInfo configDataCreateLifeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCreateLifeLevelInfo(p2);
			if (configDataCreateLifeLevelInfo != null && (configDataCreateLifeLevelInfo.PreLevel == 0 || (configDataCreateLifeLevelInfo.PreLevel > 0 && _0024AzD(p1, configDataCreateLifeLevelInfo.PreLevel))))
			{
				return true;
			}
			break;
		}
		case SecretsCopyType.SecretsCopyType_SpiritLight:
		{
			ConfigDataSpiritLightLevelInfo configDataSpiritLightLevelInfo = ConfigDataLoader.Instance.GetConfigDataSpiritLightLevelInfo(p2);
			if (configDataSpiritLightLevelInfo != null)
			{
				bool num = configDataSpiritLightLevelInfo.PreLevel == 0 || (configDataSpiritLightLevelInfo.PreLevel > 0 && _0024AzD(p1, configDataSpiritLightLevelInfo.PreLevel));
				bool flag = configDataSpiritLightLevelInfo.OpenPlayerLevel == 0 || (configDataSpiritLightLevelInfo.OpenPlayerLevel > 0 && m_compBasicCtxBase._0024wjD() >= configDataSpiritLightLevelInfo.OpenPlayerLevel);
				if (num & flag)
				{
					return true;
				}
			}
			break;
		}
		case SecretsCopyType.SecretsCopyType_ArrestWarrant:
		{
			ConfigDataArrestWarrantLevelInfo configDataArrestWarrantLevelInfo = ConfigDataLoader.Instance.GetConfigDataArrestWarrantLevelInfo(p2);
			if (configDataArrestWarrantLevelInfo != null && (configDataArrestWarrantLevelInfo.OpenPlayerLevel == 0 || (configDataArrestWarrantLevelInfo.OpenPlayerLevel > 0 && m_compBasicCtxBase._0024wjD() >= configDataArrestWarrantLevelInfo.OpenPlayerLevel)))
			{
				return true;
			}
			break;
		}
		case SecretsCopyType.SecretsCopyType_ExpInstance:
		{
			ConfigDataExpInstanceLevelInfo configDataExpInstanceLevelInfo = ConfigDataLoader.Instance.GetConfigDataExpInstanceLevelInfo(p2);
			if (configDataExpInstanceLevelInfo != null && (configDataExpInstanceLevelInfo.OpenPlayerLevel == 0 || (configDataExpInstanceLevelInfo.OpenPlayerLevel > 0 && m_compBasicCtxBase._0024wjD() >= configDataExpInstanceLevelInfo.OpenPlayerLevel)))
			{
				return true;
			}
			break;
		}
		}
		return false;
	}

	public List<int> _0024zYD(SecretsCopyType p1)
	{
		List<int> list = new List<int>();
		List<int> list2 = _0024yYD(p1);
		if (list2 == null || list2.Count == 0)
		{
			return list;
		}
		switch (p1)
		{
		case SecretsCopyType.SecretsCopyType_CreateLife:
			foreach (int item in list2)
			{
				ConfigDataCreateLifeLevelInfo configDataCreateLifeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCreateLifeLevelInfo(item);
				if (configDataCreateLifeLevelInfo != null && (configDataCreateLifeLevelInfo.PreLevel == 0 || (configDataCreateLifeLevelInfo.PreLevel > 0 && _0024AzD(p1, configDataCreateLifeLevelInfo.PreLevel))))
				{
					list.Add(item);
				}
			}
			break;
		case SecretsCopyType.SecretsCopyType_SpiritLight:
			foreach (int item2 in list2)
			{
				ConfigDataSpiritLightLevelInfo configDataSpiritLightLevelInfo = ConfigDataLoader.Instance.GetConfigDataSpiritLightLevelInfo(item2);
				if (configDataSpiritLightLevelInfo != null)
				{
					bool num = configDataSpiritLightLevelInfo.PreLevel == 0 || (configDataSpiritLightLevelInfo.PreLevel > 0 && _0024AzD(p1, configDataSpiritLightLevelInfo.PreLevel));
					bool flag = configDataSpiritLightLevelInfo.OpenPlayerLevel == 0 || (configDataSpiritLightLevelInfo.OpenPlayerLevel > 0 && m_compBasicCtxBase._0024wjD() >= configDataSpiritLightLevelInfo.OpenPlayerLevel);
					if (num & flag)
					{
						list.Add(item2);
					}
				}
			}
			break;
		case SecretsCopyType.SecretsCopyType_ArrestWarrant:
			foreach (int item3 in list2)
			{
				ConfigDataArrestWarrantLevelInfo configDataArrestWarrantLevelInfo = ConfigDataLoader.Instance.GetConfigDataArrestWarrantLevelInfo(item3);
				if (configDataArrestWarrantLevelInfo != null && (configDataArrestWarrantLevelInfo.OpenPlayerLevel == 0 || (configDataArrestWarrantLevelInfo.OpenPlayerLevel > 0 && m_compBasicCtxBase._0024wjD() >= configDataArrestWarrantLevelInfo.OpenPlayerLevel)))
				{
					list.Add(item3);
				}
			}
			break;
		case SecretsCopyType.SecretsCopyType_ExpInstance:
			foreach (int item4 in list2)
			{
				ConfigDataExpInstanceLevelInfo configDataExpInstanceLevelInfo = ConfigDataLoader.Instance.GetConfigDataExpInstanceLevelInfo(item4);
				if (configDataExpInstanceLevelInfo != null && (configDataExpInstanceLevelInfo.OpenPlayerLevel == 0 || (configDataExpInstanceLevelInfo.OpenPlayerLevel > 0 && m_compBasicCtxBase._0024wjD() >= configDataExpInstanceLevelInfo.OpenPlayerLevel)))
				{
					list.Add(item4);
				}
			}
			break;
		}
		return list;
	}

	public bool _0024ZYD(SecretsCopyType p1, int p2, out int p3, int p4 = 0)
	{
		p3 = 0;
		if (!_0024vFc(p1, p2, out p3))
		{
			return false;
		}
		if (p4 > 0 && !m_compCliqueManualBase._0024oqD(p4, out p3, out var _))
		{
			return false;
		}
		return true;
	}

	public bool _0024azD(SecretsCopyType p1, int p2, bool p3, out int p4)
	{
		p4 = 0;
		if (!_0024vFc(p1, p2, out p4))
		{
			return false;
		}
		if (p1 == SecretsCopyType.SecretsCopyType_CaveRaid)
		{
			p4 = 5106;
			return false;
		}
		if (!_0024AzD(p1, p2))
		{
			p4 = 5102;
			return false;
		}
		return true;
	}

	public bool _0024AzD(SecretsCopyType p1, int p2)
	{
		return m_dc._0024ZgE(p1, p2);
	}

	public int _0024bzD(SecretsCopyType p1)
	{
		if (!_0024XYD(p1))
		{
			return 0;
		}
		ConfigDataSecretsDailyInfo secretsDailyInfo = ConfigDataLoader.Instance.GetSecretsDailyInfo(p1);
		if (secretsDailyInfo == null)
		{
			return 0;
		}
		return secretsDailyInfo.DailyRewardsTimes + _0024wFc(secretsDailyInfo) + _0024VFc(p1);
	}

	public int _0024BzD(SecretsCopyType p1)
	{
		return 0;
	}

	public int _0024czD()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SecretsDailySweepTimes) + _0024WFc();
	}

	public int _0024CzD()
	{
		return _0024czD();
	}

	public int _0024dzD(SecretsCopyType p1)
	{
		return m_dc._0024CGE(p1);
	}

	public int _0024DzD(SecretsCopyType p1)
	{
		ConfigDataSecretsDailyInfo secretsDailyInfo = ConfigDataLoader.Instance.GetSecretsDailyInfo(p1);
		if (secretsDailyInfo != null && secretsDailyInfo.TicketItemId > 0)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(secretsDailyInfo.TicketItemId);
			if (configDataItemInfo != null)
			{
				BagItem bagItem = m_compBagBase._0024liD<BagItem>(configDataItemInfo.ItemType, secretsDailyInfo.TicketItemId);
				if (bagItem != null)
				{
					return bagItem.m_count;
				}
			}
		}
		return 0;
	}

	public bool _0024ezD(SecretsCopyType p1, int p2)
	{
		return !_0024AzD(p1, p2);
	}

	public int _0024EzD(int p1)
	{
		return m_dc._0024FGE(p1);
	}

	public void _0024Sme(SecretsCopyType p1)
	{
		m_dc._0024cGE(p1, 0);
	}

	public bool _0024tme(SecretsCopyType p1)
	{
		IGamePlayerCompEventPipeBase gamePlayerCompEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		HashSet<int> hashSet = new HashSet<int>();
		switch (p1)
		{
		case SecretsCopyType.SecretsCopyType_CreateLife:
			foreach (KeyValuePair<int, ConfigDataCreateLifeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCreateLifeInfo())
			{
				foreach (int level in item.Value.LevelList)
				{
					hashSet.Add(level);
				}
			}
			break;
		case SecretsCopyType.SecretsCopyType_SpiritLight:
			foreach (KeyValuePair<int, ConfigDataSpiritLightInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataSpiritLightInfo())
			{
				foreach (int level2 in item2.Value.LevelList)
				{
					hashSet.Add(level2);
				}
			}
			break;
		case SecretsCopyType.SecretsCopyType_ArrestWarrant:
			foreach (KeyValuePair<int, ConfigDataArrestWarrantLevelInfo> item3 in ConfigDataLoader.Instance.GetAllConfigDataArrestWarrantLevelInfo())
			{
				hashSet.Add(item3.Value.ID);
			}
			break;
		case SecretsCopyType.SecretsCopyType_ExpInstance:
			foreach (KeyValuePair<int, ConfigDataExpInstanceLevelInfo> item4 in ConfigDataLoader.Instance.GetAllConfigDataExpInstanceLevelInfo())
			{
				hashSet.Add(item4.Value.ID);
			}
			break;
		default:
			return false;
		}
		foreach (int item5 in hashSet)
		{
			m_dc._0024aGE(p1, item5);
			gamePlayerCompEventPipeBase._0024StD(new EnumableGameEvent(GameEventIdDefine.SecretsVictory, (int)p1, item5));
		}
		return true;
	}

	public bool _0024Tme(SecretsCopyType p1, int p2)
	{
		bool flag = false;
		if (!_0024XYD(p1))
		{
			return false;
		}
		if (!_0024xFc(p1, p2))
		{
			return false;
		}
		if ((uint)(p1 - 100) <= 3u)
		{
			m_dc._0024aGE(p1, p2);
			flag = true;
		}
		if (flag)
		{
			_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024StD(new EnumableGameEvent(GameEventIdDefine.SecretsVictory, (int)p1, p2));
		}
		return flag;
	}

	protected bool _0024vFc(SecretsCopyType p1, int p2, out int p3)
	{
		p3 = 0;
		if (!_0024XYD(p1))
		{
			p3 = 5100;
			return false;
		}
		if (!_0024xFc(p1, p2))
		{
			p3 = 5100;
			return false;
		}
		if (!_0024YYD(p1, p2))
		{
			p3 = 5103;
			return false;
		}
		SecretsDailyCopyCalcConfigInfo secretsDailyCopyCalcConfigInfo = _0024fzD(p1, p2);
		if (secretsDailyCopyCalcConfigInfo.m_energySuccess > 0 && !m_compBasicCtxBase._0024BJD(secretsDailyCopyCalcConfigInfo.m_energySuccess))
		{
			p3 = 5105;
			return false;
		}
		if (m_compBagBase._0024TiD())
		{
			p3 = 3001;
			return false;
		}
		if (p1 == SecretsCopyType.SecretsCopyType_CreateLife && m_compBagBase._0024SiD(BagType.BagType_Soul))
		{
			p3 = 3015;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p3 = 8946;
			return false;
		}
		return true;
	}

	public int _0024VFc(SecretsCopyType p1)
	{
		return p1 switch
		{
			SecretsCopyType.SecretsCopyType_CreateLife => m_compResourceBase._0024dAe(MonthCardEffectType.MonthCardEffectType_CreateLifeRewardTimes), 
			SecretsCopyType.SecretsCopyType_SpiritLight => m_compResourceBase._0024dAe(MonthCardEffectType.MonthCardEffectType_SpiritLightRewardTimes), 
			SecretsCopyType.SecretsCopyType_ExpInstance => m_compResourceBase._0024dAe(MonthCardEffectType.MonthCardEffectType_ExpInstanceRewardTimes), 
			_ => 0, 
		};
	}

	private int _0024wFc(ConfigDataSecretsDailyInfo p1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024XZD(p1.ActivityDailyRewardsId);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024ike(m_compBasicCtxBase._0024PUd()))
		{
			return 0;
		}
		return p1.ActivityDailyRewardsTimes;
	}

	public int _0024WFc()
	{
		return m_compResourceBase._0024dAe(MonthCardEffectType.MonthCardEffectType_SecretsDailySweepTime) + _0024NrB()._0024ZqD(RectificationFunctionType.AddSecretsSweepCount);
	}

	public SecretsDailyCopyCalcConfigInfo _0024fzD(SecretsCopyType p1, int p2)
	{
		SecretsDailyCopyCalcConfigInfo result = default;
		switch (p1)
		{
		case SecretsCopyType.SecretsCopyType_CreateLife:
		{
			ConfigDataCreateLifeLevelInfo configDataCreateLifeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCreateLifeLevelInfo(p2);
			if (configDataCreateLifeLevelInfo == null)
			{
				break;
			}
			result.m_energySuccess = configDataCreateLifeLevelInfo.EnergySuccess;
			result.m_energyFail = configDataCreateLifeLevelInfo.EnergyFail;
			result.m_addPlayerExp = configDataCreateLifeLevelInfo.PlayerExp;
			result.m_addCharExp = configDataCreateLifeLevelInfo.CharExp;
			result.m_addGold = configDataCreateLifeLevelInfo.Gold;
			result.m_completedDropId = configDataCreateLifeLevelInfo.DropId;
			result.m_dailyCompletedDropId = configDataCreateLifeLevelInfo.DailyDropId;
			result.m_firstRewardDropId = configDataCreateLifeLevelInfo.FirstRewardDropId;
			result.m_teamPlusRewardDropId = configDataCreateLifeLevelInfo.TeamPlusDropId;
			result.m_sweepPlusRewardDropId = configDataCreateLifeLevelInfo.SweepPlusDropId;
			result.m_noviceSpeedRewardDropId = configDataCreateLifeLevelInfo.NoviceSpeedReward;
			result.m_energyGiveUp = configDataCreateLifeLevelInfo.TeamRetreatEnergy;
			result.m_buffs = new List<int>();
			result.m_buffs.AddRange(configDataCreateLifeLevelInfo.Buff);
			if (configDataCreateLifeLevelInfo.m_createLifeInfo != null && configDataCreateLifeLevelInfo.m_createLifeInfo.SuperioritySignActors.Count > 0)
			{
				switch (configDataCreateLifeLevelInfo.m_createLifeInfo.SuperioritySignActors.get_Item(0))
				{
				case ActorSign.ActorSign_Fire:
					result.m_teamArchiveType = BattleFormationArchiveType.BattleFormationArchiveType_SecretsTeamCreateLifeFire;
					result.m_pveArchiveType = BattleFormationArchiveType.BattleFormationArchiveType_SecretsCreateLifeFire;
					break;
				case ActorSign.ActorSign_Ice:
					result.m_teamArchiveType = BattleFormationArchiveType.BattleFormationArchiveType_SecretsTeamCreateLifeIce;
					result.m_pveArchiveType = BattleFormationArchiveType.BattleFormationArchiveType_SecretsCreateLifeIce;
					break;
				case ActorSign.ActorSign_Electricity:
					result.m_teamArchiveType = BattleFormationArchiveType.BattleFormationArchiveType_SecretsTeamCreateLifeElectricity;
					result.m_pveArchiveType = BattleFormationArchiveType.BattleFormationArchiveType_SecretsCreateLifeElectricity;
					break;
				case ActorSign.ActorSign_Light:
					result.m_teamArchiveType = BattleFormationArchiveType.BattleFormationArchiveType_SecretsCreateLife;
					result.m_pveArchiveType = BattleFormationArchiveType.BattleFormationArchiveType_SecretsCreateLife;
					break;
				case ActorSign.ActorSign_Shadow:
					result.m_teamArchiveType = BattleFormationArchiveType.BattleFormationArchiveType_SecretsTeamCreateLifeDark;
					result.m_pveArchiveType = BattleFormationArchiveType.BattleFormationArchiveType_SecretsCreateLifeDark;
					break;
				}
			}
			break;
		}
		case SecretsCopyType.SecretsCopyType_SpiritLight:
		{
			ConfigDataSpiritLightLevelInfo configDataSpiritLightLevelInfo = ConfigDataLoader.Instance.GetConfigDataSpiritLightLevelInfo(p2);
			if (configDataSpiritLightLevelInfo == null)
			{
				break;
			}
			result.m_energySuccess = configDataSpiritLightLevelInfo.EnergySuccess;
			result.m_energyFail = configDataSpiritLightLevelInfo.EnergyFail;
			result.m_addPlayerExp = configDataSpiritLightLevelInfo.PlayerExp;
			result.m_addCharExp = configDataSpiritLightLevelInfo.CharExp;
			result.m_addGold = configDataSpiritLightLevelInfo.Gold;
			result.m_completedDropId = configDataSpiritLightLevelInfo.DropId;
			result.m_dailyCompletedDropId = configDataSpiritLightLevelInfo.DailyDropId;
			result.m_firstRewardDropId = configDataSpiritLightLevelInfo.FirstRewardDropId;
			result.m_teamPlusRewardDropId = configDataSpiritLightLevelInfo.TeamPlusDropId;
			result.m_sweepPlusRewardDropId = configDataSpiritLightLevelInfo.SweepPlusDropId;
			result.m_noviceSpeedRewardDropId = configDataSpiritLightLevelInfo.NoviceSpeedReward;
			result.m_energyGiveUp = configDataSpiritLightLevelInfo.TeamRetreatEnergy;
			result.m_buffs = new List<int>();
			result.m_buffs.AddRange(configDataSpiritLightLevelInfo.Buff);
			if (configDataSpiritLightLevelInfo.m_spiritLightInfo != null)
			{
				switch (configDataSpiritLightLevelInfo.m_spiritLightInfo.Sign)
				{
				case ActorSign.ActorSign_Fire:
					result.m_teamArchiveType = BattleFormationArchiveType.BattleFormationArchiveType_SecretsTeamSpiritLightFire;
					result.m_pveArchiveType = BattleFormationArchiveType.BattleFormationArchiveType_SecretsSpiritLightFire;
					break;
				case ActorSign.ActorSign_Ice:
					result.m_teamArchiveType = BattleFormationArchiveType.BattleFormationArchiveType_SecretsTeamSpiritLightIce;
					result.m_pveArchiveType = BattleFormationArchiveType.BattleFormationArchiveType_SecretsSpiritLightIce;
					break;
				case ActorSign.ActorSign_Electricity:
					result.m_teamArchiveType = BattleFormationArchiveType.BattleFormationArchiveType_SecretsTeamSpiritLightElectricity;
					result.m_pveArchiveType = BattleFormationArchiveType.BattleFormationArchiveType_SecretsSpiritLightElectricity;
					break;
				case ActorSign.ActorSign_Light:
					result.m_teamArchiveType = BattleFormationArchiveType.BattleFormationArchiveType_SecretsTeamSpiritLightLight;
					result.m_pveArchiveType = BattleFormationArchiveType.BattleFormationArchiveType_SecretsSpiritLightLight;
					break;
				case ActorSign.ActorSign_Shadow:
					result.m_teamArchiveType = BattleFormationArchiveType.BattleFormationArchiveType_SecretsTeamSpiritLightDark;
					result.m_pveArchiveType = BattleFormationArchiveType.BattleFormationArchiveType_SecretsSpiritLightDark;
					break;
				case ActorSign.ActorSign_Dusk:
					result.m_teamArchiveType = BattleFormationArchiveType.BattleFormationArchiveType_SecretsTeamSpiritLightDusk;
					result.m_pveArchiveType = BattleFormationArchiveType.BattleFormationArchiveType_SecretsSpiritLightDusk;
					break;
				}
			}
			break;
		}
		case SecretsCopyType.SecretsCopyType_ArrestWarrant:
		{
			ConfigDataArrestWarrantLevelInfo configDataArrestWarrantLevelInfo = ConfigDataLoader.Instance.GetConfigDataArrestWarrantLevelInfo(p2);
			if (configDataArrestWarrantLevelInfo != null)
			{
				result.m_energySuccess = configDataArrestWarrantLevelInfo.EnergySuccess;
				result.m_energyFail = configDataArrestWarrantLevelInfo.EnergyFail;
				result.m_addPlayerExp = configDataArrestWarrantLevelInfo.PlayerExp;
				result.m_addCharExp = configDataArrestWarrantLevelInfo.CharExp;
				result.m_tickCost = configDataArrestWarrantLevelInfo.TicketCost;
				result.m_sweepPlusRewardDropId = 0;
				result.m_teamPlusRewardDropId = 0;
				result.m_energyGiveUp = 0;
				result.m_pveArchiveType = BattleFormationArchiveType.BattleFormationArchiveType_SecretsArrestWarrant;
				result.m_noviceSpeedRewardDropId = configDataArrestWarrantLevelInfo.NoviceSpeedReward;
			}
			break;
		}
		case SecretsCopyType.SecretsCopyType_ExpInstance:
		{
			ConfigDataExpInstanceLevelInfo configDataExpInstanceLevelInfo = ConfigDataLoader.Instance.GetConfigDataExpInstanceLevelInfo(p2);
			if (configDataExpInstanceLevelInfo != null)
			{
				result.m_energySuccess = configDataExpInstanceLevelInfo.EnergySuccess;
				result.m_energyFail = configDataExpInstanceLevelInfo.EnergyFail;
				result.m_addPlayerExp = configDataExpInstanceLevelInfo.PlayerExp;
				result.m_addCharExp = configDataExpInstanceLevelInfo.CharExp;
				result.m_completedDropId = configDataExpInstanceLevelInfo.DropId;
				result.m_dailyCompletedDropId = configDataExpInstanceLevelInfo.DailyDropId;
				result.m_firstRewardDropId = configDataExpInstanceLevelInfo.FirstRewardDropId;
				result.m_teamPlusRewardDropId = configDataExpInstanceLevelInfo.TeamPlusDropId;
				result.m_sweepPlusRewardDropId = configDataExpInstanceLevelInfo.SweepPlusDropId;
				result.m_noviceSpeedRewardDropId = configDataExpInstanceLevelInfo.NoviceSpeedReward;
				result.m_energyGiveUp = configDataExpInstanceLevelInfo.TeamRetreatEnergy;
				result.m_buffs = new List<int>();
				result.m_buffs.AddRange(configDataExpInstanceLevelInfo.Buff);
				result.m_teamArchiveType = BattleFormationArchiveType.BattleFormationArchiveType_SecretsTeamExpInstance;
				result.m_pveArchiveType = BattleFormationArchiveType.BattleFormationArchiveType_SecretsExpInstance;
			}
			break;
		}
		}
		return result;
	}

	protected bool _0024xFc(SecretsCopyType p1, int p2)
	{
		switch (p1)
		{
		case SecretsCopyType.SecretsCopyType_CreateLife:
		{
			ConfigDataCreateLifeLevelInfo configDataCreateLifeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCreateLifeLevelInfo(p2);
			if (configDataCreateLifeLevelInfo != null && configDataCreateLifeLevelInfo.m_battleInfo != null)
			{
				return true;
			}
			break;
		}
		case SecretsCopyType.SecretsCopyType_SpiritLight:
		{
			ConfigDataSpiritLightLevelInfo configDataSpiritLightLevelInfo = ConfigDataLoader.Instance.GetConfigDataSpiritLightLevelInfo(p2);
			if (configDataSpiritLightLevelInfo != null && configDataSpiritLightLevelInfo.m_battleInfo != null)
			{
				return true;
			}
			break;
		}
		case SecretsCopyType.SecretsCopyType_ArrestWarrant:
		{
			ConfigDataArrestWarrantLevelInfo configDataArrestWarrantLevelInfo = ConfigDataLoader.Instance.GetConfigDataArrestWarrantLevelInfo(p2);
			if (configDataArrestWarrantLevelInfo != null && configDataArrestWarrantLevelInfo.m_battleInfo != null)
			{
				return true;
			}
			break;
		}
		case SecretsCopyType.SecretsCopyType_ExpInstance:
			if (ConfigDataLoader.Instance.GetConfigDataExpInstanceLevelInfo(p2) != null)
			{
				return true;
			}
			break;
		}
		return false;
	}

	protected int _0024XFc(SecretsCopyType p1, int p2, int p3 = 0)
	{
		int p4;
		int p5;
		switch (p1)
		{
		case SecretsCopyType.SecretsCopyType_CreateLife:
		{
			if (p3 > 0)
			{
				m_compCliqueManualBase._0024oqD(p3, out p4, out p5);
				return p5;
			}
			ConfigDataCreateLifeLevelInfo configDataCreateLifeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCreateLifeLevelInfo(p2);
			if (configDataCreateLifeLevelInfo != null && configDataCreateLifeLevelInfo.m_battleInfo != null)
			{
				return configDataCreateLifeLevelInfo.BattleSceneId;
			}
			break;
		}
		case SecretsCopyType.SecretsCopyType_SpiritLight:
		{
			if (p3 > 0)
			{
				m_compCliqueManualBase._0024oqD(p3, out p4, out p5);
				return p5;
			}
			ConfigDataSpiritLightLevelInfo configDataSpiritLightLevelInfo = ConfigDataLoader.Instance.GetConfigDataSpiritLightLevelInfo(p2);
			if (configDataSpiritLightLevelInfo != null && configDataSpiritLightLevelInfo.m_battleInfo != null)
			{
				return configDataSpiritLightLevelInfo.BattleSceneId;
			}
			break;
		}
		case SecretsCopyType.SecretsCopyType_ArrestWarrant:
		{
			ConfigDataArrestWarrantLevelInfo configDataArrestWarrantLevelInfo = ConfigDataLoader.Instance.GetConfigDataArrestWarrantLevelInfo(p2);
			if (configDataArrestWarrantLevelInfo != null && configDataArrestWarrantLevelInfo.m_battleInfo != null)
			{
				return configDataArrestWarrantLevelInfo.BattleSceneId;
			}
			break;
		}
		case SecretsCopyType.SecretsCopyType_ExpInstance:
		{
			ConfigDataExpInstanceLevelInfo configDataExpInstanceLevelInfo = ConfigDataLoader.Instance.GetConfigDataExpInstanceLevelInfo(p2);
			if (configDataExpInstanceLevelInfo != null)
			{
				return configDataExpInstanceLevelInfo.BattleSceneId;
			}
			break;
		}
		}
		throw new Exception($"DailyCopyBattleSceneId error SecretsCopyType:{p1}, sectionId:{p2}");
	}

	protected int _0024yFc(int p1, List<int> p2)
	{
		ConfigDataArrestWarrantLevelInfo configDataArrestWarrantLevelInfo = ConfigDataLoader.Instance.GetConfigDataArrestWarrantLevelInfo(p1);
		if (configDataArrestWarrantLevelInfo == null || p2 == null || p2.Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (int charId in p2)
		{
			ConfigDataBanditInfo configDataBanditInfo = configDataArrestWarrantLevelInfo.m_banditInfos.Find((ConfigDataBanditInfo configDataBanditInfo2) => configDataBanditInfo2.CharId == charId);
			if (configDataBanditInfo != null)
			{
				num += configDataBanditInfo.Gold;
			}
		}
		return num;
	}

	protected int _0024YFc(int p1, List<int> p2)
	{
		ConfigDataArrestWarrantLevelInfo configDataArrestWarrantLevelInfo = ConfigDataLoader.Instance.GetConfigDataArrestWarrantLevelInfo(p1);
		if (configDataArrestWarrantLevelInfo == null || p2 == null || p2.Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (int charId in p2)
		{
			if (configDataArrestWarrantLevelInfo.m_banditInfos.Find((ConfigDataBanditInfo configDataBanditInfo) => configDataBanditInfo.CharId == charId) != null)
			{
				num++;
			}
		}
		return num;
	}

	protected void _0024zFc(SecretsCopyType p1, int p2, int p3 = 0)
	{
		int num = _0024XFc(p1, p2, p3);
		m_compBattleBase._0024LKd(p1._0024tlb(), p2, num, p3);
		m_operateLog.OutputFightOperateLog(p2, p1._0024tlb(), BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	public void _0024ume(SecretsCopyType p1, int p2, bool p3, List<int> p4, List<int> p5, List<int> p6, List<int> p7, bool p8, bool p9, bool p10, bool p11, int p12 = 0)
	{
		SecretsDailyCopyCalcConfigInfo secretsDailyCopyCalcConfigInfo = _0024fzD(p1, p2);
		bool flag = _0024ezD(p1, p2);
		IGamePlayerCompEventPipeBase gamePlayerCompEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		if (p3)
		{
			if (!p8 && !p10)
			{
				if (p6 != null)
				{
					foreach (int item in p6)
					{
						m_compBattleBase._0024bld(item);
					}
				}
				if (p7 != null)
				{
					foreach (int item2 in p7)
					{
						m_compBattleBase._0024YKd(item2);
					}
				}
			}
			m_compBasicCtxBase._0024DkD(-secretsDailyCopyCalcConfigInfo.m_energySuccess, p1._0024Slb(), p3: true, p2.ToString());
			m_compBasicCtxBase._0024dkD(secretsDailyCopyCalcConfigInfo.m_addPlayerExp, p1._0024Slb(), p2.ToString());
			int num = 0;
			if (p1 == SecretsCopyType.SecretsCopyType_ArrestWarrant)
			{
				if (p8)
				{
					num = _0024EzD(p2);
				}
				else
				{
					num = _0024yFc(p2, p5);
					if (num > _0024EzD(p2))
					{
						m_dc._0024gGE(p2, num);
					}
				}
			}
			else
			{
				num = secretsDailyCopyCalcConfigInfo.m_addGold;
			}
			if (num > 0)
			{
				m_compBasicCtxBase._0024gJD(CurrencyType.CurrencyType_Gold, num, p1._0024Slb(), p2.ToString());
			}
			if (p4 != null && p4.Count > 0)
			{
				foreach (int item3 in p4)
				{
					m_compCharacterBase._0024unD(item3, secretsDailyCopyCalcConfigInfo.m_addCharExp, p1._0024Slb());
				}
			}
			if (!p10)
			{
				m_dc._0024aGE(p1, p2);
			}
			if (!p11 && (!flag | p10) && _0024BzD(p1) > 0)
			{
				_0024FzD(p1);
			}
			if (p8 && !p9)
			{
				m_dc._0024bGE(m_dc._0024AGE() + 1);
			}
			gamePlayerCompEventPipeBase._0024StD(new EnumableGameEvent(GameEventIdDefine.SecretsVictory, (int)p1, p2, p8 ? 1 : 0, p10 ? 1 : 0, 0, 0, p4));
		}
		else
		{
			m_compBasicCtxBase._0024DkD(-secretsDailyCopyCalcConfigInfo.m_energyFail, p1._0024Slb(), p3: true, p2.ToString());
		}
		m_dc._0024dGE(p1, m_dc._0024CGE(p1) + 1);
		if (p1 == SecretsCopyType.SecretsCopyType_ArrestWarrant)
		{
			int num2 = _0024YFc(p2, p5);
			if (num2 > 0)
			{
				gamePlayerCompEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.ArrestWarrantDefeat, num2));
			}
		}
		if (!p8)
		{
			m_compBattleBase._0024rKd();
		}
	}

	public void _0024Ume(SecretsCopyType p1, int p2)
	{
		m_dc._0024EGE(p1, p2);
	}

	public void _0024FzD(SecretsCopyType p1)
	{
		int num = m_dc._0024BGE(p1);
		if (_0024bzD(p1) > num)
		{
			m_dc._0024cGE(p1, num + 1);
			return;
		}
		if (m_dc._0024eGE(p1) > 0)
		{
			m_dc._0024EGE(p1, -1);
			return;
		}
		_0024qrB("GamePlayerCompSecretsDailyCopyBase::ReduceSecretsDailyRewardTimes GetSecretsDailyRemainRewardTimes Err. totalTime={0} remainTimes={1}", _0024bzD(p1), _0024BzD(p1));
	}

	protected void _0024ZFc(bool p1 = false)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_MonthCardArrestWarrantDailyTaskInc);
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(configDataConfigableConstInt);
		if (configDataConfigableConstInt <= 0 || configDataMissionInfo == null)
		{
			_0024qrB("UpdateMonthCardArrestWarrantTask - MonthCardArrestWarrantDailyTaskInc const value not defined, or missioninfo not defined");
			return;
		}
		bool flag = false;
		if (m_compMissionBase._0024OYD(configDataConfigableConstInt))
		{
			flag = true;
		}
		else if (m_compMissionBase._0024tyD(configDataConfigableConstInt))
		{
			flag = true;
		}
		if (flag)
		{
			if (p1)
			{
				return;
			}
			m_compMissionBase._0024jIe(configDataConfigableConstInt);
			flag = false;
		}
		if (m_compResourceBase._0024dAe(MonthCardEffectType.MonthCardEffectType_ArrestWarrantDailyTaskInc) <= 0)
		{
			return;
		}
		if (!m_compMissionBase._0024VYD(configDataConfigableConstInt, out var _, out var p3, p4: false))
		{
			if (p3 != 4601)
			{
				_0024qrB("UpdateMonthCardArrestWarrantTask mission:{0} Accept failed, err:{1}", configDataConfigableConstInt, p3);
			}
		}
		else
		{
			_0024OrB("UpdateMonthCardArrestWarrantTask mission:{0} accepted", configDataConfigableConstInt);
		}
	}

	public bool _0024gzD(int p1, int p2, out int p3)
	{
		p3 = 0;
		ConfigDataSpiritLightInfo configDataSpiritLightInfo = ConfigDataLoader.Instance.GetConfigDataSpiritLightInfo(p1);
		if (configDataSpiritLightInfo == null)
		{
			p3 = -33;
			return false;
		}
		if (p2 <= 0)
		{
			p3 = -33;
			return false;
		}
		int p4 = configDataSpiritLightInfo.SweepEnergy * p2;
		if (!m_compBasicCtxBase._0024BJD(p4))
		{
			p3 = 2005;
			return false;
		}
		if (m_compBagBase._0024TiD())
		{
			p3 = 3001;
			return false;
		}
		return true;
	}

	protected void _0024agc(int p1, int p2)
	{
		ConfigDataSpiritLightInfo configDataSpiritLightInfo = ConfigDataLoader.Instance.GetConfigDataSpiritLightInfo(p1);
		int num = p2 * configDataSpiritLightInfo.SweepEnergy;
		m_compBasicCtxBase._0024DkD(-num, SecretsCopyType.SecretsCopyType_SpiritLight._0024Slb(), p3: true, p1.ToString());
		if (configDataSpiritLightInfo.PlayerExp > 0)
		{
			m_compBasicCtxBase._0024dkD(p2 * configDataSpiritLightInfo.PlayerExp, GameFunctionType.GameFunctionType_SecretsDailySweep, p1.ToString());
		}
		m_compEventPipeBase._0024StD(new EnumableGameEvent(GameEventIdDefine.SecretsVictory, 101));
	}

	public bool _0024GzD(out int p1, out int p2)
	{
		p1 = 0;
		p2 = 0;
		foreach (KeyValuePair<int, ConfigDataSpiritLightInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSpiritLightInfo())
		{
			foreach (int level in item.Value.LevelList)
			{
				p2++;
				if (m_dc._0024ZgE(SecretsCopyType.SecretsCopyType_SpiritLight, level))
				{
					p1++;
				}
			}
		}
		return true;
	}

	public bool _0024hzD(out int p1, out int p2)
	{
		p1 = 0;
		p2 = 0;
		foreach (KeyValuePair<int, ConfigDataExpInstanceLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataExpInstanceLevelInfo())
		{
			p2++;
			if (m_dc._0024ZgE(SecretsCopyType.SecretsCopyType_ExpInstance, item.Key))
			{
				p1++;
			}
		}
		return true;
	}

	protected virtual void _0024vme()
	{
		m_dc._0024bGE(0);
		foreach (SecretsDailyCopyInfo item in m_dc._0024fGE())
		{
			_0024Sme(item.m_copyType);
			m_dc._0024dGE(item.m_copyType, 0);
		}
		_0024ZFc();
	}

	protected void _0024Agc(int p1, bool p2)
	{
		_0024ZFc(p1: true);
	}

	private IEnumerable<BattleType> _0024Vme()
	{
		return new List<BattleType>
		{
			BattleType.BattleType_ExpInstance,
			BattleType.BattleType_SecretsCreateLife,
			BattleType.BattleType_SecretsSpiritLight,
			BattleType.BattleType_SecretsArrestWarrant
		};
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Rld()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Vme
		return this._0024Vme();
	}

	private bool _0024wme(BattleType p1, out int p2)
	{
		if (p1 == BattleType.BattleType_SecretsCreateLife || p1 == BattleType.BattleType_SecretsSpiritLight || p1 == BattleType.BattleType_ExpInstance || p1 == BattleType.BattleType_SecretsArrestWarrant)
		{
			p2 = 0;
			return true;
		}
		p2 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024sld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wme
		return this._0024wme(p1, out p2);
	}

	private IEnumerable<int> _0024Wme(BattleType p1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Sld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Wme
		return this._0024Wme(p1);
	}

	private BattleBase _0024xme(BattleType p1, IPropertiesCalculaterPool p2)
	{
		return new Battle4SinglePlayer(p2);
	}

	BattleBase ICustomizedProviderForBattle._0024tld(BattleType p1, IPropertiesCalculaterPool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xme
		return this._0024xme(p1, p2);
	}

	private void _0024Xme(BattleType p1)
	{
	}

	void ICustomizedProviderForBattle._0024Tld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Xme
		this._0024Xme(p1);
	}

	private void _0024yme(BattleType p1, out int p2)
	{
		p2 = 0;
		if ((uint)(p1 - 6) <= 1u || p1 == BattleType.BattleType_ExpInstance)
		{
			GameFunctionType p3 = TeamHelper._0024YMb(p1);
			int p4 = m_compBattleBase._0024KKd(0);
			SecretsCopyType p5 = SecretsCopyTypeExtensions._0024ulb(p3);
			p2 = _0024fzD(p5, p4).m_energyGiveUp;
		}
	}

	void ICustomizedProviderForBattle._0024uld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yme
		this._0024yme(p1, out p2);
	}

	private BattleCamp _0024Yme(BattleType p1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Uld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Yme
		return this._0024Yme(p1);
	}

	private bool _0024zme(BattleType p1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024vld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $zme
		return this._0024zme(p1);
	}

	private bool _0024Zme(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Zme
		return this._0024Zme(p1, p2, out p3);
	}

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		throw new NotImplementedException();
	}

	private void _0024aMe(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
	}

	void ICustomizedProviderForBattle._0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $aMe
		this._0024aMe(p1, ref p2, ref p3, ref p4, ref p5);
	}

	private void _0024AMe(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		SecretsCopyType secretsCopyType = SecretsCopyTypeExtensions._0024Tlb(p1);
		if (secretsCopyType == SecretsCopyType.SecretsCopyType_None)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		int[] array = m_compBattleBase._0024lKd();
		if (array.Length != 0)
		{
			num = array[0];
			if (array.Length >= 2)
			{
				p3 = array[1];
			}
			if (array.Length >= 3)
			{
				num2 = array[2];
			}
		}
		if (num == 0 && p4.Length != 0)
		{
			num = p4[0];
		}
		if (num == 0)
		{
			_0024PrB("GetBattleCustomizedPlayerEnvInfo {0} param count invalid", p1);
		}
		else
		{
			if (num2 > 0 || !_0024AzD(secretsCopyType, num))
			{
				return;
			}
			List<int> list = new List<int>();
			SecretsDailyCopyCalcConfigInfo secretsDailyCopyCalcConfigInfo = _0024fzD(secretsCopyType, num);
			if (secretsDailyCopyCalcConfigInfo.m_buffs != null)
			{
				list.AddRange(secretsDailyCopyCalcConfigInfo.m_buffs);
			}
			foreach (int item in list)
			{
				p2.EnvBuffs.Add(new PlayerEnvironmentInfo.BuffInfo
				{
					BuffId = item,
					SrcType = BufSrcType.SecretsCompleted
				});
			}
		}
	}

	void ICustomizedProviderForBattle._0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $AMe
		this._0024AMe(p1, ref p2, ref p3, p4);
	}

	private void _0024bMe(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
	}

	void ICustomizedProviderForBattle._0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bMe
		this._0024bMe(p1, p2, ref p3, ref p4);
	}

	private void _0024BMe(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
	}

	void ICustomizedProviderForBattle._0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $BMe
		this._0024BMe(p1, p2, ref p3, ref p4);
	}

	private IEnumerable<int> _0024cMe(BattleType p1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024yld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cMe
		return this._0024cMe(p1);
	}
}
