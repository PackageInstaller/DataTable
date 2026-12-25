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

		public RewardItemRuntimeData(CommonUIStateController p1, GameObject p2)
		{
			StateController = p1;
			ItemDummy = p2;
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
			m_pointDescComponent.SetGameObject(gameObject, p2: true, null, gameObject);
			m_pointDescComponent.ShowReturnBgImage(p1: false);
			m_pointDescComponent.EventOnClose += OnPointDescClose;
		}
		gameObject.SetActiveSafely(p2: false);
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

	public void UpdateInfo(TaiWuUnrealSeaNodeViewData p1)
	{
		m_nodeData = p1;
		m_currentLevelId = ((p1 != null && p1.IsBattle) ? p1.GetShowLevelId() : 0);
		UpdateLevelDetail(m_currentLevelId);
	}

	public bool AttachToChapterItem(TaiWuBattleChapterItemUIController p1)
	{
		if (m_rectTransform == null || p1 == null || p1.RectTransform == null)
		{
			return false;
		}
		p1.RectTransform.SetAsLastSibling();
		if (m_rectTransform.parent != p1.InfoDummy)
		{
			m_rectTransform.SetParent(p1.InfoDummy, worldPositionStays: false);
			m_rectTransform.anchoredPosition = Vector2.zero;
		}
		return true;
	}

	public void PlayShow()
	{
		gameObject.SetActiveSafely(p2: true);
		if (m_pointDescComponent != null)
		{
			m_pointDescComponent.ShowReturnBgImage(p1: true);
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
			m_pointDescComponent.ShowReturnBgImage(p1: false);
		}
		if (m_stateController != null && m_stateController.GetUIStateDescByName("Close") != null)
		{
			m_stateController.SetToUIStateExtra("Close", p2: false, p3: true, OnCloseStateFinished);
		}
		else
		{
			gameObject.SetActiveSafely(p2: false);
		}
	}

	private void UpdateActionButton(ConfigDataUnrealSeaLevelInfo p1)
	{
		bool flag = m_nodeData != null && m_nodeData.IsBattle && p1 != null;
		if (m_actionButton != null)
		{
			m_actionButton.gameObject.SetActiveSafely(flag);
		}
		if (m_actionCostText != null)
		{
			m_actionCostText.text = (flag ? GetEnergyText(p1) : string.Empty);
		}
	}

	private void OnCloseStateFinished(bool p1)
	{
		gameObject.SetActiveSafely(p2: false);
	}

	private void InitRewardItems()
	{
		AddRewardItem(m_rewardItem1, m_rewardItemDummy1);
		AddRewardItem(m_rewardItem2, m_rewardItemDummy2);
		AddRewardItem(m_rewardItem3, m_rewardItemDummy3);
	}

	private void AddRewardItem(CommonUIStateController p1, GameObject p2)
	{
		if (!(p1 == null) && !(p2 == null))
		{
			m_rewardItems.Add(new RewardItemRuntimeData(p1, p2));
		}
	}

	private void UpdateLevelDetail(int p1)
	{
		m_currentLevelId = p1;
		ConfigDataUnrealSeaLevelInfo levelInfo = GetLevelInfo(p1);
		UpdateTopGroup(levelInfo);
		UpdateRewardItems(levelInfo);
		UpdateActionButton(levelInfo);
	}

	private void UpdateTopGroup(ConfigDataUnrealSeaLevelInfo p1)
	{
		bool flag = m_nodeData != null && m_nodeData.IsBattle && m_nodeData.LevelIdList.Count > 1 && m_nodeData.IsCompleteFirstLevel();
		if (m_topGroupRoot != null)
		{
			m_topGroupRoot.SetActiveSafely(flag);
		}
		if (!flag)
		{
			UpdateLevelText(p1, p2: false);
			return;
		}
		int levelIdByShowType = GetLevelIdByShowType(UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Scenario);
		int levelIdByShowType2 = GetLevelIdByShowType(UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Hard);
		int levelIdByShowType3 = GetLevelIdByShowType(UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Difficult);
		bool p2 = p1 != null && p1.ShowType == UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Scenario;
		bool p3 = p1 != null && p1.ShowType == UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Hard;
		bool p4 = p1 != null && p1.ShowType == UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Difficult;
		m_normalButton.SetActiveSafely(levelIdByShowType > 0);
		m_challengeButton.SetActiveSafely(levelIdByShowType2 > 0);
		m_difficultButton.SetActiveSafely(levelIdByShowType3 > 0);
		if (levelIdByShowType > 0)
		{
			SetButtonSelectState(m_normalButton, p2);
		}
		if (levelIdByShowType2 > 0)
		{
			SetButtonSelectState(m_challengeButton, p3);
		}
		if (levelIdByShowType3 > 0)
		{
			SetButtonSelectState(m_difficultButton, p4);
		}
		UpdateLevelText(p1, p1 != null && p1.ShowType != UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Scenario);
	}

	private void UpdateLevelText(ConfigDataUnrealSeaLevelInfo p1, bool p2)
	{
		if (!(m_levelValueText == null))
		{
			m_levelValueText.gameObject.SetActiveSafely(p2);
			if (!p2)
			{
				m_levelValueText.text = string.Empty;
				return;
			}
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ((p1 != null) ? ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1.BattleSceneId) : null);
			m_levelValueText.text = ((configDataBattleSceneInfo != null) ? configDataBattleSceneInfo.DefaultNpcLevel.ToString() : string.Empty);
		}
	}

	private void UpdateRewardItems(ConfigDataUnrealSeaLevelInfo p1)
	{
		List<BagItem> p2 = null;
		if (p1 != null && p1.FirstRewardDropId > 0)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(p1.FirstRewardDropId, out p2);
		}
		bool p3 = IsLevelComplete(p1);
		int num = p2?.Count ?? 0;
		for (int i = 0; i < m_rewardItems.Count; i++)
		{
			bool flag = i < num;
			UpdateRewardItem(m_rewardItems.get_Item(i), flag ? p2.get_Item(i) : null, flag, p3);
		}
	}

	private void UpdateRewardItem(RewardItemRuntimeData p1, BagItem p2, bool p3, bool p4)
	{
		if (p1 == null || p1.StateController == null)
		{
			return;
		}
		if (!p3)
		{
			TaiWuUnrealSeaUIUtility.SetState(p1.StateController, "Empty");
			if (p1.ItemIconController != null)
			{
				p1.ItemIconController.gameObject.SetActiveSafely(p2: false);
			}
			return;
		}
		if (p1.ItemIconController == null)
		{
			p1.ItemIconController = CommonItemIconUIController.CreateItemIcon(p1.ItemDummy.transform, p2, p3: true, p4: true);
		}
		else
		{
			p1.ItemIconController.gameObject.SetActiveSafely(p2: true);
			p1.ItemIconController.SetItemInfo(p2);
		}
		TaiWuUnrealSeaUIUtility.SetState(p1.StateController, p4 ? "Got" : "Normal");
	}

	private static string GetEnergyText(ConfigDataUnrealSeaLevelInfo p1)
	{
		if (p1 == null)
		{
			return string.Empty;
		}
		if (!IsLevelComplete(p1))
		{
			return p1.FirstEnergySuccess.ToString();
		}
		return "0";
	}

	private void OnActionButtonClick(UIControllerBase p1)
	{
		if (m_nodeData != null && m_nodeData.IsBattle && m_currentLevelId > 0)
		{
			EventOnBattleButtonClick?.Invoke(m_nodeData, m_currentLevelId);
		}
	}

	private void OnNormalButtonClick(UIControllerBase p1)
	{
		SelectLevelByShowType(UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Scenario);
	}

	private void OnChallengeButtonClick(UIControllerBase p1)
	{
		SelectLevelByShowType(UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Hard);
	}

	private void OnDifficultButtonClick(UIControllerBase p1)
	{
		SelectLevelByShowType(UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Difficult);
	}

	private void OnPointDescClose()
	{
		EventOnCloseClick?.Invoke();
	}

	private void SelectLevelByShowType(UnrealSeaLevelInfotShowType p1)
	{
		int levelIdByShowType = GetLevelIdByShowType(p1);
		if (levelIdByShowType > 0)
		{
			UpdateLevelDetail(levelIdByShowType);
		}
	}

	private int GetLevelIdByShowType(UnrealSeaLevelInfotShowType p1)
	{
		if (m_nodeData == null)
		{
			return 0;
		}
		List<int> levelIdList = m_nodeData.LevelIdList;
		for (int i = 0; i < levelIdList.Count; i++)
		{
			ConfigDataUnrealSeaLevelInfo levelInfo = GetLevelInfo(levelIdList.get_Item(i));
			if (levelInfo != null && levelInfo.ShowType == p1)
			{
				return levelInfo.ID;
			}
		}
		return 0;
	}

	private static ConfigDataUnrealSeaLevelInfo GetLevelInfo(int p1)
	{
		if (p1 <= 0)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(p1);
	}

	private static bool IsLevelComplete(ConfigDataUnrealSeaLevelInfo p1)
	{
		if (p1 != null && GameStaticVar.gamePlayer != null)
		{
			return GameStaticVar.gamePlayer._0024qae(p1.ID);
		}
		return false;
	}

	private static void SetButtonSelectState(ButtonEx p1, bool p2)
	{
		if (!(p1 == null))
		{
			TaiWuUnrealSeaUIUtility.SetState(p1.GetComponent<CommonUIStateController>(), p2 ? "Select" : "Unselect");
		}
	}
}
