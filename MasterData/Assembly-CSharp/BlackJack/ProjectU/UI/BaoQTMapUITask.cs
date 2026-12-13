using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class BaoQTMapUITask(string _1) : UITask(typeof(BaoQTMapUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "BaoQTMapUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/BaoQingTian_ABS/BaoQingTianMainUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BaoQTMapUI",
			m_attachPath = "/",
			m_ctrlName = "BaoQTMapUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BaoQTMapUIController")
		}
	};

	private BaoQTMapUIController m_mainCtrl;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static BaoQTMapUITask StartUITask(UIIntent _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(BaoQTMapUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is BaoQTMapUITask result))
		{
			Debug.LogError("start BaoQTMapUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
		HandleUIAudio();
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
		HandleUIAudio();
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
			m_mainCtrl = m_uiCtrlArray[0] as BaoQTMapUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.SetButtonClickListener("m_bookStore", OnBookStoreCb);
				m_mainCtrl.SetButtonClickListener("m_chapterGroup", OnChapterCb);
			}
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		_ = m_mainCtrl != null;
	}

	protected override void UpdateView()
	{
		if (!m_currPipeLineCtx.m_isTaskResume)
		{
			_ = m_currPipeLineCtx.m_isInitPipeLine;
		}
		m_mainCtrl.UpdateView();
	}

	public void ShowUIState(WorldUIShowState _1, Action<UIProcess, bool> _1 = null)
	{
		if (MainLayer.State != SceneLayerBase.LayerState.InStack || State != TaskState.Running)
		{
			return;
		}
		PlayUIProcess(m_mainCtrl.CreateUIProcess(), _1: true, (UIProcess arg, bool arg2) =>
		{
			if (_1 != null)
			{
				_1(arg, arg2);
			}
		});
	}

	protected override void PostUpdateView()
	{
	}

	private void OnBookStoreCb(UIControllerBase _1)
	{
		BaoQingTianMapTask.StopTask();
		if (WorldMapUtil.GetCurMapInfo().Type == WorldMapType.WorldMapType_BaoQingTian)
		{
			int num = 17;
			ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(num);
			Singleton<HappeningManager>.Instance.ChangeWorldMap(configDataWorldMapInfo.ReturnWorldMapId, WorldMapPipeType.MapChange, delegate
			{
				EnterCamp();
			});
		}
		else
		{
			EnterCamp();
		}
	}

	private void EnterCamp()
	{
		CommonUITask.Instance.EnterCamp(() =>
		{
			UIIntent uIIntent = null;
			if (WorldMapUITask.Instance != null)
			{
				uIIntent = WorldMapUITask.Instance.CurrentIntent;
				WorldMapUITask.Instance.Pause();
			}
			BaoQTBookUITask.StartUITask(uIIntent);
			return true;
		});
	}

	private void OnChapterCb(UIControllerBase _1)
	{
	}

	public void UpdateEvents()
	{
		m_mainCtrl.UpdateEvents();
	}

	private void InitIntent(UIIntentCustom _1)
	{
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.ExitCurrentUIAndUnmuteEnvSound();
	}
}
