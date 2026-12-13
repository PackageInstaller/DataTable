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

public class OperateActivityUITask(string _1) : UITask(typeof(OperateActivityUITask).Name)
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

	public static void StartTask(UIIntent _1 = null, ILBOperationalActivityBase _1 = null, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(OperateActivityUITask).Name);
		uIIntentReturnable.SetParam(m_clickActivityInfoKey, _1);
		UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1);
	}

	public static void UpdateTask(ulong _1)
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(OperateActivityUITask).Name) is OperateActivityUITask { State: TaskState.Running } operateActivityUITask)
		{
			operateActivityUITask.UpdateSingle(_1);
		}
	}

	public static void UpdateRedPoint()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(OperateActivityUITask).Name) is OperateActivityUITask { State: TaskState.Running } operateActivityUITask)
		{
			operateActivityUITask.RefreshRedPoint();
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeline(_1);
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
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeline(_1);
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
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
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
		return base.OnNewIntent(_1, _1);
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
		IEnumerable<ILBOperationalActivityBase> enumerable = projectUPlayerContext.GamePlayer._0024BTD();
		List<string> list = new List<string>();
		foreach (ILBOperationalActivityBase item in enumerable)
		{
			list.Add(item._0024ECe().Image);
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
			projectUPlayerContext.GamePlayer._0024BTD();
			m_activityList.Clear();
			OperateActivityUIUtil.GetValidActivity(m_activityList);
			m_activityList.Sort((ILBOperationalActivityBase iLBOperationalActivityBase5, ILBOperationalActivityBase iLBOperationalActivityBase4) => (iLBOperationalActivityBase4._0024ECe().SortID != iLBOperationalActivityBase5._0024ECe().SortID) ? (iLBOperationalActivityBase4._0024ECe().SortID - iLBOperationalActivityBase5._0024ECe().SortID) : (iLBOperationalActivityBase4._0024dCe() - iLBOperationalActivityBase5._0024dCe()));
			ILBOperationalActivityBase iLBOperationalActivityBase = uIIntentCustom?.GetClassParam<ILBOperationalActivityBase>(m_clickActivityInfoKey);
			m_activityUICtrl.UpdateAllInfos(m_activityList, iLBOperationalActivityBase);
		}
		if (m_currPipeLineCtx.IsNeedUpdate(2))
		{
			ILBOperationalActivityBase iLBOperationalActivityBase2 = uIIntentCustom?.GetClassParam<ILBOperationalActivityBase>(m_clickActivityInfoKey);
			if (iLBOperationalActivityBase2 != null)
			{
				OperateActivityUIUtil.SetRedPoint(iLBOperationalActivityBase2);
				m_activityUICtrl.SelectInfo(iLBOperationalActivityBase2);
			}
			m_curSelectInstanceId = iLBOperationalActivityBase2?._0024DCe() ?? 0;
		}
		if (m_currPipeLineCtx.IsNeedUpdate(1))
		{
			ILBOperationalActivityBase iLBOperationalActivityBase3 = uIIntentCustom?.GetClassParam<ILBOperationalActivityBase>(m_clickActivityInfoKey);
			if (iLBOperationalActivityBase3 != null)
			{
				m_activityUICtrl.UpdateInfo(iLBOperationalActivityBase3);
			}
		}
	}

	private void InitPipeline(UIIntent _1)
	{
		UITaskPipeLineCtx pipeLineCtx = GetPipeLineCtx();
		ILBOperationalActivityBase iLBOperationalActivityBase = ((_1 is UIIntentCustom uIIntentCustom) ? uIIntentCustom.GetClassParam<ILBOperationalActivityBase>(m_clickActivityInfoKey) : null);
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

	private void OnClickActivityBtn(ILBOperationalActivityBase _1)
	{
		if (_1 == null)
		{
			UpdateAll();
			return;
		}
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam(m_clickActivityInfoKey, _1);
		}
		m_currPipeLineCtx.SetUpdateMask(2);
		StartUpdatePipeLine();
	}

	private void OnClickPanelExplainBtn()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = projectUPlayerContext.GamePlayer._0024DTD(m_curSelectInstanceId);
			if (iLBOperationalActivityBase == null)
			{
				UpdateAll();
			}
			else
			{
				FunctionDescUITask.StartTask(ConfigDataLoader.Instance.GetConfigDataOperationalActivityDescription(iLBOperationalActivityBase._0024dCe()));
			}
		}
	}

	public void ClosePanel(UIControllerBase _1)
	{
		Stop();
		ReturnPrevUITask();
		CommonUtility.FireWorldMapEnterEnd(m_currIntent);
	}

	private void OnApplicationResumeNtf()
	{
		SendWechatFollowReq();
	}

	private void UpdateAll(int _1 = 6908)
	{
		if (_1 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(_1);
		}
		m_currPipeLineCtx.SetUpdateMask(new int[1]);
		StartUpdatePipeLine();
	}

	private void UpdateSingle(ulong _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = projectUPlayerContext.GamePlayer._0024DTD(_1);
		if (iLBOperationalActivityBase == null)
		{
			UpdateAll();
		}
		else if (m_curSelectInstanceId == _1)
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

	private void OnClickActivityItem(ILBOperationalActivityBase _1, ActivityParam _1)
	{
		Debug.Log($"OnClickActivityItem id={_1?._0024dCe() ?? 0},type={_1?._0024eCe() ?? OperationalActivityType.OperationalActivityType_None}");
		if (_1 == null)
		{
			UpdateAll();
			return;
		}
		switch (_1._0024eCe())
		{
		case OperationalActivityType.OperationalActivityType_Survey:
			ClickSurveyItemCb(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_WebActivityJump:
			ClickGotoWebItemCb(_1);
			break;
		case OperationalActivityType.OperationalActivityType_FateTurntableActivity:
			ClickGoTurnBtnCb(_1);
			break;
		case OperationalActivityType.OperationalActivityType_FirstRechargeGift:
		case OperationalActivityType.OperationalActivityType_MonthCardBuy:
		{
			ActivityParam activityParam = _1._0024ECe().OperationalActivityParms.get_Item(0);
			BuyGift(_1._0024DCe(), activityParam.P1);
			break;
		}
		case OperationalActivityType.OperationalActivityType_RechargeBenefit:
			SendGetRechargeBenefitRewardInfo(_1);
			break;
		case OperationalActivityType.OperationalActivityType_WeekFund:
			if (_1 == null)
			{
				ClickWeekFundBuyBtn(_1);
			}
			else
			{
				ClickWeekFundDayGetBtn(_1, _1);
			}
			break;
		case OperationalActivityType.OperationalActivityType_RechargeSign:
			if (_1 != null)
			{
				if (_1.P3 <= 0)
				{
					ClickRechargeSignGiftBuyBtn(_1, _1);
				}
				else
				{
					ClickGetRechargeSignRewardBtn(_1, _1);
				}
			}
			else
			{
				Debug.Log("OperateActivity RechargeSign click missionItem is NULL");
			}
			break;
		case OperationalActivityType.OperationalActivityType_LinearGift:
			ClickLinearGiftRewardBtn(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_AccumulateSelectCard:
			if (_1 == null)
			{
				WindowJumpIntent windowJumpIntent = new WindowJumpIntent();
				windowJumpIntent.m_prevIntent = m_currIntent;
				WindowJump.JumpTo(GameFunctionType.GameFunctionType_Raffle, windowJumpIntent, true);
			}
			else
			{
				GetAccumulateSelectCardReward(_1, _1);
			}
			break;
		case OperationalActivityType.OperationalActivityType_SelectCard:
			JumpToSelectCard(_1);
			break;
		case OperationalActivityType.OperationalActivityType_UnrealSea:
		case OperationalActivityType.OperationalActivityType_DianCang:
		case OperationalActivityType.OperationalActivityType_LibaiStory:
		case OperationalActivityType.OperationalActivityType_UnrealSeaAnniversary:
		case OperationalActivityType.OperationalActivityType_UnrealSeaSanGuo:
		case OperationalActivityType.OperationalActivityType_TaiWuXiShuai:
			JumpToUnrealSea(_1);
			break;
		case OperationalActivityType.OperationalActivityType_StrangeMaze:
			JumpToStrangeMaze(_1);
			break;
		case OperationalActivityType.OperationalActivityType_StrangeMaze2:
			JumpToStrangeMaze2(_1);
			break;
		case OperationalActivityType.OperationalActivityType_MotseTheroy:
		case OperationalActivityType.OperationalActivityType_MoziYunNiHeJi:
			JumpToMozi(_1);
			break;
		case OperationalActivityType.OperationalActivityType_OldRegion:
			JumpToChasm(_1);
			break;
		case OperationalActivityType.OperationalActivityType_Buddha:
			JumpToBuddha(_1);
			break;
		case OperationalActivityType.OperationalActivityType_DiceTable:
			JumpToDiceTable();
			break;
		case OperationalActivityType.OperationalActivityType_WindowJump:
		case OperationalActivityType.OperationalActivityType_FengShen:
		case OperationalActivityType.OperationalActivityType_JiangHuShouJi:
		case OperationalActivityType.OperationalActivityType_SimulationGame:
			GeneralJump(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_XianJian:
			JumpToXianJian(_1);
			break;
		case OperationalActivityType.OperationalActivityType_BattlePass:
			JumpToBattlePass(_1);
			break;
		case OperationalActivityType.OperationalActivityType_ClimbTower:
			JumpToXuanYuanSword(_1);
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
			JumpToEnScrollDraw(_1._0024dCe());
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
			ActivityParam activityParam2 = _1._0024ECe().OperationalActivityParms.get_Item(0);
			JumpToPinBallMachine(activityParam2.P1);
			break;
		}
		case OperationalActivityType.OperationalActivityType_SwordCompetition:
			JumpToYiJianLu();
			break;
		case OperationalActivityType.OperationalActivityType_SwordCompetitionNewChapter:
			if (_1 != null)
			{
				GetMissionReward(_1, _1);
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
			JumpToFlopGame(_1);
			break;
		case OperationalActivityType.OperationalActivityType_YunShan:
			JumpToYunShanActivity(_1);
			break;
		case OperationalActivityType.OperationalActivityType_RechargeRebates:
			GetRechargeRebatesReward(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_ShenLinJinDanZengLi:
			GetShenLinJinDanReward(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_FaBaoChallenge:
			OperateActivityUIUtil.JumpToFabaoChallenge(m_currIntent, _1, Pause);
			break;
		case OperationalActivityType.OperationalActivityType_SouShenMain:
			JumpToShouShen(_1);
			break;
		case OperationalActivityType.OperationalActivityType_XiyouStory:
			JumpToXiYou(_1);
			break;
		case OperationalActivityType.OperationalActivityType_XiyouRogue:
			JumpToXiYouRogue(_1);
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
			OperateActivityUIUtil.JumpToActivityIntegrationEntry(_1, m_currIntent, Pause);
			break;
		case OperationalActivityType.OperationalActivityType_EightDiagram:
			OperateActivityUIUtil.JumpToEightDiagram(m_currIntent, Pause);
			break;
		case OperationalActivityType.OperationalActivityType_FengShenStory:
			OperateActivityUIUtil.JumpToFengShenStoryMain(m_currIntent, Pause);
			break;
		case OperationalActivityType.OperationalActivityType_SoulAbyssNewHardShow:
			OperateActivityUIUtil.JumpToSoulAbyssNewHard(_1._0024dCe(), m_currIntent, Pause);
			break;
		case OperationalActivityType.OperationalActivityType_SuHunShow:
			OperateActivityUIUtil.JumpToSuHun(m_currIntent, Pause);
			break;
		case OperationalActivityType.OperationalActivityType_SelectWishJewelry:
			OperateActivityUIUtil.JumpToWishJewelry(m_currIntent, Pause);
			break;
		case OperationalActivityType.OperationalActivityType_GDTribulation:
			OperateActivityUIUtil.JumpToGDTribulation(_1, m_currIntent, Pause);
			break;
		case OperationalActivityType.OperationalActivityType_GDTribulationChallenge:
			GetGDChallengeReward(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_RelicBattle:
			OperateActivityUIUtil.JumpToRelicBattle(_1, m_currIntent, Pause);
			break;
		case OperationalActivityType.OperationalActivityType_RiftChallenge:
		case OperationalActivityType.OperationalActivityType_RiftNewChapter:
			if (_1 != null)
			{
				GetMissionReward(_1, _1);
			}
			else
			{
				OperateActivityUIUtil.JumpToRiftChallenge(_1, m_currIntent, Pause);
			}
			break;
		case OperationalActivityType.OperationalActivityType_CTriditionalStyle:
			OperateActivityUIUtil.JumpToCTriditionalStyle(_1, m_currIntent, Pause);
			break;
		case OperationalActivityType.OperationalActivityType_CollectionPanelShow:
			OperateActivityUIUtil.JumpToCollectPanelShow(_1, m_currIntent, Pause);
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
			CharacterSkinReClaimReward(_1, _1);
			break;
		case OperationalActivityType.OperationalActivityType_BotGameAssistance:
			OperateActivityUIUtil.JumpToBotGameAssist(m_currIntent, Pause);
			break;
		case OperationalActivityType.OperationalActivityType_FreeTenSelect:
			OperateActivityUIUtil.JumpToSelectCard(OperationalActivityType.OperationalActivityType_FreeTenSelect, m_currIntent, Pause);
			break;
		default:
			GetMissionReward(_1, _1);
			break;
		}
	}

	private void ClickSurveyItemCb(ILBOperationalActivityBase _1, ActivityParam _1)
	{
		if (_1 != null && _1 != null)
		{
			bool flag = OperateActivityUIUtil.IsMissionUnLock(_1, _1);
			OperationalActivityMissionStatus missionStatus = OperateActivityUIUtil.GetMissionStatus(_1, _1);
			if (flag && missionStatus == OperationalActivityMissionStatus.UnCompleted)
			{
				WindowJumpIntent windowJumpIntent = new WindowJumpIntent();
				windowJumpIntent.PushParam(_1.P1);
				windowJumpIntent.PushParam(_1);
				windowJumpIntent.PushParam(_1);
				windowJumpIntent.m_onBack = SurveySDKBack;
				WindowJump.JumpTo(WindowJump.JumpType.Survey, windowJumpIntent);
			}
		}
	}

	private void SurveySDKBack(WindowJumpIntent _1, bool _1)
	{
		Debug.Log("SurveySDKBack result=" + _1);
		if (_1 && _1 != null)
		{
			ILBOperationalActivityBase classParam = _1.GetClassParam<ILBOperationalActivityBase>(1);
			ActivityParam classParam2 = _1.GetClassParam<ActivityParam>(2);
			OperationalSurveyCommitNetTask operationalSurveyCommitNetTask = new OperationalSurveyCommitNetTask(OperateActivityUIUtil.GetMissionIndex(classParam, classParam2));
			ulong instanceId = classParam?._0024DCe() ?? 0;
			operationalSurveyCommitNetTask.EventOnStop += (Task task) =>
			{
				ProcessNetResult((task as OperationalSurveyCommitNetTask)?.Result ?? 0, instanceId);
			};
			operationalSurveyCommitNetTask.Start();
		}
	}

	private void ClickGotoWebItemCb(ILBOperationalActivityBase _1)
	{
		if (_1 != null)
		{
			ActivityParam activityParam = _1._0024ECe().OperationalActivityParms.get_Item(0);
			WindowJumpIntent windowJumpIntent = new WindowJumpIntent();
			windowJumpIntent.PushParam("activity");
			if (activityParam != null)
			{
				windowJumpIntent.PushParam(activityParam.P1.ToString());
			}
			WindowJump.JumpTo(WindowJump.JumpType.WebAction, windowJumpIntent);
		}
	}

	private void GotoWebSDKBack(WindowJumpIntent _1, bool _1)
	{
		Debug.Log("GotoWebSDKBack result=" + _1);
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

	private void OnWechatFollowAck(Task _1)
	{
		OperationalWechatFollowReqNetTask operationalWechatFollowReqNetTask = _1 as OperationalWechatFollowReqNetTask;
		ulong num = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_WeChatOfficialAccountsFollow)?._0024DCe() ?? 0;
		if (operationalWechatFollowReqNetTask != null)
		{
			ProcessNetResult(operationalWechatFollowReqNetTask.Result, num, _1: false);
		}
	}

	private void ClickGoTurnBtnCb(ILBOperationalActivityBase _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			if (_1 == null || !_1._0024jCe(projectUPlayerContext.GetCurrServerTime()) || _1._0024ICe(projectUPlayerContext.GetCurrServerTime()) || !_1._0024hCe(projectUPlayerContext.GetCurrServerTime()))
			{
				ProcessNetResult(6908, 0uL);
			}
			else
			{
				TurnTableUtil.OpenTurnTablePanel(_1, CurrentIntent);
			}
		}
	}

	private void ClickWeekFundBuyBtn(ILBOperationalActivityBase _1)
	{
		ConfigDataFundInfo configDataFundInfo = FundConfig();
		if (configDataFundInfo == null)
		{
			Debug.LogError("week fund is null");
		}
		else
		{
			BuyGift(_1._0024DCe(), configDataFundInfo.ActiveGiftStoreItemId);
		}
	}

	private void ClickWeekFundDayGetBtn(ILBOperationalActivityBase _1, ActivityParam _1)
	{
		ConfigDataFundInfo configDataFundInfo = FundConfig();
		if (configDataFundInfo == null || _1 == null)
		{
			Debug.LogError("week fund is null or param is null");
		}
		else
		{
			if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
			{
				return;
			}
			int _2 = 0;
			if (!projectUPlayerContext.GamePlayer._0024mpD(_1.P1, out _2))
			{
				CommonUtility.ShowErrorCodeStringInfo(_2);
				return;
			}
			ulong instanceId = _1._0024DCe();
			GetFundRewardNetTask getFundRewardNetTask = new GetFundRewardNetTask(instanceId, _1.P1);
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
		FundInfo fundInfo = projectUPlayerContext.GamePlayer._0024npD();
		if (fundInfo == null)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataFundInfo(fundInfo.Id);
	}

	private void ClickRechargeSignGiftBuyBtn(ILBOperationalActivityBase _1, ActivityParam _1)
	{
		BuyGift(_1._0024DCe(), _1.P1);
	}

	private void ClickGetRechargeSignRewardBtn(ILBOperationalActivityBase _1, ActivityParam _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		int _2 = 0;
		if (!projectUPlayerContext.GamePlayer._0024UvD(_1._0024DCe(), _1.P2, _1.P3, out _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		ulong instanceId = _1._0024DCe();
		GetRechargeSignActivityRewardsNetTask getRechargeSignActivityRewardsNetTask = new GetRechargeSignActivityRewardsNetTask(instanceId, _1.P2, _1.P3);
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

	private void BuyGift(ulong _1, int _1)
	{
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(_1);
		if (configDataGiftStoreItemInfo != null)
		{
			m_giftInstanceId = _1;
			GameDoPay.GiftStoreBuyReq(configDataGiftStoreItemInfo, 1);
		}
	}

	private void BuyGiftRecordInstanceId(ulong _1, int _1)
	{
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(_1);
		if (configDataGiftStoreItemInfo != null)
		{
			m_giftInstanceId = _1;
		}
	}

	private void PlayerContex_OnGiftStoreBuyNtf(string _1)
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

	private void ClickLinearGiftRewardBtn(ILBOperationalActivityBase _1, ActivityParam _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			int _2 = 0;
			if (!projectUPlayerContext.GamePlayer._0024uTD(_1.P1, out _2))
			{
				CommonUtility.ShowErrorCodeStringInfo(_2);
			}
			else if (_1.P2 == 1)
			{
				GetFreeLinearGift(_1, _1);
			}
			else
			{
				BuyGift(_1._0024DCe(), _1.P1);
			}
		}
	}

	private void GetFreeLinearGift(ILBOperationalActivityBase _1, ActivityParam _1)
	{
		ulong instanceId = _1._0024DCe();
		GetFreeLinearGiftRewardNetTask getFreeLinearGiftRewardNetTask = new GetFreeLinearGiftRewardNetTask(instanceId, _1.P1);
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
			GetRechargeBenefitInfoNetTask getRechargeBenefitInfoNetTask = new GetRechargeBenefitInfoNetTask(activityInfo._0024DCe());
			getRechargeBenefitInfoNetTask.EventOnStop += SendGetRechargeBenefitInfoAck;
			getRechargeBenefitInfoNetTask.Start();
		}
	}

	private void SendGetRechargeBenefitInfoAck(Task _1)
	{
		GetRechargeBenefitInfoNetTask getRechargeBenefitInfoNetTask = _1 as GetRechargeBenefitInfoNetTask;
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_RechargeBenefit);
		ProcessNetResult(getRechargeBenefitInfoNetTask?.Result ?? 0, activityInfo?._0024DCe() ?? 0);
	}

	private void SendGetRechargeBenefitRewardInfo(ILBOperationalActivityBase _1)
	{
		if (_1 != null)
		{
			GetRechargeBenefitRewardNetTask getRechargeBenefitRewardNetTask = new GetRechargeBenefitRewardNetTask(_1._0024DCe());
			getRechargeBenefitRewardNetTask.EventOnStop += SendGetRechargeBenefitRewardAck;
			getRechargeBenefitRewardNetTask.Start();
		}
	}

	private void SendGetRechargeBenefitRewardAck(Task _1)
	{
		GetRechargeBenefitRewardNetTask getRechargeBenefitRewardNetTask = _1 as GetRechargeBenefitRewardNetTask;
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
					TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb((StringTableId)num));
				}
				else
				{
					TipWindowUITask.ShowTipWindow("ZLong error code：" + result);
				}
			}
		}
		ProcessNetResult(getRechargeBenefitRewardNetTask?.Result ?? 0, activityInfo?._0024DCe() ?? 0);
	}

	private void GetRechargeRebatesReward(ILBOperationalActivityBase _1, ActivityParam _1)
	{
		int missionIdx = OperateActivityUIUtil.GetMissionIndex(_1, _1);
		if (_1._0024ECe().IsRechargeRebatesMultiRewardMode(missionIdx))
		{
			EmbedMissionInfoForClient missionInfoForClient = OperateActivityUIUtil.GetMissionInfoForClient(_1, _1);
			if (missionInfoForClient == null)
			{
				Debug.LogError("missionInfo not found!");
				return;
			}
			RechargeRebateSelectUITask.StartRechargeRebateSelectUITask(_1._0024ECe().GetRechargeRebatesMultiRewards(missionIdx), missionInfoForClient, (int num) =>
			{
				if (num > 0)
				{
					List<ProDictionary> list = new List<ProDictionary>
					{
						new ProDictionary
						{
							Key = 1,
							Value = num
						}
					};
					if (GameStaticVar.gamePlayer._0024jTD(_1._0024DCe(), missionIdx, list, out var _2))
					{
						GetMissionReward(_1, _1, num);
					}
					else
					{
						CommonUtility.ShowErrorCodeStringInfo(_2);
					}
				}
			});
		}
		else
		{
			GetMissionReward(_1, _1);
		}
	}

	private void GetAccumulateSelectCardReward(ILBOperationalActivityBase _1, ActivityParam _1)
	{
		ulong instanceId = _1._0024DCe();
		int num = 0;
		switch (_1.P1)
		{
		case 1:
			num = _1.P2;
			break;
		case 2:
		case 3:
			num = _1.P3;
			break;
		default:
			Debug.LogError("ActivityParam P1:{0} data is wrong.", _1.P1);
			break;
		}
		new AccumulateSelectCardReceiveRewardsNetTask(instanceId, num, (AccumulateSelectCardReceiveRewardType)_1.P1).Send((AccumulateSelectCardReceiveRewardsNetTask accumulateSelectCardReceiveRewardsNetTask) =>
		{
			if (accumulateSelectCardReceiveRewardsNetTask.Result == 0)
			{
				ShowRewardUITask.StartUITask(accumulateSelectCardReceiveRewardsNetTask.Rewards);
			}
			ProcessNetResult(accumulateSelectCardReceiveRewardsNetTask.Result, instanceId);
		});
	}

	private void GetShenLinJinDanReward(ILBOperationalActivityBase _1, ActivityParam _1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return;
		}
		bool flag = gamePlayer._0024ZRD(_1.P1);
		bool flag2 = gamePlayer._0024asD(_1.P1);
		Debug.Log($"OnClickActivityItem GetShenLinJinDanReward mission={_1.P1},com={flag},wait={flag2}");
		if (flag)
		{
			return;
		}
		if (flag2)
		{
			MissionUITask.SendMissionCompleteMsg(_1.P1, delegate
			{
				ProcessNetResult(0, _1._0024DCe());
			});
			return;
		}
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(_1.P1);
		if (configDataMissionInfo != null && configDataMissionInfo.GoToFunction != GameFunctionType.GameFunctionType_None && WindowJump.CanOpenJumpFunction(configDataMissionInfo.GoToFunction, 0, 0, _1: true))
		{
			UIIntentReturnable prevIntent = m_currIntent as UIIntentReturnable;
			WindowJumpIntent windowJumpIntent = new WindowJumpIntent
			{
				m_prevIntent = prevIntent
			};
			WindowJump.JumpTo(configDataMissionInfo.GoToFunction, windowJumpIntent, _1: true, Pause);
		}
	}

	private void GetMissionReward(ILBOperationalActivityBase _1, ActivityParam _1, int _1 = 0)
	{
		if (_1 == null || _1 == null)
		{
			return;
		}
		ulong instanceId = _1?._0024DCe() ?? 0;
		OperationalActivityGainRewardNetTask operationalActivityGainRewardNetTask = new OperationalActivityGainRewardNetTask(_1, _1, _1);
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

	private void GetGDChallengeReward(ILBOperationalActivityBase _1, ActivityParam _1)
	{
		if (_1 == null || _1 == null)
		{
			return;
		}
		int p = _1._0024ECe().OperationalActivityParms.get_Item(0).P1;
		ConfigDataGDTribulationChallengeInfo configDataGDTribulationChallengeInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationChallengeInfo(p);
		string text = RankingListHelper._0024vkb(RankingListType.RankingListType_GDTribulationChallengeLS2, configDataGDTribulationChallengeInfo.JoinLevelId);
		RankingListInfo rankingListInfo = GameStaticVar.gamePlayer._0024BUd(text);
		if (!GameStaticVar.gamePlayer._0024VpD(_1.P1, rankingListInfo?.RankCount ?? 0, out var _))
		{
			return;
		}
		new GDChallengeRewardNetTask(_1.P1).Send((GDChallengeRewardNetTask gDChallengeRewardNetTask) =>
		{
			if (gDChallengeRewardNetTask.Result == 0)
			{
				ShowRewardUITask.StartUITask(gDChallengeRewardNetTask.Reward);
			}
			ProcessNetResult(gDChallengeRewardNetTask.Result, _1._0024DCe());
		});
	}

	private void CharacterSkinReClaimReward(ILBOperationalActivityBase _1, ActivityParam _1)
	{
		new CharacterSkinReClaimNetTask(_1._0024DCe()).Send((CharacterSkinReClaimNetTask characterSkinReClaimNetTask) =>
		{
			if (characterSkinReClaimNetTask.Result == 0)
			{
				ShowRewardUITask.StartUITask(characterSkinReClaimNetTask.RewardItems);
			}
			ProcessNetResult(characterSkinReClaimNetTask.Result, _1._0024DCe());
		});
	}

	private void JumpToXianJian(ILBOperationalActivityBase _1)
	{
		OperateActivityUIUtil.JumpToXianJian(_1, Pause);
	}

	private void JumpToUnrealSea(ILBOperationalActivityBase _1)
	{
		OperateActivityUIUtil.JumpToUnrealSea(_1, m_currIntent, Pause);
	}

	private void JumpToStrangeMaze(ILBOperationalActivityBase _1)
	{
		OperateActivityUIUtil.JumpToStrangeMaze(_1, Pause);
	}

	private void JumpToStrangeMaze2(ILBOperationalActivityBase _1)
	{
		OperateActivityUIUtil.JumpToStrangeMaze2(_1, Pause);
	}

	private void JumpToMozi(ILBOperationalActivityBase _1)
	{
		OperateActivityUIUtil.JumpToMozi(_1, m_currIntent, Pause);
	}

	private void JumpToChasm(ILBOperationalActivityBase _1)
	{
		OperateActivityUIUtil.JumpToChasm(_1, m_currIntent, Pause);
	}

	private void JumpToBuddha(ILBOperationalActivityBase _1)
	{
		OperateActivityUIUtil.JumpToBuddha(_1, m_currIntent, Pause);
	}

	private void JumpToJiuRuCompanion(ILBOperationalActivityBase _1)
	{
		OperateActivityUIUtil.JumpToJiuRuCompanion(m_currIntent, Pause);
	}

	private void JumpToSelectCard(ILBOperationalActivityBase _1)
	{
		if (_1 != null && _1._0024ECe() != null)
		{
			RepeatedField<ActivityParam> operationalActivityParms = _1._0024ECe().OperationalActivityParms;
			int num = ((operationalActivityParms != null && operationalActivityParms.Count > 0) ? operationalActivityParms.get_Item(0).P1 : 0);
			WindowJumpIntent windowJumpIntent = new WindowJumpIntent();
			windowJumpIntent.PushParam(num);
			windowJumpIntent.m_prevIntent = m_currIntent;
			WindowJump.JumpTo(GameFunctionType.GameFunctionType_Raffle, windowJumpIntent, true);
		}
	}

	private void GeneralJump(ILBOperationalActivityBase _1, ActivityParam _1)
	{
		if (_1 == null || _1._0024ECe() == null)
		{
			return;
		}
		switch (OperateActivityUIUtil.GetActivityClientLogicType(_1))
		{
		case OperationalActivityType.OperationalActivityType_AlipayActivity:
		{
			if (_1 != null)
			{
				BuyGift(_1._0024DCe(), _1.P1);
				break;
			}
			ConfigDataOperationalActivityExtension configDataOperationalActivityExtension = ConfigDataLoader.Instance.GetConfigDataOperationalActivityExtension(_1._0024ECe().ID);
			if (configDataOperationalActivityExtension != null)
			{
				Debug.Log("alipay openurl " + configDataOperationalActivityExtension.StrParam1);
				Application.OpenURL(configDataOperationalActivityExtension.StrParam1);
			}
			break;
		}
		case OperationalActivityType.OperationalActivityType_FestivalLimit:
		case OperationalActivityType.OperationalActivityType_LimitTimeDiscount:
			if (_1 != null)
			{
				BuyGiftRecordInstanceId(_1._0024DCe(), _1.P1);
			}
			break;
		default:
			OperateActivityUIUtil.GeneralJump(_1, _1, m_currIntent, Pause);
			break;
		}
	}

	private void JumpToEnScrollDraw(int _1)
	{
		OperateActivityUIUtil.JumpToEnScrollDraw(_1, m_currIntent);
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

	private void JumpToBattlePass(ILBOperationalActivityBase _1)
	{
		OperateActivityUIUtil.JumpToBattlePass(_1, m_currIntent, Pause);
	}

	private void JumpToXuanYuanSword(ILBOperationalActivityBase _1)
	{
		OperateActivityUIUtil.JumpToXuanYuanSword(_1, m_currIntent, Pause);
	}

	private void JumpToYunShanActivity(ILBOperationalActivityBase _1)
	{
		OperateActivityUIUtil.JumpToYunShanActivity(_1, m_currIntent, Pause);
	}

	private void JumpToShouShen(ILBOperationalActivityBase _1)
	{
		OperateActivityUIUtil.JumpToSouShen(_1, m_currIntent, Pause);
	}

	private void JumpToXiYou(ILBOperationalActivityBase _1)
	{
		OperateActivityUIUtil.JumpToXiYou(m_currIntent, Pause);
	}

	private void JumpToXiYouRogue(ILBOperationalActivityBase _1)
	{
		OperateActivityUIUtil.JumpToXiYouRogue(m_currIntent, Pause);
	}

	private void JumpToPinBallMachine(int _1)
	{
		OperateActivityUIUtil.JumpToPinBallMachine(_1, m_currIntent, Pause);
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

	private void JumpToFlopGame(ILBOperationalActivityBase _1)
	{
		OperateActivityUIUtil.JumpToFlopGame(m_currIntent, _1, Pause);
	}

	private void JumpToDunHuang()
	{
		OperateActivityUIUtil.JumpToDunHuang(m_currIntent, Pause);
	}

	private void ProcessNetResult(int _1, ulong _1, bool _1 = true)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || State != TaskState.Running)
		{
			return;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = projectUPlayerContext.GamePlayer._0024DTD(_1);
		bool flag = true;
		if (iLBOperationalActivityBase != null)
		{
			flag = !iLBOperationalActivityBase._0024jCe(projectUPlayerContext.GetCurrServerTime()) || iLBOperationalActivityBase._0024ICe(projectUPlayerContext.GetCurrServerTime());
		}
		if ((_1 == 6906) | flag)
		{
			UpdateAll(_1 ? 6908 : 0);
			return;
		}
		if ((_1 != 0) & _1)
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(_1);
		}
		UpdateSingle(_1);
	}
}
