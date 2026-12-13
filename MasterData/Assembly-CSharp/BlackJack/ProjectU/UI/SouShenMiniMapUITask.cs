using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SouShenMiniMapUITask(string _1) : UITask(typeof(SouShenMiniMapUITask).Name)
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

	public static void StartUITask(UIIntent _1, int _1, Vector2 _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SouShenMiniMapUITask).Name);
		uIIntentReturnable.SetParam("ParamKeyAreaId", _1);
		uIIntentReturnable.SetParam("ParamKeyPosition", _1);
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
			PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
		}
		m_mainCtrl.UpdateView(m_position);
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitFromIntent(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitFromIntent(_1);
		return base.OnResume(_1, _1);
	}

	private void InitFromIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_areaId = uIIntentCustom.GetStructParam<int>("ParamKeyAreaId");
			m_position = uIIntentCustom.GetStructParam<Vector2>("ParamKeyPosition");
			m_areaConfig = ConfigDataLoader.Instance.GetConfigDataSouShenExploreAreaInfo(m_areaId);
			m_layerDescArray[0].m_layerResPath = ((m_areaConfig != null && !string.IsNullOrEmpty(m_areaConfig.MiniMapPath)) ? m_areaConfig.MiniMapPath : "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodLittleMapUIPrefab.prefab");
		}
	}

	private void OnClickClose(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Pause();
			ReturnPrevUITask();
		});
	}
}
