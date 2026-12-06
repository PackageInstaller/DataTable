using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UI_CoreSelect : UIBase
{
	[Header("珖影信息")]
	public Transform trans_coreInfo;

	public UITexture texture_core;

	public UI2DSprite sprite_coreRarity;

	public Transform[] trans_CoreStarList = new Transform[5];

	public UILabel label_coreName;

	public UI2DSprite sprite_attackType;

	public UILabel label_level;

	public UILabel label_awaken;

	public Transform trans_lock;

	public Transform trans_unlock;

	public UILabel label_skillDesc;

	[Header("道具信息")]
	public Transform trans_itemInfo;

	public UI2DSprite sprite_itemIcon;

	public UI2DSprite sprite_itemRarity;

	public UI2DSprite sprite_itemRarity2;

	public UILabel label_itemName;

	public Transform[] trans_itemStarList = new Transform[5];

	public UILabel label_itemType;

	public UILabel label_itemDesc;

	[Header("升级")]
	public Transform trans_upgradePanel;

	public UILabel label_currLevel;

	public UILabel label_nextLevel;

	public Transform trans_arrow;

	public UILabel label_addExp;

	public UILabel label_exp;

	public UI2DSprite sprite_expPro;

	public UI2DSprite sprite_addExpPro;

	[Header("觉醒")]
	public Transform trans_awakenPanel;

	public UILabel label_currAwaken;

	public UILabel label_nextAwaken;

	public Transform trans_maxAwaken;

	[Header("选中")]
	public Transform trans_selectItem;

	public Transform trans_unselectItem;

	[Header("珖影列表")]
	public NewCommonLoopScrollList loopScrollList;

	[Header("排序")]
	public UIInst_Sort uIInst_Sort;

	public Transform trans_filter;

	private UIComponent_item _currSelect;

	private ProtoData_Item _currSelectData;

	private Ctrl_CoreSelect _ctrl_coreSelect;

	private List<ProtoData_Item> _showItemList = new List<ProtoData_Item>();

	private List<ProtoData_Item> _selectItemList = new List<ProtoData_Item>();

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SelectCore_UpdateCoreInfo>(CallBack_UpdateCoreInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SelectCore_UpdateItemList>(CallBack_RefreshCoreList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SelectCore_UpdateItemSorter>(CallBack_RefreshCoreSorter);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SelectCore_UpdateUpgradePage>(CallBack_UpdateUpgradePage);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SelectCore_UpdateAwakenPage>(CallBack_UpdateAwakenPage);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_EquipCore_LockChange>(CallBack_CoreLock);
		_ctrl_coreSelect = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_CoreSelect>();
		loopScrollList.refreshFunc = RefreshCoreItem;
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SelectCore_UpdateCoreInfo>(CallBack_UpdateCoreInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SelectCore_UpdateItemList>(CallBack_RefreshCoreList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SelectCore_UpdateItemSorter>(CallBack_RefreshCoreSorter);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SelectCore_UpdateUpgradePage>(CallBack_UpdateUpgradePage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SelectCore_UpdateAwakenPage>(CallBack_UpdateAwakenPage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_EquipCore_LockChange>(CallBack_CoreLock);
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CoreText28", PrefabName);
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl_coreSelect.RP_RequestData();
	}

	private void CallBack_RefreshCoreSorter(List<SortType> listSort, List<string> listText, SortOrder order, int index)
	{
		uIInst_Sort.Init(listSort, listText, CallBack_SelectSortType, order, index);
	}

	public void CallBack_RefreshCoreList(List<ProtoData_Item> itemList, List<ProtoData_Item> selectList)
	{
		_showItemList.Clear();
		_selectItemList = selectList;
		for (int i = 0; i < itemList.Count; i++)
		{
			_showItemList.Add(itemList.get_Item(i));
		}
		CheckCoreListNeedEmpty();
		loopScrollList.RefreshList(_showItemList.Count);
	}

	public void CallBack_UpdateUpgradePage(List<ProtoData_Item> selectList, CompWeaponData coreData)
	{
		GLMisc.SetActive(trans_upgradePanel, in_enable: true);
		GLMisc.SetActive(trans_awakenPanel, in_enable: false);
		int level = coreData.Proto.level;
		int curexp = coreData.Proto.curexp;
		int totalAddExp = GetTotalAddExp(selectList);
		int iD = coreData.Item.ID;
		int level_break = coreData.Proto.level_break;
		int coreMaxExp = GetCoreMaxExp(coreData);
		GLMisc.SetText(label_currLevel, level.ToString());
		GLMisc.SetText(label_addExp, (totalAddExp == 0) ? string.Empty : ("+" + totalAddExp));
		GLMisc.SetText(label_exp, curexp + "/" + coreMaxExp);
		int equipLv = DataMisc.GetEquipLv(iD, level, curexp + totalAddExp);
		if (equipLv > level)
		{
			GameData_EquipLevelBreak equipLevelLimit = DataMisc.GetEquipLevelLimit(iD, level_break);
			equipLv = ((equipLv >= equipLevelLimit.levelLimit) ? equipLevelLimit.levelLimit : equipLv);
			GLMisc.SetText(label_nextLevel, equipLv.ToString());
			GLMisc.SetActive(trans_arrow, in_enable: true);
		}
		else
		{
			GLMisc.SetText(label_nextLevel, string.Empty);
			GLMisc.SetActive(trans_arrow, in_enable: false);
		}
		sprite_addExpPro.fillAmount = (float)(curexp + totalAddExp) / (float)coreMaxExp;
		sprite_expPro.fillAmount = (float)curexp / (float)coreMaxExp;
		GLMisc.SetActive(trans_filter, in_enable: true);
	}

	public void CallBack_UpdateAwakenPage(List<ProtoData_Item> selectList, CompWeaponData coreData)
	{
		GLMisc.SetActive(trans_upgradePanel, in_enable: false);
		GLMisc.SetActive(trans_awakenPanel, in_enable: true);
		int awake = coreData.Proto.awake;
		int a = GetTotleAwakenLevel(selectList) + awake;
		a = Mathf.Min(a, 4);
		GLMisc.SetText(label_currAwaken, (awake + 1).ToString());
		GLMisc.SetText(label_nextAwaken, "Green" + (a + 1));
		GLMisc.SetActive(trans_maxAwaken, a >= GlobalConfig.WEAPON_AWAKE_MAX);
		GLMisc.SetActive(trans_filter, in_enable: false);
	}

	public void CallBack_UpdateCoreInfo(ProtoData_Item itemData)
	{
		if (!itemData.Valid())
		{
			RefreshEmpty(showEmpty: true);
			return;
		}
		RefreshEmpty(showEmpty: false);
		if (itemData.Csv.itemType == 102)
		{
			CompWeaponData coreData = new CompWeaponData(itemData);
			RefreshCoreInfo(coreData);
		}
		else
		{
			RefreshItemInfo(itemData);
		}
	}

	public void RefreshCoreInfo(CompWeaponData coreData)
	{
		GLMisc.SetActive(trans_itemInfo, in_enable: false);
		GLMisc.SetActive(trans_coreInfo, in_enable: true);
		if (coreData.Valid())
		{
			GLMisc.SetText(label_coreName, coreData.Item.name);
			GLMisc.SetUITexture(texture_core, GLMisc.LoadUITexture(coreData.Item.icon, "TipsCore"));
			_ = coreData.Proto.level;
			int level_break = coreData.Proto.level_break;
			int equipLvEdge = DataMisc.GetEquipLvEdge(coreData.Item.ID, level_break);
			GLMisc.SetText(label_level, coreData.Proto.level + "/" + equipLvEdge);
			int awake = coreData.Proto.awake;
			GLMisc.SetText(label_awaken, (awake + 1).ToString());
			int rare = coreData.Item.rare;
			GLMisc.SetColor(sprite_coreRarity, CommonColor.GetCardColor(rare));
			for (int i = 0; i < trans_CoreStarList.Length; i++)
			{
				GLMisc.SetActive(trans_CoreStarList[i], rare > i);
			}
			RefreshCoreLock(coreData.Proto.locked == 1);
			int charType = coreData.Weapon.charType;
			GLMisc.SetUI2DSprite(sprite_attackType, MonoSingleton<UIAtlasMgr>.Get().Core.GetSprite("Trait" + charType));
			GLMisc.SetText(label_skillDesc, (coreData.WeaponAwake != null) ? coreData.WeaponAwake.effectDesc : "");
		}
	}

	public void RefreshItemInfo(ProtoData_Item protoData_Item)
	{
		GLMisc.SetActive(trans_itemInfo, in_enable: true);
		GLMisc.SetActive(trans_coreInfo, in_enable: false);
		if (protoData_Item.Valid())
		{
			GLMisc.SetText(label_itemName, protoData_Item.Csv.name);
			sprite_itemIcon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(protoData_Item.Csv.icon);
			int rare = protoData_Item.Csv.rare;
			for (int i = 0; i < trans_itemStarList.Length; i++)
			{
				GLMisc.SetActive(trans_itemStarList[i], rare > i);
			}
			GLMisc.SetColor(sprite_itemRarity, CommonColor.GetCardColor(rare));
			GLMisc.SetColor(sprite_itemRarity2, CommonColor.GetCardColor(rare), 188);
			GLMisc.SetText(label_itemType, Localization.Get("UIPop_ItemType" + protoData_Item.Csv.showType));
			GLMisc.SetText(label_itemDesc, protoData_Item.Csv.intro);
		}
	}

	public void RefreshEmpty(bool showEmpty)
	{
		GLMisc.SetActive(trans_selectItem, !showEmpty);
		GLMisc.SetActive(trans_unselectItem, showEmpty);
	}

	public void RefreshCoreLock(bool isLock)
	{
		GLMisc.SetActive(trans_lock, isLock);
		GLMisc.SetActive(trans_unlock, !isLock);
	}

	public void RefreshCoreItem(int dataIndex, Transform trans)
	{
		trans.name = "SelectItem" + dataIndex;
		UIComponent_item comp = trans.GetComponent<UIComponent_item>();
		ProtoData_Item data = _showItemList.get_Item(dataIndex);
		if (!data.Valid())
		{
			comp.ShowBlank(isShow: true);
			return;
		}
		comp.ShowBlank(isShow: false);
		comp.RefreshData(data, (GameObject obj) =>
		{
			if (comp.trans_lock.gameObject.activeInHierarchy)
			{
				CommonUI.ShowCommonTips(GLMisc.StringText("UI_LockTip"), Localization.Get("UI_LevelTask_unlock"), () =>
				{
					_currSelect?.RefreshCurrent(isCurrent: false);
					_currSelect = comp;
					_currSelectData = data;
					_currSelect?.RefreshCurrent(isCurrent: true);
					_ctrl_coreSelect.RP_SelectItemFake(data);
					CallBack_ClickLockBtn(() =>
					{
						RefreshCoreItem(dataIndex, trans);
					});
				});
			}
			else
			{
				_currSelect?.RefreshCurrent(isCurrent: false);
				_currSelect = comp;
				_currSelectData = data;
				_currSelect?.RefreshCurrent(isCurrent: true);
				_ctrl_coreSelect.RP_SelectItem(data, () =>
				{
					RefreshCoreItem(dataIndex, trans);
				});
			}
		}, (GameObject obj) =>
		{
			_currSelect?.RefreshCurrent(isCurrent: false);
			_currSelect = comp;
			_currSelectData = data;
			_currSelect?.RefreshCurrent(isCurrent: true);
			_ctrl_coreSelect.RP_SelectItem(data, () =>
			{
				RefreshCoreItem(dataIndex, trans);
			});
		}, (GameObject obj) =>
		{
			_ctrl_coreSelect.RP_ReduceItem(data, () =>
			{
				RefreshCoreItem(dataIndex, trans);
			});
		});
		if (_currSelect == comp && _currSelectData == data)
		{
			comp.RefreshCurrent(isCurrent: true);
		}
		else
		{
			comp.RefreshCurrent(isCurrent: false);
		}
		if (_selectItemList.Contains(data))
		{
			comp.RefreshSelect(isSelected: true);
		}
		else
		{
			comp.RefreshSelect(isSelected: false);
		}
		if (data.itemNum > 1 && data.selectNum > 0 && _selectItemList.Contains(data))
		{
			comp.RefreshStack(isStacking: true, data.selectNum);
		}
		else
		{
			comp.RefreshStack(isStacking: false);
		}
	}

	public void CallBack_SelectSortType(SortType type, SortOrder order)
	{
		_ctrl_coreSelect.RP_SetOrder(type, order);
	}

	public void CallBack_ClickFilterBtn()
	{
		_ctrl_coreSelect.RP_OpenFilter();
	}

	public void CallBack_ClickSureBtn()
	{
		_ctrl_coreSelect.RP_SureSelect(closeMe);
	}

	public void CallBack_ClickLockBtn(Action action)
	{
		_ctrl_coreSelect.RP_CoreLock(action);
	}

	public void CallBack_CoreLock(ProtoData_Item protoData)
	{
		bool flag = protoData.locked == 1;
		RefreshCoreLock(flag);
		_currSelect?.RefreshLock(flag);
		if (flag)
		{
			_ctrl_coreSelect.RP_ReduceItem(protoData, () =>
			{
				_currSelect.RefreshStack(isStacking: false);
				_currSelect.RefreshSelect(isSelected: false);
				_currSelect.RefreshCurrent(isCurrent: true);
			});
			return;
		}
		_ctrl_coreSelect.RP_SelectItem(protoData, () =>
		{
			if (_selectItemList.Contains(protoData))
			{
				_currSelect.RefreshCurrent(isCurrent: true);
				_currSelect.RefreshSelect(isSelected: true);
			}
			else
			{
				_currSelect.RefreshCurrent(isCurrent: false);
				_currSelect.RefreshSelect(isSelected: false);
			}
		});
	}

	private void CheckCoreListNeedEmpty()
	{
		if (_showItemList.Count < 15)
		{
			int num = 15 - _showItemList.Count;
			for (int i = 0; i < num; i++)
			{
				_showItemList.Add(new ProtoData_Item(null));
			}
		}
	}

	private int GetTotalAddExp(List<ProtoData_Item> dataList)
	{
		int num = 0;
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i) != null)
			{
				if (dataList.get_Item(i).Csv.itemType == 102)
				{
					CompWeaponData compData = new CompWeaponData(dataList.get_Item(i));
					num += DataMisc.GetEquipSupplyExp(compData);
				}
				else
				{
					num += DataMisc.GetItemEffectValue(dataList.get_Item(i).cItemId) * dataList.get_Item(i).selectNum;
				}
			}
		}
		return num;
	}

	private int GetCoreMaxExp(CompWeaponData coreData)
	{
		if (!coreData.Valid())
		{
			return 0;
		}
		return DataMisc.GetEquipLevelData(coreData.Proto.cItemId, coreData.Proto.level)?.needExp ?? 0;
	}

	private int GetTotleAwakenLevel(List<ProtoData_Item> selectList)
	{
		int num = 0;
		for (int i = 0; i < selectList.Count; i++)
		{
			num += selectList.get_Item(i).awake + 1;
		}
		return num;
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
