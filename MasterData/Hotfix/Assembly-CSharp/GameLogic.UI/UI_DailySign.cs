using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_DailySign : UIBase
{
	public static readonly int MONTHLY_CARD_REWARD_COUNT = 2;

	public static readonly int REWARD_COUNT_PER_ROUND = 30;

	[Header("月卡状态")]
	public UIWidget uiWidget_monthCard;

	public UILabel uiLabel_time;

	public UIWidget[] arrWidget_rewards = new UIWidget[MONTHLY_CARD_REWARD_COUNT];

	public UI2DSprite[] arrSprite_icon = new UI2DSprite[MONTHLY_CARD_REWARD_COUNT];

	public UILabel[] arrLabel_count = new UILabel[MONTHLY_CARD_REWARD_COUNT];

	[Header("签到状态")]
	public GameObject uiObj_state;

	[Header("签到奖励")]
	public UIComponent_sign[] arrCom_sign = new UIComponent_sign[REWARD_COUNT_PER_ROUND];

	private Ctrl_DailySign _ctrl;

	private bool _canBack = true;

	private GameData_Item[] _monthRewards = new GameData_Item[MONTHLY_CARD_REWARD_COUNT];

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_DailySign_RefreshMonthlyReward>(CallBack_RefreshMothlyReward);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_DailySign_RefreshDailySignReward>(CallBack_RefreshDailySignReward);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_DailySign_EnableCollider>(CallBack_EnableBack);
		GLMisc.SetActive(uiObj_state, in_enable: false);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_DailySign>();
		_canBack = true;
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestData();
	}

	public override void OpenAnimCompleted()
	{
		base.OpenAnimCompleted();
		bool flag = false;
		for (int i = 0; i < arrCom_sign.Length; i++)
		{
			if (arrCom_sign[i].RewardState == RewardGet.CanGet)
			{
				arrCom_sign[i].PlayShowAnim();
				flag = true;
			}
		}
		if (flag)
		{
			GLMisc.SetActive(uiObj_state, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(uiObj_state, in_enable: true);
		}
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_DailySign_RefreshMonthlyReward>(CallBack_RefreshMothlyReward);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_DailySign_RefreshDailySignReward>(CallBack_RefreshDailySignReward);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_DailySign_EnableCollider>(CallBack_EnableBack);
		Singleton<SignRewardManager>.Get().ClearReward();
		for (int i = 0; i < _monthRewards.Length; i++)
		{
			_monthRewards[i] = null;
		}
		_monthRewards = null;
	}

	public override void CB_BottomBack()
	{
		if (_canBack)
		{
			base.CB_BottomBack();
		}
	}

	public void CB_CheckMonthReward1()
	{
		if (_monthRewards[0] != null)
		{
			CommonUI.ShowCommonItemTips(_monthRewards[0]);
		}
	}

	public void CB_CheckMonthReward2()
	{
		if (_monthRewards[1] != null)
		{
			CommonUI.ShowCommonItemTips(_monthRewards[1]);
		}
	}

	private void CallBack_RefreshMothlyReward(List<VectItemInt> data, int rest, bool active)
	{
		for (int i = 0; i < MONTHLY_CARD_REWARD_COUNT; i++)
		{
			if (i < data.Count && data.get_Item(i) != null && data.get_Item(i).item != null)
			{
				arrWidget_rewards[i].alpha = 1f;
				arrSprite_icon[i].sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data.get_Item(i).item.icon);
				arrLabel_count[i].text = GLMisc.DealItemNum(data.get_Item(i).count);
				_monthRewards[i] = data.get_Item(i).item;
			}
			else
			{
				arrWidget_rewards[i].alpha = 0f;
			}
		}
		if (active)
		{
			uiWidget_monthCard.alpha = 1f;
			uiLabel_time.text = string.Format(Localization.Get("UI_MonthCard_RestDay"), rest);
		}
		else
		{
			uiWidget_monthCard.alpha = 1f;
			uiLabel_time.text = Localization.Get("Prefab_AutoExportText82");
		}
	}

	private void CallBack_RefreshDailySignReward(List<GameData_DailySign> data, List<RewardGet> state, int signCount)
	{
		for (int i = 0; i < arrCom_sign.Length; i++)
		{
			if (i < data.Count)
			{
				GLMisc.SetActive(arrCom_sign[i].gameObject, in_enable: true);
				arrCom_sign[i].RefreshData(data.get_Item(i), state.get_Item(i));
				arrCom_sign[i].RefreshTime(signCount == i + 1);
			}
			else
			{
				GLMisc.SetActive(arrCom_sign[i].gameObject, in_enable: false);
			}
		}
	}

	private void CallBack_EnableBack(bool enabled)
	{
		_canBack = enabled;
		GLMisc.SetActive(uiObj_state, in_enable: true);
	}
}
