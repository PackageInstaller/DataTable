using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PeakArenaDecideFirstHandUIController : UIControllerBase
{
	public Action<PeakArenaPlayerType, bool> EventOnDecideFirstHand;

	private bool m_chooseFirstHand;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./FirstHandButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_firstBtn;

	[AutoBind("./FirstHandButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_firstBtnStateCtrl;

	[AutoBind("./AfterHandButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_secondBtn;

	[AutoBind("./AfterHandButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_secondBtnStateCtrl;

	[AutoBind("./CenterMap", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_mapRoot;

	[AutoBind("./Tip", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tipRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_firstBtn", OnFirstBtnClick);
		SetButtonClickListener("m_secondBtn", OnSecondBtnClick);
	}

	public void AutoActionOnDecideFirstHandTimeout()
	{
		Debug.Log("在这里处理选择先后手超时");
		if (IsMeAction())
		{
			OnDecideFirstHand(p1: true);
		}
	}

	public UIPlayingEffectInfo GetUIPlayInfo(bool p1)
	{
		if (p1 && IsShow())
		{
			return new UIPlayingEffectInfo(m_rootStateCtrl, "Show", p3: false, p4: true);
		}
		return null;
	}

	public void RefreshView()
	{
		bool flag = IsShow();
		gameObject.SetActiveSafely(flag);
		if (flag)
		{
			m_chooseFirstHand = true;
			RefreshBtn();
			RefreshTip();
			RefreshMap();
			m_rootStateCtrl.SetToUIStateExtra("Show", p2: false, p3: false);
		}
		Debug.Log($"[PeakArenaDecideFirstHandUIController]RefreshView,isShow={flag}");
	}

	private void RefreshBtn()
	{
		if (IsMeAction())
		{
			m_firstBtnStateCtrl.SetToUIStateExtra(m_chooseFirstHand ? "Selected" : "Unselected", p2: false, p3: false);
			m_secondBtnStateCtrl.SetToUIStateExtra(m_chooseFirstHand ? "Unselected" : "Selected", p2: false, p3: false);
		}
		else
		{
			m_firstBtnStateCtrl.SetToUIStateExtra("Close", p2: true, p3: false);
			m_secondBtnStateCtrl.SetToUIStateExtra("Close", p2: true, p3: false);
		}
	}

	private void RefreshTip()
	{
		m_tipRoot.SetActiveSafely(p2: false);
	}

	private void RefreshMap()
	{
		m_mapRoot.SetActiveSafely(p2: false);
	}

	private void OnFirstBtnClick(UIControllerBase p1)
	{
		m_chooseFirstHand = true;
		RefreshBtn();
	}

	private void OnSecondBtnClick(UIControllerBase p1)
	{
		m_chooseFirstHand = false;
		RefreshBtn();
	}

	public void OnOkBtnClick(UIControllerBase p1)
	{
		Debug.Log($"[PeakArenaDecideFirstHandUIController]OnOkBtnClick,IsMeAction={IsMeAction()}");
		if (IsMeAction())
		{
			OnDecideFirstHand(m_chooseFirstHand);
		}
		else
		{
			Debug.LogErrorFormat("PeakArenaDecideFirstHandUIController OnOkBtnClick非我方行动");
		}
	}

	private bool IsShow()
	{
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		if (!Singleton<PeakArenaManager>.Instance.isPlayback && currentProcess.currentStage == PeakArenaStage.DecideFirstHand)
		{
			return IsMeAction();
		}
		return false;
	}

	private bool IsMeAction()
	{
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		if (currentProcess.myRole != PeakArenaRoleType.Blue || currentProcess.whoDecideFirstHand != PeakArenaPlayerType.Blue)
		{
			if (currentProcess.myRole == PeakArenaRoleType.Red)
			{
				return currentProcess.whoDecideFirstHand == PeakArenaPlayerType.Red;
			}
			return false;
		}
		return true;
	}

	private void OnDecideFirstHand(bool p1)
	{
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		if (currentProcess.myRole == PeakArenaRoleType.Audience || currentProcess.isActionDone)
		{
			return;
		}
		Debug.Log($"[PeakArenaDecideFirstHandUIController]OnDecideFirstHand,isChooseFirstHand={p1}");
		if (currentProcess.currentStage != PeakArenaStage.DecideFirstHand)
		{
			return;
		}
		if (currentProcess.myRole == PeakArenaRoleType.Blue && currentProcess.whoDecideFirstHand == PeakArenaPlayerType.Blue)
		{
			if (EventOnDecideFirstHand != null)
			{
				EventOnDecideFirstHand(PeakArenaPlayerType.Blue, p1);
			}
		}
		else if (currentProcess.myRole == PeakArenaRoleType.Red && currentProcess.whoDecideFirstHand == PeakArenaPlayerType.Red)
		{
			if (EventOnDecideFirstHand != null)
			{
				EventOnDecideFirstHand(PeakArenaPlayerType.Red, p1);
			}
		}
		else
		{
			Debug.LogErrorFormat("PeakArenaDecideFirstHandUIController 动作行为方不符。动作行为=DecideFirstHand, myRole={0}, whoDecideFirstHand={1}", currentProcess.myRole, currentProcess.whoDecideFirstHand);
		}
	}
}
