using System;
using System.Collections.Generic;
using System.Text;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;

namespace GameLogic.GameModules.MessageModule;

public class EquipManager : IDisposable
{
	private static readonly string EQUIP_DISCARD_FLAG = "EQUIP_DISCARD_FLAG";

	private static readonly int VIRTUAL_EQUIP_PROTO_ID = 900000;

	private Dictionary<long, int> _dictEquipOwnerRecord = new Dictionary<long, int>();

	private Dictionary<long, ProtoData_Item> _dictVirtualEquipPool = new Dictionary<long, ProtoData_Item>();

	private Dictionary<long, long> _dictDiscardPool;

	private int _virtualEquipIndex;

	public void Dispose()
	{
		_dictEquipOwnerRecord.Clear();
		_dictVirtualEquipPool.Clear();
	}

	public void UpgradeEquip(long equipId, List<VecLongInt> listCostItem, Action<ProtoData_UseItem[], ProtoData_Item[]> success, Action fail)
	{
		if (listCostItem == null)
		{
			return;
		}
		List<VecLongInt> list = new List<VecLongInt>();
		for (int i = 0; i < listCostItem.Count; i++)
		{
			if (listCostItem.get_Item(i).y > 0)
			{
				list.Add(listCostItem.get_Item(i));
			}
		}
		Action<ProtoData_UseItem[], ProtoData_Item[]> actionSuccess = success;
		Action actionFail = fail;
		string url = Proto_Equip__newUpgrade.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Equip__newUpgrade proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				PackageSystem packageSubSystem = Singleton<PlayerManager>.Get().Master.PackageSubSystem;
				if (packageSubSystem != null)
				{
					CleanUpDiscardCache(proto.DATA.useItemList);
					packageSubSystem.UpdateData_upgradeLevel(equipId, proto.DATA.changeAttr.level, proto.DATA.changeAttr.curexp);
					packageSubSystem.UpdateData_suitAttribute(equipId, proto.DATA.changeAttr.entrys);
					packageSubSystem.UpdateData_numDecrease(proto.DATA._useItemList);
					packageSubSystem.UpdateData_numIncrease(proto.DATA.restExpItems);
					ProtoData_Item item = packageSubSystem.GetItem(equipId);
					if (item != null && item.CsvData() != null)
					{
						Singleton<SignalManager>.Get().Find<Signal_Equip__UseLevelUpgrade>()?.Invoke(item.CsvData().itemType);
						int charaId = 0;
						Character equipOwner = Singleton<EquipManager>.Get().GetEquipOwner(equipId);
						if (equipOwner != null && equipOwner.Data != null)
						{
							charaId = equipOwner.Data.ID;
						}
						SSReport.CoreUpgrade(equipId, item.cItemId, charaId, proto.DATA.changeAttr.level, proto.DATA._useItemList);
					}
				}
				actionSuccess?.Invoke(proto.DATA.useItemList, proto.DATA.restExpItems);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
				actionFail?.Invoke();
			}
		}, equipId, list);
	}

	public void OverstepEquip(long equipId, Action success, Action fail)
	{
		string url = Proto_Equip__levelBreak.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Equip__levelBreak proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				CleanUpDiscardCache(proto.DATA.useItemList);
				PackageSystem packageSubSystem = Singleton<PlayerManager>.Get().Master.PackageSubSystem;
				ProtoData_Item protoData_Item = packageSubSystem.UpdateData_overstep(equipId, proto.DATA.changeAttr.level_break);
				packageSubSystem.UpdateData_numDecrease(proto.DATA._useItemList);
				success?.Invoke();
				if (protoData_Item != null)
				{
					int equipLvEdge = DataMisc.GetEquipLvEdge(protoData_Item.cItemId, protoData_Item.level_break - 1);
					int equipLvEdge2 = DataMisc.GetEquipLvEdge(protoData_Item.cItemId, protoData_Item.level_break);
					SSReport.CoreLevelBreak(protoData_Item, equipLvEdge, equipLvEdge2, proto.DATA._useItemList);
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
				fail?.Invoke();
			}
		}, equipId);
	}

	public void AwakeEquip(long equipId, List<VecLongInt> listCostItem, Action success, Action fail)
	{
		if (listCostItem == null)
		{
			return;
		}
		List<VecLongInt> list = new List<VecLongInt>();
		for (int i = 0; i < listCostItem.Count; i++)
		{
			if (listCostItem.get_Item(i).y > 0)
			{
				list.Add(listCostItem.get_Item(i));
			}
		}
		Action actionSuccess = success;
		Action actionFail = fail;
		string url = Proto_Equip__newAwake.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Equip__newAwake proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				CleanUpDiscardCache(proto.DATA.useItemList);
				PackageSystem packageSubSystem = Singleton<PlayerManager>.Get().Master.PackageSubSystem;
				ProtoData_Item protoData_Item = packageSubSystem.UpdateData_awake(equipId, proto.DATA.changeAttr.awake);
				packageSubSystem.UpdateData_numDecrease(proto.DATA._useItemList);
				actionSuccess?.Invoke();
				if (protoData_Item != null)
				{
					int charaId = 0;
					Character equipOwner = Singleton<EquipManager>.Get().GetEquipOwner(equipId);
					if (equipOwner != null && equipOwner.Data != null)
					{
						charaId = equipOwner.Data.ID;
					}
					SSReport.CoreAwake(equipId, protoData_Item.cItemId, charaId, proto.DATA.changeAttr.awake, proto.DATA._useItemList);
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
				actionFail?.Invoke();
			}
		}, equipId, list);
	}

	public void MergeSuit(long wearId, long selectId, Action<ProtoData_Equip__SuitReroll> success, Action<ProtoData_Equip__SuitReroll> fail)
	{
		string url = Proto_Equip__SuitReroll.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Equip__SuitReroll proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				PackageSystem packageSubSystem = Singleton<PlayerManager>.Get().Master.PackageSubSystem;
				packageSubSystem.UpdateData_numDecrease(proto.DATA._useItemList);
				packageSubSystem.UpdateData_suitAttribute(proto.DATA.changeAttr);
				success?.Invoke(proto.DATA);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
				fail?.Invoke(proto.DATA);
			}
		}, wearId, selectId);
	}

	public void RerollConfirm(long equipId, Action success, Action fail)
	{
		string url = Proto_Equip__SuitRerollConfirm.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Equip__SuitRerollConfirm proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_suitAttribute(proto.DATA.changeAttr);
				success?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
				fail?.Invoke();
			}
		}, equipId);
	}

	public void AddSuitEcho(long equipId, Action<ProtoData_Equip__EchoAddResult> success, Action fail)
	{
		string url = Proto_Equip__EchoAdd.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Equip__EchoAdd proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				CleanUpDiscardCache(proto.DATA.useItemList);
				PackageSystem packageSubSystem = Singleton<PlayerManager>.Get().Master.PackageSubSystem;
				packageSubSystem.UpdateData_numDecrease(proto.DATA.useItemList);
				packageSubSystem.UpdateData_suitAttribute(entrys: packageSubSystem.GetItem(equipId)?.entrys, in_id: equipId, entrys_echo: proto.DATA.entrys_echo, echo: proto.DATA.echo);
				success?.Invoke(proto.DATA);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
				fail?.Invoke();
			}
		}, equipId);
	}

	public void RerollSuitEcho(long equipId, int[] lockEchoIndex, Action<ProtoData_Equip__EchoRerollResult> success, Action fail)
	{
		string url = Proto_Equip__EchoReroll.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Equip__EchoReroll proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				CleanUpDiscardCache(proto.DATA.useItemList);
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numDecrease(proto.DATA.useItemList);
				success?.Invoke(proto.DATA);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
				fail?.Invoke();
			}
		}, equipId, lockEchoIndex);
	}

	public void SaveSuitEchoReroll(long equipId, Action<ProtoData_Equip__EchoRerollSaveResult> success, Action fail)
	{
		string url = Proto_Equip__EchoRerollSave.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Equip__EchoRerollSave proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				PackageSystem packageSubSystem = Singleton<PlayerManager>.Get().Master.PackageSubSystem;
				ProtoData_Item item = packageSubSystem.GetItem(equipId);
				packageSubSystem.UpdateData_suitAttribute(entrys: item?.entrys, echo: item?.echo, in_id: equipId, entrys_echo: proto.DATA.entrys_echo);
				success?.Invoke(proto.DATA);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
				fail?.Invoke();
			}
		}, equipId);
	}

	public void DecomposeSuit(List<VecLongInt> listSuit, Action<ProtoData_UseItem[], ProtoData_Item[]> success, Action fail)
	{
		string url = Proto_Equip__SuitDecompose.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Equip__SuitDecompose proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				CleanUpDiscardCache(proto.DATA.useItemList);
				PackageSystem packageSubSystem = Singleton<PlayerManager>.Get().Master.PackageSubSystem;
				packageSubSystem.UpdateData_numDecrease(proto.DATA._useItemList);
				packageSubSystem.UpdateData_numIncrease(proto.DATA._addItemList);
				success?.Invoke(proto.DATA._useItemList, proto.DATA._addItemList);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
				fail?.Invoke();
			}
		}, listSuit);
	}

	public void WearEquip(int buddyId, long equipId, Action success, Action fail)
	{
		WearEquip(buddyId, new List<long> { equipId }, success, fail);
	}

	public void WearEquip(int buddyId, List<long> listEquipId, Action success, Action fail)
	{
		string url = Proto_Equip__newWear.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Equip__newWear proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				Buddy buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(buddyId);
				if (buddy != null)
				{
					SwitchEquipOwner(listEquipId);
					buddy.EquipWear.UpdateData_Wear(listEquipId);
					success?.Invoke();
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
				fail?.Invoke();
			}
		}, buddyId, listEquipId);
	}

	public void UnwearEquip(int buddyId, long equipId, Action success, Action fail)
	{
		UnwearEquip(buddyId, new List<long> { equipId }, success, fail);
	}

	public void UnwearEquip(int buddyId, List<long> listEquipId, Action success, Action fail)
	{
		string url = Proto_Equip__newUnWear.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Equip__newUnWear proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				Buddy buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(buddyId);
				if (buddy != null)
				{
					buddy.EquipWear.UpdateData_Unwear(listEquipId);
					success?.Invoke();
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
				fail?.Invoke();
			}
		}, buddyId, listEquipId);
	}

	public void LockEquip(long equipId, Action success, Action fail)
	{
		if (GetDiscardFlag(equipId))
		{
			CommonUI.ShowFloatText(Localization.Get("UI_DiscardTip"));
			return;
		}
		Action actionSuccess = success;
		Action actionFail = fail;
		string url = Proto_Package__lock.GetUrl(equipId);
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Package__lock proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateItem_lock(equipId, 1);
				actionSuccess?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
				actionFail?.Invoke();
			}
		});
	}

	public void UnlockEquip(long equipId, Action success, Action fail)
	{
		string url = Proto_Package__unlock.GetUrl(equipId);
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Package__unlock proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateItem_lock(equipId, 0);
				success?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
				fail?.Invoke();
			}
		});
	}

	public void LockOrUnlockEquips(int locked, List<long> equipIdList, Action success, Action fail)
	{
		string url = Proto_Package__unlockSome.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Package__unlockSome proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				for (int i = 0; i < equipIdList.Count; i++)
				{
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateItem_lock(equipIdList.get_Item(i), locked);
				}
				success?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
				fail?.Invoke();
			}
		}, locked, equipIdList);
	}

	public CharacterAttribute GetWeaponAttribute(long itemId, int addLevel = 0)
	{
		CharacterAttribute characterAttribute = new CharacterAttribute();
		characterAttribute.Reset();
		ProtoData_Item protoData_Item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(itemId);
		if (protoData_Item == null)
		{
			protoData_Item = GetVirtualEquip(itemId);
		}
		if (protoData_Item != null)
		{
			characterAttribute = GetWeaponAttribute(protoData_Item.cItemId, protoData_Item.level + addLevel);
			CharacterAttribute weaponBreakAttribute = GetWeaponBreakAttribute(protoData_Item.cItemId, protoData_Item.level_break);
			characterAttribute.Sum(weaponBreakAttribute);
		}
		return characterAttribute;
	}

	public CharacterAttribute GetWeaponAttribute(int cItemId, int level)
	{
		CharacterAttribute characterAttribute = new CharacterAttribute();
		characterAttribute.Reset();
		GameData_EquipLevel equipLevelData = DataMisc.GetEquipLevelData(cItemId, level);
		if (equipLevelData != null)
		{
			characterAttribute.Refresh(equipLevelData);
		}
		return characterAttribute;
	}

	public CharacterAttribute GetWeaponBreakAttribute(int cItemId, int levelBreak)
	{
		CharacterAttribute characterAttribute = new CharacterAttribute();
		characterAttribute.Reset();
		GameData_EquipLevelBreak equipLevelLimit = DataMisc.GetEquipLevelLimit(cItemId, levelBreak);
		if (equipLevelLimit != null)
		{
			characterAttribute.Refresh(equipLevelLimit);
		}
		return characterAttribute;
	}

	public CharacterAttribute GetCoreAttribute(long itemId, int addAwake = 0)
	{
		CharacterAttribute characterAttribute = new CharacterAttribute();
		characterAttribute.Reset();
		ProtoData_Item protoData_Item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(itemId);
		if (protoData_Item == null)
		{
			protoData_Item = GetVirtualEquip(itemId);
		}
		if (protoData_Item != null)
		{
			characterAttribute = GetCoreAttribute(protoData_Item.cItemId, protoData_Item.awake + addAwake, protoData_Item.level, protoData_Item.level_break);
		}
		return characterAttribute;
	}

	public CharacterAttribute GetCoreAttribute(int cItemId, int awake, int level, int levelBreak)
	{
		CharacterAttribute characterAttribute = new CharacterAttribute();
		characterAttribute.Reset();
		GameData_EquipAwake equipAwakeData = DataMisc.GetEquipAwakeData(cItemId, awake);
		GameData_EquipLevel equipLevelData = DataMisc.GetEquipLevelData(cItemId, level);
		GameData_EquipLevelBreak equipLevelLimit = DataMisc.GetEquipLevelLimit(cItemId, levelBreak);
		if (equipAwakeData != null)
		{
			characterAttribute.Refresh(equipAwakeData);
		}
		if (equipLevelData != null)
		{
			CharacterAttribute characterAttribute2 = new CharacterAttribute();
			characterAttribute2.Reset();
			characterAttribute2.Refresh(equipLevelData);
			characterAttribute.Sum(characterAttribute2);
		}
		if (equipLevelLimit != null)
		{
			CharacterAttribute characterAttribute3 = new CharacterAttribute();
			characterAttribute3.Reset();
			characterAttribute3.Refresh(equipLevelLimit);
			characterAttribute.Sum(characterAttribute3);
		}
		return characterAttribute;
	}

	public GameData_EquipAwake GetCoreAwakeData(long itemId, int addAwake = 0)
	{
		ProtoData_Item protoData_Item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(itemId);
		if (protoData_Item == null)
		{
			protoData_Item = GetVirtualEquip(itemId);
		}
		if (protoData_Item != null)
		{
			return DataMisc.GetEquipAwakeData(protoData_Item.cItemId, protoData_Item.awake + addAwake);
		}
		return null;
	}

	public List<VecInt2> GetSuitAllAttribute(ProtoData_Item protoData)
	{
		List<VecInt2> list = new List<VecInt2>();
		if (protoData == null)
		{
			return list;
		}
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(protoData.cItemId);
		if (data == null)
		{
			return list;
		}
		VecInt2 suitMainAttribute = GetSuitMainAttribute(protoData.attr, protoData.level, data.rare);
		if (suitMainAttribute.x >= 0 && suitMainAttribute.x < 60)
		{
			list.Add(suitMainAttribute);
		}
		List<VecInt2> suitExtraAttribute = GetSuitExtraAttribute(protoData.entrys, data.rare, protoData.level, 0);
		if (suitExtraAttribute.Count > 0)
		{
			for (int i = 0; i < suitExtraAttribute.Count; i++)
			{
				if (suitExtraAttribute.get_Item(i).y > 0 && suitExtraAttribute.get_Item(i).x >= 0 && suitExtraAttribute.get_Item(i).x < 60)
				{
					list.Add(suitExtraAttribute.get_Item(i));
				}
			}
		}
		return list;
	}

	public VecInt2 GetSuitMainAttribute(int entryId, int level, int rare)
	{
		VecInt2 zero = VecInt2.zero;
		GameData_EquipSuitMain suitMainEntry = DataMisc.GetSuitMainEntry(entryId, level);
		if (suitMainEntry == null)
		{
			return zero;
		}
		zero.x = suitMainEntry.attrType;
		if (rare <= suitMainEntry.MergedRareCount && rare > 0)
		{
			zero.y = suitMainEntry.GetRareValue(rare - 1);
		}
		return zero;
	}

	public List<VecInt2> GetSuitExtraAttribute(ProtoData_SuitEntry[] entry)
	{
		return GetSuitExtraAttribute(entry, 0, 1, 0);
	}

	public List<VecInt2> GetSuitEchoAttribute(ProtoData_SuitEntry[] entry)
	{
		return GetSuitEchoAttribute(entry, 0, 1, 0);
	}

	public List<VecInt2> GetSuitEchoAttribute(ProtoData_SuitEntry[] entry, int rare, int level, int addLevel)
	{
		return GetSuitExtraAttribute(entry, rare, level, addLevel);
	}

	public List<VecInt2> GetSuitExtraAttribute(ProtoData_SuitEntry[] entry, int rare, int level, int addLevel)
	{
		List<VecInt2> list = new List<VecInt2>();
		if (entry == null)
		{
			return list;
		}
		for (int i = 0; i < entry.Length; i++)
		{
			if (entry[i] != null)
			{
				GameData_EquipEntry equipSuitEntryData = DataMisc.GetEquipSuitEntryData(entry[i].id);
				if (equipSuitEntryData != null)
				{
					list.Add(new VecInt2(equipSuitEntryData.attrType, entry[i].value));
				}
			}
		}
		string[] array = GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_SUIT_ENTRY_NUM_LIMIT).Split('|');
		int num = 0;
		if (rare > 0 && rare <= array.Length)
		{
			num = Convert.ToInt32(array[rare - 1]);
		}
		string[] array2 = GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_SUIT_ENTRY_UP_LEVEL).Split('|');
		int num2 = 0;
		int num3 = 0;
		for (int j = 0; j < array2.Length; j++)
		{
			int num4 = Convert.ToInt32(array2[j]);
			if (level < num4)
			{
				num2 = j + 1;
				break;
			}
		}
		for (int k = 0; k < array2.Length; k++)
		{
			int num5 = Convert.ToInt32(array2[k]);
			if (level + addLevel < num5)
			{
				num3 = k + 1;
				break;
			}
		}
		int num6 = num3 - num2;
		if (list.Count < num)
		{
			for (int l = list.Count; l < num; l++)
			{
				if (num6 > 0)
				{
					list.Add(VecInt2.minusOne);
					num6--;
				}
				else
				{
					list.Add(VecInt2.zero);
				}
			}
		}
		return list;
	}

	public bool CheckSuitEmptyEntry(ProtoData_SuitEntry[] entry, int rare)
	{
		bool result = false;
		if (entry != null)
		{
			string[] array = GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_SUIT_ENTRY_NUM_LIMIT).Split('|');
			int num = 0;
			if (rare > 0 && rare <= array.Length)
			{
				num = Convert.ToInt32(array[rare - 1]);
			}
			if (entry.Length < num)
			{
				result = true;
			}
		}
		return result;
	}

	public CharacterAttribute GetSuitGroupEffect(int groupId, int suitCount)
	{
		CharacterAttribute characterAttribute = new CharacterAttribute();
		characterAttribute.Reset();
		GameData_EquipSuitGroup equipSuitGroupData = DataMisc.GetEquipSuitGroupData(groupId);
		if (equipSuitGroupData != null)
		{
			for (int i = 0; i < equipSuitGroupData.trait.Length; i++)
			{
				if (i < suitCount / 2 && GLMisc.TryParseAttributeValue(equipSuitGroupData.trait[i], out var attrs))
				{
					for (int j = 0; j < attrs.Count; j++)
					{
						characterAttribute.Sum(attrs.get_Item(j).x, attrs.get_Item(j).y);
					}
				}
			}
		}
		return characterAttribute;
	}

	public List<Skill> GetEquipSkill(string skillIdStr, int awake)
	{
		List<Skill> list = new List<Skill>();
		if (!skillIdStr.IsNullOrEmpty())
		{
			List<int> list2 = skillIdStr.ParseIntFromStr_cache();
			for (int i = 0; i < list2.Count; i++)
			{
				GameData_Skill data = Singleton<DataHub>.Get().GetData<GameData_Skill>(list2.get_Item(i));
				if (data != null)
				{
					Skill skill = new Skill(data);
					skill.BindEquipAwakeLevel = awake;
					list.Add(skill);
				}
			}
		}
		return list;
	}

	public List<Skill> GetSuitGroupSkill(int groupId, int suitCount)
	{
		List<Skill> list = new List<Skill>();
		GameData_EquipSuitGroup equipSuitGroupData = DataMisc.GetEquipSuitGroupData(groupId);
		if (equipSuitGroupData != null)
		{
			for (int i = 0; i < equipSuitGroupData.skillId.Length; i++)
			{
				if (i >= GlobalConfig.SuitEffectStage.Count || suitCount < GlobalConfig.SuitEffectStage.get_Item(i) || equipSuitGroupData.skillId[i].IsNullOrEmpty())
				{
					continue;
				}
				List<int> list2 = equipSuitGroupData.skillId[i].ParseIntFromStr_cache();
				for (int j = 0; j < list2.Count; j++)
				{
					GameData_Skill data = Singleton<DataHub>.Get().GetData<GameData_Skill>(list2.get_Item(j));
					if (data != null)
					{
						Skill skill = new Skill(data);
						if (skill != null)
						{
							list.Add(skill);
						}
					}
				}
			}
		}
		return list;
	}

	public EnumEquipProcess GetEquipLevelProcess(long itemId, out GameData_EquipLevel levelData, out GameData_EquipLevelBreak breakData)
	{
		EnumEquipProcess result = EnumEquipProcess.Null;
		levelData = null;
		breakData = null;
		ProtoData_Item protoData_Item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(itemId);
		if (protoData_Item == null)
		{
			protoData_Item = GetVirtualEquip(itemId);
		}
		if (protoData_Item != null)
		{
			levelData = DataMisc.GetEquipLevelData(protoData_Item.cItemId, protoData_Item.level);
			breakData = DataMisc.GetEquipLevelLimit(protoData_Item.cItemId, protoData_Item.level_break);
			if (levelData != null && breakData != null)
			{
				result = ((protoData_Item.level < breakData.levelLimit) ? EnumEquipProcess.Spare : ((DataMisc.GetEquipLevelLimit(protoData_Item.cItemId, protoData_Item.level_break + 1) == null) ? EnumEquipProcess.Peak : EnumEquipProcess.Limit));
			}
		}
		return result;
	}

	public EnumEquipProcess GetEquipAwakeProcess(long itemId, out GameData_EquipAwake awakeData)
	{
		EnumEquipProcess result = EnumEquipProcess.Null;
		awakeData = null;
		ProtoData_Item protoData_Item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(itemId);
		if (protoData_Item == null)
		{
			protoData_Item = GetVirtualEquip(itemId);
		}
		if (protoData_Item != null)
		{
			awakeData = DataMisc.GetEquipAwakeData(protoData_Item.cItemId, protoData_Item.awake);
			if (awakeData != null)
			{
				result = ((DataMisc.GetEquipAwakeData(protoData_Item.cItemId, protoData_Item.awake + 1) != null) ? EnumEquipProcess.Spare : EnumEquipProcess.Peak);
			}
		}
		return result;
	}

	public GameData_EquipLevel GetEquipNextLevelData(long itemId)
	{
		ProtoData_Item protoData_Item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(itemId);
		if (protoData_Item == null)
		{
			protoData_Item = GetVirtualEquip(itemId);
		}
		if (protoData_Item != null)
		{
			return DataMisc.GetEquipLevelData(protoData_Item.cItemId, protoData_Item.level + 1);
		}
		return null;
	}

	public GameData_EquipAwake GetEquipNextAwakeData(long itemId)
	{
		ProtoData_Item protoData_Item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(itemId);
		if (protoData_Item == null)
		{
			protoData_Item = GetVirtualEquip(itemId);
		}
		if (protoData_Item != null)
		{
			return DataMisc.GetEquipAwakeData(protoData_Item.cItemId, protoData_Item.awake + 1);
		}
		return null;
	}

	public Character GetEquipOwner(long itemId)
	{
		Character result = null;
		if (_dictEquipOwnerRecord.ContainsKey(itemId))
		{
			Buddy buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(_dictEquipOwnerRecord.get_Item(itemId));
			if (buddy == null)
			{
				buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetVirtualBuddy(_dictEquipOwnerRecord.get_Item(itemId));
			}
			if (buddy != null && buddy.BindChar != null)
			{
				result = buddy.BindChar;
			}
		}
		return result;
	}

	public void UpdateOwnerRecord(List<long> listEquipId, int buddyId)
	{
		for (int i = 0; i < listEquipId.Count; i++)
		{
			UpdateOwnerRecord(listEquipId.get_Item(i), buddyId);
		}
	}

	public void UpdateOwnerRecord(long equipId, int buddyId)
	{
		if (equipId != 0L)
		{
			if (_dictEquipOwnerRecord.ContainsKey(equipId))
			{
				_dictEquipOwnerRecord.set_Item(equipId, buddyId);
			}
			else
			{
				_dictEquipOwnerRecord.Add(equipId, buddyId);
			}
		}
	}

	public ProtoData_Item CreateVirtualEquip(int citemId, int level, int levelBreak, int awake)
	{
		ProtoData_Item protoData_Item = new ProtoData_Item(citemId, 1);
		protoData_Item.level = level;
		protoData_Item.level_break = levelBreak;
		protoData_Item.awake = awake;
		protoData_Item.itemId = VIRTUAL_EQUIP_PROTO_ID + _virtualEquipIndex;
		_virtualEquipIndex++;
		if (_dictVirtualEquipPool.ContainsKey(protoData_Item.itemId))
		{
			_dictVirtualEquipPool.set_Item(protoData_Item.itemId, protoData_Item);
		}
		else
		{
			_dictVirtualEquipPool.Add(protoData_Item.itemId, protoData_Item);
		}
		return protoData_Item;
	}

	public ProtoData_Item CreateVirtualSuit(int citemId, int level, int mainEntryId, List<VecInt2> listExtraEntry)
	{
		ProtoData_Item protoData_Item = new ProtoData_Item(citemId, 1);
		protoData_Item.level = level;
		protoData_Item.attr = mainEntryId;
		if (listExtraEntry != null)
		{
			protoData_Item.entrys = new ProtoData_SuitEntry[listExtraEntry.Count];
			for (int i = 0; i < listExtraEntry.Count; i++)
			{
				protoData_Item.entrys[i] = new ProtoData_SuitEntry(listExtraEntry.get_Item(i).x, listExtraEntry.get_Item(i).y);
			}
		}
		protoData_Item.itemId = VIRTUAL_EQUIP_PROTO_ID + _virtualEquipIndex;
		_virtualEquipIndex++;
		if (_dictVirtualEquipPool.ContainsKey(protoData_Item.itemId))
		{
			_dictVirtualEquipPool.set_Item(protoData_Item.itemId, protoData_Item);
		}
		else
		{
			_dictVirtualEquipPool.Add(protoData_Item.itemId, protoData_Item);
		}
		return protoData_Item;
	}

	public ProtoData_Item GetVirtualEquip(long itemId)
	{
		ProtoData_Item result = null;
		if (_dictVirtualEquipPool.ContainsKey(itemId))
		{
			result = _dictVirtualEquipPool.get_Item(itemId);
		}
		return result;
	}

	public void SetDiscardFlag(long itemId, bool discard, Action finish)
	{
		ProtoData_Item item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(itemId);
		if (item != null)
		{
			if (discard && item.locked == 1)
			{
				CommonUI.ShowFloatText(Localization.Get("UI_LockTip"));
			}
			else
			{
				SetDiscardCache(itemId, discard, finish);
			}
		}
	}

	private void SetDiscardCache(long itemId, bool discard, Action finish)
	{
		if (itemId == 0L)
		{
			return;
		}
		InitDiscardPool();
		if (discard)
		{
			if (!_dictDiscardPool.ContainsKey(itemId))
			{
				_dictDiscardPool.Add(itemId, itemId);
			}
		}
		else if (_dictDiscardPool.ContainsKey(itemId))
		{
			_dictDiscardPool.Remove(itemId);
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (long key in _dictDiscardPool.Keys)
		{
			stringBuilder.Append(key);
			stringBuilder.Append('|');
		}
		string url = Proto_Discard_SetFlag.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Discard_SetFlag proto, string errorOrText) =>
		{
			if (proto == null || proto.RESULT != 1)
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, EQUIP_DISCARD_FLAG, stringBuilder.ToString());
		finish?.Invoke();
	}

	private void CleanUpDiscardCache(ProtoData_UseItem[] useItems)
	{
		if (useItems == null)
		{
			return;
		}
		InitDiscardPool();
		foreach (ProtoData_UseItem protoData_UseItem in useItems)
		{
			if (protoData_UseItem != null && _dictDiscardPool.ContainsKey(protoData_UseItem.itemId))
			{
				_dictDiscardPool.Remove(protoData_UseItem.itemId);
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (long key in _dictDiscardPool.Keys)
		{
			stringBuilder.Append(key);
			stringBuilder.Append('|');
		}
		GLMisc.SetPlayerPrefsValue(EQUIP_DISCARD_FLAG, stringBuilder.ToString());
	}

	public bool GetDiscardFlag(long itemId)
	{
		InitDiscardPool();
		bool result = false;
		if (_dictDiscardPool.ContainsKey(itemId))
		{
			result = true;
		}
		return result;
	}

	private void InitDiscardPool()
	{
		if (_dictDiscardPool != null)
		{
			return;
		}
		_dictDiscardPool = new Dictionary<long, long>();
		string text = DataMisc.Param_getStr(EQUIP_DISCARD_FLAG);
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string[] array = text.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				int.TryParse(array[i], out var result);
				if (result != 0 && !_dictDiscardPool.ContainsKey(result))
				{
					_dictDiscardPool.Add(result, result);
				}
			}
		}
	}

	private void SwitchEquipOwner(List<long> listEquipId)
	{
		for (int i = 0; i < listEquipId.Count; i++)
		{
			SwitchEquipOwner(listEquipId.get_Item(i));
		}
	}

	private void SwitchEquipOwner(long equipId)
	{
		if (_dictEquipOwnerRecord.ContainsKey(equipId))
		{
			int id = _dictEquipOwnerRecord.get_Item(equipId);
			Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(id)?.EquipWear.UpdateData_Unwear(equipId);
		}
	}
}
