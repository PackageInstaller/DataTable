using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RelicBattleMainUIController : UIControllerBase
{
	private int m_entryId;

	private CommonCurrencyItemsUIController m_currencyCtrl;

	private GameObjectPool<RelicBattleLevelItemUIController> m_levelPool = new GameObjectPool<RelicBattleLevelItemUIController>();

	private List<RelicBattleMainRankItemUIController> m_rankItemList = new List<RelicBattleMainRankItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_activityTimeText;

	[AutoBind("./Detail/PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerCurrencyRoot;

	[AutoBind("./Detail/LoadoutButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_equipSeparatorButton;

	[AutoBind("./Detail/LoadoutButton/TagImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_chuanGongObj;

	[AutoBind("./Detail/WeaponPanel/ItemIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_relicImage;

	[AutoBind("./Detail/WeaponPanel/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_relicNameText;

	[AutoBind("./Detail/ListGroup/ListScrollView/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelItemRoot;

	[AutoBind("./Detail/ListGroup/ListScrollView/ViewPort/Content/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelItemObj;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./Detail/DifficultySelection/ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_difficultyChangeButton;

	[AutoBind("./Detail/DifficultySelection", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_difficultyStateCtrl;

	[AutoBind("./Detail/DifficultySelection/TagGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_difficultyText;

	[AutoBind("./Detail/WeaponPanel/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_relicDetailButton;

	[AutoBind("./Detail/AchievementButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_missionButton;

	[AutoBind("./Detail/HistoryButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_historyButton;

	[AutoBind("./Detail/ListGroup/TipGroup/CheckButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_availableCharButton;

	[AutoBind("./Detail/SupportButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_helpCharButton;

	[AutoBind("./Detail/RankGroup/RankGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rankRoot;

	public event Action<int> EventOnLevelItemClick;

	public event Action<UserSummary> EventOnStrongCharBtnClick;

	public event Action<RankingListType, int> EventOnRankDetailButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<RelicBattleLevelItemUIController>(m_levelItemObj);
		m_levelPool.Setup(m_levelItemObj, m_levelItemRoot);
		m_levelItemObj.SetActiveSafely(_1: false);
		m_rankItemList.Clear();
		foreach (GameObject child in m_rankRoot.GetChildren())
		{
			if (child.transform.name.Contains("Rank"))
			{
				RelicBattleMainRankItemUIController relicBattleMainRankItemUIController = GameObjectUtility.AddControllerToGameObject<RelicBattleMainRankItemUIController>(child);
				relicBattleMainRankItemUIController.EventOnDetailButtonClick += OnRankDetailButtonClick;
				relicBattleMainRankItemUIController.EventOnStrongCharBtnClick += OnPlayerStrongCharClickCb;
				m_rankItemList.Add(relicBattleMainRankItemUIController);
			}
		}
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<CommonCurrencyItemsUIController>(m_playerCurrencyRoot);
		m_currencyCtrl.Init(0, null);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanel(int _1, int _1, int _1, List<int> _1, bool _1)
	{
		m_entryId = _1;
		m_currencyCtrl.Refresh();
		UpdateTime(_1);
		UpdateLevelList(_1, _1);
		UpdateDifficulty(_1);
		UpdateRelicInfo(_1);
		ConfigDataRelicBattleEntryInfo configDataRelicBattleEntryInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleEntryInfo(m_entryId);
		ConfigDataEquipSeparatorTypeInfo configDataEquipSeparatorTypeInfo = ConfigDataLoader.Instance.GetConfigDataEquipSeparatorTypeInfo((int)configDataRelicBattleEntryInfo.ESType);
		m_chuanGongObj.SetActiveSafely(configDataEquipSeparatorTypeInfo != null && configDataEquipSeparatorTypeInfo.CharKongFu > 0);
	}

	public void UpdateLevelList(List<int> _1, bool _1)
	{
		m_levelPool.Deactive();
		foreach (int item in _1)
		{
			bool _2 = false;
			RelicBattleLevelItemUIController relicBattleLevelItemUIController = m_levelPool.Allocate(out _2);
			if (_2)
			{
				relicBattleLevelItemUIController.Init();
				relicBattleLevelItemUIController.EventOnButtonClick += OnLevelItemClick;
			}
			relicBattleLevelItemUIController.UpdateItem(m_entryId, item);
		}
		if (_1)
		{
			m_levelItemRoot.transform.localPosition = Vector3.zero;
		}
	}

	public void InitRankList(int _1, List<RankingListType> _1)
	{
		int num = 0;
		foreach (RelicBattleMainRankItemUIController rankItem in m_rankItemList)
		{
			if (num < _1.Count)
			{
				rankItem.SetActiveSafely(_1: true);
				rankItem.InitItem(_1.get_Item(num), _1);
			}
			else
			{
				rankItem.SetActiveSafely(_1: false);
				rankItem.InitItem(RankingListType.RankingListType_None, _1);
			}
			num++;
		}
	}

	public void UpdateRankItem(RankingListType _1, int _1, RelicBattleCompletedInfo _1)
	{
		foreach (RelicBattleMainRankItemUIController rankItem in m_rankItemList)
		{
			if (rankItem.RankType == _1 && rankItem.Param == _1)
			{
				rankItem.UpdateItem(_1);
			}
		}
	}

	private void UpdateDifficulty(int _1)
	{
		int num = ConfigDataLoader.Instance.GetConfigDataRelicBattleEntryInfo(m_entryId).Difficuties.IndexOf(_1);
		string text = "Normal";
		if (num == 1)
		{
			text = "Hard";
		}
		else if (num >= 2)
		{
			text = "Challenge";
		}
		m_difficultyStateCtrl.SetToUIStateExtra(text);
		m_difficultyText.SetTextSafely(_1);
	}

	private void UpdateRelicInfo(int _1)
	{
		int relicIdByDifficulty = RelicBattleMainUtil.GetRelicIdByDifficulty(m_entryId, _1);
		if (relicIdByDifficulty != 0)
		{
			ConfigDataRelicBattleRelicInfo configDataRelicBattleRelicInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleRelicInfo(relicIdByDifficulty);
			m_relicNameText.SetTextSafely(configDataRelicBattleRelicInfo.Name);
			m_relicImage.sprite = AssetUtility.GetSprite(configDataRelicBattleRelicInfo.ResPath);
		}
	}

	private void UpdateTime(int _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024eTD(_1);
		if (iLBOperationalActivityBase != null)
		{
			string arg = iLBOperationalActivityBase._0024FCe().ToString(ConfigDataUtils._0024KGb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat));
			string arg2 = iLBOperationalActivityBase._0024gCe().ToString(ConfigDataUtils._0024KGb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat));
			m_activityTimeText.SetTextSafely(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ActivityTime), arg, arg2));
		}
		else
		{
			m_activityTimeText.SetTextSafely(ConfigDataUtils._0024KGb(StringTableId.StringTableId_UnchartedActivityEnded));
		}
	}

	private void OnLevelItemClick(int _1)
	{
		if (EventOnLevelItemClick != null)
		{
			EventOnLevelItemClick(_1);
		}
	}

	private void OnRankDetailButtonClick(RankingListType _1, int _1)
	{
		if (EventOnRankDetailButtonClick != null)
		{
			EventOnRankDetailButtonClick(_1, _1);
		}
	}

	private void OnPlayerStrongCharClickCb(UserSummary _1)
	{
		if (EventOnStrongCharBtnClick != null)
		{
			EventOnStrongCharBtnClick(_1);
		}
	}
}
