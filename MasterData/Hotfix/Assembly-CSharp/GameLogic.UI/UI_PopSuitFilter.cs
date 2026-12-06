using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_PopSuitFilter : UIBase
{
	private static readonly int SUIT_SEAT_FILT_COUNT = 6;

	private static readonly int SUIT_STAR_FILT_COUNT = 6;

	[Header("魂迹位置")]
	public GameObject[] arrObj_btnSeatActive = new GameObject[SUIT_SEAT_FILT_COUNT];

	public GameObject[] arrObj_btnSeatInactive = new GameObject[SUIT_SEAT_FILT_COUNT];

	[Header("魂迹星级")]
	public GameObject[] arrObj_btnStarActive = new GameObject[SUIT_STAR_FILT_COUNT];

	public GameObject[] arrObj_btnStarInactive = new GameObject[SUIT_STAR_FILT_COUNT];

	[Header("隐藏穿戴")]
	public GameObject uiObj_btnCheck;

	public GameObject uiObj_check;

	[Header("动效控制器")]
	public DEffect_MoveView DEffectMoveView;

	private Ctrl_Tips _ctrl_tip;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_PopSuitFilter_FiltSeat>(CallBack_RefreshSeat);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_PopSuitFilter_FiltStar>(CallBack_RefreshStar);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_PopSuitFilter_HideWear>(CallBack_RefreshHideWear);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_PopSuitFilter_ShowBtnHideWear>(CallBack_ShowBtnHideWear);
		_ctrl_tip = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Tips>();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl_tip.RP_GetSuitFilterData();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_PopSuitFilter_FiltSeat>(CallBack_RefreshSeat);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_PopSuitFilter_FiltStar>(CallBack_RefreshStar);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_PopSuitFilter_HideWear>(CallBack_RefreshHideWear);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_PopSuitFilter_ShowBtnHideWear>(CallBack_ShowBtnHideWear);
	}

	public void CB_CloseView()
	{
		DEffectMoveView.FinishDone(closeMe);
	}

	public void CB_SeatFilterAll()
	{
		_ctrl_tip.RP_SelectSuitSeat(0);
	}

	public void CB_SeatFilter1()
	{
		_ctrl_tip.RP_SelectSuitSeat(1);
	}

	public void CB_SeatFilter2()
	{
		_ctrl_tip.RP_SelectSuitSeat(2);
	}

	public void CB_SeatFilter3()
	{
		_ctrl_tip.RP_SelectSuitSeat(3);
	}

	public void CB_SeatFilter4()
	{
		_ctrl_tip.RP_SelectSuitSeat(4);
	}

	public void CB_SeatFilter5()
	{
		_ctrl_tip.RP_SelectSuitSeat(5);
	}

	public void CB_StarFilterAll()
	{
		_ctrl_tip.RP_SelectSuitStar(0);
	}

	public void CB_StarFilter1()
	{
		_ctrl_tip.RP_SelectSuitStar(1);
	}

	public void CB_StarFilter2()
	{
		_ctrl_tip.RP_SelectSuitStar(2);
	}

	public void CB_StarFilter3()
	{
		_ctrl_tip.RP_SelectSuitStar(3);
	}

	public void CB_StarFilter4()
	{
		_ctrl_tip.RP_SelectSuitStar(4);
	}

	public void CB_StarFilter5()
	{
		_ctrl_tip.RP_SelectSuitStar(5);
	}

	public void CB_HideWear()
	{
		_ctrl_tip.RP_SetSuitHideWear();
	}

	public void CB_Reset()
	{
		_ctrl_tip.RP_ResetSuitFilter();
	}

	public void CB_Use()
	{
		_ctrl_tip.RP_UseSuitFilter();
		CB_CloseView();
	}

	private void CallBack_RefreshSeat(bool[] filter)
	{
		if (filter != null && filter.Length != 0)
		{
			for (int i = 0; i < SUIT_SEAT_FILT_COUNT && i < filter.Length; i++)
			{
				GLMisc.SetActive(arrObj_btnSeatActive[i], filter[i]);
				GLMisc.SetActive(arrObj_btnSeatInactive[i], !filter[i]);
			}
		}
	}

	private void CallBack_RefreshStar(bool[] filter)
	{
		if (filter != null && filter.Length != 0)
		{
			for (int i = 0; i < SUIT_STAR_FILT_COUNT && i < filter.Length; i++)
			{
				GLMisc.SetActive(arrObj_btnStarActive[i], filter[i]);
				GLMisc.SetActive(arrObj_btnStarInactive[i], !filter[i]);
			}
		}
	}

	private void CallBack_RefreshHideWear(bool hide)
	{
		GLMisc.SetActive(uiObj_check, hide);
	}

	private void CallBack_ShowBtnHideWear(bool show)
	{
		GLMisc.SetActive(uiObj_btnCheck, show);
	}
}
