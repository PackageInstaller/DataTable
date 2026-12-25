using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SouShenMiniMapUITask(string p1) : UITask(typeof(SouShenMiniMapUITask).Name)
{
	private SouShenMiniMapUIController m_mainCtrl;

	private const string ParamKeyAreaId = "ParamKeyAreaId";

	private const string ParamKeyPosition = "ParamKeyPosition";

	private int m_areaId;

	private Vector2 m_position;

	private ConfigDataSouShenExploreAreaInfo m_areaConfig;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SouShenMiniMapUILayer",
			m_layerResPath = "",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SouShenMiniMapUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SouShenMiniMapUIController"),
			m_ctrlName = "SouShenMiniMapUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, int p2, Vector2 p3)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(SouShenMiniMapUITask).Name);
		uIIntentReturnable.SetParam("ParamKeyAreaId", p2);
		uIIntentReturnable.SetParam("ParamKeyPosition", p3);
		UIManager.Instance.StartUITask(uIIntentReturnable);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as SouShenMiniMapUIController;
		m_mainCtrl.SetButtonClickListener("m_closeButton", OnClickClose);
		m_mainCtrl.SetButtonClickListener("m_backButton", OnClickClose);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
		}
		m_mainCtrl.UpdateView(m_position);
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitFromIntent(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitFromIntent(p1);
		return base.OnResume(p1, p2);
	}

	private void InitFromIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_areaId = uIIntentCustom.GetStructParam<int>("ParamKeyAreaId");
			m_position = uIIntentCustom.GetStructParam<Vector2>("ParamKeyPosition");
			m_areaConfig = ConfigDataLoader.Instance.GetConfigDataSouShenExploreAreaInfo(m_areaId);
			m_layerDescArray[0].m_layerResPath = ((m_areaConfig != null && !string.IsNullOrEmpty(m_areaConfig.MiniMapPath)) ? m_areaConfig.MiniMapPath : "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodLittleMapUIPrefab.prefab");
		}
	}

	private void OnClickClose(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			ReturnPrevUITask();
		});
	}
}
