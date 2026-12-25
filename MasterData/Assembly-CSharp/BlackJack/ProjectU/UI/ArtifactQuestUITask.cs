using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class ArtifactQuestUITask(string p1) : UITask(typeof(ArtifactQuestUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "ArtifactQuestUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/GodWeaponPrefab_ABS/GodWeaponTipUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ArtifactQuestUI",
			m_attachPath = "/",
			m_ctrlName = "ArtifactInnerUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ArtifactQuestUIController")
		}
	};

	private ArtifactQuestUIController m_mainCtrl;

	private int m_charId;

	public List<BagItem> m_showItems = new List<BagItem>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ArtifactQuestUITask StartUITask(UIIntent p1, int p2, Action p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(ArtifactQuestUITask).Name);
		uIIntentReturnable.SetParam("CharId", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3) is ArtifactQuestUITask result))
		{
			Debug.LogError("start ArtifactQuestUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		return m_assets;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as ArtifactQuestUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.SetButtonClickListener("m_backButton", OnCloseCb);
				m_mainCtrl.EventOnItemClick += OnEventOnItemClick;
				m_mainCtrl.EventOnReceiveReward += OnReceiveQuestReward;
			}
			UIUtility.SetLayerProperty(MainLayer, 1);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnItemClick -= OnEventOnItemClick;
			m_mainCtrl.EventOnReceiveReward -= OnReceiveQuestReward;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		m_mainCtrl.UpdateView(m_charId);
	}

	protected override void PostUpdateView()
	{
	}

	private void OnCloseCb(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnEventOnItemClick(LBStaticActorProcessingAchievement p1)
	{
		UIIntent uIIntent = ((m_currIntent is UIIntentReturnable uIIntentReturnable) ? uIIntentReturnable.PrevTaskIntent : null);
		switch (p1._0024ELd().CompleteType)
		{
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DivineWeaponBattlerComplete:
			ShowBattlePanel(p1);
			return;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DivineWeaponDialogComplete:
			DialogUITask.StartDialogUITask(p1._0024ELd().P1, DialogCallType.Normal, (int num) =>
			{
				DialogEnd(p1);
			});
			return;
		}
		WindowJumpIntent windowJumpIntent = new WindowJumpIntent
		{
			m_prevIntent = uIIntent
		};
		windowJumpIntent.PushParam(p1._0024ELd().GoToFunctionP1);
		windowJumpIntent.PushParam(p1._0024ELd().GoToFunctionP2);
		if (WindowJump.JumpTo(p1._0024ELd().GoToFunction, windowJumpIntent, p3: true))
		{
			if (uIIntent != null)
			{
				UIManager.Instance.PauseUITask(uIIntent.TargetTaskName);
			}
			Stop();
		}
	}

	private void OnReceiveQuestReward(LBStaticActorProcessingAchievement p1)
	{
		DestinyCharacterGetAchieveRwdNetTask destinyCharacterGetAchieveRwdNetTask = new DestinyCharacterGetAchieveRwdNetTask(m_charId, p1._0024ELd().ID);
		destinyCharacterGetAchieveRwdNetTask.EventOnStop += (Task task) =>
		{
		};
		destinyCharacterGetAchieveRwdNetTask.Start();
		destinyCharacterGetAchieveRwdNetTask.EventOnGetAchieveRwdAck = OnGetRewardAck;
	}

	private void OnGetRewardAck(int p1, int p2, int p3, List<BagItem> p4)
	{
		if (p1 == 0)
		{
			StartUpdatePipeLine();
			Singleton<EventManager>.Instance._0024bOb(EventID.DivineWeapon_Quest_Complete);
			if (p4 != null && p4.Count != 0)
			{
				m_showItems.Clear();
				m_showItems.AddRange(p4);
				ShowRewardUITask.StartUITask(m_showItems);
			}
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(p1);
		}
	}

	private void InitIntent(UIIntentCustom p1)
	{
		if (p1 != null)
		{
			m_charId = p1.GetStructParam<int>("CharId");
		}
	}

	private void StartDivineWeaponAchievementNetTask(LBStaticActorProcessingAchievement p1)
	{
		ConfigDataCharacterAchievementInfo conf = p1._0024ELd();
		DivineWeaponAchievementNetTask divineWeaponAchievementNetTask = new DivineWeaponAchievementNetTask(m_charId, p1._0024ELd().ID);
		divineWeaponAchievementNetTask.EventOnStop += (Task task) =>
		{
			if (task is DivineWeaponAchievementNetTask { IsNetworkError: false } divineWeaponAchievementNetTask2)
			{
				if (divineWeaponAchievementNetTask2.Result == 0)
				{
					if (conf.CompleteType == CharacterAchievementCompleteType.CharacterAchievementCompleteType_DivineWeaponBattlerComplete)
					{
						StartBattle(conf.P1);
					}
					else
					{
						StartUpdatePipeLine();
					}
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(divineWeaponAchievementNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("DivineWeaponEnhanceNetTask is null or error !");
			}
		};
		divineWeaponAchievementNetTask.Start();
	}

	private void DialogEnd(LBStaticActorProcessingAchievement p1)
	{
		StartDivineWeaponAchievementNetTask(p1);
	}

	private void ShowBattlePanel(LBStaticActorProcessingAchievement p1)
	{
		ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = p1._0024ELd();
		ConfigDataDivineWeaponBattleInfo configDataDivineWeaponBattleInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponBattleInfo(configDataCharacterAchievementInfo.P1);
		LevelEnterUITask.StartTask(new EnterLevelInfo
		{
			m_levelName = ConfigDataUtils._0024Shb(configDataDivineWeaponBattleInfo.NameStrKey),
			m_levelDesc = ConfigDataUtils._0024Shb(configDataDivineWeaponBattleInfo.DescStrKey),
			m_minMap = configDataDivineWeaponBattleInfo.MinMap,
			m_energyCost = configDataDivineWeaponBattleInfo.EnergySuccess,
			m_dropId = 0,
			m_battleSceneId = configDataDivineWeaponBattleInfo.BattleSceneId,
			m_levelId = configDataDivineWeaponBattleInfo.ID,
			m_param1 = p1
		}, EnterAction);
	}

	private void EnterAction(EnterLevelInfo p1)
	{
		LBStaticActorProcessingAchievement p2 = p1.m_param1 as LBStaticActorProcessingAchievement;
		StartDivineWeaponAchievementNetTask(p2);
	}

	private void StartBattle(int p1)
	{
		ConfigDataDivineWeaponBattleInfo configDataDivineWeaponBattleInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponBattleInfo(p1);
		Singleton<BattleManager>.Instance.StartBattle(configDataDivineWeaponBattleInfo.BattleSceneId);
	}
}
