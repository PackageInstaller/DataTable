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

	public GamePlayerCompSecretsDailyCopyBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override void _0024Vrd()
	{
		base._0024Vrd();
		if (m_compBasicCtxBase != null)
		{
			m_compBasicCtxBase.EventOnDailyRefresh -= () =>
			{
				m_dc._0024cYe(0);
				foreach (SecretsDailyCopyInfo item in m_dc._0024gYe())
				{
					_0024REe(item.m_copyType);
					m_dc._0024eYe(item.m_copyType, 0);
				}
				_0024mCc();
			};
		}
		if (m_compResourceBase != null)
		{
			m_compResourceBase.MonthCardValidEvent -= delegate
			{
				_0024mCc(_1: true);
			};
		}
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dc = _0024kPB()._0024BLd();
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBattleBase = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compDataStatisticsBase = _0024kPB()._0024ikD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBagBase = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compCliqueManualBase = _0024kPB()._0024ikD<IGamePlayerCompCliqueManualBase>("CliqueManual");
		m_compResourceBase = _0024kPB()._0024ikD<IGamePlayerCompResourceBase>("Resource");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compMissionBase = _0024kPB()._0024ikD<IGamePlayerCompMissionBase>("Mission");
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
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
			m_dc._0024cYe(0);
			foreach (SecretsDailyCopyInfo item in m_dc._0024gYe())
			{
				_0024REe(item.m_copyType);
				m_dc._0024eYe(item.m_copyType, 0);
			}
			_0024mCc();
		};
		m_compResourceBase.MonthCardValidEvent += delegate
		{
			_0024mCc(_1: true);
		};
		return true;
	}

	public override string GetName()
	{
		return "SecretsDailyCopy";
	}

	public bool _0024eSD(SecretsCopyType _1)
	{
		return (int)_1 / 100 == 1;
	}

	public List<int> _0024ESD(SecretsCopyType _1)
	{
		if (!_0024eSD(_1))
		{
			return null;
		}
		List<int> list = new List<int>();
		DayOfWeek dayOfWeek = m_compBasicCtxBase._0024EDD();
		int item = (int)((dayOfWeek == DayOfWeek.Sunday) ? ((DayOfWeek)7) : dayOfWeek);
		switch (_1)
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

	public bool _0024fSD(SecretsCopyType _1, int _1)
	{
		if (!_0024eSD(_1))
		{
			return false;
		}
		List<int> list = _0024ESD(_1);
		if (list == null || !list.Contains(_1))
		{
			return false;
		}
		switch (_1)
		{
		case SecretsCopyType.SecretsCopyType_CreateLife:
		{
			ConfigDataCreateLifeLevelInfo configDataCreateLifeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCreateLifeLevelInfo(_1);
			if (configDataCreateLifeLevelInfo != null && (configDataCreateLifeLevelInfo.PreLevel == 0 || (configDataCreateLifeLevelInfo.PreLevel > 0 && _0024hSD(_1, configDataCreateLifeLevelInfo.PreLevel))))
			{
				return true;
			}
			break;
		}
		case SecretsCopyType.SecretsCopyType_SpiritLight:
		{
			ConfigDataSpiritLightLevelInfo configDataSpiritLightLevelInfo = ConfigDataLoader.Instance.GetConfigDataSpiritLightLevelInfo(_1);
			if (configDataSpiritLightLevelInfo != null)
			{
				bool num = configDataSpiritLightLevelInfo.PreLevel == 0 || (configDataSpiritLightLevelInfo.PreLevel > 0 && _0024hSD(_1, configDataSpiritLightLevelInfo.PreLevel));
				bool flag = configDataSpiritLightLevelInfo.OpenPlayerLevel == 0 || (configDataSpiritLightLevelInfo.OpenPlayerLevel > 0 && m_compBasicCtxBase._0024VdD() >= configDataSpiritLightLevelInfo.OpenPlayerLevel);
				if (num & flag)
				{
					return true;
				}
			}
			break;
		}
		case SecretsCopyType.SecretsCopyType_ArrestWarrant:
		{
			ConfigDataArrestWarrantLevelInfo configDataArrestWarrantLevelInfo = ConfigDataLoader.Instance.GetConfigDataArrestWarrantLevelInfo(_1);
			if (configDataArrestWarrantLevelInfo != null && (configDataArrestWarrantLevelInfo.OpenPlayerLevel == 0 || (configDataArrestWarrantLevelInfo.OpenPlayerLevel > 0 && m_compBasicCtxBase._0024VdD() >= configDataArrestWarrantLevelInfo.OpenPlayerLevel)))
			{
				return true;
			}
			break;
		}
		case SecretsCopyType.SecretsCopyType_ExpInstance:
		{
			ConfigDataExpInstanceLevelInfo configDataExpInstanceLevelInfo = ConfigDataLoader.Instance.GetConfigDataExpInstanceLevelInfo(_1);
			if (configDataExpInstanceLevelInfo != null && (configDataExpInstanceLevelInfo.OpenPlayerLevel == 0 || (configDataExpInstanceLevelInfo.OpenPlayerLevel > 0 && m_compBasicCtxBase._0024VdD() >= configDataExpInstanceLevelInfo.OpenPlayerLevel)))
			{
				return true;
			}
			break;
		}
		}
		return false;
	}

	public List<int> _0024FSD(SecretsCopyType _1)
	{
		List<int> list = new List<int>();
		List<int> list2 = _0024ESD(_1);
		if (list2 == null || list2.Count == 0)
		{
			return list;
		}
		switch (_1)
		{
		case SecretsCopyType.SecretsCopyType_CreateLife:
			foreach (int item in list2)
			{
				ConfigDataCreateLifeLevelInfo configDataCreateLifeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCreateLifeLevelInfo(item);
				if (configDataCreateLifeLevelInfo != null && (configDataCreateLifeLevelInfo.PreLevel == 0 || (configDataCreateLifeLevelInfo.PreLevel > 0 && _0024hSD(_1, configDataCreateLifeLevelInfo.PreLevel))))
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
					bool num = configDataSpiritLightLevelInfo.PreLevel == 0 || (configDataSpiritLightLevelInfo.PreLevel > 0 && _0024hSD(_1, configDataSpiritLightLevelInfo.PreLevel));
					bool flag = configDataSpiritLightLevelInfo.OpenPlayerLevel == 0 || (configDataSpiritLightLevelInfo.OpenPlayerLevel > 0 && m_compBasicCtxBase._0024VdD() >= configDataSpiritLightLevelInfo.OpenPlayerLevel);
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
				if (configDataArrestWarrantLevelInfo != null && (configDataArrestWarrantLevelInfo.OpenPlayerLevel == 0 || (configDataArrestWarrantLevelInfo.OpenPlayerLevel > 0 && m_compBasicCtxBase._0024VdD() >= configDataArrestWarrantLevelInfo.OpenPlayerLevel)))
				{
					list.Add(item3);
				}
			}
			break;
		case SecretsCopyType.SecretsCopyType_ExpInstance:
			foreach (int item4 in list2)
			{
				ConfigDataExpInstanceLevelInfo configDataExpInstanceLevelInfo = ConfigDataLoader.Instance.GetConfigDataExpInstanceLevelInfo(item4);
				if (configDataExpInstanceLevelInfo != null && (configDataExpInstanceLevelInfo.OpenPlayerLevel == 0 || (configDataExpInstanceLevelInfo.OpenPlayerLevel > 0 && m_compBasicCtxBase._0024VdD() >= configDataExpInstanceLevelInfo.OpenPlayerLevel)))
				{
					list.Add(item4);
				}
			}
			break;
		}
		return list;
	}

	public bool _0024gSD(SecretsCopyType _1, int _1, out int _1, int _1 = 0)
	{
		_1 = 0;
		if (!_0024HCc(_1, _1, out _1))
		{
			return false;
		}
		if (_1 > 0 && !m_compCliqueManualBase._0024wJD(_1, out _1, out var _))
		{
			return false;
		}
		return true;
	}

	public bool _0024GSD(SecretsCopyType _1, int _1, bool _1, out int _1)
	{
		_1 = 0;
		if (!_0024HCc(_1, _1, out _1))
		{
			return false;
		}
		if (_1 == SecretsCopyType.SecretsCopyType_CaveRaid)
		{
			_1 = 5106;
			return false;
		}
		if (!_0024hSD(_1, _1))
		{
			_1 = 5102;
			return false;
		}
		return true;
	}

	public bool _0024hSD(SecretsCopyType _1, int _1)
	{
		return m_dc._0024AYe(_1, _1);
	}

	public int _0024HSD(SecretsCopyType _1)
	{
		if (!_0024eSD(_1))
		{
			return 0;
		}
		ConfigDataSecretsDailyInfo secretsDailyInfo = ConfigDataLoader.Instance.GetSecretsDailyInfo(_1);
		if (secretsDailyInfo == null)
		{
			return 0;
		}
		return secretsDailyInfo.DailyRewardsTimes + _0024ICc(secretsDailyInfo) + _0024iCc(_1);
	}

	public int _0024iSD(SecretsCopyType _1)
	{
		return 0;
	}

	public int _0024ISD()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SecretsDailySweepTimes) + _0024jCc();
	}

	public int _0024jSD()
	{
		return _0024ISD();
	}

	public int _0024JSD(SecretsCopyType _1)
	{
		return m_dc._0024DYe(_1);
	}

	public int _0024kSD(SecretsCopyType _1)
	{
		ConfigDataSecretsDailyInfo secretsDailyInfo = ConfigDataLoader.Instance.GetSecretsDailyInfo(_1);
		if (secretsDailyInfo != null && secretsDailyInfo.TicketItemId > 0)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(secretsDailyInfo.TicketItemId);
			if (configDataItemInfo != null)
			{
				BagItem bagItem = m_compBagBase._0024KcD<BagItem>(configDataItemInfo.ItemType, secretsDailyInfo.TicketItemId);
				if (bagItem != null)
				{
					return bagItem.m_count;
				}
			}
		}
		return 0;
	}

	public bool _0024KSD(SecretsCopyType _1, int _1)
	{
		return !_0024hSD(_1, _1);
	}

	public int _0024lSD(int _1)
	{
		return m_dc._0024GYe(_1);
	}

	public void _0024REe(SecretsCopyType _1)
	{
		m_dc._0024dYe(_1, 0);
	}

	public bool _0024sEe(SecretsCopyType _1)
	{
		IGamePlayerCompEventPipeBase gamePlayerCompEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		HashSet<int> hashSet = new HashSet<int>();
		switch (_1)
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
			m_dc._0024bYe(_1, item5);
			gamePlayerCompEventPipeBase._0024AnD(new EnumableGameEvent(GameEventIdDefine.SecretsVictory, (int)_1, item5));
		}
		return true;
	}

	public bool _0024SEe(SecretsCopyType _1, int _1)
	{
		bool flag = false;
		if (!_0024eSD(_1))
		{
			return false;
		}
		if (!_0024JCc(_1, _1))
		{
			return false;
		}
		if ((uint)(_1 - 100) <= 3u)
		{
			m_dc._0024bYe(_1, _1);
			flag = true;
		}
		if (flag)
		{
			_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024AnD(new EnumableGameEvent(GameEventIdDefine.SecretsVictory, (int)_1, _1));
		}
		return flag;
	}

	protected bool _0024HCc(SecretsCopyType _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024eSD(_1))
		{
			_1 = 5100;
			return false;
		}
		if (!_0024JCc(_1, _1))
		{
			_1 = 5100;
			return false;
		}
		if (!_0024fSD(_1, _1))
		{
			_1 = 5103;
			return false;
		}
		SecretsDailyCopyCalcConfigInfo secretsDailyCopyCalcConfigInfo = _0024LSD(_1, _1);
		if (secretsDailyCopyCalcConfigInfo.m_energySuccess > 0 && !m_compBasicCtxBase._0024bDD(secretsDailyCopyCalcConfigInfo.m_energySuccess))
		{
			_1 = 5105;
			return false;
		}
		if (m_compBagBase._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		if (_1 == SecretsCopyType.SecretsCopyType_CreateLife && m_compBagBase._0024scD(BagType.BagType_Soul))
		{
			_1 = 3015;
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

	public int _0024iCc(SecretsCopyType _1)
	{
		return _1 switch
		{
			SecretsCopyType.SecretsCopyType_CreateLife => m_compResourceBase._0024JuD(MonthCardEffectType.MonthCardEffectType_CreateLifeRewardTimes), 
			SecretsCopyType.SecretsCopyType_SpiritLight => m_compResourceBase._0024JuD(MonthCardEffectType.MonthCardEffectType_SpiritLightRewardTimes), 
			SecretsCopyType.SecretsCopyType_ExpInstance => m_compResourceBase._0024JuD(MonthCardEffectType.MonthCardEffectType_ExpInstanceRewardTimes), 
			_ => 0, 
		};
	}

	private int _0024ICc(ConfigDataSecretsDailyInfo _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024eTD(_1.ActivityDailyRewardsId);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024hCe(m_compBasicCtxBase._0024Jpd()))
		{
			return 0;
		}
		return _1.ActivityDailyRewardsTimes;
	}

	public int _0024jCc()
	{
		return m_compResourceBase._0024JuD(MonthCardEffectType.MonthCardEffectType_SecretsDailySweepTime) + _0024kPB()._0024HkD(RectificationFunctionType.AddSecretsSweepCount);
	}

	public SecretsDailyCopyCalcConfigInfo _0024LSD(SecretsCopyType _1, int _1)
	{
		SecretsDailyCopyCalcConfigInfo result = default;
		switch (_1)
		{
		case SecretsCopyType.SecretsCopyType_CreateLife:
		{
			ConfigDataCreateLifeLevelInfo configDataCreateLifeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCreateLifeLevelInfo(_1);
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
			ConfigDataSpiritLightLevelInfo configDataSpiritLightLevelInfo = ConfigDataLoader.Instance.GetConfigDataSpiritLightLevelInfo(_1);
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
			ConfigDataArrestWarrantLevelInfo configDataArrestWarrantLevelInfo = ConfigDataLoader.Instance.GetConfigDataArrestWarrantLevelInfo(_1);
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
			ConfigDataExpInstanceLevelInfo configDataExpInstanceLevelInfo = ConfigDataLoader.Instance.GetConfigDataExpInstanceLevelInfo(_1);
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

	protected bool _0024JCc(SecretsCopyType _1, int _1)
	{
		switch (_1)
		{
		case SecretsCopyType.SecretsCopyType_CreateLife:
		{
			ConfigDataCreateLifeLevelInfo configDataCreateLifeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCreateLifeLevelInfo(_1);
			if (configDataCreateLifeLevelInfo != null && configDataCreateLifeLevelInfo.m_battleInfo != null)
			{
				return true;
			}
			break;
		}
		case SecretsCopyType.SecretsCopyType_SpiritLight:
		{
			ConfigDataSpiritLightLevelInfo configDataSpiritLightLevelInfo = ConfigDataLoader.Instance.GetConfigDataSpiritLightLevelInfo(_1);
			if (configDataSpiritLightLevelInfo != null && configDataSpiritLightLevelInfo.m_battleInfo != null)
			{
				return true;
			}
			break;
		}
		case SecretsCopyType.SecretsCopyType_ArrestWarrant:
		{
			ConfigDataArrestWarrantLevelInfo configDataArrestWarrantLevelInfo = ConfigDataLoader.Instance.GetConfigDataArrestWarrantLevelInfo(_1);
			if (configDataArrestWarrantLevelInfo != null && configDataArrestWarrantLevelInfo.m_battleInfo != null)
			{
				return true;
			}
			break;
		}
		case SecretsCopyType.SecretsCopyType_ExpInstance:
			if (ConfigDataLoader.Instance.GetConfigDataExpInstanceLevelInfo(_1) != null)
			{
				return true;
			}
			break;
		}
		return false;
	}

	protected int _0024kCc(SecretsCopyType _1, int _1, int _1 = 0)
	{
		int _2;
		int _3;
		switch (_1)
		{
		case SecretsCopyType.SecretsCopyType_CreateLife:
		{
			if (_1 > 0)
			{
				m_compCliqueManualBase._0024wJD(_1, out _2, out _3);
				return _3;
			}
			ConfigDataCreateLifeLevelInfo configDataCreateLifeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCreateLifeLevelInfo(_1);
			if (configDataCreateLifeLevelInfo != null && configDataCreateLifeLevelInfo.m_battleInfo != null)
			{
				return configDataCreateLifeLevelInfo.BattleSceneId;
			}
			break;
		}
		case SecretsCopyType.SecretsCopyType_SpiritLight:
		{
			if (_1 > 0)
			{
				m_compCliqueManualBase._0024wJD(_1, out _2, out _3);
				return _3;
			}
			ConfigDataSpiritLightLevelInfo configDataSpiritLightLevelInfo = ConfigDataLoader.Instance.GetConfigDataSpiritLightLevelInfo(_1);
			if (configDataSpiritLightLevelInfo != null && configDataSpiritLightLevelInfo.m_battleInfo != null)
			{
				return configDataSpiritLightLevelInfo.BattleSceneId;
			}
			break;
		}
		case SecretsCopyType.SecretsCopyType_ArrestWarrant:
		{
			ConfigDataArrestWarrantLevelInfo configDataArrestWarrantLevelInfo = ConfigDataLoader.Instance.GetConfigDataArrestWarrantLevelInfo(_1);
			if (configDataArrestWarrantLevelInfo != null && configDataArrestWarrantLevelInfo.m_battleInfo != null)
			{
				return configDataArrestWarrantLevelInfo.BattleSceneId;
			}
			break;
		}
		case SecretsCopyType.SecretsCopyType_ExpInstance:
		{
			ConfigDataExpInstanceLevelInfo configDataExpInstanceLevelInfo = ConfigDataLoader.Instance.GetConfigDataExpInstanceLevelInfo(_1);
			if (configDataExpInstanceLevelInfo != null)
			{
				return configDataExpInstanceLevelInfo.BattleSceneId;
			}
			break;
		}
		}
		throw new Exception($"DailyCopyBattleSceneId error SecretsCopyType:{_1}, sectionId:{_1}");
	}

	protected int _0024KCc(int _1, List<int> _1)
	{
		ConfigDataArrestWarrantLevelInfo configDataArrestWarrantLevelInfo = ConfigDataLoader.Instance.GetConfigDataArrestWarrantLevelInfo(_1);
		if (configDataArrestWarrantLevelInfo == null || _1 == null || _1.Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (int charId in _1)
		{
			ConfigDataBanditInfo configDataBanditInfo = configDataArrestWarrantLevelInfo.m_banditInfos.Find((ConfigDataBanditInfo configDataBanditInfo2) => configDataBanditInfo2.CharId == charId);
			if (configDataBanditInfo != null)
			{
				num += configDataBanditInfo.Gold;
			}
		}
		return num;
	}

	protected int _0024lCc(int _1, List<int> _1)
	{
		ConfigDataArrestWarrantLevelInfo configDataArrestWarrantLevelInfo = ConfigDataLoader.Instance.GetConfigDataArrestWarrantLevelInfo(_1);
		if (configDataArrestWarrantLevelInfo == null || _1 == null || _1.Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (int charId in _1)
		{
			if (configDataArrestWarrantLevelInfo.m_banditInfos.Find((ConfigDataBanditInfo configDataBanditInfo) => configDataBanditInfo.CharId == charId) != null)
			{
				num++;
			}
		}
		return num;
	}

	protected void _0024LCc(SecretsCopyType _1, int _1, int _1 = 0)
	{
		int num = _0024kCc(_1, _1, _1);
		m_compBattleBase._0024Hfd(_1._0024JKb(), _1, num, _1);
		m_operateLog.OutputFightOperateLog(_1, _1._0024JKb(), BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	public void _0024tEe(SecretsCopyType _1, int _1, bool _1, List<int> _1, List<int> _1, List<int> _1, List<int> _1, bool _1, bool _1, bool _1, bool _1, int _1 = 0)
	{
		SecretsDailyCopyCalcConfigInfo secretsDailyCopyCalcConfigInfo = _0024LSD(_1, _1);
		bool flag = _0024KSD(_1, _1);
		IGamePlayerCompEventPipeBase gamePlayerCompEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		if (_1)
		{
			if (!_1 && !_1)
			{
				if (_1 != null)
				{
					foreach (int item in _1)
					{
						m_compBattleBase._0024xfd(item);
					}
				}
				if (_1 != null)
				{
					foreach (int item2 in _1)
					{
						m_compBattleBase._0024Ufd(item2);
					}
				}
			}
			m_compBasicCtxBase._0024deD(-secretsDailyCopyCalcConfigInfo.m_energySuccess, _1._0024jKb(), _1: true, _1.ToString());
			m_compBasicCtxBase._0024CeD(secretsDailyCopyCalcConfigInfo.m_addPlayerExp, _1._0024jKb(), _1.ToString());
			int num = 0;
			if (_1 == SecretsCopyType.SecretsCopyType_ArrestWarrant)
			{
				if (_1)
				{
					num = _0024lSD(_1);
				}
				else
				{
					num = _0024KCc(_1, _1);
					if (num > _0024lSD(_1))
					{
						m_dc._0024hYe(_1, num);
					}
				}
			}
			else
			{
				num = secretsDailyCopyCalcConfigInfo.m_addGold;
			}
			if (num > 0)
			{
				m_compBasicCtxBase._0024FDD(CurrencyType.CurrencyType_Gold, num, _1._0024jKb(), _1.ToString());
			}
			if (_1 != null && _1.Count > 0)
			{
				foreach (int item3 in _1)
				{
					m_compCharacterBase._0024chD(item3, secretsDailyCopyCalcConfigInfo.m_addCharExp, _1._0024jKb());
				}
			}
			if (!_1)
			{
				m_dc._0024bYe(_1, _1);
			}
			if (!_1 && (!flag | _1) && _0024iSD(_1) > 0)
			{
				_0024mSD(_1);
			}
			if (_1 && !_1)
			{
				m_dc._0024cYe(m_dc._0024BYe() + 1);
			}
			gamePlayerCompEventPipeBase._0024AnD(new EnumableGameEvent(GameEventIdDefine.SecretsVictory, (int)_1, _1, _1 ? 1 : 0, _1 ? 1 : 0, 0, 0, _1));
		}
		else
		{
			m_compBasicCtxBase._0024deD(-secretsDailyCopyCalcConfigInfo.m_energyFail, _1._0024jKb(), _1: true, _1.ToString());
		}
		m_dc._0024eYe(_1, m_dc._0024DYe(_1) + 1);
		if (_1 == SecretsCopyType.SecretsCopyType_ArrestWarrant)
		{
			int num2 = _0024lCc(_1, _1);
			if (num2 > 0)
			{
				gamePlayerCompEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.ArrestWarrantDefeat, num2));
			}
		}
		if (!_1)
		{
			m_compBattleBase._0024nfd();
		}
	}

	public void _0024TEe(SecretsCopyType _1, int _1)
	{
		m_dc._0024FYe(_1, _1);
	}

	public void _0024mSD(SecretsCopyType _1)
	{
		int num = m_dc._0024CYe(_1);
		if (_0024HSD(_1) > num)
		{
			m_dc._0024dYe(_1, num + 1);
			return;
		}
		if (m_dc._0024fYe(_1) > 0)
		{
			m_dc._0024FYe(_1, -1);
			return;
		}
		_0024MPB("GamePlayerCompSecretsDailyCopyBase::ReduceSecretsDailyRewardTimes GetSecretsDailyRemainRewardTimes Err. totalTime={0} remainTimes={1}", _0024HSD(_1), _0024iSD(_1));
	}

	protected void _0024mCc(bool _1 = false)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_MonthCardArrestWarrantDailyTaskInc);
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(configDataConfigableConstInt);
		if (configDataConfigableConstInt <= 0 || configDataMissionInfo == null)
		{
			_0024MPB("UpdateMonthCardArrestWarrantTask - MonthCardArrestWarrantDailyTaskInc const value not defined, or missioninfo not defined");
			return;
		}
		bool flag = false;
		if (m_compMissionBase._0024vsD(configDataConfigableConstInt))
		{
			flag = true;
		}
		else if (m_compMissionBase._0024ZRD(configDataConfigableConstInt))
		{
			flag = true;
		}
		if (flag)
		{
			if (_1)
			{
				return;
			}
			m_compMissionBase._0024ibe(configDataConfigableConstInt);
			flag = false;
		}
		if (m_compResourceBase._0024JuD(MonthCardEffectType.MonthCardEffectType_ArrestWarrantDailyTaskInc) <= 0)
		{
			return;
		}
		if (!m_compMissionBase._0024cSD(configDataConfigableConstInt, out var _, out var _3, _1: false))
		{
			if (_3 != 4601)
			{
				_0024MPB("UpdateMonthCardArrestWarrantTask mission:{0} Accept failed, err:{1}", configDataConfigableConstInt, _3);
			}
		}
		else
		{
			_0024lPB("UpdateMonthCardArrestWarrantTask mission:{0} accepted", configDataConfigableConstInt);
		}
	}

	public bool _0024MSD(int _1, int _1, out int _1)
	{
		_1 = 0;
		ConfigDataSpiritLightInfo configDataSpiritLightInfo = ConfigDataLoader.Instance.GetConfigDataSpiritLightInfo(_1);
		if (configDataSpiritLightInfo == null)
		{
			_1 = -33;
			return false;
		}
		if (_1 <= 0)
		{
			_1 = -33;
			return false;
		}
		int num = configDataSpiritLightInfo.SweepEnergy * _1;
		if (!m_compBasicCtxBase._0024bDD(num))
		{
			_1 = 2005;
			return false;
		}
		if (m_compBagBase._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		return true;
	}

	protected void _0024MCc(int _1, int _1)
	{
		ConfigDataSpiritLightInfo configDataSpiritLightInfo = ConfigDataLoader.Instance.GetConfigDataSpiritLightInfo(_1);
		int num = _1 * configDataSpiritLightInfo.SweepEnergy;
		m_compBasicCtxBase._0024deD(-num, SecretsCopyType.SecretsCopyType_SpiritLight._0024jKb(), _1: true, _1.ToString());
		if (configDataSpiritLightInfo.PlayerExp > 0)
		{
			m_compBasicCtxBase._0024CeD(_1 * configDataSpiritLightInfo.PlayerExp, GameFunctionType.GameFunctionType_SecretsDailySweep, _1.ToString());
		}
		m_compEventPipeBase._0024AnD(new EnumableGameEvent(GameEventIdDefine.SecretsVictory, 101));
	}

	public bool _0024nSD(out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		foreach (KeyValuePair<int, ConfigDataSpiritLightInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSpiritLightInfo())
		{
			foreach (int level in item.Value.LevelList)
			{
				_1++;
				if (m_dc._0024AYe(SecretsCopyType.SecretsCopyType_SpiritLight, level))
				{
					_1++;
				}
			}
		}
		return true;
	}

	public bool _0024NSD(out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		foreach (KeyValuePair<int, ConfigDataExpInstanceLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataExpInstanceLevelInfo())
		{
			_1++;
			if (m_dc._0024AYe(SecretsCopyType.SecretsCopyType_ExpInstance, item.Key))
			{
				_1++;
			}
		}
		return true;
	}

	protected virtual void _0024uEe()
	{
		m_dc._0024cYe(0);
		foreach (SecretsDailyCopyInfo item in m_dc._0024gYe())
		{
			_0024REe(item.m_copyType);
			m_dc._0024eYe(item.m_copyType, 0);
		}
		_0024mCc();
	}

	protected void _0024nCc(int _1, bool _1)
	{
		_0024mCc(_1: true);
	}

	private IEnumerable<BattleType> _0024UEe()
	{
		return new List<BattleType>
		{
			BattleType.BattleType_ExpInstance,
			BattleType.BattleType_SecretsCreateLife,
			BattleType.BattleType_SecretsSpiritLight,
			BattleType.BattleType_SecretsArrestWarrant
		};
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024nFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $UEe
		return this._0024UEe();
	}

	private bool _0024vEe(BattleType _1, out int _1)
	{
		if (_1 == BattleType.BattleType_SecretsCreateLife || _1 == BattleType.BattleType_SecretsSpiritLight || _1 == BattleType.BattleType_ExpInstance || _1 == BattleType.BattleType_SecretsArrestWarrant)
		{
			_1 = 0;
			return true;
		}
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024NFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $vEe
		return this._0024vEe(_1, out _1);
	}

	private IEnumerable<int> _0024VEe(BattleType _1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024oFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $VEe
		return this._0024VEe(_1);
	}

	private BattleBase _0024wEe(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024OFd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wEe
		return this._0024wEe(_1, _1);
	}

	private void _0024WEe(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024pFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $WEe
		this._0024WEe(_1);
	}

	private void _0024xEe(BattleType _1, out int _1)
	{
		_1 = 0;
		if ((uint)(_1 - 6) <= 1u || _1 == BattleType.BattleType_ExpInstance)
		{
			GameFunctionType gameFunctionType = TeamHelper._0024pmb(_1);
			int num = m_compBattleBase._0024Gfd(0);
			SecretsCopyType secretsCopyType = SecretsCopyTypeExtensions._0024KKb(gameFunctionType);
			_1 = _0024LSD(secretsCopyType, num).m_energyGiveUp;
		}
	}

	void ICustomizedProviderForBattle._0024PFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xEe
		this._0024xEe(_1, out _1);
	}

	private BattleCamp _0024XEe(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024qFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XEe
		return this._0024XEe(_1);
	}

	private bool _0024yEe(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024QFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yEe
		return this._0024yEe(_1);
	}

	private bool _0024YEe(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $YEe
		return this._0024YEe(_1, _1, out _1);
	}

	public bool _0024uEd(BattleType _1)
	{
		return false;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024zEe(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $zEe
		this._0024zEe(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024ZEe(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		SecretsCopyType secretsCopyType = SecretsCopyTypeExtensions._0024kKb(_1);
		if (secretsCopyType == SecretsCopyType.SecretsCopyType_None)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		int[] array = m_compBattleBase._0024hfd();
		if (array.Length != 0)
		{
			num = array[0];
			if (array.Length >= 2)
			{
				_1 = array[1];
			}
			if (array.Length >= 3)
			{
				num2 = array[2];
			}
		}
		if (num == 0 && _1.Length != 0)
		{
			num = _1[0];
		}
		if (num == 0)
		{
			_0024mPB("GetBattleCustomizedPlayerEnvInfo {0} param count invalid", _1);
		}
		else
		{
			if (num2 > 0 || !_0024hSD(secretsCopyType, num))
			{
				return;
			}
			List<int> list = new List<int>();
			SecretsDailyCopyCalcConfigInfo secretsDailyCopyCalcConfigInfo = _0024LSD(secretsCopyType, num);
			if (secretsDailyCopyCalcConfigInfo.m_buffs != null)
			{
				list.AddRange(secretsDailyCopyCalcConfigInfo.m_buffs);
			}
			foreach (int item in list)
			{
				_1.EnvBuffs.Add(new PlayerEnvironmentInfo.BuffInfo
				{
					BuffId = item,
					SrcType = BufSrcType.SecretsCompleted
				});
			}
		}
	}

	void ICustomizedProviderForBattle._0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ZEe
		this._0024ZEe(_1, ref _1, ref _1, _1);
	}

	private void _0024afe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $afe
		this._0024afe(_1, _1, ref _1, ref _1);
	}

	private void _0024Afe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Afe
		this._0024Afe(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024bfe(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024TFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bfe
		return this._0024bfe(_1);
	}
}
