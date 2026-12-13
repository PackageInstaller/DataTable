using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.UI;

public static class EquipSeparatorWrapper
{
	private static List<int> m_tempSkillIdList = new List<int>();

	private static List<UTuple<string, EquipSeparatorType, ENEnterESClientLogicType>> m_clientEnterLogics;

	private static bool m_haveRegister = false;

	private static bool m_clientLogicListDirty = false;

	private static bool InEquipSeparator
	{
		get
		{
			if (m_clientEnterLogics == null || m_clientEnterLogics.Count <= 0)
			{
				return false;
			}
			if (m_clientLogicListDirty)
			{
				m_clientLogicListDirty = false;
				for (int num = m_clientEnterLogics.Count - 1; num >= 0; num--)
				{
					UTuple<string, EquipSeparatorType, ENEnterESClientLogicType> uTuple = m_clientEnterLogics.get_Item(num);
					if (uTuple.Item3 == ENEnterESClientLogicType.UI)
					{
						UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(uTuple.Item1);
						if (uITaskBase == null || uITaskBase.State != Task.TaskState.Running)
						{
							Debug.LogWarning($"equipseparatorwrapper, {uTuple.Item1}-{uTuple.Item2} uitask not running!");
							m_clientEnterLogics.RemoveAt(num);
						}
					}
				}
			}
			return m_clientEnterLogics.Count > 0;
		}
	}

	private static EquipSeparatorType EquipSeparatorType
	{
		get
		{
			EquipSeparatorType equipSeparatorType = EquipSeparatorType.EquipSeparatorType_Unknow;
			if (InEquipSeparator)
			{
				equipSeparatorType = m_clientEnterLogics.get_Item(m_clientEnterLogics.Count - 1).Item2;
			}
			if (equipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
			{
				Debug.LogError($"equipseparatorwrapper-uiMarkType is Unkown");
				return equipSeparatorType;
			}
			EquipSeparatorType equipSeparatorType2 = Singleton<EquipSeparatorDataManager>.Instance.GetEquipSeparatorType();
			if (equipSeparatorType != equipSeparatorType2)
			{
				Debug.Log($"equipseparatorwrapper-notsame-setdatamanager:{equipSeparatorType}!={equipSeparatorType2}");
				Singleton<EquipSeparatorDataManager>.Instance.EnterEquipSeparator(equipSeparatorType);
			}
			return equipSeparatorType;
		}
	}

	public static void SendEnterEquipSeparator(EquipSeparatorType _1, Action<EquipSeparatorEnterReqNetTask> _1 = null)
	{
		new EquipSeparatorEnterReqNetTask(_1).Send(_1);
	}

	public static void SendEnterEquipSeparator(int _1, Action<EquipSeparatorEnterReqNetTask> _1 = null)
	{
		ConfigDataEquipSeparatorTypeInfo equipSeparatorTypeInfoByActivity = GetEquipSeparatorTypeInfoByActivity(OperationalActivityType.OperationalActivityType_None, _1);
		if (equipSeparatorTypeInfoByActivity != null)
		{
			SendEnterEquipSeparator(equipSeparatorTypeInfoByActivity.ESType, _1);
		}
	}

	public static void SendEnterEquipSeparator(OperationalActivityType _1, Action<EquipSeparatorEnterReqNetTask> _1 = null)
	{
		ConfigDataEquipSeparatorTypeInfo equipSeparatorTypeInfoByActivity = GetEquipSeparatorTypeInfoByActivity(_1, 0);
		if (equipSeparatorTypeInfoByActivity != null)
		{
			SendEnterEquipSeparator(equipSeparatorTypeInfoByActivity.ESType, _1);
		}
	}

	public static void EnterEquipSeparator(string _1, EquipSeparatorType _1, bool _1 = false, ENEnterESClientLogicType _1 = ENEnterESClientLogicType.UI)
	{
		Debug.Log($"equipseparatorwrapper-EnterEquipSeparator:{_1},{_1},{_1}");
		RegisterUIEvent();
		AddClientEnterLogic(_1, _1, _1);
		if (_1)
		{
			Singleton<EquipSeparatorDataManager>.Instance.EnterEquipSeparator(_1);
			Singleton<EquipSeparatorDataManager>.Instance.ReloadAllActor(_1: false);
		}
	}

	public static StaticActor GetStaticActor(int _1, bool _1 = false)
	{
		if (EquipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
			if (gamePlayer != null)
			{
				return gamePlayer._0024qmD(_1) as StaticActor;
			}
			return null;
		}
		return GetEquipSeparatorActor(_1, _1);
	}

	public static bool IsEquipValid(EquipSeparatorType _1, bool _1 = false)
	{
		bool flag = GameStaticVar.gamePlayer._0024zRD(_1, out var _2);
		if (_1 && !flag)
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
		}
		return flag;
	}

