using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.worldExplore;

namespace Lens.Gameplay.UI;

[CSPage("pageExplorationRewards")]
public class PageExplorationRewards : Page
{
	protected const string REWARD_LEVEL = "rewardLevel";

	protected const string MAP_IMAGE = "map_image";

	protected const string MAIN_PANEL = "mainPanel";

	protected const string RECT_MAP_IMAGE = "rect_mapImage";

	protected UIBindingBinderWrap<ModuleLevelProcess> m_rewardLevel;

	protected LImageBinderWrap<string> m_mapImage;

	protected UIBindingBinderWrap<ModuleRewardPanel> m_mainPanel;

	protected RectTransformBinderWrapVector2 m_rectMapImage;

	private WorldExploreStore m_worldExploreStore;

	private int m_sceneId;

	private ExplorationRewardPageData m_pageData;

	private BottomGamepadCutsEventArgs m_bottomGamepadCutsEventArgs = new BottomGamepadCutsEventArgs();

	private const string TIMER_NAME = "RefreshBottomInfoGroup";

	private const string GRP_CAN_RECEIVE_NAME = "GroupCanReceive";

	private const string GRP_NO_RECEIVE_NAME = "GroupNoReceive";

	private const string REWARD_AREA_NAME = "AreaReward";

	public bool canSwitchToReward { get; set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_rewardLevel = new UIBindingBinderWrap<ModuleLevelProcess>("rewardLevel", bind, this);
		m_mapImage = new LImageBinderWrap<string>("map_image", bind);
		m_mainPanel = new UIBindingBinderWrap<ModuleRewardPanel>("mainPanel", bind, this);
		m_rectMapImage = new RectTransformBinderWrapVector2("rect_mapImage", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_rewardLevel.Dispose();
		m_mainPanel.Dispose();
	}

	public override void Created()
	{
		m_worldExploreStore = StoreManager.GetStore<WorldExploreStore>();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		int num = ExplorationRewardDataBuilder.ParseSceneId(options);
		if (num > 0)
		{
			m_sceneId = num;
		}
		RefreshPage();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RefreshExploreStoreListener(listen: true);
	}

	public override void OnClose()
	{
		RefreshExploreStoreListener(listen: false);
		ResetPageState();
		base.OnClose();
	}

	public void SetMapExploreData(int sceneId)
	{
		m_sceneId = sceneId;
		RefreshPage();
	}

	private void RefreshPage()
	{
		if (m_sceneId <= 0)
		{
			ResetPageState();
			return;
		}
		m_pageData = ExplorationRewardDataBuilder.Build(m_sceneId, OnReceiveReward);
		m_mapImage.Value = m_pageData.MapImage;
		m_rectMapImage.Value = m_pageData.MapImageRVector2;
		m_rewardLevel.Value.SetDataContent(m_pageData);
		m_mainPanel.Value.SetDataContent(m_pageData);
		RefreshBottomInfo();
	}

	private void ResetPageState()
	{
		m_sceneId = 0;
		m_pageData = null;
		m_mapImage.Value = string.Empty;
		m_rewardLevel.Value.SetDataContent(null);
		m_mainPanel.Value.SetDataContent(null);
	}

	private void OnReceiveReward(ExplorationRewardCellData data)
	{
		if (m_sceneId > 0)
		{
			m_worldExploreStore?.ReqWorldExploreReward(m_sceneId);
		}
	}

	private void OnExploreDataChanged(EWorldExploreStoreEvent eventId, VarList args)
	{
		if (eventId == EWorldExploreStoreEvent.MapExploreReward)
		{
			RefreshRewardContent();
		}
		else
		{
			RefreshPage();
		}
	}

	private void RefreshRewardContent()
	{
		if (m_sceneId <= 0)
		{
			ResetPageState();
			return;
		}
		m_pageData = ExplorationRewardDataBuilder.Build(m_sceneId, OnReceiveReward);
		m_rewardLevel.Value.SetDataContent(m_pageData);
		m_mainPanel.Value.SetDataContent(m_pageData);
		RefreshBottomInfo();
	}

	private void RefreshExploreStoreListener(bool listen)
	{
		if (m_worldExploreStore != null)
		{
			m_worldExploreStore.UnListen(EWorldExploreStoreEvent.ExplorationSync, OnExploreDataChanged);
			m_worldExploreStore.UnListen(EWorldExploreStoreEvent.MapExploreReward, OnExploreDataChanged);
			InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_Triangle, OnTriggerReceiveAll);
			InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_L3, OnSwitchToReward);
			if (listen)
			{
				m_worldExploreStore.Listen(EWorldExploreStoreEvent.ExplorationSync, OnExploreDataChanged);
				m_worldExploreStore.Listen(EWorldExploreStoreEvent.MapExploreReward, OnExploreDataChanged);
				InputManager.AddKeyListener(EInputKeyType.EGamepadUI_Triangle, OnTriggerReceiveAll);
				InputManager.AddKeyListener(EInputKeyType.EGamepadUI_L3, OnSwitchToReward);
			}
		}
	}

	private void OnTriggerReceiveAll(bool isPressed)
	{
		foreach (ExplorationRewardCellData reward in m_pageData.Rewards)
		{
			if (reward.CanReceive)
			{
				reward.OnReceive?.Invoke(reward);
				break;
			}
		}
	}

	private void OnSwitchToReward(bool isPressed)
	{
		if (canSwitchToReward)
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "AreaReward");
		}
	}

	private void RefreshBottomInfo()
	{
		m_bottomGamepadCutsEventArgs.moduleOrPageName = name;
		foreach (ExplorationRewardCellData reward in m_pageData.Rewards)
		{
			if (reward.CanReceive)
			{
				m_bottomGamepadCutsEventArgs.changeGroupName = "GroupCanReceive";
				inputActionBinding?.SetBottomCutsGroupInitName("GroupCanReceive");
				ExternalManager.DispatchEvent(EExternalEventType.BottomGamepadCutsGroupChange, m_bottomGamepadCutsEventArgs);
				return;
			}
		}
		m_bottomGamepadCutsEventArgs.changeGroupName = "GroupNoReceive";
		inputActionBinding?.SetBottomCutsGroupInitName("GroupNoReceive");
		ExternalManager.DispatchEvent(EExternalEventType.BottomGamepadCutsGroupChange, m_bottomGamepadCutsEventArgs);
	}
}
