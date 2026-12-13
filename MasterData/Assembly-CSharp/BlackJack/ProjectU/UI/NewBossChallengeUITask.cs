using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlackJack.ProjectU.UI;

public class NewBossChallengeUITask(string _1) : UITask(typeof(NewBossChallengeUITask).Name)
{
	private int m_entryId;

	private BossChallengeExEntryInfo m_exEntryInfo;

	public ConfigDataBossChallengeExEntryInfo m_mfg;

	private int m_levelId;

	private NewBossChallengeUIController.ChallengeUIType m_uiType;

	private NewBossChallengeUIController m_mainCtrl;

	private UnitySceneLayer m_unitySceneLayer;

	private NewBossChallengeSceneController m_sceneCtrl;

	private PlayerCurrencyUIController m_playerCurrency;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "NewBossChallengeUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BossChallengePrefab_ABS/BossChallengeMainUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_isUILayer = false,
			m_layerName = "NewBossChallengeSceneLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/BosstiaozhanSeries/Maps/Bosszhan01_ABS/Bosszhan01.unity"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "NewBossChallengeUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.NewBossChallengeUIController"),
			m_ctrlName = "NewBossChallengeUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static NewBossChallengeUITask StartTask(UIIntent _1, Action _1 = null, int _1 = 0)
	{
		int num = GameStaticVar.gamePlayer._0024wTd();
		if (num == 0)
		{
			Debug.LogError("in NewBossChallengeUITask, get error !");
			return null;
		}
		Debug.LogWarning("in NewBossChallengeUITask,entryId is " + num);
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(NewBossChallengeUITask).Name);
		uIIntentReturnable.SetParam("LevelId", _1);
		if (UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is NewBossChallengeUITask result)
		{
			return result;
		}
		return null;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		WorldMapUtil.HideScene();
		HandleUIAudioChange();
		return base.OnStart(_1, _1);
	}

	protected override void OnPause()
	{
		ActiveLayer(_1: false);
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		ActiveLayer(_1: true);
		WorldMapUtil.HideScene();
		HandleUIAudioChange();
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	private void HandleUIAudioChange()
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_MoZhiDao");
	}

	private void ActiveLayer(bool _1)
	{
		foreach (GameObject unitySceneRootObj in m_unitySceneLayer.UnitySceneRootObjs)
		{
			unitySceneRootObj.SetActiveSafely(_1);
		}
		UnitySceneLayer unitySceneLayer = m_layerArray[1] as UnitySceneLayer;
		if (_1 && unitySceneLayer != null)
		{
			UnityEngine.SceneManagement.SceneManager.SetActiveScene(unitySceneLayer.Scene);
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void StartLoadStaticRes()
	{
		_ = m_exEntryInfo;
		base.StartLoadStaticRes();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as NewBossChallengeUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnBackCb);
			m_mainCtrl.SetButtonClickListener("m_fightButton", OnFightCb);
			m_mainCtrl.SetButtonClickListener("m_achievementButton", OnRewardCb);
			m_mainCtrl.SetButtonClickListener("m_ruleButton", OnRuleCb);
			m_mainCtrl.SetButtonClickListener("m_mainButton", OnQuickCb);
			m_mainCtrl.SetButtonClickListener("m_storeButton", OnStoreCb);
			m_mainCtrl.SetButtonClickListener("m_normalButton", OnNormalCb);
			m_mainCtrl.SetButtonClickListener("m_challengeBtn", OnChallengeCb);
			m_mainCtrl.SetButtonClickListener("m_sweepButton", OnSweepCb);
			m_mainCtrl.SetButtonClickListener("m_equipButton", OnEquipCb);
			m_mainCtrl.SetButtonClickListener("m_teamEditButton", OnTeamEditCb);
			m_mainCtrl.EventOnReset += MainCtrlOnEventOnReset;
			m_mainCtrl.EventOnSelect += MainCtrlOnEventOnSelect;
		}
		if (m_layerArray.Length > 1)
		{
			m_unitySceneLayer = m_layerArray[1] as UnitySceneLayer;
			m_sceneCtrl = GameObjectUtility.AddControllerToGameObject<NewBossChallengeSceneController>(m_unitySceneLayer.gameObject);
			m_sceneCtrl.Init(m_unitySceneLayer);
		}
		ActiveLayer(_1: true);
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnReset -= MainCtrlOnEventOnReset;
			m_mainCtrl.EventOnSelect -= MainCtrlOnEventOnSelect;
		}
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.ClearSceneActor();
		}
		base.ClearAllContextAndRes();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_entryId = GameStaticVar.gamePlayer._0024wTd();
		m_exEntryInfo = GameStaticVar.gamePlayer._0024gkD(m_entryId);
		m_mfg = ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(m_entryId);
	}

	protected override void UpdateView()
	{
		int num;
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			num = (m_currPipeLineCtx.m_isTaskResume ? 1 : 0);
			if (num == 0)
			{
				goto IL_0050;
			}
		}
		else
		{
			num = 1;
		}
		if (m_mfg.EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			EquipSeparatorWrapper.SendEnterEquipSeparator(m_mfg.EquipSeparatorType);
		}
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		goto IL_0050;
		IL_0050:
		m_mainCtrl.UpdateView(m_exEntryInfo, m_levelId, m_uiType);
		if ((bool)m_mainCtrl.m_curBossItemCtrl && m_mainCtrl.m_curBossItemCtrl.BossChallengeExConf != null)
		{
			m_sceneCtrl.UpdateInfo(m_mainCtrl.m_curBossItemCtrl.BossChallengeExConf);
		}
		NewBossChallengeUtils.EnterEntry();
		if (num != 0)
		{
			m_uiType = m_mainCtrl.UIType;
		}
	}

	private void OnBackCb(UIControllerBase _1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			Stop();
			ReturnPrevUITask();
			WorldMapUtil.ShowScene();
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		});
	}

	private void OnFightCb(UIControllerBase _1)
	{
		if (m_mainCtrl.m_curBossItemCtrl == null)
		{
			Debug.LogError("in OnFightCb, get curBossItemCtrl error !");
			return;
		}
		ConfigDataBossChallengeExLevelInfo bossChallengeExConf = m_mainCtrl.m_curBossItemCtrl.BossChallengeExConf;
		StartEnterBattleNetTask(bossChallengeExConf);
	}

	private void OnRewardCb(UIControllerBase _1)
	{
		NewBossChallengeRewardUITask.StartTask(m_currIntent);
	}

	private void OnRuleCb(UIControllerBase _1)
	{
		NewBossChallengeRankUITask.StartUITask(m_currIntent, (bool flag) =>
		{
			ResetIntent(0);
			if (flag)
			{
				Pause();
			}
		});
	}

	private void ResetIntent(int _1)
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam("LevelId", _1);
		}
	}

	private void OnQuickCb(UIControllerBase _1)
	{
		QuickEnterUITask.SetBelongUITask(this, _1: true, () =>
		{
			WorldMapUtil.ShowScene();
		});
	}

	private void MainCtrlOnEventOnSelect(NewBossChallengeItemUIController _1)
	{
		m_levelId = ((_1 != null && _1.BossChallengeLevelInfo != null) ? _1.BossChallengeLevelInfo.Id : 0);
		ResetIntent(m_levelId);
		if ((bool)m_mainCtrl.m_curBossItemCtrl && m_mainCtrl.m_curBossItemCtrl.BossChallengeExConf != null)
		{
			m_sceneCtrl.UpdateInfo(m_mainCtrl.m_curBossItemCtrl.BossChallengeExConf);
		}
	}

	private void MainCtrlOnEventOnReset(NewBossChallengeItemUIController _1)
	{
		MessageBox.Show(StringTableId.StringTableId_NewBossChallengeTip1, () =>
		{
			StartResetNetTask(_1.BossChallengeExConf);
		}, null);
	}

	private void OnNormalCb(UIControllerBase _1)
	{
		if (m_mainCtrl.UIType != NewBossChallengeUIController.ChallengeUIType.Normal)
		{
			ChangePanel(NewBossChallengeUIController.ChallengeUIType.Normal);
		}
	}

	private void OnChallengeCb(UIControllerBase _1)
	{
		if (m_mainCtrl.UIType != NewBossChallengeUIController.ChallengeUIType.Challenge)
		{
			if (!m_mainCtrl.ChallengeUnlock)
			{
				TipWindowUITask.ShowTipWindow(string.Format(m_mfg.ChallengeUnlockDesc, m_mfg.Name));
			}
			else
			{
				ChangePanel(NewBossChallengeUIController.ChallengeUIType.Challenge);
			}
		}
	}

	private void OnStoreCb(UIControllerBase _1)
	{
		if (m_mfg.StoreID == 0)
		{
			Debug.LogError("In OnStoreCb,store id is zero .");
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			ActivityStoreExchangeUITask.StartTask(m_mfg.StoreID, m_currIntent, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(ActivityStoreExchangeUITask));
			});
			Pause();
		});
	}

	private void OnSweepCb(UIControllerBase _1)
	{
		NewBossChallengeSweepUITask.StartSweepUITask(m_exEntryInfo, m_currIntent);
	}

	private void OnEquipCb(UIControllerBase _1)
	{
		if (m_mfg.EquipSeparatorType == EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			return;
		}
		EquipSeparatorMainUITask.StartUITask(m_mfg.EquipSeparatorType, m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnTeamEditCb(UIControllerBase _1)
	{
		if (NewBossChallengeUtils.IsNewBossChallengeOpen(_1: true))
		{
			NewBossChallengeTeamEditUITask.StartTask(m_currIntent, m_levelId);
		}
	}

	private void ChangePanel(NewBossChallengeUIController.ChallengeUIType _1)
	{
		m_uiType = _1;
		m_mainCtrl.m_curBossItemCtrl = null;
		StartUpdatePipeLine();
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_levelId = uIIntentCustom.GetStructParam<int>("LevelId");
		}
	}

	private void StartEnterBattleNetTask(ConfigDataBossChallengeExLevelInfo _1)
	{
		int _2 = 0;
		if (!m_playerContext.GamePlayer._0024dkD(_1.ID, out _2))
		{
			WorldMapUtil.HanleEnterLevelError(_2);
			return;
		}
		NewBossChallengeStartNetTask newBossChallengeStartNetTask = new NewBossChallengeStartNetTask(_1.ID);
		newBossChallengeStartNetTask.EventOnStop += (Task task) =>
		{
			if (task is NewBossChallengeStartNetTask newBossChallengeStartNetTask2)
			{
				if (newBossChallengeStartNetTask2.Result != 0)
				{
					WorldMapUtil.HanleEnterLevelError(newBossChallengeStartNetTask2.Result);
				}
				else
				{
					Singleton<BattleManager>.Instance.StartBattle(_1.BattleSceneID, false, true);
				}
			}
		};
		newBossChallengeStartNetTask.Start();
	}

	private void StartResetNetTask(ConfigDataBossChallengeExLevelInfo _1)
	{
		NewBossChallengeResetNetTask newBossChallengeResetNetTask = new NewBossChallengeResetNetTask(_1.ID);
		newBossChallengeResetNetTask.EventOnStop += (Task task) =>
		{
			if (task is NewBossChallengeResetNetTask newBossChallengeResetNetTask2)
			{
				if (newBossChallengeResetNetTask2.Result != 0)
				{
					WorldMapUtil.HanleEnterLevelError(newBossChallengeResetNetTask2.Result);
				}
				else
				{
					m_levelId = 0;
					StartUpdatePipeLine();
				}
			}
		};
		newBossChallengeResetNetTask.Start();
	}
}
