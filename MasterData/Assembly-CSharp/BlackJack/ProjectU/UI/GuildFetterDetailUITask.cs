using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class GuildFetterDetailUITask(string _1) : UITask(_1)
{
	private int m_fetterId;

	private int m_currentActorCount;

	private GuildFetterDetailUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GuildFetterDetailUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/GuildFetterDetailUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_ctrlName = "GuildFetterDetailUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GuildFetterDetailUIController"),
			m_attachLayerName = "GuildFetterDetailUI"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(int _1, int _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(GuildFetterDetailUITask).Name);
		uIIntentCustom.SetParam("FetterId", _1);
		uIIntentCustom.SetParam("CurrentActorCount", _1);
		UIManager.Instance.StartUITask(uIIntentCustom, true);
	}

	public static void StopUITask()
	{
		UIManager.Instance.FindUITaskWithName(typeof(GuildFetterDetailUITask).Name, _1: false)?.Stop();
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

	private void AnalyzeIntent(UIIntentCustom _1)
	{
		m_fetterId = _1.GetStructParam<int>("FetterId");
		m_currentActorCount = _1.GetStructParam<int>("CurrentActorCount");
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as GuildFetterDetailUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnCloseButtonClick);
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateFetterDescInfo(m_fetterId, m_currentActorCount);
	}

	private void OnCloseButtonClick(UIControllerBase _1)
	{
		Stop();
	}
}
