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

public class NewBossChallengeUIController : UIControllerBase
{
	public enum ChallengeUIType
	{
		None,
		Normal,
		Challenge
	}

	public ConfigDataBossChallengeExEntryInfo m_cfg;

	public List<BossChallengeExLevelInfo> m_expLevelInfos = new List<BossChallengeExLevelInfo>();

	public NewBossChallengeItemUIController m_curBossItemCtrl;

	private GameObjectPool<NewBossChallengeItemUIController> m_levelItemPool = new GameObjectPool<NewBossChallengeItemUIController>();

	private GameObjectPool<NewChallengeAffixItemUIController> m_bufItemPool = new GameObjectPool<NewChallengeAffixItemUIController>();

	public CommonCurrencyItemsUIController m_commonCurrencyCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./LeftRoot/ScrollRect", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[AutoBind("./LeftRoot/ScrollRect/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./LeftRoot/ScrollRect/ViewPort/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_item;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./SkillDescDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillDescDummy;

	[AutoBind("./DownButtonGroup/FightButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_fightButton;

	[AutoBind("./DownButtonGroup/FightButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_fightCtrl;

	[AutoBind("./DownButtonGroup/SweepButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_sweepButton;

	[AutoBind("./ButtonGroup/PeiZhuangButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_equipButton;

	[AutoBind("./ButtonGroup/PeiZhuangButton/TagImage", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_equipTag;

	[AutoBind("./ButtonGroup/ButtonGroup1/Grades", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_curGrades;

	[AutoBind("./ButtonGroup/ButtonGroup1/Grades/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_curTurnNum;

	[AutoBind("./ButtonGroup/ButtonGroup1/Grades/TextNum2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_curHardLevel;

	[AutoBind("./ButtonGroup/ButtonGroup1/BestGrades/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bestTurnNum;

	[AutoBind("./ButtonGroup/ButtonGroup1/BestGrades/TextNum2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bestHardLevel;

	[AutoBind("./ButtonGroup/ButtonGroup1/BestGrades", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bestGrades;

	[AutoBind("./ButtonGroup/ButtonGroup2/AchievementButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_achievementButton;

	[AutoBind("./ButtonGroup/ButtonGroup2/RuleButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_ruleButton;

	[AutoBind("./ButtonGroup/ButtonGroup2/StoreButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_storeButton;

	[AutoBind("./ButtonGroup/ButtonGroup2/BianduiButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_teamEditButton;

	[AutoBind("./DownGroup/Image/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bossText;

	[AutoBind("./DownGroup/Image/Level/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelNum;

	[AutoBind("./DownGroup/Image/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyDummy;

	[AutoBind("./DownGroup/SwitchButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_switchCtrl;

	[AutoBind("./DownGroup/ChallengeButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_challengeBtn;

	[AutoBind("./DownGroup/NormalButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_normalButton;

	[AutoBind("./DescPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_descPrefab;

	[AutoBind("./DescPrefab/Group1/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./DescPrefab/Group1/DetailText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_detailText;

	[AutoBind("./DescPrefab/ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_clickArea;

	[AutoBind("./PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainButton;

	[AutoBind("./CloseButton/MainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_mainButton;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerCurrency;

	[AutoBind("./DownGroup/Group1/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propGroup;

	[AutoBind("./DownGroup/Group1/ScrollView/Viewport/Content/BaopoItem", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_baopoItem;

	[AutoBind("./MaskDown/TextTime1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_activityTimeTxt;

	[AutoBind("./MaskDown/TextTime2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_activityRewardTimeTxt;

	public BossChallengeExEntryInfo ChallengeEntryInfo { get; private set; }

	public Dictionary<int, BossChallengeExLevelInfo> ChallengeInfos => ChallengeEntryInfo.LevelInfos;

	public bool ChallengeUnlock
	{
		get
		{
			int challengeUnlockLevelID = m_cfg.ChallengeUnlockLevelID;
			BossChallengeExLevelInfo value = null;
			if (ChallengeInfos.TryGetValue(challengeUnlockLevelID, out value))
			{
				return value.State != BossChallengeExLevelSate.New;
			}
			return false;
		}
	}

	public BossChallengeExResultInfo BestResult
	{
		get
		{
			if (UIType == ChallengeUIType.Challenge)
			{
				return ChallengeEntryInfo.ChallengeBestResult;
			}
			return ChallengeEntryInfo.NormalBestResult;
		}
	}

	public ChallengeUIType UIType { get; private set; }

	public event Action<NewBossChallengeItemUIController> EventOnSelect;

	public event Action<NewBossChallengeItemUIController> EventOnReset;

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close"));
	}

	public void UpdateView(BossChallengeExEntryInfo p1, int p2, ChallengeUIType p3)
	{
		ChallengeEntryInfo = p1;
		if (p1 == null)
		{
			Debug.LogError("in NewBossChallengeUIController, get error !");
			return;
		}
		m_cfg = ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(ChallengeEntryInfo.Id);
		InitInfos(p2, p3);
		ShowList(p2);
		UpdateInfo();
	}

	public void CleanCache()
	{
		m_curBossItemCtrl = null;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_item.SetActiveSafely(p2: false);
		m_levelItemPool.Setup(m_item.gameObject, m_content);
		m_bufItemPool.Setup(m_baopoItem.gameObject, m_propGroup);
		m_baopoItem.SetActiveSafely(p2: false);
		m_clickArea.onClick.AddListener(() =>
		{
			m_descPrefab.SetActiveSafely(p2: false);
		});
		m_explainButton.onClick.AddListener(() =>
		{
			FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_BossChallengeExBattle);
		});
		m_commonCurrencyCtrl = GameObjectUtility.AddControllerToGameObject<CommonCurrencyItemsUIController>(m_playerCurrency);
		m_commonCurrencyCtrl.Init(3, null);
		if (null != m_activityTimeTxt)
		{
			m_activityTimeTxt.text = string.Empty;
		}
		if (null != m_activityRewardTimeTxt)
		{
			m_activityRewardTimeTxt.text = string.Empty;
		}
	}

	private void InitInfos(int p1, ChallengeUIType p2)
	{
		UIType = p2;
		if (p1 != 0 && ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(p1) != null)
		{
			ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(p1);
			UIType = ((!configDataBossChallengeExLevelInfo.IsChallengeLevel) ? ChallengeUIType.Normal : ChallengeUIType.Challenge);
		}
		else if (p2 == ChallengeUIType.None)
		{
			UIType = ((m_cfg.ChallengeUnlockLevelID != 0) ? ChallengeUIType.Normal : ChallengeUIType.Challenge);
		}
		m_expLevelInfos.Clear();
		foreach (KeyValuePair<int, BossChallengeExLevelInfo> challengeInfo in ChallengeInfos)
		{
			m_expLevelInfos.Add(challengeInfo.Value);
		}
		m_expLevelInfos.Sort(LevelSor);
	}

	private void ShowList(int p1)
	{
		m_levelItemPool.Deactive();
		bool flag = false;
		int num = 0;
		int p2 = 0;
		foreach (BossChallengeExLevelInfo expLevelInfo in m_expLevelInfos)
		{
			if ((UIType != ChallengeUIType.Challenge || m_cfg.LevelList.Contains(expLevelInfo.Id)) && (UIType != ChallengeUIType.Normal || m_cfg.NormalLevelList.Contains(expLevelInfo.Id)))
			{
				bool p3 = false;
				NewBossChallengeItemUIController newBossChallengeItemUIController = m_levelItemPool.Allocate(out p3);
				if (p3)
				{
					newBossChallengeItemUIController.EventOnSelect += OnSelectCb;
					newBossChallengeItemUIController.EventOnReset += OnResetCb;
				}
				newBossChallengeItemUIController.ShowItem(expLevelInfo);
				if (p1 != 0 && expLevelInfo.Id == p1)
				{
					m_curBossItemCtrl = newBossChallengeItemUIController;
					p2 = num;
					flag = true;
				}
				num++;
			}
		}
		if (m_curBossItemCtrl == null)
		{
			num = 0;
			foreach (NewBossChallengeItemUIController item in m_levelItemPool.GetList())
			{
				if (m_curBossItemCtrl == null && item.CanEnter)
				{
					m_curBossItemCtrl = item;
					p2 = num;
					flag = true;
				}
				num++;
			}
		}
		if (m_curBossItemCtrl == null)
		{
			m_curBossItemCtrl = m_levelItemPool.GetList().get_Item(m_levelItemPool.GetList().Count - 1);
		}
		if (m_curBossItemCtrl != null)
		{
			m_curBossItemCtrl.SetSelect(p1: true);
		}
		if (flag)
		{
			UIUtility.SetNormalizeOfScrollIndex(m_scrollRect, p2, num + 1);
		}
	}

	private int LevelSor(BossChallengeExLevelInfo p1, BossChallengeExLevelInfo p2)
	{
		return p2.Id - p1.Id;
	}

	private void UpdateInfo()
	{
		if (m_curBossItemCtrl == null || m_curBossItemCtrl.BossChallengeExConf == null)
		{
			Debug.LogError("in UpdateInfo, get conf error !");
			return;
		}
		UpdateBottom();
		UpdateRightUI();
		UpdateFightBtn();
		ShowCurrency();
		m_equipButton.SetActiveSafely(m_cfg.EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow);
		m_equipTag.SetActiveSafely(EquipSeparatorWrapper.IsKongfu(m_cfg.EquipSeparatorType));
		if (null != m_activityTimeTxt && string.IsNullOrEmpty(m_activityTimeTxt.text))
		{
			m_activityTimeTxt.text = OperateActivityUIUtil.GetTimeStrWithoutPrefix(m_cfg.StartTime, m_cfg.EndTime);
		}
		if (null != m_activityRewardTimeTxt && string.IsNullOrEmpty(m_activityRewardTimeTxt.text))
		{
			m_activityRewardTimeTxt.text = OperateActivityUIUtil.GetTimeStrWithoutPrefix(m_cfg.StartTime, m_cfg.AwardAcceptEndTime);
		}
	}

	private void UpdateBottom()
	{
		ConfigDataBossChallengeExLevelInfo bossChallengeExConf = m_curBossItemCtrl.BossChallengeExConf;
		m_bossText.text = bossChallengeExConf.Name;
		m_levelNum.text = bossChallengeExConf.Level.ToString();
		ShowBufGroup(bossChallengeExConf);
		ActorSignCareerCtrl.SetInfo(bossChallengeExConf.ShowMonsterId, m_propertyDummy);
		m_sweepButton.SetActiveSafely(UIType == ChallengeUIType.Normal);
		m_ruleButton.SetActiveSafely(UIType == ChallengeUIType.Challenge);
		m_storeButton.SetActiveSafely(UIType == ChallengeUIType.Normal);
		m_switchCtrl.SetActiveSafely(p2: false);
		m_normalButton.SetActiveSafely(p2: false);
		m_challengeBtn.SetActiveSafely(p2: false);
		int challengeUnlockLevelID = m_cfg.ChallengeUnlockLevelID;
		BossChallengeExLevelInfo value = null;
		bool flag = ChallengeInfos.TryGetValue(challengeUnlockLevelID, out value);
		if ((challengeUnlockLevelID != 0) & flag)
		{
			m_switchCtrl.SetToUIStateExtra((UIType == ChallengeUIType.Challenge) ? "Challenge" : "Normal");
			bool flag2 = value.State != BossChallengeExLevelSate.New;
			m_normalButton.GetComponent<CommonUIStateController>().SetToUIStateExtra((UIType == ChallengeUIType.Normal) ? "Normal" : "Gray");
			CommonUIStateController component = m_challengeBtn.GetComponent<CommonUIStateController>();
			string p;
			if (flag2)
			{
				p = ((UIType == ChallengeUIType.Challenge) ? "Normal" : "Gray");
			}
			else
			{
				p = "Lock";
			}
			component.SetToUIStateExtra(p);
		}
	}

	private void ShowCurrency()
	{
		m_commonCurrencyCtrl.SetActiveSafely(p2: false);
		if (UIType != ChallengeUIType.Normal)
		{
			return;
		}
		int storeID = m_cfg.StoreID;
		ExchangeStore exchangeStore = GameStaticVar.gamePlayer._0024Axd(storeID);
		List<int> list = new List<int>();
		if (exchangeStore.Conf != null)
		{
			foreach (ExchangeItemInfo item in exchangeStore.Conf.ItemCurrencyShow)
			{
				list.Add(item.ItemId);
			}
		}
		if (list.Count != 0)
		{
			m_commonCurrencyCtrl.SetActiveSafely(p2: true);
			m_commonCurrencyCtrl.RefreshItems(list);
		}
	}

	private void ShowBufGroup(ConfigDataBossChallengeExLevelInfo p1)
	{
		m_bufItemPool.Deactive();
		foreach (int affixId in p1.AffixIdList)
		{
			bool p2 = false;
			NewChallengeAffixItemUIController newChallengeAffixItemUIController = m_bufItemPool.Allocate(out p2);
			ConfigDataAffixInfo configDataAffixInfo = ConfigDataLoader.Instance.GetConfigDataAffixInfo(affixId);
			newChallengeAffixItemUIController.ShowView(configDataAffixInfo);
			if (p2)
			{
				newChallengeAffixItemUIController.OnClick += ItemOnOnClick;
			}
		}
	}

	private void ItemOnOnClick(NewChallengeAffixItemUIController p1)
	{
		m_descPrefab.SetToUIStateExtra("Show");
		ConfigDataAffixInfo affixInfoConf = p1.m_affixInfoConf;
		m_titleText.text = ConfigDataUtils._0024Shb(affixInfoConf.NameStrKey);
		m_detailText.text = ConfigDataUtils._0024Shb(affixInfoConf.DescStrKey);
	}

	private void UpdateRightUI()
	{
		int p = 0;
		int p2 = 0;
		GetCurMaxRoundAndDifficult(ref p, ref p2);
		m_curTurnNum.text = p.ToString();
		m_curHardLevel.text = p2.ToString();
		m_bestTurnNum.text = BestResult.ScoreInfo.RoundCount.ToString();
		m_bestHardLevel.text = BestResult.ScoreInfo.Difficulty.ToString();
		m_bestGrades.SetActiveSafely(UIType == ChallengeUIType.Challenge);
		m_curGrades.SetActiveSafely(UIType == ChallengeUIType.Challenge);
	}

	private void GetCurMaxRoundAndDifficult(ref int p1, ref int p2)
	{
		p1 = 0;
		p2 = 0;
		foreach (KeyValuePair<int, BossChallengeExLevelInfo> challengeInfo in ChallengeInfos)
		{
			if ((!challengeInfo.Value.ConfExLevelInfo.IsChallengeLevel || UIType == ChallengeUIType.Challenge) && (challengeInfo.Value.ConfExLevelInfo.IsChallengeLevel || UIType == ChallengeUIType.Normal))
			{
				ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(challengeInfo.Key);
				if (configDataBossChallengeExLevelInfo != null && challengeInfo.Value.State == BossChallengeExLevelSate.Cleared && configDataBossChallengeExLevelInfo.LevelDifficulty > p2)
				{
					p1 = challengeInfo.Value.RoundNum;
					p2 = configDataBossChallengeExLevelInfo.LevelDifficulty;
				}
			}
		}
	}

	private void UpdateFightBtn()
	{
		BossChallengeExLevelInfo bossChallengeLevelInfo = m_curBossItemCtrl.BossChallengeLevelInfo;
		BossChallengeExLevelSate state = bossChallengeLevelInfo.State;
		int p = 0;
		GameStaticVar.gamePlayer._0024flD(bossChallengeLevelInfo.Id, out p);
		string p2;
		if (state == BossChallengeExLevelSate.Cleared)
		{
			p2 = "ReBattle";
		}
		else
		{
			p2 = ((p == 12003) ? "Gray" : "Battle");
		}
		m_fightCtrl.SetToUIStateExtra(p2);
	}

	private void OnSelectCb(NewBossChallengeItemUIController p1)
	{
		if (!(p1 == m_curBossItemCtrl))
		{
			if (m_curBossItemCtrl != null)
			{
				m_curBossItemCtrl.SetSelect(p1: false);
			}
			m_curBossItemCtrl = p1;
			p1.SetSelect(p1: true);
			UpdateInfo();
			if (EventOnSelect != null)
			{
				EventOnSelect(p1);
			}
		}
	}

	private void OnResetCb(NewBossChallengeItemUIController p1)
	{
		if (EventOnReset != null)
		{
			EventOnReset(p1);
		}
	}
}