	public static StaticActor GetStaticActorPreview(int _1)
	{
		return GameStaticVar.gamePlayer._0024qmD(_1) as StaticActor;
	}

	public static IEnumerable<IStaticActor> GetStaticActorsPreview()
	{
		EquipSeparatorType equipSeparatorType = EquipSeparatorType;
		if (!IsEquipValid(equipSeparatorType))
		{
			return GameStaticVar.gamePlayer._0024QmD();
		}
		return GameStaticVar.gamePlayer._0024LVd(equipSeparatorType);
	}

	public static IEnumerable<IStaticActor> GetStaticActors()
	{
		if (EquipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			return GameStaticVar.gamePlayer._0024QmD();
		}
		return Singleton<EquipSeparatorDataManager>.Instance.GetAllActorList();
	}

	public static int GetCharWeaponUsingFaBao(int _1, out int _1)
	{
		_1 = 0;
		if (EquipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			return FaBaoUtility.GetCharWeaponUsingFaBao(_1, out _1);
		}
		return GameStaticVar.gamePlayer?._0024oVd(EquipSeparatorType, _1, out _1) ?? 0;
	}

	public static int FaBaoEnchantSlotGetEnchantEx(this FaBaoActor _1, int _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		if (EquipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			return _1._0024hpd(_1);
		}
		return GameStaticVar.gamePlayer?._0024NVd(EquipSeparatorType, _1._0024RNC(), _1) ?? 0;
	}

	public static void SendEquipFabaoMsg(int _1, int _1, int _1, bool _1, Action<bool> _1)
	{
		new EquipSeparatorEquipFabaoReqNetTask(EquipSeparatorType, _1, _1, _1, _1).Send((EquipSeparatorEquipFabaoReqNetTask equipSeparatorEquipFabaoReqNetTask) =>
		{
			if (equipSeparatorEquipFabaoReqNetTask.Result == 0)
			{
				Singleton<EquipSeparatorDataManager>.Instance.UpdateActor(_1);
			}
			if (_1 != null)
			{
				_1(equipSeparatorEquipFabaoReqNetTask.Result == 0);
			}
		});
	}

	public static void SendEquipSoulMsg(int _1, long _1, int _1, bool _1, Action<bool> _1)
	{
		int oldEquipChar = GameStaticVar.gamePlayer._0024MVd(EquipSeparatorType, _1);
		new EquipSeparatorEquipSoulReqNetTask(EquipSeparatorType, _1, _1, _1, _1).Send((EquipSeparatorEquipSoulReqNetTask equipSeparatorEquipSoulReqNetTask) =>
		{
			if (equipSeparatorEquipSoulReqNetTask.Result == 0)
			{
				if (_1 && oldEquipChar != _1)
				{
					Singleton<EquipSeparatorDataManager>.Instance.UpdateActor(oldEquipChar);
				}
				Singleton<EquipSeparatorDataManager>.Instance.UpdateActor(_1);
				GetEquipSeparatorActor(_1, _1: true);
			}
			if (_1 != null)
			{
				_1(equipSeparatorEquipSoulReqNetTask.Result == 0);
			}
		});
	}

