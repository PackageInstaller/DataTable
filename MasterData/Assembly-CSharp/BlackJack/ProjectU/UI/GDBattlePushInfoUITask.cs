using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class GDBattlePushInfoUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GDBattlePushInfoUITaskLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ShenMoJieQiPrefab_ABS/ShenMoJieQiLevelUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GDBattlePushInfoUITaskLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GDBattlePushInfoUICtrl"),
			m_ctrlName = "GDBattlePushInfoUICtrl"
		}
	};

	private GDBattlePushInfoUICtrl m_mainCtrl;

	private ConfigDataGDTribulationLevelInfo m_levelInfo;

	private ConfigDataBattleSceneInfo m_battleSceneInfo;

	private static string m_levelIdParam = "p0";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static GDBattlePushInfoUITask StartTask(int p1, Action<bool> p2 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(GDBattlePushInfoUITask).Name);
		uIIntentCustom.SetParam(m_levelIdParam, p1);
		return UIManager.Instance.StartUITask(uIIntentCustom, p2: false, p3: false, null, p2) as GDBattlePushInfoUITask;
	}

	public GDBattlePushInfoUITask(string p1)
		: base(typeof(GDBattlePushInfoUITask).Name)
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
		m_mainCtrl = m_uiCtrlArray[0] as GDBattlePushInfoUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", OnCloseClick);
			m_mainCtrl.SetButtonClickListener("m_gotoButton", OnGotoClick);
			m_mainCtrl.SetButtonClickListener("m_achieveButton", OnAchieveClick);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
		}
		m_mainCtrl.UpdateView(m_levelInfo.NormalBattleInfo, m_battleSceneInfo);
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
		int structParam = p1.GetStructParam<int>(m_levelIdParam);
		m_levelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(structParam);
		m_battleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(m_levelInfo.NormalBattleInfo.BattleSceneID);
		p1.RemoveParam(m_levelIdParam);
	}

	private void OnEventCheckAchievement()
	{
		if (State == TaskState.Running)
		{
			OnAchieveClick(m_mainCtrl);
		}
	}

	private void OnAchieveClick(UIControllerBase p1)
	{
		AchievementUITask.Show(m_battleSceneInfo, p2: true, BattleType.BattleType_GDTribulation);
	}

	private void OnGotoClick(UIControllerBase p1)
	{
		GDBattleStartNetTask gDBattleStartNetTask = new GDBattleStartNetTask(m_levelInfo.EntryId, m_levelInfo.ID);
		Action<GDBattleStartNetTask> p2 = (GDBattleStartNetTask gDBattleStartNetTask2) =>
		{
			if (gDBattleStartNetTask2 != null && gDBattleStartNetTask2.Result == 0)
			{
				ConfigDataDialogueInfo configDataDialogueInfo = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(m_levelInfo.NormalBattleInfo.DeforeDialogueId);
				Singleton<HappeningManager>.Instance.StartHappening(BattleType.BattleType_GDTribulation, m_battleSceneInfo.ID, configDataDialogueInfo);
				BattleStaticVar.PreIntent = GDTribulationMainUtil.GetBattleReturnIntent(m_levelInfo.EntryId);
			}
		};
		gDBattleStartNetTask.Send(p2);
	}

	private void OnCloseClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
				Singleton<EventManager>.Instance._0024cOb(EventID.CustomGameGuideTrigger, GameFunctionType.GameFunctionType_GDTribulation, 0);
			}
		});
	}
}
