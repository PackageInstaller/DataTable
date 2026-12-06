using System;
using System.Collections.Generic;
using Framework.Data;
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

public class UIPop_WeaponUpgrade : UIBase
{
	[Header("升级界面")]
	public Transform trans_levelUpPanel;

	public Transform trans_itemList;

	public Transform trans_itemChild;

	public Transform trans_arrow;

	public Transform trans_lv_btnGet;

	public Transform trans_lv_btnGrey;

	public UILabel uilabel_addExp;

	public UILabel uilabel_curExp;

	public UILabel uilabel_currLevel;

	public UILabel uilabel_nextLevel;

	public UILabel uilabel_maxItemCount;

	public UILabel uilabel_selecetNum;

	public UILabel uilabel_noItem;

	public UILabel uilabel_costCoin;

	public UI2DSprite sprite_coin;

	public UI2DSprite sprite_expGreen;

	public UI2DSprite sprite_expOrange;

	public UISlider slider_itemCount;

	public UIGrid grid_levelUpCost;

	private Transform _selectItem;

	private ItemData _selectItemData;

	private int _selectItemNum;

	private int _maxSelectItemCount = 99999999;

	private bool _isMax;

	[Header("突破界面")]
	public Transform trasn_levelBreakPanel;

	public UILabel uilabel_LevelLimit;

	public Transform trans_lu_AttrList;

	public Transform trans_attrItem;

	public Transform trans_breakConsume;

	public Transform trans_lb_btnGet;

	public Transform trans_lb_btnGrey;

	public UIGrid grid_breakCost;

	private List<GameObject> itemObjList = new List<GameObject>();

	private ProtoData_Item _currWeapon;

	private int weaponcItemId;

	private Ctrl_EquipUpgrade _ctrl_upgrade;