	public static int GetSoulInlaidCharId(long _1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return 0;
		}
		if (EquipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			return gamePlayer._0024yHD(_1);
		}
		return gamePlayer._0024MVd(EquipSeparatorType, _1);
	}

	public static bool CanWeaponInlaySoul(int _1, long _1, int _1, out int _1)
	{
		StaticActor staticActor = GetStaticActor(_1);
		if (staticActor == null)
		{
			_1 = 14623;
			return false;
		}
		long num = staticActor._0024GMd(_1);
		if (num == int.MinValue)
		{
			_1 = 14624;
			return false;
		}
		if (_1 == num)
		{
			_1 = 3715;
			return false;
		}
		SoulItemInfo soulItemInfo = GameStaticVar.gamePlayer._0024JhD<SoulItemInfo>(_1);
		if (!staticActor._0024eMd(soulItemInfo, _1, out _1))
		{
			return false;
		}
		if (!staticActor._0024DMd(soulItemInfo, _1, out _1))
		{
			return false;
		}
		return true;
	}

	public static bool CanWeaponTakeDownSoul(int _1, long _1, out int _1)
	{
		StaticActor staticActor = GetStaticActor(_1);
		if (staticActor == null)
		{
			_1 = 14623;
			return false;
		}
		if (!staticActor._0024fMd(_1, out _1))
		{
			return false;
		}
		return true;
	}

	public static void SendStonePlanEquipMsg(int _1, int _1, Action<bool> _1)
	{
		new EquipSeparatorSoulPlanApplyReqNetTask(EquipSeparatorType, _1, _1).Send((EquipSeparatorSoulPlanApplyReqNetTask equipSeparatorSoulPlanApplyReqNetTask) =>
		{
			if (equipSeparatorSoulPlanApplyReqNetTask.Result == 0)
			{
				foreach (int effectCharId in equipSeparatorSoulPlanApplyReqNetTask.m_effectCharIds)
				{
					Singleton<EquipSeparatorDataManager>.Instance.UpdateActor(effectCharId);
				}
				GetEquipSeparatorActor(_1, _1: true);
			}
			if (_1 != null)
			{
				_1(equipSeparatorSoulPlanApplyReqNetTask.Result == 0);
			}
		});
	}

	public static SoulPlanInfo GetSoulPlanInfoByCharId(int _1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return null;
		}
		if (EquipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			return gamePlayer._0024Rae(_1);
		}
		return gamePlayer._0024PVd(EquipSeparatorType, _1);
	}

	public static bool EquipSeparatorSoulPlanApplyCan(int _1, int _1, out int _1)
	{
		_1 = 0;
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return false;
		}
		if (EquipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			return gamePlayer._0024vae(_1, _1, out _1);
		}
		return gamePlayer._0024esD(EquipSeparatorType, _1, _1, out _1);
	}

	public static void SendEnchantmentSetApplyReq(int _1, int _1, Action<bool> _1)
	{
		new EquipSeparatorJewelryPlanApplyReqNetTask(EquipSeparatorType, _1, _1).Send((EquipSeparatorJewelryPlanApplyReqNetTask equipSeparatorJewelryPlanApplyReqNetTask) =>
		{
			if (equipSeparatorJewelryPlanApplyReqNetTask.Result == 0)
			{
				foreach (int effectCharId in equipSeparatorJewelryPlanApplyReqNetTask.m_effectCharIds)
				{
					Singleton<EquipSeparatorDataManager>.Instance.UpdateActor(effectCharId);
				}
				GetEquipSeparatorActor(_1, _1: true);
			}
			if (_1 != null)
			{
				_1(equipSeparatorJewelryPlanApplyReqNetTask.Result == 0);
			}
		});
	}

	public static void SendEquipEnchanteMsg(int _1, long _1, Action<bool> _1)
	{
		int oldEquipCharId = GameStaticVar.gamePlayer._0024nVd(EquipSeparatorType, _1);
		new EquipSeparatorJewelryReqNetTask(EquipSeparatorType, _1, 0, _1, _1: true).Send((EquipSeparatorJewelryReqNetTask equipSeparatorJewelryReqNetTask) =>
		{
			if (equipSeparatorJewelryReqNetTask.Result == 0)
			{
				Singleton<EquipSeparatorDataManager>.Instance.UpdateActor(oldEquipCharId);
				Singleton<EquipSeparatorDataManager>.Instance.UpdateActor(_1);
				GetEquipSeparatorActor(_1, _1: true);
			}
			if (_1 != null)
			{
				_1(equipSeparatorJewelryReqNetTask.Result == 0);
			}
		});
	}

	public static void SendUnEquipEnchanteMsg(int _1, CharacterEquipType _1, Action<bool> _1)
	{
		new EquipSeparatorJewelryReqNetTask(EquipSeparatorType, _1, (int)_1, 0L, _1: false).Send((EquipSeparatorJewelryReqNetTask equipSeparatorJewelryReqNetTask) =>
		{
			if (equipSeparatorJewelryReqNetTask.Result == 0)
			{
				Singleton<EquipSeparatorDataManager>.Instance.UpdateActor(_1);
				GetEquipSeparatorActor(_1, _1: true);
			}
			if (_1 != null)
			{
				_1(equipSeparatorJewelryReqNetTask.Result == 0);
			}
		});
	}

	public static int GetScrollInlaidCharId(long _1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return 0;
		}
		if (EquipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			return gamePlayer._0024whD(_1);
		}
		return gamePlayer._0024nVd(EquipSeparatorType, _1);
	}

	public static bool CanCharacterEquipEnchantment(int _1, long _1, out int _1)
	{
		StaticActor staticActor = GetStaticActor(_1);
		if (staticActor == null)
		{
			_1 = 14623;
			return false;
		}
		InstanceBagItem instanceBagItem = GameStaticVar.gamePlayer._0024JhD<InstanceBagItem>(_1);
		return staticActor._0024CLd(instanceBagItem, out _1);
	}

	public static bool EquipSeparatorJewelryPlanApplyCan(int _1, int _1, out int _1)
	{
		_1 = 0;
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return false;
		}
		if (EquipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			return gamePlayer._0024UBe(_1, _1, out _1);
		}
		return gamePlayer._0024EsD(EquipSeparatorType, _1, _1, out _1);
	}

	public static int GetMinBattlePowerCharJewelryInfo(int _1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return 0;
		}
		List<InstanceBagItem> list = GameStaticVar.gamePlayer._0024KhD<InstanceBagItem>(ItemType.ItemType_EnchantmentScroll, _1).ToList();
		if (EquipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			return GameStaticVar.gamePlayer._0024vBe(list)?.MinBattlePowerChar ?? 0;
		}
		InstanceBagItem instanceBagItem = gamePlayer._0024gsD(EquipSeparatorType, list);
		if (instanceBagItem == null)
		{
			return 0;
		}
		return GetScrollInlaidCharId(instanceBagItem.InstanceId);
	}

	public static void SendEquipSeparatorEquipGodDemonReq(int _1, int _1, int _1, Action<bool, int, int, int, int> _1)
	{
		bool flag = GodDemonUIUtil.IsAttackSlot(GetEquipSeparatorActor(_1)._0024cFC(), _1);
		new EquipSeparatorEquipGodDemonReqNetTask(EquipSeparatorType, _1, _1, _1, flag).Send((EquipSeparatorEquipGodDemonReqNetTask equipSeparatorEquipGodDemonReqNetTask) =>
		{
			if (equipSeparatorEquipGodDemonReqNetTask.Result == 0)
			{
				GetEquipSeparatorActor(equipSeparatorEquipGodDemonReqNetTask.OldGodDemonId, _1: true);
				GetEquipSeparatorActor(equipSeparatorEquipGodDemonReqNetTask.m_charId, _1: true);
			}
			else
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(equipSeparatorEquipGodDemonReqNetTask.Result);
			}
			if (_1 != null)
			{
				_1(equipSeparatorEquipGodDemonReqNetTask.Result == 0, equipSeparatorEquipGodDemonReqNetTask.m_charId, equipSeparatorEquipGodDemonReqNetTask.m_slot, equipSeparatorEquipGodDemonReqNetTask.m_slotCharId, equipSeparatorEquipGodDemonReqNetTask.OldGodDemonId);
			}
		});
	}

	public static int GetCharJoinedToGodDemonId(int _1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return 0;
		}
		if (EquipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			return gamePlayer._0024EnD(_1);
		}
		return gamePlayer._0024FsD(EquipSeparatorType, _1);
	}

	public static void GetCustomSkillInfo(StaticActor _1, ref List<int> _1, ref List<int> _1, ref int _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1 == null)
		{
			_1 = new List<int>();
		}
		if (_1 == null)
		{
			_1 = new List<int>();
		}
		_1.Clear();
		_1.Clear();
		_1.AddRange(_1._0024MhC());
		_1.AddRange(_1._0024QhC());
		_1 = _1._0024RhC();
		if (_1._0024oLD() != StaticActorSourceFromType.BotGameAid && _1._0024oLD() != StaticActorSourceFromType.FriendAid && GameStaticVar.gamePlayer._0024BsD(EquipSeparatorType, _1._0024MIC()) && GameStaticVar.gamePlayer._0024bsD(EquipSeparatorType, _1._0024MIC(), out var _, out var _3, out var _4, out var _5))
		{
			_1 += _3;
			_1.AddRange(_4);
			_1.AddRange(_5);
		}
		for (int num = _1.Count - 1; num >= 0; num--)
		{
			int innerForceArcaneSkillPreSkill = ConfigDataLoader.Instance.GetInnerForceArcaneSkillPreSkill(_1.get_Item(num));
			if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(innerForceArcaneSkillPreSkill) && _1.Contains(innerForceArcaneSkillPreSkill))
			{
				_1.Remove(innerForceArcaneSkillPreSkill);
			}
		}
		for (int num2 = _1.Count - 1; num2 >= 0; num2--)
		{
			int innerForceArcaneSkillPreSkill2 = ConfigDataLoader.Instance.GetInnerForceArcaneSkillPreSkill(_1.get_Item(num2));
			if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(innerForceArcaneSkillPreSkill2) && _1.Contains(innerForceArcaneSkillPreSkill2))
			{
				_1.Remove(innerForceArcaneSkillPreSkill2);
			}
		}
	}

	public static bool CheckSkillConflict(StaticActor _1, int _1, bool _1, out int _1)
	{
		_1 = 0;
		if (_1 == null)
		{
			return false;
		}
		StaticActorSourceFromType staticActorSourceFromType = _1._0024oLD();
		if (staticActorSourceFromType != StaticActorSourceFromType.BotGameAid && staticActorSourceFromType != StaticActorSourceFromType.FriendAid && GameStaticVar.gamePlayer._0024BsD(EquipSeparatorType, _1._0024MIC()))
		{
			m_tempSkillIdList.Clear();
			m_tempSkillIdList.AddRange(_1._0024khC());
			m_tempSkillIdList.AddRange(_1._0024NhC());
			return GameStaticVar.gamePlayer._0024rVd(EquipSeparatorType, _1._0024MIC(), _1, m_tempSkillIdList, out _1);
		}
		return _1._0024shC(_1, _1, out _1);
	}

	public static bool CanSelectSkill(StaticActor _1, int _1, bool _1, bool _1, out int _1)
	{
		_1 = 0;
		if (_1 == null)
		{
			return true;
		}
		if (GameStaticVar.gamePlayer._0024BsD(EquipSeparatorType, _1._0024MIC()))
		{
			return GameStaticVar.gamePlayer._0024QVd(EquipSeparatorType, _1, _1, _1, _1, out _1);
		}
		if (_1)
		{
			return _1._0024Mmd(_1, _1, out _1);
		}
		return true;
	}

	private static StaticActor GetEquipSeparatorActor(int _1, bool _1 = false)
	{
		if (!Singleton<EquipSeparatorDataManager>.HasInstance)
		{
			IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
			if (gamePlayer != null)
			{
				return gamePlayer._0024qmD(_1) as StaticActor;
			}
			return null;
		}
		return Singleton<EquipSeparatorDataManager>.Instance.GetActor(_1, _1);
	}

	private static void RegisterUIEvent()
	{
		if (!m_haveRegister)
		{
			m_haveRegister = true;
			m_clientEnterLogics = new List<UTuple<string, EquipSeparatorType, ENEnterESClientLogicType>>();
			Singleton<EventManager>.Instance._0024QNb<string>(EventID.UITask_OnPause, OnUITaskPauseStop);
			Singleton<EventManager>.Instance._0024QNb<string>(EventID.UITask_OnStop, OnUITaskPauseStop);
			Singleton<EventManager>.Instance._0024QNb<string>(EventID.UITask_OnPreStart, OnUITaskPreOpen);
			Singleton<EventManager>.Instance._0024QNb<string>(EventID.UITask_OnPreResume, OnUITaskPreOpen);
		}
	}

	private static void OnUITaskPauseStop(string _1)
	{
		RemoveEquipSeparatorLogic(_1, ENEnterESClientLogicType.UI);
	}

	private static void OnUITaskPreOpen(string _1)
	{
		if (Singleton<EquipSeparatorDataManager>.HasInstance)
		{
			switch (_1)
			{
			case "CharacterListUITask":
			case "ImmediateGradeListUITask":
			case "DestinyUITask":
			case "CharacterFastUpgradeUITask":
			case "SoulIntensifyUITask":
				Singleton<EquipSeparatorDataManager>.Instance.ClearDataCache(EquipSeparatorType.EquipSeparatorType_Unknow);
				break;
			}
		}
	}

	private static void RemoveEquipSeparatorLogic(string _1, ENEnterESClientLogicType _1)
	{
		if (m_clientEnterLogics == null)
		{
			return;
		}
		for (int num = m_clientEnterLogics.Count - 1; num >= 0; num--)
		{
			UTuple<string, EquipSeparatorType, ENEnterESClientLogicType> uTuple = m_clientEnterLogics.get_Item(num);
			if (uTuple.Item1 == _1 && uTuple.Item3 == _1)
			{
				Debug.Log($"equipseparatorwrapper-RemoveLogic:{uTuple.Item1},{uTuple.Item2},{uTuple.Item3}");
				m_clientEnterLogics.RemoveAt(num);
			}
		}
	}

	private static void AddClientEnterLogic(string _1, EquipSeparatorType _1, ENEnterESClientLogicType _1)
	{
		RemoveEquipSeparatorLogic(_1, _1);
		m_clientEnterLogics.Add(new UTuple<string, EquipSeparatorType, ENEnterESClientLogicType>(_1, _1, _1));
		m_clientLogicListDirty = true;
	}

	public static ConfigDataEquipSeparatorTypeInfo GetEquipSeparatorTypeInfoByActivity(OperationalActivityType _1, int _1)
	{
		if (_1 == 0)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024xYD(_1);
			if (iLBOperationalActivityBase != null)
			{
				_1 = iLBOperationalActivityBase._0024pIe();
			}
		}
		foreach (ConfigDataEquipSeparatorTypeInfo value in ConfigDataLoader.Instance.GetAllConfigDataEquipSeparatorTypeInfo().Values)
		{
			if (value.ActivityIds.Contains(_1))
			{
				return value;
			}
		}
		return null;
	}

	public static bool IsKongfu(OperationalActivityType _1, int _1 = 0)
	{
		ConfigDataEquipSeparatorTypeInfo equipSeparatorTypeInfoByActivity = GetEquipSeparatorTypeInfoByActivity(_1, _1);
		if (equipSeparatorTypeInfoByActivity != null)
		{
			return equipSeparatorTypeInfoByActivity.CharKongFu > 0;
		}
		return false;
	}

	public static bool IsKongfu(EquipSeparatorType _1)
	{
		ConfigDataEquipSeparatorTypeInfo configDataEquipSeparatorTypeInfo = ConfigDataLoader.Instance.GetConfigDataEquipSeparatorTypeInfo((int)_1);
		if (configDataEquipSeparatorTypeInfo != null)
		{
			return configDataEquipSeparatorTypeInfo.CharKongFu > 0;
		}
		return false;
	}

	public static bool IsSpecialChar(StaticActor _1)
	{
		ConfigDataEquipSeparatorTypeInfo configDataEquipSeparatorTypeInfo = ConfigDataLoader.Instance.GetConfigDataEquipSeparatorTypeInfo((int)EquipSeparatorType);
		if (configDataEquipSeparatorTypeInfo != null && configDataEquipSeparatorTypeInfo.CustomizedFunType == GameFunctionType.GameFunctionType_GDTribulation)
		{
			ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetAllConfigDataGDTribulationEntryInfo().Values.First((ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo2) => configDataGDTribulationEntryInfo2.ESType == EquipSeparatorType);
			if (configDataGDTribulationEntryInfo == null)
			{
				return false;
			}
			return GDTribulationMainUtil.IsSPCharacter(configDataGDTribulationEntryInfo.ID, _1);
		}
		return false;
	}
}
