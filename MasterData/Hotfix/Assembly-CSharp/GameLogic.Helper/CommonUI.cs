using System;
using System.Collections.Generic;
using App.GameLogic.Controller;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.Helper;

public static class CommonUI
{
	public static void ShowFloatText(string _text)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContentText>(new object[1] { _text });
	}

	public static void ShowCommonTips(string _text, string _title, Action _sure = null, Action _cancel = null, bool clickSpace = true, string sureStr = "", string cancelStr = "")
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CommonTip });
		Singleton<SignalManager>.Get().Find<Signal_CommonTip>()?.Invoke(_text, _title, _sure, _cancel, clickSpace, sureStr, cancelStr);
	}

	public static void ShowCommonTips(CommonTips_Data commonTips_Data)
	{
		if (commonTips_Data != null)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CommonTip });
			Singleton<SignalManager>.Get().Find<Signal_CommonTip2>()?.Invoke(commonTips_Data);
		}
	}

	public static void ShowConfirmTips(string text, string title, Action sure = null, bool clickSpace = true, string confirmStr = "")
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CommonTip });
		Singleton<SignalManager>.Get().Find<Signal_ConfirmTip>()?.Invoke(text, title, sure, clickSpace, confirmStr);
	}

	public static void ShowCommonItemTips(ProtoData_Item protoData, Action leaveAction = null, TipsType type = TipsType.Preview)
	{
		if (protoData == null)
		{
			return;
		}
		int cItemId = protoData.cItemId;
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(cItemId);
		if (data != null)
		{
			if (data.itemType == 103)
			{
				ShowSuitTips(new CompSuitData(protoData), leaveAction, type);
			}
			else if (data.itemType == 102)
			{
				ShowCoreTips(new CompWeaponData(protoData), leaveAction, type);
			}
			else if (data.itemType == 106 || data.showType == 23)
			{
				ShowOptionalGiftTips(protoData, leaveAction, type);
			}
			else if (data.itemType == 6 || data.itemType == 201 || data.itemType == 202)
			{
				ShowGiftTips(protoData, leaveAction, type);
			}
			else
			{
				ShowItemTips(cItemId);
			}
		}
	}

	public static void ShowCommonItemTips(GameData_Item itemData, Action leaveAction = null, TipsType type = TipsType.Preview)
	{
		if (itemData != null)
		{
			if (itemData.itemType == 103 || itemData.itemType == 105)
			{
				ShowSuitTips(itemData, leaveAction, type);
			}
			else if (itemData.itemType == 102)
			{
				ShowCoreTips(itemData, leaveAction, type);
			}
			else if (itemData.itemType == 106 || itemData.showType == 23)
			{
				ShowOptionalGiftTips(itemData, leaveAction, type);
			}
			else if (itemData.itemType == 6 || itemData.itemType == 201 || itemData.itemType == 202)
			{
				ShowGiftTips(itemData, leaveAction, type);
			}
			else
			{
				ShowItemTips(itemData.ID, leaveAction);
			}
		}
	}

	public static void ShowMultiCommonItemTips(string rewards)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_ItemDetail });
		Action action = () =>
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_ShowMayGetItems>()?.Invoke(rewards);
		};
		action();
		MonoSingleton<UIMgr>.Get().UploadPopData(Name_UI.UIPop_ItemDetail, action);
	}

	public static void ShowItemTips(int cItemId, Action leaveAction = null)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_TipsItem });
		Action action = () =>
		{
			Singleton<SignalManager>.Get().Find<Signal_UIPop_TipsItem_InitPanel>()?.Invoke(cItemId, leaveAction);
		};
		action();
		MonoSingleton<UIMgr>.Get().UploadPopData(Name_UI.UIPop_TipsItem, action);
	}

	public static void ShowSuitTips(CompSuitData compData, Action leaveAction = null, TipsType type = TipsType.Preview)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_TipsSuit });
		Action action = () =>
		{
			Singleton<SignalManager>.Get().Find<Signal_UIPop_TipsSuit_RefreshCompSuitData>()?.Invoke(compData, leaveAction, type);
		};
		action();
		MonoSingleton<UIMgr>.Get().UploadPopData(Name_UI.UIPop_TipsSuit, action);
	}

	public static void ShowSuitTips(GameData_Item itemData, Action leaveAction = null, TipsType type = TipsType.Preview)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_TipsSuit });
		Action action = () =>
		{
			Singleton<SignalManager>.Get().Find<Signal_UIPop_TipsSuit_RefreshItemData>()?.Invoke(itemData, leaveAction, type);
		};
		action();
		MonoSingleton<UIMgr>.Get().UploadPopData(Name_UI.UIPop_TipsSuit, action);
	}

	public static void ShowSuitGroupTips(int groupId)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_TipsSuitGroup });
		Action action = () =>
		{
			Singleton<SignalManager>.Get().Find<Signal_UIPop_TipsSuitGroup_Refresh>()?.Invoke(groupId);
		};
		action();
		MonoSingleton<UIMgr>.Get().UploadPopData(Name_UI.UIPop_TipsSuitGroup, action);
	}

	public static void ShowCoreTips(CompWeaponData compData, Action leaveAction = null, TipsType type = TipsType.Preview)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_TipsCore });
		Action action = () =>
		{
			Singleton<SignalManager>.Get().Find<Signal_UIPop_TipsCore_RefreshCoreData>()?.Invoke(compData, leaveAction, type);
		};
		action();
		MonoSingleton<UIMgr>.Get().UploadPopData(Name_UI.UIPop_TipsCore, action);
	}

	public static void ShowCoreTips(GameData_Item itemData, Action leaveAction = null, TipsType type = TipsType.Preview)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_TipsCore });
		Action action = () =>
		{
			Singleton<SignalManager>.Get().Find<Signal_UIPop_TipsCore_RefreshItemData>()?.Invoke(itemData, leaveAction, type);
		};
		action();
		MonoSingleton<UIMgr>.Get().UploadPopData(Name_UI.UIPop_TipsCore, action);
	}

	public static void ShowGiftTips(ProtoData_Item protoData, Action leaveAction = null, TipsType type = TipsType.Package)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_TipsGift });
		Action action = () =>
		{
			Singleton<SignalManager>.Get().Find<Signal_UIPop_TipsGift_RefreshProtoData>()?.Invoke(protoData, leaveAction, type);
		};
		action();
		MonoSingleton<UIMgr>.Get().UploadPopData(Name_UI.UIPop_TipsGift, action);
	}

	public static void ShowGiftTips(GameData_Item itemData, Action leaveAction = null, TipsType type = TipsType.Preview)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_TipsGift });
		Action action = () =>
		{
			Singleton<SignalManager>.Get().Find<Signal_UIPop_TipsGift_RefreshItemData>()?.Invoke(itemData, leaveAction, type);
		};
		action();
		MonoSingleton<UIMgr>.Get().UploadPopData(Name_UI.UIPop_TipsGift, action);
	}

	private static void ShowOptionalGiftTips(ProtoData_Item protoData, Action leaveAction = null, TipsType type = TipsType.Package)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_TipsOptionalGift });
		Action action = () =>
		{
			Singleton<SignalManager>.Get().Find<Signal_UIPop_TipsOptionalGift_RefreshProtoData>()?.Invoke(protoData, leaveAction, type);
		};
		action();
		MonoSingleton<UIMgr>.Get().UploadPopData(Name_UI.UIPop_TipsOptionalGift, action);
	}

	private static void ShowOptionalGiftTips(GameData_Item itemData, Action leaveAction = null, TipsType type = TipsType.Preview)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_TipsOptionalGift });
		Action action = () =>
		{
			Singleton<SignalManager>.Get().Find<Signal_UIPop_TipsOptionalGift_RefreshItemData>()?.Invoke(itemData, leaveAction, type);
		};
		action();
		MonoSingleton<UIMgr>.Get().UploadPopData(Name_UI.UIPop_TipsOptionalGift, action);
	}

	public static void OpenShopItemBuyProps(CSV_shop shop, List<VecInt2> showItemList, int limit, int usedCount)
	{
		if (shop != null && Singleton<DataHub>.Get().GetData<GameData_Item>(shop.ArrItems[0].cItemId) != null)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_BuyProps });
			Action action = () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Shop__refreshBuyPop>()(shop, showItemList, limit, usedCount);
			};
			action();
			MonoSingleton<UIMgr>.Get().UploadPopData(Name_UI.UIPop_BuyProps, action);
		}
	}

	public static void CloseShopItemBuyProps()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UIPop_BuyProps });
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UIPop_BuyPropsGift });
	}

	public static void OpenMallItemBuyGiftPack(CSV_shop mall, List<VecInt2> showItemList, int limit, int usedCount)
	{
		if (mall != null)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_BuyGiftPack });
			Action action = () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Mall__refreshBuyPop>()(mall, showItemList, limit, usedCount);
			};
			action();
			MonoSingleton<UIMgr>.Get().UploadPopData(Name_UI.UIPop_BuyGiftPack, action);
		}
	}

	public static void OpenCoreView(GameData_Item itemData)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CoreView });
		Singleton<SignalManager>.Get().Find<Signal_Preview_OpenCore>()(itemData);
	}

	public static void OpenCharacterView(int buddyId)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_GrowUpPreview });
		Singleton<SignalManager>.Get().Find<Signal_Preview_OpenGrowUp>()(buddyId);
	}

	public static void ShowCommonLongText(string content, string title, Action confirm)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CommonLongText });
		Singleton<SignalManager>.Get().Find<Signal_CommonLongText>()?.Invoke(content, title, confirm);
	}

	public static void ShowBriefNotice(string content, Action confirm)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_BriefNotice });
		Singleton<SignalManager>.Get().Find<Signal_BriefNotice>()?.Invoke(content, confirm);
	}

	public static void ShowSkillDetailTips(Skill skill)
	{
		if (skill != null && skill.Data != null)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_SkillInfo });
			Action action = () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_SkillInfo_UpdatePanel>()?.Invoke(skill.Data, skill);
			};
			action();
			MonoSingleton<UIMgr>.Get().UploadPopData(Name_UI.UIPop_SkillInfo, action);
		}
	}

	public static void ShowRewardList(ProtoData_Item[] listCommonItem, ProtoData_Item[] listFirstItem = null, ProtoData_Item[] listExtraItem = null, Action action = null, bool isMerge = true, bool inDungeon = false)
	{
		ShowRewardList((listCommonItem == null) ? null : new List<ProtoData_Item>(listCommonItem), (listFirstItem == null) ? null : new List<ProtoData_Item>(listFirstItem), (listExtraItem == null) ? null : new List<ProtoData_Item>(listExtraItem), action, isMerge, inDungeon);
	}

	public static void ShowRewardList(List<ProtoData_Item> listCommonItem, List<ProtoData_Item> listFirstItem = null, List<ProtoData_Item> listExtraItem = null, Action action = null, bool isMerge = true, bool inDungeon = false, string text = null)
	{
		if ((listCommonItem == null || listCommonItem.Count == 0) && (listFirstItem == null || listFirstItem.Count == 0) && (listExtraItem == null || listExtraItem.Count == 0))
		{
			action?.Invoke();
			return;
		}
		if (inDungeon)
		{
			List<ProtoData_Item> needShowCharacterOrCore = GetNeedShowCharacterOrCore(listCommonItem, listFirstItem, listExtraItem);
			if (needShowCharacterOrCore.Count > 0)
			{
				ShowCharacterCardAnim(needShowCharacterOrCore, () =>
				{
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_RewardList });
					Singleton<SignalManager>.Get().Find<Signal_Flush_CreateRewardList>()?.Invoke(listCommonItem, listFirstItem, listExtraItem, isMerge);
					Singleton<SignalManager>.Get().Find<Signal_Flush_SetFinishAction>()?.Invoke(action);
					Singleton<SignalManager>.Get().Find<Signal_Flush_RewardList_RefreshDungeonDrop>()?.Invoke(text);
				});
			}
			else
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_RewardList });
				Singleton<SignalManager>.Get().Find<Signal_Flush_CreateRewardList>()?.Invoke(listCommonItem, listFirstItem, listExtraItem, isMerge);
				Singleton<SignalManager>.Get().Find<Signal_Flush_SetFinishAction>()?.Invoke(action);
				Singleton<SignalManager>.Get().Find<Signal_Flush_RewardList_RefreshDungeonDrop>()?.Invoke(text);
			}
			return;
		}
		MonoSingleton<UIMgr>.Get().RegisterWaitAction(WaitPipe.CityOnly, Name_UI.UIPop_RewardList, WaitActionSort.Reward, () =>
		{
			List<ProtoData_Item> needShowCharacterOrCore2 = GetNeedShowCharacterOrCore(listCommonItem, listFirstItem, listExtraItem);
			if (needShowCharacterOrCore2.Count > 0)
			{
				ShowCharacterCardAnim(needShowCharacterOrCore2, () =>
				{
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_RewardList });
					Singleton<SignalManager>.Get().Find<Signal_Flush_CreateRewardList>()?.Invoke(listCommonItem, listFirstItem, listExtraItem, isMerge);
					Singleton<SignalManager>.Get().Find<Signal_Flush_SetFinishAction>()?.Invoke(action);
					Singleton<SignalManager>.Get().Find<Signal_Flush_RewardList_RefreshDungeonDrop>()?.Invoke(text);
				});
			}
			else
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_RewardList });
				Singleton<SignalManager>.Get().Find<Signal_Flush_CreateRewardList>()?.Invoke(listCommonItem, listFirstItem, listExtraItem, isMerge);
				Singleton<SignalManager>.Get().Find<Signal_Flush_SetFinishAction>()?.Invoke(action);
				Singleton<SignalManager>.Get().Find<Signal_Flush_RewardList_RefreshDungeonDrop>()?.Invoke(text);
			}
		});
	}

	public static void ShowFixRewardList(List<ProtoData_Item> listCommonItem, List<ProtoData_Item> listFirstItem = null, List<ProtoData_Item> listExtraItem = null, Action action = null, bool isMerge = true, bool inDungeon = false, string text = null)
	{
		if ((listCommonItem == null || listCommonItem.Count == 0) && (listFirstItem == null || listFirstItem.Count == 0) && (listExtraItem == null || listExtraItem.Count == 0))
		{
			action?.Invoke();
			return;
		}
		MonoSingleton<UIMgr>.Get().RegisterWaitAction(WaitPipe.Main, Name_UI.UIPop_RewardList, WaitActionSort.Reward, () =>
		{
			List<ProtoData_Item> needShowCharacterOrCore = GetNeedShowCharacterOrCore(listCommonItem, listFirstItem, listExtraItem);
			if (needShowCharacterOrCore.Count > 0)
			{
				ShowCharacterCardAnim(needShowCharacterOrCore, () =>
				{
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_RewardList });
					Singleton<SignalManager>.Get().Find<Signal_Flush_CreateRewardList>()?.Invoke(listCommonItem, listFirstItem, listExtraItem, isMerge);
					Singleton<SignalManager>.Get().Find<Signal_Flush_SetFinishAction>()?.Invoke(action);
					Singleton<SignalManager>.Get().Find<Signal_Flush_RewardList_RefreshDungeonDrop>()?.Invoke(text);
				});
			}
			else
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_RewardList });
				Singleton<SignalManager>.Get().Find<Signal_Flush_CreateRewardList>()?.Invoke(listCommonItem, listFirstItem, listExtraItem, isMerge);
				Singleton<SignalManager>.Get().Find<Signal_Flush_SetFinishAction>()?.Invoke(action);
				Singleton<SignalManager>.Get().Find<Signal_Flush_RewardList_RefreshDungeonDrop>()?.Invoke(text);
			}
		});
	}

	public static void ShowRewardShow(List<VecInt2> listItem)
	{
		if (listItem != null)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_RewardShow });
			Singleton<SignalManager>.Get().Find<Signal_Flush_CreatePreviewRewardList>()?.Invoke(listItem);
		}
	}

	public static void ShowSynthetic(CombineType type)
	{
		UIMgr uIMgr = MonoSingleton<UIMgr>.Get();
		object[] array = new object[2]
		{
			Name_UI.UI_Synthetic,
			null
		};
		string[] array2 = new string[1];
		int num = (int)type;
		array2[0] = num.ToString();
		array[1] = array2;
		uIMgr.CmdUI<UICmd_OpenUIWithOption>(array);
	}

	public static void ShowItemCombine(int itemCombineId)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUIWithOption>(new object[2]
		{
			Name_UI.UI_ItemCombine,
			new string[1] { itemCombineId.ToString() }
		});
	}

	public static void ShowItemCombine(CombineType type, int itemCsvId)
	{
		Singleton<DataHub>.Get().GetDataList(out List<GameData_ItemCombine> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).Flag == type && dataList.get_Item(i).ItemId == itemCsvId)
			{
				ShowItemCombine(dataList.get_Item(i).ID);
			}
		}
	}

	public static void ShowAttributeDescription(int attrId)
	{
		List<GameData_AttributeDescription> attributeDescriptions = DataMisc.GetAttributeDescriptions(attrId);
		if (attributeDescriptions.Count > 0)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_AttributeDescription });
			Singleton<SignalManager>.Get().Find<Signal_UIPop_AttributeDescription_InitPanel>()?.Invoke(attributeDescriptions);
		}
	}

	public static void ShowCharacterCardAnim(List<ProtoData_Item> itemList, Action endAction)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_GachaInteractionAnim });
		List<GachaCardInfo> list = new List<GachaCardInfo>();
		for (int i = 0; i < itemList.Count; i++)
		{
			GameData_Item csv = itemList.get_Item(i).Csv;
			int iD = csv.ID;
			GachaCardInfo gachaCardInfo = new GachaCardInfo(itemList.get_Item(i));
			if (csv.itemType == 14)
			{
				gachaCardInfo.characterId = DataMisc.GetItemEffectValue(iD);
			}
			list.Add(gachaCardInfo);
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_Gacha_ShowCardAnim>()?.Invoke(list, endAction);
	}

	public static void ShowFriendDetail(string code)
	{
		MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_FriendDetail>().SearchAndSetBrief(code, () =>
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUIWithOption>(new object[2]
			{
				Name_UI.UI_PlayerInfo,
				new string[1] { code }
			});
		});
	}

	public static void OpenPauseUI(Action finish = null)
	{
		if (MonoSingleton<DungeonSwitchMgr>.Valid())
		{
			Dungeon currentDungeon = MonoSingleton<DungeonSwitchMgr>.Get().CurrentDungeon;
			if (currentDungeon != null && currentDungeon.Data != null && currentDungeon.Data.subType != 10)
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DungeonPause });
				finish?.Invoke();
			}
		}
	}

	public static void ShowPlayerUpgrade(float delay, WaitPipe pipe = WaitPipe.CityOnly)
	{
		if (Singleton<PlayerManager>.Get().Master.OriLevel >= Singleton<PlayerManager>.Get().Master.Level)
		{
			return;
		}
		int ori = 0;
		int current = 0;
		int gain = 0;
		int max = 0;
		GameData_GamePlayer data = Singleton<DataHub>.Get().GetData<GameData_GamePlayer>(Singleton<PlayerManager>.Get().Master.Level);
		if (data != null)
		{
			gain = data.addStamina;
			max = data.maxStamina;
		}
		ori = Singleton<PlayerManager>.Get().Master.OriLevel;
		current = Singleton<PlayerManager>.Get().Master.Level;
		if (!MonoSingleton<UIMgr>.Get().IsWaitActionKey(pipe, Name_UI.UIPop_PlayerUpgrade) && !MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UIPop_PlayerUpgrade))
		{
			MonoSingleton<UIMgr>.Get().RegisterWaitAction(pipe, Name_UI.UIPop_PlayerUpgrade, WaitActionSort.PlayerUpgrade, () =>
			{
				if (delay > 0f)
				{
					GameTimer.Create(delay, null, () =>
					{
						if (MonoSingleton<UIMgr>.Valid())
						{
							MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_PlayerUpgrade });
							Singleton<SignalManager>.Get().Find<Signal_Flush_PopPlayerUpdate_PlayUpgrade>()?.Invoke(ori, current, gain, max);
						}
					});
				}
				else
				{
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_PlayerUpgrade });
					Singleton<SignalManager>.Get().Find<Signal_Flush_PopPlayerUpdate_PlayUpgrade>()?.Invoke(ori, current, gain, max);
				}
			});
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_PopPlayerUpdate_PlayUpgrade>()?.Invoke(ori, current, gain, max);
		}
	}

	public static void OpenSelectCharacter(int current, Action<int> action)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SelectCharacter });
		Singleton<SignalManager>.Get().Find<Signal_Flush_SelectCharacter_RefreshPanel>()?.Invoke(current, action);
	}

	public static void OpenAttrPromoteTips(string title, string desc, int levelBefore, int levelAfter, List<VecInt2> attrBefore, List<VecInt2> attrAfter)
	{
		MonoSingleton<UIMgr>.Get().RegisterWaitAction(WaitPipe.CityOnly, Name_UI.UI_UpgradeResult, WaitActionSort.Reward, () =>
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_UpgradeResult });
			Singleton<SignalManager>.Get().Find<Signal_UI_UpgradeResult_RefreshPanel>()?.Invoke(title, desc, levelBefore, levelAfter, attrBefore, attrAfter);
		});
	}

	private static List<ProtoData_Item> GetNeedShowCharacterOrCore(List<ProtoData_Item> listCommonItem, List<ProtoData_Item> listFirstItem, List<ProtoData_Item> listExtraItem)
	{
		List<ProtoData_Item> showList = new List<ProtoData_Item>();
		Action<List<ProtoData_Item>> action = (List<ProtoData_Item> list) =>
		{
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (list.get_Item(i).Csv != null && (list.get_Item(i).Csv.itemType == 14 || list.get_Item(i).Csv.itemType == 102))
					{
						showList.Add(list.get_Item(i));
					}
				}
			}
		};
		action(listCommonItem);
		action(listFirstItem);
		action(listExtraItem);
		return showList;
	}

	public static void ShowCatalogCharacterView(int characterId)
	{
		Singleton<CatalogMgr>.Get().InitCatalogVirtureBuddy(characterId);
		if (Singleton<CatalogMgr>.Get().CurShowBuddy != null)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CatalogCharacter });
		}
	}

	public static void ShowCatalogEquipView(int equipId)
	{
		GameData_Equip data = Singleton<DataHub>.Get().GetData<GameData_Equip>(equipId);
		if (data != null)
		{
			Singleton<CatalogMgr>.Get().SelectEquip = data;
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CatalogCore });
		}
	}

	public static void ShowCatalogSuitView(int suitGroupId)
	{
		GameData_EquipSuitGroup data = Singleton<DataHub>.Get().GetData<GameData_EquipSuitGroup>(suitGroupId);
		if (data != null)
		{
			Singleton<CatalogMgr>.Get().SelectSuitGroup = data;
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CatalogSuit });
		}
	}

	public static void ShowDowloadTip(string title, Action cancel)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DownloadTip });
		Singleton<SignalManager>.Get().Find<Signal_DownloadTip_InitData>()?.Invoke(title, cancel);
	}

	public static void ShowPageHelp(List<GameData_Help> listHelp)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_Help });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Help_InitData>()?.Invoke(listHelp);
	}

	public static void ShowExploreReward(ProtoData_Item[] rewards)
	{
		if (!GLMisc.InCity() && rewards != null)
		{
			List<VecInt2> list = new List<VecInt2>();
			for (int i = 0; i < rewards.Length; i++)
			{
				list.Add(new VecInt2(rewards[i].cItemId, rewards[i].itemNum));
			}
			Singleton<SignalManager>.Get().Find<Signal_Flush_ExploreReward_AddReward>()?.Invoke(list);
		}
	}

	public static void ShowStatistics(List<DCombater> listCombater)
	{
		List<(Character, long)> list = new List<(Character, long)>();
		if (listCombater != null)
		{
			for (int i = 0; i < listCombater.Count; i++)
			{
				if (listCombater.get_Item(i) != null && listCombater.get_Item(i).BindChar != null)
				{
					list.Add((listCombater.get_Item(i).BindChar, listCombater.get_Item(i).Analysis.GetTotalDamage()));
				}
			}
		}
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_DamageStatistics });
		Singleton<SignalManager>.Get().Find<Signal_Flush_DamageStatistics_RefreshData>()?.Invoke(list);
	}
}
