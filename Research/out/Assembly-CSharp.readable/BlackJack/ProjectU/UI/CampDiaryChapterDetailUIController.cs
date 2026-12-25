using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CampDiaryChapterDetailUIController : UIControllerBase
{
	private DiaryUIMode m_curMode;

	private List<CommonItemIconUIController> m_itemLst = new List<CommonItemIconUIController>();

	private ConfigDataWayPointChapterInfo m_chapterConf;

	private GameObjectPool<CampDiaryLevelItemUIController> m_chapterItemPool = new GameObjectPool<CampDiaryLevelItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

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

	public void ShowChapter(ConfigDataWayPointChapterInfo p1)
	{
		m_panelState.SetToUIStateExtra("Chapter");
		m_curMode = DiaryUIMode.Chapter;
		m_chapterConf = p1;
		string text = ConfigDataUtils._0024Shb(m_chapterConf.DetailDescStrKey);
		text = text.Replace("{username}", m_playerContext.GamePlayer._0024vjD());
		m_chapterStartInfoText.text = text;
		text = ConfigDataUtils._0024Shb(m_chapterConf.EndDescStrKey);
		text = text.Replace("{username}", m_playerContext.GamePlayer._0024vjD());
		m_endInfoText.text = text;
		ShowChapterReward();
		ShowChapterList();
	}

	public void SetLevelItemPrefab(GameObject p1)
	{
		m_chapterItemPool.Setup(p1, m_chapterInfoContent);
	}

	public void ResetScrollViewToTop()
	{
		m_chapterInfoScrollView.normalizedPosition = Vector2.one;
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

	private void ShowChapterList()
	{
		m_chapterItemPool.Deactive();
		List<ConfigDataWayPointEventInfo> events = m_chapterConf.Events;
		int num = 0;
		int num2 = 0;
		foreach (ConfigDataWayPointEventInfo item in events)
		{
			bool p = false;
			if (CampDiaryUtils.CanShowChapterList(item))
			{
				m_chapterItemPool.Allocate(out p).ShowChapterItem(item, m_chapterConf, ++num);
				if (m_playerContext.GamePlayer._0024fXD(item.ID))
				{
					num2++;
				}
			}
		}
		UIUtility.SetNormalizeOfScrollIndex(m_chapterInfoScrollView, num2, num);
	}

	private void ShowChapterReward()
	{
		int p = 0;
		bool flag = m_playerContext.GamePlayer._0024IXD(m_chapterConf.ID, out p);
		if (m_playerContext.GamePlayer._0024JXD(m_chapterConf.ID))
		{
			m_rewardGroup.SetToUIStateExtra("ChapterInfo");
		}
		else
		{
			m_rewardGroup.SetToUIStateExtra(flag ? "ChapterGet" : "Chapter");
		}
		ShowItems(m_chapterConf.Reward);
	}

	private void OnChapterRewardCb()
	{
		if (EventOnReceiveChapterReward != null)
		{
			EventOnReceiveChapterReward(m_chapterConf);
		}
	}

	private void CtrlOnEventOnOperationCb(ConfigDataOperationInCamp p1)
	{
		if (EventOnOperationCb != null)
		{
			EventOnOperationCb(p1);
		}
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
