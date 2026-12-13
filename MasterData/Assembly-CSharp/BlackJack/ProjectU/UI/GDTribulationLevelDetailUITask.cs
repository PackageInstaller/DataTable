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

	public static GDTribulationLevelDetailUITask StartUITask(UIIntent _1, int _1, int _1, Action<bool> _1 = null)
	{
		if (!GDTribulationMainUtil.IsFuncOpen(_1, _1: true))
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(GDTribulationLevelDetailUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_EntryId, _1);
		uIIntentReturnable.SetParam(ParamKey_LevelId, _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) as GDTribulationLevelDetailUITask;
	}

	public GDTribulationLevelDetailUITask(string _1)
		: base(typeof(GDTribulationLevelDetailUITask).Name)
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
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as GDTribulationLevelDetailUIController;
		}
		if (!(m_mainCtrl == null))
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", delegate
			{
				OnCloseClick();
			});
			m_mainCtrl.SetButtonClickListener("m_battleButton", delegate
			{
				OnBattleClick();
			});
			m_mainCtrl.SetButtonClickListener("m_achievementButton", delegate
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
			UIProcess uIProcess = m_mainCtrl.CreateShowPanelState(_1: true);
			if (uIProcess != null)
			{
				PlayUIProcess(uIProcess);
			}
		}
		m_mainCtrl.UpdateView(m_levelInfo, m_battleSceneInfo);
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
		if (_1 != null)
		{
			m_entryId = _1.GetStructParam<int>(ParamKey_EntryId);
			m_levelId = _1.GetStructParam<int>(ParamKey_LevelId);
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
			AchievementUITask.Show(m_battleSceneInfo, _1: true, BattleType.BattleType_GDTribulation);
		}
	}

	private void OnBattleClick()
	{
		if (m_levelInfo == null || m_levelInfo.NormalBattleInfo == null || !GDTribulationMainUtil.IsFuncOpen(m_entryId, _1: true))
		{
			return;
		}
		new GDBattleStartNetTask(m_entryId, m_levelInfo.ID).Send((GDBattleStartNetTask gDBattleStartNetTask) =>
		{
			if (gDBattleStartNetTask != null && gDBattleStartNetTask.Result == 0)
			{
				ConfigDataDialogueInfo configDataDialogueInfo = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(m_levelInfo.NormalBattleInfo.DeforeDialogueId);
				Singleton<HappeningManager>.Instance.StartHappening(BattleType.BattleType_GDTribulation, m_levelInfo.NormalBattleInfo.BattleSceneID, configDataDialogueInfo);
				BattleStaticVar.PreIntent = GDTribulationMainUtil.GetBattleReturnIntent(m_entryId);
			}
		});
	}

	private void OnCloseClick()
	{
		UIProcess uIProcess = m_mainCtrl.CreateShowPanelState(_1: false);
		PlayUIProcess(uIProcess, _1: true, delegate
		{
			Pause();
			ReturnPrevUITask();
		});
	}
}
