using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class GuildBattleMainUITask(string p1) : UITask(m_taskName)
{
	private ENGuildBattleMainPipe m_updateMask;

	public static readonly string m_taskName = "GuildBattleMainUITask";

	public GuildBattleMainUIController m_mainCtrl;

	private LayerDesc[] m_layers = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GuildBattleMainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnionBattlePrefab_ABS/UnionBattleMainUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_controllers = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GuildBattleMainUILayer",
			m_attachPath = "./",
			m_ctrlName = "GuildBattleMainUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GuildBattleMainUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layers;

	protected override UIControllerDesc[] UICtrlDescArray => m_controllers;

	public static void StartTaskAndClosePrev(UIIntent p1 = null, Action<bool> p2 = null)
	{
		if (GuildBattleMainUIUtil.IsGuildBattleValid())
		{
			UIIntentReturnable p3 = new UIIntentReturnable(p1, m_taskName);
			UIManager.Instance.StartUITaskWithPrepare(p3, p2, p3: true, null, PipLineOnLoadAllResCompleted);
		}
	}

	protected static void PipLineOnLoadAllResCompleted()
	{
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(m_taskName);
		UIIntentReturnable uIIntentReturnable = uITaskBase.CurrentIntent as UIIntentReturnable;
		uITaskBase.ReturnFromRedirectPipLineOnLoadAllResCompleted();
		if (uIIntentReturnable != null && uIIntentReturnable.PrevTaskIntent != null)
		{
			UIManager.Instance.PauseUITask(uIIntentReturnable.PrevTaskIntent.TargetTaskName);
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as GuildBattleMainUIController;
		m_mainCtrl.SetButtonClickListener("m_backBtn", OnBackBtnClick);
		m_mainCtrl.SetButtonClickListener("m_explainBtn", OnExplainBtnClick);
		m_mainCtrl.SetButtonClickListener("m_researchBtn", OnResearchBtnClick);
		m_mainCtrl.SetButtonClickListener("m_rankBtn", OnRankBtnClick);
		m_mainCtrl.SetButtonClickListener("m_reportBtn", OnReportBtnClick);
		m_mainCtrl.SetButtonClickListener("m_chatBtn", OnChatBtnClick);
		m_mainCtrl.SetButtonClickListener("m_applyBtn", OnApplyBtnClick);
		m_mainCtrl.SetButtonClickListener("m_applyBtn1", OnApplyBtnClick);
		m_mainCtrl.SetButtonClickListener("m_flagBtn", OnFlagBtnClick);
		m_mainCtrl.SetButtonClickListener("m_attackInstructionBtn", OnAttackInstructionClick);
		m_mainCtrl.EventOnTeamIconClick += OnTeamIconClick;
		m_mainCtrl.EventOnGuildItemClick += OnGuildItemClickCb;
		m_mainCtrl.EventOnNPCItemClick += OnNPCItemClickCb;
	}

	public override void PrepareForStartOrResume(UIIntent p1, Action<bool> p2)
	{
		GuildBattleMainUIUtil.SendGetGuildBattleInfoReq(p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipleLineFromIntent(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		m_currPipeLineCtx = GetPipeLineCtx();
		InitPipleLineFromIntent(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio();
		GuildBattleMainUIUtil.SendGetGuildBattleInfoReq((bool flag) =>
		{
			if (flag && State == TaskState.Running)
			{
				m_mainCtrl.UpdateTopStage();
			}
		});
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnPause()
	{
		RemovePlayerCtxNtf();
		base.OnPause();
	}

	protected override void OnStop()
	{
		RemovePlayerCtxNtf();
		base.OnStop();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			GuildBattleMainUIUtil.UpdateLastGuildBattleRedPointOpenUIDayOfYear(GuildBattleMainUIUtil.GetServerDayOfYear());
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
		int lastSeasonId = GuildBattleMainUIUtil.GetLastSeasonId();
		int severSeasonId = GuildBattleMainUIUtil.GetSeverSeasonId();
		if (lastSeasonId != severSeasonId)
		{
			GuildBattleMainUIUtil.UpdateLastStage(GuildBattleStage.None);
			GuildBattleMainUIUtil.UpdateLastDistances(null);
			GuildBattleMainUIUtil.UpdateLastStagePVERandomStates(null);
			GuildBattleMainUIUtil.UpdateLastBattleReplayIndex(0);
		}
		bool flag = UpdateNextMask();
		while (!flag)
		{
			flag = UpdateNextMask();
		}
		if (m_updateMask >= ENGuildBattleMainPipe.UpdateMainUI)
		{
			GuildBattleStage stage = GuildBattleMainUIUtil.GetStage();
			GuildBattleMainUIUtil.UpdateLastSeasonId(severSeasonId);
			GuildBattleMainUIUtil.UpdateLastStage(stage);
			GuildBattleMainUIUtil.UpdateLastDistances(new List<int>(m_mainCtrl.m_battleGroupCtrl.CurDistances));
		}
	}

	private bool UpdateNextMask()
	{
		GuildBattleStage lastStage = GuildBattleMainUIUtil.GetLastStage();
		GuildBattleStage stage = GuildBattleMainUIUtil.GetStage();
		if (m_updateMask == ENGuildBattleMainPipe.Start)
		{
			List<int> lastDistances = GuildBattleMainUIUtil.GetLastDistances();
			int num = ((lastDistances != null && lastDistances.Count > 0) ? lastDistances.get_Item(0) : 0);
			bool flag = IsGuildAnimationLate();
			int lastSeasonId = GuildBattleMainUIUtil.GetLastSeasonId();
			int severSeasonId = GuildBattleMainUIUtil.GetSeverSeasonId();
			Debug.Log($"GuildBattle M PipelineStart {lastSeasonId} {severSeasonId} {lastStage} {stage} {num} {flag}");
			m_mainCtrl.PipelineStart();
			m_mainCtrl.UpdateGuildPositons(flag);
		}
		m_updateMask++;
		if (m_updateMask == ENGuildBattleMainPipe.LastSeasonRank)
		{
			bool flag2 = GuildBattleUtil.CanOpenGradeSettle(p1: false);
			Debug.Log($"GuildBattle M CanOpenGradeSettle {flag2} ");
			if (flag2)
			{
				GuildBattleGradeSettleUITask.StartUITaskWithPrepare(m_currIntent);
				return true;
			}
		}
		if (m_updateMask == ENGuildBattleMainPipe.LastStageRank)
		{
			GuildBattleEntityScoreInfo guildBattleEntityScoreInfo = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024oyd() : null)?.GetGuildBattleEntityDynamicInfo().ScoreInfo;
			int num2 = guildBattleEntityScoreInfo?.LastBattleStageDistanceAddByFormation ?? 0;
			int num3 = guildBattleEntityScoreInfo?.LastBattleStageRank ?? 0;
			if (IsShowMyStageRank() && num3 > 0)
			{
				Debug.Log($"GuildBattleStageSettleUITask starttask {num3} {stage - 1} {num2}");
				GuildBattleStageSettleUITask.ShowLastStageRank(m_currIntent);
				return true;
			}
		}
		if (m_updateMask == ENGuildBattleMainPipe.ApplyHint && NeedShowApplyHintMessageBox())
		{
			ShowApplyHintMessageBox();
			return true;
		}
		if (m_updateMask == ENGuildBattleMainPipe.UpdateStage)
		{
			return false;
		}
		if (m_updateMask == ENGuildBattleMainPipe.GuildChangePosAni && IsGuildAnimationLate())
		{
			m_mainCtrl.GuildPositionAnimating(OnGuildMovingEnd);
			return true;
		}
		if (m_updateMask == ENGuildBattleMainPipe.UpdateBattleReplay)
		{
			m_mainCtrl.m_dynamicUICtrl.UpdateView();
			return false;
		}
		if (m_updateMask >= ENGuildBattleMainPipe.UpdateMainUI)
		{
			m_mainCtrl.UpdateView();
			m_updateMask = ENGuildBattleMainPipe.End;
			return true;
		}
		return false;
	}

	private void AddPlayerCtxNtf()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnReceiveChatMsg += OnChatInWorldChannelMessageNtf;
		}
	}

	private void RemovePlayerCtxNtf()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnReceiveChatMsg -= OnChatInWorldChannelMessageNtf;
		}
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_1202Mountain");
	}

	public void UpdateUIFromPipelineStart()
	{
		m_updateMask = ENGuildBattleMainPipe.Start;
		StartUpdatePipeLine();
	}

	private void InitPipleLineFromIntent(UIIntent p1)
	{
		AddPlayerCtxNtf();
		m_updateMask = ENGuildBattleMainPipe.Start;
	}

	private bool IsGuildAnimationLate()
	{
		GuildBattleStage lastStage = GuildBattleMainUIUtil.GetLastStage();
		GuildBattleStage stage = GuildBattleMainUIUtil.GetStage();
		if (stage <= GuildBattleStage.Battle_1 || stage == lastStage)
		{
			return false;
		}
		List<int> lastDistances = GuildBattleMainUIUtil.GetLastDistances();
		int num = lastDistances?.Count ?? 0;
		int battleGroupMaxScore = GuildBattleMainUIUtil.GetBattleGroupMaxScore();
		for (int i = 0; i < num; i++)
		{
			if (lastDistances.get_Item(i) < battleGroupMaxScore)
			{
				return true;
			}
		}
		return false;
	}

	private bool IsShowMyStageRank()
	{
		GuildBattleStage lastStage = GuildBattleMainUIUtil.GetLastStage();
		GuildBattleStage stage = GuildBattleMainUIUtil.GetStage();
		if (stage <= GuildBattleStage.Battle_1 || stage == lastStage)
		{
			return false;
		}
		List<int> lastDistances = GuildBattleMainUIUtil.GetLastDistances();
		int battleGroupMaxScore = GuildBattleMainUIUtil.GetBattleGroupMaxScore();
		return ((lastDistances != null && lastDistances.Count > 0) ? lastDistances.get_Item(0) : 0) < battleGroupMaxScore;
	}

	private bool NeedShowApplyHintMessageBox()
	{
		if (GuildBattleMainUIUtil.IsApply() || GuildBattleMainUIUtil.HaveCloseNextSeason())
		{
			return false;
		}
		if (GuildBattleMainUIUtil.GetLastGuildBattleOpenUIDayOfYear() == GuildBattleMainUIUtil.GetServerDayOfYear())
		{
			return false;
		}
		return true;
	}

	private void ShowApplyHintMessageBox()
	{
		bool flag = GuildBattleMainUIUtil.isMeChairOrViceChair();
		DateTime currServerTime = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GetCurrServerTime();
		GuildBattleMainUIUtil.UpdateLastGuildBattleOpenUIDayOfYear(GuildBattleMainUIUtil.GetServerDayOfYear());
		if (GuildBattleMainUIUtil.GetLastApplyHintSeasonId() != GuildBattleMainUIUtil.GetSeasonId() && MessageBox.NeedConfirm(ENMessageBoxConfirmMask.GuildBattleApplyHint))
		{
			string p = string.Format(flag ? ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBattleApplyHint) : ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBattleApplyHint_Person), UIUtility.TimeSpanToString3(GuildBattleMainUIUtil.GetNextSeasonStartTime() - currServerTime));
			if (flag)
			{
				MessageBox.Show(p, () =>
				{
					OnApplyBtnClick(null);
				}, OnApplyHintMessageBoxCancel, OnApplyHintMessageBoxToggleChange, ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBattleApplyNotHint), ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBattleApplyGo), ConfigDataUtils._0024thb(StringTableId.StringTableId_MessageBoxCancel));
			}
			else
			{
				MessageBox.Show(p, OnApplyHintMessageBoxCancel, OnApplyHintMessageBoxCancel, OnApplyHintMessageBoxToggleChange, ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBattleApplyNotHint), ConfigDataUtils._0024thb(StringTableId.StringTableId_MessageBoxSure), ConfigDataUtils._0024thb(StringTableId.StringTableId_MessageBoxCancel));
			}
		}
		else
		{
			OnApplyHintMessageBoxCancel();
		}
	}

	private void OnApplyHintMessageBoxToggleChange(bool p1)
	{
		MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.GuildBattleApplyHint, !p1);
		GuildBattleMainUIUtil.UpdateLastApplyHintSeasonId((!p1) ? (-1) : GuildBattleMainUIUtil.GetSeasonId());
	}

	private void OnApplyHintMessageBoxCancel()
	{
		StartUpdatePipeLine();
	}

	private void OnGuildMovingEnd()
	{
		m_mainCtrl.UpdatePVEItems();
		StartUpdatePipeLine();
	}

	private void OnBackBtnClick(UIControllerBase p1)
	{
		Stop();
		ReturnPrevUITask();
	}

	private void OnExplainBtnClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_GuildBattle);
	}

	private void OnResearchBtnClick(UIControllerBase p1)
	{
		if (GuildBattleMainUIUtil.IsInGuild())
		{
			GuildResearchUITask.StartTaskAndClosePrev(m_currIntent);
		}
	}

	private void OnReportBtnClick(UIControllerBase p1)
	{
		if (GuildBattleMainUIUtil.IsInGuild())
		{
			m_mainCtrl.m_dynamicUICtrl.UpdateToEnd();
			GuildBattleReportUITask.StartTask();
		}
	}

	private void OnRankBtnClick(UIControllerBase p1)
	{
		if (GuildBattleMainUIUtil.IsInGuild())
		{
			GuildBattleRewardUITask.StartUITask(m_currIntent);
		}
	}

	private void OnFlagBtnClick(UIControllerBase p1)
	{
		if (GuildBattleMainUIUtil.IsInGuild())
		{
			GuildBattleRewardUITask.StartUITask(m_currIntent, 1);
		}
	}

	private void OnAttackInstructionClick(UIControllerBase p1)
	{
		if (GuildBattleMainUIUtil.IsInGuild())
		{
			GuildBattleAttackInstructionUITask.StartTask(m_currIntent);
		}
	}

	private void OnChatBtnClick(UIControllerBase p1)
	{
		if (GuildBattleMainUIUtil.IsInGuild())
		{
			m_mainCtrl.m_chatScrollUICtrl.ClearChatMsg();
			ChatUITask.StartTask(ChatChannelType.Guild);
		}
	}

	private void OnApplyBtnClick(UIControllerBase p1)
	{
		if (GuildBattleMainUIUtil.IsInGuild())
		{
			if (GuildBattleMainUIUtil.isMatch())
			{
				GuildBattleRewardUITask.StartUITask(m_currIntent);
			}
			else
			{
				GuildBattleApplyUITask.StartTask(m_currIntent);
			}
		}
	}

	private void OnChatInWorldChannelMessageNtf(ChatChannelType p1, ChatInfo p2)
	{
		if (p1 == ChatChannelType.Guild && (p2.m_contentType == ChatContentType.Text || p2.m_contentType == ChatContentType.VoiceFile))
		{
			m_mainCtrl.m_chatScrollUICtrl.OnReceiveChatMsg(p2);
		}
	}

	private void OnTeamIconClick(GuildExpeditionTeamInfo p1, bool p2, int p3)
	{
		if (GuildBattleMainUIUtil.IsInGuild())
		{
			if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && projectUPlayerContext.GamePlayer._0024oyd().GetExpeditionTeam(p3) != null && projectUPlayerContext.GamePlayer._0024oyd().GetExpeditionTeam(p3).ColdState)
			{
				CommonUtility.ShowErrorCodeStringInfo(8104);
			}
			else
			{
				GuildBuildTeamUITask.StartTask(m_currIntent, p3);
			}
		}
	}

	private void OnGuildItemClickCb(bool p1, GuildBattleStage p2, int p3)
	{
		if (!GuildBattleMainUIUtil.IsInGuild())
		{
			return;
		}
		if (GuildBattleMainUIUtil.isBattleFinish())
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBattleBalance));
		}
		else if (p1)
		{
			if (!GuildBattleMainUIUtil.isInvalidStage() && !GuildBattleMainUIUtil.isMatch())
			{
				GuildBattleDefendSettingUITask.StartUITask(m_currIntent);
			}
		}
		else if (GuildBattleMainUIUtil.isBattle())
		{
			GuildBattleEntityGroupInfo.EntitySummary otherGuildSummaryByIdx = GuildBattleMainUIUtil.GetOtherGuildSummaryByIdx(p3);
			ulong p4 = ((otherGuildSummaryByIdx != null && otherGuildSummaryByIdx.GuildInfo != null) ? otherGuildSummaryByIdx.GuildInfo.GuildId : 0);
			GuildBattleAttackUITask.StartUITask(m_currIntent, p4);
		}
		else if (GuildBattleMainUIUtil.isDeployFinish())
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBattleMiddleBalance));
		}
		else
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBattleMainGuildDefendHint));
		}
	}

	private void OnNPCItemClickCb(int p1, string p2)
	{
		if (!GuildBattleMainUIUtil.IsInGuild())
		{
			return;
		}
		if (GuildBattleMainUIUtil.isBattleFinish())
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBattleBalance));
		}
		else if (!GuildBattleMainUIUtil.isInvalidStage() && !GuildBattleMainUIUtil.isMatch())
		{
			int curPveLevelGroupId = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024oyd().GetCurPveLevelGroupId(p1);
			if (curPveLevelGroupId > 0)
			{
				Debug.Log($"GuildBattle OnPVEItemClick libId={p1},groupId={curPveLevelGroupId},itemName={p2}");
				GuildBattlePVEUITask.StartUITask(m_currIntent, curPveLevelGroupId);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildBattlePVEMaxTimeHint));
			}
		}
	}
}
