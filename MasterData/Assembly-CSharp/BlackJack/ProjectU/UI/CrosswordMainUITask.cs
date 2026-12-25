using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class CrosswordMainUITask(string p1) : UITask(typeof(CrosswordMainUITask).Name)
{
	private CrosswordMainUIController m_mainCtrl;

	private int m_activityId;

	private int m_mapId;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CrosswordMainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TianZiPrefab_ABS/TianZiEntryUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CrosswordMainUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CrosswordMainUIController"),
			m_ctrlName = "CrosswordMainUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CrosswordMainUITask StartUITask(UIIntent p1, Action p2 = null)
	{
		if (!CrosswordUtil.IsCrosswordOpen(p1: true))
		{
			return null;
		}
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(CrosswordMainUITask).Name);
		CrosswordMainUITask obj = UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2) as CrosswordMainUITask;
		if (obj == null)
		{
			Debug.LogError("start CrosswordMainUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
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
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.SetButtonClickListener("m_levelPanelButton", null);
			m_mainCtrl.SetButtonClickListener("m_rewardPanelButton", null);
			m_mainCtrl.SetButtonClickListener("m_mapPanelButton", null);
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as CrosswordMainUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_levelPanelButton", OnLevelPanelButtonClick);
			m_mainCtrl.SetButtonClickListener("m_rewardPanelButton", OnRewardPanelButtonClick);
			m_mainCtrl.SetButtonClickListener("m_mapPanelButton", OnMapPanelButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_activityId = CrosswordUtil.GetActivityId();
			m_mapId = 0;
			ConfigDataCrosswordActivityInfo configDataCrosswordActivityInfo = ConfigDataLoader.Instance.GetConfigDataCrosswordActivityInfo(m_activityId);
			m_mapId = configDataCrosswordActivityInfo.MapIds.get_Item(0);
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel();
		CrosswordUtil.UpdateRedPoint();
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("CrosswordMainUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("CrosswordMainUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_Crossword);
	}

	private void OnRewardPanelButtonClick(UIControllerBase p1)
	{
		Debug.Log("CrosswordMainUITask.OnRewardPanelButtonClick");
		if (CrosswordUtil.IsRewardPanelOpen(p1: true))
		{
			CrosswordRewardUITask.StartUITask(m_currIntent, null);
		}
	}

	private void OnLevelPanelButtonClick(UIControllerBase p1)
	{
		Debug.Log("CrosswordMainUITask.OnLevelPanelButtonClick");
		CrosswordLevelUITask.StartUITask(m_currIntent, m_mapId);
	}

	private void OnMapPanelButtonClick(UIControllerBase p1)
	{
		Debug.Log("CrosswordMainUITask.OnMapPanelButtonClick");
		if (CrosswordUtil.IsMapPanelOpen(p1: true))
		{
			CrosswordMapUITask.StartUITask(m_currIntent, m_activityId, m_mapId, null);
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_NewYearMap");
	}
}
