using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class XiYouRelicTipUITask(string p1) : UITask(typeof(XiYouRelicTipUITask).Name)
{
	private static string ParamKey_RelicInstance = "RelicInstance";

	private static string ParamKey_RelicId = "RelicId";

	private static string ParamKey_PosObj = "PosObj";

	private static string ParamKey_RelicInfoList = "RelicInfoList";

	public XiYouRelicTipUIController m_mainCtrl;

	private XiyouRelicInfo m_relicInfo;

	private int m_relicId;

	private GameObject m_posObj;

	private List<XiyouRelicInfo> m_relicInfoList;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "XiYouRelicTipUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouItemInformationPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XiYouRelicTipUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XiYouRelicTipUIController"),
			m_ctrlName = "XiYouRelicTipUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static XiYouRelicTipUITask StartUITask(UIIntent p1, int p2, GameObject p3, List<XiyouRelicInfo> p4)
	{
		return StartUITask(p1, null, p2, p3, p4);
	}

	public static XiYouRelicTipUITask StartUITask(UIIntent p1, XiyouRelicInfo p2, GameObject p3, List<XiyouRelicInfo> p4, Action<bool> p5 = null)
	{
		return StartUITask(p1, p2, p2.m_id, p3, p4, p5);
	}

	private static XiYouRelicTipUITask StartUITask(UIIntent p1, XiyouRelicInfo p2, int p3, GameObject p4, List<XiyouRelicInfo> p5, Action<bool> p6 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(XiYouRelicTipUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_RelicInstance, p2);
		uIIntentReturnable.SetParam(ParamKey_RelicId, p3);
		uIIntentReturnable.SetParam(ParamKey_PosObj, p4);
		uIIntentReturnable.SetParam(ParamKey_RelicInfoList, p5);
		XiYouRelicTipUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p6) as XiYouRelicTipUITask;
		if (obj == null)
		{
			Debug.LogError("start XiYouRelicTipUITask failed.");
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
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as XiYouRelicTipUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle != null)
		{
			if (m_layerArray[0].State != SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PushLayer(m_layerArray[0]);
			}
			UIUtility.SetLayerProperty(MainLayer, 100);
		}
		else
		{
			base.InitLayerStateOnLoadAllResCompleted();
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			_ = m_currPipeLineCtx.m_isTaskResume;
		}
	}

	protected override void UpdateView()
	{
		if (m_relicInfo != null)
		{
			m_mainCtrl.UpdateInstance(m_relicInfo, m_relicInfoList);
		}
		else
		{
			m_mainCtrl.UpdateConfig(m_relicId, m_relicInfoList);
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.UpdatePos(m_posObj);
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("XiYouRelicTipUITask.OnBackButtonClick");
		if (BattleStaticVar.mainBattle == null || !m_mainCtrl.m_infoCtrl.m_isCardDetailOpened)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
			{
				Pause();
			});
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_relicInfo = uIIntentCustom.GetClassParam<XiyouRelicInfo>(ParamKey_RelicInstance);
			m_relicId = uIIntentCustom.GetStructParam<int>(ParamKey_RelicId);
			m_posObj = uIIntentCustom.GetClassParam<GameObject>(ParamKey_PosObj);
			m_relicInfoList = uIIntentCustom.GetClassParam<List<XiyouRelicInfo>>(ParamKey_RelicInfoList);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
