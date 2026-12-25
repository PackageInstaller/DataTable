using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using IngameDebugConsole;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class BotGameChallengeLevelUITask(string p1) : UITask(typeof(BotGameChallengeLevelUITask).Name)
{
	private Action<BotGameCompeteInfo> ActionOnUpdateCompeteInfo;

	private BotGameCompeteInfo m_competeInfo;

	private float m_timeTicker;

	private const int m_formationMaxCount = 8;

	public Dictionary<int, int> m_formationPosDic = new Dictionary<int, int>();

	private BotGameChallengeLevelUIController m_challengeLevelCtrl;

	private BotGameFormationSceneController m_sceneCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "BotGameChallengeLevelUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiaZhuPrefab_ABS/XiaZhuChallengeLevelsUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "BotGameChallengeFormationSceneLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/LandScape01Series/Maps/Camp_LandScape_ABS/XiaZhu03.unity",
			m_isUILayer = false
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BotGameChallengeLevelUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BotGameChallengeLevelUIController"),
			m_ctrlName = "BotGameChallengeLevelUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	[ConsoleMethod("botgamechallentge", "下注玩法挑战关卡", new string[] { })]
	public static BotGameChallengeLevelUITask StartUITask(UIIntent p1 = null, Action p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, "BotGameChallengeLevelUITask");
		return UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2) as BotGameChallengeLevelUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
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
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return;
		}
		new BotGameGetCompeteUserNetTask().Send((BotGameGetCompeteUserNetTask p1) =>
		{
			if (p1.Result == 0)
			{
				m_competeInfo = p1.CompeteUserInfo;
				ActionOnUpdateCompeteInfo?.Invoke(m_competeInfo);
			}
		});
		m_formationPosDic.Clear();
		BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024WlD();
		for (int num = 0; num < 8; num++)
		{
			m_formationPosDic.set_Item(num, (botGameGSEntryInfo.DisplayInfo.FormationPosInfos.Count > num) ? botGameGSEntryInfo.DisplayInfo.FormationPosInfos.get_Item(num).CharId : 0);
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

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		BotGameUtility.HideScene();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_challengeLevelCtrl = m_uiCtrlArray[0] as BotGameChallengeLevelUIController;
		if (m_challengeLevelCtrl != null)
		{
			m_challengeLevelCtrl.ActionOnCloseUI = OnCloseBtnClick;
			m_challengeLevelCtrl.ActionOnEnterBattle = OnEnterBattleBtnClick;
			m_challengeLevelCtrl.ActionOnPeiZhuangBtnClick = OnPeiZhuangBtnClick;
			m_challengeLevelCtrl.ActionOnRankItemClick = OnRankItemClick;
		}
		UnitySceneLayer unitySceneLayer = m_layerArray[1] as UnitySceneLayer;
		if (unitySceneLayer == null)
		{
			return;
		}
		GameObject gameObject = unitySceneLayer.UnitySceneRootObjs.Find((GameObject p1) => p1.name == "CampConfig");
		if (!(gameObject == null))
		{
			m_sceneCtrl = GameObjectUtility.AddControllerToGameObject<BotGameFormationSceneController>(gameObject);
			if (m_sceneCtrl != null)
			{
				m_sceneCtrl.InitPanel(unitySceneLayer.UnitySceneRootObjs);
			}
		}
	}

	protected override void UpdateView()
	{
		m_sceneCtrl.UpdateCharacters(m_formationPosDic);
		m_challengeLevelCtrl.ShowUI(m_competeInfo, m_formationPosDic.Values.ToList());
		if (m_competeInfo == null)
		{
			ActionOnUpdateCompeteInfo = (BotGameCompeteInfo p1) =>
			{
				m_challengeLevelCtrl.FillInfo(p1, m_formationPosDic.Values.ToList());
			};
		}
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnCloseBtnClick()
	{
		m_challengeLevelCtrl.CloseUI(() =>
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				BotGameUtility.ShowScene();
				ReturnPrevUITask(() =>
				{
					CommonUITask.Instance.HideFadeOutLoadingFadeIn();
					Stop();
				});
			});
		});
	}

	private void OnEnterBattleBtnClick()
	{
		new BotGameBattleStartNetTask().Send((BotGameBattleStartNetTask p1) =>
		{
			if (p1.Result == 0)
			{
				int p2 = GameStaticVar.gamePlayer._0024TlD();
				ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(p2);
				Singleton<BattleManager>.Instance.StartBattle(configDataBotGameEntryInfo.BattleSceneId);
				BattleStaticVar.PreIntent = CurrentIntent;
			}
		});
	}

	private void OnPeiZhuangBtnClick()
	{
		EquipSeparatorData equipSeparatorData = new EquipSeparatorData(BotGameUtility.GetCurEquipSeparatorType());
		equipSeparatorData.OnlyShowCharIds = m_formationPosDic.Values.ToList();
		EquipSeparatorMainUITask.StartUITask(CurrentIntent, equipSeparatorData, (bool p1) =>
		{
			if (p1)
			{
				Pause();
			}
		});
	}

	private void OnRankItemClick(UserSummary p1)
	{
		BotGameRecordFormationUITask.StartUITask(CurrentIntent, p1, (bool flag) =>
		{
			if (flag)
			{
				Stop();
			}
		});
	}

	protected override void OnTick()
	{
		base.OnTick();
		m_timeTicker -= Time.unscaledDeltaTime;
		BotGameChallengeLevelUIController challengeLevelCtrl = m_challengeLevelCtrl;
		if ((object)challengeLevelCtrl != null && challengeLevelCtrl.gameObject.activeSelf && m_timeTicker < 0.0001f)
		{
			m_challengeLevelCtrl.UpdateTime();
			m_timeTicker = 1f;
		}
	}
}
