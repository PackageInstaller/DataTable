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
		ButtonEx[] array = (from buttonEx2 in m_togglesRoot.GetComponentsInChildren<ButtonEx>()
			where buttonEx2.name.StartsWith("Day")
			select buttonEx2).ToArray();
		int[] array2 = (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataAbysslChallengeLevelInfo()
			where keyValuePair.Value.ChallengeType == AbysslChallengeType.AbysslChallengeType_Normal
			select keyValuePair.Key).ToArray();
		m_normalLevelBtns = new Dictionary<int, ButtonEx>();
		m_normalLevelBtnSelectStates = new Dictionary<int, CommonUIStateController>();
		m_normalLevelBtnUnlockStates = new Dictionary<int, CommonUIStateController>();
		m_startTipTexts = new Dictionary<int, Text>();
		for (int num = 0; num < array.Length; num++)
		{
			ButtonEx buttonEx = array[num];
			if (num >= array2.Length)
			{
				buttonEx.SetActiveSafely(_1: false);
				continue;
			}
			int levelId = array2[num];
			buttonEx.SetActiveSafely(_1: true);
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

	protected override UnchartedDailyTrainItemUIController AddItemComponent(GameObject _1)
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

	public void UpdateView(SoulAbyssGroupInfo _1)
	{
		Singleton<UnchartedManager>.Instance.UpdateState(GameFunctionType.GameFunctionType_AbysslChallenge);
		RefreshLevelUnlockState();
		RefreshSelectLevel(_1);
		RefreshStartTimeTip(_1);
		RefreshMonsterInfo(_1);
		RefreshDamageAchievementList(_1);
		RefreshResourceGroup();
		RefreshSoulList(_1);
		RefreshSweepBtnState(_1);
		RefreshEquipSeparatorBtnState(_1.LevelConfig);
	}

	public void ShowSweepAddPanel(int _1, ItemType _1, int _1)
	{
		m_sweepPanelGo.SetActiveSafely(_1: true);
		m_sweepPanelCtrl.Show(_1, _1, _1);
	}

	public void CloseSweepAddPanel()
	{
		resourceGroupCtrl.UpdateCountText(CommonResourceGroupUIController.EType.AbyssSweepTimes);
		m_sweepPanelCtrl.OnClose();
	}

	private void RefreshSelectLevel(SoulAbyssGroupInfo _1)
	{
		foreach (KeyValuePair<int, CommonUIStateController> normalLevelBtnSelectState in m_normalLevelBtnSelectStates)
		{
			normalLevelBtnSelectState.Value.SetToUIStateExtra("Unselected");
		}
		if (_1.AbyssChangeLevel._0024HEE() == AbysslChallengeType.AbysslChallengeType_Normal && m_normalLevelBtnSelectStates.ContainsKey(_1.LevelId))
		{
			m_normalLevelBtnSelectStates.get_Item(_1.LevelId).SetToUIStateExtra("Selected");
		}
	}

	private void RefreshLevelUnlockState()
	{
		foreach (KeyValuePair<int, CommonUIStateController> normalLevelBtnUnlockState in m_normalLevelBtnUnlockStates)
		{
			bool flag = GameStaticVar.gamePlayer._0024tAD<IAbysslChallengeLevel>(normalLevelBtnUnlockState.Key)?._0024tEE() ?? false;
			normalLevelBtnUnlockState.Value.SetToUIStateExtra(flag ? "Normal" : "Gray");
		}
		m_hardLevelBtn.SetActiveSafely(_1: false);
	}

	private void RefreshStartTimeTip(SoulAbyssGroupInfo _1)
	{
		foreach (IAbysslChallengeLevel item in from abysslChallengeLevel in GameStaticVar.gamePlayer._0024TAD<IAbysslChallengeLevel>()
			where abysslChallengeLevel._0024HEE() == AbysslChallengeType.AbysslChallengeType_Normal
			select abysslChallengeLevel)
		{
			int key = item._0024iEE();
			if (m_startTipTexts.ContainsKey(key))
			{
				SetTipTextState(item);
			}
		}
		m_hardLevelStartTimeTip.SetActiveSafely(_1: false);
	}

	private void SetTipTextState(IAbysslChallengeLevel _1)
	{
		if (_1 == null)
		{
			return;
		}
		string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_SoulAbyssLevelStartTimeTip);
		int key = _1._0024iEE();
		TimeSpan timeSpan = _1._0024TEE() - GameStaticVar.playerContext.GetCurrServerTime();
		if (_1._0024HEE() == AbysslChallengeType.AbysslChallengeType_Normal)
		{
			if (m_startTipTexts.ContainsKey(key))
			{
				m_startTipTexts.get_Item(key).SetActiveSafely(_1: false);
				if (!_1._0024tEE())
				{
					m_startTipTexts.get_Item(key).SetActiveSafely(_1: true);
					string text = string.Format(format, Mathf.CeilToInt((float)timeSpan.TotalDays));
					m_startTipTexts.get_Item(key).SetTextSafely(text);
				}
			}
		}
		else
		{
			m_hardLevelStartTimeTip.SetActiveSafely(_1: false);
			if (!_1._0024tEE())
			{
				m_hardLevelStartTimeTip.SetActiveSafely(_1: true);
				string text2 = string.Format(format, Mathf.CeilToInt((float)timeSpan.TotalDays));
				m_hardLevelStartTimeTip.SetTextSafely(text2);
			}
		}
	}

	private void RefreshMonsterInfo(SoulAbyssGroupInfo _1)
	{
		if (m_monsterPropertyMapping.TryGetValue((int)_1.LevelConfig.MonsterSignActor.GetValueSafely(0, ActorSign.ActorSign_Unknow), out var value))
		{
			m_monsterTypeState.SetToUIStateExtra(value);
		}
		m_monsterName.SetTextSafely(_1.LevelConfig.Name);
		m_monsterLevel.SetTextSafely(_1.LevelConfig.MonsterLevel);
		m_actorWrap.SetActor(_1.LevelConfig.SpineCharId, EFlatActorRootType.SoulAbyss);
		if (m_challengeRemainTimer != null)
		{
			StopCoroutine(m_challengeRemainTimer);
		}
		m_affixItems.ClearItem();
		if (_1.AbyssChangeLevel._0024HEE() == AbysslChallengeType.AbysslChallengeType_Normal)
		{
			m_bossProperty.SetActiveSafely(_1: false);
			m_remainChallengeTimeGroup.SetActiveSafely(_1: false);
			return;
		}
		m_bossProperty.SetActiveSafely(_1: true);
		m_remainChallengeTimeGroup.SetActiveSafely(_1: true);
		foreach (int item in _1.AbyssChangeLevel._0024sEE())
		{
			SoulAbyssAffixItemController itemCtrl = m_affixItems.CreateItem();
			itemCtrl.FillItem(item);
			itemCtrl.ActionOnAffixBtnClick = (int num) =>
			{
				m_affixDescCtrl.Show(num, itemCtrl.transform);
			};
		}
		m_challengeRemainTimer = StartCoroutine(ChallengeRemainTimer(_1));
	}

	private IEnumerator ChallengeRemainTimer(SoulAbyssGroupInfo _1)
	{
		while (isActiveAndEnabled)
		{
			TimeSpan timeSpan = _1.AbyssChangeLevel._0024uEE() - GameStaticVar.playerContext.GetCurrServerTime();
			m_remainChallengeTime.SetTextSafely(UIUtility.TimeSpanToString(timeSpan));
			yield return new WaitSeconds(1f);
		}
		m_remainChallengeTime = null;
	}

	private void RefreshDamageAchievementList(SoulAbyssGroupInfo _1)
	{
		m_damageAchievementCtrl.FillItems(_1);
	}

	private void RefreshSoulList(SoulAbyssGroupInfo _1)
	{
		m_soulItems.ClearItem();
		if (_1.AbyssChangeLevel._0024HEE() == AbysslChallengeType.AbysslChallengeType_Hard)
		{
			m_rewardGroupGo.SetActiveSafely(_1: false);
			return;
		}
		m_rewardGroupGo.SetActiveSafely(_1: true);
		CommonLogicUtil.ConvertDropIdToBagItemBase(_1.LevelConfig.DropSoulGroupID, out var _2);
		foreach (BagItem item in _2)
		{
			m_soulItems.CreateItem().FillItem(item);
		}
		m_rewardSoulScroll.horizontalNormalizedPosition = 0f;
	}

	private void RefreshSweepBtnState(SoulAbyssGroupInfo _1)
	{
		if (_1.AbyssChangeLevel._0024HEE() == AbysslChallengeType.AbysslChallengeType_Hard)
		{
			m_sweepBtn.SetActiveSafely(_1: false);
			return;
		}
		m_sweepBtn.SetActiveSafely(_1: true);
		m_sweepEnergyText.SetTextSafely(_1.LevelConfig.SweepEnergy);
	}

	private void OnNormalChallengeBtnClick(int _1)
	{
		if (!m_normalLevelBtns.ContainsKey(_1))
		{
			Debug.LogError("Level id not in m_normalLevelBtns: " + _1);
			return;
		}
		IAbysslChallengeLevel abysslChallengeLevel = GameStaticVar.gamePlayer._0024tAD<IAbysslChallengeLevel>(_1);
		if (abysslChallengeLevel == null || !abysslChallengeLevel._0024tEE())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_NotOpenTime);
			return;
		}
		RefreshEquipSeparatorBtnState(abysslChallengeLevel._0024rEE());
		if (ActionOnLevelChange != null)
		{
			ActionOnLevelChange(abysslChallengeLevel._0024iEE());
		}
	}

	private void OnHardChallengeBtnClick()
	{
		IAbysslChallengeLevel abysslChallengeLevel = (from abysslChallengeLevel2 in GameStaticVar.gamePlayer._0024TAD<IAbysslChallengeLevel>()
			where abysslChallengeLevel2._0024HEE() == AbysslChallengeType.AbysslChallengeType_Hard
			select abysslChallengeLevel2).FirstOrDefault((IAbysslChallengeLevel abysslChallengeLevel2) => abysslChallengeLevel2._0024tEE());
		if (abysslChallengeLevel == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_NotOpenTime);
			return;
		}
		RefreshEquipSeparatorBtnState(abysslChallengeLevel._0024rEE());
		if (ActionOnLevelChange != null)
		{
			ActionOnLevelChange(abysslChallengeLevel._0024iEE());
		}
	}

	private void RefreshEquipSeparatorBtnState(ConfigDataAbysslChallengeLevelInfo _1)
	{
		if (_1 != null && !(null == m_equipSeparatorStateCtrl) && m_monsterPropertyMapping.TryGetValue((int)_1.MonsterSignActor.GetValueSafely(0, ActorSign.ActorSign_Unknow), out var value))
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

	private void OnExchangeSweepTicket(int _1)
	{
		if (ActionOnExchangeSweepTicket != null)
		{
			ActionOnExchangeSweepTicket(_1);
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
