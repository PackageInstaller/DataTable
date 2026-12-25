using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class MazeBoxUITask(string p1) : UITask(p1)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "MazeBoxUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/MazeBoxUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MazeBoxUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MazeBoxUIController"),
			m_ctrlName = "MazeBoxUIController"
		}
	};

	private MazeBoxUIController m_mainCtrl;

	private int m_worldMapId;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static MazeBoxUITask ShowMazeBoxUITask(int p1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(MazeBoxUITask).Name);
		uIIntentCustom.SetParam("WorldMapId", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is MazeBoxUITask result))
		{
			Debug.LogError("start MazeBoxUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitDataFromIntent(p1);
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
		InitDataFromIntent(p1);
		return base.OnResume(p1, p2);
	}

	private void InitDataFromIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_worldMapId = uIIntentCustom.GetStructParam<int>("WorldMapId");
		}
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
		return null;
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
		m_mainCtrl = m_uiCtrlArray[0] as MazeBoxUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_cancelButton", CancelCb);
			m_mainCtrl.SetButtonClickListener("m_confirmButton", SureCb);
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		m_mainCtrl.UpdateView(m_worldMapId);
	}

	protected override void PostUpdateView()
	{
	}

	private void SureCb(UIControllerBase p1)
	{
		Pause();
		WorldMapTask.Instance().ChangeWorldMap(m_worldMapId, WorldMapPipeType.MazeAndMapChange);
	}

	private void CancelCb(UIControllerBase p1)
	{
		Singleton<EventManager>.Instance._0024BOb(EventID.WorldMap_OnMoveToPreWayPoint, p2: true);
		Pause();
	}
}
