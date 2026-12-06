using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_RewardRecharge : UIComponentBase
{
	public UIWidget uiWidget;

	[Header("道具")]
	public UIComponent_RewardItem uiComponent_rewardItem;

	[Header("道具名称")]
	public UILabel uiLabel_name;

	[Header("道具数量")]
	public UILabel uiLabel_count;

	public override void Reset()
	{
	}

	public void RefreshData(GameData_Item data, int count)
	{
		if (data != null)
		{
			uiComponent_rewardItem.RefreshData(data, count, () =>
			{
				CommonUI.ShowCommonItemTips(data);
			});
			uiComponent_rewardItem.RefreshCount(-1);
			uiLabel_name.text = data.name;
			uiLabel_count.text = count.ToString();
		}
	}

	public void Play(float delay)
	{
		TweenAlpha.Begin(uiWidget.gameObject, 0.3f, 1f, delay);
	}

	public void Hide()
	{
		uiWidget.alpha = 0f;
	}
}
