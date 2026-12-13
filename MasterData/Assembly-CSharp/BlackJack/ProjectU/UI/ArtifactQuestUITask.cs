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

public sealed class ArtifactQuestUITask(string _1) : UITask(typeof(ArtifactQuestUITask).Name)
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

	public static ArtifactQuestUITask StartUITask(UIIntent _1, int _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(ArtifactQuestUITask).Name);
		uIIntentReturnable.SetParam("CharId", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is ArtifactQuestUITask result))
		{
			Debug.LogError("start ArtifactQuestUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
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

	private void OnCloseCb(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void OnEventOnItemClick(LBStaticActorProcessingAchievement _1)
	{
		UIIntent uIIntent = ((m_currIntent is UIIntentReturnable uIIntentReturnable) ? uIIntentReturnable.PrevTaskIntent : null);
		switch (_1._0024CKd().CompleteType)
		{
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DivineWeaponBattlerComplete:
			ShowBattlePanel(_1);
			return;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DivineWeaponDialogComplete:
			DialogUITask.StartDialogUITask(_1._0024CKd().P1, DialogCallType.Normal, delegate
			{
				DialogEnd(_1);
			});
			return;
		}
		WindowJumpIntent windowJumpIntent = new WindowJumpIntent
		{
			m_prevIntent = uIIntent
		};
		windowJumpIntent.PushParam(_1._0024CKd().GoToFunctionP1);
		windowJumpIntent.PushParam(_1._0024CKd().GoToFunctionP2);
		if (WindowJump.JumpTo(_1._0024CKd().GoToFunction, windowJumpIntent, true))
		{
			if (uIIntent != null)
			{
				UIManager.Instance.PauseUITask(uIIntent.TargetTaskName);
			}
			Stop();
		}
	}

	private void OnReceiveQuestReward(LBStaticActorProcessingAchievement _1)
	{
		DestinyCharacterGetAchieveRwdNetTask destinyCharacterGetAchieveRwdNetTask = new DestinyCharacterGetAchieveRwdNetTask(m_charId, _1._0024CKd().ID);
		destinyCharacterGetAchieveRwdNetTask.EventOnStop += delegate
		{
		};
		destinyCharacterGetAchieveRwdNetTask.Start();
		destinyCharacterGetAchieveRwdNetTask.EventOnGetAchieveRwdAck = OnGetRewardAck;
	}

	private void OnGetRewardAck(int _1, int _1, int _1, List<BagItem> _1)
	{
		if (_1 == 0)
		{
			StartUpdatePipeLine();
			Singleton<EventManager>.Instance._0024vNb(EventID.DivineWeapon_Quest_Complete);
			if (_1 != null && _1.Count != 0)
			{
				m_showItems.Clear();
				m_showItems.AddRange(_1);
				ShowRewardUITask.StartUITask(m_showItems);
			}
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(_1);
		}
	}

	private void InitIntent(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_charId = _1.GetStructParam<int>("CharId");
		}
	}

	private void StartDivineWeaponAchievementNetTask(LBStaticActorProcessingAchievement _1)
	{
		ConfigDataCharacterAchievementInfo conf = _1._0024CKd();
		DivineWeaponAchievementNetTask divineWeaponAchievementNetTask = new DivineWeaponAchievementNetTask(m_charId, _1._0024CKd().ID);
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

	private void DialogEnd(LBStaticActorProcessingAchievement _1)
	{
		StartDivineWeaponAchievementNetTask(_1);
	}

	private void ShowBattlePanel(LBStaticActorProcessingAchievement _1)
	{
		ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = _1._0024CKd();
		ConfigDataDivineWeaponBattleInfo configDataDivineWeaponBattleInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponBattleInfo(configDataCharacterAchievementInfo.P1);
		LevelEnterUITask.StartTask(new EnterLevelInfo
		{
			m_levelName = ConfigDataUtils._0024MGb(configDataDivineWeaponBattleInfo.NameStrKey),
			m_levelDesc = ConfigDataUtils._0024MGb(configDataDivineWeaponBattleInfo.DescStrKey),
			m_minMap = configDataDivineWeaponBattleInfo.MinMap,
			m_energyCost = configDataDivineWeaponBattleInfo.EnergySuccess,
			m_dropId = 0,
			m_battleSceneId = configDataDivineWeaponBattleInfo.BattleSceneId,
			m_levelId = configDataDivineWeaponBattleInfo.ID,
			m_param1 = _1
		}, EnterAction);
	}

	private void EnterAction(EnterLevelInfo _1)
	{
		LBStaticActorProcessingAchievement lBStaticActorProcessingAchievement = _1.m_param1 as LBStaticActorProcessingAchievement;
		StartDivineWeaponAchievementNetTask(lBStaticActorProcessingAchievement);
	}

	private void StartBattle(int _1)
	{
		ConfigDataDivineWeaponBattleInfo configDataDivineWeaponBattleInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponBattleInfo(_1);
		Singleton<BattleManager>.Instance.StartBattle(configDataDivineWeaponBattleInfo.BattleSceneId);
	}
}
