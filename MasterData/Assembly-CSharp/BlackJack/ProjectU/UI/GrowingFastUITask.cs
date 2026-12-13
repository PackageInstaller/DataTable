using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public sealed class GrowingFastUITask(string _1) : UITask(_1)
{
	private GrowingFastUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "GrowingFastUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab01_ABS/GrowingFastUIPrefabNew.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GrowingFastUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GrowingFastUIController"),
			m_ctrlName = "GrowingFastUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask()
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(GrowingFastUITask).Name);
		UIManager.Instance.StartUITask(uIIntentCustom, true);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0 && m_mainCtrl == null)
		{
			m_mainCtrl = m_uiCtrlArray[0] as GrowingFastUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", OnCloseButtonClick);
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateInfoAndShow();
	}

	private void OnCloseButtonClick(UIControllerBase _1)
	{
		m_mainCtrl.CloseGrowingFastUI(Stop);
	}
}
