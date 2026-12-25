using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WithdrawUIController : UIControllerBase
{
	private bool m_canClickCancelButton;

	public WithDrawSnapShotUIController m_withdrawSnapShotUI;

	public bool m_isFabaoUIShow;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainUIState;

	[AutoBind("./TurnActionNumGroup/ActionNumText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_actionNumText;

	[AutoBind("./ButtonGroup/PreTurnButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_preTurnButton;

	[AutoBind("./ButtonGroup/NextTurnButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_nextTurnButton;

	[AutoBind("./ButtonGroup/PreTurnButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_preTurnButtonStateCtrl;

	[AutoBind("./ButtonGroup/NextTurnButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_nextTurnButtonStateCtrl;

	[AutoBind("./ButtonGroup/PreStepButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_preStepButton;

	[AutoBind("./ButtonGroup/NextStepButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_nextStepButton;

	[AutoBind("./ButtonGroup/PreStepButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_preStepButtonStateCtrl;

	[AutoBind("./ButtonGroup/NextStepButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_nextStepButtonStateCtrl;

	[AutoBind("./ButtonGroup/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_cancelButton;

	[AutoBind("./ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_confirmButton;

	[AutoBind("./ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_confirmButtonStateCtrl;

	[AutoBind("./ButtonGroup/ChooseTurnButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_chooseTurnButton;

	[AutoBind("./State", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_withDrawState;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_withdrawSnapShotUI = WithDrawSnapShotUIController.Create(transform);
		m_withdrawSnapShotUI.SetActiveSafely(p2: false);
	}

	public void StartWithdraw(bool p1)
	{
		m_canClickCancelButton = p1;
		m_mainUIState.SetToUIStateExtra("Show");
		Singleton<BattleWithdrawManager>.Instance.StartWithdraw(m_canClickCancelButton);
		m_cancelButton.SetActiveSafely(m_canClickCancelButton);
		m_mainUIState.SetActiveSafely(p2: true);
		UpdateActionNumText();
		UpdateBtnState();
		m_isFabaoUIShow = BattleUITask.GetUITask().IsShowFaBaoUI();
	}

	public void UpdateActionNumText()
	{
		m_actionNumText.text = $"{Singleton<BattleWithdrawManager>.Instance.GetCurCmdIndex()}/{Singleton<BattleWithdrawManager>.Instance.GetMaxCmdIndex()}";
	}

	public void UpdateBtnState()
	{
		m_preTurnButtonStateCtrl.SetToUIStateExtra(Singleton<BattleWithdrawManager>.Instance.canPreTurn ? "Normal" : "Grey");
		m_nextTurnButtonStateCtrl.SetToUIStateExtra(Singleton<BattleWithdrawManager>.Instance.canNextTurn ? "Normal" : "Grey");
		m_preStepButtonStateCtrl.SetToUIStateExtra(Singleton<BattleWithdrawManager>.Instance.canPreStep ? "Normal" : "Grey");
		m_nextStepButtonStateCtrl.SetToUIStateExtra(Singleton<BattleWithdrawManager>.Instance.canNextStep ? "Normal" : "Grey");
		m_confirmButtonStateCtrl.SetToUIStateExtra(Singleton<BattleWithdrawManager>.Instance.canWithDrawToCur ? "Normal" : "Grey");
		m_chooseTurnButton.SetActiveSafely(BattleHelper._0024eVb());
	}

	public void PlayClose()
	{
		m_withdrawSnapShotUI.m_hasLoadSnapShotData = false;
		m_mainUIState.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			m_mainUIState.SetActiveSafely(p2: false);
		});
	}

	public void PlayComplete()
	{
		m_withdrawSnapShotUI.m_hasLoadSnapShotData = false;
		m_mainUIState.SetToUIStateExtra("Complete", p2: false, p3: true, (bool p1) =>
		{
			m_mainUIState.SetActiveSafely(p2: false);
		});
	}

	public UIProcess ShowSnapShotUI(bool p1)
	{
		if (m_isFabaoUIShow)
		{
			BattleUITask.GetUITask().ShowOrHideFaBaoUI(!p1);
		}
		m_withDrawState.SetToUIStateExtra(p1 ? "RegretChess" : "Normal");
		return m_withdrawSnapShotUI.ShowMainUI(p1);
	}
}
