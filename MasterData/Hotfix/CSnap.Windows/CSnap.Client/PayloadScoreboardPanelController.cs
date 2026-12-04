#define LOG_PUBLISH
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class PayloadScoreboardPanelController : ABattlePanelController
{
	private MonoPayloadScoreboardPanelController monoData;

	private HudState _hudState = HudState.Count | HudState.ShowMiniMap | HudState.GameResultHideUI | HudState.TimelineHideUI | HudState.FullScreenHideUI;

	private bool mBotOpenned;

	private const int WaitOpenTextId = 18130;

	private const int WaitOpenTimeId = 60022;

	private const int OverTimeTextId = 18127;

	private const int WaitForceEndTextId = 18129;

	private PayloadScoreboardTeamGroupRoot[] mTeamGroupRootArray;

	private uint LocalTeamGroupId;

	private const string AudioGetRobot = "play_ui_push_getrobot";

	private const string AudioLoseRobot = "play_ui_push_loserobot";

	private const string AudioBegin = "play_ui_push_begin";

	private const string AudioFighting = "play_ui_push_fighting";

	private const string AudioStopFighting = "stop_ui_push_fighting";

	private const string AudioOvertime = "play_ui_push_overtime";

	private const string Ani_BothTeamIn_In = "Ani_Txt_BothTeamIn_In";

	private int audioUnlock = -1;

	private int audioControlBotTeamColor = -1;

	private int audioCompeteBotTeam = -1;

	private int audioInOverTime = -1;

	private int localBotImgId;

	private float targetMoveDis;

	private float testLogTime;

	private BattlePvpTeamHeadItem _teamHeadItem;

	protected override void OnOpen()
	{
		base.OnOpen();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
		monoData.sliderBotIcon.value = 0.5f;
		monoData.sliderLeftbotIcon.value = 0f;
		monoData.sliderRightbotIcon.value = 0f;
		UIUtils.SetActive(monoData.txtWaitOpen.gameObject, flag: false);
		UIUtils.SetActive(monoData.aniBothTeamIn.gameObject, flag: false);
		UIUtils.SetActive(monoData.imgNumBg1.gameObject, flag: false);
		UIUtils.SetActive(monoData.imgNumBg2.gameObject, flag: false);
		UIUtils.SetActive(monoData.transForceEnd.gameObject, flag: false);
		UIUtils.SetActive(monoData.sliderOverTime.gameObject, flag: false);
		mBotOpenned = false;
		UIUtils.SetActive(monoData.transDesc.gameObject, flag: false);
		Signals.Get<OnMatchPhaseChangeSignal>().AddListener(OnMatchPhaseChangeSignalTrigger);
		Signals.Get<PayloadModeInitDataSignal>().AddListener(OnBattleDelayOpen);
		OnBattleDelayOpen(isReInit: false);
		_teamHeadItem.InitPlayerData();
		AddUpdate();
	}

	protected override void OnBattleDelayOpen()
	{
		OnBattleDelayOpen(isReInit: true);
	}

	protected void OnBattleDelayOpen(bool isReInit)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		PayloadGameModeComponent singletonComponent = world.GetSingletonComponent<PayloadGameModeComponent>(createNew: false);
		if (singletonComponent == null)
		{
			CloseSelf();
		}
		else
		{
			TryInitTeamGroups(world, singletonComponent, isReInit);
		}
	}

	protected override void OnClose()
	{
		RemoveUpdate();
		_teamHeadItem.Release();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		Signals.Get<OnMatchPhaseChangeSignal>().RemoveListener(OnMatchPhaseChangeSignalTrigger);
		Signals.Get<PayloadModeInitDataSignal>().RemoveListener(OnBattleDelayOpen);
		mTeamGroupRootArray = null;
		audioUnlock = -1;
		audioControlBotTeamColor = -1;
		audioCompeteBotTeam = -1;
		audioInOverTime = -1;
		localBotImgId = 0;
		base.OnClose();
	}

	protected override void OnShow()
	{
		OnlyDoAnim(isFadeIn: true);
	}

	private void CloseSelf()
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen("PayloadScoreboardPanelController");
	}

	private void OnMatchPhaseChangeSignalTrigger(EGameMatchPhaseExtend _newMatchPhaseExtend)
	{
		if (_newMatchPhaseExtend != EGameMatchPhaseExtend.kMatchPhaseRoundComplete)
		{
			return;
		}
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		PayloadGameModeComponent singletonComponent = world.GetSingletonComponent<PayloadGameModeComponent>(createNew: false);
		if (singletonComponent != null)
		{
			PayloadScoreboardTeamGroupRoot[] array = mTeamGroupRootArray;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].RefreshData(world, singletonComponent);
			}
		}
	}

	protected override void OnBattleUpdate()
	{
		base.OnBattleUpdate();
		_teamHeadItem.UpdateTeam();
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		PayloadGameModeComponent singletonComponent = world.GetSingletonComponent<PayloadGameModeComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return;
		}
		TryInitTeamGroups(world, singletonComponent);
		if (LevelUtils.CheckMatchPhase(world, EGameMatchPhaseExtend.kMatchRoundInProgress))
		{
			UIUtils.SetActive(monoData.transDesc.gameObject, flag: true);
			TickTimeCount(world);
			TickBotOpen(world, singletonComponent);
			TickTeamGroupRoot(world, singletonComponent);
			TickBotRoot(world, singletonComponent);
			return;
		}
		UIUtils.SetActive(monoData.txtWaitOpen.gameObject, flag: false);
		UIUtils.SetActive(monoData.aniBothTeamIn.gameObject, flag: false);
		UIUtils.SetActive(monoData.imgNumBg1.gameObject, flag: false);
		UIUtils.SetActive(monoData.imgNumBg2.gameObject, flag: false);
		UIUtils.SetActive(monoData.transForceEnd.gameObject, flag: false);
		UIUtils.SetActive(monoData.sliderOverTime.gameObject, flag: false);
		if (LevelUtils.CheckBeforeInprogressPhase(world))
		{
			UIUtils.SetActive(monoData.transDesc.gameObject, flag: false);
		}
		else
		{
			UIUtils.SetActive(monoData.transDesc.gameObject, flag: true);
		}
	}

	private void TryInitTeamGroups(World _world, PayloadGameModeComponent _payloadCom, bool reInit = false)
	{
		if (!reInit && mTeamGroupRootArray != null && Mathf.Approximately(_payloadCom.TargetMoveDis, targetMoveDis))
		{
			return;
		}
		targetMoveDis = _payloadCom.TargetMoveDis;
		Entity entity = PawnUtil.LocalRoleEntity(_world);
		if (entity != null)
		{
			LocalTeamGroupId = TeamUtils.GetTeamGroupId(_world, entity);
			if (mTeamGroupRootArray == null)
			{
				mTeamGroupRootArray = new PayloadScoreboardTeamGroupRoot[2];
			}
			PayloadScoreboardTeamGroupRoot payloadScoreboardTeamGroupRoot;
			if (mTeamGroupRootArray.Length != 0 && mTeamGroupRootArray[0] != null)
			{
				payloadScoreboardTeamGroupRoot = mTeamGroupRootArray[0];
			}
			else
			{
				payloadScoreboardTeamGroupRoot = new PayloadScoreboardTeamGroupRoot();
				mTeamGroupRootArray[0] = payloadScoreboardTeamGroupRoot;
			}
			PayloadScoreboardTeamGroupRoot payloadScoreboardTeamGroupRoot2;
			if (mTeamGroupRootArray.Length > 1 && mTeamGroupRootArray[1] != null)
			{
				payloadScoreboardTeamGroupRoot2 = mTeamGroupRootArray[1];
			}
			else
			{
				payloadScoreboardTeamGroupRoot2 = new PayloadScoreboardTeamGroupRoot();
				mTeamGroupRootArray[1] = payloadScoreboardTeamGroupRoot2;
			}
			payloadScoreboardTeamGroupRoot.InitTrans(_world, monoData, _isSelf: true, LocalTeamGroupId, _payloadCom);
			payloadScoreboardTeamGroupRoot2.InitTrans(_world, monoData, _isSelf: false, LocalTeamGroupId, _payloadCom);
		}
	}

	private void TickBotOpen(World _world, PayloadGameModeComponent _payloadCom)
	{
		if (mBotOpenned)
		{
			return;
		}
		float num = LevelUtils.GetMathPhaseStartTime(_world) + GameConfigManager.GetTables(_world).TbGameConst.Get(60022).FloatData - _world.CommandFrameTime;
		if (num < 0f)
		{
			UIUtils.SetActive(monoData.txtWaitOpen.gameObject, flag: false);
			mBotOpenned = true;
			return;
		}
		if ((double)num > 2.9 && num < 3f && audioUnlock != 1)
		{
			AudioManager.Instance.PostVFXEvent("play_ui_push_begin");
			audioUnlock = 1;
		}
		UIUtils.SetActive(monoData.txtWaitOpen.gameObject, flag: true);
		float num2 = (float)(int)(num * 10f) * 0.1f;
		monoData.txtWaitOpen.SetText(18130uL, num2.ToString("F1"));
	}

	private void TickTeamGroupRoot(World _world, PayloadGameModeComponent _payloadCom)
	{
		if (mBotOpenned)
		{
			PayloadScoreboardTeamGroupRoot[] array = mTeamGroupRootArray;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].RefreshData(_world, _payloadCom);
			}
		}
	}

	private void TickBotRoot(World _world, PayloadGameModeComponent _payloadCom)
	{
		if (!mBotOpenned)
		{
			return;
		}
		int num = 0;
		uint ownedTeamGroupId = _payloadCom.OwnedTeamGroupId;
		if (ownedTeamGroupId == 1 || ownedTeamGroupId == 2)
		{
			if (audioControlBotTeamColor != _payloadCom.OwnedTeamGroupId)
			{
				audioControlBotTeamColor = (int)_payloadCom.OwnedTeamGroupId;
				AudioManager.Instance.PostVFXEvent((audioControlBotTeamColor == LocalTeamGroupId) ? "play_ui_push_getrobot" : "play_ui_push_loserobot");
			}
			num = ((_payloadCom.OwnedTeamGroupId == LocalTeamGroupId) ? 2230 : 2231);
			if (localBotImgId != num)
			{
				UIUtils.SetImageAsync(num, monoData.imgBotIcon);
				UIUtils.SetImageAsync(num, monoData.imgLeftbotIcon);
				UIUtils.SetImageAsync(num, monoData.imgRightbotIcon);
				localBotImgId = num;
			}
		}
		else
		{
			num = 2229;
			if (localBotImgId != num)
			{
				UIUtils.SetImageAsync(2229, monoData.imgBotIcon);
				UIUtils.SetImageAsync(2229, monoData.imgLeftbotIcon);
				UIUtils.SetImageAsync(2229, monoData.imgRightbotIcon);
				localBotImgId = num;
			}
		}
		if (_payloadCom.OwnedTeamGroupId == 999)
		{
			if (audioCompeteBotTeam != 1)
			{
				audioCompeteBotTeam = 1;
				AudioManager.Instance.PostVFXEvent("play_ui_push_fighting");
				UIUtils.SetActive(monoData.aniBothTeamIn.gameObject, flag: true);
				monoData.aniBothTeamIn.get_Item("Ani_Txt_BothTeamIn_In").time = 0f;
				monoData.aniBothTeamIn.Play();
			}
		}
		else if (audioCompeteBotTeam != 0)
		{
			audioCompeteBotTeam = 0;
			AudioManager.Instance.PostVFXEvent("stop_ui_push_fighting");
			UIUtils.SetActive(monoData.aniBothTeamIn.gameObject, flag: false);
		}
		int num2 = ((LocalTeamGroupId != 1) ? 1 : 0);
		if (_payloadCom.team1Num > 0)
		{
			UIUtils.SetActive(monoData.imgNumBg1.gameObject, flag: true);
			monoData.imgNumBg1.color = mTeamGroupRootArray[num2].GetColorFull();
			monoData.txtNum1.SetText(IntToStringCache.ToStringCached(_payloadCom.team1Num));
		}
		else
		{
			UIUtils.SetActive(monoData.imgNumBg1.gameObject, flag: false);
		}
		if (_payloadCom.team2Num > 0)
		{
			UIUtils.SetActive(monoData.imgNumBg2.gameObject, flag: true);
			monoData.imgNumBg2.color = mTeamGroupRootArray[1 - num2].GetColorFull();
			monoData.txtNum2.SetText(IntToStringCache.ToStringCached(_payloadCom.team2Num));
		}
		else
		{
			UIUtils.SetActive(monoData.imgNumBg2.gameObject, flag: false);
		}
		PayloadInitDataComponent singletonComponent = _world.GetSingletonComponent<PayloadInitDataComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return;
		}
		if (singletonComponent.TargetIndex_1 < 0 || singletonComponent.TargetIndex_2 < 0 || singletonComponent.TargetIndex_1 == singletonComponent.TargetIndex_2)
		{
			if (_world.CommandFrameTime > testLogTime)
			{
				Log.Error("[PayloadScoreboardPanelController] _payloadInitDataCom数据为空！");
				testLogTime += 10f;
			}
			return;
		}
		int payloadEntityCurSplineIndex = _payloadCom.PayloadEntityCurSplineIndex;
		int payloadEntityNextSplineIndex = _payloadCom.PayloadEntityNextSplineIndex;
		if (payloadEntityCurSplineIndex < 0 || payloadEntityNextSplineIndex < 0 || payloadEntityNextSplineIndex == payloadEntityCurSplineIndex)
		{
			return;
		}
		CombatActor combatActor = PawnUtil.GetCombatActor(_payloadCom.GetPayloadEntity(_world));
		if (combatActor == null)
		{
			return;
		}
		bool flag = LocalTeamGroupId == 1;
		int num3 = math.min(singletonComponent.BornIndex_1, singletonComponent.BornIndex_2);
		int num4 = math.max(singletonComponent.BornIndex_1, singletonComponent.BornIndex_2);
		int num5 = ((payloadEntityCurSplineIndex < payloadEntityNextSplineIndex) ? payloadEntityCurSplineIndex : payloadEntityNextSplineIndex);
		int num6 = ((payloadEntityCurSplineIndex > payloadEntityNextSplineIndex) ? payloadEntityCurSplineIndex : payloadEntityNextSplineIndex);
		if (payloadEntityCurSplineIndex >= num3 && payloadEntityCurSplineIndex <= num4 && payloadEntityNextSplineIndex >= num3 && payloadEntityNextSplineIndex <= num4)
		{
			UIUtils.SetActive(monoData.sliderBotIcon.gameObject, flag: true);
			UIUtils.SetActive(monoData.sliderRightbotIcon.gameObject, flag: false);
			UIUtils.SetActive(monoData.sliderLeftbotIcon.gameObject, flag: false);
			float num7 = singletonComponent.CalcSplinePointDis(num5, singletonComponent.BornIndex_2);
			float num8 = singletonComponent.CalcPosDisInSpline(combatActor.GetLogicPos(), num5, num6);
			float num9 = (num7 + num8) / _payloadCom.InitMoveDis;
			float value = (flag ? (1f - num9) : num9);
			monoData.sliderBotIcon.value = value;
			monoData.transBot.SetParent(monoData.imgBotIcon.transform, worldPositionStays: false);
			return;
		}
		UIUtils.SetActive(monoData.sliderBotIcon.gameObject, flag: false);
		float num10 = singletonComponent.CalcSplinePointDis(singletonComponent.BornIndex_1, singletonComponent.TargetIndex_1);
		float num11 = singletonComponent.CalcPosDisInSpline(combatActor.GetLogicPos(), num5, num6);
		if (num5 <= singletonComponent.BornIndex_1 && num6 <= singletonComponent.BornIndex_1)
		{
			float num12 = singletonComponent.CalcSplinePointDis(0, num5) + num11;
			float num13 = num10 - num12;
			UIUtils.SetActive(monoData.sliderRightbotIcon.gameObject, flag);
			UIUtils.SetActive(monoData.sliderLeftbotIcon.gameObject, !flag);
			if (flag)
			{
				monoData.sliderRightbotIcon.value = num13 / num10;
			}
			else
			{
				monoData.sliderLeftbotIcon.value = num13 / num10;
			}
			monoData.transBot.SetParent(flag ? monoData.imgRightbotIcon.transform : monoData.imgLeftbotIcon.transform, worldPositionStays: false);
		}
		else
		{
			float num14 = num10 - singletonComponent.CalcSplinePointDis(num5, singletonComponent.TargetIndex_1) + num11;
			UIUtils.SetActive(monoData.sliderRightbotIcon.gameObject, !flag);
			UIUtils.SetActive(monoData.sliderLeftbotIcon.gameObject, flag);
			if (!flag)
			{
				monoData.sliderRightbotIcon.value = num14 / num10;
			}
			else
			{
				monoData.sliderLeftbotIcon.value = num14 / num10;
			}
			monoData.transBot.SetParent((!flag) ? monoData.imgRightbotIcon.transform : monoData.imgLeftbotIcon.transform, worldPositionStays: false);
		}
	}

	private void TickTimeCount(World _world)
	{
		PayloadOverTimeComponent singletonComponent = _world.GetSingletonComponent<PayloadOverTimeComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return;
		}
		if (singletonComponent.FirstTriggerTime > 0f)
		{
			UIUtils.SetActive(monoData.sliderOverTime.gameObject, flag: true);
			UIUtils.SetActive(monoData.txtTimeLeft.gameObject, flag: false);
			if (singletonComponent.CurTriggerTime > 0f && singletonComponent.CurTotalTime > 0f)
			{
				float num = singletonComponent.CurTotalTime + singletonComponent.CurTriggerTime - _world.CommandFrameTime;
				monoData.sliderOverTime.value = num / singletonComponent.CurTotalTime;
			}
			else
			{
				monoData.sliderOverTime.value = 1f;
			}
			if (audioInOverTime != 1)
			{
				audioInOverTime = 1;
				AudioManager.Instance.PostVFXEvent("play_ui_push_overtime");
			}
		}
		else
		{
			UIUtils.SetActive(monoData.sliderOverTime.gameObject, flag: false);
			UIUtils.SetActive(monoData.txtTimeLeft.gameObject, flag: true);
			float num2 = LevelUtils.GetMatchPhaseEndTime(_world) - _world.CommandFrameTime;
			if (num2 < 0f)
			{
				num2 = 0f;
			}
			monoData.txtTimeLeft.SetText(Util.TimeFormatParse((int)num2, ":", Util.TimeFormatEnum.MS, string.Empty));
		}
		if (singletonComponent.ForceEndTime > 0f)
		{
			UIUtils.SetActive(monoData.transForceEnd.gameObject, flag: true);
			int num3 = (int)(singletonComponent.ForceEndTime - _world.CommandFrameTime);
			if (num3 < 0)
			{
				num3 = 0;
			}
			monoData.txtForceEnd.SetText(18129uL, num3);
		}
		else
		{
			UIUtils.SetActive(monoData.transForceEnd.gameObject, flag: false);
		}
	}

	private void OnClickDetail()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BattlePvpbrawlPlayerInfoPanelController");
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoPayloadScoreboardPanelController>();
			_teamHeadItem = monoData.BattlePvpTeamHeadItem.GetComponent<BattlePvpTeamHeadItem>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnDetail.onClick.AddListener(OnClickDetail);
	}

	protected override void RemoveListeners()
	{
		monoData.btnDetail.onClick.RemoveListener(OnClickDetail);
	}
}
