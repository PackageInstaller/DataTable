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

	public void Tick(float p1)
	{
		if (bIgnore)
		{
			return;
		}
		mfTimer += p1;
		if (!(mfTimer > 2f))
		{
			return;
		}
		mfTimer = 0f;
		PeakArenaUIController.RefreshKOState(p1: true);
		if (PeakArenaUIController.mKOState.IsParticpant() && !PeakArenaUIController.mKOState.IsKOEnd() && PeakArenaDataUtils.GetMatchupInfoState(PeakArenaUIController.mKOState.MatchInfo.MatchupId) == ArenaKnockoutsMatchState.NotStarted)
		{
			int seconds = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_PlayOffPushSendBeforeTime_ForPlayer);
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
		gameObject.SetActiveSafely(p2: true);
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
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(PeakArenaUITask).Name, p2: false);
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

	private void StartShowFadeOutLoadingFadeIn(Action p1)
	{
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(p1);
	}

	private void OnUITaskLoadAllResCompleted(Type p1, bool p2 = true)
	{
		CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		UIUtility.FindUITaskWithType(p1)?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
	}

	private void OnCancelBtnClicked()
	{
		ClosePanel();
		bIgnore = true;
	}

	public void ClosePanel()
	{
		gameObject.SetActiveSafely(p2: false);
	}
}
