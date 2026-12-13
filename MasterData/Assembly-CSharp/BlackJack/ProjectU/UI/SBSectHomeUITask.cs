using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SBSectHomeUITask(string _1) : UITask(typeof(SBSectHomeUITask).Name)
{
	private SBSectHomeUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SBSectHomeUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SBVBeastPrefab_ABS/SBVBeastMainUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SBSectHomeUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SBSectHomeUIController"),
			m_ctrlName = "SBSectHomeUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent _1, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SBSectHomeUITask).Name);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, (bool flag) =>
		{
			if (!flag && _1 != null)
			{
				_1(obj: false);
			}
		}, _1: true, _1);
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		return base.OnNewIntent(_1, _1);
	}

	protected override void OnStop()
	{
		UnRegisterNetEvent();
		base.OnStop();
	}

	public override void PrepareForStartOrResume(UIIntent _1, Action<bool> _1)
	{
		SBSectCharacterEnterReqTask sBSectCharacterEnterReqTask = new SBSectCharacterEnterReqTask();
		sBSectCharacterEnterReqTask.EventOnStop += (Task task) =>
		{
			SBSectCharacterEnterReqTask sBSectCharacterEnterReqTask2 = task as SBSectCharacterEnterReqTask;
			if (sBSectCharacterEnterReqTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(sBSectCharacterEnterReqTask2.Result);
			}
			if (_1 != null)
			{
				_1(sBSectCharacterEnterReqTask2.Result == 0);
			}
		};
		sBSectCharacterEnterReqTask.Start();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SBSectHomeUIController;
			m_mainCtrl.SetButtonClickListener("m_backBtn", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_buzhenBtn", OnBuzhenButtonClick);
			m_mainCtrl.SetButtonClickListener("m_rankBtn", OnRankButtonClick);
			m_mainCtrl.SetButtonClickListener("m_reputationBtn", OnReputationButtonClick);
			m_mainCtrl.SetButtonClickListener("m_reportBtn", OnReportButtonClick);
			m_mainCtrl.SetButtonClickListener("m_shenshouBtn", OnShenshouButtonClick);
			m_mainCtrl.SetButtonClickListener("m_shenshouGuajiBtn", OnShenshouGuajiButtonClick);
			m_mainCtrl.SetButtonClickListener("m_jiguanBtn", OnJiguanButtonClick);
			m_mainCtrl.SetButtonClickListener("m_qiecuoBtn", OnQiecuoButtonClick);
			m_mainCtrl.SetButtonClickListener("m_chuangongBtn", OnChuanGongButtonClick);
			m_mainCtrl.SetButtonClickListener("m_infoBtn", OnQuickCb);
			m_mainCtrl.SetButtonClickListener("m_explainBtn", OnExplainBtnClick);
			m_mainCtrl.SetButtonClickListener("m_explainInstructBtn", OnExplainInstructBtnClick);
			m_mainCtrl.EventPlaqueButtonClick = OnPlaqueButtonClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			_ = m_currPipeLineCtx.m_isTaskResume;
		}
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		SBSectHomeUIUtil.UpdateRedMark();
		SBSectHomeUIUtil.CheckAndPopReputationLevelUpTip();
		m_mainCtrl.UpdatePanelInfo(flag);
		if (flag)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("SBSectHomeUITask OnBackButtonClick");
		ClearCharacterCache();
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnBuzhenButtonClick(UIControllerBase _1)
	{
		Debug.Log("SBSectHomeUITask OnBuzhenButtonClick");
		if (SBSectHomeUIUtil.CheckFunctionOnSeason(GameFunctionType.GameFunctionType_SelfBuildSect))
		{
			SBSectPrepareDefenseAttackUITask.StartUITask(_1: true, null, CurrentIntent, Pause);
		}
	}

	private void OnRankButtonClick(UIControllerBase _1)
	{
		Debug.Log("SBSectHomeUITask OnRankButtonClick");
		if (SBSectHomeUIUtil.CheckRankOpen())
		{
			SBSectRankUITask.StartUITask(m_currIntent);
		}
	}

	private void OnReputationButtonClick(UIControllerBase _1)
	{
		Debug.Log("SBSectHomeUITask OnReputationButtonClick");
		if (!SBSectHomeUIUtil.CheckFunctionIsOff(GameFunctionType.GameFunctionType_SelfBuildSect))
		{
			SBSectReputationUITask.StartUITask(m_currIntent);
		}
	}

	private void OnReportButtonClick(UIControllerBase _1)
	{
		Debug.Log("SBSectHomeUITask OnReportButtonClick");
		if (SBSectHomeUIUtil.CheckFunctionOpen(GameFunctionType.GameFunctionType_SelfBuildSect))
		{
			SBSectBattleReportUITask.StartUITask(m_currIntent);
		}
	}

	private void OnPlaqueButtonClick()
	{
		Debug.Log("SBSectHomeUITask OnPlaqueButtonClick");
		if (SBSectHomeUIUtil.CheckFunctionOpen(GameFunctionType.GameFunctionType_SelfBuildPlaque))
		{
			SBSectPlaqueStyleUITask.StartUITask(m_currIntent);
		}
	}

	private void OnShenshouButtonClick(UIControllerBase _1)
	{
		Debug.Log("SBSectHomeUITask OnShenshouButtonClick");
		HuanShouEntryUITask.StartUITask(m_currIntent, delegate
		{
			Pause();
		});
	}

	private void OnShenshouGuajiButtonClick(UIControllerBase _1)
	{
		Debug.Log("SBSectHomeUITask OnShenshouGuajiButtonClick");
		HuanShouHangUpUtil.TaskAllResourcePoint((bool flag) =>
		{
			Debug.Log("OnShenshouGuajiButtonClick result=" + flag);
			if (flag)
			{
				StartUpdatePipeLine();
			}
		});
	}

	private void OnJiguanButtonClick(UIControllerBase _1)
	{
		Debug.Log("SBSectHomeUITask OnJiguanButtonClick");
		if (SBSectHomeUIUtil.CheckFunctionOnSeason(GameFunctionType.GameFunctionType_SelfBuildSectOrgan) && SBSectMechanismUITask.StartUITask(m_currIntent) != null)
		{
			Pause();
		}
	}

	private void OnQiecuoButtonClick(UIControllerBase _1)
	{
		Debug.Log("SBSectHomeUITask OnQiecuoButtonClick");
		if (!SBSectHomeUIUtil.CheckQiecuoOpen())
		{
			return;
		}
		SBSectChallengeInfo matchedValidChallenge = SBSectAttackDefenseUtility.GetMatchedValidChallenge();
		if (matchedValidChallenge != null)
		{
			SBSectPrepareDefenseAttackUITask.StartUITask(_1: false, matchedValidChallenge, CurrentIntent, Pause);
			return;
		}
		SBSectChallengeInfo sBSectChallengeInfo = GameStaticVar.gamePlayer._0024BYD();
		if (sBSectChallengeInfo != null && sBSectChallengeInfo.Status == SBSectChallengeStatus.WaitMatchConfirm)
		{
			AttackMatchData result = Singleton<SBSectAttackMatchLocalDataManager>.Instance.GetResult();
			if (result != null && result.ChallengeInstanceId == sBSectChallengeInfo.InstanceId)
			{
				DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
				DateTime dateTime = new DateTime(result.MatchEndTime);
				if (currServerTime < dateTime)
				{
					SBSectMatchUserSummary sBSectMatchUserSummary = new SBSectMatchUserSummary(sBSectChallengeInfo.DefenderInfo.PlayerInfo, sBSectChallengeInfo.DefenderSummaryInfo);
					SBSectPVPMatchUITask.StartUITask(result.ChallengeInstanceId, result.MatchEndTime, sBSectMatchUserSummary, CurrentIntent, () =>
					{
						UIManager.Instance.FindUITaskWithName(typeof(SBSectPVPMatchUITask).Name)?.ReturnFromRedirectPipLineOnLoadAllResCompleted();
					});
					return;
				}
			}
		}
		if (!GameStaticVar.gamePlayer._0024tyD(out var _2, out var _) && _2 != 13527 && _2 != 13526)
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			return;
		}
		SBSectAttackDefenseUtility.RequestSBSectUserRank(GameStaticVar.gamePlayer._0024PeD(), (int num) =>
		{
			SBSectPreparePVPMatchUITask.StartUITask(num, CurrentIntent);
		}, (int num) =>
		{
			TipWindowUITask.ShowTipWindow(num, TipWindowUITask.TipType.Normal);
		});
	}

	private void OnChuanGongButtonClick(UIControllerBase _1)
	{
		Debug.Log("SBSectHomeUITask OnChuanGongButtonClick");
		if (!SBSectHomeUIUtil.CheckChuanGongOpen())
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			SBSectMemberListUITask.StartUITask(m_currIntent, delegate
			{
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			});
		});
	}

	private void OnExplainBtnClick(UIControllerBase _1)
	{
		Debug.Log("SBSectHomeUITask OnExplainBtnClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SelfBuildSect);
	}

	private void OnExplainInstructBtnClick(UIControllerBase _1)
	{
		Debug.Log("SBSectHomeUITask OnExplainInstructBtnClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SelfBuildSectInstructions);
	}

	private void OnQuickCb(UIControllerBase _1)
	{
		Debug.Log("SBSectHomeUITask OnQuickCb");
		QuickEnterUITask.SetBelongUITask(this, _1: true, () =>
		{
			Pause();
			ClearCharacterCache();
		});
	}

	private void ClearCharacterCache()
	{
		new SBSectCharacterLeaveReqNetTask().Send(null);
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_LouLan");
	}
}
