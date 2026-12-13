using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class GuildFetterGroupUITask(string _1) : UITask(_1)
{
	private GuildFetterGroupUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GuildFetterGroupUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/GuildFetterGroupUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_ctrlName = "GuildFetterGroupUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GuildFetterGroupUIController"),
			m_attachLayerName = "GuildFetterGroupUI"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask()
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(GuildFetterGroupUITask).Name);
		UIManager.Instance.StartUITask(uIIntentCustom, true);
	}

	public static void StopUITask()
	{
		UIManager.Instance.FindUITaskWithName(typeof(GuildFetterGroupUITask).Name, _1: false)?.Stop();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as GuildFetterGroupUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnCloseButtonClick);
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateView();
	}

	private void OnCloseButtonClick(UIControllerBase _1)
	{
		Stop();
	}
}
