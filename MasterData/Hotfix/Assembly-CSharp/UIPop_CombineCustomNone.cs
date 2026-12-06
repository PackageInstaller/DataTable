using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_CombineCustomNone : UIBase
{
	public GameObject uiObj_suit;

	public UIComponent_item uiComp_suit;

	public UILabel uiLabel_count;

	public UILabel uiLabel_tip;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ItemCombineCustomNonePop_RefreshContent>(CallBack_RefreshContent);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ItemCombineCustomNonePop_RefreshContent>(CallBack_RefreshContent);
	}

	private void CallBack_RefreshContent(GameData_Item itemData, int count, int entryId)
	{
		GameData_EquipSuitMain suitMainEntry = DataMisc.GetSuitMainEntry(entryId, 1);
		if (itemData != null)
		{
			GLMisc.SetActive(uiObj_suit, in_enable: true);
			uiComp_suit.RefreshData(itemData, (GameObject obj) =>
			{
				CommonUI.ShowCommonItemTips(itemData);
			});
			int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(itemData.ID);
			if (itemNumber >= count)
			{
				uiLabel_count.text = $"{itemNumber}/{count}";
			}
			else
			{
				uiLabel_count.text = $"[FF0000]{itemNumber}[-]/{count}";
			}
			if (suitMainEntry != null)
			{
				uiLabel_tip.text = string.Format(Localization.Get("UI_ItemCombine_OptionNoneTip2"), GLMisc.GetAttributeTitle(suitMainEntry.attrType), itemData.name);
			}
			else
			{
				uiLabel_tip.text = string.Format(Localization.Get("UI_ItemCombine_OptionNoneTip2"), "--", itemData.name);
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_suit, in_enable: false);
			if (suitMainEntry != null)
			{
				uiLabel_tip.text = string.Format(Localization.Get("UI_ItemCombine_OptionNoneTip"), GLMisc.GetAttributeTitle(suitMainEntry.attrType));
			}
			else
			{
				uiLabel_tip.text = string.Format(Localization.Get("UI_ItemCombine_OptionNoneTip"), "--");
			}
		}
	}
}
