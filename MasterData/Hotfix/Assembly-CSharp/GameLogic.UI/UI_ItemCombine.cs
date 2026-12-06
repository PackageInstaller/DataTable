using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using UnityEngine;

namespace GameLogic.UI;

public class UI_ItemCombine : UIBase
{
	[Header("道具合成")]
	public UILabel label_targetItemName;

	public Transform trans_targetItem;

	public UILabel label_syntheticCount;

	public UIController uictrl_costItem;

	public UIGrid grid_costItems;

	public Transform trans_coin;

	public UILabel label_coinCount;

	public UI2DSprite sprite_coinIcon;

	public UIController uictrl_useNode;

	public UILabel label_notEnoughLevel;

	public GameObject uiObj_switch;

	public UILabel uiLabel_switch;

	public GameObject uiObj_customMode;

	public GameObject uiObj_normalMode;

	public UILabel uiLabel_currentOption;

	private ItemCombineModel _itemCombineModel;

	public float startPressTime = 1f;

	public float pressScale = 0.1f;

	private Action OnPressAction;

	private float nextInvokeTime;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_ItemCombineNumChanged>(OnItemCombineNumChanged);
		Singleton<SignalManager>.Get().Subscribe<Signal_ItemCombineCostChanged>(RefreshCostItem);
		Singleton<SignalManager>.Get().Subscribe<Signal_ItemCombineSyntheticChanged>(RefreshTargetItem);
		Singleton<SignalManager>.Get().Subscribe<Signal_ItemCombineCustom_ConfirmCustomSelect>(CallBack_ConfirmCustomSelect);
		Singleton<SignalManager>.Get().Subscribe<Signal_ItemCombine_CombineSuccess>(CallBack_CombineSuccess);
	}

	public override void ParseOptions(string[] options)
	{
		if (options != null && options.Length != 0 && !string.IsNullOrEmpty(options[0]) && int.TryParse(options[0], out var result))
		{
			_itemCombineModel = Singleton<DataModelManager>.Get().GetModel<ItemCombineModel>();
			_itemCombineModel.InitData(result);
			if (_itemCombineModel.Valid)
			{
				_itemCombineModel.CurrSelectTimes = 1;
				_itemCombineModel.Custom = false;
				RefreshTargetItem();
				RefreshCostItem();
				RefreshCostCoin();
				ShowOverlayProcess();
				RefreshMode();
				return;
			}
		}
		CB_BottomBack();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ItemCombineNumChanged>(OnItemCombineNumChanged);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ItemCombineCostChanged>(RefreshCostItem);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ItemCombineSyntheticChanged>(RefreshTargetItem);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ItemCombineCustom_ConfirmCustomSelect>(CallBack_ConfirmCustomSelect);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ItemCombine_CombineSuccess>(CallBack_CombineSuccess);
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		string key = _itemCombineModel.ItemCombineData.Flag switch
		{
			CombineType.Replace => "UI_Synthetic_Replace", 
			CombineType.Suit => "UI_Synthetic_SuitTitle", 
			CombineType.Item => "UI_Synthetic_ItemTitle", 
			_ => "UI_Synthetic_ItemTitle", 
		};
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke(key, PrefabName);
	}

	private void CallBack_ConfirmCustomSelect(int entryId)
	{
		if (!_itemCombineModel.Custom)
		{
			_itemCombineModel.Custom = true;
			RefreshMode();
		}
		_itemCombineModel.CurrentEntry = entryId;
		RefreshCurrentOption();
	}

	private void CallBack_CombineSuccess()
	{
		RefreshCostItem();
		RefreshMode();
	}

	private void OnItemCombineNumChanged()
	{
		RefreshCostItemNum();
		RefreshSelectNumText();
		RefreshCostCoin();
	}

	private void RefreshTargetItem()
	{
		GameData_Item itemData = _itemCombineModel.ItemCombineData.ItemData;
		GLMisc.SetText(label_targetItemName, itemData.name);
		GLMisc.SetColor(GLMisc.GetChild(trans_targetItem, "spriteRarity").gameObject.SafeAddComponent<UI2DSprite>(), CommonColor.GetRarity(itemData.rare));
		GLMisc.SetUI2DSprite(trans_targetItem, "spriteIcon", itemData.TypeIcon);
		GLMisc.SetText(trans_targetItem, "label_itemCount", GLMisc.StringText("UI_Synthetic_ItemNum") + itemData.ItemNum);
		SetStarNum(trans_targetItem.Find("Stars"), itemData.rare);
		GLMisc.AddButtonListener(trans_targetItem, () =>
		{
			CommonUI.ShowCommonItemTips(itemData);
		});
	}

	private void RefreshCostItemNum()
	{
		List<VecInt2> showCostItemList = _itemCombineModel.ShowCostItemList;
		GLMisc.HideAllChild(grid_costItems.transform);
		for (int i = 0; i < showCostItemList.Count; i++)
		{
			Transform childWithClone = GLMisc.GetChildWithClone(grid_costItems.transform, i.ToString(), grid_costItems.transform.GetChild(0));
			int x = showCostItemList.get_Item(i).x;
			if (x != 0)
			{
				GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(x);
				int num = showCostItemList.get_Item(i).y * _itemCombineModel.CurrSelectTimes;
				string arg = ((data.ItemNum >= num) ? "FFFFFF" : "FF0000");
				GLMisc.SetText(childWithClone, "item/label_itemCount", $"[{arg}]{data.ItemNum}[-]/{num}");
			}
		}
		grid_costItems.Reposition();
	}

	private void RefreshCostItem()
	{
		if (!_itemCombineModel.ItemCombineData.IsLevelEnough)
		{
			uictrl_costItem.Switch(2);
			string key = ((_itemCombineModel.ItemCombineData.Flag == CombineType.Replace) ? "UI_ItemCombine_LevelTip2" : "UI_ItemCombine_LevelTip1");
			GLMisc.SetText(label_notEnoughLevel, Localization.Format(key, _itemCombineModel.ItemCombineData.player_level));
		}
		else if (_itemCombineModel.ItemCombineData.Flag == CombineType.Replace)
		{
			uictrl_costItem.Switch(0);
			if (_itemCombineModel.CostItemFull)
			{
				uictrl_useNode.Switch(2);
			}
			else
			{
				uictrl_useNode.Switch(1);
			}
		}
		else
		{
			uictrl_useNode.Switch(0);
			if (_itemCombineModel.MaxItemEnoughNum > 0)
			{
				uictrl_costItem.Switch(0);
			}
			else
			{
				uictrl_costItem.Switch(1);
			}
		}
		List<VecInt2> showCostItemList = _itemCombineModel.ShowCostItemList;
		GLMisc.HideAllChild(grid_costItems.transform);
		for (int i = 0; i < showCostItemList.Count; i++)
		{
			Transform childWithClone = GLMisc.GetChildWithClone(grid_costItems.transform, i.ToString(), grid_costItems.transform.GetChild(0));
			GLMisc.AddButtonListener(childWithClone, null);
			int itemId = showCostItemList.get_Item(i).x;
			if (itemId != 0)
			{
				childWithClone.GetComponent<UIController>().Switch(0);
				GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(itemId);
				GLMisc.SetUI2DSprite(childWithClone, "item/spriteRarity", data.RewardBg);
				GLMisc.SetUI2DSprite(childWithClone, "item/spriteIcon", data.TypeIcon);
				SetStarNum(childWithClone.Find("item/Stars"), data.rare);
				int num = showCostItemList.get_Item(i).y * _itemCombineModel.CurrSelectTimes;
				string arg = ((data.ItemNum >= num) ? "FFFFFF" : "FF0000");
				GLMisc.SetText(childWithClone, "item/label_itemCount", $"[{arg}]{data.ItemNum}[-]/{num}");
			}
			else
			{
				childWithClone.GetComponent<UIController>().Switch(1);
			}
			if (_itemCombineModel.ItemCombineData.NeedNum != _itemCombineModel.ItemCombineData.UseItems.Count)
			{
				if (uictrl_costItem.selectedIndex == 0)
				{
					GLMisc.AddButtonListener(childWithClone, () =>
					{
						MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_ItemCombineSelect });
					});
				}
			}
			else if (itemId != 0)
			{
				GLMisc.AddButtonListener(childWithClone, () =>
				{
					CommonUI.ShowCommonItemTips(Singleton<DataHub>.Get().GetData<GameData_Item>(itemId));
				});
			}
		}
		grid_costItems.Reposition();
		RefreshCostCoin();
	}

	private void SetStarNum(Transform parent, int num)
	{
		for (int i = 0; i < parent.childCount; i++)
		{
			parent.GetChild(i).gameObject.SetActive(i < num);
		}
		SafeReposition(parent);
	}

	private void SafeReposition(Transform trans)
	{
		UIGrid component = trans.GetComponent<UIGrid>();
		if (component != null)
		{
			component.Reposition();
		}
	}

	private void RefreshSelectNumText()
	{
		GLMisc.SetText(label_syntheticCount, _itemCombineModel.CurrSelectTimes.ToString());
	}

	private void RefreshCostCoin()
	{
		if (_itemCombineModel.ItemCombineData.use_gold > 0)
		{
			GLMisc.SetActive(trans_coin, in_enable: true);
			Color color = ((_itemCombineModel.MaxGlodEnoughNum >= _itemCombineModel.CurrSelectTimes) ? Color.white : Color.red);
			GLMisc.SetText(label_coinCount, (_itemCombineModel.CurrSelectTimes * _itemCombineModel.ItemCombineData.use_gold).ToString(), color);
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(GlobalConfig.ITEM_CSV_ID_GOLD);
			GLMisc.SetUI2DSprite(sprite_coinIcon, data.Coin);
		}
		else
		{
			GLMisc.SetActive(trans_coin, in_enable: false);
		}
	}

	public void CB_ClickAddBtn()
	{
		if (_itemCombineModel.CurrSelectTimes >= _itemCombineModel.MaxSyntheticNum)
		{
			CommonUI.ShowFloatText(Localization.Get("CS_AutoExportText124"));
			return;
		}
		_itemCombineModel.CurrSelectTimes++;
		OnPressAction = CB_ClickAddBtn;
	}

	public void CB_ClickReduceBtn()
	{
		if (_itemCombineModel.CurrSelectTimes == 1)
		{
			CommonUI.ShowFloatText(Localization.Get("CS_AutoExportText125"));
			return;
		}
		_itemCombineModel.CurrSelectTimes--;
		OnPressAction = CB_ClickReduceBtn;
	}

	public void onRelease()
	{
		nextInvokeTime = 0f;
		OnPressAction = null;
	}

	private void Update()
	{
		if (OnPressAction != null)
		{
			if (nextInvokeTime == 0f)
			{
				nextInvokeTime = Time.realtimeSinceStartup + startPressTime;
			}
			else if (nextInvokeTime <= Time.realtimeSinceStartup)
			{
				OnPressAction();
				nextInvokeTime = Time.realtimeSinceStartup + pressScale;
			}
		}
	}

	public void CB_ClickMinBtn()
	{
		_itemCombineModel.CurrSelectTimes = 1;
	}

	public void CB_ClickMaxBtn()
	{
		_itemCombineModel.CurrSelectTimes = _itemCombineModel.MaxSyntheticNum;
	}

	public void CB_ClickUseBtn()
	{
		if (!_itemCombineModel.CostItemFull)
		{
			CommonUI.ShowFloatText(Localization.Get("UI_SyntheticTip1"));
			return;
		}
		if (_itemCombineModel.MaxGlodEnoughNum < _itemCombineModel.CurrSelectTimes)
		{
			CommonUI.ShowFloatText(Localization.Get("UI_SyntheticTip2"));
			return;
		}
		if (_itemCombineModel.MaxItemEnoughNum < _itemCombineModel.CurrSelectTimes)
		{
			CommonUI.ShowFloatText(Localization.Get("UI_SyntheticTip3"));
			return;
		}
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_ItemCombineTip });
	}

	public void CB_ClickClear()
	{
		_itemCombineModel.SetSureCostItem(new VecInt2[_itemCombineModel.ItemCombineData.NeedNum]);
	}

	public void CB_ClickAutoSet()
	{
		_itemCombineModel.AutoSetCostItem();
	}

	public void CB_SwitchMode()
	{
		if (!_itemCombineModel.Custom)
		{
			RefreshCustomOption();
			return;
		}
		_itemCombineModel.Custom = false;
		RefreshMode();
	}

	public void CB_SelectAttr()
	{
		RefreshCustomOption();
	}

	private void RefreshCustomOption()
	{
		if (_itemCombineModel.ItemCombineData == null || !_itemCombineModel.ItemCombineData.Flag.Equals(CombineType.Suit))
		{
			return;
		}
		string[] array = _itemCombineModel.ItemCombineData.get_items.Split(';');
		if (array.Length >= 2)
		{
			int.TryParse(array[0], out var result);
			GameData_EquipSuit data = Singleton<DataHub>.Get().GetData<GameData_EquipSuit>(result);
			if (data != null)
			{
				List<int> list = new List<int>();
				string[] array2 = data.attrMain.Split('|');
				for (int i = 0; i < array2.Length; i++)
				{
					string[] array3 = array2[i].Split(';');
					if (array3.Length >= 2)
					{
						int.TryParse(array3[0], out var result2);
						if (!list.Contains(result2))
						{
							list.Add(result2);
						}
					}
				}
				if (list.Count > 1)
				{
					_itemCombineModel.CurrSelectTimes = 1;
					GameData_Item itemData = null;
					int result3 = 0;
					GameData_ItemCombineEx data2 = Singleton<DataHub>.Get().GetData<GameData_ItemCombineEx>(_itemCombineModel.ItemCombineData.ID);
					if (data2 != null)
					{
						string[] array4 = data2.spec_use_items.Split(';');
						if (array4.Length >= 2)
						{
							int.TryParse(array4[0], out var result4);
							itemData = Singleton<DataHub>.Get().GetData<GameData_Item>(result4);
							int.TryParse(array4[1], out result3);
						}
						MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_CombineCustom });
						Singleton<SignalManager>.Get().Find<Signal_Flush_ItemCombineCustomPop_RefreshContent>()?.Invoke(itemData, result3, list);
					}
				}
				else if (list.Count == 1)
				{
					_itemCombineModel.CurrSelectTimes = 1;
					GameData_Item itemData2 = null;
					int result5 = 0;
					GameData_ItemCombineEx data3 = Singleton<DataHub>.Get().GetData<GameData_ItemCombineEx>(_itemCombineModel.ItemCombineData.ID);
					if (data3 != null)
					{
						string[] array5 = data3.spec_use_items.Split(';');
						if (array5.Length >= 2)
						{
							int.TryParse(array5[0], out var result6);
							itemData2 = Singleton<DataHub>.Get().GetData<GameData_Item>(result6);
							int.TryParse(array5[1], out result5);
						}
						MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_CombineCustomNone });
						Singleton<SignalManager>.Get().Find<Signal_Flush_ItemCombineCustomNonePop_RefreshContent>()?.Invoke(itemData2, result5, list.get_Item(0));
					}
				}
				else
				{
					CommonUI.ShowFloatText(Localization.Get("UI_ItemCombine_CanNotCustom"));
				}
			}
			else
			{
				CommonUI.ShowFloatText(Localization.Get("UI_ItemCombine_CanNotCustom"));
			}
		}
		else
		{
			CommonUI.ShowFloatText(Localization.Get("UI_ItemCombine_CanNotCustom"));
		}
	}

	private void RefreshMode()
	{
		if (_itemCombineModel.Custom)
		{
			RefreshCurrentOption();
			uiLabel_switch.text = Localization.Get("UI_ItemCombine_Normal");
			GLMisc.SetActive(uiObj_customMode, in_enable: true);
			GLMisc.SetActive(uiObj_normalMode, in_enable: false);
		}
		else
		{
			uiLabel_switch.text = Localization.Get("UI_ItemCombine_Special");
			GLMisc.SetActive(uiObj_customMode, in_enable: false);
			GLMisc.SetActive(uiObj_normalMode, in_enable: true);
		}
		GameData_ItemCombineEx gameData_ItemCombineEx = null;
		if (_itemCombineModel.ItemCombineData != null)
		{
			gameData_ItemCombineEx = Singleton<DataHub>.Get().GetData<GameData_ItemCombineEx>(_itemCombineModel.ItemCombineData.ID);
		}
		if (gameData_ItemCombineEx != null && gameData_ItemCombineEx.Flag.Equals(CombineType.Suit) && !string.IsNullOrEmpty(gameData_ItemCombineEx.spec_use_items))
		{
			GLMisc.SetActive(uiObj_switch, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(uiObj_switch, in_enable: false);
		}
	}

	private void RefreshCurrentOption()
	{
		GameData_EquipSuitMain suitMainEntry = DataMisc.GetSuitMainEntry(_itemCombineModel.CurrentEntry, 1);
		if (suitMainEntry != null)
		{
			uiLabel_currentOption.text = GLMisc.GetAttributeTitle(suitMainEntry.attrType);
		}
		else
		{
			uiLabel_currentOption.text = "--";
		}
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
