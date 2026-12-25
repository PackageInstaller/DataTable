using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class FlopGameEntryUITask(string p1) : UITask(typeof(FlopGameEntryUITask).Name)
{
	private enum PipeLineStateMaskType
	{
		TabItemChange
	}

	private bool m_canGameStart;

	private FlopGameEntryUIController m_mainCtrl;

	private int m_curSelConfId;

	private const string m_bgResPath1 = "Assets/GameProject/RuntimeAssets/Spine/UIspine/ui_Wlzm/ui_Wlzm1_Graphic_Prefab.prefab";

	private const string m_bgResPath2 = "Assets/GameProject/RuntimeAssets/Spine/UIspine/ui_Wlzm/ui_Wlzm2_Graphic_Prefab.prefab";

	private const string m_bgResPath3 = "Assets/GameProject/RuntimeAssets/Spine/UIspine/ui_Wlzm1/ui_Wlzm1_Graphic_Prefab.prefab";

	private const string m_bgResPath4 = "Assets/GameProject/RuntimeAssets/Spine/UIspine/ui_Wlzm1/ui_Wlzm2_Graphic_Prefab.prefab";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FlopGameEntryUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DoorWithoutTearPrefab_ABS/DoorWithoutTearsMainUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FlopGameEntryUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FlopGameEntryUIController"),
			m_ctrlName = "FlopGameEntryUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FlopGameEntryUITask StartUITask(UIIntent p1, Action p2 = null, int p3 = 0)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(FlopGameEntryUITask).Name);
		uIIntentReturnable.SetParam("ConfId", p3);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p2) as FlopGameEntryUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio();
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as FlopGameEntryUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_battleButton", OnEnterGame);
			m_mainCtrl.SetButtonClickListener("m_challengeRewardButton", OnAchCb);
			m_mainCtrl.SetButtonClickListener("m_baojianButton", OnBaoKuCb);
			m_mainCtrl.SetButtonClickListener("m_tuJianButton", OnTuJianCb);
			m_mainCtrl.SetButtonClickListener("m_qianJiXiaButton", OnTianFuShuBtnCliked);
			m_mainCtrl.SetButtonClickListener("m_shopButton", OnStoreCb);
			m_mainCtrl.SetButtonClickListener("m_buttonBlue", (UIControllerBase p1) =>
			{
				OnSelectConf(1);
			});
			m_mainCtrl.SetButtonClickListener("m_buttonOrange", (UIControllerBase p1) =>
			{
				OnSelectConf(2);
			});
			m_mainCtrl.EventOnReward += OnWeekRewardCb;
		}
		m_playerContext.GamePlayer._0024npd(OnRegUpdateView);
	}

	protected override void ClearAllContextAndRes()
	{
		m_mainCtrl.EventOnReward -= OnWeekRewardCb;
		m_playerContext.GamePlayer._0024Npd(OnRegUpdateView);
		base.ClearAllContextAndRes();
	}

	private void OnRegUpdateView(int p1, int p2)
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return m_currPipeLineCtx.m_isInitPipeLine;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return new List<string> { "Assets/GameProject/RuntimeAssets/Spine/UIspine/ui_Wlzm/ui_Wlzm1_Graphic_Prefab.prefab", "Assets/GameProject/RuntimeAssets/Spine/UIspine/ui_Wlzm/ui_Wlzm2_Graphic_Prefab.prefab", "Assets/GameProject/RuntimeAssets/Spine/UIspine/ui_Wlzm1/ui_Wlzm1_Graphic_Prefab.prefab", "Assets/GameProject/RuntimeAssets/Spine/UIspine/ui_Wlzm1/ui_Wlzm2_Graphic_Prefab.prefab" };
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void UpdateView()
	{
		int curSelConfId = m_curSelConfId;
		m_canGameStart = FlopGameUtils.CanStart(curSelConfId, new List<int>());
		bool flag = false;
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.InitPanel("Assets/GameProject/RuntimeAssets/Spine/UIspine/ui_Wlzm/ui_Wlzm1_Graphic_Prefab.prefab", "Assets/GameProject/RuntimeAssets/Spine/UIspine/ui_Wlzm/ui_Wlzm2_Graphic_Prefab.prefab", "Assets/GameProject/RuntimeAssets/Spine/UIspine/ui_Wlzm1/ui_Wlzm1_Graphic_Prefab.prefab", "Assets/GameProject/RuntimeAssets/Spine/UIspine/ui_Wlzm1/ui_Wlzm2_Graphic_Prefab.prefab");
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
			flag = true;
		}
		if (flag || IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.TabItemChange))
		{
			m_mainCtrl.PlayShowAni(curSelConfId);
			m_mainCtrl.PlayOpenAni(m_canGameStart, curSelConfId);
		}
		m_mainCtrl.UpdatePanel(m_curSelConfId);
		FlopGameUtils.UpdateRedPoint();
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		if (!m_canGameStart)
		{
			m_mainCtrl.PlayCloseAni(null, m_curSelConfId);
		}
		m_curSelConfId = 0;
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnEnterGame(UIControllerBase p1)
	{
		int p2 = 0;
		if (GameStaticVar.gamePlayer._0024rDD() != null && GameStaticVar.gamePlayer._0024rDD().GameConfId == m_curSelConfId)
		{
			EnterGame();
		}
		else if (!GameStaticVar.gamePlayer._0024cde(m_curSelConfId, FlopGameFaBaoSelUITask.GetConfIds(), out p2))
		{
			WorldMapUtil.HanleEnterLevelError(p2);
		}
		else
		{
			EnterGame();
		}
	}

	private void EnterGame()
	{
		if (m_curSelConfId == 1 || GameStaticVar.gamePlayer._0024rDD() != null)
		{
			FlopGameUITask.CheckStartUITask(m_curSelConfId, new List<int>(), m_currIntent, Pause);
		}
		else
		{
			FlopGameFaBaoSelUITask.StartUITask(m_currIntent);
		}
	}

	private void OnAchCb(UIControllerBase p1)
	{
	}

	private void OnBaoKuCb(UIControllerBase p1)
	{
		if (m_curSelConfId == 1)
		{
			FlopGameCollectionUITask.StartTask(m_currIntent);
			Pause();
			return;
		}
		int p2 = 0;
		int unlockFlopGameVersion = FlopGameUtils.GetUnlockFlopGameVersion();
		ConfigDataTearlessGateCollectionBasicInfo configDataTearlessGateCollectionBasicInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateCollectionBasicInfo(1);
		if (configDataTearlessGateCollectionBasicInfo != null)
		{
			for (int i = 0; i < configDataTearlessGateCollectionBasicInfo.GroupList.Count; i++)
			{
				int num = configDataTearlessGateCollectionBasicInfo.GroupList.get_Item(i);
				if (num / 100 == unlockFlopGameVersion)
				{
					p2 = num;
					break;
				}
			}
		}
		FlopGameCollectionUITask.StartTask(m_currIntent, 0, p2);
		Pause();
	}

	private void OnTuJianCb(UIControllerBase p1)
	{
		if (m_curSelConfId == 1)
		{
			FlopGameTreasureHandbookUITask.StartTask(m_currIntent);
			return;
		}
		int p2 = 0;
		int unlockFlopGameVersion = FlopGameUtils.GetUnlockFlopGameVersion();
		foreach (KeyValuePair<int, ConfigDataTearlessGateHandbookChapterInfo> item in ConfigDataLoader.Instance.GetAllConfigDataTearlessGateHandbookChapterInfo())
		{
			if (item.Key % 10 == unlockFlopGameVersion)
			{
				p2 = item.Key;
				break;
			}
		}
		FlopGameTreasureHandbookUITask.StartTask(m_currIntent, 0, p2);
	}

	private void OnTianFuShuBtnCliked(UIControllerBase p1)
	{
		if (!FlopGameTalentTreeHelper.CheckOpen(p1: true))
		{
			return;
		}
		if (m_curSelConfId == 1)
		{
			FlopGameTalentTreeUITask.StartUITask(m_currIntent, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(FlopGameTalentTreeUITask));
				Pause();
			});
		}
		else
		{
			FlopGameTalentTree2UITask.StartUITask(m_currIntent);
			Pause();
		}
	}

	private void OnMissionBtnClicked(UIControllerBase p1)
	{
		FlopGameMissionUITask.StartUITask(m_currIntent);
	}

	private void OnStoreCb(UIControllerBase p1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			Pause();
			StoreUITask.StartUITask(StoreId.StoreId_GateShop, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(StoreUITask));
				Pause();
			}, m_currIntent);
		});
	}

	private void OnWeekRewardCb(ConfigDataTearlessGateWeeklyRewardRuleInfo p1)
	{
		if (GameStaticVar.gamePlayer._0024Gde() < p1.MinScore)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(p1.RewardId, out var p2);
			PreviewRewardUITask.StartUITask(null, p2);
		}
		else if (!GameStaticVar.gamePlayer._0024SDD().Contains(p1.ID))
		{
			StartRewardTask(p1);
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(12750);
		}
	}

	private void StartRewardTask(ConfigDataTearlessGateWeeklyRewardRuleInfo p1)
	{
		TearlessGateGetRewardNetTask tearlessGateGetRewardNetTask = new TearlessGateGetRewardNetTask(p1.ID);
		tearlessGateGetRewardNetTask.EventOnStop += (Task task) =>
		{
			TearlessGateGetRewardNetTask tearlessGateGetRewardNetTask2 = task as TearlessGateGetRewardNetTask;
			if (tearlessGateGetRewardNetTask2.Result == 0)
			{
				ShowRewardUITask.StartUITask(tearlessGateGetRewardNetTask2.m_items);
				StartUpdatePipeLine();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(tearlessGateGetRewardNetTask2.Result);
			}
		};
		tearlessGateGetRewardNetTask.Start();
	}

	private void OnSelectConf(int p1)
	{
		if (m_curSelConfId != p1)
		{
			m_curSelConfId = p1;
			EnablePipelineStateMask(PipeLineStateMaskType.TabItemChange);
			StartUpdatePipeLine();
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom && m_curSelConfId == 0)
		{
			int structParam = uIIntentCustom.GetStructParam<int>("ConfId");
			if (structParam != 0)
			{
				m_curSelConfId = structParam;
			}
			else if (GameStaticVar.gamePlayer._0024rDD() != null)
			{
				m_curSelConfId = GameStaticVar.gamePlayer._0024rDD().GameConfId;
			}
			else
			{
				m_curSelConfId = 1;
			}
		}
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.ExitCurrentUIAndUnmuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_BenXing");
	}

	private bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	private void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)p1);
	}
}
