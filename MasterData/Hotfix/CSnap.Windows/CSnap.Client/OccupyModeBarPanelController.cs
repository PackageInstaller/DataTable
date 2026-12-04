#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CSnap.UIFramework;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class OccupyModeBarPanelController : APanelController
{
	private MonoOccupyModeBarPanelController monoData;

	private HudState _hudState = HudState.ShowMiniMap | HudState.GameResultHideUI | HudState.PlotHideUI | HudState.TimelineHideUI;

	public Color TeamColor = new Color(92f / 255f, 200f / 255f, 252f / 255f, 1f);

	public Color EnemyColor = new Color(1f, 111f / 255f, 111f / 255f, 1f);

	public Color EmptyColor = new Color(0.8f, 0.8f, 0.8f, 1f);

	private OccupyGameModeComponent gameModeComponent;

	private int _localPlayerTeamId = -1;

	private float teamCompeteProgress;

	private float teamVictoryProgress1;

	private float teamVictoryProgress2;

	private static List<float> teamVictoryCrossProgress = new List<float> { 0.9f, 0.8f, 0.5f };

	private List<float> teamVictoryCrossProgressPercent1 = new List<float>();

	private List<float> teamVictoryCrossProgressPercent2 = new List<float>();

	private float LastVictoryChangeTime = -1f;

	private float LastCompeteChangeTime = -1f;

	private float competeSpeed;

	private float ProgressRollbackTimeStamp;

	private float NeedOverTime;

	private static int teamM1 = 0;

	private static int teamM2 = 0;

	private World _world;

	private Dictionary<int, int> gmVictoryValue = new Dictionary<int, int>();

	private Dictionary<int, int> gmMemberValue = new Dictionary<int, int>();

	private int currentBGId = 20001;

	private bool unlock;

	private int currentCompeteTeam;

	private static string AliasString;

	private static string EnemyString;

	private static string RisingAudio = "play_ui_occupy_rising";

	private static string EnemyAudio = "play_ui_occupy_falling";

	private static string GetTargetPointAudio = "play_ui_occupy_gettargetpoint";

	private static string LoseTargetPointAudio = "play_ui_occupy_losetargetpoint";

	private static string CountdownAudio = "play_ui_occupy_countdown";

	private static string BeginAudio = "play_ui_occupy_begin";

	private static string FightingAudio = "play_ui_occupy_fighting";

	private static string OvertimeAudio = "play_ui_occupy_overtime";

	private static string StopFightingAudio = "stop_ui_occupy_fighting";

	private static string StopRisingAudio = "stop_ui_occupy_rising";

	private static string StopEnemyAudio = "stop_ui_occupy_falling";

	private static string StopCountdownAudio = "stop_ui_occupy_countdown";

	private string currentPlayerAudioName;

	private bool countDownAudio;

	private uint competeAudioId;

	private uint overTimeAudioId;

	private Animation goFxBAnim;

	private Animation goFxRAnim;

	private IMessageSystem messageService;

	private BattlePvpTeamHeadItem _teamHeadItem;

	private int LocalPlayerTeamId
	{
		get
		{
			if (_localPlayerTeamId < 0)
			{
				World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
				if (LevelUtils.ChecKWorldValid(world))
				{
					gameModeComponent = MonoSingleton<UIViewManager>.Instance.GetWorld().GetSingletonComponent<OccupyGameModeComponent>(createNew: false);
					if (gameModeComponent == null)
					{
						Log.Error("[OccupyModeBarPanelController] OccupyGameModeComponent 不存在，是否是模式错误？");
					}
					Entity entity = PawnUtil.LocalRoleEntity(world);
					if (entity != null)
					{
						_localPlayerTeamId = (int)TeamUtils.GetTeamGroupId(world, entity);
					}
				}
				else
				{
					CSnapLogInstance.Error("[OccupyModeBarPanelController] world is null");
				}
			}
			return _localPlayerTeamId;
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		ResetAllData();
		AddUpdate();
		Signals.Get<OnGetOccupyModeMemberSignal>().Dispatch();
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (messageService == null)
		{
			messageService = world.GetService<IMessageSystem>("MessageService");
		}
		messageService?.AddListenerCB<EGameMatchPhase, EGameMatchPhase>(3011u, ResetAllData);
		Signals.Get<OccupyModeMemberChangeSignal>().AddListener(OnMemberChange);
		Signals.Get<OccupyModeGmVictoryChangeSignal>().AddListener(SetGmVictoryValue);
		Signals.Get<OccupyModeGmMemberChangeSignal>().AddListener(SetGmMemberValue);
		Signals.Get<OccupyModeReliableDataSignal>().AddListener(OnDataRectification);
		Signals.Get<OnMatchPhaseChangeSignal>().AddListener(OnMatchPhaseChangeSignalTrigger);
		_teamHeadItem.InitPlayerData();
	}

	protected override void OnClose()
	{
		_teamHeadItem.Release();
		messageService?.RemoveListenerCB<EGameMatchPhase, EGameMatchPhase>(3011u, ResetAllData);
		messageService = null;
		Signals.Get<OccupyModeMemberChangeSignal>().RemoveListener(OnMemberChange);
		Signals.Get<OccupyModeGmVictoryChangeSignal>().RemoveListener(SetGmVictoryValue);
		Signals.Get<OccupyModeGmMemberChangeSignal>().RemoveListener(SetGmMemberValue);
		Signals.Get<OccupyModeReliableDataSignal>().RemoveListener(OnDataRectification);
		Signals.Get<OnMatchPhaseChangeSignal>().RemoveListener(OnMatchPhaseChangeSignalTrigger);
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		RemoveUpdate();
		_world = null;
		ParamReset();
		goFxBAnim = null;
		goFxRAnim = null;
		base.OnClose();
	}

	private void ParamReset()
	{
		_world = null;
		_localPlayerTeamId = -1;
		gmVictoryValue.Clear();
		gmMemberValue.Clear();
		gameModeComponent = null;
		teamCompeteProgress = 0f;
		teamVictoryProgress1 = 0f;
		teamVictoryProgress2 = 0f;
		LastVictoryChangeTime = -1f;
		LastCompeteChangeTime = -1f;
		competeSpeed = 0f;
		ProgressRollbackTimeStamp = -1f;
		NeedOverTime = -1f;
		teamM1 = 0;
		teamM2 = 0;
	}

	private void ResetAllData(EGameMatchPhase oldValue, EGameMatchPhase newValue)
	{
		if (newValue == EGameMatchPhase.kMatchPhase2)
		{
			ResetAllData(clearAllProgress: true);
		}
	}

	private void ResetAllData(bool clearAllProgress = false)
	{
		ParamReset();
		unlock = false;
		_localPlayerTeamId = -1;
		LocalizationManager.Instance.TryGetLanguage(925uL, out AliasString);
		LocalizationManager.Instance.TryGetLanguage(926uL, out EnemyString);
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (!LevelUtils.ChecKWorldValid(world))
		{
			CSnapLogInstance.Error("[OccupyModeBarPanelController] world is null");
			return;
		}
		CSnapLogInstance.Publish($"[OccupyModeBarPanelController] Check Player Team:{LocalPlayerTeamId}");
		TbGameConst tbGameConst = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbGameConst;
		if (gameModeComponent == null)
		{
			Log.Error("[OccupyModeBarPanelController] OccupyGameModeComponent 不存在，是否是模式错误？");
			return;
		}
		gameModeComponent.SetTableConfig(tbGameConst.Get(60014).IntArray, tbGameConst.Get(60015).IntData, tbGameConst.Get(60016).FloatData, tbGameConst.Get(60017).IntData, tbGameConst.Get(60018).IntData, tbGameConst.Get(60019).IntData, tbGameConst.Get(60020).FloatData, tbGameConst.Get(60021).IntData, tbGameConst.Get(61001).FloatArray, tbGameConst.Get(61002).FloatArray);
		currentBGId = 20001;
		UIUtils.SetImageAsync(currentBGId, monoData.imgOccupyFrm);
		currentCompeteTeam = 0;
		teamCompeteProgress = (clearAllProgress ? 0f : gameModeComponent.TeamCompeteProgress);
		teamVictoryProgress1 = (clearAllProgress ? 0f : gameModeComponent.TeamVictoryProgress1);
		teamVictoryProgress2 = (clearAllProgress ? 0f : gameModeComponent.TeamVictoryProgress2);
		teamVictoryCrossProgressPercent1.Clear();
		teamVictoryCrossProgressPercent2.Clear();
		foreach (float item in teamVictoryCrossProgress)
		{
			if (teamVictoryProgress1 < item)
			{
				teamVictoryCrossProgressPercent1.Add(item);
			}
			if (teamVictoryProgress2 < item)
			{
				teamVictoryCrossProgressPercent2.Add(item);
			}
		}
		CSnapLogInstance.Publish($"[OccupyModeBarPanelController] teamCompeteProgress:{teamCompeteProgress} teamVictoryProgress1:{teamVictoryProgress1} teamVictoryProgress2:{teamVictoryProgress2}");
		CSnapLogInstance.Publish($"[OccupyModeBarPanelController] LastCompeteChangeTime:{LastCompeteChangeTime} LastVictoryChangeTime:{LastVictoryChangeTime}");
		float num = (clearAllProgress ? 0f : (GetTeamVictoryValue(LocalPlayerTeamId) / (float)gameModeComponent.GetVictoryMax()));
		monoData.txtOccupyVictoryProgress1.text = num.ToString("P0");
		num = (clearAllProgress ? 0f : (GetTeamVictoryValue((LocalPlayerTeamId != 1) ? 1 : 2) / (float)gameModeComponent.GetVictoryMax()));
		monoData.txtOccupyVictoryProgress2.text = num.ToString("P0");
		num = (clearAllProgress ? 0f : (teamCompeteProgress / (float)gameModeComponent.GetCompeteMax()));
		monoData.imgOccupyBarForward.fillAmount = num;
		ProgressRollbackTimeStamp = gameModeComponent.ProgressRollbackTimeStamp;
		NeedOverTime = gameModeComponent.NeedOverTime;
		_world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		UIUtils.SetActive(monoData.goFxB, flag: false);
		UIUtils.SetActive(monoData.goFxR, flag: false);
		goFxBAnim = monoData.goFxB.GetComponent<Animation>();
		goFxRAnim = monoData.goFxR.GetComponent<Animation>();
		UIUtils.SetActive(monoData.goTeamM1, flag: false);
		UIUtils.SetActive(monoData.goTeamM2, flag: false);
		UIUtils.SetActive(monoData.goCompete, flag: false);
		UIUtils.SetActive(monoData.goOverTimeProgress, flag: false);
		UIUtils.SetActive(monoData.txtOccupyProgress.gameObject, flag: false);
		GameStateComponent singletonComponent = world.GetSingletonComponent<GameStateComponent>();
		bool flag = singletonComponent.NumVictoryRounds > 1;
		UIUtils.SetActive(monoData.transScoreItem.gameObject, flag);
		if (flag)
		{
			UIUtils.SetActive(monoData.goScoreBlueTeam, flag: true);
			UIUtils.SetActive(monoData.goScoreRedTeam, flag: true);
			monoData.goScoreBlueTeam.GetComponent<BattleScoreItemController>().InitCurrentGameScore();
			monoData.goScoreRedTeam.GetComponent<BattleScoreItemController>().InitCurrentGameScore();
			monoData.goScoreBlueTeam.GetComponent<BattleScoreItemController>().SetCurrentGameScore(LocalPlayerTeamId);
			monoData.goScoreRedTeam.GetComponent<BattleScoreItemController>().SetCurrentGameScore(singletonComponent.VictoryRoundsCountList.Count - LocalPlayerTeamId + 1);
		}
	}

	protected override void OnUpdate()
	{
		_teamHeadItem.UpdateTeam();
		float commandFrameTime = _world.CommandFrameTime;
		float num = gameModeComponent.ProgressUnlockTimeStamp - commandFrameTime;
		if (gameModeComponent.ProgressUnlockTimeStamp > 0f)
		{
			UIUtils.SetActive(monoData.txtOccupyProgress.gameObject, num > 0f);
			if (num > 0f)
			{
				if ((double)num > 2.95 && num < 3f && currentPlayerAudioName != BeginAudio)
				{
					AudioManager.Instance.PostVFXEvent(BeginAudio);
					currentPlayerAudioName = BeginAudio;
				}
				monoData.txtOccupyProgress.SetText(18135uL, $"{num:N0}");
			}
			else if (!unlock)
			{
				unlock = true;
				CheckMemberTipsShow();
			}
		}
		else
		{
			UIUtils.SetActive(monoData.txtOccupyProgress.gameObject, flag: false);
		}
		if (commandFrameTime <= gameModeComponent.ProgressUnlockTimeStamp || !LevelUtils.CheckMatchPhase(_world, EGameMatchPhaseExtend.kMatchRoundInProgress))
		{
			LastCompeteChangeTime = -1f;
			LastVictoryChangeTime = -1f;
			return;
		}
		float commandFrameTime2 = _world.CommandFrameTime;
		float num2 = gameModeComponent.NeedOverTime - commandFrameTime2;
		bool flag = gameModeComponent.CheckInOverTime(commandFrameTime2);
		bool flag2 = GetTeamMemberCount(1) > 0 && GetTeamMemberCount(2) > 0;
		if (flag2)
		{
			if (currentPlayerAudioName == RisingAudio)
			{
				AudioManager.Instance.PostVFXEvent(StopRisingAudio);
				currentPlayerAudioName = "";
			}
			if (currentPlayerAudioName == EnemyAudio)
			{
				AudioManager.Instance.PostVFXEvent(StopEnemyAudio);
				currentPlayerAudioName = "";
			}
			if (competeAudioId == 0)
			{
				competeAudioId = AudioManager.Instance.PostVFXEvent(FightingAudio);
			}
			monoData.txtCompete.GetComponent<Animation>()?.Play();
		}
		else if (competeAudioId != 0)
		{
			competeAudioId = AudioManager.Instance.PostVFXEvent(StopFightingAudio);
			competeAudioId = 0u;
		}
		UIUtils.SetActive(monoData.goCompete, (num <= 0f && !flag) & flag2);
		UIUtils.SetActive(monoData.goOverTimeProgress.gameObject, flag);
		if (flag)
		{
			float currentOverTimeMax = gameModeComponent.GetCurrentOverTimeMax(commandFrameTime2);
			float num3 = ((flag2 || gameModeComponent.OwnedTeamGroupId != gameModeComponent.CompeteTeamGroupId) ? 1f : (num2 / currentOverTimeMax));
			monoData.imgOccupyOverTimeProgress.fillAmount = num3;
			monoData.goHand.transform.GetComponent<RectTransform>().anchoredPosition = new Vector2(monoData.imgOccupyOverTimeProgress.GetComponent<RectTransform>().rect.width * num3, 0f);
			if (overTimeAudioId == 0)
			{
				overTimeAudioId = AudioManager.Instance.PostVFXEvent(OvertimeAudio);
			}
		}
		else if (overTimeAudioId != 0)
		{
			AudioManager.Instance.StopPlayingID(overTimeAudioId);
			overTimeAudioId = 0u;
		}
		var (num4, playerCount) = CalcCurTeamId();
		switch (num4)
		{
		case -2:
			HandleContention();
			break;
		case -1:
			HandleNoOccupation(_world);
			if (currentPlayerAudioName == RisingAudio)
			{
				AudioManager.Instance.PostVFXEvent(StopRisingAudio);
				currentPlayerAudioName = "";
			}
			if (currentPlayerAudioName == EnemyAudio)
			{
				AudioManager.Instance.PostVFXEvent(StopEnemyAudio);
				currentPlayerAudioName = "";
			}
			break;
		default:
			HandleTeamOccupation(_world, num4, playerCount);
			break;
		}
		teamCompeteProgress = math.min(math.max(0f, teamCompeteProgress), gameModeComponent.GetCompeteMax());
		float fillAmount = teamCompeteProgress / (float)gameModeComponent.GetCompeteMax();
		monoData.imgOccupyBarForward.fillAmount = fillAmount;
		VictoryAddValue(_world);
		fillAmount = GetTeamVictoryValue(LocalPlayerTeamId) / (float)gameModeComponent.GetVictoryMax();
		fillAmount = Mathf.Min(math.floor(fillAmount * 100f) / 100f, flag ? 0.99f : 1f);
		monoData.txtOccupyVictoryProgress1.text = fillAmount.ToString("P0");
		fillAmount = GetTeamVictoryValue((LocalPlayerTeamId != 1) ? 1 : 2) / (float)gameModeComponent.GetVictoryMax();
		fillAmount = Mathf.Min(math.floor(fillAmount * 100f) / 100f, flag ? 0.99f : 1f);
		monoData.txtOccupyVictoryProgress2.text = fillAmount.ToString("P0");
		if (LocalPlayerTeamId > 0 && gameModeComponent.OwnedTeamGroupId == LocalPlayerTeamId)
		{
			if (currentBGId != 20002)
			{
				UIUtils.SetImageAsync(20002, monoData.imgOccupyFrm);
				currentBGId = 20002;
				UIUtils.SetActive(monoData.goFxB, LocalPlayerTeamId == gameModeComponent.OwnedTeamGroupId);
				UIUtils.SetActive(monoData.goFxR, LocalPlayerTeamId != gameModeComponent.OwnedTeamGroupId);
				goFxBAnim?.Play();
				bool flag3 = LocalPlayerTeamId == gameModeComponent.OwnedTeamGroupId;
				ShowBroadCast(1819, !flag3, flag3 ? AliasString : EnemyString);
				AudioManager.Instance.PostVFXEvent(StopRisingAudio);
				AudioManager.Instance.PostVFXEvent(StopEnemyAudio);
				AudioManager.Instance.PostVFXEvent((gameModeComponent.CompeteTeamGroupId == LocalPlayerTeamId) ? GetTargetPointAudio : LoseTargetPointAudio);
				currentPlayerAudioName = "";
			}
		}
		else if (LocalPlayerTeamId > 0 && gameModeComponent.OwnedTeamGroupId > 0)
		{
			if (currentBGId != 20003)
			{
				UIUtils.SetImageAsync(20003, monoData.imgOccupyFrm);
				currentBGId = 20003;
				UIUtils.SetActive(monoData.goFxB, LocalPlayerTeamId == gameModeComponent.OwnedTeamGroupId);
				UIUtils.SetActive(monoData.goFxR, LocalPlayerTeamId != gameModeComponent.OwnedTeamGroupId);
				goFxRAnim?.Play();
				bool flag4 = LocalPlayerTeamId == gameModeComponent.OwnedTeamGroupId;
				ShowBroadCast(1819, !flag4, flag4 ? AliasString : EnemyString);
				AudioManager.Instance.PostVFXEvent(StopRisingAudio);
				AudioManager.Instance.PostVFXEvent(StopEnemyAudio);
				AudioManager.Instance.PostVFXEvent((gameModeComponent.CompeteTeamGroupId == LocalPlayerTeamId) ? GetTargetPointAudio : LoseTargetPointAudio);
				currentPlayerAudioName = "";
			}
		}
		else if (currentBGId != 20001)
		{
			UIUtils.SetImageAsync(20001, monoData.imgOccupyFrm);
			currentBGId = 20001;
			UIUtils.SetActive(monoData.goFxB, flag: false);
			UIUtils.SetActive(monoData.goFxR, flag: false);
		}
		if (gameModeComponent.CompeteTeamGroupId == LocalPlayerTeamId)
		{
			monoData.imgOccupyBarForward.color = TeamColor;
		}
		else if (gameModeComponent.CompeteTeamGroupId > 0)
		{
			monoData.imgOccupyBarForward.color = EnemyColor;
		}
		else
		{
			monoData.imgOccupyBarForward.color = EmptyColor;
		}
		CheckVictoryValueTips();
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
		}
		else
		{
			Show();
		}
	}

	public void OnMemberChange(int m1, int m2)
	{
		teamM1 = m1;
		teamM2 = m2;
		CheckMemberTipsShow();
	}

	public void CheckMemberTipsShow()
	{
		int teamMemberCount = GetTeamMemberCount(1);
		int teamMemberCount2 = GetTeamMemberCount(2);
		if (LocalPlayerTeamId == 1)
		{
			UIUtils.SetActive(monoData.goTeamM1, unlock && GetTeamMemberCount(1) > 0);
			UIUtils.SetActive(monoData.goTeamM2, unlock && GetTeamMemberCount(2) > 0);
			monoData.txtOccupyTeamMember1.text = teamMemberCount.ToString();
			monoData.txtOccupyTeamMember2.text = teamMemberCount2.ToString();
		}
		else
		{
			UIUtils.SetActive(monoData.goTeamM2, unlock && GetTeamMemberCount(1) > 0);
			UIUtils.SetActive(monoData.goTeamM1, unlock && GetTeamMemberCount(2) > 0);
			monoData.txtOccupyTeamMember2.text = teamMemberCount.ToString();
			monoData.txtOccupyTeamMember1.text = teamMemberCount2.ToString();
		}
	}

	private (int, int) CalcCurTeamId()
	{
		if (GetTeamMemberCount(1) > 0 && GetTeamMemberCount(2) == 0)
		{
			return (1, GetTeamMemberCount(1));
		}
		if (GetTeamMemberCount(2) > 0 && GetTeamMemberCount(1) == 0)
		{
			return (2, GetTeamMemberCount(2));
		}
		if (GetTeamMemberCount(1) > 0 && GetTeamMemberCount(2) > 0)
		{
			return (-2, 0);
		}
		if (GetTeamMemberCount(1) == 0)
		{
			GetTeamMemberCount(2);
			return (-1, 0);
		}
		return (-1, 0);
	}

	private void HandleContention()
	{
		if (gameModeComponent.CurrentState != OccupyStateEnum.Contention)
		{
			gameModeComponent.CurrentState = OccupyStateEnum.Contention;
			LastCompeteChangeTime = -1f;
		}
	}

	private void HandleNoOccupation(World world)
	{
		float commandFrameTime = world.CommandFrameTime;
		if (gameModeComponent.CurrentState != OccupyStateEnum.NoOccupation)
		{
			ProgressRollbackTimeStamp = commandFrameTime + gameModeComponent.GetCompeteAutoBackUnlockTime();
			gameModeComponent.CurrentState = OccupyStateEnum.NoOccupation;
			LastCompeteChangeTime = -1f;
		}
		if (commandFrameTime >= ProgressRollbackTimeStamp)
		{
			TryDoAutoBack(world);
		}
	}

	private void TryDoAutoBack(World world)
	{
		if (teamCompeteProgress > 0f)
		{
			DoReduceValue(world);
		}
	}

	private void HandleTeamOccupation(World world, int curTeamId, int playerCount)
	{
		if (gameModeComponent.CurrentState != (OccupyStateEnum)curTeamId)
		{
			LastCompeteChangeTime = world.CommandFrameTime;
			gameModeComponent.CurrentState = (OccupyStateEnum)curTeamId;
		}
		if (gameModeComponent.CompeteTeamGroupId <= 0)
		{
			LastCompeteChangeTime = world.CommandFrameTime;
			return;
		}
		if (gameModeComponent.CompeteTeamGroupId == curTeamId)
		{
			DoAddValue(world, playerCount, curTeamId);
			return;
		}
		if (currentPlayerAudioName == RisingAudio)
		{
			AudioManager.Instance.PostVFXEvent(StopRisingAudio);
			currentPlayerAudioName = "";
		}
		if (currentPlayerAudioName == EnemyAudio)
		{
			AudioManager.Instance.PostVFXEvent(StopEnemyAudio);
			currentPlayerAudioName = "";
		}
		SwitchTeamOccupation(world, curTeamId, playerCount);
	}

	private void SwitchTeamOccupation(World world, int currentTeam, int playerCount)
	{
		if (teamCompeteProgress >= (float)gameModeComponent.GetCompeteMax() && gameModeComponent.OwnedTeamGroupId != currentTeam)
		{
			teamCompeteProgress = 0f;
		}
		if (teamCompeteProgress != 0f || gameModeComponent.CompeteTeamGroupId == currentTeam)
		{
			DoReduceValue(world, playerCount);
		}
	}

	private void DoReduceValue(World world, int playerCount = 0)
	{
		if (LastCompeteChangeTime < 0f)
		{
			LastCompeteChangeTime = world.CommandFrameTime;
			return;
		}
		float timeDis = world.CommandFrameTime - LastCompeteChangeTime;
		teamCompeteProgress -= gameModeComponent.CompeteNeedReduce(playerCount, timeDis);
		if (teamCompeteProgress <= 0f)
		{
			teamCompeteProgress = 0f;
			LastCompeteChangeTime = -1f;
			LastVictoryChangeTime = -1f;
		}
		LastCompeteChangeTime = world.CommandFrameTime;
	}

	private void DoAddValue(World world, int playerCount, int curTeamId)
	{
		if (LastCompeteChangeTime < 0f)
		{
			LastCompeteChangeTime = world.CommandFrameTime;
		}
		else
		{
			if (curTeamId < 0)
			{
				return;
			}
			if (curTeamId != gameModeComponent.OwnedTeamGroupId)
			{
				float timeDis = world.CommandFrameTime - LastCompeteChangeTime;
				teamCompeteProgress += gameModeComponent.CompeteNeedIncrease(playerCount, timeDis);
				if (gameModeComponent.CompeteTeamGroupId == LocalPlayerTeamId)
				{
					if (currentPlayerAudioName != RisingAudio)
					{
						float percent = teamCompeteProgress / (float)gameModeComponent.GetCompeteMax();
						AudioManager.Instance.PostVFXSeekEvent(RisingAudio, percent);
						currentPlayerAudioName = RisingAudio;
					}
				}
				else if (currentPlayerAudioName != EnemyAudio)
				{
					float percent2 = teamCompeteProgress / (float)gameModeComponent.GetCompeteMax();
					AudioManager.Instance.PostVFXSeekEvent(EnemyAudio, percent2);
					currentPlayerAudioName = EnemyAudio;
				}
				if (teamCompeteProgress >= (float)gameModeComponent.GetCompeteMax())
				{
					teamCompeteProgress = gameModeComponent.GetCompeteMax();
					if (gameModeComponent.OwnedTeamGroupId != gameModeComponent.CompeteTeamGroupId)
					{
						gameModeComponent.OwnedTeamGroupId = gameModeComponent.CompeteTeamGroupId;
						LastCompeteChangeTime = -1f;
						teamCompeteProgress = 0f;
					}
				}
				LastCompeteChangeTime = world.CommandFrameTime;
			}
			else
			{
				teamCompeteProgress = 0f;
			}
		}
	}

	private void VictoryAddValue(World world)
	{
		if (gameModeComponent.OwnedTeamGroupId > 0)
		{
			if (LastVictoryChangeTime < 0f)
			{
				LastVictoryChangeTime = world.CommandFrameTime;
				return;
			}
			float timeDis = world.CommandFrameTime - LastVictoryChangeTime;
			CheckOverTimeOrSuccess(world, timeDis);
			LastVictoryChangeTime = world.CommandFrameTime;
		}
	}

	private void CheckOverTimeOrSuccess(World world, float timeDis)
	{
		if (!gameModeComponent.CheckInOverTime(world.CommandFrameTime))
		{
			HandleNormalVictoryProgress(world, timeDis);
		}
	}

	private void HandleNormalVictoryProgress(World world, float timeDis)
	{
		float num = gameModeComponent.VictoryNeedChange(world, timeDis);
		if (num < 0f)
		{
			CSnapLogInstance.Error($"[OccupyModeBarPanelController] 进度有问题！倒扣了！设置为服务端数据 team1:{gameModeComponent.TeamVictoryProgress1} team2:{gameModeComponent.TeamVictoryProgress2} teamClient1:{teamVictoryProgress1} teamClient2:{teamVictoryProgress2} addValue：{num} timeDis：{timeDis}");
			teamVictoryProgress1 = gameModeComponent.TeamVictoryProgress1;
			teamVictoryProgress2 = gameModeComponent.TeamVictoryProgress2;
		}
		else if (gameModeComponent.OwnedTeamGroupId == 1)
		{
			teamVictoryProgress1 += num;
		}
		else
		{
			teamVictoryProgress2 += num;
		}
	}

	public float GetTeamVictoryValue(int teamId)
	{
		int value;
		if (teamId == 1)
		{
			gmVictoryValue.TryGetValue(teamId, out value);
			return teamVictoryProgress1 + (float)value;
		}
		gmVictoryValue.TryGetValue(2, out value);
		return teamVictoryProgress2 + (float)value;
	}

	public int GetTeamMemberCount(int teamId)
	{
		int value;
		if (teamId == 1)
		{
			gmMemberValue.TryGetValue(teamId, out value);
			return teamM1 + value;
		}
		gmMemberValue.TryGetValue(2, out value);
		return teamM2 + value;
	}

	private void SetGmVictoryValue(int teamId, int value)
	{
		switch (teamId)
		{
		case 0:
			gmVictoryValue.Clear();
			break;
		case 1:
			if (!gmVictoryValue.TryAdd(teamId, value))
			{
				gmVictoryValue.get_Item(teamId) += value;
			}
			break;
		default:
			if (!gmVictoryValue.TryAdd(2, value))
			{
				gmVictoryValue.get_Item(2) += value;
			}
			break;
		}
	}

	private void SetGmMemberValue(int teamId, int value)
	{
		switch (teamId)
		{
		case 0:
			gmMemberValue.Clear();
			break;
		case 1:
			if (!gmMemberValue.TryAdd(teamId, value))
			{
				gmMemberValue.get_Item(teamId) += value;
			}
			break;
		default:
			if (!gmMemberValue.TryAdd(2, value))
			{
				gmMemberValue.get_Item(2) += value;
			}
			break;
		}
		OnMemberChange(teamM1, teamM2);
	}

	private void OnDataRectification(OccupyModeDataReliableMsg msg)
	{
		if (gameModeComponent == null && LevelUtils.ChecKWorldValid(MonoSingleton<UIViewManager>.Instance.GetWorld()))
		{
			gameModeComponent = MonoSingleton<UIViewManager>.Instance.GetWorld().GetSingletonComponent<OccupyGameModeComponent>(createNew: false);
			CSnapLogInstance.Publish($"[OccupyModeBarPanelController] Check Player Team:{LocalPlayerTeamId}");
		}
		if (gameModeComponent == null)
		{
			CSnapLogInstance.Error("[OccupyModeBarPanelController] OccupyGameModeComponent 为空，并且拿不到，为啥会这样？");
			return;
		}
		gameModeComponent.OwnedTeamGroupId = msg.OwnedTeamGroupId;
		gameModeComponent.CompeteTeamGroupId = msg.CompeteTeamGroupId;
		gameModeComponent.ProgressUnlockTimeStamp = msg.ProgressUnlockTimeStamp;
		gameModeComponent.ProgressRollbackTimeStamp = msg.ProgressRollbackTimeStamp;
		gameModeComponent.NeedOverTime = msg.NeedOverTime;
		gameModeComponent.StartOverTime = msg.StartOverTime;
		gameModeComponent.TeamVictoryProgress1 = msg.TeamVictoryProgress1;
		gameModeComponent.TeamVictoryProgress2 = msg.TeamVictoryProgress2;
		teamVictoryProgress1 = gameModeComponent.TeamVictoryProgress1;
		teamVictoryProgress2 = gameModeComponent.TeamVictoryProgress2;
	}

	private void CheckVictoryValueTips()
	{
		if (LocalPlayerTeamId <= 0)
		{
			return;
		}
		float num = teamVictoryProgress1 / (float)gameModeComponent.GetVictoryMax();
		float num2 = teamVictoryProgress2 / (float)gameModeComponent.GetVictoryMax();
		float num3 = -1f;
		float num4 = -1f;
		if (teamVictoryCrossProgressPercent1.Count > 0)
		{
			for (int num5 = teamVictoryCrossProgressPercent1.Count - 1; num5 > 0; num5--)
			{
				if (num > teamVictoryCrossProgressPercent1.get_Item(num5))
				{
					num3 = teamVictoryCrossProgressPercent1.get_Item(num5);
					teamVictoryCrossProgressPercent1.RemoveAt(num5);
				}
			}
			if (num3 > 0f)
			{
				bool flag = LocalPlayerTeamId == 1;
				int num6 = (int)(num3 * 100f);
				int num7 = ((!flag) ? 2 : 0);
				num7 += ((num6 > 50) ? 1 : 0);
				ShowBroadCast(1820, num7, flag ? AliasString : EnemyString, num6);
			}
		}
		if (teamVictoryCrossProgressPercent2.Count > 0)
		{
			for (int num8 = teamVictoryCrossProgressPercent2.Count - 1; num8 > 0; num8--)
			{
				if (num2 > teamVictoryCrossProgressPercent2.get_Item(num8))
				{
					num4 = teamVictoryCrossProgressPercent2.get_Item(num8);
					teamVictoryCrossProgressPercent2.RemoveAt(num8);
				}
			}
			if (num4 > 0f)
			{
				bool flag2 = LocalPlayerTeamId == 2;
				int num9 = (int)(num4 * 100f);
				int num10 = ((!flag2) ? 2 : 0);
				num10 += ((num9 > 50) ? 1 : 0);
				ShowBroadCast(1820, num10, flag2 ? AliasString : EnemyString, num9);
			}
		}
		float num11 = (((long)gameModeComponent.OwnedTeamGroupId == 1) ? num : num2);
		if (num11 >= 0.8f && num11 < 1f)
		{
			if (!countDownAudio)
			{
				float percent = math.max(0f, (num11 - 0.8f) / 0.2f);
				AudioManager.Instance.PostVFXSeekEvent(CountdownAudio, percent);
				countDownAudio = true;
			}
		}
		else if (countDownAudio)
		{
			AudioManager.Instance.PostVFXEvent(StopCountdownAudio);
			countDownAudio = false;
		}
		if (gameModeComponent.OwnedTeamGroupId != gameModeComponent.CompeteTeamGroupId)
		{
			if (currentCompeteTeam != gameModeComponent.CompeteTeamGroupId)
			{
				bool flag3 = LocalPlayerTeamId == gameModeComponent.CompeteTeamGroupId;
				ShowBroadCast(1818, !flag3, flag3 ? AliasString : EnemyString);
				currentCompeteTeam = gameModeComponent.CompeteTeamGroupId;
			}
		}
		else
		{
			currentCompeteTeam = gameModeComponent.OwnedTeamGroupId;
		}
	}

	private void OnBtnPlayerInfoClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BattlePvpbrawlPlayerInfoPanelController");
	}

	private void OnMatchPhaseChangeSignalTrigger(EGameMatchPhaseExtend _newMatchPhaseExtend)
	{
		if (_newMatchPhaseExtend == EGameMatchPhaseExtend.kMatchPhaseRoundComplete && LevelUtils.ChecKWorldValid(MonoSingleton<UIViewManager>.Instance.GetWorld()))
		{
			GameStateComponent singletonComponent = MonoSingleton<UIViewManager>.Instance.GetWorld().GetSingletonComponent<GameStateComponent>(createNew: false);
			if (singletonComponent.CurrentRoundEndReason == RoundEndReason.OccupySuccess)
			{
				bool flag = LocalPlayerTeamId == singletonComponent.CurrentRoundWinGroupID;
				ShowBroadCast(1839, !flag, flag ? AliasString : EnemyString);
			}
		}
	}

	private void ShowBroadCast(int tipsConfigId, bool isEnemyCamp, params object[] userData)
	{
		BroadcastParamData data = new BroadcastParamData
		{
			tipsConfigId = tipsConfigId,
			userData = userData,
			audioIdx = (isEnemyCamp ? 1 : 0)
		};
		MonoSingleton<UIViewManager>.Instance.ShowBroadCast(data);
	}

	private void ShowBroadCast(int tipsConfigId, int audioIdx, params object[] userData)
	{
		BroadcastParamData data = new BroadcastParamData
		{
			tipsConfigId = tipsConfigId,
			userData = userData,
			audioIdx = audioIdx
		};
		MonoSingleton<UIViewManager>.Instance.ShowBroadCast(data);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoOccupyModeBarPanelController>();
			_teamHeadItem = monoData.BattlePvpTeamHeadItem.GetComponent<BattlePvpTeamHeadItem>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnOpenScore.onClick.AddListener(OnBtnPlayerInfoClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnOpenScore.onClick.RemoveListener(OnBtnPlayerInfoClick);
	}
}
