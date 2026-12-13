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

	public override void _0024ZVd()
	{
		base._0024ZVd();
		if (m_compBasicCtxBase != null)
		{
			m_compBasicCtxBase.EventOnDailyRefresh -= () =>
			{
				m_dc._0024KfE(0);
				foreach (SecretsDailyCopyInfo item in m_dc._0024OfE())
				{
					_0024Dle(item.m_copyType);
					m_dc._0024MfE(item.m_copyType, 0);
				}
				_0024Lfc();
			};
		}
		if (m_compResourceBase != null)
		{
			m_compResourceBase.MonthCardValidEvent -= delegate
			{
				_0024Lfc(_1: true);
			};
		}
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dc = _0024fQB()._0024Eqd();
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBattleBase = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compDataStatisticsBase = _0024fQB()._0024ypD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBagBase = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compCliqueManualBase = _0024fQB()._0024ypD<IGamePlayerCompCliqueManualBase>("CliqueManual");
		m_compResourceBase = _0024fQB()._0024ypD<IGamePlayerCompResourceBase>("Resource");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compMissionBase = _0024fQB()._0024ypD<IGamePlayerCompMissionBase>("Mission");
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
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
			m_dc._0024KfE(0);
			foreach (SecretsDailyCopyInfo item in m_dc._0024OfE())
			{
				_0024Dle(item.m_copyType);
				m_dc._0024MfE(item.m_copyType, 0);
			}
			_0024Lfc();
		};
		m_compResourceBase.MonthCardValidEvent += delegate
		{
			_0024Lfc(_1: true);
		};
		return true;
	}

	public override string GetName()
	{
		return "SecretsDailyCopy";
	}

	public bool _0024VXD(SecretsCopyType _1)
	{
		return (int)_1 / 100 == 1;
	}

	public List<int> _0024wXD(SecretsCopyType _1)
	{
		if (!_0024VXD(_1))
		{
			return null;
		}
		List<int> list = new List<int>();
		DayOfWeek dayOfWeek = m_compBasicCtxBase._0024dID();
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

	public bool _0024WXD(SecretsCopyType _1, int _1)
	{
		if (!_0024VXD(_1))
		{
			return false;
		}
		List<int> list = _0024wXD(_1);
		if (list == null || !list.Contains(_1))
		{
			return false;
		}
		switch (_1)
		{
		case SecretsCopyType.SecretsCopyType_CreateLife:
		{
			ConfigDataCreateLifeLevelInfo configDataCreateLifeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCreateLifeLevelInfo(_1);
			if (configDataCreateLifeLevelInfo != null && (configDataCreateLifeLevelInfo.PreLevel == 0 || (configDataCreateLifeLevelInfo.PreLevel > 0 && _0024YXD(_1, configDataCreateLifeLevelInfo.PreLevel))))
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
				bool num = configDataSpiritLightLevelInfo.PreLevel == 0 || (configDataSpiritLightLevelInfo.PreLevel > 0 && _0024YXD(_1, configDataSpiritLightLevelInfo.PreLevel));
				bool flag = configDataSpiritLightLevelInfo.OpenPlayerLevel == 0 || (configDataSpiritLightLevelInfo.OpenPlayerLevel > 0 && m_compBasicCtxBase._0024uiD() >= configDataSpiritLightLevelInfo.OpenPlayerLevel);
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
			if (configDataArrestWarrantLevelInfo != null && (configDataArrestWarrantLevelInfo.OpenPlayerLevel == 0 || (configDataArrestWarrantLevelInfo.OpenPlayerLevel > 0 && m_compBasicCtxBase._0024uiD() >= configDataArrestWarrantLevelInfo.OpenPlayerLevel)))
			{
				return true;
			}
			break;
		}
		case SecretsCopyType.SecretsCopyType_ExpInstance:
		{
			ConfigDataExpInstanceLevelInfo configDataExpInstanceLevelInfo = ConfigDataLoader.Instance.GetConfigDataExpInstanceLevelInfo(_1);
			if (configDataExpInstanceLevelInfo != null && (configDataExpInstanceLevelInfo.OpenPlayerLevel == 0 || (configDataExpInstanceLevelInfo.OpenPlayerLevel > 0 && m_compBasicCtxBase._0024uiD() >= configDataExpInstanceLevelInfo.OpenPlayerLevel)))
			{
				return true;
			}
			break;
		}
		}
		return false;
	}

	public List<int> _0024xXD(SecretsCopyType _1)
	{
		List<int> list = new List<int>();
		List<int> list2 = _0024wXD(_1);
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
				if (configDataCreateLifeLevelInfo != null && (configDataCreateLifeLevelInfo.PreLevel == 0 || (configDataCreateLifeLevelInfo.PreLevel > 0 && _0024YXD(_1, configDataCreateLifeLevelInfo.PreLevel))))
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
					bool num = configDataSpiritLightLevelInfo.PreLevel == 0 || (configDataSpiritLightLevelInfo.PreLevel > 0 && _0024YXD(_1, configDataSpiritLightLevelInfo.PreLevel));
					bool flag = configDataSpiritLightLevelInfo.OpenPlayerLevel == 0 || (configDataSpiritLightLevelInfo.OpenPlayerLevel > 0 && m_compBasicCtxBase._0024uiD() >= configDataSpiritLightLevelInfo.OpenPlayerLevel);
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
				if (configDataArrestWarrantLevelInfo != null && (configDataArrestWarrantLevelInfo.OpenPlayerLevel == 0 || (configDataArrestWarrantLevelInfo.OpenPlayerLevel > 0 && m_compBasicCtxBase._0024uiD() >= configDataArrestWarrantLevelInfo.OpenPlayerLevel)))
				{
					list.Add(item3);
				}
			}
			break;
		case SecretsCopyType.SecretsCopyType_ExpInstance:
			foreach (int item4 in list2)
			{
				ConfigDataExpInstanceLevelInfo configDataExpInstanceLevelInfo = ConfigDataLoader.Instance.GetConfigDataExpInstanceLevelInfo(item4);
				if (configDataExpInstanceLevelInfo != null && (configDataExpInstanceLevelInfo.OpenPlayerLevel == 0 || (configDataExpInstanceLevelInfo.OpenPlayerLevel > 0 && m_compBasicCtxBase._0024uiD() >= configDataExpInstanceLevelInfo.OpenPlayerLevel)))
				{
					list.Add(item4);
				}
			}
			break;
		}
		return list;
	}

	public bool _0024XXD(SecretsCopyType _1, int _1, out int _1, int _1 = 0)
	{
		_1 = 0;
		if (!_0024hfc(_1, _1, out _1))
		{
			return false;
		}
		if (_1 > 0 && !m_compCliqueManualBase._0024mpD(_1, out _1, out var _))
		{
			return false;
		}
		return true;
	}

	public bool _0024yXD(SecretsCopyType _1, int _1, bool _1, out int _1)
	{
		_1 = 0;
		if (!_0024hfc(_1, _1, out _1))
		{
			return false;
		}
		if (_1 == SecretsCopyType.SecretsCopyType_CaveRaid)
		{
			_1 = 5106;
			return false;
		}
		if (!_0024YXD(_1, _1))
		{
			_1 = 5102;
			return false;
		}
		return true;
	}

	public bool _0024YXD(SecretsCopyType _1, int _1)
	{
		return m_dc._0024jfE(_1, _1);
	}

	public int _0024zXD(SecretsCopyType _1)
	{
		if (!_0024VXD(_1))
		{
			return 0;
		}
		ConfigDataSecretsDailyInfo secretsDailyInfo = ConfigDataLoader.Instance.GetSecretsDailyInfo(_1);
		if (secretsDailyInfo == null)
		{
			return 0;
		}
		return secretsDailyInfo.DailyRewardsTimes + _0024ifc(secretsDailyInfo) + _0024Hfc(_1);
	}

	public int _0024ZXD(SecretsCopyType _1)
	{
		return 0;
	}

	public int _0024ayD()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_SecretsDailySweepTimes) + _0024Ifc();
	}

	public int _0024AyD()
	{
		return _0024ayD();
	}

	public int _0024byD(SecretsCopyType _1)
	{
		return m_dc._0024mfE(_1);
	}

	public int _0024ByD(SecretsCopyType _1)
	{
		ConfigDataSecretsDailyInfo secretsDailyInfo = ConfigDataLoader.Instance.GetSecretsDailyInfo(_1);
		if (secretsDailyInfo != null && secretsDailyInfo.TicketItemId > 0)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(secretsDailyInfo.TicketItemId);
			if (configDataItemInfo != null)
			{
				BagItem bagItem = m_compBagBase._0024jhD<BagItem>(configDataItemInfo.ItemType, secretsDailyInfo.TicketItemId);
				if (bagItem != null)
				{
					return bagItem.m_count;
				}
			}
		}
		return 0;
	}

	public bool _0024cyD(SecretsCopyType _1, int _1)
	{
		return !_0024YXD(_1, _1);
	}

	public int _0024CyD(int _1)
	{
		return m_dc._0024pfE(_1);
	}

	public void _0024Dle(SecretsCopyType _1)
	{
		m_dc._0024LfE(_1, 0);
	}

	public bool _0024ele(SecretsCopyType _1)
	{
		IGamePlayerCompEventPipeBase gamePlayerCompEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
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
			m_dc._0024JfE(_1, item5);
			gamePlayerCompEventPipeBase._0024QsD(new EnumableGameEvent(GameEventIdDefine.SecretsVictory, (int)_1, item5));
		}
		return true;
	}

	public bool _0024Ele(SecretsCopyType _1, int _1)
	{
		bool flag = false;
		if (!_0024VXD(_1))
		{
			return false;
		}
		if (!_0024jfc(_1, _1))
		{
			return false;
		}
		if ((uint)(_1 - 100) <= 3u)
		{
			m_dc._0024JfE(_1, _1);
			flag = true;
		}
		if (flag)
		{
			_0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe")._0024QsD(new EnumableGameEvent(GameEventIdDefine.SecretsVictory, (int)_1, _1));
		}
		return flag;
	}

	protected bool _0024hfc(SecretsCopyType _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024VXD(_1))
		{
			_1 = 5100;
			return false;
		}
		if (!_0024jfc(_1, _1))
		{
			_1 = 5100;
			return false;
		}
		if (!_0024WXD(_1, _1))
		{
			_1 = 5103;
			return false;
		}
		SecretsDailyCopyCalcConfigInfo secretsDailyCopyCalcConfigInfo = _0024dyD(_1, _1);
		if (secretsDailyCopyCalcConfigInfo.m_energySuccess > 0 && !m_compBasicCtxBase._0024ZiD(secretsDailyCopyCalcConfigInfo.m_energySuccess))
		{
			_1 = 5105;
			return false;
		}
		if (m_compBagBase._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		if (_1 == SecretsCopyType.SecretsCopyType_CreateLife && m_compBagBase._0024QhD(BagType.BagType_Soul))
		{
			_1 = 3015;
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

	public int _0024Hfc(SecretsCopyType _1)
	{
		return _1 switch
		{
			SecretsCopyType.SecretsCopyType_CreateLife => m_compResourceBase._0024bZD(MonthCardEffectType.MonthCardEffectType_CreateLifeRewardTimes), 
			SecretsCopyType.SecretsCopyType_SpiritLight => m_compResourceBase._0024bZD(MonthCardEffectType.MonthCardEffectType_SpiritLightRewardTimes), 
			SecretsCopyType.SecretsCopyType_ExpInstance => m_compResourceBase._0024bZD(MonthCardEffectType.MonthCardEffectType_ExpInstanceRewardTimes), 
			_ => 0, 
		};
	}

	private int _0024ifc(ConfigDataSecretsDailyInfo _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024VYD(_1.ActivityDailyRewardsId);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024tIe(m_compBasicCtxBase._0024NTd()))
		{
			return 0;
		}
		return _1.ActivityDailyRewardsTimes;
	}

	public int _0024Ifc()
	{
		return m_compResourceBase._0024bZD(MonthCardEffectType.MonthCardEffectType_SecretsDailySweepTime) + _0024fQB()._0024XpD(RectificationFunctionType.AddSecretsSweepCount);
	}

	public SecretsDailyCopyCalcConfigInfo _0024dyD(SecretsCopyType _1, int _1)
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

	protected bool _0024jfc(SecretsCopyType _1, int _1)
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

	protected int _0024Jfc(SecretsCopyType _1, int _1, int _1 = 0)
	{
		int _2;
		int _3;
		switch (_1)
		{
		case SecretsCopyType.SecretsCopyType_CreateLife:
		{
			if (_1 > 0)
			{
				m_compCliqueManualBase._0024mpD(_1, out _2, out _3);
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
				m_compCliqueManualBase._0024mpD(_1, out _2, out _3);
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

	protected int _0024kfc(int _1, List<int> _1)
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

	protected int _0024Kfc(int _1, List<int> _1)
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

	protected void _0024lfc(SecretsCopyType _1, int _1, int _1 = 0)
	{
		int num = _0024Jfc(_1, _1, _1);
		m_compBattleBase._0024JJd(_1._0024nKb(), _1, num, _1);
		m_operateLog.OutputFightOperateLog(_1, _1._0024nKb(), BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	public void _0024fle(SecretsCopyType _1, int _1, bool _1, List<int> _1, List<int> _1, List<int> _1, List<int> _1, bool _1, bool _1, bool _1, bool _1, int _1 = 0)
	{
		SecretsDailyCopyCalcConfigInfo secretsDailyCopyCalcConfigInfo = _0024dyD(_1, _1);
		bool flag = _0024cyD(_1, _1);
		IGamePlayerCompEventPipeBase gamePlayerCompEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		if (_1)
		{
			if (!_1 && !_1)
			{
				if (_1 != null)
				{
					foreach (int item in _1)
					{
						m_compBattleBase._0024zJd(item);
					}
				}
				if (_1 != null)
				{
					foreach (int item2 in _1)
					{
						m_compBattleBase._0024WJd(item2);
					}
				}
			}
			m_compBasicCtxBase._0024BjD(-secretsDailyCopyCalcConfigInfo.m_energySuccess, _1._0024MKb(), _1: true, _1.ToString());
			m_compBasicCtxBase._0024bjD(secretsDailyCopyCalcConfigInfo.m_addPlayerExp, _1._0024MKb(), _1.ToString());
			int num = 0;
			if (_1 == SecretsCopyType.SecretsCopyType_ArrestWarrant)
			{
				if (_1)
				{
					num = _0024CyD(_1);
				}
				else
				{
					num = _0024kfc(_1, _1);
					if (num > _0024CyD(_1))
					{
						m_dc._0024PfE(_1, num);
					}
				}
			}
			else
			{
				num = secretsDailyCopyCalcConfigInfo.m_addGold;
			}
			if (num > 0)
			{
				m_compBasicCtxBase._0024eID(CurrencyType.CurrencyType_Gold, num, _1._0024MKb(), _1.ToString());
			}
			if (_1 != null && _1.Count > 0)
			{
				foreach (int item3 in _1)
				{
					m_compCharacterBase._0024smD(item3, secretsDailyCopyCalcConfigInfo.m_addCharExp, _1._0024MKb());
				}
			}
			if (!_1)
			{
				m_dc._0024JfE(_1, _1);
			}
			if (!_1 && (!flag | _1) && _0024ZXD(_1) > 0)
			{
				_0024DyD(_1);
			}
			if (_1 && !_1)
			{
				m_dc._0024KfE(m_dc._0024kfE() + 1);
			}
			gamePlayerCompEventPipeBase._0024QsD(new EnumableGameEvent(GameEventIdDefine.SecretsVictory, (int)_1, _1, _1 ? 1 : 0, _1 ? 1 : 0, 0, 0, _1));
		}
		else
		{
			m_compBasicCtxBase._0024BjD(-secretsDailyCopyCalcConfigInfo.m_energyFail, _1._0024MKb(), _1: true, _1.ToString());
		}
		m_dc._0024MfE(_1, m_dc._0024mfE(_1) + 1);
		if (_1 == SecretsCopyType.SecretsCopyType_ArrestWarrant)
		{
			int num2 = _0024Kfc(_1, _1);
			if (num2 > 0)
			{
				gamePlayerCompEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.ArrestWarrantDefeat, num2));
			}
		}
		if (!_1)
		{
			m_compBattleBase._0024pJd();
		}
	}

	public void _0024Fle(SecretsCopyType _1, int _1)
	{
		m_dc._0024ofE(_1, _1);
	}

	public void _0024DyD(SecretsCopyType _1)
	{
		int num = m_dc._0024lfE(_1);
		if (_0024zXD(_1) > num)
		{
			m_dc._0024LfE(_1, num + 1);
			return;
		}
		if (m_dc._0024NfE(_1) > 0)
		{
			m_dc._0024ofE(_1, -1);
			return;
		}
		_0024HQB("GamePlayerCompSecretsDailyCopyBase::ReduceSecretsDailyRewardTimes GetSecretsDailyRemainRewardTimes Err. totalTime={0} remainTimes={1}", _0024zXD(_1), _0024ZXD(_1));
	}

	protected void _0024Lfc(bool _1 = false)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_MonthCardArrestWarrantDailyTaskInc);
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(configDataConfigableConstInt);
		if (configDataConfigableConstInt <= 0 || configDataMissionInfo == null)
		{
			_0024HQB("UpdateMonthCardArrestWarrantTask - MonthCardArrestWarrantDailyTaskInc const value not defined, or missioninfo not defined");
			return;
		}
		bool flag = false;
		if (m_compMissionBase._0024MXD(configDataConfigableConstInt))
		{
			flag = true;
		}
		else if (m_compMissionBase._0024rxD(configDataConfigableConstInt))
		{
			flag = true;
		}
		if (flag)
		{
			if (_1)
			{
				return;
			}
			m_compMissionBase._0024uhe(configDataConfigableConstInt);
			flag = false;
		}
		if (m_compResourceBase._0024bZD(MonthCardEffectType.MonthCardEffectType_ArrestWarrantDailyTaskInc) <= 0)
		{
			return;
		}
		if (!m_compMissionBase._0024TXD(configDataConfigableConstInt, out var _, out var _3, _1: false))
		{
			if (_3 != 4601)
			{
				_0024HQB("UpdateMonthCardArrestWarrantTask mission:{0} Accept failed, err:{1}", configDataConfigableConstInt, _3);
			}
		}
		else
		{
			_0024gQB("UpdateMonthCardArrestWarrantTask mission:{0} accepted", configDataConfigableConstInt);
		}
	}

	public bool _0024eyD(int _1, int _1, out int _1)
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
		if (!m_compBasicCtxBase._0024ZiD(num))
		{
			_1 = 2005;
			return false;
		}
		if (m_compBagBase._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		return true;
	}

	protected void _0024mfc(int _1, int _1)
	{
		ConfigDataSpiritLightInfo configDataSpiritLightInfo = ConfigDataLoader.Instance.GetConfigDataSpiritLightInfo(_1);
		int num = _1 * configDataSpiritLightInfo.SweepEnergy;
		m_compBasicCtxBase._0024BjD(-num, SecretsCopyType.SecretsCopyType_SpiritLight._0024MKb(), _1: true, _1.ToString());
		if (configDataSpiritLightInfo.PlayerExp > 0)
		{
			m_compBasicCtxBase._0024bjD(_1 * configDataSpiritLightInfo.PlayerExp, GameFunctionType.GameFunctionType_SecretsDailySweep, _1.ToString());
		}
		m_compEventPipeBase._0024QsD(new EnumableGameEvent(GameEventIdDefine.SecretsVictory, 101));
	}

	public bool _0024EyD(out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		foreach (KeyValuePair<int, ConfigDataSpiritLightInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSpiritLightInfo())
		{
			foreach (int level in item.Value.LevelList)
			{
				_1++;
				if (m_dc._0024jfE(SecretsCopyType.SecretsCopyType_SpiritLight, level))
				{
					_1++;
				}
			}
		}
		return true;
	}

	public bool _0024fyD(out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		foreach (KeyValuePair<int, ConfigDataExpInstanceLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataExpInstanceLevelInfo())
		{
			_1++;
			if (m_dc._0024jfE(SecretsCopyType.SecretsCopyType_ExpInstance, item.Key))
			{
				_1++;
			}
		}
		return true;
	}

	protected virtual void _0024gle()
	{
		m_dc._0024KfE(0);
		foreach (SecretsDailyCopyInfo item in m_dc._0024OfE())
		{
			_0024Dle(item.m_copyType);
			m_dc._0024MfE(item.m_copyType, 0);
		}
		_0024Lfc();
	}

	protected void _0024Mfc(int _1, bool _1)
	{
		_0024Lfc(_1: true);
	}

	private IEnumerable<BattleType> _0024Gle()
	{
		return new List<BattleType>
		{
			BattleType.BattleType_ExpInstance,
			BattleType.BattleType_SecretsCreateLife,
			BattleType.BattleType_SecretsSpiritLight,
			BattleType.BattleType_SecretsArrestWarrant
		};
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Pkd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Gle
		return this._0024Gle();
	}

	private bool _0024hle(BattleType _1, out int _1)
	{
		if (_1 == BattleType.BattleType_SecretsCreateLife || _1 == BattleType.BattleType_SecretsSpiritLight || _1 == BattleType.BattleType_ExpInstance || _1 == BattleType.BattleType_SecretsArrestWarrant)
		{
			_1 = 0;
			return true;
		}
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024qkd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hle
		return this._0024hle(_1, out _1);
	}

	private IEnumerable<int> _0024Hle(BattleType _1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Qkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Hle
		return this._0024Hle(_1);
	}

	private BattleBase _0024ile(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024rkd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ile
		return this._0024ile(_1, _1);
	}

	private void _0024Ile(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024Rkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ile
		this._0024Ile(_1);
	}

	private void _0024jle(BattleType _1, out int _1)
	{
		_1 = 0;
		if ((uint)(_1 - 6) <= 1u || _1 == BattleType.BattleType_ExpInstance)
		{
			GameFunctionType gameFunctionType = TeamHelper._0024Smb(_1);
			int num = m_compBattleBase._0024IJd(0);
			SecretsCopyType secretsCopyType = SecretsCopyTypeExtensions._0024oKb(gameFunctionType);
			_1 = _0024dyD(secretsCopyType, num).m_energyGiveUp;
		}
	}

	void ICustomizedProviderForBattle._0024skd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jle
		this._0024jle(_1, out _1);
	}

	private BattleCamp _0024Jle(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Skd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Jle
		return this._0024Jle(_1);
	}

	private bool _0024kle(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024tkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kle
		return this._0024kle(_1);
	}

	private bool _0024Kle(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Kle
		return this._0024Kle(_1, _1, out _1);
	}

	public bool _0024wjd(BattleType _1)
	{
		return false;
	}

	public bool _0024Wjd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024lle(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024ukd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lle
		this._0024lle(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024Lle(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		SecretsCopyType secretsCopyType = SecretsCopyTypeExtensions._0024NKb(_1);
		if (secretsCopyType == SecretsCopyType.SecretsCopyType_None)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		int[] array = m_compBattleBase._0024jJd();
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
			_0024hQB("GetBattleCustomizedPlayerEnvInfo {0} param count invalid", _1);
		}
		else
		{
			if (num2 > 0 || !_0024YXD(secretsCopyType, num))
			{
				return;
			}
			List<int> list = new List<int>();
			SecretsDailyCopyCalcConfigInfo secretsDailyCopyCalcConfigInfo = _0024dyD(secretsCopyType, num);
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

	void ICustomizedProviderForBattle._0024Ukd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Lle
		this._0024Lle(_1, ref _1, ref _1, _1);
	}

	private void _0024mle(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mle
		this._0024mle(_1, _1, ref _1, ref _1);
	}

	private void _0024Mle(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Mle
		this._0024Mle(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024nle(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024wkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nle
		return this._0024nle(_1);
	}
}
