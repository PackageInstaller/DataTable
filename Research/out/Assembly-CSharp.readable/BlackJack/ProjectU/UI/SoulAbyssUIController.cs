using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

internal class SoulAbyssUIController : UnchartedDailyUIController
{
	private Coroutine m_challengeRemainTimer;

	private SoulAbyssDamageAchievementController m_damageAchievementCtrl;

	private SoulAbyssSweepSupplementPanelController m_sweepPanelCtrl;

	private AffixDescController m_affixDescCtrl;

	private Dictionary<int, ButtonEx> m_normalLevelBtns;

	private Dictionary<int, CommonUIStateController> m_normalLevelBtnSelectStates;

	private Dictionary<int, CommonUIStateController> m_normalLevelBtnUnlockStates;

	private Dictionary<int, Text> m_startTipTexts;

	private UIItemList<SoulAbyssRewardItemController> m_soulItems = new UIItemList<SoulAbyssRewardItemController>();

	private UIItemList<SoulAbyssAffixItemController> m_affixItems = new UIItemList<SoulAbyssAffixItemController>();

	public Action<int> ActionOnLevelChange;

	public Action ActionOnRankBtnClicked;

	public Action ActionOnSweepBtnClicked;

	public Action ActionOnChallengeBtnClicked;

	public Action ActionOnSweepAddBtnClick;

	public Action<int> ActionOnExchangeSweepTicket;

	public Action ActionOnTicketItemClick;

	private static readonly Dictionary<int, string> m_monsterPropertyMapping = new Dictionary<int, string>(3)
	{
		{ 1, "Fire" },
		{ 2, "Ice" },
		{ 4, "Electric" },
		{ 8, "Light" },
		{ 16, "Dark" },
		{ 64, "Ghost" }
	};

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/DaysLeftPanel/Boss/ChangeState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_bossTypeStateCtrl;

	[AutoBind("./Root/MonsterDummy", AutoBindAttribute.InitState.NotInit, false)]
	private FlatActorWrap m_actorWrap;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_returnBtn;

