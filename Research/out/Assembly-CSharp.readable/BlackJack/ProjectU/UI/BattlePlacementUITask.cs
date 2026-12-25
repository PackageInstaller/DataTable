using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BattlePlacementUITask(string p1) : UITask(typeof(BattlePlacementUITask).Name)
{
	private BattlePlacementController m_controller;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BattlePlacementUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/PlacementUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BattlePlacementUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattlePlacementController"),
			m_ctrlName = "BattlePlacementController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static BattlePlacementUITask StartTask()
	{
		UIIntentCustom p = new UIIntentCustom(typeof(BattlePlacementUITask).Name);
		return UIManager.Instance.StartUITask(p) as BattlePlacementUITask;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_controller = m_uiCtrlArray[0] as BattlePlacementController;
		m_controller.SetButtonClickListener("BlackBGButton", CloseView);
		m_controller.SetButtonClickListener("CloseButton", CloseView);
		m_controller.SetButtonClickListener("m_actorSignTabButton", OnActorSignTabClick);
		m_controller.SetButtonClickListener("m_careerTabButton", OnCareerTabClick);
		m_controller.SetButtonClickListener("m_fightTabButton", OnFightTabClick);
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 150);
	}

	protected override void UpdateView()
	{
		m_controller.UpdateView();
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			OnActorSignTabClick(m_controller);
		}
	}

	protected void CloseView(UIControllerBase p1)
	{
		PlayUIProcess(m_controller.CreateUIProcess(), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
		});
	}

	protected void OnActorSignTabClick(UIControllerBase p1)
	{
		m_controller.SetPanelState("ActorSign");
	}

	protected void OnCareerTabClick(UIControllerBase p1)
	{
		m_controller.SetPanelState("Career");
	}

	protected void OnFightTabClick(UIControllerBase p1)
	{
		m_controller.SetPanelState("Fight");
	}
}
