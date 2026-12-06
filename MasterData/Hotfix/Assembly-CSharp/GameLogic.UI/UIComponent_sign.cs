using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_sign : UIComponentBase
{
	[Header("道具图标")]
	public UI2DSprite uiSprite_icon;

	[Header("道具数量")]
	public UILabel uiLabel_count;

	[Header("奖励类型")]
	public UIWidget uiWidget_ago;

	public UIWidget uiWidget_today;

	[Header("可领取")]
	public UIWidget uiWidget_unsign;

	[Header("已领取")]
	public UIWidget uiWidget_sign;

	private GameData_Item _itemData;

	public RewardGet RewardState { get; private set; }

	public override void Reset()
	{
		_itemData = null;
	}

	public override void DoClick()
	{
		base.DoClick();
		CommonUI.ShowCommonItemTips(_itemData);
	}

	public void RefreshData(GameData_DailySign data, RewardGet state)
	{
		if (data == null)
		{
			return;
		}
		string[] array = data.rewards.Split(';');
		if (array.Length < 2)
		{
			return;
		}
		int.TryParse(array[0], out var result);
		int.TryParse(array[1], out var result2);
		GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(result);
		if (data2 == null)
		{
			return;
		}
		_itemData = data2;
		if (data2.itemType == 103 || data2.itemType == 102)
		{
			if (DataMisc.GetEquipSuit(result) == null)
			{
				return;
			}
			uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(data2.icon);
			uiLabel_count.text = string.Empty;
		}
		else
		{
			uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data2.icon);
			uiLabel_count.text = GLMisc.DealItemNum(result2);
		}
		SetState(state);
	}

	public void PlayShowAnim()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_DailySign_EnableCollider>()?.Invoke(enabled: false);
		GameTimer.Create(GameTimer.TIMER_SIGN, 0.6f, null, () =>
		{
			SetState(RewardGet.Got);
			CommonUI.ShowRewardList(Singleton<SignRewardManager>.Get().GetLatestReward());
			Singleton<SignalManager>.Get().Find<Signal_Flush_DailySign_EnableCollider>()?.Invoke(enabled: true);
		});
	}

	public void SetState(RewardGet state)
	{
		RewardState = state;
		if (!(uiWidget_unsign == null) && !(uiWidget_sign == null))
		{
			switch (state)
			{
			case RewardGet.None:
				uiWidget_unsign.alpha = 1f;
				uiWidget_sign.alpha = 0f;
				break;
			case RewardGet.CanGet:
				uiWidget_unsign.alpha = 1f;
				uiWidget_sign.alpha = 0f;
				break;
			case RewardGet.Got:
				uiWidget_unsign.alpha = 0f;
				uiWidget_sign.alpha = 1f;
				break;
			}
		}
	}

	public void RefreshTime(bool today)
	{
		uiWidget_today.alpha = (today ? 1 : 0);
		uiWidget_ago.alpha = ((!today) ? 1 : 0);
	}
}
