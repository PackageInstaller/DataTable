using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleAttackUIController : UIControllerBase
{
	private ulong m_guildId;

	private int m_breakDefIndexFromBattle;

	private List<GuildBattleDefFormationSimpleInfo> m_formationInfoList;

	private List<CommonItemIconUIController> m_rewardList = new List<CommonItemIconUIController>();

	private const string DefendItemPoolName = "GuildBattleAttackItem";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Detail/ItemGroup/ItemDummyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardRoot;

	[AutoBind("./Detail/TeamEditPanel/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Detail/TeamEditPanel/InfoGroup/AmoutGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText;

	[AutoBind("./Detail/TeamEditPanel/InfoGroup/IconGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sweepCoinTxt;

	[AutoBind("./Detail/TeamEditPanel/InfoGroup/IconGroup/ItemImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_sweepCoinImage;

	[AutoBind("./Detail/DefenseLeftGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftDefendCountText;

	[AutoBind("./Detail/ScoreGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_totalDistanceText;

	[AutoBind("./Detail/ScoreGroup/DescButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_totalDistanceDescButton;

	[AutoBind("./Component/DisatanceDescUIPrefab/ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_totalDistanceDescCloseButton;

	[AutoBind("./Component/DisatanceDescUIPrefab/Detail/Group1/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_totalDistanceDescText;

	[AutoBind("./Component/DisatanceDescUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_distanceDescPanelCtrl;

	[AutoBind("./Detail/Prefab/AttackItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_defendItem;

	[AutoBind("./Detail/HeroGroupScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./Detail/HeroGroupScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollRect;

	[AutoBind("./Detail/BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_fightButton;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./BlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBGButton;

	[AutoBind("./Detail/RefreshButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_refreshButton;

	public int SelectedIndex { get; set; }

	public event Action<int> EventOnDefendItemClick;

	public event Action EventOnPlayBackButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), transform);
		PrefabControllerCreater.CreateAllControllers(gameObject);
		gameObject.SetActiveSafely(_1: false);
		foreach (GameObject child in m_rewardRoot.GetChildren())
		{
			CommonItemIconUIController component = GameObjectInstanteUtil.Instantiate(gameObject, child.transform).GetComponent<CommonItemIconUIController>();
			component.RegisterDefaultItemClick();
			m_rewardList.Add(component);
		}
		m_defendItem.SetActiveSafely(_1: false);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_defendItem);
		GameObjectUtility.AddControllerToGameObject<GuildBattleDefendInfoUIController>(m_defendItem);
		m_easyObjectPool.GetPoolInfoByName("GuildBattleAttackItem").prefab = m_defendItem;
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
		m_totalDistanceDescText.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildBattleAttackDistanceDescTip);
		m_distanceDescPanelCtrl.SetToUIStateExtra("Close", true);
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (!("GuildBattleAttackItem" != _1))
		{
			GuildBattleDefendInfoUIController component = _1.GetComponent<GuildBattleDefendInfoUIController>();
			component.Init();
			component.RegisterItemNeedFillEvent(OnRewardItemFill);
			component.EventOnClick += OnDefendItemClick;
			component.EventOnPlayBackButtonClick += OnPlayButtonClick;
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void ShowOrHideDistanceDescPanel()
	{
		m_distanceDescPanelCtrl.SetToUIStateExtra((!m_totalDistanceDescCloseButton.gameObject.activeSelf) ? "Show" : "Close");
	}

	public void UpdatePanel(int _1, ulong _1, List<GuildBattleDefFormationSimpleInfo> _1, List<ItemInfo> _1, int _1 = -1, bool _1 = false, bool _1 = false)
	{
		m_guildId = _1;
		m_breakDefIndexFromBattle = _1;
		m_formationInfoList = _1;
		SelectedIndex = _1;
		GuildBattleEntityGroupInfo.EntitySummary guildBattleEntitySummaryInfo = GuildBattleUtil.GetGuildBattleEntitySummaryInfo(_1);
		ConfigDataGuildBattleDefFormationIndexInfo configDataGuildBattleDefFormationIndexInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattleDefFormationIndexInfo(_1);
		m_titleText.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildBattleAttackTitle), guildBattleEntitySummaryInfo.GuildInfo.GuildName);
		m_scoreText.text = ((configDataGuildBattleDefFormationIndexInfo != null) ? configDataGuildBattleDefFormationIndexInfo.SuccessScore.ToString() : "0");
		m_sweepCoinTxt.text = ((configDataGuildBattleDefFormationIndexInfo != null) ? configDataGuildBattleDefFormationIndexInfo.SuccessAddSweepCount.ToString() : "0");
		m_sweepCoinImage.sprite = AssetUtility.GetSprite(GuildBattleUtil.GetSweepCoinIconPath());
		m_leftDefendCountText.text = $"{GuildBattleUtil.GetLeftDefCount(_1)}/{m_formationInfoList.Count}";
		m_totalDistanceText.text = GetLeftTotalDistance().ToString();
		for (int i = 0; i < m_rewardList.Count; i++)
		{
			if (i < _1.Count)
			{
				m_rewardList.get_Item(i).SetActiveSafely(_1: true);
				m_rewardList.get_Item(i).SetItemInfo(_1.get_Item(i));
			}
			else
			{
				m_rewardList.get_Item(i).SetActiveSafely(_1: false);
			}
		}
		if (_1 | _1)
		{
			RefreshScrollView(_1);
		}
	}

	private int GetLeftTotalDistance()
	{
		Dictionary<int, ConfigDataGuildBattleDefFormationIndexInfo> allConfigDataGuildBattleDefFormationIndexInfo = ConfigDataLoader.Instance.GetAllConfigDataGuildBattleDefFormationIndexInfo();
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataGuildBattleDefFormationIndexInfo> item in allConfigDataGuildBattleDefFormationIndexInfo)
		{
			if (item.Value.ID >= SelectedIndex)
			{
				num += item.Value.Distance;
			}
		}
		return num;
	}

	private void RefreshScrollView(bool _1)
	{
		m_scrollRect.totalCount = m_formationInfoList.Count;
		m_scrollRect.RefillCells(_1 ? GetStartIndex() : m_scrollRect.StartItemIndex, _1);
	}

	public void ShowItemBreakAni(int _1)
	{
		GuildBattleDefendInfoUIController[] componentsInChildren = m_scrollRect.content.GetComponentsInChildren<GuildBattleDefendInfoUIController>();
		foreach (GuildBattleDefendInfoUIController guildBattleDefendInfoUIController in componentsInChildren)
		{
			if (guildBattleDefendInfoUIController.Index == _1)
			{
				guildBattleDefendInfoUIController.ShowBreakAni();
			}
		}
	}

	private int GetStartIndex()
	{
		if (m_breakDefIndexFromBattle >= 0)
		{
			return m_breakDefIndexFromBattle;
		}
		int attackIdx = GuildBattleUtil.GetGuildBattleAttackIndexInfo(m_guildId).AttackIdx;
		if (attackIdx >= m_formationInfoList.Count)
		{
			return m_formationInfoList.Count - 1;
		}
		return attackIdx;
	}

	private void OnRewardItemFill(UIControllerBase _1)
	{
		GuildBattleDefendInfoUIController guildBattleDefendInfoUIController = _1 as GuildBattleDefendInfoUIController;
		if (!(guildBattleDefendInfoUIController == null))
		{
			guildBattleDefendInfoUIController.UpdateItem(guildBattleDefendInfoUIController.Index, m_guildId, m_formationInfoList.get_Item(guildBattleDefendInfoUIController.Index), m_breakDefIndexFromBattle == guildBattleDefendInfoUIController.Index);
			if (m_breakDefIndexFromBattle == guildBattleDefendInfoUIController.Index)
			{
				m_breakDefIndexFromBattle = -1;
			}
		}
	}

	private void OnDefendItemClick(int _1)
	{
		if (EventOnDefendItemClick != null)
		{
			EventOnDefendItemClick(_1);
		}
	}

	private void OnPlayButtonClick()
	{
		if (EventOnPlayBackButtonClick != null)
		{
			EventOnPlayBackButtonClick();
		}
	}
}
