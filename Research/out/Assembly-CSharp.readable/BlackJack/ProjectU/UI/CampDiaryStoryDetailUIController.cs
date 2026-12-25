using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CampDiaryStoryDetailUIController : UIControllerBase
{
	private DiaryUIMode m_curMode;

	private List<CommonItemIconUIController> m_itemLst = new List<CommonItemIconUIController>();

	private ConfigDataCampDiaryScenarioGroup m_scenarioGroupConf;

	private GameObjectPool<CampDiaryLevelItemUIController> m_scenarioGrouItemPool = new GameObjectPool<CampDiaryLevelItemUIController>();

	[AutoBind("./DetailsGroup/RewardGroup/EndImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_endImage;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./DetailsGroup/TitleGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_titleGroup1;

	[AutoBind("./DetailsGroup/RewardGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rewardGroup;

	[AutoBind("./DetailsGroup/ChapterInfoScrollViewPanel", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_chapterInfoScrollView;

	[AutoBind("./DetailsGroup/ChapterInfoScrollViewPanel/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_chapterInfoContent;

	[AutoBind("./DetailsGroup/StartGroup/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_chapterStartInfoText;

	[AutoBind("./DetailsGroup/RewardGroup/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_endInfoText;

	[AutoBind("./DetailsGroup/PlotInfoScrollViewPanel", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_plotInfoScrollView;

	[AutoBind("./DetailsGroup/PlotInfoScrollViewPanel/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_plotInfoContent;

	[AutoBind("./DetailsGroup/RewardGroup/Button/GetButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_rewardButton;

	[AutoBind("./DetailsGroup/RewardGroup/ItemGroup/Slot1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slot1;

	[AutoBind("./DetailsGroup/RewardGroup/ItemGroup/Slot1/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy1;

	[AutoBind("./DetailsGroup/RewardGroup/ItemGroup/Slot2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slot2;

	[AutoBind("./DetailsGroup/RewardGroup/ItemGroup/Slot2/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy2;

	[AutoBind("./DetailsGroup/RewardGroup/ItemGroup/Slot3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slot3;

	[AutoBind("./DetailsGroup/RewardGroup/ItemGroup/Slot3/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy3;

	[AutoBind("./DetailsGroup/RewardGroup/ItemGroup/Slot4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slot4;

	[AutoBind("./DetailsGroup/RewardGroup/ItemGroup/Slot4/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy4;

	public DiaryUIMode UIMode => m_curMode;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<ConfigDataWayPointChapterInfo> EventOnReceiveChapterReward;

	public event Action<ConfigDataCampDiaryScenarioGroup> EventOnReceiveScenarioGroupReward;

	public event Action<ConfigDataOperationInCamp> EventOnOperationCb;

	public event Action<ItemType, int, int> EventShowItemApproach;

	public void ShowGroup(ConfigDataCampDiaryScenarioGroup p1)
	{
		m_panelState.SetToUIStateExtra("Plot");
		m_curMode = DiaryUIMode.Scenario;
		m_scenarioGroupConf = p1;
		ShowScenarioGroupReward();
		ShowScenarioGroupList();
	}

	public void SetLevelItemPrefab(GameObject p1)
	{
		m_scenarioGrouItemPool.Setup(p1, m_plotInfoContent);
	}

	public void ResetScrollViewToTop()
	{
		m_plotInfoScrollView.normalizedPosition = Vector2.one;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		GameObject[] array = new GameObject[4] { m_itemDummy1, m_itemDummy2, m_itemDummy3, m_itemDummy4 };
		for (int i = 0; i < array.Length; i++)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset);
			PrefabControllerCreater.CreateAllControllers(gameObject);
			gameObject.transform.SetParent(array[i].transform, worldPositionStays: false);
			CommonItemIconUIController component = gameObject.GetComponent<CommonItemIconUIController>();
			m_itemLst.Add(component);
		}
		m_rewardButton.onClick.AddListener(OnChapterRewardCb);
	}

	private void OnChapterRewardCb()
	{
		if (EventOnReceiveScenarioGroupReward != null)
		{
			EventOnReceiveScenarioGroupReward(m_scenarioGroupConf);
		}
	}

	private void ShowScenarioGroupList()
	{
		m_scenarioGrouItemPool.Deactive();
		RepeatedField<GroupInfo> repeatedField = m_scenarioGroupConf.Group;
		int num = 0;
		foreach (GroupInfo item in repeatedField)
		{
			bool p = false;
			CampDiaryLevelItemUIController campDiaryLevelItemUIController = m_scenarioGrouItemPool.Allocate(out p);
			if (p)
			{
				campDiaryLevelItemUIController.EventOnOperationCb += CtrlOnEventOnOperationCb;
				campDiaryLevelItemUIController.EventShowItemApproach += CtrlOnEventShowItemApproach;
			}
			campDiaryLevelItemUIController.ShowScenarioGroupItem(item, num.ToString());
		}
		if (!m_scenarioGroupConf.CompleteEventGroup)
		{
			bool p2 = false;
			CampDiaryLevelItemUIController campDiaryLevelItemUIController2 = m_scenarioGrouItemPool.Allocate(out p2);
			if (p2)
			{
				campDiaryLevelItemUIController2.EventOnOperationCb += CtrlOnEventOnOperationCb;
				campDiaryLevelItemUIController2.EventShowItemApproach += CtrlOnEventShowItemApproach;
			}
			campDiaryLevelItemUIController2.ShowTobeContinue();
		}
	}

	private void CtrlOnEventShowItemApproach(ItemType p1, int p2, int p3)
	{
		if (EventShowItemApproach != null)
		{
			EventShowItemApproach(ItemType.ItemType_Currency, p2, p3);
		}
	}

	private void CtrlOnEventOnOperationCb(ConfigDataOperationInCamp p1)
	{
		if (EventOnOperationCb != null)
		{
			EventOnOperationCb(p1);
		}
	}

	private void ShowScenarioGroupReward()
	{
		int p = 0;
		bool flag = m_playerContext.GamePlayer._0024FMD(m_scenarioGroupConf.ID, out p);
		if (m_playerContext.GamePlayer._0024fMD(m_scenarioGroupConf.ID))
		{
			m_rewardGroup.SetToUIStateExtra("PlotHaveGeted", p2: true);
		}
		else
		{
			m_rewardGroup.SetToUIStateExtra(flag ? "PlotGet" : "Plot", p2: true);
		}
		m_endImage.SetActiveSafely(p2: false);
		m_rewardButton.SetActiveSafely(flag);
		ShowItems(m_scenarioGroupConf.Reward);
		m_titleGroup1.SetActiveSafely(m_scenarioGroupConf.CompleteEventGroup);
		m_rewardGroup.SetActiveSafely(m_scenarioGroupConf.CompleteEventGroup);
	}

	private void ShowItems(int p1)
	{
		CommonLogicUtil.ConvertDropIdToBagItemBase(p1, out var p2);
		for (int i = 0; i < m_itemLst.Count; i++)
		{
			CommonItemIconUIController commonItemIconUIController = m_itemLst.get_Item(i);
			if (i < p2.Count)
			{
				commonItemIconUIController.SetActiveSafely(p2: true);
				commonItemIconUIController.SetItemInfo(p2.get_Item(i));
				commonItemIconUIController.RegisterDefaultItemClick();
			}
			else
			{
				commonItemIconUIController.SetActiveSafely(p2: false);
			}
		}
	}
}
