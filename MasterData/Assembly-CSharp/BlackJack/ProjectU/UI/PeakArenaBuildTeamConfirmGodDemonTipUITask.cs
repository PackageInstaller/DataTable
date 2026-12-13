using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.UI;

public sealed class PeakArenaBuildTeamConfirmGodDemonTipUITask(string _1) : UITask(typeof(PeakArenaBuildTeamConfirmGodDemonTipUITask).Name)
{
	public Action<bool> ActionOnConfirm;

	private Dictionary<int, UTuple<List<int>, List<int>>> m_godDemonLinkChars;

	private PeakArenaBuildTeamConfirmGodDemonTipUIController m_peakArenaBuildTeamConfirmGodDemonTipUICtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "PeakArenaBuildTeamConfirmGodDemonTipUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TopArenaPrefab_ABS/HunLianChangeTeamUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PeakArenaBuildTeamConfirmGodDemonTipUILayer",
			m_attachPath = "./",
			m_ctrlName = "PeakArenaBuildTeamConfirmGodDemonTipUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PeakArenaBuildTeamConfirmGodDemonTipUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static PeakArenaBuildTeamConfirmGodDemonTipUITask StartUITask(Dictionary<int, UTuple<List<int>, List<int>>> _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(PeakArenaBuildTeamConfirmGodDemonTipUITask).Name);
		uIIntentCustom.SetParam("godDemonLinkChars", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as PeakArenaBuildTeamConfirmGodDemonTipUITask;
	}

	private void ExtractParam(UIIntent _1)
	{
		if (_1 is UIIntentCustom)
		{
			m_godDemonLinkChars = ((UIIntentCustom)_1).GetClassParam<Dictionary<int, UTuple<List<int>, List<int>>>>("godDemonLinkChars");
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
		UIUtility.SetLayerProperty(MainLayer, 100);
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_peakArenaBuildTeamConfirmGodDemonTipUICtrl = m_uiCtrlArray[0] as PeakArenaBuildTeamConfirmGodDemonTipUIController;
		if (m_peakArenaBuildTeamConfirmGodDemonTipUICtrl != null)
		{
			m_peakArenaBuildTeamConfirmGodDemonTipUICtrl.ActionConfirmOrCancelClick = OnConfirmOrCancelClick;
		}
	}

	protected override void UpdateView()
	{
		m_peakArenaBuildTeamConfirmGodDemonTipUICtrl.ShowUI(m_godDemonLinkChars);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnConfirmOrCancelClick(bool _1)
	{
		if (ActionOnConfirm != null)
		{
			ActionOnConfirm(_1);
		}
		m_peakArenaBuildTeamConfirmGodDemonTipUICtrl.CloseUI(Stop);
	}
}
