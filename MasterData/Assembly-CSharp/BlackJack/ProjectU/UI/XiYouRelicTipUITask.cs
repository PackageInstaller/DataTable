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

public class XiYouRelicTipUITask(string _1) : UITask(typeof(XiYouRelicTipUITask).Name)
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

	public static XiYouRelicTipUITask StartUITask(UIIntent _1, int _1, GameObject _1, List<XiyouRelicInfo> _1)
	{
		return StartUITask(_1, null, _1, _1, _1);
	}

	public static XiYouRelicTipUITask StartUITask(UIIntent _1, XiyouRelicInfo _1, GameObject _1, List<XiyouRelicInfo> _1, Action<bool> _1 = null)
	{
		return StartUITask(_1, _1, _1.m_id, _1, _1, _1);
	}

	private static XiYouRelicTipUITask StartUITask(UIIntent _1, XiyouRelicInfo _1, int _1, GameObject _1, List<XiyouRelicInfo> _1, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(XiYouRelicTipUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_RelicInstance, _1);
		uIIntentReturnable.SetParam(ParamKey_RelicId, _1);
		uIIntentReturnable.SetParam(ParamKey_PosObj, _1);
		uIIntentReturnable.SetParam(ParamKey_RelicInfoList, _1);
		XiYouRelicTipUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) as XiYouRelicTipUITask;
		if (obj == null)
		{
			Debug.LogError("start XiYouRelicTipUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("XiYouRelicTipUITask.OnBackButtonClick");
		if (BattleStaticVar.mainBattle == null || !m_mainCtrl.m_infoCtrl.m_isCardDetailOpened)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
			{
				Pause();
			});
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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
