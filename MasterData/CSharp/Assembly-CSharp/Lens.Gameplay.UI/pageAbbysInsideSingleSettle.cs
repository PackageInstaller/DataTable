using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.UI;

[CSPage("pageAbbysInsideSingleSettle")]
public class pageAbbysInsideSingleSettle : PageFailureSettlement, IEscSystem, IUISystem
{
	protected override int m_configId => 80001;

	protected override bool m_showExitBtn => true;

	protected override bool m_showJumpParent => false;

	protected override bool m_showRestartBtn => true;

	protected override int m_exitConfigId => 64;

	protected override int m_restartConfigId => 62;

	protected override bool m_canJump => false;

	private AbbysStore m_abbysStore => StoreManager.GetStore<AbbysStore>();

	protected override void InitPage()
	{
		base.InitPage();
	}

	protected override void OnClickExit()
	{
		if (m_abbysStore.IsCurFightRotationExpired())
		{
			QuitAbyssChallengeForRotationUpdate();
		}
		else if (IsCurrentAbyssFirstRoom())
		{
			QuitAbyssChallenge();
		}
		else
		{
			ShowAbyssQuitConfirmTip();
		}
	}

	protected override void OnClickRestart()
	{
		if (m_abbysStore.IsCurFightRotationExpired())
		{
			QuitAbyssChallengeForRotationUpdate();
			return;
		}
		StoreManager.GetStore<AbbysStore>().ReqAbyssChallengeRetry((int errorCode, object msgData) =>
		{
			SetCloseUI();
			UIManager.Close(name);
			AzurWorld.playerMgr.myPlayerUnitAdapter.RevivePlayerUnit();
		});
	}

	private bool IsCurrentAbyssFirstRoom()
	{
		return !m_abbysStore.HasInterRoomProgress();
	}

	private void QuitAbyssChallenge()
	{
		m_abbysStore.PrepareAbyssQuitUIRestoreData();
		m_abbysStore.ReqAbyssChallengeQuit((int errorCode, object msgData) =>
		{
			SetCloseUI();
			UIManager.Close(name);
		});
	}

	private void QuitAbyssChallengeForRotationUpdate()
	{
		m_abbysStore.PrepareAbyssQuitUIRestoreData(forceMain: true, showRotationResetNotice: true);
		m_abbysStore.ReqAbyssChallengeQuit((int errorCode, object msgData) =>
		{
			if (errorCode <= 0)
			{
				SetCloseUI();
				UIManager.Close(name);
			}
		});
	}

	private void ShowAbyssQuitConfirmTip()
	{
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		pageCommonTipParams.txtTitle = TDWordsTable.GetValue("ui_abyys_exitConfirm_title");
		pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_abyys_exitConfirm_desc");
		pageCommonTipParams.txtConfirm = TDWordsTable.GetValue("ui_abyys_exitConfirm_save");
		pageCommonTipParams.txtCancel = TDWordsTable.GetValue("ui_abyys_exitConfirm_leave");
		pageCommonTipParams.confirmCallback = QuitAbyssChallenge;
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	void IEscSystem.OnEsc()
	{
		OnClickExit();
	}
}
