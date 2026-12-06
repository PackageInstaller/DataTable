using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_DispatchEntrance : UIBase
{
	private static readonly string DISPATCH_SITE_PATH = "Dispatch/Site";

	private static readonly int COND_MAX = 3;

	[Header("切页")]
	public GameObject uiObj_preview;

	public GameObject uiObj_adjust;

	[Header("基本信息")]
	public UILabel uiLabel_name;

	public UITexture uiTexture_area;

	public UI2DSprite uiSprite_rarity;

	public GameObject[] arrObj_star = new GameObject[GlobalConfig.ITEM_RARITY_MAX];

	[Header("AP")]
	public UILabel uiLabel_ap;

	[Header("条件")]
	public GameObject[] arrObj_cond = new GameObject[COND_MAX];

	public UILabel[] arrLabel_condTitle = new UILabel[COND_MAX];

	public UILabel[] arrLabel_condDesc = new UILabel[COND_MAX];

	public GameObject[] arrObj_condMeet = new GameObject[COND_MAX];

	public GameObject[] arrObj_condUnmet = new GameObject[COND_MAX];

	public GameObject[] arrObj_condTime = new GameObject[COND_MAX];

	public GameObject[] arrObj_condItem = new GameObject[COND_MAX];

	public GameObject[] arrObj_condAp = new GameObject[COND_MAX];

	public UILabel[] arrLabel_condTime = new UILabel[COND_MAX];

	public UILabel[] arrLabel_condAp = new UILabel[COND_MAX];

	public UIComponent_RewardItem[] arrCom_condItem = new UIComponent_RewardItem[COND_MAX];

	[Header("奖励")]
	public UICtrl_rewardList uiCtrl_rewardList;

	[Header("派遣人员")]
	public UICtrl_dispatchTeam uiCtrl_team;

	[Header("派遣选择")]
	public UILabel uiLabel_teamCount;

	public UICtrl_dispatchTeamSelect uiCtrl_teamSelect;

	[Header("派遣状态")]
	public GameObject uiObj_prepare;

	public GameObject uiObj_process;

	[Header("消耗")]
	public UILabel uiLabel_consume;

	[Header("时间")]
	public UILabel uiLabel_time;

	[Header("派遣按钮")]
	public UI2DSprite uiSprite_dispatch;

	public BoxCollider uiCollider_dispatch;

	private Ctrl_DispatchEntrance _ctrl;

	private int _page;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_DispatchEntrance_RefreshInfo>(CallBack_RefreshInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_DispatchEntrance_RefreshAp>(CallBack_RefreshAp);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_DispatchEntrance_RefreshCondState>(CallBack_RefreshCondState);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_DispatchEntrance_RefreshTeam>(CallBack_RefreshTeam);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_DispatchEntrance_RefreshTeamList>(CallBack_RefreshTeamList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_DispatchEntrance_RefreshTeamSelect>(CallBack_RefreshTeamSelect);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_DispatchEntrance_RefreshConsume>(CallBack_RefreshConsume);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_DispatchEntrance_RefreshTime>(CallBack_RefreshTime);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_DispatchEntrance_RefreshState>(CallBack_RefreshState);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_DispatchEntrance_StartDispatch>(CallBack_RefreshButton);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_DispatchEntrance>();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_Dispatch_Title", PrefabName);
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestData();
		RefreshPage(0);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_DispatchEntrance_RefreshInfo>(CallBack_RefreshInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_DispatchEntrance_RefreshAp>(CallBack_RefreshAp);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_DispatchEntrance_RefreshCondState>(CallBack_RefreshCondState);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_DispatchEntrance_RefreshTeam>(CallBack_RefreshTeam);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_DispatchEntrance_RefreshTeamList>(CallBack_RefreshTeamList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_DispatchEntrance_RefreshTeamSelect>(CallBack_RefreshTeamSelect);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_DispatchEntrance_RefreshConsume>(CallBack_RefreshConsume);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_DispatchEntrance_RefreshTime>(CallBack_RefreshTime);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_DispatchEntrance_RefreshState>(CallBack_RefreshState);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_DispatchEntrance_StartDispatch>(CallBack_RefreshButton);
	}

	public override void CB_BottomBack()
	{
		if (_page == 1)
		{
			RefreshPage(0);
			_ctrl.RP_AbandonTeam();
		}
		else
		{
			base.CB_BottomBack();
		}
	}

	public void CB_QuickAdjust()
	{
		_ctrl.RP_QuickAdjust();
	}

	public void CB_StartDispatch()
	{
		_ctrl.RP_StartDispatch();
	}

	public void CB_InterruptDispatch()
	{
		_ctrl.RP_InterruptDispatch();
	}

	public void CB_JoinTeam()
	{
		_ctrl.RP_ConfirmTeam(() =>
		{
			RefreshPage(0);
		});
	}

	private void CallBack_RefreshInfo(CompDispatch data, List<GameData_DispatchCondition> listCond)
	{
		if (data.Valid())
		{
			uiTexture_area.mainTexture = GLMisc.LoadUITexture(data.Seat.icon, DISPATCH_SITE_PATH);
			uiLabel_name.text = data.Dispatch.name;
			uiSprite_rarity.color = CommonColor.GetRarity(data.Dispatch.rare);
			for (int i = 0; i < arrObj_star.Length; i++)
			{
				GLMisc.SetActive(arrObj_star[i], i < data.Dispatch.rare);
			}
			RefreshReward(data.Dispatch);
			RefreshCond(data, listCond);
		}
	}

	private void CallBack_RefreshCondState(List<bool> listState)
	{
		for (int i = 0; i < COND_MAX; i++)
		{
			if (i < listState.Count)
			{
				GLMisc.SetActive(arrObj_condMeet[i], listState.get_Item(i));
				GLMisc.SetActive(arrObj_condUnmet[i], !listState.get_Item(i));
			}
		}
	}

	private void CallBack_RefreshTeam(List<Buddy> team, int max)
	{
		max = ((!GLMisc.GetActive(uiObj_process)) ? max : team.Count);
		uiCtrl_team.RefreshData(team, max, (Buddy buddy) =>
		{
			if (!GLMisc.GetActive(uiObj_process))
			{
				_ctrl.RP_GotoAdjustTeam();
				RefreshPage(1);
			}
		});
	}

	private void CallBack_RefreshTeamList(List<Buddy> listBuddy)
	{
		uiCtrl_teamSelect.RefreshData(listBuddy, (Buddy buddy) =>
		{
			_ctrl.RP_AdjustTeam(buddy);
		});
	}

	private void CallBack_RefreshTeamSelect(List<Buddy> select, int max)
	{
		if (select != null)
		{
			uiLabel_teamCount.text = select.Count + "/" + max;
			uiCtrl_teamSelect.RefreshSelect(select);
		}
	}

	private void CallBack_RefreshAp(int current, int max)
	{
		uiLabel_ap.text = string.Format(Localization.Get("UI_Dispatch_ApPoint"), current, max);
	}

	private void CallBack_RefreshConsume(int consume)
	{
		uiLabel_consume.text = consume.ToString();
	}

	private void CallBack_RefreshTime(int sec)
	{
		TimeSpan span = TimeSpan.FromMinutes(Mathf.Ceil((float)TimeSpan.FromSeconds(sec).TotalMinutes));
		uiLabel_time.text = GLMisc.FormatTime(span);
	}

	private void CallBack_RefreshState(int state)
	{
		GLMisc.SetActive(uiObj_prepare, state == 0);
		GLMisc.SetActive(uiObj_process, state == 1);
	}

	private void CallBack_RefreshButton()
	{
		GLMisc.SetSpriteGray(uiSprite_dispatch.gameObject, in_gray: true);
		uiCollider_dispatch.enabled = false;
	}

	private void RefreshPage(int page)
	{
		_page = page;
		GLMisc.SetActive(uiObj_preview, page == 0);
		GLMisc.SetActive(uiObj_adjust, page == 1);
	}

	private void RefreshReward(GameData_Dispatch data)
	{
		List<VectItemInt> list = new List<VectItemInt>();
		string[] array = data.rewardShow.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(';');
			if (array2.Length >= 2)
			{
				int.TryParse(array2[0], out var result);
				int.TryParse(array2[1], out var result2);
				GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(result);
				if (data2 != null)
				{
					list.Add(new VectItemInt(data2, result2));
				}
			}
		}
		uiCtrl_rewardList.RefreshData(list);
	}

	private void RefreshCond(CompDispatch data, List<GameData_DispatchCondition> listCond)
	{
		if (!data.Valid() || listCond == null)
		{
			return;
		}
		for (int i = 0; i < COND_MAX; i++)
		{
			if (i < listCond.Count && i < data.ExtRewards.Count)
			{
				GLMisc.SetActive(arrObj_cond[i], in_enable: true);
				GLMisc.SetActive(arrObj_condMeet[i], in_enable: false);
				GLMisc.SetActive(arrObj_condUnmet[i], in_enable: true);
				arrLabel_condTitle[i].text = listCond.get_Item(i).name;
				arrLabel_condDesc[i].text = listCond.get_Item(i).desc;
				ShowExtReward(i, data.ExtRewards.get_Item(i));
			}
			else
			{
				GLMisc.SetActive(arrObj_cond[i], in_enable: false);
			}
		}
	}

	private void ShowExtReward(int index, (int type, int cItemId, int count) reward)
	{
		if (reward.type == 1)
		{
			if (reward.cItemId > 0 && reward.count > 0)
			{
				GLMisc.SetActive(arrObj_condItem[index], in_enable: true);
				GLMisc.SetActive(arrObj_condTime[index], in_enable: false);
				GLMisc.SetActive(arrObj_condAp[index], in_enable: false);
				GameData_Item itemData = Singleton<DataHub>.Get().GetData<GameData_Item>(reward.cItemId);
				if (itemData != null)
				{
					arrCom_condItem[index].RefreshData(itemData, reward.count, () =>
					{
						CommonUI.ShowCommonItemTips(itemData);
					});
				}
			}
			else
			{
				GLMisc.SetActive(arrObj_condItem[index], in_enable: false);
				GLMisc.SetActive(arrObj_condTime[index], in_enable: false);
				GLMisc.SetActive(arrObj_condAp[index], in_enable: false);
			}
		}
		else if (reward.type == 2)
		{
			if (reward.count > 0)
			{
				GLMisc.SetActive(arrObj_condItem[index], in_enable: false);
				GLMisc.SetActive(arrObj_condTime[index], in_enable: true);
				GLMisc.SetActive(arrObj_condAp[index], in_enable: false);
				TimeSpan span = TimeSpan.FromMinutes(reward.count);
				arrLabel_condTime[index].text = "-" + GLMisc.FormatTime(span);
			}
			else
			{
				GLMisc.SetActive(arrObj_condItem[index], in_enable: false);
				GLMisc.SetActive(arrObj_condTime[index], in_enable: false);
				GLMisc.SetActive(arrObj_condAp[index], in_enable: false);
			}
		}
		else if (reward.type == 3)
		{
			if (reward.count > 0)
			{
				GLMisc.SetActive(arrObj_condItem[index], in_enable: false);
				GLMisc.SetActive(arrObj_condTime[index], in_enable: false);
				GLMisc.SetActive(arrObj_condAp[index], in_enable: true);
				arrLabel_condAp[index].text = string.Format(Localization.Get("UI_Dispatch_ReduceAp"), reward.count);
			}
			else
			{
				GLMisc.SetActive(arrObj_condItem[index], in_enable: false);
				GLMisc.SetActive(arrObj_condTime[index], in_enable: false);
				GLMisc.SetActive(arrObj_condAp[index], in_enable: false);
			}
		}
	}
}
