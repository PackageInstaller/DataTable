using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class SBSectPVPResultUITask(string p1) : UITask(typeof(SBSectPVPResultUITask).Name)
{
	private AttackResultData m_resultData;

	private Action m_confirmAction;

	private SBSectChallengeInfo m_currChallengeInfo;

	private SBSectPVPResultUIController m_pvpResultCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SBSectPVPResultUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SBVBeastPrefab_ABS/SBVBResultsUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SBSectPVPResultUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SBSectPVPResultUIController"),
			m_ctrlName = "SBSectPVPResultUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SBSectPVPResultUITask StartUITask(AttackResultData p1, Action p2 = null, Action p3 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(SBSectPVPResultUITask).Name);
		uIIntentCustom.SetParam("attackResultData", p1);
		uIIntentCustom.SetParam("onConfirm", p2);
		return UIManager.Instance.StartUITask(uIIntentCustom, p2: true, p3: false, p3) as SBSectPVPResultUITask;
	}

	private void ExtractParam(UIIntent p1)
	{
		if (p1 is UIIntentCustom)
		{
			m_resultData = ((UIIntentCustom)p1).GetClassParam<AttackResultData>("attackResultData");
			m_confirmAction = ((UIIntentCustom)p1).GetClassParam<Action>("onConfirm");
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		ExtractParam(p1);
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
		ExtractParam(p1);
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_currChallengeInfo = GameStaticVar.gamePlayer._0024ife();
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
		m_pvpResultCtrl = m_uiCtrlArray[0] as SBSectPVPResultUIController;
		if (m_pvpResultCtrl != null)
		{
			m_pvpResultCtrl.ActionOnExitBtnClick = OnExitBtnClick;
		}
	}

	protected override void UpdateView()
	{
		if (m_resultData != null)
		{
			m_pvpResultCtrl.ShowResultUI(m_resultData, m_currChallengeInfo);
		}
	}

	protected override void PostUpdateView()
	{
		if (m_resultData == null)
		{
			Stop();
		}
	}

	private void OnExitBtnClick()
	{
		m_pvpResultCtrl.CloseResultUI(() =>
		{
			if (m_confirmAction != null)
			{
				Action confirmAction = m_confirmAction;
				m_confirmAction = null;
				confirmAction();
			}
			Stop();
		});
	}
}
