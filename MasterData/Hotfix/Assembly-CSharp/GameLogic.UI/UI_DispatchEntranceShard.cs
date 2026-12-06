using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_DispatchEntranceShard : UIBase
{
	private static readonly string DISPATCH_SITE_PATH = "Dispatch/Site";

	private static readonly string DISPATCH_COND_DSEC = "UI_Dispatch_Cond";

	private static readonly int COND_MAX = 4;

	[Header("切页")]
	public UIWidget uiWidget_reward;

	public UIWidget uiWidget_setting;

	public UIWidget uiWidget_adjust;

	[Header("基本信息")]
	public UILabel uiLabel_name;

	public UITexture uiTexture_area;

	public UI2DSprite uiSprite_rarity;

	public GameObject[] arrObj_star = new GameObject[GlobalConfig.ITEM_RARITY_MAX];

	[Header("AP")]
	public UILabel uiLabel_ap;

	[Header("条件")]
	public UILabel[] arrLabel_condDesc = new UILabel[COND_MAX];

	[Header("奖励")]
	public GameObject uiObj_reward;

	public GameObject uiObj_unknow;

	public UICtrl_rewardList uiCtrl_rewardList;

	[Header("派遣人员")]
	public UICtrl_dispatchTeam uiCtrl_team;

	[Header("派遣选择")]
	public UILabel uiLabel_teamCount;

	public UICtrl_dispatchTeamSelect uiCtrl_teamSelect;

	[Header("派遣状态")]
	public UIWidget uiWidget_prepare;

	public UIWidget uiWidget_process;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_DispatchEntrance_RefreshTeam>(CallBack_RefreshTeam);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_DispatchEntrance_RefreshRward>(CallBack_RefreshReward);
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
		_ctrl.RP_RequestShardData();
		RefreshPage(0);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_DispatchEntrance_RefreshInfo>(CallBack_RefreshInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_DispatchEntrance_RefreshAp>(CallBack_RefreshAp);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_DispatchEntrance_RefreshTeam>(CallBack_RefreshTeam);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_DispatchEntrance_RefreshRward>(CallBack_RefreshReward);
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
			uiLabel_name.text = data.DispatchCharacter.name;
			uiSprite_rarity.color = CommonColor.GetRarity(data.DispatchCharacter.rare);
			for (int i = 0; i < arrObj_star.Length; i++)
			{
				GLMisc.SetActive(arrObj_star[i], i < data.DispatchCharacter.rare);
			}
			RefreshCond(data.DispatchCharacter.rare);
		}
	}

	private void CallBack_RefreshTeam(List<Buddy> team, int max)
	{
		max = ((uiWidget_process.alpha == 0f) ? max : team.Count);
		uiCtrl_team.RefreshData(team, max, (Buddy buddy) =>
		{
			if (uiWidget_process.alpha == 0f)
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
		uiWidget_prepare.alpha = ((state == 0) ? 1 : 0);
		uiWidget_process.alpha = ((state == 1) ? 1 : 0);
	}

	private void CallBack_RefreshButton()
	{
		GLMisc.SetSpriteGray(uiSprite_dispatch.gameObject, in_gray: true);
		uiCollider_dispatch.enabled = false;
	}

	private void CallBack_RefreshReward(GameData_Item shard, int count)
	{
		if (shard != null)
		{
			GLMisc.SetActive(uiObj_reward, in_enable: true);
			GLMisc.SetActive(uiObj_unknow, in_enable: false);
			List<VectItemInt> listCommonItem = new List<VectItemInt>
			{
				new VectItemInt(shard, count)
			};
			uiCtrl_rewardList.RefreshData(listCommonItem);
		}
		else
		{
			GLMisc.SetActive(uiObj_reward, in_enable: false);
			GLMisc.SetActive(uiObj_unknow, in_enable: true);
		}
	}

	private void RefreshPage(int page)
	{
		_page = page;
		uiWidget_setting.alpha = ((page == 0) ? 1 : 0);
		uiWidget_reward.alpha = ((page == 0) ? 1 : 0);
		uiWidget_adjust.alpha = ((page == 1) ? 1 : 0);
	}

	private void RefreshCond(int rare)
	{
		if (rare == 4)
		{
			for (int i = 0; i < COND_MAX; i++)
			{
				arrLabel_condDesc[i].text = Localization.Get(DISPATCH_COND_DSEC + (i + 1));
			}
		}
		else
		{
			for (int j = 0; j < COND_MAX; j++)
			{
				arrLabel_condDesc[j].text = Localization.Get(DISPATCH_COND_DSEC + (j + 11));
			}
		}
	}
}
