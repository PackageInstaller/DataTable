using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PVPInviteUIController : UIControllerBase
{
	private PVPInviteInfo m_inviteInfo;

	[AutoBind("./Detail/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerLevelText;

	[AutoBind("./Detail/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerNameText;

	[AutoBind("./Detail/PvpText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_pvpTxt;

	[AutoBind("./Detail/MapImageImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_mapTxt;

	[AutoBind("./Detail/DelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_cancelBtn;

	[AutoBind("./Detail/RightImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_confirmBtn;

	[AutoBind("./Detail/MapImageImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_mapBtn;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public void ShowInvite(PVPInviteInfo _1)
	{
		m_inviteInfo = _1;
		UpdateView();
		HandleCurPvpInvite();
	}

	public void CloseInvite()
	{
		m_inviteInfo = null;
		HandleCurPvpInvite();
	}

	public void Tick(float _1)
	{
		if (m_inviteInfo != null)
		{
			m_inviteInfo.m_overdueTime -= _1;
			if (m_inviteInfo.m_overdueTime <= 0f)
			{
				m_inviteInfo = null;
			}
			HandleCurPvpInvite();
		}
	}

	public void HandleCurPvpInvite()
	{
		if (CommonUITask.Instance.IsTeamInviteLocked())
		{
			gameObject.SetActiveSafely(_1: false);
			BattlePracticeMapDetailsUITask.PauseTask();
		}
		else if (m_inviteInfo == null)
		{
			gameObject.SetActiveSafely(_1: false);
			BattlePracticeMapDetailsUITask.PauseTask();
		}
		else
		{
			gameObject.SetActiveSafely(_1: true);
		}
	}

	private void UpdateView()
	{
		if (m_inviteInfo != null)
		{
			m_playerLevelText.text = m_inviteInfo.m_inviterLevel.ToString();
			m_playerNameText.text = m_inviteInfo.m_inviterName;
			if (m_inviteInfo.m_battleType == 22)
			{
				m_pvpTxt.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaBeInvited);
			}
			else if (m_inviteInfo.m_battleType == 60)
			{
				m_pvpTxt.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaPlusBeInvited);
			}
			else if (m_inviteInfo.m_battleType == 75)
			{
				m_pvpTxt.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_PeakArenaPlusBeInvited);
			}
			else
			{
				m_pvpTxt.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_ArenaBattleBeInvited);
			}
			PracticeMapUIData practiceMapInfo = BattlePracticeSelectMapUITask.GetPracticeMapInfo((BattleType)m_inviteInfo.m_battleType, m_inviteInfo.m_battleSceneId);
			if (practiceMapInfo != null)
			{
				m_mapTxt.text = practiceMapInfo.name;
			}
			else
			{
				m_mapTxt.text = "";
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_confirmBtn.onClick.AddListener(OnConfirmBtnClicked);
		m_cancelBtn.onClick.AddListener(OnCancelBtnClicked);
		m_mapBtn.onClick.AddListener(OnMapBtnClicked);
	}

	private void OnConfirmBtnClicked()
	{
		if (m_inviteInfo != null && m_inviteInfo.m_errorCode != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(m_inviteInfo.m_errorCode);
			ClosePanel();
			return;
		}
		BattlePracticeAcceptNetTask battlePracticeAcceptNetTask = new BattlePracticeAcceptNetTask();
		battlePracticeAcceptNetTask.EventOnStop += (Task task) =>
		{
			BattlePracticeAcceptNetTask battlePracticeAcceptNetTask2 = task as BattlePracticeAcceptNetTask;
			if (battlePracticeAcceptNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(battlePracticeAcceptNetTask2.Result);
			}
			ClosePanel();
		};
		battlePracticeAcceptNetTask.Start();
	}

	private void OnCancelBtnClicked()
	{
		BattlePracticeDeclineNetTask battlePracticeDeclineNetTask = new BattlePracticeDeclineNetTask();
		battlePracticeDeclineNetTask.EventOnStop += (Task task) =>
		{
			BattlePracticeDeclineNetTask battlePracticeDeclineNetTask2 = task as BattlePracticeDeclineNetTask;
			if (battlePracticeDeclineNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(battlePracticeDeclineNetTask2.Result);
			}
			ClosePanel();
		};
		battlePracticeDeclineNetTask.Start();
	}

	private void OnMapBtnClicked()
	{
		if (m_inviteInfo != null)
		{
			BattlePracticeMapDetailsUITask.StartTask((BattleType)m_inviteInfo.m_battleType, m_inviteInfo.m_battleSceneId, OnConfirmBtnClicked, OnCancelBtnClicked);
		}
	}

	public void ClosePanel()
	{
		m_inviteInfo = null;
		gameObject.SetActiveSafely(_1: false);
	}
}
