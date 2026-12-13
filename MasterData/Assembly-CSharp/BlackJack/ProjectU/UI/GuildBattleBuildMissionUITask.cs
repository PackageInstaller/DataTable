using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleBuildMissionUITask(string _1) : UITask(typeof(GuildBattleBuildMissionUITask).Name)
{
	private GuildBattleBuildMissionUIController m_mainCtrl;

	private LayerDesc[] m_layers = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "GuildBattleBuildMissionUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnionBattlePrefab_ABS/UnionBattleBuildMissionUIPrefab.prefab"
		}
	};

	private UIControllerDesc[] m_ctrls = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GuildBattleBuildMissionUILayer",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GuildBattleBuildMissionUIController"),
			m_attachPath = "./",
			m_ctrlName = "GuildBattleBuildMissionUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layers;

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrls;

	public static void StartTask()
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(GuildBattleBuildMissionUITask).Name);
		UIManager.Instance.StartUITask(uIIntentCustom);
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateView();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as GuildBattleBuildMissionUIController;
		m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		Pause();
	}
}
