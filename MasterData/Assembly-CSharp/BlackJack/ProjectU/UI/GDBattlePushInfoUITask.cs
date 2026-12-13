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

	public static GDBattlePushInfoUITask StartTask(int _1, Action<bool> _1 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(GDBattlePushInfoUITask).Name);
		uIIntentCustom.SetParam(m_levelIdParam, _1);
		return UIManager.Instance.StartUITask(uIIntentCustom, _1: false, _1: false, null, _1) as GDBattlePushInfoUITask;
	}

	public GDBattlePushInfoUITask(string _1)
		: base(typeof(GDBattlePushInfoUITask).Name)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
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
			PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
		}
		m_mainCtrl.UpdateView(m_levelInfo.NormalBattleInfo, m_battleSceneInfo);
	}

	private void RegisterNetEvent()
	{
		Singleton<EventManager>.Instance._0024MNb(EventID.GDTribulation_CheckAchievement, OnEventCheckAchievement);
	}

	private void UnRegisterNetEvent()
	{
		Singleton<EventManager>.Instance._0024pNb(EventID.GDTribulation_CheckAchievement, OnEventCheckAchievement);
	}

	private void AnalyzeIntent(UIIntentCustom _1)
	{
		int structParam = _1.GetStructParam<int>(m_levelIdParam);
		m_levelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(structParam);
		m_battleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(m_levelInfo.NormalBattleInfo.BattleSceneID);
		_1.RemoveParam(m_levelIdParam);
	}

	private void OnEventCheckAchievement()
	{
		if (State == TaskState.Running)
		{
			OnAchieveClick(m_mainCtrl);
		}
	}

	private void OnAchieveClick(UIControllerBase _1)
	{
		AchievementUITask.Show(m_battleSceneInfo, _1: true, BattleType.BattleType_GDTribulation);
	}

	private void OnGotoClick(UIControllerBase _1)
	{
		GDBattleStartNetTask gDBattleStartNetTask = new GDBattleStartNetTask(m_levelInfo.EntryId, m_levelInfo.ID);
		Action<GDBattleStartNetTask> action = (GDBattleStartNetTask gDBattleStartNetTask2) =>
		{
			if (gDBattleStartNetTask2 != null && gDBattleStartNetTask2.Result == 0)
			{
				ConfigDataDialogueInfo configDataDialogueInfo = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(m_levelInfo.NormalBattleInfo.DeforeDialogueId);
				Singleton<HappeningManager>.Instance.StartHappening(BattleType.BattleType_GDTribulation, m_battleSceneInfo.ID, configDataDialogueInfo);
				BattleStaticVar.PreIntent = GDTribulationMainUtil.GetBattleReturnIntent(m_levelInfo.EntryId);
			}
		};
		gDBattleStartNetTask.Send(action);
	}

	private void OnCloseClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
				Singleton<EventManager>.Instance._0024SNb(EventID.CustomGameGuideTrigger, GameFunctionType.GameFunctionType_GDTribulation, 0);
			}
		});
	}
}
