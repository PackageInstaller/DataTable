using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class RelicBattleMissionUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "RelicBattleMissionUITaskLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefabNew_ABS/LingQiZhanTaskPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "RelicBattleMissionUITaskLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.RelicBattleMissionUICtrl"),
			m_ctrlName = "RelicBattleMissionUICtrl"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "RelicBattleMissionUITaskLayer",
			m_attachPath = "./Root/PanelGroup/ClickDetail",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.RelicMissionDetailUICtrl"),
			m_ctrlName = "RelicMissionDetailUICtrl"
		}
	};

	private RelicBattleMissionUICtrl m_mainCtrl;

	private RelicMissionDetailUICtrl m_detailCtrl;

	private RelicBattleLevelInfo m_relicLevelInfo;

	private ConfigDataRelicBattleLevelInfo m_config;

	private static string m_levelInfoParamKey = "p0";

	private static string m_configParamKey = "p1";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static RelicBattleMissionUITask StartTask(RelicBattleLevelInfo p1, ConfigDataRelicBattleLevelInfo p2)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("RelicBattleMissionUITask");
		uIIntentCustom.SetParam(m_levelInfoParamKey, p1);
		uIIntentCustom.SetParam(m_configParamKey, p2);
		return UIManager.Instance.StartUITask(uIIntentCustom) as RelicBattleMissionUITask;
	}

	public RelicBattleMissionUITask(string p1)
		: base("RelicBattleMissionUITask")
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 150);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as RelicBattleMissionUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", OnCloseClick);
			m_mainCtrl.ActionOnItemClick = OnItemClick;
		}
		m_detailCtrl = m_uiCtrlArray[1] as RelicMissionDetailUICtrl;
		if (m_detailCtrl != null)
		{
			m_detailCtrl.SetButtonClickListener("m_bGButton", OnCloseDetailClick);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ActionOnItemClick = null;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
		}
		m_mainCtrl.UpdateView(m_relicLevelInfo, m_config);
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
		m_relicLevelInfo = p1.GetClassParam<RelicBattleLevelInfo>(m_levelInfoParamKey);
		m_config = p1.GetClassParam<ConfigDataRelicBattleLevelInfo>(m_configParamKey);
	}

	private void OnItemClick(int p1, GameObject p2)
	{
		m_detailCtrl.UpdateView(p1);
		Vector3 position = m_detailCtrl.transform.position;
		float y = p2.transform.position.y;
		position.y = y;
		m_detailCtrl.transform.position = position;
		RectTransform rectTransform = m_detailCtrl.transform as RectTransform;
		RectTransform rectTransform2 = p2.transform as RectTransform;
		if (rectTransform != null && rectTransform2 != null)
		{
			position = rectTransform.anchoredPosition;
			position.y -= rectTransform2.rect.height / 2f;
			rectTransform.anchoredPosition = position;
		}
	}

	private void OnCloseDetailClick(UIControllerBase p1)
	{
		m_detailCtrl.CloseUI();
	}

	private void OnCloseClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}
}
