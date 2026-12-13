using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class ArenaKOTipUIController : UIControllerBase
{
	public float mfTimer;

	public static bool bIgnore;

	[AutoBind("./Detail/DelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cancelBtn;

	[AutoBind("./Detail/RightImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmBtn;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public void UpdateView()
	{
		bool flag = Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle != null;
		m_confirmBtn.SetActiveSafely(!flag);
	}

	public void Tick(float _1)
	{
		if (bIgnore)
		{
			return;
		}
		mfTimer += _1;
		if (!(mfTimer > 2f))
		{
			return;
		}
		mfTimer = 0f;
		PeakArenaUIController.RefreshKOState(_1: true);
		if (PeakArenaUIController.mKOState.IsParticpant() && !PeakArenaUIController.mKOState.IsKOEnd() && PeakArenaDataUtils.GetMatchupInfoState(PeakArenaUIController.mKOState.MatchInfo.MatchupId) == ArenaKnockoutsMatchState.NotStarted)
		{
			int seconds = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_PlayOffPushSendBeforeTime_ForPlayer);
			if (PeakArenaUIController.mKOState.IsRoundStart(PeakArenaDataUtils.GetCurrServerTime() + new TimeSpan(0, 0, seconds)))
			{
				Show();
			}
			else
			{
				ClosePanel();
			}
		}
	}

	public void Show()
	{
		gameObject.SetActiveSafely(_1: true);
		UpdateView();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_confirmBtn.onClick.AddListener(OnConfirmBtnClicked);
		m_cancelBtn.onClick.AddListener(OnCancelBtnClicked);
	}

	private void OnConfirmBtnClicked()
	{
		ClosePanel();
		bIgnore = true;
		if ((Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle != null) || !PeakArenaUtils.IsFuncOpen())
		{
			return;
		}
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(PeakArenaUITask).Name, _1: false);
		if (uITaskBase != null && (uITaskBase.State == Task.TaskState.Running || uITaskBase.State == Task.TaskState.Init))
		{
			return;
		}
		UIManager.Instance.StopUITaskByGroup(4);
		StartShowFadeOutLoadingFadeIn(() =>
		{
			PeakArenaUITask.StartUITask(null, () =>
			{
				OnUITaskLoadAllResCompleted(typeof(PeakArenaUITask));
			});
		});
	}

	private void StartShowFadeOutLoadingFadeIn(Action _1)
	{
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(_1);
	}

	private void OnUITaskLoadAllResCompleted(Type _1, bool _1 = true)
	{
		CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		UIUtility.FindUITaskWithType(_1)?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
	}

	private void OnCancelBtnClicked()
	{
		ClosePanel();
		bIgnore = true;
	}

	public void ClosePanel()
	{
		gameObject.SetActiveSafely(_1: false);
	}
}
