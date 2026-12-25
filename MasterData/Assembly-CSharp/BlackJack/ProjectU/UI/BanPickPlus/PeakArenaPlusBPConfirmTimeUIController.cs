using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI.BanPickPlus;

public class PeakArenaPlusBPConfirmTimeUIController : UIControllerBase
{
	public Action ActionOnOkBtnClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_confirmStateCtrl;

	public CommonUIStateController m_bottomRootStateCtrl;

	[AutoBind("./MainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_okBtn;

	[AutoBind("./MainButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_okBtnStateCtrl;

	[AutoBind("./TimeRemainPannel/NumberText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftTimeTxt;

	[AutoBind("./PrepareTimePannel/NumberText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_spareTimeTxt;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_okBtn.AddClickListener(OnOkBtnClick);
	}

	public void RefreshBottomState(bool p1 = true)
	{
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		if (Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			m_confirmStateCtrl.SetActiveSafely(p2: false);
			Debug.Log($"[PeakArenaBanPickUIController]RefreshOkBtn,active={false}");
			return;
		}
		m_confirmStateCtrl.SetActiveSafely(p2: true);
		bool flag = currentProcess.myRole == PeakArenaRoleType.Audience || (currentProcess.currentStage == PeakArenaStage.DecideFirstHand && ((currentProcess.myRole == PeakArenaRoleType.Blue && currentProcess.whoDecideFirstHand != PeakArenaPlayerType.Blue) || (currentProcess.myRole == PeakArenaRoleType.Red && currentProcess.whoDecideFirstHand != PeakArenaPlayerType.Red))) || (currentProcess.currentStage == PeakArenaStage.AdjustHero && currentProcess.isActionDone) || (currentProcess.currentStage == PeakArenaStage.BluePlayerBanHero && currentProcess.myRole == PeakArenaRoleType.Red) || (currentProcess.currentStage == PeakArenaStage.BluePlayerChooseHero && currentProcess.myRole == PeakArenaRoleType.Red) || (currentProcess.currentStage == PeakArenaStage.RedPlayerBanHero && currentProcess.myRole == PeakArenaRoleType.Blue) || (currentProcess.currentStage == PeakArenaStage.RedPlayerChooseHero && currentProcess.myRole == PeakArenaRoleType.Blue) || currentProcess.currentStage >= PeakArenaStage.BattleReady;
		m_confirmStateCtrl.SetToUIStateExtra(flag ? "CoverClose" : "CoverOpen", !p1, p3: false);
		Debug.Log($"[PeakArenaBanPickUIController]RefreshOkBtn,active={true}, isClose={flag}");
		if ((bool)m_confirmStateCtrl)
		{
			Debug.Log($"[PeakArenaBanPickUIController]RefreshOkBtn,m_confirmStateCtrl activeSelf={m_confirmStateCtrl.gameObject.activeSelf}");
		}
		if ((bool)m_bottomRootStateCtrl)
		{
			Debug.Log($"[PeakArenaBanPickUIController]RefreshOkBtn,bottomRoot Pos={m_bottomRootStateCtrl.transform.localPosition}");
		}
		bool flag2 = ((currentProcess.prevStage == PeakArenaStage.BluePlayerBanHero || currentProcess.prevStage == PeakArenaStage.BluePlayerChooseHero) && (currentProcess.currentStage == PeakArenaStage.RedPlayerBanHero || currentProcess.currentStage == PeakArenaStage.RedPlayerChooseHero)) || ((currentProcess.prevStage == PeakArenaStage.RedPlayerBanHero || currentProcess.prevStage == PeakArenaStage.RedPlayerChooseHero) && (currentProcess.currentStage == PeakArenaStage.BluePlayerBanHero || currentProcess.currentStage == PeakArenaStage.BluePlayerChooseHero));
		if ((bool)m_bottomRootStateCtrl & flag2)
		{
			m_bottomRootStateCtrl.SetToUIStateExtra("UP");
			Debug.Log("[PeakArenaBanPickUIController]RefreshOkBtn,needPlayDownUp");
		}
	}

	public void RefreshOkBtnGrayState(List<int> p1, List<int> p2, List<int> p3, List<int> p4)
	{
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		if (Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			m_okBtnStateCtrl.SetToUIStateExtra("Active", p2: false, p3: false);
			Debug.Log("[PeakArenaBanPickUIController]RefreshOkBtnGrayState,set active");
		}
		else
		{
			bool flag = (currentProcess.currentStage == PeakArenaStage.DecideFirstHand && ((currentProcess.myRole == PeakArenaRoleType.Blue && currentProcess.whoDecideFirstHand == PeakArenaPlayerType.Blue) || (currentProcess.myRole == PeakArenaRoleType.Red && currentProcess.whoDecideFirstHand == PeakArenaPlayerType.Red))) || (currentProcess.currentStage == PeakArenaStage.AdjustHero && (currentProcess.myRole == PeakArenaRoleType.Blue || currentProcess.myRole == PeakArenaRoleType.Red) && !currentProcess.isActionDone) || (currentProcess.currentStage == PeakArenaStage.BluePlayerBanHero && currentProcess.myRole == PeakArenaRoleType.Blue && p1.Count == currentProcess.currentStepBanNum) || (currentProcess.currentStage == PeakArenaStage.BluePlayerChooseHero && currentProcess.myRole == PeakArenaRoleType.Blue && p3.Count == currentProcess.currentStepPickNum) || (currentProcess.currentStage == PeakArenaStage.RedPlayerBanHero && currentProcess.myRole == PeakArenaRoleType.Red && p2.Count == currentProcess.currentStepBanNum) || (currentProcess.currentStage == PeakArenaStage.RedPlayerChooseHero && currentProcess.myRole == PeakArenaRoleType.Red && p4.Count == currentProcess.currentStepPickNum);
			m_okBtnStateCtrl.SetToUIStateExtra(flag ? "Active" : "Inactive", p2: false, p3: false);
			Debug.Log($"[PeakArenaBanPickUIController]RefreshOkBtnGrayState,canConfirm={flag}");
		}
	}

	public void RefreshTimer_RealTime()
	{
		PeakArenaRealTimeProcess realTimeProcess = Singleton<PeakArenaManager>.Instance.realTimeProcess;
		if (realTimeProcess.currentStage <= PeakArenaStage.AdjustHero || realTimeProcess.currentStage >= PeakArenaStage.BattleReady)
		{
			m_leftTimeTxt.text = Mathf.Ceil(realTimeProcess.timer).ToString();
			m_spareTimeTxt.text = "--";
		}
		else
		{
			m_leftTimeTxt.text = Mathf.Ceil(realTimeProcess.timer).ToString();
			m_spareTimeTxt.text = Mathf.Ceil(realTimeProcess.spareTimer).ToString();
		}
	}

	public void RefreshTimer_Playback()
	{
	}

	private void OnOkBtnClick()
	{
		if (ActionOnOkBtnClick != null)
		{
			ActionOnOkBtnClick();
		}
	}
}
