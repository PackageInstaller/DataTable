using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using CustomGamePlay;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class BattleWarmUpTimePanelController : APanelController
{
	private const string Ani_PrepareSlider_In = "Ani_BattleWarmUpTimePanelController_Preparation_In";

	private const string Ani_PrepareSlider_Out = "Ani_BattleWarmUpTimePanelController_Preparation_Out";

	private const string Ani_ThreeSecTitle_In = "Ani_BattleWarmUpTimePanelController_StartTitle_In";

	private const string Ani_ThreeSecTitle_Out = "Ani_BattleWarmUpTimePanelController_StartTitle_Out";

	private const string Ani_Sec_Idle = "Ani_BattleWarmUpTimePanelController_TimeHint_In";

	private MonoBattleWarmUpTimePanelController monoData;

	private static string countDownAudio = "play_ui_inside_begin_countdown";

	private uint m_leaveFrame;

	private int m_FrontDisplayTime = -1;

	private HudState _hudState = HudState.ScanHideUI;

	private bool _hasScheduledBeginPlayVoice;

	private bool playCountDownAudio;

	private float endTime;

	private float totalTime;

	private bool isPrepare = true;

	private bool showPrepareSlider;

	private bool showThreeSec;

	private Animation ani_preparation;

	private Animation ani_secTitle;

	private Animation ani_secTime;

	protected override void OnOpen()
	{
		monoData.txtStartTitle.SetText(18064uL);
		ModeSceneConfig modeSceneConfig = PbConfigManager.GetTables().TbModeSceneConfig.Get(LevelUtils.GetModeId(MonoSingleton<UIViewManager>.Instance.GetWorld()));
		if (modeSceneConfig != null)
		{
			monoData.txtPreparationHint.SetText((ulong)modeSceneConfig.RoundPrepareText);
		}
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
		showPrepareSlider = false;
		showThreeSec = false;
		m_FrontDisplayTime = -1;
		_hasScheduledBeginPlayVoice = false;
		playCountDownAudio = false;
		UIUtils.SetActive(monoData.transThreeSecRoot.gameObject, flag: false);
		UIUtils.SetActive(monoData.transPreparationRoot.gameObject, flag: false);
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (Data is BattleWarmUpTimeParameterData battleWarmUpTimeParameterData)
		{
			endTime = battleWarmUpTimeParameterData.endTime;
			totalTime = battleWarmUpTimeParameterData.totalTime;
			isPrepare = false;
		}
		else
		{
			isPrepare = true;
			endTime = LevelUtils.GetMatchPhaseEndTime(world);
			totalTime = LevelUtils.GetMatchPhaseEndTime(world) - LevelUtils.GetMathPhaseStartTime(world);
		}
		AddUpdate();
	}

	protected override void OnClose()
	{
		RemoveUpdate();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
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

	protected override void OnUpdate()
	{
		UpdateTime();
	}

	protected void UpdateTime()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (!LevelUtils.ChecKWorldValid(world))
		{
			CloseUI();
			return;
		}
		if (isPrepare && !LevelUtils.CheckInPreparePhase(world))
		{
			if (LevelUtils.CheckBeforeInprogressPhase(world))
			{
				Hide();
			}
			else
			{
				CloseUI();
			}
			return;
		}
		if (world.GetService<TimeLineService>("TimeLineService").CheckInTimeLine())
		{
			Hide();
			return;
		}
		float num = endTime - world.CommandFrameTime;
		int num2 = Mathf.CeilToInt(num);
		if (num2 == 0 && !_hasScheduledBeginPlayVoice)
		{
			_hasScheduledBeginPlayVoice = true;
			MonoSingleton<TimerManager>.Instance.AddTimer(PlayBeginPlayVoice, 2f);
		}
		if (num2 <= 0)
		{
			CloseUI();
			return;
		}
		Show();
		if (num2 < 4)
		{
			ShowOrHidePrepareSlider(show: false);
			ShowOrHideThreeSec(show: true);
			if (num2 != m_FrontDisplayTime)
			{
				monoData.txtStartTime.SetText(IntToStringCache.ToStringCached(num2));
				PlaySecTimeAnim();
				if (!playCountDownAudio && num2 >= 3)
				{
					playCountDownAudio = true;
					BattleTipsController.Instance.AddAudio(1001);
				}
				m_FrontDisplayTime = num2;
			}
		}
		else
		{
			ShowOrHidePrepareSlider(show: true);
			ShowOrHideThreeSec(show: false);
			m_FrontDisplayTime = -1;
			monoData.imgPreparationFill.fillAmount = num / totalTime;
		}
	}

	private void ShowOrHidePrepareSlider(bool show)
	{
		if (show)
		{
			if (showPrepareSlider != show)
			{
				showPrepareSlider = show;
				UIUtils.SetActive(monoData.transPreparationRoot.gameObject, flag: true);
				ani_preparation.get_Item("Ani_BattleWarmUpTimePanelController_Preparation_In").time = 0f;
				ani_preparation.Play("Ani_BattleWarmUpTimePanelController_Preparation_In");
			}
		}
		else if (showPrepareSlider != show)
		{
			showPrepareSlider = show;
			UIUtils.SetActive(monoData.transPreparationRoot.gameObject, flag: true);
			ani_preparation.get_Item("Ani_BattleWarmUpTimePanelController_Preparation_Out").time = 0f;
			ani_preparation.Play("Ani_BattleWarmUpTimePanelController_Preparation_Out");
		}
		else if (!ani_preparation.isPlaying)
		{
			UIUtils.SetActive(monoData.transPreparationRoot.gameObject, flag: false);
		}
	}

	private void PlaySecTimeAnim()
	{
		ani_secTime.get_Item("Ani_BattleWarmUpTimePanelController_TimeHint_In").time = 0f;
		ani_secTime.Play("Ani_BattleWarmUpTimePanelController_TimeHint_In");
	}

	private void ShowOrHideThreeSec(bool show)
	{
		if (show)
		{
			if (showThreeSec != show)
			{
				showThreeSec = show;
				UIUtils.SetActive(monoData.transThreeSecRoot.gameObject, isPrepare);
				ani_secTitle.get_Item("Ani_BattleWarmUpTimePanelController_StartTitle_In").time = 0f;
				ani_secTitle.Play("Ani_BattleWarmUpTimePanelController_StartTitle_In");
			}
		}
		else if (showThreeSec != show)
		{
			showThreeSec = show;
			UIUtils.SetActive(monoData.transThreeSecRoot.gameObject, isPrepare);
			ani_secTitle.get_Item("Ani_BattleWarmUpTimePanelController_StartTitle_Out").time = 0f;
			ani_secTitle.Play("Ani_BattleWarmUpTimePanelController_StartTitle_Out");
		}
		else if (!ani_secTitle.isPlaying)
		{
			UIUtils.SetActive(monoData.transThreeSecRoot.gameObject, flag: false);
		}
	}

	private void ShowBroadCast(World world)
	{
		if (world == null)
		{
			return;
		}
		EGameMode gameMode = LevelUtils.GetGameMode(world);
		if (gameMode <= EGameMode.GM_PVE_POI)
		{
			if (gameMode != EGameMode.GM_PVE_Tower)
			{
				_ = 1101;
			}
		}
		else if (gameMode != EGameMode.GM_PVE_LITE && (gameMode == EGameMode.GM_ARAM || gameMode == EGameMode.GM_ARAM_Rank))
		{
			MonoSingleton<UIViewManager>.Instance.ShowBroadCast(203);
		}
	}

	private void PlayBeginPlayVoice()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (LevelUtils.ChecKWorldValid(world))
		{
			IAudioService service = world.GetService<IAudioService>(EServiceType.AudioService);
			if (service != null)
			{
				uint localRoleEntityId = PawnUtil.GetLocalRoleEntityId(world);
				service.PostVoiceEx(world, localRoleEntityId, VoiceType.BeginPlay);
			}
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBattleWarmUpTimePanelController>();
			ani_preparation = monoData.transPreparationRoot.GetComponent<Animation>();
			ani_secTitle = monoData.grpStartTitle.GetComponent<Animation>();
			ani_secTime = monoData.grpTimeHint.GetComponent<Animation>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
