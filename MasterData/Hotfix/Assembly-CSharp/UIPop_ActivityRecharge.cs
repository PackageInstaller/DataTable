using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_ActivityRecharge : UIBase
{
	public static readonly int PANEL_COUNT = 666;

	public static readonly int RECHARGE_PANEL_OFFSET = 250;

	private static readonly string RECHARGE_STAGE_BG_PATH = "Recharge";

	private static readonly string RECHARGE_STAGE_BG_PREFIX = "RechargePanelBg";

	private static readonly string RECHARGE_STAGE_TIP = "UI_ActivityShopPayExt_Desc_cn";

	public Animation pageAnim;

	[Header("截止时间")]
	public UILabel uiLabel_deadline;

	[Header("箭头")]
	public GameObject uiObj_arrowLeft;

	public GameObject uiObj_arrowRight;

	[Header("面板")]
	public GameObject[] arrObj_panel = new GameObject[PANEL_COUNT];

	public Transform uiTransform_panel;

	[Header("切页")]
	public UINode_pageIndex uiNode_pageIndexInst;

	public UILayoutTable uiLayout_pageIndex;

	[Header("奖励按钮")]
	public GameObject[] arrObj_btnUnreach = new GameObject[PANEL_COUNT];

	public GameObject[] arrObj_btnReach = new GameObject[PANEL_COUNT];

	public GameObject[] arrObj_btnGot = new GameObject[PANEL_COUNT];

	[Header("奖励信息")]
	public UILabel[] arrLabel_rewardDesc = new UILabel[PANEL_COUNT];

	public UITexture[] arrTexture_stageBg = new UITexture[PANEL_COUNT];

	public UI2DSprite[] arrSprite_stagePic1 = new UI2DSprite[PANEL_COUNT];

	public UI2DSprite[] arrSprite_stagePic2 = new UI2DSprite[PANEL_COUNT];

	public UI2DSprite[] arrSprite_stagePic3 = new UI2DSprite[PANEL_COUNT];

	[Header("奖励列表")]
	public UICtrl_ActivityRewardRecharge[] arrCtrl_rewardList = new UICtrl_ActivityRewardRecharge[PANEL_COUNT];

	[Header("滑动面板")]
	public UIPopActivityRechargeTouch uiTouch;

	private Ctrl_ActivityRecharge _ctrl;

	private List<UINode_pageIndex> _listPageIndex = new List<UINode_pageIndex>();

	private long _deadline;

	private bool _init;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityRecharge_RefreshDeadline>(CallBack_RefreshDeadline);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityRecharge_RefreshPageMax>(CallBack_RefreshPageMax);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityRecharge_RefreshData>(CallBack_RefreshData);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityRecharge_RefreshState>(CallBack_RefreshState);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityRecharge>();
		_deadline = 0L;
		uiTouch.Init();
	}

	protected override void UIUpdate()
	{
		base.UIUpdate();
		RefreshCountDown();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityRecharge_RefreshDeadline>(CallBack_RefreshDeadline);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityRecharge_RefreshPageMax>(CallBack_RefreshPageMax);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityRecharge_RefreshData>(CallBack_RefreshData);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityRecharge_RefreshState>(CallBack_RefreshState);
		_listPageIndex.Clear();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestData();
	}

	private void CallBack_RefreshDeadline(long deadline)
	{
		if (deadline > 0)
		{
			uiLabel_deadline.text = Misc.Timestamp2FormattedString(deadline, "yyyy/MM/dd HH:mm");
		}
		else
		{
			uiLabel_deadline.text = "--";
		}
		RefreshCountDown();
	}

	private void CallBack_RefreshPageMax(int max)
	{
		if (_listPageIndex.Count < max)
		{
			for (int i = 0; i < max; i++)
			{
				if (i >= _listPageIndex.Count)
				{
					UINode_pageIndex item = UnityEngine.Object.Instantiate(uiNode_pageIndexInst, uiLayout_pageIndex.transform);
					_listPageIndex.Add(item);
				}
				_listPageIndex.get_Item(i).RefreshData(active: false);
				GLMisc.SetActive(_listPageIndex.get_Item(i).gameObject, in_enable: true);
			}
			return;
		}
		for (int j = 0; j < _listPageIndex.Count; j++)
		{
			if (j < max)
			{
				GLMisc.SetActive(_listPageIndex.get_Item(j).gameObject, in_enable: false);
				continue;
			}
			GLMisc.SetActive(_listPageIndex.get_Item(j).gameObject, in_enable: true);
			_listPageIndex.get_Item(j).RefreshData(active: false);
		}
	}

	private void CallBack_RefreshData(List<GameData_ActivityShopPayExt> listStage, int prog, int currentPage)
	{
		if (!_init)
		{
			_init = true;
			RefreshPanel(listStage, prog);
			RefreshPageIndex(currentPage);
		}
		else
		{
			RefreshPanel(listStage, prog);
			RefreshPageIndex(currentPage);
			PlayOpenAnim();
		}
	}

	private void CallBack_RefreshState(List<GameData_ActivityShopPayExt> listStage, List<int> listState, int prog)
	{
		for (int i = 0; i < PANEL_COUNT; i++)
		{
			if (listStage != null && i < listStage.Count)
			{
				GameData_ActivityShopPayExt gameData_ActivityShopPayExt = listStage.get_Item(i);
				arrLabel_rewardDesc[i].text = string.Format(Localization.Get(RECHARGE_STAGE_TIP), (float)Mathf.Min(prog, gameData_ActivityShopPayExt.Amount_CNY) * 0.01f, (float)gameData_ActivityShopPayExt.Amount_CNY * 0.01f);
			}
			if (listState != null && i < listState.Count)
			{
				int num = listState.get_Item(i);
				GLMisc.SetActive(arrObj_btnUnreach[i], num == 0);
				GLMisc.SetActive(arrObj_btnReach[i], num == 1);
				GLMisc.SetActive(arrObj_btnGot[i], num == 2);
			}
		}
	}

	private void RefreshPanel(List<GameData_ActivityShopPayExt> listStage, int prog)
	{
		int num = 0;
		for (int i = 0; i < PANEL_COUNT; i++)
		{
			if (listStage != null && i < listStage.Count)
			{
				GameData_ActivityShopPayExt gameData_ActivityShopPayExt = listStage.get_Item(i);
				num++;
				GLMisc.SetActive(arrObj_panel[i], in_enable: true);
				arrTexture_stageBg[i].mainTexture = GLMisc.LoadUITexture($"{RECHARGE_STAGE_BG_PREFIX}{gameData_ActivityShopPayExt.Stage}", RECHARGE_STAGE_BG_PATH);
				arrSprite_stagePic1[i].color = CommonColor.GetRechargePanel(gameData_ActivityShopPayExt.Stage);
				arrSprite_stagePic2[i].color = CommonColor.GetRechargePanel(gameData_ActivityShopPayExt.Stage);
				arrSprite_stagePic3[i].color = CommonColor.GetRechargePanel(gameData_ActivityShopPayExt.Stage);
				arrLabel_rewardDesc[i].text = string.Format(Localization.Get(RECHARGE_STAGE_TIP), Mathf.Min(prog, gameData_ActivityShopPayExt.Amount_CNY), gameData_ActivityShopPayExt.Amount_CNY);
				List<(GameData_Item, int)> list = new List<(GameData_Item, int)>();
				string[] array = gameData_ActivityShopPayExt.Reward.Split('|');
				for (int j = 0; j < array.Length; j++)
				{
					string[] array2 = array[j].Split(';');
					if (array2.Length >= 2)
					{
						int.TryParse(array2[0], out var result);
						int.TryParse(array2[1], out var result2);
						GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(result);
						if (data != null)
						{
							list.Add((data, result2));
						}
					}
				}
				arrCtrl_rewardList[i].RefreshData(list);
			}
			else
			{
				GLMisc.SetActive(arrObj_panel[i], in_enable: false);
			}
		}
		Vector3 localPosition = uiTransform_panel.localPosition;
		localPosition.x = (arrObj_panel.Length - num) * RECHARGE_PANEL_OFFSET;
		uiTransform_panel.localPosition = localPosition;
	}

	private void RefreshPageIndex(int current)
	{
		for (int i = 0; i < _listPageIndex.Count; i++)
		{
			_listPageIndex.get_Item(i).RefreshData(i == current);
		}
		uiLayout_pageIndex.Reposition();
		GLMisc.SetActive(uiObj_arrowLeft, current > 0);
		GLMisc.SetActive(uiObj_arrowRight, current < _listPageIndex.Count - 1);
	}

	private void PlayOpenAnim()
	{
		pageAnim?.Play();
	}

	private void PlayCloseAnim(Action finish = null)
	{
		float delay = 0f;
		string text = "UI_AddUpRecharge_Item_Close";
		if (string.IsNullOrEmpty(text))
		{
			pageAnim?.Play(text);
			if (pageAnim.get_Item(text) != null)
			{
				delay = pageAnim.get_Item(text).length;
			}
		}
		if (finish != null)
		{
			DelayInvokeOnce(delay, finish);
		}
	}

	private void RefreshCountDown()
	{
		if (_deadline <= 0)
		{
			return;
		}
		long num = _deadline - Misc.GetServerTime_tsSec();
		if (num > 0)
		{
			TimeSpan timeSpan = TimeSpan.FromSeconds(num);
			if (timeSpan.TotalHours > 24.0)
			{
				uiLabel_deadline.text = string.Format(Localization.Get("UI_MaiQi_CountDown"), timeSpan.Days, timeSpan.Hours);
			}
			else
			{
				uiLabel_deadline.text = string.Format(Localization.Get("UI_MaiQi_CountDown2"), timeSpan.Hours, timeSpan.Minutes);
			}
		}
		else
		{
			uiLabel_deadline.text = "--";
		}
	}

	public void CB_SwitchLeft()
	{
		_ctrl.RP_SwitchPage(-1);
	}

	public void CB_SwitchRight()
	{
		_ctrl.RP_SwitchPage(1);
	}

	public void CB_GetRewardL()
	{
		_ctrl.RP_GetReward(0);
	}

	public void CB_GetRewardR()
	{
		_ctrl.RP_GetReward(1);
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}
}
