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

public class FreshLevelActivityUIController : UIControllerBase
{
	private GameObjectPool<FreshLevelActivityMissionItemUIController> m_missionItemPool;

	private GameObjectPool<FreshLevelActivityLevelItemUIController> m_levelItemPool;

	private GameObjectPool<FreshLevelActivityScoreItemUIController> m_scoreItemPool;

	private List<BagItem> m_temBagItems = new List<BagItem>();

	private List<int> m_scoreItems = new List<int>();

	private List<int> m_tempMissionIds = new List<int>();

	private List<int> m_tempLevels = new List<int>();

	private int m_curLevel;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./DetailPanel/Down/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_buyScoreGiftBtn;

	[AutoBind("./DetailPanel/Down/GiftGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_levelGiftGroup;

	[AutoBind("./DetailPanel/Down/Point/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreTxt;

	[AutoBind("./DetailPanel/Right/MissionListScrollView/SurplusTimeTitleText/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	[AutoBind("./DetailPanel/Right/MissionListScrollView/Viewport", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_missionState;

	[AutoBind("./DetailPanel/Right/MissionListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_missionParent;

	[AutoBind("./DetailPanel/Right/MissionListScrollView/Viewport/Content/ListItem", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_missionItem;

	[AutoBind("./DetailPanel/Right/PageScroll", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_levelBtnScroll;

	[AutoBind("./DetailPanel/Right/PageScroll/ViewPort/PagesGroup/Item", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_levelBtnItem;

	[AutoBind("./DetailPanel/LeftGroup/Scroll", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scoreScroll;

	[AutoBind("./DetailPanel/LeftGroup/prefabs", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_prefabs;

	public event Action<int> EventOnMissionItemClick;

	public event Action<int> EventOnBuyScoreGiftClick;

	public event Action<int> EventOnBuyLevelGiftClick;

	public event Action<int> EventOnBuyLevelFixItemClick;

	public event Action<int, bool> EventOnGetScoreReward;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_missionItemPool = new GameObjectPool<FreshLevelActivityMissionItemUIController>();
		m_missionItemPool.Setup(m_missionItem.gameObject, m_missionParent.gameObject);
		m_levelItemPool = new GameObjectPool<FreshLevelActivityLevelItemUIController>();
		m_levelItemPool.Setup(m_levelBtnItem.gameObject, m_levelBtnScroll.content.gameObject);
		m_scoreItemPool = new GameObjectPool<FreshLevelActivityScoreItemUIController>();
		m_scoreItemPool.Setup(m_prefabs.GetChild(0).gameObject, m_scoreScroll.content.gameObject);
		m_missionItem.SetActiveSafely(_1: false);
		m_levelBtnItem.SetActiveSafely(_1: false);
		m_buyScoreGiftBtn.OnClick.AddListener(() =>
		{
			if (EventOnBuyLevelGiftClick != null)
			{
				EventOnBuyLevelGiftClick(FreshLevelActivityUITask.GetScoreGiftId());
			}
		});
		m_levelGiftGroup.GetComponent<ButtonEx>().OnClick.AddListener(OnBuyLevelGiftClick);
	}

	public void UpdateView(bool _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			m_scoreTxt.text = projectUPlayerContext.GamePlayer._0024Eyd().ToString() ?? "";
			m_timeText.text = UIUtility.TimeSpanToString4(projectUPlayerContext.GamePlayer._0024nxD() - projectUPlayerContext.GetCurrServerTime(), "0");
			UpdateScoreItems(_1);
			UpdateLevelBtns(_1);
			UpdateMissionItems(m_curLevel, _1);
			UpdateGiftItem(m_curLevel);
		}
	}

	private void UpdateLevelBtns(bool _1)
	{
		int num = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024uiD() : 0);
		if (_1)
		{
			m_tempLevels.Clear();
			Dictionary<int, ConfigDataNoviceLevelMissionInfo> allConfigDataNoviceLevelMissionInfo = ConfigDataLoader.Instance.GetAllConfigDataNoviceLevelMissionInfo();
			m_tempLevels.AddRange(allConfigDataNoviceLevelMissionInfo.Keys);
			m_tempLevels.Sort();
		}
		int num2 = m_tempLevels.get_Item(0);
		bool _2 = false;
		m_levelItemPool.Deactive();
		for (int i = 0; i < m_tempLevels.Count; i++)
		{
			if (i > 0 && m_tempLevels.get_Item(i - 1) <= num && m_tempLevels.get_Item(i) > num)
			{
				num2 = m_tempLevels.get_Item(i - 1);
			}
			else if (m_tempLevels.get_Item(i) <= num)
			{
				num2 = m_tempLevels.get_Item(i);
			}
			m_levelItemPool.Allocate(out _2).UpdateView(m_tempLevels.get_Item(i), OnLevelItemBtnClick);
		}
		if (_2)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_levelBtnScroll.content);
		}
		m_curLevel = ((m_curLevel <= 0) ? num2 : m_curLevel);
		int index = m_tempLevels.IndexOf(m_curLevel);
		float num3 = m_levelItemPool.GetList().get_Item(index).gameObject.GetComponent<RectTransform>().anchoredPosition.y + m_levelBtnScroll.content.anchoredPosition.y;
		float num4 = 0f;
		if (num3 >= 0f)
		{
			num4 = num3 + m_levelBtnScroll.viewport.rect.height / 2f;
		}
		else if (num3 + m_levelBtnScroll.viewport.rect.height <= 0f)
		{
			num4 = m_levelBtnScroll.viewport.rect.height / 2f + num3;
		}
		float num5 = m_levelBtnScroll.content.rect.height - m_levelBtnScroll.viewport.rect.height;
		float value = m_levelBtnScroll.verticalNormalizedPosition + num4 / num5;
		value = Mathf.Clamp01(value);
		m_levelBtnScroll.verticalNormalizedPosition = value;
	}

	private void UpdateScoreItems(bool _1)
	{
		if (m_scoreItems.Count < 1)
		{
			Dictionary<int, ConfigDataNoviceLevelMissionRewardInfo> allConfigDataNoviceLevelMissionRewardInfo = ConfigDataLoader.Instance.GetAllConfigDataNoviceLevelMissionRewardInfo();
			m_scoreItems.AddRange(allConfigDataNoviceLevelMissionRewardInfo.Keys);
			m_scoreItems.Sort();
			bool _2 = false;
			m_scoreItemPool.Deactive();
			foreach (int scoreItem in m_scoreItems)
			{
				_ = scoreItem;
				m_scoreItemPool.Allocate(out _2);
			}
		}
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		int count = m_scoreItems.Count;
		for (int i = 0; i < count; i++)
		{
			m_scoreScroll.content.GetChild(count - i).GetComponent<FreshLevelActivityScoreItemUIController>().UpdateView(m_scoreItems.get_Item(i), (i != 0) ? m_scoreItems.get_Item(i - 1) : 0, OnScoreItemBtnClick);
		}
		m_scoreScroll.content.GetChild(0).GetComponent<CommonUIStateController>().SetToUIStateExtra((projectUPlayerContext.GamePlayer._0024Eyd() > 0) ? "Light" : "Normal");
		if (!_1)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int _3 = 0;
		int _4 = 0;
		for (int j = 0; j < m_scoreItems.Count; j++)
		{
			num3 = m_scoreItems.get_Item(j);
			if (projectUPlayerContext.GamePlayer._0024oxD(num3, _1: true, out _3) || projectUPlayerContext.GamePlayer._0024oxD(num3, _1: false, out _4))
			{
				num = j;
				break;
			}
			if (_3 == 4617 || _4 == 4617)
			{
				num2 = j;
			}
		}
		Vector2 anchoredPosition = m_scoreScroll.content.anchoredPosition;
		num = ((num < num2) ? num2 : num);
		num = ((num > count - 3) ? (count - 3) : num);
		float num4 = m_scoreScroll.content.GetChild(1).GetComponent<LayoutElement>().preferredHeight * (float)num;
		m_scoreScroll.content.anchoredPosition = new Vector2(anchoredPosition.x, 0f - num4);
	}

	private void UpdateMissionItems(int _1, bool _1)
	{
		m_curLevel = _1;
		ConfigDataNoviceLevelMissionInfo levelMissionCnf = ConfigDataLoader.Instance.GetConfigDataNoviceLevelMissionInfo(_1);
		if (levelMissionCnf == null)
		{
			return;
		}
		bool _2 = false;
		if (_1)
		{
			RectTransform component = m_missionParent.GetComponent<RectTransform>();
			component.anchoredPosition = new Vector2(component.anchoredPosition.x, 0f);
		}
		m_tempMissionIds.Clear();
		m_tempMissionIds.AddRange(levelMissionCnf.AcceptQuest);
		m_tempMissionIds.Sort((int num, int num2) =>
		{
			if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
			{
				return 0;
			}
			bool flag = projectUPlayerContext.GamePlayer._0024mxD(num)?._0024tHe() ?? false;
			bool flag2 = projectUPlayerContext.GamePlayer._0024rxD(num);
			bool flag3 = projectUPlayerContext.GamePlayer._0024mxD(num2)?._0024tHe() ?? false;
			bool flag4 = projectUPlayerContext.GamePlayer._0024rxD(num2);
			if (flag != flag3)
			{
				if (flag)
				{
					return -1;
				}
				return 1;
			}
			if (flag2 != flag4)
			{
				if (flag2)
				{
					return 1;
				}
				return -1;
			}
			int num3 = levelMissionCnf.AcceptQuest.IndexOf(num);
			int num4 = levelMissionCnf.AcceptQuest.IndexOf(num2);
			return num3 - num4;
		});
		m_missionItemPool.Deactive();
		foreach (int tempMissionId in m_tempMissionIds)
		{
			m_missionItemPool.Allocate(out _2).UpdateView(tempMissionId, _1, OnMissionItemBtnClick);
		}
		foreach (FreshLevelActivityLevelItemUIController item in m_levelItemPool.GetList())
		{
			item.UpdateSelect(_1);
		}
	}

	private void UpdateGiftItem(int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		int _2 = 0;
		m_buyScoreGiftBtn.SetActiveSafely(projectUPlayerContext.GamePlayer._0024OxD(out _2));
		ConfigDataLoader.Instance.GetConfigDataNoviceLevelMissionInfo(_1);
		FreshLevelActivityUITask.GetFixStoreItemId(_1);
		int _3 = 0;
		bool _4 = true;
		bool flag = true;
		GetLevelGiftId(_1, out _3, out _4);
		string empty = string.Empty;
		string empty2 = string.Empty;
		bool flag2 = _3 > 0;
		m_levelGiftGroup.SetActiveSafely(flag2);
		if (flag2)
		{
			if (_4)
			{
				ConfigDataFixedStoreItemInfo configDataFixedStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataFixedStoreItemInfo(_3);
				empty = UIUtility.GetItemIcon(configDataFixedStoreItemInfo.ItemId, configDataFixedStoreItemInfo.ItemType);
				empty2 = UIUtility.GetItemName(configDataFixedStoreItemInfo.ItemId, configDataFixedStoreItemInfo.ItemType);
				flag = true;
			}
			else
			{
				ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(_3);
				empty = configDataGiftStoreItemInfo.BigAdvertisingImage;
				empty2 = ConfigDataUtils._0024MGb(configDataGiftStoreItemInfo.NameStrKey);
				flag = configDataGiftStoreItemInfo.Price <= 0.0;
			}
			m_levelGiftGroup.Find("Image").GetComponent<Image>().sprite = AssetUtility.GetSprite(empty);
			m_levelGiftGroup.Find("IconImage/Text").GetComponent<Text>().text = empty2;
			m_levelGiftGroup.Find("RedMark").SetActiveSafely(_1: false);
			m_levelGiftGroup.Find("ImageBorder").SetActiveSafely(flag);
		}
	}

	public static void UpdateItemIcon(Transform _1, int _1, List<BagItem> _1, Action<UIControllerBase> _1 = null)
	{
		_1.Clear();
		CommonLogicUtil.ConvertDropIdToBagItemBaseImp(_1, _1);
		if (_1.Count <= 0)
		{
			return;
		}
		Transform transform = null;
		CommonItemIconUIController commonItemIconUIController = null;
		if (_1.childCount > 0)
		{
			transform = _1.GetChild(0);
		}
		if (transform == null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
			PrefabControllerCreater.CreateAllControllers(gameObject);
			gameObject.transform.SetParent(_1, worldPositionStays: false);
			commonItemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
			if (_1 != null)
			{
				commonItemIconUIController.Init();
				commonItemIconUIController.RegisterItemClickEvent(_1);
			}
			else
			{
				commonItemIconUIController.RegisterDefaultItemClick();
			}
		}
		if (null == commonItemIconUIController)
		{
			commonItemIconUIController = transform.GetComponentInChildren<CommonItemIconUIController>();
		}
		if (commonItemIconUIController != null)
		{
			commonItemIconUIController.SetItemInfo(_1.get_Item(0));
		}
	}

	private void OnScoreItemBtnClick(int _1, bool _1)
	{
		if (EventOnGetScoreReward != null)
		{
			EventOnGetScoreReward(_1, _1);
		}
	}

	private void OnMissionItemBtnClick(int _1)
	{
		if (EventOnMissionItemClick != null)
		{
			EventOnMissionItemClick(_1);
		}
	}

	private void OnLevelItemBtnClick(int _1)
	{
		UpdateMissionItems(_1, _1: true);
		UpdateGiftItem(_1);
		m_missionState.SetToUIStateExtra("ReFlush");
	}

	private void OnBuyLevelGiftClick()
	{
		ConfigDataNoviceLevelMissionInfo configDataNoviceLevelMissionInfo = ConfigDataLoader.Instance.GetConfigDataNoviceLevelMissionInfo(m_curLevel);
		if (configDataNoviceLevelMissionInfo == null)
		{
			return;
		}
		int  = 0;
		bool _2 = true;
		GetLevelGiftId(m_curLevel, out , out _2);
		if ( > 0)
		{
			if (_2 && EventOnBuyLevelFixItemClick != null)
			{
				EventOnBuyLevelFixItemClick();
			}
			else if (!_2 && EventOnBuyLevelGiftClick != null)
			{
				EventOnBuyLevelGiftClick();
			}
		}
	}

	private void GetLevelGiftId(int _1, out int _1, out bool _1)
	{
		_1 = 0;
		_1 = true;
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		ConfigDataLoader.Instance.GetConfigDataNoviceLevelMissionInfo(_1);
		int levelGiftId = FreshLevelActivityUITask.GetLevelGiftId(_1);
		int fixStoreItemId = FreshLevelActivityUITask.GetFixStoreItemId(_1);
		int _2 = 0;
		bool flag = false;
		bool flag2 = false;
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(levelGiftId);
		ConfigDataFixedStoreItemInfo configDataFixedStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataFixedStoreItemInfo(fixStoreItemId);
		if (configDataFixedStoreItemInfo != null)
		{
			ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo((int)configDataFixedStoreItemInfo.StoreID);
			if (configDataStoreInfo != null && configDataStoreInfo.Type == StoreType.StoreType_Fixed)
			{
				FixedStore fixedStore = projectUPlayerContext.GamePlayer._0024duD((int)configDataFixedStoreItemInfo.StoreID);
				FixedStoreItem fixedStoreItem = fixedStore?._0024lib(fixStoreItemId);
				if (fixedStoreItem != null && fixedStore._0024Kib(fixedStoreItem, 1, out _2))
				{
					flag = true;
				}
				if (fixedStoreItem != null && projectUPlayerContext.GamePlayer._0024ywd(fixedStore, fixedStoreItem, 1, out _2))
				{
					flag2 = true;
				}
			}
		}
		projectUPlayerContext.GamePlayer._0024LzD(_1, out _2);
		if (flag2 | flag)
		{
			_1 = fixStoreItemId;
			_1 = true;
		}
		else if (configDataGiftStoreItemInfo != null)
		{
			_1 = levelGiftId;
			_1 = false;
		}
	}
}
