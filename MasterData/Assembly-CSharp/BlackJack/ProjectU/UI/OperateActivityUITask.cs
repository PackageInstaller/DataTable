using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Protocol;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using Google.Protobuf.Collections;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class OperateActivityUITask(string p1) : UITask(typeof(OperateActivityUITask).Name)
{
	private enum ENPipelineMask
	{
		UpdateAll,
		UpateSingle,
		ClickActivity
	}

	private List<ILBOperationalActivityBase> m_activityList = new List<ILBOperationalActivityBase>();

	private OperateActivityUIController m_activityUICtrl;

	private ulong m_curSelectInstanceId;

	private static readonly string m_clickActivityInfoKey = "ClickActivityInfo";

	public static readonly string PrefabFolderPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/AcitivtyPrefab_ABS/";

	protected readonly LayerDesc[] m_layerDescs = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "OperateActivityUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/AcitivityPrefabNew_ABS/ActivityUIPrefabNew.prefab",
			m_isUILayer = true
		}
	};

	protected readonly UIControllerDesc[] m_ctrlDess = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "OperateActivityUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.OperateActivityUIController"),
			m_ctrlName = "OperateActivityUIController"
		}
	};

	private ulong m_giftInstanceId;

	protected override LayerDesc[] LayerDescArray => m_layerDescs;

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrlDess;

	public static void StartTask(UIIntent p1 = null, ILBOperationalActivityBase p2 = null, Action p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(OperateActivityUITask).Name);
		uIIntentReturnable.SetParam(m_clickActivityInfoKey, p2);
		UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3);
	}

	public static void UpdateTask(ulong p1)
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(OperateActivityUITask).Name) is OperateActivityUITask { State: TaskState.Running } operateActivityUITask)
		{
			operateActivityUITask.UpdateSingle(p1);
		}
	}

	public static void UpdateRedPoint()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(OperateActivityUITask).Name) is OperateActivityUITask { State: TaskState.Running } operateActivityUITask)
		{
			operateActivityUITask.RefreshRedPoint();
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeline(p1);
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeline(p1);
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnPause()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGiftStoreBuyItemNtf -= PlayerContex_OnGiftStoreBuyNtf;
		}
		m_activityUICtrl.CloseAllPanels();
		base.OnPause();
	}

	protected override void OnStop()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnApplicationFocusNtf -= OnApplicationResumeNtf;
			projectUPlayerContext.EventOnGiftStoreBuyItemNtf -= PlayerContex_OnGiftStoreBuyNtf;
		}
		m_activityUICtrl.CloseAllPanels();
		base.OnStop();
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return null;
		}
		IEnumerable<ILBOperationalActivityBase> enumerable = projectUPlayerContext.GamePlayer._0024vZD();
		List<string> list = new List<string>();
		foreach (ILBOperationalActivityBase item in enumerable)
		{
			list.Add(item._0024Fke().Image);
		}
		return list;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_activityUICtrl = m_uiCtrlArray[0] as OperateActivityUIController;
		m_activityUICtrl.EventPanelItemClickCb += OnClickActivityItem;
		m_activityUICtrl.EventPanelExplainBtnClickCb += OnClickPanelExplainBtn;
		m_activityUICtrl.EventPanelActivityBtnClickCb += OnClickActivityBtn;
		m_activityUICtrl.SetButtonClickListener("m_backButton", ClosePanel);
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnApplicationFocusNtf += OnApplicationResumeNtf;
		}
	}

	protected override void UpdateView()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_activityUICtrl.SetToShowState();
		}
		if (m_currPipeLineCtx.m_isInitPipeLine)
		{
			m_currPipeLineCtx.SetUpdateMask(new int[1]);
			SendWechatFollowReq();
		}
		if (m_currPipeLineCtx.IsNeedUpdate(0))
		{
			projectUPlayerContext.GamePlayer._0024vZD();
			m_activityList.Clear();
			OperateActivityUIUtil.GetValidActivity(m_activityList);
			m_activityList.Sort((ILBOperationalActivityBase iLBOperationalActivityBase4, ILBOperationalActivityBase iLBOperationalActivityBase3) => (iLBOperationalActivityBase3._0024Fke().SortID != iLBOperationalActivityBase4._0024Fke().SortID) ? (iLBOperationalActivityBase3._0024Fke().SortID - iLBOperationalActivityBase4._0024Fke().SortID) : (iLBOperationalActivityBase3._0024eke() - iLBOperationalActivityBase4._0024eke()));
			ILBOperationalActivityBase p = uIIntentCustom?.GetClassParam<ILBOperationalActivityBase>(m_clickActivityInfoKey);
			m_activityUICtrl.UpdateAllInfos(m_activityList, p);
		}
		if (m_currPipeLineCtx.IsNeedUpdate(2))
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = uIIntentCustom?.GetClassParam<ILBOperationalActivityBase>(m_clickActivityInfoKey);
			if (iLBOperationalActivityBase != null)
			{
				OperateActivityUIUtil.SetRedPoint(iLBOperationalActivityBase);
				m_activityUICtrl.SelectInfo(iLBOperationalActivityBase);
			}
			m_curSelectInstanceId = iLBOperationalActivityBase?._0024Eke() ?? 0;
		}
		if (m_currPipeLineCtx.IsNeedUpdate(1))
		{
			ILBOperationalActivityBase iLBOperationalActivityBase2 = uIIntentCustom?.GetClassParam<ILBOperationalActivityBase>(m_clickActivityInfoKey);
			if (iLBOperationalActivityBase2 != null)
			{
				m_activityUICtrl.UpdateInfo(iLBOperationalActivityBase2);
			}
		}
	}

	private void InitPipeline(UIIntent p1)
	{
		UITaskPipeLineCtx pipeLineCtx = GetPipeLineCtx();
		ILBOperationalActivityBase iLBOperationalActivityBase = ((p1 is UIIntentCustom uIIntentCustom) ? uIIntentCustom.GetClassParam<ILBOperationalActivityBase>(m_clickActivityInfoKey) : null);
		m_activityList.Clear();
		OperateActivityUIUtil.GetValidActivity(m_activityList);
		if (m_activityList.Count == 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(6908);
		}
		if (iLBOperationalActivityBase == null)
		{
			pipeLineCtx.SetUpdateMask(new int[1]);
		}
		else
		{
			m_currPipeLineCtx.SetUpdateMask(2);
		}
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGiftStoreBuyItemNtf += PlayerContex_OnGiftStoreBuyNtf;
		}
	}

	private void OnClickActivityBtn(ILBOperationalActivityBase p1)
	{
		if (p1 == null)
		{
			UpdateAll();
			return;
		}
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam(m_clickActivityInfoKey, p1);
		}
		m_currPipeLineCtx.SetUpdateMask(2);
		StartUpdatePipeLine();
	}

	private void OnClickPanelExplainBtn()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = projectUPlayerContext.GamePlayer._0024xZD(m_curSelectInstanceId);
			if (iLBOperationalActivityBase == null)
			{
				UpdateAll();
			}
			else
			{
				FunctionDescUITask.StartTask(ConfigDataLoader.Instance.GetConfigDataOperationalActivityDescription(iLBOperationalActivityBase._0024eke()));
			}
		}
	}

	public void ClosePanel(UIControllerBase p1)
	{
		Stop();
		ReturnPrevUITask();
		CommonUtility.FireWorldMapEnterEnd(m_currIntent);
	}

	private void OnApplicationResumeNtf()
	{
		SendWechatFollowReq();
	}

	private void UpdateAll(int p1 = 6908)
	{
		if (p1 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(p1);
		}
		m_currPipeLineCtx.SetUpdateMask(new int[1]);
		StartUpdatePipeLine();
	}

	private void UpdateSingle(ulong p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = projectUPlayerContext.GamePlayer._0024xZD(p1);
		if (iLBOperationalActivityBase == null)
		{
			UpdateAll();
		}
		else if (m_curSelectInstanceId == p1)
		{
			if (m_currIntent is UIIntentCustom uIIntentCustom)
			{
				uIIntentCustom.SetParam(m_clickActivityInfoKey, iLBOperationalActivityBase);
			}
			m_currPipeLineCtx.SetUpdateMask(1);
			StartUpdatePipeLine();
		}
	}

	private void RefreshRedPoint()
	{
		m_activityUICtrl.RefreshRedPoint();
	}

	private void OnClickActivityItem(ILBOperationalActivityBase p1, ActivityParam p2)
	{
		Debug.Log($"OnClickActivityItem id={p1?._0024eke() ?? 0},type={p1?._0024fke() ?? OperationalActivityType.OperationalActivityType_None}");
		if (p1 == null)
		{
			UpdateAll();
			return;
		}
		switch (p1._0024fke())
		{
		case OperationalActivityType.OperationalActivityType_Survey:
			ClickSurveyItemCb(p1, p2);
			break;
		case OperationalActivityType.OperationalActivityType_WebActivityJump:
			ClickGotoWebItemCb(p1);
			break;
		case OperationalActivityType.OperationalActivityType_FateTurntableActivity:
			ClickGoTurnBtnCb(p1);
			break;
		case OperationalActivityType.OperationalActivityType_FirstRechargeGift:
		case OperationalActivityType.OperationalActivityType_MonthCardBuy:
		{
			ActivityParam activityParam = p1._0024Fke().OperationalActivityParms.get_Item(0);
			BuyGift(p1._0024Eke(), activityParam.P1);
			break;
		}
		case OperationalActivityType.OperationalActivityType_RechargeBenefit:
			SendGetRechargeBenefitRewardInfo(p1);
			break;
		case OperationalActivityType.OperationalActivityType_WeekFund:
			if (p2 == null)
			{
				ClickWeekFundBuyBtn(p1);
			}
			else
			{
				ClickWeekFundDayGetBtn(p1, p2);
			}
			break;
		case OperationalActivityType.OperationalActivityType_RechargeSign:
			if (p2 != null)
			{
				if (p2.P3 <= 0)
				{
					ClickRechargeSignGiftBuyBtn(p1, p2);
				}
				else
				{
					ClickGetRechargeSignRewardBtn(p1, p2);
				}
			}
			else
			{
				Debug.Log("OperateActivity RechargeSign click missionItem is NULL");
			}
			break;
		case OperationalActivityType.OperationalActivityType_LinearGift:
			ClickLinearGiftRewardBtn(p1, p2);
			break;
		case OperationalActivityType.OperationalActivityType_AccumulateSelectCard:
			if (p2 == null)
			{
				WindowJumpIntent windowJumpIntent = new WindowJumpIntent();
				windowJumpIntent.m_prevIntent = m_currIntent;
				WindowJump.JumpTo(GameFunctionType.GameFunctionType_Raffle, windowJumpIntent, p3: true);
			}
			else
			{
				GetAccumulateSelectCardReward(p1, p2);
			}
			break;
		case OperationalActivityType.OperationalActivityType_SelectCard:
			JumpToSelectCard(p1);
			break;
		case OperationalActivityType.OperationalActivityType_UnrealSea:
		case OperationalActivityType.OperationalActivityType_DianCang:
		case OperationalActivityType.OperationalActivityType_LibaiStory:
		case OperationalActivityType.OperationalActivityType_UnrealSeaAnniversary:
		case OperationalActivityType.OperationalActivityType_UnrealSeaSanGuo:
		case OperationalActivityType.OperationalActivityType_TaiWuXiShuai:
			JumpToUnrealSea(p1);
			break;
		case OperationalActivityType.OperationalActivityType_StrangeMaze:
			JumpToStrangeMaze(p1);
			break;
		case OperationalActivityType.OperationalActivityType_StrangeMaze2:
			JumpToStrangeMaze2(p1);
			break;
		case OperationalActivityType.OperationalActivityType_MotseTheroy:
		case OperationalActivityType.OperationalActivityType_MoziYunNiHeJi:
			JumpToMozi(p1);
			break;
		case OperationalActivityType.OperationalActivityType_OldRegion:
			JumpToChasm(p1);
			break;
		case OperationalActivityType.OperationalActivityType_Buddha:
			JumpToBuddha(p1);
			break;
		case OperationalActivityType.OperationalActivityType_DiceTable:
			JumpToDiceTable();
			break;
		case OperationalActivityType.OperationalActivityType_WindowJump:
		case OperationalActivityType.OperationalActivityType_FengShen:
		case OperationalActivityType.OperationalActivityType_JiangHuShouJi:
		case OperationalActivityType.OperationalActivityType_SimulationGame:
			GeneralJump(p1, p2);
			break;
		case OperationalActivityType.OperationalActivityType_XianJian:
			JumpToXianJian(p1);
			break;
		case OperationalActivityType.OperationalActivityType_BattlePass:
			JumpToBattlePass(p1);
			break;
		case OperationalActivityType.OperationalActivityType_ClimbTower:
			JumpToXuanYuanSword(p1);
			break;
		case OperationalActivityType.OperationalActivityType_QianNv:
			JumpToQianNv();
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestival:
			CampCharacterActivityEntry.EnterActivity(m_currIntent, () =>
			{
				Pause();
			});
			break;
		case OperationalActivityType.OperationalActivityType_EnchantmentScrollSelect:
			JumpToEnScrollDraw(p1._0024eke());
			break;
		case OperationalActivityType.OperationalActivityType_BaoQingTian:
			JumpToBaoQingTian();
			break;
		case OperationalActivityType.OperationalActivityType_BossChallengeEx:
			JumpToNewBossChanllenge();
			break;
		case OperationalActivityType.OperationalActivityType_CliqueChallenge:
			JumpToJianghu();
			break;
		case OperationalActivityType.OperationalActivityType_GreenSnake:
			JumpToGreenSnake();
			break;
		case OperationalActivityType.OperationalActivityType_PinBallMachine:
		{
			ActivityParam activityParam2 = p1._0024Fke().OperationalActivityParms.get_Item(0);
			JumpToPinBallMachine(activityParam2.P1);
			break;
		}
		case OperationalActivityType.OperationalActivityType_SwordCompetition:
			JumpToYiJianLu();
			break;
		case OperationalActivityType.OperationalActivityType_SwordCompetitionNewChapter:
			if (p2 != null)
			{
				GetMissionReward(p1, p2);
			}
			else
			{
				JumpToYiJianLu();
			}
			break;
		case OperationalActivityType.OperationalActivityType_TianDiZhanJi:
			JumpToTianDiZhanJi();
			break;
		case OperationalActivityType.OperationalActivityType_QuShuiLiuShang:
			JumpToQuShuiLiuShang();
			break;
		case OperationalActivityType.OperationalActivityType_DunHuang:
			JumpToDunHuang();
			break;
		case OperationalActivityType.OperationalActivityType_TearLessGate:
			JumpToFlopGame(p1);
			break;
		case OperationalActivityType.OperationalActivityType_YunShan:
			JumpToYunShanActivity(p1);
			break;
		case OperationalActivityType.OperationalActivityType_RechargeRebates:
			GetRechargeRebatesReward(p1, p2);
			break;
		case OperationalActivityType.OperationalActivityType_ShenLinJinDanZengLi:
			GetShenLinJinDanReward(p1, p2);
			break;
		case OperationalActivityType.OperationalActivityType_FaBaoChallenge:
			OperateActivityUIUtil.JumpToFabaoChallenge(m_currIntent, p1, Pause);
			break;
		case OperationalActivityType.OperationalActivityType_SouShenMain:
			JumpToShouShen(p1);
			break;
		case OperationalActivityType.OperationalActivityType_XiyouStory:
			JumpToXiYou(p1);
			break;
		case OperationalActivityType.OperationalActivityType_XiyouRogue:
			JumpToXiYouRogue(p1);
			break;
		case OperationalActivityType.OperationalActivityType_RiftReview:
			OperateActivityUIUtil.JumpToRiftReview(m_currIntent, Pause);
			break;
		case OperationalActivityType.OperationalActivityType_NanKeYiMeng:
			OperateActivityUIUtil.JumpToNankeDreamMain(m_currIntent);
			break;
		case OperationalActivityType.OperationalActivityType_JiuruCompanion:
			OperateActivityUIUtil.JumpToJiuRuCompanion(m_currIntent, Pause);
			break;
		case OperationalActivityType.OperationalActivityType_ActivityIntegrationEntry:
			OperateActivityUIUtil.JumpToActivityIntegrationEntry(p1, m_currIntent, Pause);
			break;
		case OperationalActivityType.OperationalActivityType_EightDiagram:
			OperateActivityUIUtil.JumpToEightDiagram(m_currIntent, Pause);
			break;
		case OperationalActivityType.OperationalActivityType_FengShenStory:
			OperateActivityUIUtil.JumpToFengShenStoryMain(m_currIntent, Pause);
			break;
		case OperationalActivityType.OperationalActivityType_SoulAbyssNewHardShow:
			OperateActivityUIUtil.JumpToSoulAbyssNewHard(p1._0024eke(), m_currIntent, Pause);
			break;
		case OperationalActivityType.OperationalActivityType_SuHunShow:
			OperateActivityUIUtil.JumpToSuHun(m_currIntent, Pause);
			break;
		case OperationalActivityType.OperationalActivityType_SelectWishJewelry:
			OperateActivityUIUtil.OpenPaidActivity(p1._0024eke(), m_currIntent, null, Pause, 0uL);
			break;
		case OperationalActivityType.OperationalActivityType_GDTribulation:
			OperateActivityUIUtil.JumpToGDTribulation(p1, m_currIntent, Pause);
			break;
		case OperationalActivityType.OperationalActivityType_GDTribulationChallenge:
			GetGDChallengeReward(p1, p2);
			break;
		case OperationalActivityType.OperationalActivityType_RelicBattle:
			OperateActivityUIUtil.JumpToRelicBattle(p1, m_currIntent, Pause);
			break;
		case OperationalActivityType.OperationalActivityType_RiftChallenge:
		case OperationalActivityType.OperationalActivityType_RiftNewChapter:
			if (p2 != null)
			{
				GetMissionReward(p1, p2);
			}
			else
			{
				OperateActivityUIUtil.JumpToRiftChallenge(p1, m_currIntent, Pause);
			}
			break;
		case OperationalActivityType.OperationalActivityType_CTriditionalStyle:
			OperateActivityUIUtil.JumpToCTriditionalStyle(p1, m_currIntent, Pause);
			break;
		case OperationalActivityType.OperationalActivityType_CollectionPanelShow:
			OperateActivityUIUtil.JumpToCollectPanelShow(p1, m_currIntent, Pause);
			break;
		case OperationalActivityType.OperationalActivityType_BotGame:
			OperateActivityUIUtil.JumpToBotGame(m_currIntent, Pause);
			break;
		case OperationalActivityType.OperationalActivityType_JiuRuPro:
			OperateActivityUIUtil.JumpToJiuRuPro(m_currIntent, Pause);
			break;
		case OperationalActivityType.OperationalActivityType_CelebrityStory:
			OperateActivityUIUtil.JumpToCelebrityStory(m_currIntent, Pause);
			break;
		case OperationalActivityType.OperationalActivityType_PVPLobby:
			OperateActivityUIUtil.JumpToPvPLobby(m_currIntent, Pause);
			break;
		case OperationalActivityType.OperationalActivityType_CharacterSkinReClaim:
			CharacterSkinReClaimReward(p1, p2);
			break;
		case OperationalActivityType.OperationalActivityType_BotGameAssistance:
			OperateActivityUIUtil.JumpToBotGameAssist(m_currIntent, Pause);
			break;
		case OperationalActivityType.OperationalActivityType_FreeTenSelect:
			OperateActivityUIUtil.JumpToSelectCard(OperationalActivityType.OperationalActivityType_FreeTenSelect, m_currIntent, Pause);
			break;
		default:
			GetMissionReward(p1, p2);
			break;
		}
	}

	private void ClickSurveyItemCb(ILBOperationalActivityBase p1, ActivityParam p2)
	{
		if (p1 != null && p2 != null)
		{
			bool flag = OperateActivityUIUtil.IsMissionUnLock(p1, p2);
			OperationalActivityMissionStatus missionStatus = OperateActivityUIUtil.GetMissionStatus(p1, p2);
			if (flag && missionStatus == OperationalActivityMissionStatus.UnCompleted)
			{
				WindowJumpIntent windowJumpIntent = new WindowJumpIntent();
				windowJumpIntent.PushParam(p2.P1);
				windowJumpIntent.PushParam(p1);
				windowJumpIntent.PushParam(p2);
				windowJumpIntent.m_onBack = SurveySDKBack;
				WindowJump.JumpTo(WindowJump.JumpType.Survey, windowJumpIntent);
			}
		}
	}

	private void SurveySDKBack(WindowJumpIntent p1, bool p2)
	{
		Debug.Log("SurveySDKBack result=" + p2);
		if (p2 && p1 != null)
		{
			ILBOperationalActivityBase classParam = p1.GetClassParam<ILBOperationalActivityBase>(1);
			ActivityParam classParam2 = p1.GetClassParam<ActivityParam>(2);
			OperationalSurveyCommitNetTask operationalSurveyCommitNetTask = new OperationalSurveyCommitNetTask(OperateActivityUIUtil.GetMissionIndex(classParam, classParam2));
			ulong instanceId = classParam?._0024Eke() ?? 0;
			operationalSurveyCommitNetTask.EventOnStop += (Task task) =>
			{
				ProcessNetResult((task as OperationalSurveyCommitNetTask)?.Result ?? 0, instanceId);
			};
			operationalSurveyCommitNetTask.Start();
		}
	}

	private void ClickGotoWebItemCb(ILBOperationalActivityBase p1)
	{
		if (p1 != null)
		{
			ActivityParam activityParam = p1._0024Fke().OperationalActivityParms.get_Item(0);
			WindowJumpIntent windowJumpIntent = new WindowJumpIntent();
			windowJumpIntent.PushParam("activity");
			if (activityParam != null)
			{
				windowJumpIntent.PushParam(activityParam.P1.ToString());
			}
			WindowJump.JumpTo(WindowJump.JumpType.WebAction, windowJumpIntent);
		}
	}

	private void GotoWebSDKBack(WindowJumpIntent p1, bool p2)
	{
		Debug.Log("GotoWebSDKBack result=" + p2);
	}

	private void SendWechatFollowReq()
	{
		if (OperateActivityUIUtil.IsValidOperateActivity(OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_WeChatOfficialAccountsFollow)))
		{
			OperationalWechatFollowReqNetTask operationalWechatFollowReqNetTask = new OperationalWechatFollowReqNetTask();
			operationalWechatFollowReqNetTask.EventOnStop += OnWechatFollowAck;
			operationalWechatFollowReqNetTask.Start();
		}
	}

	private void OnWechatFollowAck(Task p1)
	{
		OperationalWechatFollowReqNetTask operationalWechatFollowReqNetTask = p1 as OperationalWechatFollowReqNetTask;
		ulong p2 = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_WeChatOfficialAccountsFollow)?._0024Eke() ?? 0;
		if (operationalWechatFollowReqNetTask != null)
		{
			ProcessNetResult(operationalWechatFollowReqNetTask.Result, p2, p3: false);
		}
	}

	private void ClickGoTurnBtnCb(ILBOperationalActivityBase p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			if (p1 == null || !p1._0024kke(projectUPlayerContext.GetCurrServerTime()) || p1._0024Jke(projectUPlayerContext.GetCurrServerTime()) || !p1._0024ike(projectUPlayerContext.GetCurrServerTime()))
			{
				ProcessNetResult(6908, 0uL);
			}
			else
			{
				OperateActivityUIUtil.OpenPaidActivity(p1._0024eke(), CurrentIntent, null, null, 0uL);
			}
		}
	}

	private void ClickWeekFundBuyBtn(ILBOperationalActivityBase p1)
	{
		ConfigDataFundInfo configDataFundInfo = FundConfig();
		if (configDataFundInfo == null)
		{
			Debug.LogError("week fund is null");
		}
		else
		{
			BuyGift(p1._0024Eke(), configDataFundInfo.ActiveGiftStoreItemId);
		}
	}

	private void ClickWeekFundDayGetBtn(ILBOperationalActivityBase p1, ActivityParam p2)
	{
		ConfigDataFundInfo configDataFundInfo = FundConfig();
		if (configDataFundInfo == null || p2 == null)
		{
			Debug.LogError("week fund is null or param is null");
		}
		else
		{
			if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
			{
				return;
			}
			int p3 = 0;
			if (!projectUPlayerContext.GamePlayer._0024eVD(p2.P1, out p3))
			{
				CommonUtility.ShowErrorCodeStringInfo(p3);
				return;
			}
			ulong instanceId = p1._0024Eke();
			GetFundRewardNetTask getFundRewardNetTask = new GetFundRewardNetTask(instanceId, p2.P1);
			getFundRewardNetTask.EventOnStop += (Task task) =>
			{
				GetFundRewardNetTask getFundRewardNetTask2 = task as GetFundRewardNetTask;
				if (getFundRewardNetTask2 != null && getFundRewardNetTask2.Result == 0)
				{
					ShowRewardUITask.StartUITask(getFundRewardNetTask2.m_rewardList);
				}
				ProcessNetResult(getFundRewardNetTask2?.Result ?? 0, instanceId);
			};
			getFundRewardNetTask.Start();
		}
	}

	private ConfigDataFundInfo FundConfig()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return null;
		}
		FundInfo fundInfo = projectUPlayerContext.GamePlayer._0024fVD();
		if (fundInfo == null)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataFundInfo(fundInfo.Id);
	}

	private void ClickRechargeSignGiftBuyBtn(ILBOperationalActivityBase p1, ActivityParam p2)
	{
		BuyGift(p1._0024Eke(), p2.P1);
	}

	private void ClickGetRechargeSignRewardBtn(ILBOperationalActivityBase p1, ActivityParam p2)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		int p3 = 0;
		if (!projectUPlayerContext.GamePlayer._0024oBe(p1._0024Eke(), p2.P2, p2.P3, out p3))
		{
			CommonUtility.ShowErrorCodeStringInfo(p3);
			return;
		}
		ulong instanceId = p1._0024Eke();
		GetRechargeSignActivityRewardsNetTask getRechargeSignActivityRewardsNetTask = new GetRechargeSignActivityRewardsNetTask(instanceId, p2.P2, p2.P3);
		getRechargeSignActivityRewardsNetTask.EventOnStop += (Task task) =>
		{
			GetRechargeSignActivityRewardsNetTask getRechargeSignActivityRewardsNetTask2 = task as GetRechargeSignActivityRewardsNetTask;
			if (getRechargeSignActivityRewardsNetTask2 != null && getRechargeSignActivityRewardsNetTask2.Result == 0)
			{
				ShowRewardUITask.StartUITask(getRechargeSignActivityRewardsNetTask2.m_rewardList);
			}
			ProcessNetResult(getRechargeSignActivityRewardsNetTask2?.Result ?? 0, instanceId);
		};
		getRechargeSignActivityRewardsNetTask.Start();
	}

	private void BuyGift(ulong p1, int p2)
	{
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(p2);
		if (configDataGiftStoreItemInfo != null)
		{
			m_giftInstanceId = p1;
			GameDoPay.GiftStoreBuyReq(configDataGiftStoreItemInfo, 1);
		}
	}

	private void BuyGiftRecordInstanceId(ulong p1, int p2)
	{
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(p2);
		if (configDataGiftStoreItemInfo != null)
		{
			m_giftInstanceId = p1;
		}
	}

	private void PlayerContex_OnGiftStoreBuyNtf(string p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext)
		{
			GameDoPay.CheckOrderReward(() =>
			{
			});
			if (m_giftInstanceId != 0L)
			{
				ProcessNetResult(0, m_giftInstanceId);
				m_giftInstanceId = 0uL;
			}
		}
	}

	private void ClickLinearGiftRewardBtn(ILBOperationalActivityBase p1, ActivityParam p2)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			int p3 = 0;
			if (!projectUPlayerContext.GamePlayer._0024Nae(p2.P1, out p3))
			{
				CommonUtility.ShowErrorCodeStringInfo(p3);
			}
			else if (p2.P2 == 1)
			{
				GetFreeLinearGift(p1, p2);
			}
			else
			{
				BuyGift(p1._0024Eke(), p2.P1);
			}
		}
	}

	private void GetFreeLinearGift(ILBOperationalActivityBase p1, ActivityParam p2)
	{
		ulong instanceId = p1._0024Eke();
		GetFreeLinearGiftRewardNetTask getFreeLinearGiftRewardNetTask = new GetFreeLinearGiftRewardNetTask(instanceId, p2.P1);
		getFreeLinearGiftRewardNetTask.EventOnStop += (Task task) =>
		{
			GetFreeLinearGiftRewardNetTask getFreeLinearGiftRewardNetTask2 = task as GetFreeLinearGiftRewardNetTask;
			if (getFreeLinearGiftRewardNetTask2 != null && getFreeLinearGiftRewardNetTask2.Result == 0)
			{
				ShowRewardUITask.StartUITask(getFreeLinearGiftRewardNetTask2.m_rewardList);
			}
			ProcessNetResult(getFreeLinearGiftRewardNetTask2?.Result ?? 0, instanceId);
		};
		getFreeLinearGiftRewardNetTask.Start();
	}

	private void SendGetRechargeBenefitInfo()
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_RechargeBenefit);
		if (activityInfo != null && activityInfo is LBRechargeBenefitOperationalActivityBase)
		{
			GetRechargeBenefitInfoNetTask getRechargeBenefitInfoNetTask = new GetRechargeBenefitInfoNetTask(activityInfo._0024Eke());
			getRechargeBenefitInfoNetTask.EventOnStop += SendGetRechargeBenefitInfoAck;
			getRechargeBenefitInfoNetTask.Start();
		}
	}

	private void SendGetRechargeBenefitInfoAck(Task p1)
	{
		GetRechargeBenefitInfoNetTask getRechargeBenefitInfoNetTask = p1 as GetRechargeBenefitInfoNetTask;
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_RechargeBenefit);
		ProcessNetResult(getRechargeBenefitInfoNetTask?.Result ?? 0, activityInfo?._0024Eke() ?? 0);
	}

	private void SendGetRechargeBenefitRewardInfo(ILBOperationalActivityBase p1)
	{
		if (p1 != null)
		{
			GetRechargeBenefitRewardNetTask getRechargeBenefitRewardNetTask = new GetRechargeBenefitRewardNetTask(p1._0024Eke());
			getRechargeBenefitRewardNetTask.EventOnStop += SendGetRechargeBenefitRewardAck;
			getRechargeBenefitRewardNetTask.Start();
		}
	}

	private void SendGetRechargeBenefitRewardAck(Task p1)
	{
		GetRechargeBenefitRewardNetTask getRechargeBenefitRewardNetTask = p1 as GetRechargeBenefitRewardNetTask;
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_RechargeBenefit);
		if (getRechargeBenefitRewardNetTask != null)
		{
			int result = 1;
			int.TryParse(getRechargeBenefitRewardNetTask.m_zilongError, out result);
			if (result == 1 && getRechargeBenefitRewardNetTask.Result == 0)
			{
				ShowRewardUITask.StartUITask(getRechargeBenefitRewardNetTask.m_rewardList);
			}
			if (getRechargeBenefitRewardNetTask.Result == 0 && result != 1)
			{
				int num;
				if (result < 0)
				{
					num = 499;
				}
				else
				{
					num = ((result < 10) ? (499 + result) : (504 + result - 10));
				}
				if (Enum.IsDefined(typeof(StringTableId), num))
				{
					TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb((StringTableId)num));
				}
				else
				{
					TipWindowUITask.ShowTipWindow("ZLong error code：" + result);
				}
			}
		}
		ProcessNetResult(getRechargeBenefitRewardNetTask?.Result ?? 0, activityInfo?._0024Eke() ?? 0);
	}

	private void GetRechargeRebatesReward(ILBOperationalActivityBase p1, ActivityParam p2)
	{
		int missionIdx = OperateActivityUIUtil.GetMissionIndex(p1, p2);
		if (p1._0024Fke().IsRechargeRebatesMultiRewardMode(missionIdx))
		{
			EmbedMissionInfoForClient missionInfoForClient = OperateActivityUIUtil.GetMissionInfoForClient(p1, p2);
			if (missionInfoForClient == null)
			{
				Debug.LogError("missionInfo not found!");
				return;
			}
			RechargeRebateSelectUITask.StartRechargeRebateSelectUITask(p1._0024Fke().GetRechargeRebatesMultiRewards(missionIdx), missionInfoForClient, (int num) =>
			{
				if (num > 0)
				{
					List<ProDictionary> p3 = new List<ProDictionary>
					{
						new ProDictionary
						{
							Key = 1,
							Value = num
						}
					};
					if (GameStaticVar.gamePlayer._0024Cae(p1._0024Eke(), missionIdx, p3, out var p4))
					{
						GetMissionReward(p1, p2, num);
					}
					else
					{
						CommonUtility.ShowErrorCodeStringInfo(p4);
					}
				}
			});
		}
		else
		{
			GetMissionReward(p1, p2);
		}
	}

	private void GetAccumulateSelectCardReward(ILBOperationalActivityBase p1, ActivityParam p2)
	{
		ulong instanceId = p1._0024Eke();
		int p3 = 0;
		switch (p2.P1)
		{
		case 1:
			p3 = p2.P2;
			break;
		case 2:
		case 3:
			p3 = p2.P3;
			break;
		default:
			Debug.LogError("ActivityParam P1:{0} data is wrong.", p2.P1);
			break;
		}
		new AccumulateSelectCardReceiveRewardsNetTask(instanceId, p3, (AccumulateSelectCardReceiveRewardType)p2.P1).Send((AccumulateSelectCardReceiveRewardsNetTask accumulateSelectCardReceiveRewardsNetTask) =>
		{
			if (accumulateSelectCardReceiveRewardsNetTask.Result == 0)
			{
				ShowRewardUITask.StartUITask(accumulateSelectCardReceiveRewardsNetTask.Rewards);
			}
			ProcessNetResult(accumulateSelectCardReceiveRewardsNetTask.Result, instanceId);
		});
	}

	private void GetShenLinJinDanReward(ILBOperationalActivityBase p1, ActivityParam p2)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return;
		}
		bool flag = gamePlayer._0024tyD(p2.P1);
		bool flag2 = gamePlayer._0024TyD(p2.P1);
		Debug.Log($"OnClickActivityItem GetShenLinJinDanReward mission={p2.P1},com={flag},wait={flag2}");
		if (flag)
		{
			return;
		}
		if (flag2)
		{
			MissionUITask.SendMissionCompleteMsg(p2.P1, (bool flag3) =>
			{
				ProcessNetResult(0, p1._0024Eke());
			});
			return;
		}
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(p2.P1);
		if (configDataMissionInfo != null && configDataMissionInfo.GoToFunction != GameFunctionType.GameFunctionType_None && WindowJump.CanOpenJumpFunction(configDataMissionInfo.GoToFunction, 0, 0, p4: true))
		{
			UIIntentReturnable prevIntent = m_currIntent as UIIntentReturnable;
			WindowJumpIntent p3 = new WindowJumpIntent
			{
				m_prevIntent = prevIntent
			};
			WindowJump.JumpTo(configDataMissionInfo.GoToFunction, p3, p3: true, Pause);
		}
	}

	private void GetMissionReward(ILBOperationalActivityBase p1, ActivityParam p2, int p3 = 0)
	{
		if (p1 == null || p2 == null)
		{
			return;
		}
		ulong instanceId = p1?._0024Eke() ?? 0;
		OperationalActivityGainRewardNetTask operationalActivityGainRewardNetTask = new OperationalActivityGainRewardNetTask(p1, p2, p3);
		operationalActivityGainRewardNetTask.EventOnStop += (Task task) =>
		{
			OperationalActivityGainRewardNetTask operationalActivityGainRewardNetTask2 = task as OperationalActivityGainRewardNetTask;
			if (operationalActivityGainRewardNetTask2 != null && operationalActivityGainRewardNetTask2.Result == 0)
			{
				ShowRewardUITask.StartUITask(operationalActivityGainRewardNetTask2.RewardItems);
			}
			ProcessNetResult(operationalActivityGainRewardNetTask2?.Result ?? 0, instanceId);
		};
		operationalActivityGainRewardNetTask.Start();
	}

	private void GetGDChallengeReward(ILBOperationalActivityBase p1, ActivityParam p2)
	{
		if (p1 == null || p2 == null)
		{
			return;
		}
		int p3 = p1._0024Fke().OperationalActivityParms.get_Item(0).P1;
		ConfigDataGDTribulationChallengeInfo configDataGDTribulationChallengeInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationChallengeInfo(p3);
		string p4 = RankingListHelper._0024Elb(RankingListType.RankingListType_GDTribulationChallengeLS2, configDataGDTribulationChallengeInfo.JoinLevelId);
		RankingListInfo rankingListInfo = GameStaticVar.gamePlayer._0024NaD(p4);
		if (!GameStaticVar.gamePlayer._0024NVD(p2.P1, rankingListInfo?.RankCount ?? 0, out var _))
		{
			return;
		}
		new GDChallengeRewardNetTask(p2.P1).Send((GDChallengeRewardNetTask gDChallengeRewardNetTask) =>
		{
			if (gDChallengeRewardNetTask.Result == 0)
			{
				ShowRewardUITask.StartUITask(gDChallengeRewardNetTask.Reward);
			}
			ProcessNetResult(gDChallengeRewardNetTask.Result, p1._0024Eke());
		});
	}

	private void CharacterSkinReClaimReward(ILBOperationalActivityBase p1, ActivityParam p2)
	{
		new CharacterSkinReClaimNetTask(p1._0024Eke()).Send((CharacterSkinReClaimNetTask characterSkinReClaimNetTask) =>
		{
			if (characterSkinReClaimNetTask.Result == 0)
			{
				ShowRewardUITask.StartUITask(characterSkinReClaimNetTask.RewardItems);
			}
			ProcessNetResult(characterSkinReClaimNetTask.Result, p1._0024Eke());
		});
	}

	private void JumpToXianJian(ILBOperationalActivityBase p1)
	{
		OperateActivityUIUtil.JumpToXianJian(p1, Pause);
	}

	private void JumpToUnrealSea(ILBOperationalActivityBase p1)
	{
		OperateActivityUIUtil.JumpToUnrealSea(p1, m_currIntent, Pause);
	}

	private void JumpToStrangeMaze(ILBOperationalActivityBase p1)
	{
		OperateActivityUIUtil.JumpToStrangeMaze(p1, Pause);
	}

	private void JumpToStrangeMaze2(ILBOperationalActivityBase p1)
	{
		OperateActivityUIUtil.JumpToStrangeMaze2(p1, Pause);
	}

	private void JumpToMozi(ILBOperationalActivityBase p1)
	{
		OperateActivityUIUtil.JumpToMozi(p1, m_currIntent, Pause);
	}

	private void JumpToChasm(ILBOperationalActivityBase p1)
	{
		OperateActivityUIUtil.JumpToChasm(p1, m_currIntent, Pause);
	}

	private void JumpToBuddha(ILBOperationalActivityBase p1)
	{
		OperateActivityUIUtil.JumpToBuddha(p1, m_currIntent, Pause);
	}

	private void JumpToJiuRuCompanion(ILBOperationalActivityBase p1)
	{
		OperateActivityUIUtil.JumpToJiuRuCompanion(m_currIntent, Pause);
	}

	private void JumpToSelectCard(ILBOperationalActivityBase p1)
	{
		if (p1 != null && p1._0024Fke() != null)
		{
			RepeatedField<ActivityParam> operationalActivityParms = p1._0024Fke().OperationalActivityParms;
			int p2 = ((operationalActivityParms != null && operationalActivityParms.Count > 0) ? operationalActivityParms.get_Item(0).P1 : 0);
			WindowJumpIntent windowJumpIntent = new WindowJumpIntent();
			windowJumpIntent.PushParam(p2);
			windowJumpIntent.m_prevIntent = m_currIntent;
			WindowJump.JumpTo(GameFunctionType.GameFunctionType_Raffle, windowJumpIntent, p3: true);
		}
	}

	private void GeneralJump(ILBOperationalActivityBase p1, ActivityParam p2)
	{
		if (p1 == null || p1._0024Fke() == null)
		{
			return;
		}
		switch (OperateActivityUIUtil.GetActivityClientLogicType(p1))
		{
		case OperationalActivityType.OperationalActivityType_AlipayActivity:
		{
			if (p2 != null)
			{
				BuyGift(p1._0024Eke(), p2.P1);
				break;
			}
			ConfigDataOperationalActivityExtension configDataOperationalActivityExtension = ConfigDataLoader.Instance.GetConfigDataOperationalActivityExtension(p1._0024Fke().ID);
			if (configDataOperationalActivityExtension != null)
			{
				Debug.Log("alipay openurl " + configDataOperationalActivityExtension.StrParam1);
				Application.OpenURL(configDataOperationalActivityExtension.StrParam1);
			}
			break;
		}
		case OperationalActivityType.OperationalActivityType_FestivalLimit:
		case OperationalActivityType.OperationalActivityType_LimitTimeDiscount:
			if (p2 != null)
			{
				BuyGiftRecordInstanceId(p1._0024Eke(), p2.P1);
			}
			break;
		default:
			OperateActivityUIUtil.GeneralJump(p1, p2, m_currIntent, Pause);
			break;
		}
	}

	private void JumpToEnScrollDraw(int p1)
	{
		OperateActivityUIUtil.OpenPaidActivity(p1, m_currIntent, null, null, 0uL);
	}

	private void JumpToQianNv()
	{
		OperateActivityUIUtil.JumpToQianNv(Pause);
	}

	private void JumpToBaoQingTian()
	{
		if (OperateActivityUIUtil.JumpToBaoQingTian(m_currIntent))
		{
			Pause();
		}
	}

	private void JumpToNewBossChanllenge()
	{
		OperateActivityUIUtil.JumpToNewBossChanllenge(m_currIntent, Pause);
	}

	private void JumpToJianghu()
	{
		OperateActivityUIUtil.JumpToJianghu(m_currIntent, Pause);
	}

	private void JumpToGreenSnake()
	{
		OperateActivityUIUtil.JumpToGreenSnake(m_currIntent, Pause);
	}

	private void JumpToDiceTable()
	{
		OperateActivityUIUtil.JumpToDiceTable(m_currIntent, Pause);
	}

	private void JumpToBattlePass(ILBOperationalActivityBase p1)
	{
		OperateActivityUIUtil.JumpToBattlePass(p1, m_currIntent, Pause);
	}

	private void JumpToXuanYuanSword(ILBOperationalActivityBase p1)
	{
		OperateActivityUIUtil.JumpToXuanYuanSword(p1, m_currIntent, Pause);
	}

	private void JumpToYunShanActivity(ILBOperationalActivityBase p1)
	{
		OperateActivityUIUtil.JumpToYunShanActivity(p1, m_currIntent, Pause);
	}

	private void JumpToShouShen(ILBOperationalActivityBase p1)
	{
		OperateActivityUIUtil.JumpToSouShen(p1, m_currIntent, Pause);
	}

	private void JumpToXiYou(ILBOperationalActivityBase p1)
	{
		OperateActivityUIUtil.JumpToXiYou(m_currIntent, Pause);
	}

	private void JumpToXiYouRogue(ILBOperationalActivityBase p1)
	{
		OperateActivityUIUtil.JumpToXiYouRogue(m_currIntent, Pause);
	}

	private void JumpToPinBallMachine(int p1)
	{
		OperateActivityUIUtil.JumpToPinBallMachine(p1, m_currIntent, Pause);
	}

	private void JumpToYiJianLu()
	{
		OperateActivityUIUtil.JumpToYiJianLu(m_currIntent, Pause);
	}

	private void JumpToTianDiZhanJi()
	{
		OperateActivityUIUtil.JumpToTianDiZhanJi(m_currIntent, Pause);
	}

	private void JumpToQuShuiLiuShang()
	{
		OperateActivityUIUtil.JumpToQuShuiLiuShang(m_currIntent, Pause);
	}

	private void JumpToFlopGame(ILBOperationalActivityBase p1)
	{
		OperateActivityUIUtil.JumpToFlopGame(m_currIntent, p1, Pause);
	}

	private void JumpToDunHuang()
	{
		OperateActivityUIUtil.JumpToDunHuang(m_currIntent, Pause);
	}

	private void ProcessNetResult(int p1, ulong p2, bool p3 = true)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || State != TaskState.Running)
		{
			return;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = projectUPlayerContext.GamePlayer._0024xZD(p2);
		bool flag = true;
		if (iLBOperationalActivityBase != null)
		{
			flag = !iLBOperationalActivityBase._0024kke(projectUPlayerContext.GetCurrServerTime()) || iLBOperationalActivityBase._0024Jke(projectUPlayerContext.GetCurrServerTime());
		}
		if ((p1 == 6906) | flag)
		{
			UpdateAll(p3 ? 6908 : 0);
			return;
		}
		if ((p1 != 0) & p3)
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(p1);
		}
		UpdateSingle(p2);
	}
}
