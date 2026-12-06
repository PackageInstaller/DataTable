using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.Controller;

public class Ctrl_EquipAwake : UIController<EquipAwakeModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__EquipAwake_ClickItem>(CallBack_EquipAwakeSelectItem);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipAwake_ItemSorterClick>(CallBack_SorterClick);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__EquipAwake_ClickItem>(CallBack_EquipAwakeSelectItem);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipAwake_ItemSorterClick>(CallBack_SorterClick);
	}

	public void RP_GetEquipAwakeData()
	{
		ProtoData_Item currentEquip = Model.CurrentEquip;
		if (currentEquip != null)
		{
			CompWeaponData compWeaponData = new CompWeaponData(currentEquip);
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipAwake_UpdateBaseData>()?.Invoke(compWeaponData);
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipAwake_UpdateAwakeOri>()?.Invoke(currentEquip.awake);
			CharacterAttribute coreAttribute = Singleton<EquipManager>.Get().GetCoreAttribute(currentEquip.itemId);
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipAwake_UpdateAttrOri>()?.Invoke(coreAttribute);
			EnumEquipProcess equipAwakeProcess = Singleton<EquipManager>.Get().GetEquipAwakeProcess(currentEquip.itemId, out var _);
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipAwake_UpdateAwakeState>()?.Invoke(equipAwakeProcess);
			int num = 0;
			for (int i = 0; i < Model.SelectItemList.Count; i++)
			{
				num += Model.SelectItemList.get_Item(i).y;
			}
			if (num > 0)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_EquipAwake_UpdateAwakeAft>()?.Invoke(currentEquip.awake + num);
				DataMisc.GetEquipAwakeData(currentEquip.cItemId, currentEquip.awake + num);
				Singleton<SignalManager>.Get().Find<Signal_Flush_EquipAwake_UpdateSkill>()?.Invoke(compWeaponData);
				CharacterAttribute coreAttribute2 = Singleton<EquipManager>.Get().GetCoreAttribute(currentEquip.itemId, num);
				Singleton<SignalManager>.Get().Find<Signal_Flush_EquipAwake_UpdateAttrAft>()?.Invoke(coreAttribute, coreAttribute2);
			}
			else
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_EquipAwake_UpdateAwakeAft>()?.Invoke(currentEquip.awake);
				Singleton<SignalManager>.Get().Find<Signal_Flush_EquipAwake_UpdateAttrAft>()?.Invoke(coreAttribute, coreAttribute);
				Singleton<SignalManager>.Get().Find<Signal_Flush_EquipAwake_UpdateSkill>()?.Invoke(compWeaponData);
			}
		}
	}

	public void RP_RefreshCurrentAwakenAft()
	{
		ProtoData_Item currentEquip = Model.CurrentEquip;
		if (currentEquip != null)
		{
			CompWeaponData data = new CompWeaponData(currentEquip);
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipAwake_UpdateAwakeAft>()?.Invoke(currentEquip.awake);
			CharacterAttribute coreAttribute = Singleton<EquipManager>.Get().GetCoreAttribute(currentEquip.itemId);
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipAwake_UpdateAttrAft>()?.Invoke(coreAttribute, coreAttribute);
			DataMisc.GetEquipAwakeData(currentEquip.cItemId, currentEquip.awake);
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipAwake_UpdateSkill>()?.Invoke(data);
		}
	}

	public void RP_QuickSelect()
	{
		EquipAwakeModel bindModel = GetBindModel();
		if (bindModel.CurrentEquip != null)
		{
			int equipMaxAwake = DataMisc.GetEquipMaxAwake(bindModel.CurrentEquip.cItemId);
			if (bindModel.CurrentEquip.awake < equipMaxAwake)
			{
				int awakeSelectCount = GetAwakeSelectCount(bindModel.CurrentEquip.cItemId, bindModel.CurrentEquip.awake, equipMaxAwake);
				List<VecLongInt> quickSelectList = GetQuickSelectList(bindModel.ItemList, awakeSelectCount);
				bindModel.AddRange(quickSelectList);
				FlushData_RefreshAwakeData();
				Singleton<SignalManager>.Get().Find<Signal_Flush_EquipAwake_UpdateItemList>()?.Invoke();
			}
		}
	}

	public void RP_Awake()
	{
		EquipAwakeModel bindModel = GetBindModel();
		if (bindModel.CurrentEquip == null)
		{
			return;
		}
		if (bindModel.GetSelectItemCount() == 0)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Name_FloatText.MaterialEmpty,
				string.Empty
			});
		}
		else if (bindModel.IfSelectAwakenedItem())
		{
			CommonUI.ShowCommonTips(Localization.Get("UI_AwakeSelectAwakenedItem"), string.Empty, () =>
			{
				Definite_Awake();
			});
		}
		else
		{
			Definite_Awake();
		}
	}

	private void Definite_Awake()
	{
		int num = 0;
		for (int i = 0; i < Model.SelectItemList.Count; i++)
		{
			num += Model.SelectItemList.get_Item(i).y;
		}
		List<VectItemInt> awakeConsum = GetAwakeConsum(Model.CurrentEquip, num);
		bool flag = true;
		for (int j = 0; j < awakeConsum.Count; j++)
		{
			if (awakeConsum.get_Item(j).item.itemType == 2)
			{
				if (Singleton<PlayerManager>.Get().Master.Gold < awakeConsum.get_Item(j).count)
				{
					flag = false;
					break;
				}
				continue;
			}
			ProtoData_Item itemOfCsvId = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemOfCsvId(awakeConsum.get_Item(j).item.ID);
			if (itemOfCsvId == null || itemOfCsvId.itemNum < awakeConsum.get_Item(j).count)
			{
				flag = false;
				break;
			}
		}
		if (!flag)
		{
			CommonUI.ShowFloatText(GLMisc.StringText(Name_FloatText.GoldNotEnough));
			return;
		}
		Singleton<EquipManager>.Get().AwakeEquip(Model.CurrentEquip.itemId, Model.SelectItemList, () =>
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_EquipAwakeResult });
			if (Model.CurrentEquip != null)
			{
				CompWeaponData equipProtoDataItem = new CompWeaponData(Model.CurrentEquip);
				Singleton<SignalManager>.Get().Find<Signal_EquipAwakeResult_Refresh>()?.Invoke(equipProtoDataItem);
			}
			Model.FlushItemListAfterAwake();
			RP_GetEquipAwakeData();
			Singleton<SignalManager>.Get().Find<Signal_Flush_EquipAwake_UpdateItemList>()?.Invoke();
			Singleton<SignalManager>.Get().Find<Signal_EquipAwake_AwakeSuccess>()?.Invoke(Model.CurrentEquip.itemId);
			Singleton<RedManager>.Get().UpdateAllCharacterCoreAwaken();
			Singleton<SignalManager>.Get().Find<RedUpdate_Character_CoreAwakenRed>()?.Invoke();
		}, () =>
		{
			CommonUI.ShowFloatText(GLMisc.StringText(Name_FloatText.AwakeFail));
		});
	}

	public void RP_AwakenCore(long itemId, List<VecLongInt> itemList, Action successAction = null)
	{
		Singleton<EquipManager>.Get().AwakeEquip(itemId, itemList, () =>
		{
			Action action = () =>
			{
				MonoSingleton<UIMgr>.Get().ReleaseProhibit();
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_EquipAwakeResult });
				ProtoData_Item item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(itemId);
				CompWeaponData compWeaponData = new CompWeaponData(item);
				Singleton<SignalManager>.Get().Find<Signal_EquipAwakeResult_Refresh>()?.Invoke(compWeaponData);
				Singleton<SignalManager>.Get().Find<Signal_UIPop_CoreAwaken_AwakenSuccess>()?.Invoke(compWeaponData);
				Singleton<SignalManager>.Get().Find<Signal_Flush_PageEquip_UpdateCoreInfo>()?.Invoke(compWeaponData);
				Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_RefreshPower>()?.Invoke();
				Singleton<RedManager>.Get().UpdateAllCharacterCoreAwaken();
				Singleton<SignalManager>.Get().Find<RedUpdate_Character_CoreAwakenRed>()?.Invoke();
			};
			if (successAction != null)
			{
				successAction();
				GameTimer.CreateOnce("RP_AwakenCore", 1.5f, null, action);
			}
			else
			{
				action();
			}
		}, () =>
		{
			CommonUI.ShowFloatText(GLMisc.StringText(Name_FloatText.AwakeFail));
		});
	}

	private void CallBack_EquipAwakeSelectItem(int index, UIComponent_weaponAwake weapon)
	{
		EquipAwakeModel bindModel = GetBindModel();
		if (index >= bindModel.ItemList.Count)
		{
			return;
		}
		CompWeaponData compWeaponData = bindModel.ItemList.get_Item(index);
		if (!compWeaponData.Valid())
		{
			return;
		}
		if (compWeaponData.Proto.locked == 1)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Name_FloatText.LockTip,
				string.Empty
			});
			return;
		}
		if (compWeaponData.Wear != null)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Name_FloatText.WearTip,
				string.Empty
			});
			return;
		}
		if (compWeaponData.Item.overlap == 1 && bindModel.GetSelectItemCount(compWeaponData.Proto.itemId) > 0)
		{
			bindModel.ReduceItem(compWeaponData.Proto.itemId, 1);
		}
		else
		{
			bindModel.AddItem(compWeaponData.Proto.itemId, 1, compWeaponData.Item.itemType);
		}
		if (bindModel.GetSelectItemCount(compWeaponData.Proto.itemId) > 0)
		{
			weapon.RefreshSelect(select: true);
		}
		else
		{
			weapon.RefreshSelect(select: false);
		}
		FlushData_RefreshAwakeData();
	}

	private void CallBack_SorterClick(List<SortType> sort, SortOrder order)
	{
		GetBindModel().RefreshSorter(sort, order);
		Singleton<SignalManager>.Get().Find<Signal_Flush_EquipAwake_UpdateItemList>()?.Invoke();
	}

	private void FlushData_RefreshAwakeData()
	{
		EquipAwakeModel bindModel = GetBindModel();
		int num = 0;
		for (int i = 0; i < bindModel.SelectItemList.Count; i++)
		{
			num += bindModel.SelectItemList.get_Item(i).y;
		}
		ProtoData_Item currentEquip = bindModel.CurrentEquip;
		if (currentEquip != null)
		{
			CompWeaponData data = new CompWeaponData(currentEquip);
			if (num > 0)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_EquipAwake_UpdateAwakeAft>()?.Invoke(currentEquip.awake + num);
				DataMisc.GetEquipAwakeData(currentEquip.cItemId, currentEquip.awake + num);
				Singleton<SignalManager>.Get().Find<Signal_Flush_EquipAwake_UpdateSkill>()?.Invoke(data);
				CharacterAttribute coreAttribute = Singleton<EquipManager>.Get().GetCoreAttribute(currentEquip.itemId);
				CharacterAttribute coreAttribute2 = Singleton<EquipManager>.Get().GetCoreAttribute(currentEquip.itemId, num);
				Singleton<SignalManager>.Get().Find<Signal_Flush_EquipAwake_UpdateAttrAft>()?.Invoke(coreAttribute, coreAttribute2);
			}
			else
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_EquipAwake_UpdateAwakeAft>()?.Invoke(currentEquip.awake);
				CharacterAttribute coreAttribute3 = Singleton<EquipManager>.Get().GetCoreAttribute(currentEquip.itemId);
				Singleton<SignalManager>.Get().Find<Signal_Flush_EquipAwake_UpdateAttrAft>()?.Invoke(coreAttribute3, coreAttribute3);
				Singleton<SignalManager>.Get().Find<Signal_Flush_EquipAwake_UpdateSkill>()?.Invoke(data);
			}
		}
	}

	private List<VectItemInt> GetAwakeConsum(ProtoData_Item weapon, int awakeUp)
	{
		return new List<VectItemInt>();
	}

	private int GetAwakeSelectCount(int cItemId, int current, int max)
	{
		return 0;
	}

	private List<VecLongInt> GetQuickSelectList(List<CompWeaponData> listItem, int equipNeed)
	{
		List<VecLongInt> list = new List<VecLongInt>();
		if (listItem == null || listItem.Count <= 0)
		{
			return list;
		}
		List<CompWeaponData> list2 = new List<CompWeaponData>();
		for (int i = 0; i < listItem.Count; i++)
		{
			if (listItem.get_Item(i).Proto.locked != 1 && !(listItem.get_Item(i).Wear != null))
			{
				list2.Add(listItem.get_Item(i));
			}
		}
		list2.Sort((CompWeaponData x, CompWeaponData y) => (x.Proto.awake != y.Proto.awake) ? (x.Proto.awake - y.Proto.awake) : (x.Proto.level - y.Proto.level));
		for (int num = 0; num < list2.Count; num++)
		{
			if (num < equipNeed)
			{
				list.Add(new VecLongInt(list2.get_Item(num).Proto.itemId, 1));
			}
		}
		return list;
	}
}
