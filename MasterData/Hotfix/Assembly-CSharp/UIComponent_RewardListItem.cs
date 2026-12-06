using System;
using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIComponent_RewardListItem : MonoBehaviour
{
	public Transform trans_item;

	public Transform trans_first;

	public UIWidget uiWidget_content;

	[Header("动画")]
	public Animation anim;

	public GameObject uiObj_effect;

	private UIComponent_item compItem;

	private Action _leaveAction;

	public int cItemId;

	private void Awake()
	{
		compItem = GLMisc.GetUIComponent<UIComponent_item>(Name_UIComponent.UIComponent_item, trans_item);
	}

	public void RefreshData(CompItemData compItemData, int rewardType, Action action = null)
	{
		if (compItemData.Valid())
		{
			cItemId = compItemData.Item.ID;
			_leaveAction = action;
			compItem.RefreshData(compItemData, (GameObject obj) =>
			{
				CommonUI.ShowCommonItemTips(compItemData.Proto, _leaveAction, TipsType.RewardGet);
			});
			compItem.RefreshLock();
			GLMisc.SetActive(trans_first, rewardType == 1);
		}
	}

	public void PlayShowAnim()
	{
		anim.Play("UIComponent_RewardItem_Appear");
		CommonEffect commonEffect = GLMisc.PlayUIEffect("eff_UI_RewardList_Appear", gameObject.transform);
		if (commonEffect != null)
		{
			Misc.SetLayer(commonEffect.gameObject, 7);
		}
		DynamicEffectLayer dynamicEffectLayer = commonEffect.gameObject.SafeAddComponent<DynamicEffectLayer>();
		if (dynamicEffectLayer != null)
		{
			dynamicEffectLayer.SetFirstParentPanel();
			dynamicEffectLayer._dynamicOrder = 1;
		}
	}

	public void PlayFragmentConvertEffect(UIPanel uIPanel)
	{
		compItem.PlayFragmentConvertEffect(uIPanel);
	}

	public void RefreshCount(int count)
	{
		compItem.RefreshCount(count);
	}

	public void PlayFragmentAppearEffect(UIPanel uIPanel)
	{
		compItem.PlayFragmentAppearEffect(uIPanel);
	}

	public void RefreshExtra(bool extra)
	{
		compItem.SetExtra(extra);
	}

	public void SetVisible(bool enabled)
	{
		if (enabled)
		{
			uiWidget_content.alpha = 1f;
		}
		else
		{
			uiWidget_content.alpha = 0f;
		}
	}
}
