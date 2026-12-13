using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class CrosswordMainUITask(string _1) : UITask(typeof(CrosswordMainUITask).Name)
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

	public static CrosswordMainUITask StartUITask(UIIntent _1, Action _1 = null)
	{
		if (!CrosswordUtil.IsCrosswordOpen(_1: true))
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(CrosswordMainUITask).Name);
		CrosswordMainUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as CrosswordMainUITask;
		if (obj == null)
		{
			Debug.LogError("start CrosswordMainUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		return base.OnNewIntent(_1, _1);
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("CrosswordMainUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnDescButtonClick(UIControllerBase _1)
	{
		Debug.Log("CrosswordMainUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_Crossword);
	}

	private void OnRewardPanelButtonClick(UIControllerBase _1)
	{
		Debug.Log("CrosswordMainUITask.OnRewardPanelButtonClick");
		if (CrosswordUtil.IsRewardPanelOpen(_1: true))
		{
			CrosswordRewardUITask.StartUITask(m_currIntent, null);
		}
	}

	private void OnLevelPanelButtonClick(UIControllerBase _1)
	{
		Debug.Log("CrosswordMainUITask.OnLevelPanelButtonClick");
		CrosswordLevelUITask.StartUITask(m_currIntent, m_mapId);
	}

	private void OnMapPanelButtonClick(UIControllerBase _1)
	{
		Debug.Log("CrosswordMainUITask.OnMapPanelButtonClick");
		if (CrosswordUtil.IsMapPanelOpen(_1: true))
		{
			CrosswordMapUITask.StartUITask(m_currIntent, m_activityId, m_mapId, null);
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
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
