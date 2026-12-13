using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TaiWuBattleChapterItemInfoUIController : UIControllerBase
{
	private class RewardItemRuntimeData
	{
		public CommonUIStateController StateController;

		public GameObject ItemDummy;

		public CommonItemIconUIController ItemIconController;

		public RewardItemRuntimeData(CommonUIStateController _1, GameObject _1)
		{
			StateController = _1;
			ItemDummy = _1;
		}
	}

	public Action<TaiWuUnrealSeaNodeViewData, int> EventOnBattleButtonClick;

	public Action EventOnCloseClick;

	private const string StateShow = "Show";

	private const string StateClose = "Close";

	private const string StateNormal = "Normal";

	private const string StateGot = "Got";

	private const string StateEmpty = "Empty";

	private const string StateSelect = "Select";

	private const string StateUnselect = "Unselect";

	private TaiWuUnrealSeaNodeViewData m_nodeData;

	private RectTransform m_rectTransform;

	private PointDescComponent m_pointDescComponent;

	private int m_currentLevelId;

	private readonly List<RewardItemRuntimeData> m_rewardItems = new List<RewardItemRuntimeData>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateController;

	[AutoBind("./TopGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_topGroupRoot;

	[AutoBind("./TopGroup/Root/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelValueText;

	[AutoBind("./TopGroup/Root/NormalButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_normalButton;

	[AutoBind("./TopGroup/Root/ChallengeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_challengeButton;

	[AutoBind("./TopGroup/Root/GuiZhenButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_difficultButton;

	[AutoBind("./BGGroup/ItemGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rewardItem1;

	[AutoBind("./BGGroup/ItemGroup/Item1/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemDummy1;

	[AutoBind("./BGGroup/ItemGroup/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rewardItem2;

	[AutoBind("./BGGroup/ItemGroup/Item2/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemDummy2;

	[AutoBind("./BGGroup/ItemGroup/Item3", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rewardItem3;

	[AutoBind("./BGGroup/ItemGroup/Item3/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemDummy3;

	[AutoBind("./BGGroup/BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_actionButton;

	[AutoBind("./BGGroup/BattleButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_actionCostText;

	public TaiWuUnrealSeaNodeViewData NodeData => m_nodeData;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rectTransform = gameObject.GetComponent<RectTransform>();
		SetButtonClickListener("m_actionButton", OnActionButtonClick);
		SetButtonClickListener("m_normalButton", OnNormalButtonClick);
		SetButtonClickListener("m_challengeButton", OnChallengeButtonClick);
		SetButtonClickListener("m_difficultButton", OnDifficultButtonClick);
		InitRewardItems();
		m_pointDescComponent = GameObjectUtility.AddControllerToGameObject<PointDescComponent>(gameObject);
		if (m_pointDescComponent != null)
		{
			m_pointDescComponent.SetGameObject(gameObject, _1: true, null, gameObject);
			m_pointDescComponent.ShowReturnBgImage(_1: false);
			m_pointDescComponent.EventOnClose += OnPointDescClose;
		}
		gameObject.SetActiveSafely(_1: false);
	}

	public override void Clear()
	{
		SetButtonClickListener("m_actionButton", null);
		SetButtonClickListener("m_normalButton", null);
		SetButtonClickListener("m_challengeButton", null);
		SetButtonClickListener("m_difficultButton", null);
		if (m_pointDescComponent != null)
		{
			m_pointDescComponent.EventOnClose -= OnPointDescClose;
		}
		base.Clear();
	}

	public void UpdateInfo(TaiWuUnrealSeaNodeViewData _1)
	{
		m_nodeData = _1;
		m_currentLevelId = ((_1 != null && _1.IsBattle) ? _1.GetShowLevelId() : 0);
		UpdateLevelDetail(m_currentLevelId);
	}

	public bool AttachToChapterItem(TaiWuBattleChapterItemUIController _1)
	{
		if (m_rectTransform == null || _1 == null || _1.RectTransform == null)
		{
			return false;
		}
		_1.RectTransform.SetAsLastSibling();
		if (m_rectTransform.parent != _1.InfoDummy)
		{
			m_rectTransform.SetParent(_1.InfoDummy, worldPositionStays: false);
			m_rectTransform.anchoredPosition = Vector2.zero;
		}
		return true;
	}

	public void PlayShow()
	{
		gameObject.SetActiveSafely(_1: true);
		if (m_pointDescComponent != null)
		{
			m_pointDescComponent.ShowReturnBgImage(_1: true);
		}
		if (m_stateController != null && m_stateController.GetUIStateDescByName("Show") != null)
		{
			m_stateController.SetToUIStateExtra("Show");
		}
	}

	public void PlayHide()
	{
		if (m_pointDescComponent != null)
		{
			m_pointDescComponent.ShowReturnBgImage(_1: false);
		}
		if (m_stateController != null && m_stateController.GetUIStateDescByName("Close") != null)
		{
			m_stateController.SetToUIStateExtra("Close", _1: false, _1: true, OnCloseStateFinished);
		}
		else
		{
			gameObject.SetActiveSafely(_1: false);
		}
	}

	private void UpdateActionButton(ConfigDataUnrealSeaLevelInfo _1)
	{
		bool flag = m_nodeData != null && m_nodeData.IsBattle && _1 != null;
		if (m_actionButton != null)
		{
			m_actionButton.gameObject.SetActiveSafely(flag);
		}
		if (m_actionCostText != null)
		{
			m_actionCostText.text = (flag ? GetEnergyText(_1) : string.Empty);
		}
	}

	private void OnCloseStateFinished(bool _1)
	{
		gameObject.SetActiveSafely(_1: false);
	}

	private void InitRewardItems()
	{
		AddRewardItem(m_rewardItem1, m_rewardItemDummy1);
		AddRewardItem(m_rewardItem2, m_rewardItemDummy2);
		AddRewardItem(m_rewardItem3, m_rewardItemDummy3);
	}

	private void AddRewardItem(CommonUIStateController _1, GameObject _1)
	{
		if (!(_1 == null) && !(_1 == null))
		{
			m_rewardItems.Add(new RewardItemRuntimeData(_1, _1));
		}
	}

	private void UpdateLevelDetail(int _1)
	{
		m_currentLevelId = _1;
		ConfigDataUnrealSeaLevelInfo levelInfo = GetLevelInfo(_1);
		UpdateTopGroup(levelInfo);
		UpdateRewardItems(levelInfo);
		UpdateActionButton(levelInfo);
	}

	private void UpdateTopGroup(ConfigDataUnrealSeaLevelInfo _1)
	{
		bool flag = m_nodeData != null && m_nodeData.IsBattle && m_nodeData.LevelIdList.Count > 1 && m_nodeData.IsCompleteFirstLevel();
		if (m_topGroupRoot != null)
		{
			m_topGroupRoot.SetActiveSafely(flag);
		}
		if (!flag)
		{
			UpdateLevelText(_1, _1: false);
			return;
		}
		int levelIdByShowType = GetLevelIdByShowType(UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Scenario);
		int levelIdByShowType2 = GetLevelIdByShowType(UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Hard);
		int levelIdByShowType3 = GetLevelIdByShowType(UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Difficult);
		bool flag2 = _1 != null && _1.ShowType == UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Scenario;
		bool flag3 = _1 != null && _1.ShowType == UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Hard;
		bool flag4 = _1 != null && _1.ShowType == UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Difficult;
		m_normalButton.SetActiveSafely(levelIdByShowType > 0);
		m_challengeButton.SetActiveSafely(levelIdByShowType2 > 0);
		m_difficultButton.SetActiveSafely(levelIdByShowType3 > 0);
		if (levelIdByShowType > 0)
		{
			SetButtonSelectState(m_normalButton, flag2);
		}
		if (levelIdByShowType2 > 0)
		{
			SetButtonSelectState(m_challengeButton, flag3);
		}
		if (levelIdByShowType3 > 0)
		{
			SetButtonSelectState(m_difficultButton, flag4);
		}
		UpdateLevelText(_1, _1 != null && _1.ShowType != UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Scenario);
	}

	private void UpdateLevelText(ConfigDataUnrealSeaLevelInfo _1, bool _1)
	{
		if (!(m_levelValueText == null))
		{
			m_levelValueText.gameObject.SetActiveSafely(_1);
			if (!_1)
			{
				m_levelValueText.text = string.Empty;
				return;
			}
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ((_1 != null) ? ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1.BattleSceneId) : null);
			m_levelValueText.text = ((configDataBattleSceneInfo != null) ? configDataBattleSceneInfo.DefaultNpcLevel.ToString() : string.Empty);
		}
	}

	private void UpdateRewardItems(ConfigDataUnrealSeaLevelInfo _1)
	{
		List<BagItem> _2 = null;
		if (_1 != null && _1.FirstRewardDropId > 0)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(_1.FirstRewardDropId, out _2);
		}
		bool flag = IsLevelComplete(_1);
		int num = _2?.Count ?? 0;
		for (int i = 0; i < m_rewardItems.Count; i++)
		{
			bool flag2 = i < num;
			UpdateRewardItem(m_rewardItems.get_Item(i), flag2 ? _2.get_Item(i) : null, flag2, flag);
		}
	}

	private void UpdateRewardItem(RewardItemRuntimeData _1, BagItem _1, bool _1, bool _1)
	{
		if (_1 == null || _1.StateController == null)
		{
			return;
		}
		if (!_1)
		{
			TaiWuUnrealSeaUIUtility.SetState(_1.StateController, "Empty");
			if (_1.ItemIconController != null)
			{
				_1.ItemIconController.gameObject.SetActiveSafely(_1: false);
			}
			return;
		}
		if (_1.ItemIconController == null)
		{
			_1.ItemIconController = CommonItemIconUIController.CreateItemIcon(_1.ItemDummy.transform, _1, true, true);
		}
		else
		{
			_1.ItemIconController.gameObject.SetActiveSafely(_1: true);
			_1.ItemIconController.SetItemInfo(_1);
		}
		TaiWuUnrealSeaUIUtility.SetState(_1.StateController, _1 ? "Got" : "Normal");
	}

	private static string GetEnergyText(ConfigDataUnrealSeaLevelInfo _1)
	{
		if (_1 == null)
		{
			return string.Empty;
		}
		if (!IsLevelComplete(_1))
		{
			return _1.FirstEnergySuccess.ToString();
		}
		return "0";
	}

	private void OnActionButtonClick(UIControllerBase _1)
	{
		if (m_nodeData != null && m_nodeData.IsBattle && m_currentLevelId > 0)
		{
			EventOnBattleButtonClick?.Invoke(m_nodeData, m_currentLevelId);
		}
	}

	private void OnNormalButtonClick(UIControllerBase _1)
	{
		SelectLevelByShowType(UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Scenario);
	}

	private void OnChallengeButtonClick(UIControllerBase _1)
	{
		SelectLevelByShowType(UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Hard);
	}

	private void OnDifficultButtonClick(UIControllerBase _1)
	{
		SelectLevelByShowType(UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Difficult);
	}

	private void OnPointDescClose()
	{
		EventOnCloseClick?.Invoke();
	}

	private void SelectLevelByShowType(UnrealSeaLevelInfotShowType _1)
	{
		int levelIdByShowType = GetLevelIdByShowType(_1);
		if (levelIdByShowType > 0)
		{
			UpdateLevelDetail(levelIdByShowType);
		}
	}

	private int GetLevelIdByShowType(UnrealSeaLevelInfotShowType _1)
	{
		if (m_nodeData == null)
		{
			return 0;
		}
		List<int> levelIdList = m_nodeData.LevelIdList;
		for (int i = 0; i < levelIdList.Count; i++)
		{
			ConfigDataUnrealSeaLevelInfo levelInfo = GetLevelInfo(levelIdList.get_Item(i));
			if (levelInfo != null && levelInfo.ShowType == _1)
			{
				return levelInfo.ID;
			}
		}
		return 0;
	}

	private static ConfigDataUnrealSeaLevelInfo GetLevelInfo(int _1)
	{
		if (_1 <= 0)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(_1);
	}

	private static bool IsLevelComplete(ConfigDataUnrealSeaLevelInfo _1)
	{
		if (_1 != null && GameStaticVar.gamePlayer != null)
		{
			return GameStaticVar.gamePlayer._0024WTD(_1.ID);
		}
		return false;
	}

	private static void SetButtonSelectState(ButtonEx _1, bool _1)
	{
		if (!(_1 == null))
		{
			TaiWuUnrealSeaUIUtility.SetState(_1.GetComponent<CommonUIStateController>(), _1 ? "Select" : "Unselect");
		}
	}
}
