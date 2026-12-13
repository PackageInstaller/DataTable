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

	public static UnchartedUITask StartTask(UIIntent _1, SecretsTopType _1 = SecretsTopType.SecretsTopType_Unknow, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(UnchartedUITask).Name);
		uIIntentReturnable.SetParam("topType", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is UnchartedUITask result))
		{
			Debug.LogError("start UnchartedRootUITask error! ");
			return null;
		}
		return result;
	}

	public UnchartedUITask(string _1)
		: base(_1)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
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
		AnalyzeIntent(_1 as UIIntentCustom);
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

	private void AnalyzeIntent(UIIntentCustom _1)
	{
		m_selectedTopType = _1.GetStructParam<SecretsTopType>("topType");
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
		GameStaticVar.gamePlayer._0024nkd(OnRemoveOperationalActivity);
		Singleton<EventManager>.Instance._0024nNb<int>(EventID.UnchartedSweepComplete, OnUnchartedSweepComplete);
	}

	private void UnregisterListener()
	{
		GameStaticVar.playerContext.EventOnDailyRefreshNtf -= OnDailyRefreshNtf;
		GameStaticVar.playerContext.EventOnAddNewOperationalActivityNtf -= OnAddNewOperationalActivity;
		GameStaticVar.playerContext.EventOnOperationalActivityUpdateNtf -= OnUpdateOperationalActivity;
		GameStaticVar.gamePlayer._0024Nkd(OnRemoveOperationalActivity);
		Singleton<EventManager>.Instance._0024PNb<int>(EventID.UnchartedSweepComplete, OnUnchartedSweepComplete);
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

	private void OnUnchartedSweepComplete(int _1)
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

	private void OnAddNewOperationalActivity(ILBOperationalActivityBase _1)
	{
		if (_1 != null && _1._0024ECe() != null && _1._0024eCe() == OperationalActivityType.OperationalActivityType_MultiDrop)
		{
			Debug.Log($"UnchartedUITask.OnAddNewOperationalActivity, id: {_1._0024dCe()}, type: MultiDrop");
			UpdateMultiDropMark();
		}
	}

	private void OnUpdateOperationalActivity(ILBOperationalActivityBase _1)
	{
		if (_1 != null && _1._0024ECe() != null && _1._0024eCe() == OperationalActivityType.OperationalActivityType_MultiDrop)
		{
			Debug.Log($"UnchartedUITask.OnUpdateOperationalActivity, id: {_1._0024dCe()}, type: MultiDrop");
			UpdateMultiDropMark();
		}
	}

	private void OnRemoveOperationalActivity(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() == OperationalActivityType.OperationalActivityType_MultiDrop)
		{
			Debug.Log($"UnchartedUITask.OnRemoveOperationalActivity, id: {_1._0024dCe()}, type: MultiDrop");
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

	private void OnEntrustSelectItemClicked(EntrustInfo _1)
	{
		if (_1.needShowDialog)
		{
			DialogUITask.StartDialogUITask(_1.dialogId, DialogCallType.Normal, delegate
			{
				EntrustReadyUITask.StartTask(_1);
			});
		}
		else
		{
			EntrustReadyUITask.StartTask(_1);
		}
	}

	private void OnEntrustBtnClicked()
	{
		m_entrustSelectCtrl.SetActiveSafely(_1: true);
		m_entrustSelectCtrl.UpdateView();
	}

	private bool OnCheckTopActive(SecretsTopType _1)
	{
		if (_1 == SecretsTopType.SecretsTopType_Past && !GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_PreviousActivity, out var _))
		{
			return false;
		}
		return m_listCtrl.CheckActive(_1);
	}

	private bool OnCheckTopRedMark(SecretsTopType _1)
	{
		if (m_listCtrl != null)
		{
			return m_listCtrl.CheckRedMark(_1);
		}
		return false;
	}

	private void OnQuickCb(UIControllerBase _1)
	{
		QuickEnterUITask.SetBelongUITask(this);
	}

	private void OnPastActivityCurrencyItemClick(int _1, ItemType _1)
	{
		ItemGetApproachUITask.StartUITask(_1, _1, m_currIntent);
	}

	private void OnReturnBtnClicked()
	{
		CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		Pause();
		ReturnPrevUITask();
		CommonUtility.FireWorldMapEnterEnd(m_currIntent);
	}

	private void OnSecretsBtnClicked(SecretsCopyType _1, List<int> _1)
	{
		switch (_1)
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
			GDTribulationMainUtil.StartMainUITaskCheckDialog(m_currIntent, _1.GetValueSafely(0, 0));
			Pause();
			break;
		case SecretsCopyType.SecretsCopyType_SixXuanXu:
			SixXuanXuPeriodListUITask.StartUITask(m_currIntent);
			Pause();
			break;
		}
	}

	private void OnPastActivityUnlock(int _1)
	{
		Debug.Log("UnchartedUITask.OnPastActivityUnlock");
		if (!OperateActivityUIUtil.IsPastActivity(_1) || OperateActivityUIUtil.IsPastActivityUnlocked(_1))
		{
			return;
		}
		MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_UnChartedPastActivityConfirmTip), () =>
		{
			UnchartedResidentActivityOpenNetTask unchartedResidentActivityOpenNetTask = new UnchartedResidentActivityOpenNetTask(_1);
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
		}, null, MessageBoxType.Normal, _1: true);
	}

	private void OnActivityBtnClicked(int _1)
	{
		switch (UnchartedUIUtility.AdaptGameFunctionType(ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(_1).ActivityType))
		{
		case GameFunctionType.GameFunctionType_UnrealSea:
			if (!CheckActivityOpen(_1))
			{
				break;
			}
			{
				foreach (KeyValuePair<int, ConfigDataUnrealSeaSetting> item in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaSetting())
				{
					if (item.Value.ActivityID != _1)
					{
						continue;
					}
					bool flag = true;
					switch (item.Value.UI)
					{
					case UnrealSeaUI.UnrealSeaUI_Default:
						UnRealSeaManualUITask.StartUITask(_1, 0, m_currIntent);
						break;
					case UnrealSeaUI.UnrealSeaUI_Simple:
						UnRealSeaManualUITask_V2.StartUITask(_1, m_currIntent);
						break;
					case UnrealSeaUI.UnrealSeaUI_ActivityCamp:
						flag = CommonUITask.Instance.EnterActivityCamp(_1);
						break;
					case UnrealSeaUI.UnrealSeaUI_ZhongQiu:
						MidAutumnActivityUtils.EnterMidAutomn(MidAutumnActivityVersion.OB33, _1, m_currIntent);
						break;
					case UnrealSeaUI.UnrealSeaUI_OB39:
						GaoHuangJunMainUITask.StartUITask(m_currIntent, _1);
						break;
					case UnrealSeaUI.UnrealSeaUI_FengShenStore:
						flag = false;
						FengShenYanYiPlotMainUITask.StartUITask(m_currIntent, 0, _1: false, _1: false, null, (bool flag2) =>
						{
							if (flag2)
							{
								Pause();
							}
						});
						break;
					default:
						CommonUITask.Instance.EnterMLScene(_1, m_currIntent);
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
			if (CheckActivityOpen(_1))
			{
				CommonUITask.Instance.EnterMazeMap();
				Pause();
			}
			break;
		case GameFunctionType.GameFunctionType_Mozi:
			if (CheckActivityOpen(_1) && MoziRoadUtils.IsActivityOpen(_1, _1: false))
			{
				MoziRoadUITask.EnterMoziRoad(m_currIntent, Pause, MoziRoadUITask.StartUIType.Default, _1);
			}
			break;
		case GameFunctionType.GameFunctionType_Buddha:
			if (CheckActivityOpen(_1) && BuddhaUIUtil.CanOpen())
			{
				CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
				{
					CommonUITask.Instance.HideFadeOutLoadingFadeIn();
					BuddhaUITask.StartTaskFromActivity(_1, m_currIntent);
					Pause();
				});
			}
			break;
		case GameFunctionType.GameFunctionType_XianJian:
			if (CheckActivityOpen(_1) && CommonUITask.Instance.FirstEnterXianJianCamp())
			{
				Pause();
			}
			break;
		case GameFunctionType.GameFunctionType_ClimbTower:
			if (CheckActivityOpen(_1) && XuanYuanSwordMainUtil.IsXuanYuanSwordOpen())
			{
				CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
				{
					CommonUITask.Instance.HideFadeOutLoadingFadeIn();
					XuanYuanSwordMainUITask.StartUITask(m_currIntent, _1: true);
					Pause();
				});
			}
			break;
		case GameFunctionType.GameFunctionType_QianNv:
			if (CheckActivityOpen(_1) && CommonUITask.Instance.EnterActivityCamp(_1))
			{
				Pause();
			}
			break;
		case GameFunctionType.GameFunctionType_BaoQingTian:
			if (CheckActivityOpen(_1))
			{
				CommonUITask.Instance.EnterBaoQT(m_currIntent);
				Pause();
			}
			break;
		case GameFunctionType.GameFunctionType_BossChallengeExBattle:
			if (!NewBossChallengeUtils.IsNewBossChallengeOpen(_1: true))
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
			if (!CheckActivityOpen(_1))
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
			if (!CheckActivityOpen(_1))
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
			if (CheckActivityOpen(_1) && YunShanBigMapUIUtil.IsYunShanOpen(_1: true))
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
			if (!XiYouUtils.IsActivityEnd(_1: true))
			{
				XiYouUtils.EnterXiYouEntry(m_currIntent, () =>
				{
					UIUtility.UITaskLoadAllResCompleted(typeof(XiYouEntryUITask));
					Pause();
				});
			}
			break;
		case GameFunctionType.GameFunctionType_RiftReview:
			if (RiftReviewUtils.IsActivityOpen(_1: true))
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
			if (JiuRuCompanionUtils.IsOpen(_1: true))
			{
				JiuRuCompanionUITask.StartUITask(m_currIntent);
				Pause();
			}
			break;
		case GameFunctionType.GameFunctionType_GDTribulation:
		{
			int curEntryId = GDTribulationMainUtil.GetCurEntryId();
			if (GDTribulationMainUtil.IsFuncOpen(curEntryId, _1: true))
			{
				GDTribulationMainUtil.StartMainUITaskCheckDialog(m_currIntent, curEntryId);
				Pause();
			}
			break;
		}
		}
	}

	private void OnOtherActivityBtnClicked(GameFunctionType _1)
	{
		if (_1 == GameFunctionType.GameFunctionType_OldRegionBattle && OldRegionUITask.StartUITask(m_currIntent) != null)
		{
			Pause();
		}
	}

	private void OnTabSelected(SecretsTopType _1, bool _1)
	{
		if (_1 == SecretsTopType.SecretsTopType_Past)
		{
			UnchartedUIUtility.SetPastActivityReadRedPoint();
		}
		SetTopType(_1);
		m_listCtrl.UpdateView(_1, _1);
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
		m_mainCtrl.Select(m_selectedTopType, _1: true, flag);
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

	private void SetTopType(SecretsTopType _1)
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam("topType", _1);
		}
		m_selectedTopType = _1;
	}

	private bool CheckActivityOpen(int _1)
	{
		if (UnchartedUIUtility.NeedShowUnchartedItemByActivity(_1))
		{
			return true;
		}
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
		return false;
	}
}
