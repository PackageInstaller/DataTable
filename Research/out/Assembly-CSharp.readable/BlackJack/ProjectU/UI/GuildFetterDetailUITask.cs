using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class GuildFetterDetailUITask(string p1) : UITask(p1)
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

	public static void StartUITask(int p1, int p2)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(GuildFetterDetailUITask).Name);
		uIIntentCustom.SetParam("FetterId", p1);
		uIIntentCustom.SetParam("CurrentActorCount", p2);
		UIManager.Instance.StartUITask(uIIntentCustom, p2: true);
	}

	public static void StopUITask()
	{
		UIManager.Instance.FindUITaskWithName(typeof(GuildFetterDetailUITask).Name, p2: false)?.Stop();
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

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnNewIntent(p1, p2);
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
		m_fetterId = p1.GetStructParam<int>("FetterId");
		m_currentActorCount = p1.GetStructParam<int>("CurrentActorCount");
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

	private void OnCloseButtonClick(UIControllerBase p1)
	{
		Stop();
	}
}