	public override void Init()
	{
		base.Init();
		GLMisc.SetActive(trans_itemChild, in_enable: false);
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(2);
		sprite_coin.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data.icon);
		Singleton<SignalManager>.Get().Subscribe<Signal_UIPop_WeaponUpgrade_InitPanel>(InitPanel);
		_ctrl_upgrade = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_EquipUpgrade>();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UIPop_WeaponUpgrade_InitPanel>(InitPanel);
	}

	public void InitPanel(long weaponId)
	{
		_currWeapon = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(weaponId);
		if (_currWeapon == null)
		{
			CB_BottomBack();
			return;
		}
		weaponcItemId = _currWeapon.cItemId;
		RefreshUI();
	}

	public void RefreshUI()
	{
		int level_break = _currWeapon.level_break;
		int equipLvEdge = DataMisc.GetEquipLvEdge(weaponcItemId, level_break);
		int level = _currWeapon.level;
		_isMax = false;
		if (level < equipLvEdge)
		{
			RefreshLevelUpPanel();
			return;
		}
		if (DataMisc.GetEquipLevelLimit(weaponcItemId, level_break + 1) != null)
		{
			RefreshLevelBreakPanel();
			return;
		}
		_isMax = true;
		RefreshLevelUpPanel();
	}

	public void RefreshLevelUpPanel()
	{
		GLMisc.SetActive(trans_levelUpPanel, in_enable: true);
		GLMisc.SetActive(trasn_levelBreakPanel, in_enable: false);
		int level = _currWeapon.level;
		GLMisc.SetText(uilabel_currLevel, level.ToString());
		int realMaxExp = GetRealMaxExp(weaponcItemId, level);
		int curexp = _currWeapon.curexp;
		GLMisc.SetText(uilabel_curExp, curexp + "/" + realMaxExp);
		sprite_expOrange.fillAmount = (float)curexp / (float)realMaxExp;
		SelectDefalutItem();
		RefreshNextLevel();
		RefreshCostItem();
	}

	public void RefreshLevelMaxPanel()
	{
		GLMisc.SetText(uilabel_currLevel, "MAX");
		GLMisc.SetText(uilabel_curExp, string.Empty);
		GLMisc.SetText(uilabel_addExp, string.Empty);
		GLMisc.SetText(uilabel_nextLevel, string.Empty);
		GLMisc.SetText(uilabel_costCoin, "0");
		GLMisc.SetText(uilabel_maxItemCount, "/" + _selectItemData.itemNum);
		GLMisc.SetActive(trans_arrow, in_enable: false);
		GLMisc.SetActive(trans_lv_btnGrey, in_enable: true);
		GLMisc.SetActive(trans_lv_btnGet, in_enable: false);
		sprite_expOrange.fillAmount = 1f;
	}

	public void RefreshNextLevel()
	{
		if (_currWeapon == null)
		{
			return;
		}
		int level = _currWeapon.level;
		int curexp = _currWeapon.curexp;
		int num = DataMisc.GetItemEffectValue(_selectItemData.itemId) * _selectItemNum;
		if (_selectItemNum == 0)
		{
			GLMisc.SetText(uilabel_selecetNum, CommonColor.WRed(_selectItemNum));
		}
		else
		{
			GLMisc.SetText(uilabel_selecetNum, _selectItemNum.ToString());
		}
		if (_isMax)
		{
			RefreshLevelMaxPanel();
			return;
		}
		if (num == 0)
		{
			GLMisc.SetText(uilabel_addExp, string.Empty);
		}
		else
		{
			GLMisc.SetText(uilabel_addExp, num.ToString());
		}
		GLMisc.SetText(uilabel_maxItemCount, "/" + _selectItemData.itemNum);
		int equipLv = DataMisc.GetEquipLv(weaponcItemId, level, curexp + num);
		if (equipLv > level)
		{
			GameData_EquipLevelBreak equipLevelLimit = DataMisc.GetEquipLevelLimit(weaponcItemId, _currWeapon.level_break);
			equipLv = ((equipLv >= equipLevelLimit.levelLimit) ? equipLevelLimit.levelLimit : equipLv);
			GLMisc.SetText(uilabel_nextLevel, equipLv.ToString());
			GLMisc.SetActive(trans_arrow, in_enable: true);
		}
		else
		{
			GLMisc.SetText(uilabel_nextLevel, string.Empty);
			GLMisc.SetActive(trans_arrow, in_enable: false);
		}
		int realMaxExp = GetRealMaxExp(weaponcItemId, level);
		sprite_expGreen.fillAmount = (float)(curexp + num) / (float)realMaxExp;
		bool flag = true;
		ItemData costItem = GetCostItem();
		if (costItem.itemId != 0)
		{
			int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(costItem.itemId);
			int num2 = costItem.itemNum * _selectItemNum;
			if (itemNumber >= num2)
			{
				GLMisc.SetText(uilabel_costCoin, num2.ToString());
			}
			else
			{
				flag = false;
				GLMisc.SetText(uilabel_costCoin, CommonColor.WRed(num2));
			}
		}
		else
		{
			GLMisc.SetText(uilabel_costCoin, "0");
		}
		GLMisc.SetActive(trans_lv_btnGrey, !flag);
		GLMisc.SetActive(trans_lv_btnGet, flag);
	}

	public void RefreshCostItem()
	{
		ReleaseItems();
		GLMisc.HideAllChild(trans_itemList);
		List<ItemData> haveItemList_LvUp = GetHaveItemList_LvUp();
		int num = Math.Min(3, haveItemList_LvUp.Count);
		for (int i = 0; i < num; i++)
		{
			Transform item = GLMisc.GetChild(trans_itemList, i.ToString()) ?? GLMisc.Clone(trans_itemChild, trans_itemList, i.ToString());
			if (!(item != null))
			{
				continue;
			}
			GLMisc.SetActive(item, in_enable: true);
			ItemData itemData = haveItemList_LvUp.get_Item(i);
			GameObject gameObject = GLMisc.CreateItem(itemData, GLMisc.GetChild(item, "Icon"), (GameObject obj) =>
			{
				if (_isMax)
				{
					CommonUI.ShowFloatText(GLMisc.StringText(Localization.Get("CS_AutoExportText131")));
				}
				else
				{
					SelectItem(itemData, item);
				}
			});
			if (gameObject != null)
			{
				itemObjList.Add(gameObject);
			}
			if (_selectItemData.itemUid == itemData.itemUid)
			{
				_selectItem = item;
				GLMisc.SetActive(item, "spriteMask", in_enable: true);
			}
			else
			{
				GLMisc.SetActive(item, "spriteMask", in_enable: false);
			}
		}
		grid_levelUpCost.Reposition();
		if (haveItemList_LvUp.Count == 0)
		{
			GLMisc.SetActive(uilabel_noItem, in_enable: true);
			GLMisc.SetActive(trans_lv_btnGet, in_enable: false);
			GLMisc.SetActive(trans_lv_btnGrey, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(uilabel_noItem, in_enable: false);
			GLMisc.SetActive(trans_lv_btnGet, in_enable: true);
			GLMisc.SetActive(trans_lv_btnGrey, in_enable: false);
		}
	}

	private void SelectItem(ItemData itemData, Transform selectItem)
	{
		if (_selectItemData.itemId == itemData.itemId)
		{
			CommonUI.ShowItemTips(_selectItemData.itemId);
			return;
		}
		_selectItemData = itemData;
		if (_selectItem != null)
		{
			GLMisc.SetActive(_selectItem, "spriteMask", in_enable: false);
		}
		_selectItem = selectItem;
		SetSliderValue(1, notify: false);
		GLMisc.SetActive(_selectItem, "spriteMask", in_enable: true);
		RefreshNextLevel();
		RefreshMaxSelectItemCount();
	}

	private void SelectDefalutItem()
	{
		if (_isMax)
		{
			_selectItemData = default;
			SetSliderValue(0, notify: false);
			return;
		}
		List<ItemData> haveItemList_LvUp = GetHaveItemList_LvUp();
		if (_selectItemData.itemUid != 0L)
		{
			int num = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(_selectItemData.itemId);
			if (num == 0)
			{
				if (haveItemList_LvUp.Count > 0)
				{
					ItemData selectItemData = haveItemList_LvUp.get_Item(haveItemList_LvUp.Count - 1);
					_selectItemData = selectItemData;
					num = _selectItemData.itemNum;
				}
				else
				{
					_selectItemData = default;
					SetSliderValue(0, notify: false);
				}
			}
			if (_selectItemNum > num)
			{
				SetSliderValue(num, notify: false);
			}
			_selectItemData.itemNum = num;
		}
		else if (haveItemList_LvUp.Count > 0)
		{
			ItemData selectItemData2 = haveItemList_LvUp.get_Item(haveItemList_LvUp.Count - 1);
			_selectItemData = selectItemData2;
			SetSliderValue(1, notify: false);
		}
		RefreshMaxSelectItemCount();
	}

	public void RefreshLevelBreakPanel()
	{
		GLMisc.SetActive(trans_levelUpPanel, in_enable: false);
		GLMisc.SetActive(trasn_levelBreakPanel, in_enable: true);
		int level_break = _currWeapon.level_break;
		GameData_EquipLevelBreak equipLevelLimit = DataMisc.GetEquipLevelLimit(weaponcItemId, level_break + 1);
		GameData_EquipLevelBreak equipLevelLimit2 = DataMisc.GetEquipLevelLimit(weaponcItemId, level_break);
		GLMisc.SetText(uilabel_LevelLimit, equipLevelLimit.levelLimit.ToString());
		CharacterAttribute weaponBreakAttribute = Singleton<EquipManager>.Get().GetWeaponBreakAttribute(weaponcItemId, level_break + 1);
		CharacterAttribute weaponBreakAttribute2 = Singleton<EquipManager>.Get().GetWeaponBreakAttribute(weaponcItemId, level_break);
		List<VecInt2> attrValueList = DataMisc.GetAttrValueList(weaponBreakAttribute);
		GLMisc.HideAllChild(trans_lu_AttrList);
		for (int i = 0; i < attrValueList.Count; i++)
		{
			VecInt2 vecInt = attrValueList.get_Item(i);
			Transform childWithClone = GLMisc.GetChildWithClone(trans_lu_AttrList, i.ToString(), trans_attrItem);
			if (childWithClone != null)
			{
				int x = vecInt.x;
				int y = vecInt.y;
				int num = weaponBreakAttribute2.Get((CharacterAttribKey)x);
				GLMisc.SetText(childWithClone, "label_title", GLMisc.GetAttributeTitle(x));
				GLMisc.SetText(childWithClone, "label_before", GLMisc.GetAttributeValueText(x, num));
				UILabel uILabel = GLMisc.GetUILabel(childWithClone, "label_after");
				string attributeValueText = GLMisc.GetAttributeValueText(x, y);
				if (y > num)
				{
					uILabel.color = GLMisc.Color(208, 255, 149);
				}
				else
				{
					uILabel.color = GLMisc.Color(0, 0, 0);
				}
				GLMisc.SetText(uILabel, attributeValueText);
			}
		}
		ReleaseItems();
		bool flag = true;
		if (equipLevelLimit2 != null)
		{
			List<ItemData> haveItemList_LvBreak = GetHaveItemList_LvBreak(equipLevelLimit2);
			for (int j = 0; j < haveItemList_LvBreak.Count; j++)
			{
				ItemData itemData = haveItemList_LvBreak.get_Item(j);
				GameObject gameObject = GLMisc.CreateItem(itemData, trans_breakConsume, (GameObject obj) =>
				{
					CommonUI.ShowItemTips(itemData.itemId);
				});
				if (gameObject != null)
				{
					if (Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(itemData.itemId) < itemData.itemNum)
					{
						flag = false;
						GLMisc.SetText(gameObject.transform, "ItemNode/Overlap/labelOverlap", CommonColor.WRed(itemData.itemNum.ToString()));
					}
					itemObjList.Add(gameObject);
				}
			}
			grid_breakCost.Reposition();
		}
		GLMisc.SetActive(trans_lb_btnGrey, !flag);
		GLMisc.SetActive(trans_lb_btnGet, flag);
	}

	public void OnItemCountSliderValueChange()
	{
		int num = Mathf.FloorToInt((float)_selectItemData.itemNum * slider_itemCount.value);
		if (num < 0)
		{
			num = 0;
		}
		SetSliderValue(num, notify: false);
		RefreshNextLevel();
	}

	public void ClickUseBtn_LevelUp()
	{
		if (_isMax)
		{
			CommonUI.ShowFloatText(GLMisc.StringText(Localization.Get("CS_AutoExportText131")));
			return;
		}
		if (_selectItemNum <= 0)
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_SelectCostTip"));
			return;
		}
		int num = GetCostItem().itemNum * _selectItemNum;
		int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(2);
		if (num > itemNumber)
		{
			CommonUI.ShowFloatText(GLMisc.StringText(Localization.Get("CS_AutoExportText133")));
			return;
		}
		List<VecLongInt> list = new List<VecLongInt>();
		list.Add(new VecLongInt(_selectItemData.itemUid, _selectItemNum));
		_ctrl_upgrade.RP_UpgradeEquipLevel(_currWeapon.itemId, list);
	}

	public void ClickAddBtn()
	{
		if (_selectItemNum < _selectItemData.itemNum)
		{
			_selectItemNum++;
			SetSliderValue(_selectItemNum, notify: false);
			RefreshNextLevel();
		}
	}

	public void ClickReduceBtn()
	{
		if (_selectItemNum > 0)
		{
			_selectItemNum--;
			SetSliderValue(_selectItemNum, notify: false);
			RefreshNextLevel();
		}
	}

	private void SetSliderValue(int newItemNum, bool notify = true)
	{
		if (_maxSelectItemCount < newItemNum)
		{
			_selectItemNum = _maxSelectItemCount;
			CommonUI.ShowFloatText(Localization.Get("CS_AutoExportText134"));
		}
		else
		{
			_selectItemNum = newItemNum;
		}
		slider_itemCount.Set((float)_selectItemNum / (float)_selectItemData.itemNum, notify);
	}

	public void ClickUseBtn_LevelBreak()
	{
		GameData_EquipLevelBreak equipLevelLimit = DataMisc.GetEquipLevelLimit(weaponcItemId, _currWeapon.level_break);
		if (equipLevelLimit != null)
		{
			List<ItemData> haveItemList_LvBreak = GetHaveItemList_LvBreak(equipLevelLimit);
			for (int i = 0; i < haveItemList_LvBreak.Count; i++)
			{
				ItemData itemData = haveItemList_LvBreak.get_Item(i);
				if (Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(itemData.itemId) < itemData.itemNum)
				{
					if (itemData.itemId == 2)
					{
						CommonUI.ShowFloatText(Localization.Get("CS_AutoExportText133"));
					}
					else
					{
						CommonUI.ShowFloatText(Localization.Get("CS_AutoExportText136"));
					}
					return;
				}
			}
		}
		_ctrl_upgrade.RP_EquipLevelBreak(_currWeapon.itemId);
	}

	private List<ItemData> GetHaveItemList_LvUp()
	{
		List<GameData_Item> itemsByType = DataMisc.GetItemsByType(22);
		List<ItemData> list = new List<ItemData>();
		for (int i = 0; i < itemsByType.Count; i++)
		{
			int iD = itemsByType.get_Item(i).ID;
			List<ProtoData_Item> itemList = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemList(iD);
			for (int j = 0; j < itemList.Count; j++)
			{
				ProtoData_Item protoData_Item = itemList.get_Item(j);
				list.Add(new ItemData
				{
					itemId = protoData_Item.cItemId,
					itemNum = protoData_Item.itemNum,
					itemUid = protoData_Item.itemId
				});
			}
		}
		return list;
	}

	private List<ItemData> GetHaveItemList_LvBreak(GameData_EquipLevelBreak breakData)
	{
		List<ItemData> result = new List<ItemData>();
		if (breakData != null)
		{
			result = GLMisc.ParseItemListFromStr_noCache(breakData.useItem);
		}
		return result;
	}

	private ItemData GetCostItem()
	{
		List<ItemData> itemUseCostItems = DataMisc.GetItemUseCostItems(_selectItemData.itemId);
		if (itemUseCostItems.Count > 0)
		{
			return itemUseCostItems.get_Item(0);
		}
		return default;
	}

	private int GetRealMaxExp(int weaponcItemId, int level)
	{
		return DataMisc.GetEquipLevelData(weaponcItemId, level)?.needExp ?? 0;
	}

	private void RefreshMaxSelectItemCount()
	{
		int levelLimit = DataMisc.GetEquipLevelLimit(weaponcItemId, _currWeapon.level_break).levelLimit;
		int num = DataMisc.GetBetweenEquipLevelExp(weaponcItemId, _currWeapon.level, levelLimit) - _currWeapon.curexp;
		if (_selectItemData.itemId != 0)
		{
			int num2 = (int)MathF.Max(1f, DataMisc.GetItemEffectValue(_selectItemData.itemId));
			int maxSelectItemCount = (int)Mathf.Ceil((float)num / (float)num2);
			_maxSelectItemCount = maxSelectItemCount;
		}
	}

	private void ReleaseItems()
	{
		for (int i = 0; i < itemObjList.Count; i++)
		{
			GLMisc.ReleaseItem(itemObjList.get_Item(i));
		}
		itemObjList.Clear();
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
