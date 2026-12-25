using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class UnchartedUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "UnchartedRootUILayer",
			m_layerResPath = ConstDefine.m_unchartedRootResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[3]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "UnchartedRootUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.UnchartedUIController"),
			m_ctrlName = "UnchartedUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "UnchartedRootUILayer",
			m_attachPath = "./StageListScrollView",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.UnchartedTrainListUIController"),
			m_ctrlName = "UnchartedTrainListUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "UnchartedRootUILayer",
			m_attachPath = "./EntrustList",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.EntrustSelectUIController"),
			m_ctrlName = "EntrustSelectUIController"
		}
	};

	private UnchartedUIController m_mainCtrl;

	private UnchartedTrainListUIController m_listCtrl;

	private EntrustSelectUIController m_entrustSelectCtrl;

	private SecretsTopType m_selectedTopType;

	private float m_tickCounter;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static UnchartedUITask StartTask(UIIntent p1, SecretsTopType p2 = SecretsTopType.SecretsTopType_Unknow, Action p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(UnchartedUITask).Name);
		uIIntentReturnable.SetParam("topType", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3) is UnchartedUITask result))
		{
			Debug.LogError("start UnchartedRootUITask error! ");
			return null;
		}
		return result;
	}

	public UnchartedUITask(string p1)
		: base(p1)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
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
		AnalyzeIntent(p1 as UIIntentCustom);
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

	private void AnalyzeIntent(UIIntentCustom p1)
	{
		m_selectedTopType = p1.GetStructParam<SecretsTopType>("topType");
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as UnchartedUIController;
		if (m_mainCtrl != null)
		{
			UnchartedUIController mainCtrl = m_mainCtrl;
			mainCtrl.actionOnTabSelected = (Action<SecretsTopType, bool>)Delegate.Combine(mainCtrl.actionOnTabSelected, new Action<SecretsTopType, bool>(OnTabSelected));
			UnchartedUIController mainCtrl2 = m_mainCtrl;
			mainCtrl2.actionOnShopBtnClicked = (Action)Delegate.Combine(mainCtrl2.actionOnShopBtnClicked, new Action(OnShopBtnClicked));
			UnchartedUIController mainCtrl3 = m_mainCtrl;
			mainCtrl3.actionOnReturnBtnClicked = (Action)Delegate.Combine(mainCtrl3.actionOnReturnBtnClicked, new Action(OnReturnBtnClicked));
			UnchartedUIController mainCtrl4 = m_mainCtrl;
			mainCtrl4.actionOnTeamBtnClicked = (Action)Delegate.Combine(mainCtrl4.actionOnTeamBtnClicked, new Action(OnTeamBtnClicked));
			UnchartedUIController mainCtrl5 = m_mainCtrl;
			mainCtrl5.actionOnEntrustBtnClicked = (Action)Delegate.Combine(mainCtrl5.actionOnEntrustBtnClicked, new Action(OnEntrustBtnClicked));
			UnchartedUIController mainCtrl6 = m_mainCtrl;
			mainCtrl6.actionOnPastActivityCurrencyItemClick = (Action<int, ItemType>)Delegate.Combine(mainCtrl6.actionOnPastActivityCurrencyItemClick, new Action<int, ItemType>(OnPastActivityCurrencyItemClick));
			UnchartedUIController mainCtrl7 = m_mainCtrl;
			mainCtrl7.funcOnCheckTopActive = (Func<SecretsTopType, bool>)Delegate.Combine(mainCtrl7.funcOnCheckTopActive, new Func<SecretsTopType, bool>(OnCheckTopActive));
			UnchartedUIController mainCtrl8 = m_mainCtrl;
			mainCtrl8.funcOnCheckTopRedMark = (Func<SecretsTopType, bool>)Delegate.Combine(mainCtrl8.funcOnCheckTopRedMark, new Func<SecretsTopType, bool>(OnCheckTopRedMark));
			m_mainCtrl.SetButtonClickListener("m_mainButton", OnQuickCb);
		}
		m_listCtrl = m_uiCtrlArray[1] as UnchartedTrainListUIController;
		if (m_listCtrl != null)
		{
			UnchartedTrainListUIController listCtrl = m_listCtrl;
			listCtrl.actionOnSecretsBtnClicked = (Action<SecretsCopyType, List<int>>)Delegate.Combine(listCtrl.actionOnSecretsBtnClicked, new Action<SecretsCopyType, List<int>>(OnSecretsBtnClicked));
			UnchartedTrainListUIController listCtrl2 = m_listCtrl;
			listCtrl2.actionOnActivityBtnClicked = (Action<int>)Delegate.Combine(listCtrl2.actionOnActivityBtnClicked, new Action<int>(OnActivityBtnClicked));
			UnchartedTrainListUIController listCtrl3 = m_listCtrl;
			listCtrl3.actionOnOtherActivityBtnClicked = (Action<GameFunctionType>)Delegate.Combine(listCtrl3.actionOnOtherActivityBtnClicked, new Action<GameFunctionType>(OnOtherActivityBtnClicked));
			UnchartedTrainListUIController listCtrl4 = m_listCtrl;
			listCtrl4.actionOnPastActivityUnlock = (Action<int>)Delegate.Combine(listCtrl4.actionOnPastActivityUnlock, new Action<int>(OnPastActivityUnlock));
		}
		m_entrustSelectCtrl = m_uiCtrlArray[2] as EntrustSelectUIController;
		if (m_entrustSelectCtrl != null)
		{
			m_entrustSelectCtrl.actionOnItemClicked = OnEntrustSelectItemClicked;
		}
		RegisterListener();
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			UnchartedUIController mainCtrl = m_mainCtrl;
			mainCtrl.actionOnTabSelected = (Action<SecretsTopType, bool>)Delegate.Remove(mainCtrl.actionOnTabSelected, new Action<SecretsTopType, bool>(OnTabSelected));
			UnchartedUIController mainCtrl2 = m_mainCtrl;
			mainCtrl2.actionOnShopBtnClicked = (Action)Delegate.Remove(mainCtrl2.actionOnShopBtnClicked, new Action(OnShopBtnClicked));
			UnchartedUIController mainCtrl3 = m_mainCtrl;
			mainCtrl3.actionOnReturnBtnClicked = (Action)Delegate.Remove(mainCtrl3.actionOnReturnBtnClicked, new Action(OnReturnBtnClicked));
			UnchartedUIController mainCtrl4 = m_mainCtrl;
			mainCtrl4.actionOnTeamBtnClicked = (Action)Delegate.Remove(mainCtrl4.actionOnTeamBtnClicked, new Action(OnTeamBtnClicked));
			UnchartedUIController mainCtrl5 = m_mainCtrl;
			mainCtrl5.actionOnEntrustBtnClicked = (Action)Delegate.Remove(mainCtrl5.actionOnEntrustBtnClicked, new Action(OnEntrustBtnClicked));
			UnchartedUIController mainCtrl6 = m_mainCtrl;
			mainCtrl6.actionOnPastActivityCurrencyItemClick = (Action<int, ItemType>)Delegate.Remove(mainCtrl6.actionOnPastActivityCurrencyItemClick, new Action<int, ItemType>(OnPastActivityCurrencyItemClick));
			UnchartedUIController mainCtrl7 = m_mainCtrl;
			mainCtrl7.funcOnCheckTopActive = (Func<SecretsTopType, bool>)Delegate.Remove(mainCtrl7.funcOnCheckTopActive, new Func<SecretsTopType, bool>(OnCheckTopActive));
			UnchartedUIController mainCtrl8 = m_mainCtrl;
			mainCtrl8.funcOnCheckTopRedMark = (Func<SecretsTopType, bool>)Delegate.Remove(mainCtrl8.funcOnCheckTopRedMark, new Func<SecretsTopType, bool>(OnCheckTopRedMark));
		}
		if (m_listCtrl != null)
		{
			UnchartedTrainListUIController listCtrl = m_listCtrl;
			listCtrl.actionOnSecretsBtnClicked = (Action<SecretsCopyType, List<int>>)Delegate.Remove(listCtrl.actionOnSecretsBtnClicked, new Action<SecretsCopyType, List<int>>(OnSecretsBtnClicked));
			UnchartedTrainListUIController listCtrl2 = m_listCtrl;
			listCtrl2.actionOnActivityBtnClicked = (Action<int>)Delegate.Remove(listCtrl2.actionOnActivityBtnClicked, new Action<int>(OnActivityBtnClicked));
			UnchartedTrainListUIController listCtrl3 = m_listCtrl;
			listCtrl3.actionOnOtherActivityBtnClicked = (Action<GameFunctionType>)Delegate.Remove(listCtrl3.actionOnOtherActivityBtnClicked, new Action<GameFunctionType>(OnOtherActivityBtnClicked));
			UnchartedTrainListUIController listCtrl4 = m_listCtrl;
			listCtrl4.actionOnPastActivityUnlock = (Action<int>)Delegate.Remove(listCtrl4.actionOnPastActivityUnlock, new Action<int>(OnPastActivityUnlock));
		}
		if (m_entrustSelectCtrl != null)
		{
			m_entrustSelectCtrl.actionOnItemClicked = null;
		}
		UnregisterListener();
		Singleton<FunctionOpenManager>.Instance.DelTaskFromOpenManager(m_mainCtrl.gameObject);
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	private void RegisterListener()
	{
		GameStaticVar.playerContext.EventOnDailyRefreshNtf += OnDailyRefreshNtf;
		GameStaticVar.playerContext.EventOnAddNewOperationalActivityNtf += OnAddNewOperationalActivity;
		GameStaticVar.playerContext.EventOnOperationalActivityUpdateNtf += OnUpdateOperationalActivity;
		GameStaticVar.gamePlayer._0024sPd(OnRemoveOperationalActivity);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.UnchartedSweepComplete, OnUnchartedSweepComplete);
	}

	private void UnregisterListener()
	{
		GameStaticVar.playerContext.EventOnDailyRefreshNtf -= OnDailyRefreshNtf;
		GameStaticVar.playerContext.EventOnAddNewOperationalActivityNtf -= OnAddNewOperationalActivity;
		GameStaticVar.playerContext.EventOnOperationalActivityUpdateNtf -= OnUpdateOperationalActivity;
		GameStaticVar.gamePlayer._0024SPd(OnRemoveOperationalActivity);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.UnchartedSweepComplete, OnUnchartedSweepComplete);
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<int, ConfigDataSecretsInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSecretsInfo())
		{
			CollectSprite(list, item.Value.OpenedBgPath);
		}
		return list;
	}

	private void OnUnchartedSweepComplete(int p1)
	{
		m_listCtrl.UpdateRewardCountText();
	}

	private void OnDailyRefreshNtf()
	{
		Debug.Log("UnchartedUITask.OnDailyRefreshNtf");
		UpdateRedMark();
		if (m_listCtrl != null)
		{
			m_listCtrl.UpdateDaily();
		}
	}

	private void OnAddNewOperationalActivity(ILBOperationalActivityBase p1)
	{
		if (p1 != null && p1._0024Fke() != null && p1._0024fke() == OperationalActivityType.OperationalActivityType_MultiDrop)
		{
			Debug.Log($"UnchartedUITask.OnAddNewOperationalActivity, id: {p1._0024eke()}, type: MultiDrop");
			UpdateMultiDropMark();
		}
	}

	private void OnUpdateOperationalActivity(ILBOperationalActivityBase p1)
	{
		if (p1 != null && p1._0024Fke() != null && p1._0024fke() == OperationalActivityType.OperationalActivityType_MultiDrop)
		{
			Debug.Log($"UnchartedUITask.OnUpdateOperationalActivity, id: {p1._0024eke()}, type: MultiDrop");
			UpdateMultiDropMark();
		}
	}

	private void OnRemoveOperationalActivity(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_MultiDrop)
		{
			Debug.Log($"UnchartedUITask.OnRemoveOperationalActivity, id: {p1._0024eke()}, type: MultiDrop");
			UpdateMultiDropMark();
		}
	}

	private void OnShopBtnClicked()
	{
	}

	private void OnTeamBtnClicked()
	{
		if (!UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Team))
		{
			Pause();
			TeamSelectUITask.StartTask(m_currIntent);
		}
	}

	private void OnEntrustSelectItemClicked(EntrustInfo p1)
	{
		if (p1.needShowDialog)
		{
			DialogUITask.StartDialogUITask(p1.dialogId, DialogCallType.Normal, (int num) =>
			{
				EntrustReadyUITask.StartTask(p1);
			});
		}
		else
		{
			EntrustReadyUITask.StartTask(p1);
		}
	}

	private void OnEntrustBtnClicked()
	{
		m_entrustSelectCtrl.SetActiveSafely(p2: true);
		m_entrustSelectCtrl.UpdateView();
	}

	private bool OnCheckTopActive(SecretsTopType p1)
	{
		if (p1 == SecretsTopType.SecretsTopType_Past && !GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_PreviousActivity, out var _))
		{
			return false;
		}
		return m_listCtrl.CheckActive(p1);
	}

	private bool OnCheckTopRedMark(SecretsTopType p1)
	{
		if (m_listCtrl != null)
		{
			return m_listCtrl.CheckRedMark(p1);
		}
		return false;
	}

	private void OnQuickCb(UIControllerBase p1)
	{
		QuickEnterUITask.SetBelongUITask(this);
	}

	private void OnPastActivityCurrencyItemClick(int p1, ItemType p2)
	{
		ItemGetApproachUITask.StartUITask(p2, p1, m_currIntent);
	}

	private void OnReturnBtnClicked()
	{
		CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		Pause();
		ReturnPrevUITask();
		CommonUtility.FireWorldMapEnterEnd(m_currIntent);
	}

	private void OnSecretsBtnClicked(SecretsCopyType p1, List<int> p2)
	{
		switch (p1)
		{
		case SecretsCopyType.SecretsCopyType_CreateLife:
			CreateLifeUITask.StartTask(m_currIntent);
			Pause();
			break;
		case SecretsCopyType.SecretsCopyType_SpiritLight:
			SpiritLightUITask.StartTask(m_currIntent);
			Pause();
			break;
		case SecretsCopyType.SecretsCopyType_ArrestWarrant:
			ArrestWarrantUITask.StartTask(m_currIntent);
			Pause();
			break;
		case SecretsCopyType.SecretsCopyType_ExpInstance:
			ExpInstanceUITask.StartTask(m_currIntent);
			Pause();
			break;
		case SecretsCopyType.SecretsCopyType_CaveRaid:
			CaveRaidSelectUITask.StartTask(m_currIntent);
			Pause();
			break;
		case SecretsCopyType.SecretsCopyType_JiuRuTower:
			JiuRuTowerUITask.StartUITask(m_currIntent, JiuruTowerType.JiuruTowerType_Main);
			Pause();
			break;
		case SecretsCopyType.SecretsCopyType_AbyssChallenge:
			SoulAbyssUITask.StartTask(m_currIntent);
			Pause();
			break;
		case SecretsCopyType.SecretsCopyType_SouShen:
			SouShenEntryUITask.StartUITask(m_currIntent);
			Pause();
			break;
		case SecretsCopyType.SecretsCopyType_AbyssChallengeNewHard:
			SoulAbyssNewHardUITask.StartUITask(m_currIntent);
			Pause();
			break;
		case SecretsCopyType.SecretsCopyType_GDTribulation:
			GDTribulationMainUtil.StartMainUITaskCheckDialog(m_currIntent, p2.GetValueSafely(0, 0));
			Pause();
			break;
		case SecretsCopyType.SecretsCopyType_SixXuanXu:
			SixXuanXuPeriodListUITask.StartUITask(m_currIntent);
			Pause();
			break;
		}
	}

	private void OnPastActivityUnlock(int p1)
	{
		Debug.Log("UnchartedUITask.OnPastActivityUnlock");
		if (!OperateActivityUIUtil.IsPastActivity(p1) || OperateActivityUIUtil.IsPastActivityUnlocked(p1))
		{
			return;
		}
		MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_UnChartedPastActivityConfirmTip), () =>
		{
			UnchartedResidentActivityOpenNetTask unchartedResidentActivityOpenNetTask = new UnchartedResidentActivityOpenNetTask(p1);
			unchartedResidentActivityOpenNetTask.EventOnStop += (Task task) =>
			{
				if (task is UnchartedResidentActivityOpenNetTask unchartedResidentActivityOpenNetTask2)
				{
					if (unchartedResidentActivityOpenNetTask2.IsNetworkError)
					{
						Debug.LogError("BattlePassLevelPurchaseNetTask.IsNetworkError");
					}
					else if (unchartedResidentActivityOpenNetTask2.Result == 0)
					{
						StartUpdatePipeLine();
					}
				}
			};
			unchartedResidentActivityOpenNetTask.Start();
		}, null, MessageBoxType.Normal, p5: true);
	}

	private void OnActivityBtnClicked(int p1)
	{
		switch (UnchartedUIUtility.AdaptGameFunctionType(ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(p1).ActivityType))
		{
		case GameFunctionType.GameFunctionType_UnrealSea:
			if (!CheckActivityOpen(p1))
			{
				break;
			}
			{
				foreach (KeyValuePair<int, ConfigDataUnrealSeaSetting> item in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaSetting())
				{
					if (item.Value.ActivityID != p1)
					{
						continue;
					}
					bool flag = true;
					switch (item.Value.UI)
					{
					case UnrealSeaUI.UnrealSeaUI_Default:
						UnRealSeaManualUITask.StartUITask(p1, 0, m_currIntent);
						break;
					case UnrealSeaUI.UnrealSeaUI_Simple:
						UnRealSeaManualUITask_V2.StartUITask(p1, m_currIntent);
						break;
					case UnrealSeaUI.UnrealSeaUI_ActivityCamp:
						flag = CommonUITask.Instance.EnterActivityCamp(p1);
						break;
					case UnrealSeaUI.UnrealSeaUI_ZhongQiu:
						MidAutumnActivityUtils.EnterMidAutomn(MidAutumnActivityVersion.OB33, p1, m_currIntent);
						break;
					case UnrealSeaUI.UnrealSeaUI_OB39:
						GaoHuangJunMainUITask.StartUITask(m_currIntent, p1);
						break;
					case UnrealSeaUI.UnrealSeaUI_FengShenStore:
						flag = false;
						FengShenYanYiPlotMainUITask.StartUITask(m_currIntent, 0, p3: false, p4: false, null, (bool flag2) =>
						{
							if (flag2)
							{
								Pause();
							}
						});
						break;
					case UnrealSeaUI.UnrealSeaUI_CTriditionalStyle:
						CTriditionalStyleStoryUITask.StartUITaskByActivityId(m_currIntent, p1, 0, null, (bool flag2) =>
						{
							if (flag2)
							{
								Pause();
							}
						});
						break;
					default:
						CommonUITask.Instance.EnterMLScene(p1, m_currIntent);
						break;
					}
					if (flag)
					{
						Pause();
					}
					break;
				}
				break;
			}
		case GameFunctionType.GameFunctionType_NewYear:
			if (CheckActivityOpen(p1))
			{
				CommonUITask.Instance.EnterMazeMap();
				Pause();
			}
			break;
		case GameFunctionType.GameFunctionType_Mozi:
			if (CheckActivityOpen(p1) && MoziRoadUtils.IsActivityOpen(p1, p2: false))
			{
				MoziRoadUITask.EnterMoziRoad(m_currIntent, Pause, MoziRoadUITask.StartUIType.Default, p1);
			}
			break;
		case GameFunctionType.GameFunctionType_Buddha:
			if (CheckActivityOpen(p1) && BuddhaUIUtil.CanOpen())
			{
				CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
				{
					CommonUITask.Instance.HideFadeOutLoadingFadeIn();
					BuddhaUITask.StartTaskFromActivity(p1, m_currIntent);
					Pause();
				});
			}
			break;
		case GameFunctionType.GameFunctionType_XianJian:
			if (CheckActivityOpen(p1) && CommonUITask.Instance.FirstEnterXianJianCamp())
			{
				Pause();
			}
			break;
		case GameFunctionType.GameFunctionType_ClimbTower:
			if (CheckActivityOpen(p1) && XuanYuanSwordMainUtil.IsXuanYuanSwordOpen())
			{
				CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
				{
					CommonUITask.Instance.HideFadeOutLoadingFadeIn();
					XuanYuanSwordMainUITask.StartUITask(m_currIntent, p2: true);
					Pause();
				});
			}
			break;
		case GameFunctionType.GameFunctionType_QianNv:
			if (CheckActivityOpen(p1) && CommonUITask.Instance.EnterActivityCamp(p1))
			{
				Pause();
			}
			break;
		case GameFunctionType.GameFunctionType_BaoQingTian:
			if (CheckActivityOpen(p1))
			{
				CommonUITask.Instance.EnterBaoQT(m_currIntent);
				Pause();
			}
			break;
		case GameFunctionType.GameFunctionType_BossChallengeExBattle:
			if (!NewBossChallengeUtils.IsNewBossChallengeOpen(p1: true))
			{
				break;
			}
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				if (NewBossChallengeUITask.StartTask(m_currIntent, () =>
				{
					UIUtility.UITaskLoadAllResCompleted(typeof(NewBossChallengeUITask));
				}) != null)
				{
					Pause();
				}
			});
			break;
		case GameFunctionType.GameFunctionType_GreenSnake:
			if (!CheckActivityOpen(p1))
			{
				break;
			}
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				if (GreenSnakeEntryUITask.StartTask(m_currIntent) != null)
				{
					Pause();
				}
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			});
			break;
		case GameFunctionType.GameFunctionType_TianDiZhanJi:
			if (!TianDiZhanJiUtils.IsFuncOpen() || !TianDiZhanJiUtils.IsActivityOpen())
			{
				break;
			}
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				if (TianDiZhanJiUITask.StartTask(m_currIntent, () =>
				{
					UIUtility.UITaskLoadAllResCompleted(typeof(TianDiZhanJiUITask));
				}) != null)
				{
					Pause();
				}
			});
			break;
		case GameFunctionType.GameFunctionType_DunHuang:
			if (!CheckActivityOpen(p1))
			{
				break;
			}
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				if (DunHuangMainUITask.StartUITask(m_currIntent) != null)
				{
					Pause();
				}
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			});
			break;
		case GameFunctionType.GameFunctionType_YunShan:
			if (CheckActivityOpen(p1) && YunShanBigMapUIUtil.IsYunShanOpen(p1: true))
			{
				CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
				{
					YunShanBigMapUIUtil.EnterYunShanActivity(m_currIntent);
					Pause();
					CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				});
			}
			break;
		case GameFunctionType.GameFunctionType_Xiyou:
			if (!XiYouUtils.IsActivityEnd(p1: true))
			{
				XiYouUtils.EnterXiYouEntry(m_currIntent, () =>
				{
					UIUtility.UITaskLoadAllResCompleted(typeof(XiYouEntryUITask));
					Pause();
				});
			}
			break;
		case GameFunctionType.GameFunctionType_RiftReview:
			if (RiftReviewUtils.IsActivityOpen(p1: true))
			{
				CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
				{
					RiftReviewUITask.StartUITask(m_currIntent);
					Pause();
					CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				});
			}
			break;
		case GameFunctionType.GameFunctionType_JiuruCompanion:
			if (JiuRuCompanionUtils.IsOpen(p1: true))
			{
				JiuRuCompanionUITask.StartUITask(m_currIntent);
				Pause();
			}
			break;
		case GameFunctionType.GameFunctionType_GDTribulation:
		{
			int curEntryId = GDTribulationMainUtil.GetCurEntryId();
			if (GDTribulationMainUtil.IsFuncOpen(curEntryId, p2: true))
			{
				GDTribulationMainUtil.StartMainUITaskCheckDialog(m_currIntent, curEntryId);
				Pause();
			}
			break;
		}
		}
	}

	private void OnOtherActivityBtnClicked(GameFunctionType p1)
	{
		if (p1 == GameFunctionType.GameFunctionType_OldRegionBattle && OldRegionUITask.StartUITask(m_currIntent) != null)
		{
			Pause();
		}
	}

	private void OnTabSelected(SecretsTopType p1, bool p2)
	{
		if (p1 == SecretsTopType.SecretsTopType_Past)
		{
			UnchartedUIUtility.SetPastActivityReadRedPoint();
		}
		SetTopType(p1);
		m_listCtrl.UpdateView(p1, p2);
		UpdateRedMark();
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		if (flag)
		{
			m_mainCtrl.PlayShowAnim();
		}
		if (m_selectedTopType == SecretsTopType.SecretsTopType_Unknow)
		{
			SetTopType(SecretsTopType.SecretsTopType_Daily);
		}
		m_mainCtrl.Select(m_selectedTopType, p2: true, flag);
		m_mainCtrl.RefreshTabs(flag);
		UpdateRedMark();
		UpdateMultiDropMark();
		Singleton<FunctionOpenManager>.Instance.AddTaskToOpenManager(m_mainCtrl.gameObject);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		m_tickCounter = 1f;
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_currPipeLineCtx.m_isRuning)
		{
			return;
		}
		m_tickCounter -= Time.unscaledDeltaTime;
		if (m_tickCounter < 0f)
		{
			m_tickCounter = 1f;
			if (m_listCtrl != null)
			{
				m_listCtrl.OnTick();
			}
		}
	}

	private void UpdateRedMark()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.UpdateRedMark();
		}
		if (m_listCtrl != null)
		{
			m_listCtrl.UpdateRedMark();
		}
	}

	private void UpdateMultiDropMark()
	{
		if (m_listCtrl != null)
		{
			m_listCtrl.UpdateMultiDropMark();
		}
	}

	private void SetTopType(SecretsTopType p1)
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam("topType", p1);
		}
		m_selectedTopType = p1;
	}

	private bool CheckActivityOpen(int p1)
	{
		if (UnchartedUIUtility.NeedShowUnchartedItemByActivity(p1))
		{
			return true;
		}
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
		return false;
	}
}
