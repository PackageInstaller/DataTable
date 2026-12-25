using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class CrosswordLevelUITask(string p1) : UITask(typeof(CrosswordLevelUITask).Name)
{
	private static string ParamKey_MapId = "MapId";

	private static string ParamKey_LevelId = "LevelId";

	private CrosswordLevelUIController m_mainCtrl;

	private CrosswordLevelDetailUIController m_detailPanelCtrl;

	private int m_mapId;

	private int m_initLevelId;

	private int m_selectedLevelId;

	private List<int> m_levelIdList = new List<int>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "CrosswordLevelUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TianZiPrefab_ABS/XunZiEntryUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "CrosswordLevelDetailUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TianZiPrefab_ABS/XunZiInfoUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CrosswordLevelUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CrosswordLevelUIController"),
			m_ctrlName = "CrosswordLevelUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CrosswordLevelDetailUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CrosswordLevelDetailUIController"),
			m_ctrlName = "CrosswordLevelDetailUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CrosswordLevelUITask StartUITask(UIIntent p1, int p2, int p3 = 0)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(CrosswordLevelUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_MapId, p2);
		uIIntentReturnable.SetParam(ParamKey_LevelId, p3);
		CrosswordLevelUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as CrosswordLevelUITask;
		if (obj == null)
		{
			Debug.LogError("start CrosswordLevelUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.EventOnLevelItemClick -= OnLevelItemClick;
		}
		if (m_detailPanelCtrl != null)
		{
			m_detailPanelCtrl.SetButtonClickListener("m_backButton", null);
			m_detailPanelCtrl.SetButtonClickListener("m_descButton", null);
			m_detailPanelCtrl.SetButtonClickListener("m_battleButton", null);
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as CrosswordLevelUIController;
		}
		if (m_uiCtrlArray.Length > 1)
		{
			m_detailPanelCtrl = m_uiCtrlArray[1] as CrosswordLevelDetailUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.EventOnLevelItemClick += OnLevelItemClick;
		}
		if (m_detailPanelCtrl != null)
		{
			m_detailPanelCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_detailPanelCtrl.SetButtonClickListener("m_backButton", OnLevelDetailCloseButtonClick);
			m_detailPanelCtrl.SetButtonClickListener("m_battleButton", OnBattleButtonClick);
		}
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
		m_selectedLevelId = 0;
		m_levelIdList.Clear();
		foreach (ConfigDataCrosswordLevelInfo value in ConfigDataLoader.Instance.GetAllConfigDataCrosswordLevelInfo().Values)
		{
			if (value.MapId == m_mapId)
			{
				m_levelIdList.Add(value.ID);
			}
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_levelIdList);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
			if (m_levelIdList.Contains(m_initLevelId))
			{
				OnLevelItemClick(m_initLevelId);
			}
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("CrosswordLevelUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("CrosswordLevelUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_Crossword);
	}

	private void OnLevelDetailCloseButtonClick(UIControllerBase p1)
	{
		Debug.Log("CrosswordLevelUITask.OnLevelDetailCloseButtonClick");
		m_selectedLevelId = 0;
		PlayUIProcess(m_detailPanelCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			SceneLayerBase sceneLayerBase = ((m_layerArray.Length > 1) ? m_layerArray[1] : null);
			if (sceneLayerBase != null && sceneLayerBase.State == SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PopLayer(sceneLayerBase);
			}
			StartUpdatePipeLine();
		});
	}

	private void OnLevelItemClick(int p1)
	{
		Debug.Log("CrosswordLevelUITask.OnLevelItemClick");
		if (!CrosswordUtil.IsLevelUnlock(p1))
		{
			DateTime levelUnlockDateTime = CrosswordUtil.GetLevelUnlockDateTime(p1);
			DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_MoziUnlockTimeInfo), UIUtility.TimeSpanToString(levelUnlockDateTime - currServerTime)));
			return;
		}
		m_selectedLevelId = p1;
		int p2 = m_levelIdList.IndexOf(p1);
		m_detailPanelCtrl.UpdatePanel(p1, p2);
		SceneLayerBase sceneLayerBase = ((m_layerArray.Length > 1) ? m_layerArray[1] : null);
		if (sceneLayerBase != null && sceneLayerBase.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(sceneLayerBase);
		}
		PlayUIProcess(m_detailPanelCtrl.GetShowOrCloseUIProcess(p1: true));
		List<int> p3 = null;
		GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_Crossword, 0, out p3);
		if (p3 == null)
		{
			p3 = new List<int>();
		}
		if (!p3.Contains(p1))
		{
			p3.Add(p1);
		}
		GameStaticVar.gamePlayer._0024dAD(GameFunctionType.GameFunctionType_Crossword, 0);
		GameStaticVar.gamePlayer._0024CAD(GameFunctionType.GameFunctionType_Crossword, 0, p3);
	}

	private void OnBattleButtonClick(UIControllerBase p1)
	{
		Debug.Log("CrosswordLevelUITask.OnBattleButtonClick");
		ConfigDataCrosswordLevelInfo levelInfo = ConfigDataLoader.Instance.GetConfigDataCrosswordLevelInfo(m_selectedLevelId);
		if (levelInfo == null)
		{
			return;
		}
		CrosswordBattleNetTask crosswordBattleNetTask = new CrosswordBattleNetTask(m_selectedLevelId);
		crosswordBattleNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is CrosswordBattleNetTask crosswordBattleNetTask2))
			{
				Debug.LogError($"CrosswordBattleNetTask networkError {task.GetType().Name}");
			}
			else if (crosswordBattleNetTask2.Result != 0)
			{
				WorldMapUtil.HanleEnterLevelError(crosswordBattleNetTask2.Result);
			}
			else
			{
				Singleton<HappeningManager>.Instance.StartBattleHappening(BattleType.BattleType_Crossword, levelInfo.SceneId);
			}
		};
		crosswordBattleNetTask.Start();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_mapId = uIIntentCustom.GetStructParam<int>(ParamKey_MapId);
			m_initLevelId = uIIntentCustom.GetStructParam<int>(ParamKey_LevelId);
			uIIntentCustom.SetParam(ParamKey_LevelId, 0);
		}
	}

	private void RegisterNetEvent()
	{
		m_playerContext.EventOnCrosswordBattleStartAck += OnBattleStart;
	}

	private void UnRegisterNetEvent()
	{
		m_playerContext.EventOnCrosswordBattleStartAck -= OnBattleStart;
	}

	private void OnBattleStart(int p1, int p2)
	{
		int[] array = GameStaticVar.gamePlayer._0024lKd();
		array[1] = ((WorldMapTask.Instance() == null && CampMapTask.Instance == null) ? 1 : 0);
		GameStaticVar.gamePlayer._0024LKd(BattleType.BattleType_Crossword, array);
	}
}
