using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public sealed class XianJianMapUITask(string p1) : UITask(typeof(XianJianMapUITask).Name)
{
	public enum XianJianUIActiveType
	{
		Normal,
		ShowPeotry
	}

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "XianJianMapUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XianJianQiXia_ABS/MapPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XianJianMapUI",
			m_attachPath = "/",
			m_ctrlName = "XianJianMapUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XianJianMapUIController")
		}
	};

	private XianJianMapUIController m_mainCtrl;

	public List<XianJianUIActiveType> m_activeTypes = new List<XianJianUIActiveType>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static XianJianMapUITask StartUITask()
	{
		UIIntentCustom p = new UIIntentCustom(typeof(XianJianMapUITask).Name);
		if (!(UIManager.Instance.StartUITask(p, p2: true) is XianJianMapUITask result))
		{
			Debug.LogError("start XianJianMapUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1 as UIIntentCustom);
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
		InitIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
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
			m_mainCtrl = m_uiCtrlArray[0] as XianJianMapUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.SetButtonClickListener("m_campButton", OnCampBtnCb);
			}
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_campButton", OnCampBtnCb);
		}
	}

	protected override void UpdateView()
	{
		if (!m_currPipeLineCtx.m_isTaskResume)
		{
			_ = m_currPipeLineCtx.m_isInitPipeLine;
		}
		m_mainCtrl.UpdateView();
	}

	protected override void PostUpdateView()
	{
	}

	private void OnCampBtnCb(UIControllerBase p1)
	{
		CommonUITask.Instance.EnterActivityCamp();
	}

	public void ShowUIState(WorldUIShowState p1, Action<UIProcess, bool> p2 = null, bool p3 = true, bool p4 = true)
	{
		if (MainLayer.State != SceneLayerBase.LayerState.InStack || State != TaskState.Running)
		{
			return;
		}
		PlayUIProcess(m_mainCtrl.CreateWorldShowState(p1, p2: false, p3), p4, (UIProcess arg, bool arg2) =>
		{
			m_mainCtrl.OnEnterWorldUIStateEnd();
			if (p2 != null)
			{
				p2(arg, arg2);
			}
		});
	}

	public void SetMapUIActive(XianJianUIActiveType p1, bool p2)
	{
		if (p2)
		{
			if (m_activeTypes.Contains(p1))
			{
				m_activeTypes.Remove(p1);
			}
		}
		else if (!m_activeTypes.Contains(p1))
		{
			m_activeTypes.Add(p1);
		}
		m_mainCtrl.m_mapRoot.SetActiveSafely(m_activeTypes.Count == 0);
	}

	public void UpdateActiveEvent()
	{
		m_mainCtrl.UpdateView();
	}

	private void InitIntent(UIIntentCustom p1)
	{
	}
}
