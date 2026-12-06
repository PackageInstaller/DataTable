using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIPop_CombineCustom : UIBase
{
	public GameObject uiObj_suit;

	public UIComponent_item uiComp_suit;

	public UILabel uiLabel_count;

	public UILabel uiLabel_tip;

	public UI2DSprite uiSprite_confirm;

	public BoxCollider uiCollider_confirm;

	public UINode_attrOption uiNode_inst;

	public UIGrid uiGrid_option;

	private List<UINode_attrOption> _listOption = new List<UINode_attrOption>();

	private int _select;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ItemCombineCustomPop_RefreshContent>(CallBack_RefreshContent);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ItemCombineCustomPop_RefreshSelect>(CallBack_RefreshSelect);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ItemCombineCustomPop_RefreshContent>(CallBack_RefreshContent);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ItemCombineCustomPop_RefreshSelect>(CallBack_RefreshSelect);
		for (int i = 0; i < _listOption.Count; i++)
		{
			Object.Destroy(_listOption.get_Item(i).gameObject);
		}
		_listOption.Clear();
	}

	public void CB_Cancel()
	{
		CB_BottomBack();
	}

	public void CB_Confirm()
	{
		Singleton<SignalManager>.Get().Find<Signal_ItemCombineCustom_ConfirmCustomSelect>()?.Invoke(_select);
		CB_BottomBack();
	}

	private void CallBack_RefreshContent(GameData_Item itemData, int count, List<int> listEntry)
	{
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
			uiLabel_tip.text = string.Format(Localization.Get("UI_ItemCombine_OptionTip"), itemData.name);
		}
		else
		{
			GLMisc.SetActive(uiObj_suit, in_enable: false);
		}
		if (listEntry != null)
		{
			if (_listOption.Count < listEntry.Count)
			{
				for (int num = 0; num < listEntry.Count; num++)
				{
					if (num < _listOption.Count)
					{
						UINode_attrOption uINode_attrOption = _listOption.get_Item(num);
						uINode_attrOption.RefreshData(listEntry.get_Item(num));
						GLMisc.SetActive(uINode_attrOption.gameObject, in_enable: true);
					}
					else
					{
						UINode_attrOption uINode_attrOption2 = Object.Instantiate(uiNode_inst, uiGrid_option.transform);
						uINode_attrOption2.RefreshData(listEntry.get_Item(num));
						GLMisc.SetActive(uINode_attrOption2.gameObject, in_enable: true);
						_listOption.Add(uINode_attrOption2);
					}
				}
			}
			else
			{
				for (int num2 = 0; num2 < _listOption.Count; num2++)
				{
					UINode_attrOption uINode_attrOption3 = _listOption.get_Item(num2);
					if (num2 < listEntry.Count)
					{
						uINode_attrOption3.RefreshData(listEntry.get_Item(num2));
						GLMisc.SetActive(uINode_attrOption3.gameObject, in_enable: true);
					}
					else
					{
						GLMisc.SetActive(uINode_attrOption3.gameObject, in_enable: false);
					}
				}
			}
		}
		else
		{
			for (int num3 = 0; num3 < _listOption.Count; num3++)
			{
				GLMisc.SetActive(_listOption.get_Item(num3).gameObject, in_enable: false);
			}
		}
		uiGrid_option.Reposition();
		CallBack_RefreshSelect(_select);
	}

	private void CallBack_RefreshSelect(int entry)
	{
		_select = entry;
		for (int i = 0; i < _listOption.Count; i++)
		{
			if (GLMisc.GetActive(_listOption.get_Item(i).gameObject))
			{
				_listOption.get_Item(i).RefreshSelect(_select);
			}
		}
		RefreshConfirmButton();
	}

	private void RefreshConfirmButton()
	{
		if (_select > 0)
		{
			GLMisc.SetSpriteGray(uiSprite_confirm.gameObject, in_gray: false);
			uiCollider_confirm.enabled = true;
		}
		else
		{
			GLMisc.SetSpriteGray(uiSprite_confirm.gameObject, in_gray: true);
			uiCollider_confirm.enabled = false;
		}
	}
}
