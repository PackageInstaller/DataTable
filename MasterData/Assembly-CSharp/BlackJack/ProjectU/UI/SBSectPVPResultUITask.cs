using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class SBSectPVPResultUITask(string _1) : UITask(typeof(SBSectPVPResultUITask).Name)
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

	public static SBSectPVPResultUITask StartUITask(AttackResultData _1, Action _1 = null, Action _1 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(SBSectPVPResultUITask).Name);
		uIIntentCustom.SetParam("attackResultData", _1);
		uIIntentCustom.SetParam("onConfirm", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom, _1: true, _1: false, _1) as SBSectPVPResultUITask;
	}

	private void ExtractParam(UIIntent _1)
	{
		if (_1 is UIIntentCustom)
		{
			m_resultData = ((UIIntentCustom)_1).GetClassParam<AttackResultData>("attackResultData");
			m_confirmAction = ((UIIntentCustom)_1).GetClassParam<Action>("onConfirm");
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		ExtractParam(_1);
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
		ExtractParam(_1);
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_currChallengeInfo = GameStaticVar.gamePlayer._0024BYD();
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
