using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_ShowGirl : UIBase
{
	public static readonly int[] SHOWGIRL_SEAT_MAP = new int[5] { 0, 1, 2, 3, 4 };

	private static readonly int GIRL_SEAT_MAX = 5;

	public Transform[] arrTrans_select = new Transform[GIRL_SEAT_MAX];

	public Transform[] arrTrans_unselect = new Transform[GIRL_SEAT_MAX];

	public GameObject[] arrObj_buddy = new GameObject[GIRL_SEAT_MAX];

	public UI2DSprite[] arrSprite_buddy = new UI2DSprite[GIRL_SEAT_MAX];

	public Animation[] anim_buddy = new Animation[GIRL_SEAT_MAX];

	public GameObject uiObj_btnOp;

	public UILabel uiLabel_op;

	public UICtrl_ShowGirlList uiCtrl_list;

	private Ctrl_ShowGirl _ctrl_showGirl;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ShowGirl_RefreshCurrent>(CallBack_RefreshCurrent);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ShowGirl_RefreshList>(CallBack_RefreshList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ShowGirl_RefreshSeatSelect>(CallBack_RefreshSeatSelect);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ShowGirl_RefreshListSelect>(CallBack_RefreshListSelect);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ShowGirl_RefreshOprationState>(CallBack_RefreshState);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ShowGirl_ReplaceSuccess>(CallBack_ReplaceSuccess);
		_ctrl_showGirl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ShowGirl>();
		if (Singleton<RedManager>.Get().CheckShowGetNewGrilRed())
		{
			Singleton<RedManager>.Get().SetNoNewShowGrilRed();
			Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_ShowGril>()?.Invoke();
		}
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl_showGirl.RP_RequestData();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ShowGirl_RefreshCurrent>(CallBack_RefreshCurrent);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ShowGirl_RefreshList>(CallBack_RefreshList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ShowGirl_RefreshSeatSelect>(CallBack_RefreshSeatSelect);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ShowGirl_RefreshListSelect>(CallBack_RefreshListSelect);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ShowGirl_RefreshOprationState>(CallBack_RefreshState);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ShowGirl_ReplaceSuccess>(CallBack_ReplaceSuccess);
	}

	public void CB_SelectSeat0()
	{
		_ctrl_showGirl.RP_SelectSeat(0);
	}

	public void CB_SelectSeat1()
	{
		_ctrl_showGirl.RP_SelectSeat(1);
	}

	public void CB_SelectSeat2()
	{
		_ctrl_showGirl.RP_SelectSeat(2);
	}

	public void CB_SelectSeat3()
	{
		_ctrl_showGirl.RP_SelectSeat(3);
	}

	public void CB_SelectSeat4()
	{
		_ctrl_showGirl.RP_SelectSeat(4);
	}

	public void CB_ConfirmPreview()
	{
		_ctrl_showGirl.RP_SetShowGirl();
	}

	public void CB_Close()
	{
		_ctrl_showGirl.RP_Quit();
	}

	public void CB_Home()
	{
		_ctrl_showGirl.RP_Home(() =>
		{
			CB_BottomHome();
		});
	}

	private void CallBack_RefreshCurrent(Buddy[] girls)
	{
		for (int i = 0; i < GIRL_SEAT_MAX; i++)
		{
			if (i < girls.Length && girls[i] != null)
			{
				GLMisc.SetActive(arrObj_buddy[i], in_enable: true);
				arrSprite_buddy[i].sprite2D = MonoSingleton<UIAtlasMgr>.Get().CombatPortrait.GetSprite(girls[i].BindChar.Data.icon);
			}
			else
			{
				GLMisc.SetActive(arrObj_buddy[i], in_enable: false);
				arrSprite_buddy[i].sprite2D = null;
			}
		}
		uiCtrl_list.InTeam(girls);
	}

	private void CallBack_RefreshSeatSelect(int seat)
	{
		for (int i = 0; i < GIRL_SEAT_MAX; i++)
		{
			GLMisc.SetActive(arrTrans_select[i], seat == i);
			GLMisc.SetActive(arrTrans_unselect[i], seat != i);
		}
	}

	private void CallBack_RefreshList(List<Buddy> listGirl)
	{
		uiCtrl_list.RefreshData(listGirl);
	}

	private void CallBack_RefreshListSelect(Buddy select)
	{
		uiCtrl_list.Select(select);
	}

	private void CallBack_RefreshState(Buddy select, Buddy current)
	{
		if (select == current)
		{
			if (current != null)
			{
				GLMisc.SetActive(uiObj_btnOp, in_enable: true);
				uiLabel_op.text = Localization.Get("UI_Rest");
			}
			else
			{
				GLMisc.SetActive(uiObj_btnOp, in_enable: false);
			}
		}
		else if (current == null)
		{
			GLMisc.SetActive(uiObj_btnOp, in_enable: true);
			uiLabel_op.text = Localization.Get("UI_Duty");
		}
		else if (select == null)
		{
			GLMisc.SetActive(uiObj_btnOp, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(uiObj_btnOp, in_enable: true);
			uiLabel_op.text = Localization.Get("UI_Replace");
		}
	}

	private void CallBack_ReplaceSuccess(int seat)
	{
		for (int i = 0; i < anim_buddy.Length; i++)
		{
			if (seat == i)
			{
				anim_buddy[i]?.Play("UI_ShowGirl_Read");
			}
		}
	}
}
