using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class SeasonHeroDataDetailUITask(string _1) : UITask(typeof(SeasonHeroDataDetailUITask).Name)
{
	private int m_seasonId;

	private int m_charId;

	private SeasonHeroDataDetailUIController m_mainUICtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SeasonHeroDataDetailUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SaiJiShuJuPrefab_ABS/ShareSaiJiDateUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SeasonHeroDataDetailUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SeasonHeroDataDetailUIController"),
			m_ctrlName = "SeasonHeroDataDetailUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SeasonHeroDataDetailUITask StartUITask(int _1, int _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("SeasonHeroDataDetailUITask");
		uIIntentCustom.SetParam("seasonId", _1);
		uIIntentCustom.SetParam("charId", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as SeasonHeroDataDetailUITask;
	}

	private void ExtractParam(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_seasonId = _1.GetStructParam<int>("seasonId");
			m_charId = _1.GetStructParam<int>("charId");
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		ExtractParam(_1 as UIIntentCustom);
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
		ExtractParam(_1 as UIIntentCustom);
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
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return new List<string> { ConstDefine.m_characterItemResPath };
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
		m_mainUICtrl = m_uiCtrlArray[0] as SeasonHeroDataDetailUIController;
		if (m_mainUICtrl != null)
		{
			m_mainUICtrl.ActionOnCloseBtnClick = OnBackBtnClick;
		}
	}

	protected override void UpdateView()
	{
		m_mainUICtrl.ShowUI(m_seasonId, m_charId);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnBackBtnClick()
	{
		m_mainUICtrl.CloseUI(Stop);
	}
}
