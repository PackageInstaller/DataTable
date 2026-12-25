using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class GDTribulationLevelDetailUITask : UITask
{
	private static readonly string ParamKey_EntryId = "EntryId";

	private static readonly string ParamKey_LevelId = "LevelId";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GDTribulationLevelDetailLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ShenMoJieQiPrefab_ABS/S5/S5LevelDetailUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GDTribulationLevelDetailLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GDTribulationLevelDetailUIController"),
			m_ctrlName = "GDTribulationLevelDetailUIController"
		}
	};

	private GDTribulationLevelDetailUIController m_mainCtrl;

	private ConfigDataGDTribulationLevelInfo m_levelInfo;

	private ConfigDataBattleSceneInfo m_battleSceneInfo;

	private int m_entryId;

	private int m_levelId;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static GDTribulationLevelDetailUITask StartUITask(UIIntent p1, int p2, int p3, Action<bool> p4 = null)
	{
		if (!GDTribulationMainUtil.IsFuncOpen(p2, p2: true))
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(GDTribulationLevelDetailUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_EntryId, p2);
		uIIntentReturnable.SetParam(ParamKey_LevelId, p3);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p4) as GDTribulationLevelDetailUITask;
	}

	public GDTribulationLevelDetailUITask(string p1)
		: base(typeof(GDTribulationLevelDetailUITask).Name)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as GDTribulationLevelDetailUIController;
		}
		if (!(m_mainCtrl == null))
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", (UIControllerBase p1) =>
			{
				OnCloseClick();
			});
			m_mainCtrl.SetButtonClickListener("m_battleButton", (UIControllerBase p1) =>
			{
				OnBattleClick();
			});
			m_mainCtrl.SetButtonClickListener("m_achievementButton", (UIControllerBase p1) =>
			{
				OnAchievementClick();
			});
		}
	}

	protected override void UpdateView()
	{
		if (m_mainCtrl == null || m_levelInfo == null)
		{
			return;
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			UIProcess uIProcess = m_mainCtrl.CreateShowPanelState(p1: true);
			if (uIProcess != null)
			{
				PlayUIProcess(uIProcess);
			}
		}
		m_mainCtrl.UpdateView(m_levelInfo, m_battleSceneInfo);
	}

	private void RegisterNetEvent()
	{
		Singleton<EventManager>.Instance._0024wob(EventID.GDTribulation_CheckAchievement, OnEventCheckAchievement);
	}

	private void UnRegisterNetEvent()
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.GDTribulation_CheckAchievement, OnEventCheckAchievement);
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
		if (p1 != null)
		{
			m_entryId = p1.GetStructParam<int>(ParamKey_EntryId);
			m_levelId = p1.GetStructParam<int>(ParamKey_LevelId);
			m_levelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(m_levelId);
			if (m_levelInfo != null)
			{
				m_entryId = ((m_entryId > 0) ? m_entryId : m_levelInfo.EntryId);
				m_battleSceneInfo = ((m_levelInfo.NormalBattleInfo != null) ? ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(m_levelInfo.NormalBattleInfo.BattleSceneID) : null);
			}
		}
	}

	private void OnEventCheckAchievement()
	{
		if (State == TaskState.Running)
		{
			OnAchievementClick();
		}
	}

	private void OnAchievementClick()
	{
		if (m_battleSceneInfo != null)
		{
			AchievementUITask.Show(m_battleSceneInfo, p2: true, BattleType.BattleType_GDTribulation);
		}
	}

	private void OnBattleClick()
	{
		if (m_levelInfo == null || m_levelInfo.NormalBattleInfo == null || !GDTribulationMainUtil.IsFuncOpen(m_entryId, p2: true))
		{
			return;
		}
		new GDBattleStartNetTask(m_entryId, m_levelInfo.ID).Send((GDBattleStartNetTask p1) =>
		{
			if (p1 != null && p1.Result == 0)
			{
				ConfigDataDialogueInfo configDataDialogueInfo = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(m_levelInfo.NormalBattleInfo.DeforeDialogueId);
				Singleton<HappeningManager>.Instance.StartHappening(BattleType.BattleType_GDTribulation, m_levelInfo.NormalBattleInfo.BattleSceneID, configDataDialogueInfo);
				BattleStaticVar.PreIntent = GDTribulationMainUtil.GetBattleReturnIntent(m_entryId);
			}
		});
	}

	private void OnCloseClick()
	{
		UIProcess p = m_mainCtrl.CreateShowPanelState(p1: false);
		PlayUIProcess(p, p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			ReturnPrevUITask();
		});
	}
}
