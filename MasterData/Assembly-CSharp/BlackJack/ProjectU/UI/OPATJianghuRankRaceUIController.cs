using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATJianghuRankRaceUIController : OPATPanelBaseUIController
{
	private ILBOperationalActivityBase m_activityInfo;

	private ILBOperationalActivityBase m_sMatchActivityInfo;

	private ILBOperationalActivityBase m_sMatchChallengeActivityInfo;

	private OPATJianghuRacePanelUIController m_racePanelCtrl;

	private OPATJianghuChallengePanelUIController m_challengePanelCtrl;

	public CommonUIStateController m_raceButtonStateCtrl;

	public CommonUIStateController m_challengeButtonStateCtrl;

	public CommonUIStateController m_panelStateCtrl;

	public CommonUIStateController m_toggleStateCtrl;

	public GameObject m_racePanelRedPoint;

	public GameObject m_challengePanelRedPoint;

	public ButtonEx m_raceButton;

	public ButtonEx m_challengeButton;

	public ButtonEx m_descButton;

	public GameObject m_racePanelRoot;

	public GameObject m_challengePanelRoot;

	public Text m_bottomTipText;

	protected override void OnInit()
	{
		base.OnInit();
		m_raceButtonStateCtrl = transform.Find("Detail/SelectGroup/Options").GetComponent<CommonUIStateController>();
		m_challengeButtonStateCtrl = transform.Find("Detail/SelectGroup/Options01").GetComponent<CommonUIStateController>();
		m_panelStateCtrl = transform.Find("Detail").GetComponent<CommonUIStateController>();
		m_toggleStateCtrl = transform.Find("Detail/SelectGroup").GetComponent<CommonUIStateController>();
		m_raceButton = transform.Find("Detail/SelectGroup/Options").GetComponent<ButtonEx>();
		m_challengeButton = transform.Find("Detail/SelectGroup/Options01").GetComponent<ButtonEx>();
		m_descButton = transform.Find("Detail/PanelTitle/ExplainButton").GetComponent<ButtonEx>();
		m_racePanelRoot = transform.Find("Detail/Overall").gameObject;
		m_challengePanelRoot = transform.Find("Detail/ContentGroup").gameObject;
		m_bottomTipText = transform.Find("Detail/Below/Text").gameObject.GetComponent<Text>();
		m_racePanelRedPoint = transform.Find("Detail/SelectGroup/Options/ProfTagImage").gameObject;
		m_challengePanelRedPoint = transform.Find("Detail/SelectGroup/Options01/ProfTagImage (1)").gameObject;
		m_descButton.onClick.RemoveListener(OnDescButtonClick);
		m_descButton.onClick.AddListener(OnDescButtonClick);
		m_raceButton.onClick.RemoveListener(OnRaceButtonClick);
		m_raceButton.onClick.AddListener(OnRaceButtonClick);
		m_challengeButton.onClick.RemoveListener(OnChallengeButtonClick);
		m_challengeButton.onClick.AddListener(OnChallengeButtonClick);
		m_racePanelCtrl = GameObjectUtility.AddControllerToGameObject<OPATJianghuRacePanelUIController>(m_racePanelRoot);
		m_racePanelCtrl.EventOnGotoButtonClick += OnGotoButtonClick;
		m_racePanelCtrl.EventOnStrongCharBtnClick += OnPlayerStrongCharClickCb;
		m_racePanelCtrl.EventOnRefreshRedPoint += OnRefreshRedPoint;
		m_challengePanelCtrl = GameObjectUtility.AddControllerToGameObject<OPATJianghuChallengePanelUIController>(m_challengePanelRoot);
		m_challengePanelCtrl.EventOnGotoButtonClick += OnGotoButtonClick;
		m_challengePanelCtrl.EventOnRefreshRedPoint += OnRefreshRedPoint;
	}

	public override void UpdateInfo(ILBOperationalActivityBase _1)
	{
		base.UpdateInfo(_1);
		m_activityInfo = _1;
		if (_1 == null)
		{
			return;
		}
		m_sMatchActivityInfo = GameStaticVar.gamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_CliqueChallengeSparringMatch);
		m_sMatchChallengeActivityInfo = GameStaticVar.gamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_CliqueChallengeSMatchChallenge);
		if (m_sMatchActivityInfo != null)
		{
			foreach (ConfigDataCliqueChallengeSMatchInfo value in ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeSMatchInfo().Values)
			{
				if (m_sMatchActivityInfo._0024pIe() == value.ActivityId)
				{
					m_racePanelCtrl.Init(value, m_sMatchActivityInfo);
					break;
				}
			}
		}
		UpdatePanel(!m_challengeButtonStateCtrl.CheckCurrentUIState("Select"));
	}

	public void UpdatePanel(bool _1 = true)
	{
		if (m_sMatchActivityInfo != null || m_sMatchChallengeActivityInfo != null)
		{
			if (_1 && m_sMatchActivityInfo == null)
			{
				_1 = false;
			}
			if (!_1 && m_sMatchChallengeActivityInfo == null)
			{
				_1 = true;
			}
			m_raceButtonStateCtrl.SetToUIStateExtra(_1 ? "Select" : "UnSelect");
			m_raceButtonStateCtrl.SetActiveSafely(m_sMatchActivityInfo != null);
			m_challengeButtonStateCtrl.SetToUIStateExtra((!_1) ? "Select" : "UnSelect");
			m_challengeButtonStateCtrl.SetActiveSafely(m_sMatchChallengeActivityInfo != null);
			if (m_raceButtonStateCtrl.CheckCurrentUIState("Select"))
			{
				ConfigDataCliqueChallengeCliqueInfo configDataCliqueChallengeCliqueInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo((int)m_racePanelCtrl.MatchInfo.RacingCliqueType);
				m_racePanelCtrl.UpdatePanel();
				m_bottomTipText.SetTextSafely(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_OPATJianghuDaXiaRankTip), configDataCliqueChallengeCliqueInfo.Name));
				m_panelStateCtrl.SetToUIStateExtra("Content01");
				m_toggleStateCtrl.SetToUIStateExtra("Yellow");
			}
			else
			{
				m_challengePanelCtrl.UpdatePanel(m_sMatchChallengeActivityInfo);
				m_bottomTipText.SetTextSafely(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_OPATJianghuChallangePanelTip)));
				m_panelStateCtrl.SetToUIStateExtra("Content02");
				m_toggleStateCtrl.SetToUIStateExtra("Blue");
			}
			OnRefreshRedPoint();
		}
	}

	private void OnRaceButtonClick()
	{
		if (!m_raceButtonStateCtrl.CheckCurrentUIState("Select"))
		{
			UpdatePanel();
		}
	}

	private void OnChallengeButtonClick()
	{
		if (!m_challengeButtonStateCtrl.CheckCurrentUIState("Select"))
		{
			UpdatePanel(_1: false);
		}
	}

	private void OnDescButtonClick()
	{
		if (m_activityInfo != null)
		{
			ConfigDataOperationalActivityDescription configDataOperationalActivityDescription = ConfigDataLoader.Instance.GetConfigDataOperationalActivityDescription(m_activityInfo._0024pIe());
			if (configDataOperationalActivityDescription != null)
			{
				FunctionDescUITask.StartTask(configDataOperationalActivityDescription);
			}
		}
	}

	private void OnGotoButtonClick()
	{
		if (JianghuPracticeUtil.IsFuncOpen(_1: true))
		{
			OperateActivityUITask operateActivityUITask = UIManager.Instance.FindUITaskWithName(typeof(OperateActivityUITask).Name) as OperateActivityUITask;
			if (operateActivityUITask != null && operateActivityUITask.CurrentIntent is UIIntentReturnable && ((UIIntentReturnable)operateActivityUITask.CurrentIntent).PrevTaskIntent.TargetTaskName == typeof(JianghuPracticeMainUITask).Name)
			{
				operateActivityUITask.ClosePanel(null);
				return;
			}
			JianghuPracticeMainUITask.StartUITask((operateActivityUITask != null) ? operateActivityUITask.CurrentIntent : WorldMapUITask.Instance.CurrentIntent);
			operateActivityUITask?.Pause();
		}
	}

	private void OnRefreshRedPoint()
	{
		m_racePanelRedPoint.SetActiveSafely(_1: false);
		m_challengePanelRedPoint.SetActiveSafely(_1: false);
		JianghuPracticeUtil.UpdateSMatchRedPoint(() =>
		{
			m_racePanelRedPoint.SetActiveSafely(_1: true);
		});
		JianghuPracticeUtil.UpdateSMatchChallengeRedPoint(() =>
		{
			m_challengePanelRedPoint.SetActiveSafely(_1: true);
		});
		OperateActivityUITask.UpdateTask(m_activityInfo._0024PIe());
	}

	private void OnPlayerStrongCharClickCb(UserSummary _1)
	{
		if (!(_1.UserId == GameStaticVar.gamePlayer._0024ojD()))
		{
			UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(OperateActivityUITask).Name);
			PlayerSimpleInfoUITask playerSimpleInfoUITask = PlayerSimpleInfoUITask.ShowPlayerSimpleInfoPanel(_1, Vector3.zero, PostionType.Left, (uITaskBase != null) ? uITaskBase.CurrentIntent : WorldMapUITask.Instance.CurrentIntent);
			if (playerSimpleInfoUITask != null)
			{
				playerSimpleInfoUITask.EventOnClose += PlayerSimpleInfoUITask_OnClose;
				playerSimpleInfoUITask.EventOnBusinessCard += PlayerSimpleInfoUITask_GetBusinessCard;
			}
		}
	}

	private void PlayerSimpleInfoUITask_OnClose(PlayerSimpleInfoUITask _1)
	{
		if (_1 != null)
		{
			_1.EventOnClose -= PlayerSimpleInfoUITask_OnClose;
			_1.EventOnBusinessCard -= PlayerSimpleInfoUITask_GetBusinessCard;
		}
	}

	private void PlayerSimpleInfoUITask_GetBusinessCard(PlayerSimpleInfoUITask _1, UserSummary _1)
	{
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(OperateActivityUITask).Name);
		PlayerCardUITask.GetBussinessCardAndStartUITask((uITaskBase != null) ? uITaskBase.CurrentIntent : WorldMapUITask.Instance.CurrentIntent, _1.UserId);
	}
}
