using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class BagBoxInfoUITask : UITask
{
	private ConfigDataItemInfo m_config;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BagBoxInfoUITaskLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/PropDetailPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BagBoxInfoUITaskLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BagBoxInfoUICtrl"),
			m_ctrlName = "BagBoxInfoUICtrl"
		}
	};

	private BagBoxInfoUICtrl m_mainCtrl;

	private const string m_itemInfoParam = "p0";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static BagBoxInfoUITask StartTask(ConfigDataItemInfo _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(BagBoxInfoUITask).Name);
		uIIntentCustom.SetParam("p0", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as BagBoxInfoUITask;
	}

	public BagBoxInfoUITask(string _1)
		: base(typeof(BagBoxInfoUITask).Name)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnNewIntent(_1, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as BagBoxInfoUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeBtn", Close);
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateView(m_config);
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
	}

	private void AnalyzeIntent(UIIntentCustom _1)
	{
		m_config = _1.GetClassParam<ConfigDataItemInfo>("p0");
	}

	private void Close(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}
}
