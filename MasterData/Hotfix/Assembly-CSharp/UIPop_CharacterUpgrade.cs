using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_CharacterUpgrade : UIBase
{
	[Header("升级界面")]
	public Transform trans_levelUpPanel;

	public UILabel uilabel_curLv;

	public UILabel uilabel_nextLv;

	public UIComponent_item compItem;

	public UILabel uilabel_levelNum;

	public UINode_Coin uINode_Coin;

	public UILabel uilabel_costCoin;

	public Transform trans_lv_btnGet;

	public Transform trans_lv_btnGrey;

	[Header("突破界面")]
	public Transform trasn_levelBreakPanel;

	public UILabel uilabel_curLevelLimit;

	public UILabel uilabel_nextLevelLimit;

	public UIGrid grid_breakCost;

	public UIComponent_item[] compItems = new UIComponent_item[5];

	public UILabel uilabel_breakCostCoin;

	public UINode_Coin uINode_Coin_break;

	public UILabel label_playerLevelLimit;

	public UIController uiController_break;

	public Transform trans_arrowLeft;

	public Transform trans_arrowRight;

	private Buddy _curBuddy;

	private Ctrl_CharacterUpgrade _control;

	private bool _isMax;

	private int _levelUpNum = 1;

	private int _levelUpItemNum;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_UIPop_CharacterUpgrade_InitPanel>(InitPanel);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Character_refreshUpgradeArrow>(CallBack_RefreshArrow);
		_control = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_CharacterUpgrade>();
	}

	protected override void showEndProcess(bool withAnim, Action finish)
	{
		base.showEndProcess(withAnim, finish);
		Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_ShowCharacterMiddle>()?.Invoke(isMiddle: false);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UIPop_CharacterUpgrade_InitPanel>(InitPanel);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Character_refreshUpgradeArrow>(CallBack_RefreshArrow);
	}

	public override void RequestData()
	{
		base.RequestData();
		_control.RequestData();
	}

	public override void BackRefreshUI()
	{
		base.BackRefreshUI();
		RefreshUI();
	}

	public void InitPanel(Buddy _buddy)
	{
		_curBuddy = _buddy;
		if (_curBuddy == null)
		{
			CB_BottomBack();
			return;
		}
		_levelUpNum = 1;
		RefreshUI();
	}

	public void RefreshUI()
	{
		int levelBreak = _curBuddy.LevelBreak;
		int iD = _curBuddy.ID;
		int buddyLvEdge = DataMisc.GetBuddyLvEdge(iD, levelBreak);
		int level = _curBuddy.Level;
		_isMax = false;
		if (level < buddyLvEdge)
		{
			RefreshLevelUpPanel();
		}
		else if (DataMisc.GetCharacterLvBreak(iD, levelBreak + 1) != null)
		{
			RefreshLevelBreakPanel();
		}
		else
		{
			closeMe();
		}
	}

	public void RefreshLevelUpPanel()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CharacterUpgradeTitle", PrefabName);
		GLMisc.SetActive(trans_levelUpPanel, in_enable: true);
		GLMisc.SetActive(trasn_levelBreakPanel, in_enable: false);
		int level = _curBuddy.Level;
		GLMisc.SetText(uilabel_curLv, level.ToString());
		RefreshNextLevel();
	}

	public void RefreshNextLevel()
	{
		int iD = _curBuddy.ID;
		int level = _curBuddy.Level;
		int endLevel = level + _levelUpNum;
		GLMisc.SetText(uilabel_nextLv, endLevel.ToString());
		GLMisc.SetText(uilabel_levelNum, "+ " + _levelUpNum);
		GameData_Item levelUpItem = GetLevelUpCostItem();
		if (levelUpItem != null)
		{
			int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(levelUpItem.ID);
			int exp = _curBuddy.Exp;
			int num = DataMisc.GetBetweenLevelExp(iD, level, endLevel) - exp;
			int itemEffectValue = DataMisc.GetItemEffectValue(levelUpItem.ID);
			_levelUpItemNum = (int)MathF.Ceiling((float)num / (float)itemEffectValue);
			compItem.RefreshData(levelUpItem, (GameObject obj) =>
			{
				CommonUI.ShowCommonItemTips(levelUpItem);
			});
			compItem.RefreshColorCount(itemNumber, _levelUpItemNum);
			compItem.SetOffset(enabled: true);
			int itemNumber2 = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(2);
			int num2 = Convert.ToInt32((float)num * GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_EXP_CONVERT_GOLD_CHARACTER));
			if (itemNumber2 >= num2)
			{
				GLMisc.SetText(uilabel_costCoin, GLMisc.DealItemNum(num2));
			}
			else
			{
				GLMisc.SetText(uilabel_costCoin, CommonColor.WRed(GLMisc.DealItemNum(num2)));
			}
			uINode_Coin.RefreshCoin(2);
			bool flag = itemNumber >= _levelUpItemNum && itemNumber2 >= num2;
			GLMisc.SetActive(trans_lv_btnGrey, !flag);
			GLMisc.SetActive(trans_lv_btnGet, flag);
		}
	}

	public void ClickUseBtn_LevelUp()
	{
		if (_curBuddy == null)
		{
			return;
		}
		if (_isMax)
		{
			CommonUI.ShowFloatText(GLMisc.StringText(Localization.Get("CS_AutoExportText123")));
			return;
		}
		List<VecLongInt> list = new List<VecLongInt>();
		GameData_Item levelUpCostItem = GetLevelUpCostItem();
		if (levelUpCostItem == null)
		{
			return;
		}
		long itemUid = DataMisc.GetItemUid(levelUpCostItem.ID);
		if (itemUid != 0L)
		{
			list.Add(new VecLongInt(itemUid, _levelUpItemNum));
			if (_control != null)
			{
				_control.RP_Proto__upgradeBuddylv(_curBuddy.ID, list);
			}
		}
	}

	public void ClickAddBtn()
	{
		if (_curBuddy != null && CheckItemEnoughToLvUp(_curBuddy.Level + 1, showTips: true))
		{
			int buddyLvEdge = DataMisc.GetBuddyLvEdge(_curBuddy.ID, _curBuddy.LevelBreak);
			if (_curBuddy.Level + _levelUpNum < buddyLvEdge && CheckItemEnoughToLvUp(_curBuddy.Level + _levelUpNum + 1))
			{
				_levelUpNum++;
				RefreshNextLevel();
			}
			else
			{
				CommonUI.ShowFloatText(Localization.Get("CS_AutoExportText124"));
			}
		}
	}

	public void ClickReduceBtn()
	{
		if (_levelUpNum > 1)
		{
			_levelUpNum--;
			RefreshNextLevel();
		}
		else
		{
			CommonUI.ShowFloatText(Localization.Get("CS_AutoExportText125"));
		}
	}

	public void ClickMinBtn()
	{
		if (_levelUpNum > 1)
		{
			_levelUpNum = 1;
			RefreshNextLevel();
		}
	}

	public void ClickMaxBtn()
	{
		if (_curBuddy != null && CheckItemEnoughToLvUp(_curBuddy.Level + 1))
		{
			int buddyLvEdge = DataMisc.GetBuddyLvEdge(_curBuddy.ID, _curBuddy.LevelBreak);
			if (_curBuddy.Level + _levelUpNum < buddyLvEdge && CheckItemEnoughToLvUp(_curBuddy.Level + _levelUpNum + 1))
			{
				_levelUpNum = GetMaxUpLevel();
				RefreshNextLevel();
			}
		}
	}

	public void CallBack_ClickLevelUpItem()
	{
		CommonUI.ShowCommonItemTips(GetLevelUpCostItem());
	}

	public void RefreshLevelBreakPanel()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CharacterBreakTitle", PrefabName);
		GLMisc.SetActive(trans_levelUpPanel, in_enable: false);
		GLMisc.SetActive(trasn_levelBreakPanel, in_enable: true);
		int iD = _curBuddy.ID;
		int levelBreak = _curBuddy.LevelBreak;
		GameData_CharacterLevelBreak characterLvBreak = DataMisc.GetCharacterLvBreak(iD, levelBreak + 1);
		GameData_CharacterLevelBreak characterLvBreak2 = DataMisc.GetCharacterLvBreak(iD, levelBreak);
		if (characterLvBreak == null || characterLvBreak2 == null)
		{
			return;
		}
		GLMisc.SetText(uilabel_curLevelLimit, characterLvBreak2.levelLimit.ToString());
		GLMisc.SetText(uilabel_nextLevelLimit, characterLvBreak.levelLimit.ToString());
		bool flag = true;
		List<ItemData> haveItemList_LvBreak = GetHaveItemList_LvBreak(characterLvBreak2);
		uINode_Coin_break.RefreshCoin(2);
		GLMisc.HideAllChild(grid_breakCost.transform);
		for (int i = 0; i < haveItemList_LvBreak.Count; i++)
		{
			if (i >= compItems.Length)
			{
				continue;
			}
			ItemData itemData = haveItemList_LvBreak.get_Item(i);
			int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(itemData.itemId);
			if (itemData.itemId == 2)
			{
				string text = ((itemNumber < itemData.itemNum) ? CommonColor.WRed(GLMisc.DealItemNum(itemData.itemNum)) : GLMisc.DealItemNum(itemData.itemNum));
				GLMisc.SetText(uilabel_breakCostCoin, text);
				if (itemNumber < itemData.itemNum)
				{
					flag = false;
				}
				continue;
			}
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(itemData.itemId);
			if (data != null)
			{
				GLMisc.SetActive(compItems[i], in_enable: true);
				compItems[i].RefreshData(data, (GameObject obj) =>
				{
					CommonUI.ShowCommonItemTips(data);
				});
				compItems[i].RefreshColorCount(itemNumber, itemData.itemNum);
				if (itemNumber < itemData.itemNum)
				{
					flag = false;
				}
				compItems[i].SetOffset(enabled: true);
			}
		}
		grid_breakCost.Reposition();
		if (Singleton<PlayerManager>.Get().Master.Level < characterLvBreak2.playerLevel)
		{
			uiController_break.Switch(2);
			GLMisc.SetText(label_playerLevelLimit, GLMisc.StringText("UI_Break_PlayerLevel", characterLvBreak2.playerLevel.ToString()));
		}
		else if (flag)
		{
			uiController_break.Switch(0);
		}
		else
		{
			uiController_break.Switch(1);
		}
	}

	public void ClickUseBtn_LevelBreak()
	{
		if (_curBuddy != null && _control != null)
		{
			_control.RP_Proto__breakBuddylv(_curBuddy.ID);
		}
	}

	private void CallBack_RefreshArrow(int index)
	{
		GLMisc.SetActive(trans_arrowLeft, index != -1);
		GLMisc.SetActive(trans_arrowRight, index != 1);
	}

	public void CB_ClickLeftBtn()
	{
		_control.RP_SwitchBuddy(-1);
	}

	public void CB_ClickRightBtn()
	{
		_control.RP_SwitchBuddy(1);
	}

	private bool CheckItemEnoughToLvUp(int nextLv, bool showTips = false)
	{
		int iD = _curBuddy.ID;
		int level = _curBuddy.Level;
		int exp = _curBuddy.Exp;
		GameData_Item levelUpCostItem = GetLevelUpCostItem();
		if (levelUpCostItem == null)
		{
			return false;
		}
		int num = DataMisc.GetBetweenLevelExp(iD, level, nextLv) - exp;
		int itemEffectValue = DataMisc.GetItemEffectValue(levelUpCostItem.ID);
		int num2 = (int)MathF.Ceiling((float)num / (float)itemEffectValue);
		if (Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(levelUpCostItem.ID) < num2)
		{
			if (showTips)
			{
				CommonUI.ShowFloatText(Localization.Get("CS_AutoExportText126"));
			}
			return false;
		}
		int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(2);
		int num3 = Convert.ToInt32((float)num * GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_EXP_CONVERT_GOLD_CHARACTER));
		if (itemNumber < num3)
		{
			if (showTips)
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UIPop_CharacterUpgradeText3"));
			}
			return false;
		}
		return true;
	}

	private List<ItemData> GetHaveItemList_LvBreak(GameData_CharacterLevelBreak breakData)
	{
		List<ItemData> result = new List<ItemData>();
		if (breakData != null)
		{
			result = GLMisc.ParseItemListFromStr_noCache(breakData.breakItem);
		}
		return result;
	}

	private GameData_Item GetLevelUpCostItem()
	{
		if (DataMisc.ListExpItem != null)
		{
			return DataMisc.ListExpItem.get_Item(0);
		}
		return null;
	}

	private int GetMaxUpLevel()
	{
		int iD = _curBuddy.ID;
		int level = _curBuddy.Level;
		int exp = _curBuddy.Exp;
		GameData_Item levelUpCostItem = GetLevelUpCostItem();
		if (levelUpCostItem == null)
		{
			return 1;
		}
		int itemEffectValue = DataMisc.GetItemEffectValue(levelUpCostItem.ID);
		int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(levelUpCostItem.ID);
		int num = itemEffectValue * itemNumber + exp;
		int num2 = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(2);
		int buddyLvEdge = DataMisc.GetBuddyLvEdge(_curBuddy.ID, _curBuddy.LevelBreak);
		int num3 = 0;
		for (int i = level; i < buddyLvEdge; i++)
		{
			int betweenLevelExp = DataMisc.GetBetweenLevelExp(iD, i, i + 1);
			MathF.Ceiling((float)betweenLevelExp / (float)itemEffectValue);
			int num4 = Convert.ToInt32((float)betweenLevelExp * GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_EXP_CONVERT_GOLD_CHARACTER));
			if (num < betweenLevelExp || num2 < num4)
			{
				break;
			}
			num -= betweenLevelExp;
			num2 -= num4;
			num3++;
		}
		return num3;
	}

	public void BackHome()
	{
		CB_BottomHome();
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
