using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XianJianChallengeUIController : UIControllerBase
{
	private XianJianChallengeItemUIController m_curBossItemCtrl;

	protected List<Text> m_scoreTextList = new List<Text>();

	public XianJianChallengeUITask.ChallengeUIMode m_curMode = XianJianChallengeUITask.ChallengeUIMode.Infos;

	private GameObjectPool<XianJianChallengeItemUIController> m_itemPool = new GameObjectPool<XianJianChallengeItemUIController>();

	private GameObjectPool<XianJianChallengeLevelItemUIController> m_levelItemPool = new GameObjectPool<XianJianChallengeLevelItemUIController>();

	private GameObjectPoolIns m_levelHeroPool = new GameObjectPoolIns();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_switchState;

	[AutoBind("./LeftRoot", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_leftRoot;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainButton;

	[AutoBind("./LeftRoot/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buttonGroup;

	[AutoBind("./LeftRoot/ButtonGroup/AchievementButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_achievementButton;

	[AutoBind("./LeftRoot/ButtonGroup/AchievementButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_achievementRedMark;

	[AutoBind("./LeftRoot/ButtonGroup/RuleButton", AutoBindAttribute.InitState.NotInit, true)]
	public Button m_ruleButton;

	[AutoBind("./LeftRoot/PeakPointsGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreValueText;

	[AutoBind("./LeftRoot/LevelBar/LevelProcess/Slider", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_scroreSlider;

	[AutoBind("./LeftRoot/LevelBar/LevelProcess/Text5", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_scoreText5;

	[AutoBind("./LeftRoot/LevelBar/LevelProcess/Text4", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_scoreText4;

	[AutoBind("./LeftRoot/LevelBar/LevelProcess/Text3", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_scoreText3;

	[AutoBind("./LeftRoot/LevelBar/LevelProcess/Text2", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_scoreText2;

	[AutoBind("./LeftRoot/LevelBar/LevelProcess/Text1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_scoreText1;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./NatureContents", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_natureContents;

	[AutoBind("./NatureContents/StageItem", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_stageItem;

	[AutoBind("./LevelScroll/ViewPort/LevelItemContents", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_levelItemContents;

	[AutoBind("./LevelScroll/ViewPort/LevelItemContents/StageItem", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_levelItem;

	[AutoBind("./LeftRoot/Character", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_detailCharacter;

	[AutoBind("./LeftRoot/Character/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_detailImage;

	[AutoBind("./LeftRoot/Nature", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_detailNature;

	[AutoBind("./LeftRoot/Nature/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_detailBossName;

	[AutoBind("./LeftRoot/ScoreGroup/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_detailSoreNum;

	[AutoBind("./LeftRoot/HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_detailHeroGroup;

	[AutoBind("./LeftRoot/HeroGroup/HeroItem", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_detailHeroItem;

	[AutoBind("./ScoreDice/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textNum;

	[AutoBind("./TextGroup/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	[AutoBind("./LeftRoot/ButtonGroup/PeiZhuangButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_equipSeparatorButton;

	[AutoBind("./LeftRoot/ButtonGroup/PeiZhuangButton/TagImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equipSeparatorChuanGongObj;

	public BossChallengeEntryInfo ChallengeEntryInfo { get; private set; }

	public Dictionary<int, BossChallengeNodeInfo> ChallengeInfos => ChallengeEntryInfo.NodeInfos;

	public event Action<ConfigDataBossChallengeInfo> EventOnReset;

	public event Action<ConfigDataBossChallengeLevelInfo> EventOnEnter;

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(XianJianChallengeUITask.ChallengeUIMode _1 = XianJianChallengeUITask.ChallengeUIMode.Infos, int _1 = 0)
	{
		ChallengeEntryInfo = XianJianChallengeUtils.GetBossChallengeEntryInfo();
		if (ChallengeEntryInfo == null)
		{
			Debug.LogError("in XianJianChallengeUIController, get GetBossChallengeEntryInfo error !");
			return;
		}
		m_curMode = _1;
		ShowViewByModel(_1);
		EquipSeparatorType curEntryEquipSeparatorType = XianJianChallengeUtils.GetCurEntryEquipSeparatorType();
		ConfigDataEquipSeparatorTypeInfo configDataEquipSeparatorTypeInfo = ConfigDataLoader.Instance.GetConfigDataEquipSeparatorTypeInfo((int)curEntryEquipSeparatorType);
		m_equipSeparatorChuanGongObj.SetActiveSafely(configDataEquipSeparatorTypeInfo != null && configDataEquipSeparatorTypeInfo.CharKongFu > 0);
		m_equipSeparatorButton.SetActiveSafely(configDataEquipSeparatorTypeInfo != null);
		m_achievementRedMark.SetActiveSafely(XianJianChallengeUtils.IsBossChanllengeRedMark());
	}

	protected virtual void ShowViewByModel(int _1)
	{
		m_switchState.SetToUIStateExtra((m_curMode == XianJianChallengeUITask.ChallengeUIMode.Infos) ? "Level" : "Nature");
		ShowList();
		UpdateTimeText();
		if (m_curMode == XianJianChallengeUITask.ChallengeUIMode.Infos)
		{
			ShowScores("#D8C6A0", "#FFF9CD");
			return;
		}
		if (_1 != 0 || m_curBossItemCtrl == null)
		{
			foreach (XianJianChallengeItemUIController item in m_itemPool.GetList())
			{
				if (item.ChallengeInfoConf != null && item.ChallengeInfoConf.ID == _1)
				{
					m_curBossItemCtrl = item;
				}
			}
		}
		ShowDetailList();
		ShowCurChallengeInfo();
	}

	public void CleanCache()
	{
		m_curMode = XianJianChallengeUITask.ChallengeUIMode.Infos;
		m_curBossItemCtrl = null;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_stageItem.SetActiveSafely(_1: false);
		m_itemPool.Setup(m_stageItem.gameObject, m_natureContents);
		m_levelItem.SetActiveSafely(_1: false);
		m_levelItemPool.Setup(m_levelItem.gameObject, m_levelItemContents);
		m_detailHeroItem.SetActiveSafely(_1: false);
		m_levelHeroPool.Setup(m_detailHeroItem, m_detailHeroGroup);
		m_scoreTextList.Add(m_scoreText1);
		m_scoreTextList.Add(m_scoreText2);
		m_scoreTextList.Add(m_scoreText3);
		m_scoreTextList.Add(m_scoreText4);
		m_scoreTextList.Add(m_scoreText5);
	}

	protected void UpdateTimeText()
	{
		m_textNum.text = ChallengeEntryInfo.NowTotalScore.ToString();
		ConfigDataBossChallengeEntryInfo configDataBossChallengeEntryInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeEntryInfo(ChallengeEntryInfo.EntryId);
		DateTime dateTime = DateTime.Parse(configDataBossChallengeEntryInfo.StartTimeStr);
		DateTime dateTime2 = DateTime.Parse(configDataBossChallengeEntryInfo.EndTimeStr);
		string format = ConfigDataUtils._0024nGb(StringTableId.StringTableId_BOSSChallengePeriod);
		string text = $"{dateTime.Minute:D2}";
		string text2 = $"{dateTime2.Minute:D2}";
		m_timeText.text = string.Format(format, dateTime.Month, dateTime.Day, dateTime.Hour + ":" + text, dateTime2.Month, dateTime2.Day, dateTime2.Hour + ":" + text2);
	}

	private void ShowList()
	{
		m_itemPool.Deactive();
		foreach (KeyValuePair<int, BossChallengeNodeInfo> challengeInfo in ChallengeInfos)
		{
			bool  = false;
			XianJianChallengeItemUIController xianJianChallengeItemUIController = m_itemPool.Allocate(out );
			if ()
			{
				xianJianChallengeItemUIController.EventOnSelect += OnSelectCb;
				xianJianChallengeItemUIController.EventOnReset += OnResetCb;
			}
			xianJianChallengeItemUIController.ShowItem(ChallengeEntryInfo.EntryId, challengeInfo.Value);
		}
	}

	protected void ShowScores(string _1, string _1)
	{
		int historyMaxScore = ChallengeEntryInfo.HistoryMaxScore;
		m_scoreValueText.text = historyMaxScore.ToString();
		List<ConfigDataBossChallengeRewardInfo> _2 = new List<ConfigDataBossChallengeRewardInfo>();
		XianJianChallengeUtils.GetRewardInfos(ref _2);
		if (_2.Count > 0)
		{
			int score = _2.get_Item(0).Score;
			int num = score / 4;
			m_scroreSlider.value = (((float)historyMaxScore / (float)score > 1f) ? 1f : ((float)historyMaxScore / (float)score));
			for (int i = 0; i < m_scoreTextList.Count; i++)
			{
				Text text = m_scoreTextList.get_Item(i);
				int num2 = ((i < m_scoreTextList.Count - 1) ? (num * i) : score);
				string text2 = UIUtility.AddColorTag(num2.ToString(), (historyMaxScore >= num2) ? _1 : _1);
				text.SetTextSafely(text2);
			}
		}
	}

	private void ShowCurChallengeInfo()
	{
		if (m_curBossItemCtrl == null)
		{
			Debug.LogError("in ShowCurChallengeInfo, _curBossItemCtrl.ChallengeInfoConf is null !");
			return;
		}
		m_detailImage.sprite = AssetUtility.GetSprite(m_curBossItemCtrl.ChallengeInfoConf.BgImageStr);
		ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)m_curBossItemCtrl.ChallengeInfoConf.ActorSignId);
		m_detailNature.sprite = AssetUtility.GetSprite(configDataActorSignInfo.NormalSignIconPath);
		m_detailBossName.text = ConfigDataUtils._0024MGb(m_curBossItemCtrl.ChallengeInfoConf.NameStrKey);
		m_detailSoreNum.text = m_curBossItemCtrl.ChallengeNodeInfo.NodeScore.ToString();
		m_levelHeroPool.Deactive();
		List<int> list = m_curBossItemCtrl.ChallengeNodeInfo.UsedCharIds.ToList();
		for (int i = 0; i < 5; i++)
		{
			bool  = false;
			GameObject gameObject = m_levelHeroPool.Allocate(out );
			XianJianChallengeUtils.ShowInternalChar((list.Count > i) ? list.get_Item(i) : 0, gameObject);
		}
	}

	private void ShowDetailList()
	{
		if (m_curBossItemCtrl == null)
		{
			Debug.LogError("in ShowDetailList, _curBossItemCtrl.ChallengeInfoConf is null !");
			return;
		}
		m_levelItemPool.Deactive();
		foreach (ConfigDataBossChallengeLevelInfo bossLevelInfo in m_curBossItemCtrl.ChallengeInfoConf.BossLevelInfos)
		{
			bool  = false;
			XianJianChallengeLevelItemUIController xianJianChallengeLevelItemUIController = m_levelItemPool.Allocate(out );
			if ()
			{
				xianJianChallengeLevelItemUIController.EventOnEnter += OnEnterCb;
			}
			xianJianChallengeLevelItemUIController.ShowItem(bossLevelInfo);
		}
	}

	protected void OnEnterCb(ConfigDataBossChallengeLevelInfo _1)
	{
		if (EventOnEnter != null)
		{
			EventOnEnter(_1);
		}
	}

	private void OnSelectCb(XianJianChallengeItemUIController _1)
	{
		m_curBossItemCtrl = _1;
		m_curMode = XianJianChallengeUITask.ChallengeUIMode.Detail;
		ShowViewByModel(0);
	}

	private void OnResetCb(XianJianChallengeItemUIController _1)
	{
		if (EventOnReset != null)
		{
			EventOnReset(_1.ChallengeInfoConf);
		}
	}
}
