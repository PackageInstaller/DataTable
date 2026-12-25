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

	public static void SendEnterEquipSeparator(EquipSeparatorType p1, Action<EquipSeparatorEnterReqNetTask> p2 = null)
	{
		new EquipSeparatorEnterReqNetTask(p1).Send(p2);
	}

	public static void SendEnterEquipSeparator(int p1, Action<EquipSeparatorEnterReqNetTask> p2 = null)
	{
		ConfigDataEquipSeparatorTypeInfo equipSeparatorTypeInfoByActivity = GetEquipSeparatorTypeInfoByActivity(OperationalActivityType.OperationalActivityType_None, p1);
		if (equipSeparatorTypeInfoByActivity != null)
		{
			SendEnterEquipSeparator(equipSeparatorTypeInfoByActivity.ESType, p2);
		}
	}

	public static void SendEnterEquipSeparator(OperationalActivityType p1, Action<EquipSeparatorEnterReqNetTask> p2 = null)
	{
		ConfigDataEquipSeparatorTypeInfo equipSeparatorTypeInfoByActivity = GetEquipSeparatorTypeInfoByActivity(p1, 0);
		if (equipSeparatorTypeInfoByActivity != null)
		{
			SendEnterEquipSeparator(equipSeparatorTypeInfoByActivity.ESType, p2);
		}
	}

	public static void EnterEquipSeparator(string p1, EquipSeparatorType p2, bool p3 = false, ENEnterESClientLogicType p4 = ENEnterESClientLogicType.UI)
	{
		Debug.Log($"equipseparatorwrapper-EnterEquipSeparator:{p1},{p2},{p4}");
		RegisterUIEvent();
		AddClientEnterLogic(p1, p2, p4);
		if (p3)
		{
			Singleton<EquipSeparatorDataManager>.Instance.EnterEquipSeparator(p2);
			Singleton<EquipSeparatorDataManager>.Instance.ReloadAllActor(p1: false);
		}
	}

	public static StaticActor GetStaticActor(int p1, bool p2 = false)
	{
		if (EquipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
			if (gamePlayer != null)
			{
				return gamePlayer._0024snD(p1) as StaticActor;
			}
			return null;
		}
		return GetEquipSeparatorActor(p1, p2);
	}

	public static bool IsEquipValid(EquipSeparatorType p1, bool p2 = false)
	{
		bool flag = GameStaticVar.gamePlayer._0024btD(p1, out var p3);
		if (p2 && !flag)
		{
			CommonUtility.ShowErrorCodeStringInfo(p3);
		}
		return flag;
	}

	public static StaticActor GetStaticActorPreview(int p1)
	{
		return GameStaticVar.gamePlayer._0024snD(p1) as StaticActor;
	}

	public static IEnumerable<IStaticActor> GetStaticActorsPreview()
	{
		EquipSeparatorType equipSeparatorType = EquipSeparatorType;
		if (!IsEquipValid(equipSeparatorType))
		{
			return GameStaticVar.gamePlayer._0024SnD();
		}
		return GameStaticVar.gamePlayer._0024NWd(equipSeparatorType);
	}

	public static IEnumerable<IStaticActor> GetStaticActors()
	{
		if (EquipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			return GameStaticVar.gamePlayer._0024SnD();
		}
		return Singleton<EquipSeparatorDataManager>.Instance.GetAllActorList();
	}

	public static int GetCharWeaponUsingFaBao(int p1, out int p2)
	{
		p2 = 0;
		if (EquipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			return FaBaoUtility.GetCharWeaponUsingFaBao(p1, out p2);
		}
		return GameStaticVar.gamePlayer?._0024qWd(EquipSeparatorType, p1, out p2) ?? 0;
	}

	public static int FaBaoEnchantSlotGetEnchantEx(this FaBaoActor p1, int p2)
	{
		if (p1 == null)
		{
			return 0;
		}
		if (EquipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			return p1._0024jqd(p2);
		}
		return GameStaticVar.gamePlayer?._0024PWd(EquipSeparatorType, p1._0024qOC(), p2) ?? 0;
	}

	public static void SendEquipFabaoMsg(int p1, int p2, int p3, bool p4, Action<bool> p5)
	{
		new EquipSeparatorEquipFabaoReqNetTask(EquipSeparatorType, p1, p2, p3, p4).Send((EquipSeparatorEquipFabaoReqNetTask equipSeparatorEquipFabaoReqNetTask) =>
		{
			if (equipSeparatorEquipFabaoReqNetTask.Result == 0)
			{
				Singleton<EquipSeparatorDataManager>.Instance.UpdateActor(p1);
			}
			if (p5 != null)
			{
				p5(equipSeparatorEquipFabaoReqNetTask.Result == 0);
			}
		});
	}

	public static void SendEquipSoulMsg(int p1, long p2, int p3, bool p4, Action<bool> p5)
	{
		int oldEquipChar = GameStaticVar.gamePlayer._0024OWd(EquipSeparatorType, p2);
		new EquipSeparatorEquipSoulReqNetTask(EquipSeparatorType, p1, p3, p2, p4).Send((EquipSeparatorEquipSoulReqNetTask equipSeparatorEquipSoulReqNetTask) =>
		{
			if (equipSeparatorEquipSoulReqNetTask.Result == 0)
			{
				if (p4 && oldEquipChar != p1)
				{
					Singleton<EquipSeparatorDataManager>.Instance.UpdateActor(oldEquipChar);
				}
				Singleton<EquipSeparatorDataManager>.Instance.UpdateActor(p1);
				GetEquipSeparatorActor(p1, p2: true);
			}
			if (p5 != null)
			{
				p5(equipSeparatorEquipSoulReqNetTask.Result == 0);
			}
		});
	}

	public static int GetSoulInlaidCharId(long p1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return 0;
		}
		if (EquipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			return gamePlayer._0024ajD(p1);
		}
		return gamePlayer._0024OWd(EquipSeparatorType, p1);
	}

	public static bool CanWeaponInlaySoul(int p1, long p2, int p3, out int p4)
	{
		StaticActor staticActor = GetStaticActor(p1);
		if (staticActor == null)
		{
			p4 = 14623;
			return false;
		}
		long num = staticActor._0024INd(p3);
		if (num == int.MinValue)
		{
			p4 = 14624;
			return false;
		}
		if (p2 == num)
		{
			p4 = 3715;
			return false;
		}
		SoulItemInfo p5 = GameStaticVar.gamePlayer._0024LiD<SoulItemInfo>(p2);
		if (!staticActor._0024gNd(p5, p3, out p4))
		{
			return false;
		}
		if (!staticActor._0024FNd(p5, p3, out p4))
		{
			return false;
		}
		return true;
	}

	public static bool CanWeaponTakeDownSoul(int p1, long p2, out int p3)
	{
		StaticActor staticActor = GetStaticActor(p1);
		if (staticActor == null)
		{
			p3 = 14623;
			return false;
		}
		if (!staticActor._0024hNd(p2, out p3))
		{
			return false;
		}
		return true;
	}

	public static void SendStonePlanEquipMsg(int p1, int p2, Action<bool> p3)
	{
		new EquipSeparatorSoulPlanApplyReqNetTask(EquipSeparatorType, p1, p2).Send((EquipSeparatorSoulPlanApplyReqNetTask equipSeparatorSoulPlanApplyReqNetTask) =>
		{
			if (equipSeparatorSoulPlanApplyReqNetTask.Result == 0)
			{
				foreach (int effectCharId in equipSeparatorSoulPlanApplyReqNetTask.m_effectCharIds)
				{
					Singleton<EquipSeparatorDataManager>.Instance.UpdateActor(effectCharId);
				}
				GetEquipSeparatorActor(p1, p2: true);
			}
			if (p3 != null)
			{
				p3(equipSeparatorSoulPlanApplyReqNetTask.Result == 0);
			}
		});
	}

	public static SoulPlanInfo GetSoulPlanInfoByCharId(int p1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return null;
		}
		if (EquipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			return gamePlayer._0024Tbe(p1);
		}
		return gamePlayer._0024RWd(EquipSeparatorType, p1);
	}

	public static bool EquipSeparatorSoulPlanApplyCan(int p1, int p2, out int p3)
	{
		p3 = 0;
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return false;
		}
		if (EquipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			return gamePlayer._0024xbe(p2, p1, out p3);
		}
		return gamePlayer._0024gtD(EquipSeparatorType, p1, p2, out p3);
	}

	public static void SendEnchantmentSetApplyReq(int p1, int p2, Action<bool> p3)
	{
		new EquipSeparatorJewelryPlanApplyReqNetTask(EquipSeparatorType, p1, p2).Send((EquipSeparatorJewelryPlanApplyReqNetTask equipSeparatorJewelryPlanApplyReqNetTask) =>
		{
			if (equipSeparatorJewelryPlanApplyReqNetTask.Result == 0)
			{
				foreach (int effectCharId in equipSeparatorJewelryPlanApplyReqNetTask.m_effectCharIds)
				{
					Singleton<EquipSeparatorDataManager>.Instance.UpdateActor(effectCharId);
				}
				GetEquipSeparatorActor(p1, p2: true);
			}
			if (p3 != null)
			{
				p3(equipSeparatorJewelryPlanApplyReqNetTask.Result == 0);
			}
		});
	}

	public static void SendEquipEnchanteMsg(int p1, long p2, Action<bool> p3)
	{
		int oldEquipCharId = GameStaticVar.gamePlayer._0024pWd(EquipSeparatorType, p2);
		new EquipSeparatorJewelryReqNetTask(EquipSeparatorType, p1, 0, p2, p5: true).Send((EquipSeparatorJewelryReqNetTask equipSeparatorJewelryReqNetTask) =>
		{
			if (equipSeparatorJewelryReqNetTask.Result == 0)
			{
				Singleton<EquipSeparatorDataManager>.Instance.UpdateActor(oldEquipCharId);
				Singleton<EquipSeparatorDataManager>.Instance.UpdateActor(p1);
				GetEquipSeparatorActor(p1, p2: true);
			}
			if (p3 != null)
			{
				p3(equipSeparatorJewelryReqNetTask.Result == 0);
			}
		});
	}

	public static void SendUnEquipEnchanteMsg(int p1, CharacterEquipType p2, Action<bool> p3)
	{
		new EquipSeparatorJewelryReqNetTask(EquipSeparatorType, p1, (int)p2, 0L, p5: false).Send((EquipSeparatorJewelryReqNetTask equipSeparatorJewelryReqNetTask) =>
		{
			if (equipSeparatorJewelryReqNetTask.Result == 0)
			{
				Singleton<EquipSeparatorDataManager>.Instance.UpdateActor(p1);
				GetEquipSeparatorActor(p1, p2: true);
			}
			if (p3 != null)
			{
				p3(equipSeparatorJewelryReqNetTask.Result == 0);
			}
		});
	}

	public static int GetScrollInlaidCharId(long p1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return 0;
		}
		if (EquipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			return gamePlayer._0024yiD(p1);
		}
		return gamePlayer._0024pWd(EquipSeparatorType, p1);
	}

	public static bool CanCharacterEquipEnchantment(int p1, long p2, out int p3)
	{
		StaticActor staticActor = GetStaticActor(p1);
		if (staticActor == null)
		{
			p3 = 14623;
			return false;
		}
		InstanceBagItem p4 = GameStaticVar.gamePlayer._0024LiD<InstanceBagItem>(p2);
		return staticActor._0024EMd(p4, out p3);
	}

	public static bool EquipSeparatorJewelryPlanApplyCan(int p1, int p2, out int p3)
	{
		p3 = 0;
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return false;
		}
		if (EquipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			return gamePlayer._0024WCe(p1, p2, out p3);
		}
		return gamePlayer._0024GtD(EquipSeparatorType, p1, p2, out p3);
	}

	public static int GetMinBattlePowerCharJewelryInfo(int p1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return 0;
		}
		List<InstanceBagItem> list = GameStaticVar.gamePlayer._0024MiD<InstanceBagItem>(ItemType.ItemType_EnchantmentScroll, p1).ToList();
		if (EquipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			return GameStaticVar.gamePlayer._0024xCe(list)?.MinBattlePowerChar ?? 0;
		}
		InstanceBagItem instanceBagItem = gamePlayer._0024itD(EquipSeparatorType, list);
		if (instanceBagItem == null)
		{
			return 0;
		}
		return GetScrollInlaidCharId(instanceBagItem.InstanceId);
	}

	public static void SendEquipSeparatorEquipGodDemonReq(int p1, int p2, int p3, Action<bool, int, int, int, int> p4)
	{
		bool p5 = GodDemonUIUtil.IsAttackSlot(GetEquipSeparatorActor(p1)._0024XgC(), p2);
		new EquipSeparatorEquipGodDemonReqNetTask(EquipSeparatorType, p1, p3, p2, p5).Send((EquipSeparatorEquipGodDemonReqNetTask equipSeparatorEquipGodDemonReqNetTask) =>
		{
			if (equipSeparatorEquipGodDemonReqNetTask.Result == 0)
			{
				GetEquipSeparatorActor(equipSeparatorEquipGodDemonReqNetTask.OldGodDemonId, p2: true);
				GetEquipSeparatorActor(equipSeparatorEquipGodDemonReqNetTask.m_charId, p2: true);
			}
			else
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(equipSeparatorEquipGodDemonReqNetTask.Result);
			}
			if (p4 != null)
			{
				p4(equipSeparatorEquipGodDemonReqNetTask.Result == 0, equipSeparatorEquipGodDemonReqNetTask.m_charId, equipSeparatorEquipGodDemonReqNetTask.m_slot, equipSeparatorEquipGodDemonReqNetTask.m_slotCharId, equipSeparatorEquipGodDemonReqNetTask.OldGodDemonId);
			}
		});
	}

	public static int GetCharJoinedToGodDemonId(int p1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return 0;
		}
		if (EquipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			return gamePlayer._0024GoD(p1);
		}
		return gamePlayer._0024HtD(EquipSeparatorType, p1);
	}

	public static void GetCustomSkillInfo(StaticActor p1, ref List<int> p2, ref List<int> p3, ref int p4)
	{
		if (p1 == null)
		{
			return;
		}
		if (p2 == null)
		{
			p2 = new List<int>();
		}
		if (p3 == null)
		{
			p3 = new List<int>();
		}
		p2.Clear();
		p3.Clear();
		p2.AddRange(p1._0024IiC());
		p3.AddRange(p1._0024MiC());
		p4 = p1._0024NiC();
		if (p1._0024qMD() != StaticActorSourceFromType.BotGameAid && p1._0024qMD() != StaticActorSourceFromType.FriendAid && GameStaticVar.gamePlayer._0024DtD(EquipSeparatorType, p1._0024IJC()) && GameStaticVar.gamePlayer._0024dtD(EquipSeparatorType, p1._0024IJC(), out var _, out var p6, out var p7, out var p8))
		{
			p4 += p6;
			p2.AddRange(p7);
			p3.AddRange(p8);
		}
		for (int num = p2.Count - 1; num >= 0; num--)
		{
			int innerForceArcaneSkillPreSkill = ConfigDataLoader.Instance.GetInnerForceArcaneSkillPreSkill(p2.get_Item(num));
			if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(innerForceArcaneSkillPreSkill) && p2.Contains(innerForceArcaneSkillPreSkill))
			{
				p2.Remove(innerForceArcaneSkillPreSkill);
			}
		}
		for (int num2 = p3.Count - 1; num2 >= 0; num2--)
		{
			int innerForceArcaneSkillPreSkill2 = ConfigDataLoader.Instance.GetInnerForceArcaneSkillPreSkill(p3.get_Item(num2));
			if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(innerForceArcaneSkillPreSkill2) && p3.Contains(innerForceArcaneSkillPreSkill2))
			{
				p3.Remove(innerForceArcaneSkillPreSkill2);
			}
		}
	}

	public static bool CheckSkillConflict(StaticActor p1, int p2, bool p3, out int p4)
	{
		p4 = 0;
		if (p1 == null)
		{
			return false;
		}
		StaticActorSourceFromType staticActorSourceFromType = p1._0024qMD();
		if (staticActorSourceFromType != StaticActorSourceFromType.BotGameAid && staticActorSourceFromType != StaticActorSourceFromType.FriendAid && GameStaticVar.gamePlayer._0024DtD(EquipSeparatorType, p1._0024IJC()))
		{
			m_tempSkillIdList.Clear();
			m_tempSkillIdList.AddRange(p1._0024giC());
			m_tempSkillIdList.AddRange(p1._0024JiC());
			return GameStaticVar.gamePlayer._0024tWd(EquipSeparatorType, p1._0024IJC(), p2, m_tempSkillIdList, out p4);
		}
		return p1._0024oiC(p3, p2, out p4);
	}

	public static bool CanSelectSkill(StaticActor p1, int p2, bool p3, bool p4, out int p5)
	{
		p5 = 0;
		if (p1 == null)
		{
			return true;
		}
		if (GameStaticVar.gamePlayer._0024DtD(EquipSeparatorType, p1._0024IJC()))
		{
			return GameStaticVar.gamePlayer._0024SWd(EquipSeparatorType, p1, p2, p3, p4, out p5);
		}
		if (p4)
		{
			return p1._0024Ond(p3, p2, out p5);
		}
		return true;
	}

	private static StaticActor GetEquipSeparatorActor(int p1, bool p2 = false)
	{
		if (!Singleton<EquipSeparatorDataManager>.HasInstance)
		{
			IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
			if (gamePlayer != null)
			{
				return gamePlayer._0024snD(p1) as StaticActor;
			}
			return null;
		}
		return Singleton<EquipSeparatorDataManager>.Instance.GetActor(p1, p2);
	}

	private static void RegisterUIEvent()
	{
		if (!m_haveRegister)
		{
			m_haveRegister = true;
			m_clientEnterLogics = new List<UTuple<string, EquipSeparatorType, ENEnterESClientLogicType>>();
			Singleton<EventManager>.Instance._0024Wob<string>(EventID.UITask_OnPause, OnUITaskPauseStop);
			Singleton<EventManager>.Instance._0024Wob<string>(EventID.UITask_OnStop, OnUITaskPauseStop);
			Singleton<EventManager>.Instance._0024Wob<string>(EventID.UITask_OnPreStart, OnUITaskPreOpen);
			Singleton<EventManager>.Instance._0024Wob<string>(EventID.UITask_OnPreResume, OnUITaskPreOpen);
		}
	}

	private static void OnUITaskPauseStop(string p1)
	{
		RemoveEquipSeparatorLogic(p1, ENEnterESClientLogicType.UI);
	}

	private static void OnUITaskPreOpen(string p1)
	{
		if (Singleton<EquipSeparatorDataManager>.HasInstance)
		{
			switch (p1)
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

	private static void RemoveEquipSeparatorLogic(string p1, ENEnterESClientLogicType p2)
	{
		if (m_clientEnterLogics == null)
		{
			return;
		}
		for (int num = m_clientEnterLogics.Count - 1; num >= 0; num--)
		{
			UTuple<string, EquipSeparatorType, ENEnterESClientLogicType> uTuple = m_clientEnterLogics.get_Item(num);
			if (uTuple.Item1 == p1 && uTuple.Item3 == p2)
			{
				Debug.Log($"equipseparatorwrapper-RemoveLogic:{uTuple.Item1},{uTuple.Item2},{uTuple.Item3}");
				m_clientEnterLogics.RemoveAt(num);
			}
		}
	}

	private static void AddClientEnterLogic(string p1, EquipSeparatorType p2, ENEnterESClientLogicType p3)
	{
		RemoveEquipSeparatorLogic(p1, p3);
		m_clientEnterLogics.Add(new UTuple<string, EquipSeparatorType, ENEnterESClientLogicType>(p1, p2, p3));
		m_clientLogicListDirty = true;
	}

	public static ConfigDataEquipSeparatorTypeInfo GetEquipSeparatorTypeInfoByActivity(OperationalActivityType p1, int p2)
	{
		if (p2 == 0)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(p1);
			if (iLBOperationalActivityBase != null)
			{
				p2 = iLBOperationalActivityBase._0024eke();
			}
		}
		foreach (ConfigDataEquipSeparatorTypeInfo value in ConfigDataLoader.Instance.GetAllConfigDataEquipSeparatorTypeInfo().Values)
		{
			if (value.ActivityIds.Contains(p2))
			{
				return value;
			}
		}
		return null;
	}

	public static bool IsKongfu(OperationalActivityType p1, int p2 = 0)
	{
		ConfigDataEquipSeparatorTypeInfo equipSeparatorTypeInfoByActivity = GetEquipSeparatorTypeInfoByActivity(p1, p2);
		if (equipSeparatorTypeInfoByActivity != null)
		{
			return equipSeparatorTypeInfoByActivity.CharKongFu > 0;
		}
		return false;
	}

	public static bool IsKongfu(EquipSeparatorType p1)
	{
		ConfigDataEquipSeparatorTypeInfo configDataEquipSeparatorTypeInfo = ConfigDataLoader.Instance.GetConfigDataEquipSeparatorTypeInfo((int)p1);
		if (configDataEquipSeparatorTypeInfo != null)
		{
			return configDataEquipSeparatorTypeInfo.CharKongFu > 0;
		}
		return false;
	}

	public static bool IsSpecialChar(StaticActor p1)
	{
		ConfigDataEquipSeparatorTypeInfo configDataEquipSeparatorTypeInfo = ConfigDataLoader.Instance.GetConfigDataEquipSeparatorTypeInfo((int)EquipSeparatorType);
		if (configDataEquipSeparatorTypeInfo != null && configDataEquipSeparatorTypeInfo.CustomizedFunType == GameFunctionType.GameFunctionType_GDTribulation)
		{
			ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetAllConfigDataGDTribulationEntryInfo().Values.First((ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo2) => configDataGDTribulationEntryInfo2.ESType == EquipSeparatorType);
			if (configDataGDTribulationEntryInfo == null)
			{
				return false;
			}
			return GDTribulationMainUtil.IsSPCharacter(configDataGDTribulationEntryInfo.ID, p1);
		}
		return false;
	}
}