	[AutoBind("./Root/PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_explainBtn;

	[AutoBind("./Root/PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	private CommonResourceGroupUIController m_resourceGroupCtrl;

	[AutoBind("./Root/DamagePanel", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_damagePanelGo;

	[AutoBind("./Root/LeftInfoPannel/Detail/RewardTitle", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rewardGroupGo;

	[AutoBind("./Root/LeftInfoPannel/Detail/RewardTitle/RewardScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_rewardSoulScroll;

	[AutoBind("./Root/LeftInfoPannel/Detail/RewardTitle/RewardScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rewardSoulRoot;

	[AutoBind("./Root/LeftInfoPannel/Detail/RewardTitle/RewardScrollView/Viewport/Content/ItemImage", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rewardSoulItemProto;

	[AutoBind("./Root/LeftInfoPannel/Detail/NameTitle/PropertyChangeState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_monsterTypeState;

	[AutoBind("./Root/LeftInfoPannel/Detail/NameTitle/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_monsterName;

	[AutoBind("./Root/LeftInfoPannel/Detail/LevelTitle/Text2", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_monsterLevel;

	[AutoBind("./Root/LeftInfoPannel/Detail/RecommandHeroTitle", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_bossProperty;

	[AutoBind("./Root/LeftInfoPannel/Detail/RecommandHeroTitle/RecommandHeroScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_affixItemRoot;

	[AutoBind("./Root/LeftInfoPannel/Detail/RecommandHeroTitle/RecommandHeroScrollView/Viewport/Content/Item1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_affixItemProto;

	[AutoBind("./Root/LeftInfoPannel/Detail/TimeTextGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_remainChallengeTimeGroup;

	[AutoBind("./Root/LeftInfoPannel/Detail/TimeTextGroup/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_remainChallengeTime;

	[AutoBind("./Root/RankButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_rankBtn;

	[AutoBind("./Root/SweepButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_sweepBtn;

	[AutoBind("./Root/PeiZhuangButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_equipSeparatorBtn;

	[AutoBind("./Root/PeiZhuangButton/IconState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_equipSeparatorStateCtrl;

	[AutoBind("./Root/RightBottomButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_challengeBtn;

	[AutoBind("./Root/DaysLeftPanel", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_togglesRoot;

	[AutoBind("./Root/DaysLeftPanel/Boss", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_hardLevelBtn;

	[AutoBind("./Root/DaysLeftPanel/Boss", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_hardLevelSelectState;

	[AutoBind("./Root/DaysLeftPanel/Boss/GhostChange", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_hardLevelUnlockState;

	[AutoBind("./Root/DaysLeftPanel/Boss/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_hardLevelStartTimeTip;

	[AutoBind("./Root/SweepButton/Energy/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_sweepEnergyText;

	[AutoBind("./SweepWindowPanel", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_sweepPanelGo;

	[AutoBind("./Root/DescPrefab", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_affixDescPanelGo;

	[AutoBind("./Root/MenuButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_mainButton;

	protected override GameObjectPool itemPool => null;

	protected override ScrollRect scroll => null;

	protected override CommonResourceGroupUIController resourceGroupCtrl => m_resourceGroupCtrl;

	protected override Button returnBtn => m_returnBtn;

	protected override Button explainBtn => m_explainBtn;

	protected override Button teamBtn => null;

	protected override Button quickBtn => null;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_damageAchievementCtrl = GameObjectUtility.AddControllerToGameObject<SoulAbyssDamageAchievementController>(m_damagePanelGo);
		m_sweepPanelCtrl = GameObjectUtility.AddControllerToGameObject<SoulAbyssSweepSupplementPanelController>(m_sweepPanelGo);
		m_affixDescCtrl = GameObjectUtility.AddControllerToGameObject<AffixDescController>(m_affixDescPanelGo);
		m_soulItems.Create(m_rewardSoulRoot, m_rewardSoulRoot.transform, m_rewardSoulItemProto, 4);
		m_affixItems.Create(m_affixItemRoot, m_affixItemRoot.transform, m_affixItemProto, 2);
		ButtonEx[] array = (from p1 in m_togglesRoot.GetComponentsInChildren<ButtonEx>()
			where p1.name.StartsWith("Day")
			select p1).ToArray();
		int[] array2 = (from p1 in ConfigDataLoader.Instance.GetAllConfigDataAbysslChallengeLevelInfo()
			where p1.Value.ChallengeType == AbysslChallengeType.AbysslChallengeType_Normal
			select p1.Key).ToArray();
		m_normalLevelBtns = new Dictionary<int, ButtonEx>();
		m_normalLevelBtnSelectStates = new Dictionary<int, CommonUIStateController>();
		m_normalLevelBtnUnlockStates = new Dictionary<int, CommonUIStateController>();
		m_startTipTexts = new Dictionary<int, Text>();
		for (int num = 0; num < array.Length; num++)
		{
			ButtonEx buttonEx = array[num];
			if (num >= array2.Length)
			{
				buttonEx.SetActiveSafely(p2: false);
				continue;
			}
			int levelId = array2[num];
			buttonEx.SetActiveSafely(p2: true);
			m_normalLevelBtns.Add(levelId, buttonEx);
			buttonEx.AddClickListener(() =>
			{
				OnNormalChallengeBtnClick(levelId);
			});
			Transform transform = buttonEx.transform.Find("Text");
			if (transform != null)
			{
				m_startTipTexts.Add(levelId, transform.GetComponent<Text>());
			}
			m_normalLevelBtnSelectStates.Add(levelId, buttonEx.GetComponent<CommonUIStateController>());
			CommonUIStateController component = buttonEx.transform.Find("StateChange").GetComponent<CommonUIStateController>();
			m_normalLevelBtnUnlockStates.Add(levelId, component);
		}
		m_hardLevelBtn.AddClickListener(OnHardChallengeBtnClick);
		m_rankBtn.AddClickListener(OnRankBtnClick);
		m_sweepBtn.AddClickListener(OnSweepBtnClick);
		m_challengeBtn.AddClickListener(OnChallengeBtnClick);
		resourceGroupCtrl.ActionOnSweepAddBtnClick = OnSweepTimesAddBtnClick;
		m_sweepPanelCtrl.ActionOnBuyOperation = OnExchangeSweepTicket;
		m_sweepPanelCtrl.ActionOnItemImgClick = OnTicketItemClick;
	}

	protected override UnchartedDailyTrainItemUIController AddItemComponent(GameObject p1)
	{
		return null;
	}

	public override void Clear()
	{
		if (m_challengeRemainTimer != null)
		{
			StopCoroutine(m_challengeRemainTimer);
		}
		base.Clear();
	}

	public void PlayShowAnim()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	public void UpdateView(SoulAbyssGroupInfo p1)
	{
		Singleton<UnchartedManager>.Instance.UpdateState(GameFunctionType.GameFunctionType_AbysslChallenge);
		RefreshLevelUnlockState();
		RefreshSelectLevel(p1);
		RefreshStartTimeTip(p1);
		RefreshMonsterInfo(p1);
		RefreshDamageAchievementList(p1);
		RefreshResourceGroup();
		RefreshSoulList(p1);
		RefreshSweepBtnState(p1);
		RefreshEquipSeparatorBtnState(p1.LevelConfig);
	}

	public void ShowSweepAddPanel(int p1, ItemType p2, int p3)
	{
		m_sweepPanelGo.SetActiveSafely(p2: true);
		m_sweepPanelCtrl.Show(p1, p2, p3);
	}

	public void CloseSweepAddPanel()
	{
		resourceGroupCtrl.UpdateCountText(CommonResourceGroupUIController.EType.AbyssSweepTimes);
		m_sweepPanelCtrl.OnClose();
	}

	private void RefreshSelectLevel(SoulAbyssGroupInfo p1)
	{
		foreach (KeyValuePair<int, CommonUIStateController> normalLevelBtnSelectState in m_normalLevelBtnSelectStates)
		{
			normalLevelBtnSelectState.Value.SetToUIStateExtra("Unselected");
		}
		if (p1.AbyssChangeLevel._0024PnE() == AbysslChallengeType.AbysslChallengeType_Normal && m_normalLevelBtnSelectStates.ContainsKey(p1.LevelId))
		{
			m_normalLevelBtnSelectStates.get_Item(p1.LevelId).SetToUIStateExtra("Selected");
		}
	}

	private void RefreshLevelUnlockState()
	{
		foreach (KeyValuePair<int, CommonUIStateController> normalLevelBtnUnlockState in m_normalLevelBtnUnlockStates)
		{
			bool flag = GameStaticVar.gamePlayer._0024TGD<IAbysslChallengeLevel>(normalLevelBtnUnlockState.Key)?._0024bNE() ?? false;
			normalLevelBtnUnlockState.Value.SetToUIStateExtra(flag ? "Normal" : "Gray");
		}
		m_hardLevelBtn.SetActiveSafely(p2: false);
	}

	private void RefreshStartTimeTip(SoulAbyssGroupInfo p1)
	{
		foreach (IAbysslChallengeLevel item in from abysslChallengeLevel in GameStaticVar.gamePlayer._0024uGD<IAbysslChallengeLevel>()
			where abysslChallengeLevel._0024PnE() == AbysslChallengeType.AbysslChallengeType_Normal
			select abysslChallengeLevel)
		{
			int key = item._0024qnE();
			if (m_startTipTexts.ContainsKey(key))
			{
				SetTipTextState(item);
			}
		}
		m_hardLevelStartTimeTip.SetActiveSafely(p2: false);
	}

	private void SetTipTextState(IAbysslChallengeLevel p1)
	{
		if (p1 == null)
		{
			return;
		}
		string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulAbyssLevelStartTimeTip);
		int key = p1._0024qnE();
		TimeSpan timeSpan = p1._0024BNE() - GameStaticVar.playerContext.GetCurrServerTime();
		if (p1._0024PnE() == AbysslChallengeType.AbysslChallengeType_Normal)
		{
			if (m_startTipTexts.ContainsKey(key))
			{
				m_startTipTexts.get_Item(key).SetActiveSafely(p2: false);
				if (!p1._0024bNE())
				{
					m_startTipTexts.get_Item(key).SetActiveSafely(p2: true);
					string p2 = string.Format(format, Mathf.CeilToInt((float)timeSpan.TotalDays));
					m_startTipTexts.get_Item(key).SetTextSafely(p2);
				}
			}
		}
		else
		{
			m_hardLevelStartTimeTip.SetActiveSafely(p2: false);
			if (!p1._0024bNE())
			{
				m_hardLevelStartTimeTip.SetActiveSafely(p2: true);
				string p3 = string.Format(format, Mathf.CeilToInt((float)timeSpan.TotalDays));
				m_hardLevelStartTimeTip.SetTextSafely(p3);
			}
		}
	}

	private void RefreshMonsterInfo(SoulAbyssGroupInfo p1)
	{
		if (m_monsterPropertyMapping.TryGetValue((int)p1.LevelConfig.MonsterSignActor.GetValueSafely(0, ActorSign.ActorSign_Unknow), out var value))
		{
			m_monsterTypeState.SetToUIStateExtra(value);
		}
		m_monsterName.SetTextSafely(p1.LevelConfig.Name);
		m_monsterLevel.SetTextSafely(p1.LevelConfig.MonsterLevel);
		m_actorWrap.SetActor(p1.LevelConfig.SpineCharId, EFlatActorRootType.SoulAbyss);
		if (m_challengeRemainTimer != null)
		{
			StopCoroutine(m_challengeRemainTimer);
		}
		m_affixItems.ClearItem();
		if (p1.AbyssChangeLevel._0024PnE() == AbysslChallengeType.AbysslChallengeType_Normal)
		{
			m_bossProperty.SetActiveSafely(p2: false);
			m_remainChallengeTimeGroup.SetActiveSafely(p2: false);
			return;
		}
		m_bossProperty.SetActiveSafely(p2: true);
		m_remainChallengeTimeGroup.SetActiveSafely(p2: true);
		foreach (int item in p1.AbyssChangeLevel._0024aNE())
		{
			SoulAbyssAffixItemController itemCtrl = m_affixItems.CreateItem();
			itemCtrl.FillItem(item);
			itemCtrl.ActionOnAffixBtnClick = (int p2) =>
			{
				m_affixDescCtrl.Show(p2, itemCtrl.transform);
			};
		}
		m_challengeRemainTimer = StartCoroutine(ChallengeRemainTimer(p1));
	}

	private IEnumerator ChallengeRemainTimer(SoulAbyssGroupInfo p1)
	{
		while (isActiveAndEnabled)
		{
			TimeSpan p2 = p1.AbyssChangeLevel._0024cNE() - GameStaticVar.playerContext.GetCurrServerTime();
			m_remainChallengeTime.SetTextSafely(UIUtility.TimeSpanToString(p2));
			yield return new WaitSeconds(1f);
		}
		m_remainChallengeTime = null;
	}

	private void RefreshDamageAchievementList(SoulAbyssGroupInfo p1)
	{
		m_damageAchievementCtrl.FillItems(p1);
	}

	private void RefreshSoulList(SoulAbyssGroupInfo p1)
	{
		m_soulItems.ClearItem();
		if (p1.AbyssChangeLevel._0024PnE() == AbysslChallengeType.AbysslChallengeType_Hard)
		{
			m_rewardGroupGo.SetActiveSafely(p2: false);
			return;
		}
		m_rewardGroupGo.SetActiveSafely(p2: true);
		CommonLogicUtil.ConvertDropIdToBagItemBase(p1.LevelConfig.DropSoulGroupID, out var p2);
		foreach (BagItem item in p2)
		{
			m_soulItems.CreateItem().FillItem(item);
		}
		m_rewardSoulScroll.horizontalNormalizedPosition = 0f;
	}

	private void RefreshSweepBtnState(SoulAbyssGroupInfo p1)
	{
		if (p1.AbyssChangeLevel._0024PnE() == AbysslChallengeType.AbysslChallengeType_Hard)
		{
			m_sweepBtn.SetActiveSafely(p2: false);
			return;
		}
		m_sweepBtn.SetActiveSafely(p2: true);
		m_sweepEnergyText.SetTextSafely(p1.LevelConfig.SweepEnergy);
	}

	private void OnNormalChallengeBtnClick(int p1)
	{
		if (!m_normalLevelBtns.ContainsKey(p1))
		{
			Debug.LogError("Level id not in m_normalLevelBtns: " + p1);
			return;
		}
		IAbysslChallengeLevel abysslChallengeLevel = GameStaticVar.gamePlayer._0024TGD<IAbysslChallengeLevel>(p1);
		if (abysslChallengeLevel == null || !abysslChallengeLevel._0024bNE())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_NotOpenTime);
			return;
		}
		RefreshEquipSeparatorBtnState(abysslChallengeLevel._0024znE());
		if (ActionOnLevelChange != null)
		{
			ActionOnLevelChange(abysslChallengeLevel._0024qnE());
		}
	}

	private void OnHardChallengeBtnClick()
	{
		IAbysslChallengeLevel abysslChallengeLevel = (from p1 in GameStaticVar.gamePlayer._0024uGD<IAbysslChallengeLevel>()
			where p1._0024PnE() == AbysslChallengeType.AbysslChallengeType_Hard
			select p1).FirstOrDefault((IAbysslChallengeLevel p1) => p1._0024bNE());
		if (abysslChallengeLevel == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_NotOpenTime);
			return;
		}
		RefreshEquipSeparatorBtnState(abysslChallengeLevel._0024znE());
		if (ActionOnLevelChange != null)
		{
			ActionOnLevelChange(abysslChallengeLevel._0024qnE());
		}
	}

	private void RefreshEquipSeparatorBtnState(ConfigDataAbysslChallengeLevelInfo p1)
	{
		if (p1 != null && !(null == m_equipSeparatorStateCtrl) && m_monsterPropertyMapping.TryGetValue((int)p1.MonsterSignActor.GetValueSafely(0, ActorSign.ActorSign_Unknow), out var value))
		{
			m_equipSeparatorStateCtrl.SetToUIStateExtra(value);
		}
	}

	private void OnRankBtnClick()
	{
		if (ActionOnRankBtnClicked != null)
		{
			ActionOnRankBtnClicked();
		}
	}

	private void OnSweepBtnClick()
	{
		if (ActionOnSweepBtnClicked != null)
		{
			ActionOnSweepBtnClicked();
		}
	}

	private void OnChallengeBtnClick()
	{
		if (ActionOnChallengeBtnClicked != null)
		{
			ActionOnChallengeBtnClicked();
		}
	}

	private void OnSweepTimesAddBtnClick()
	{
		if (ActionOnSweepAddBtnClick != null)
		{
			ActionOnSweepAddBtnClick();
		}
	}

	private void OnExchangeSweepTicket(int p1)
	{
		if (ActionOnExchangeSweepTicket != null)
		{
			ActionOnExchangeSweepTicket(p1);
		}
	}

	private void OnTicketItemClick()
	{
		if (ActionOnTicketItemClick != null)
		{
			ActionOnTicketItemClick();
		}
	}
}
