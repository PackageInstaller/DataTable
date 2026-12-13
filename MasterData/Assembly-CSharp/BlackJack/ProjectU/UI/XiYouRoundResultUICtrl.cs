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

public class XiYouRoundResultUICtrl : UIControllerBase
{
	public Action ActionOnFileClick;

	public Action ActionOnSkillClick;

	private GameObjectPool<XiYouRogueRelicItemUIController> m_relicItemPool = new GameObjectPool<XiYouRogueRelicItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_saveState;

	[AutoBind("./Detail/DifficultiesGroup/DifficultyGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_difficultyNumText;

	[AutoBind("./Detail/DifficultiesGroup/ConditionText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_conditionText;

	[AutoBind("./Detail/DifficultiesGroup/ConditionNumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_difficultyConditionText;

	[AutoBind("./Detail/PlayerGroup/List/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImage;

	[AutoBind("./Detail/PlayerGroup/List/SkillGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_skillBtn;

	[AutoBind("./Detail/PlayerGroup/List/SkillGroup/SkillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_skillImage;

	[AutoBind("./Detail/PlayerGroup/List/SkillGroup/PassiveTag", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_passiveTag;

	[AutoBind("./Detail/PlayerGroup/List/SkillGroup/CostGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_costGroup;

	[AutoBind("./Detail/PlayerGroup/List/SkillGroup/CostGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_costNumText;

	[AutoBind("./Detail/GetItemGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_relicParent;

	[AutoBind("./Detail/GetItemGroup/ScrollView/Viewport/Content/ItemDummyPrefab", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_relicPrefab;

	[AutoBind("./Detail/CardInfo/InfoGroup/HeroGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_heroCardNumText;

	[AutoBind("./Detail/CardInfo/InfoGroup/MonsterGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_monsterCardNumText;

	[AutoBind("./Detail/CardInfo/InfoGroup/SpiritGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_spiritCardNumText;

	[AutoBind("./Detail/CardInfo/InfoGroup/RoadPoint/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_roadNumText;

	[AutoBind("./Detail/CardInfo/InfoGroup/TalentPoint/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_talentNumText;

	[AutoBind("./Detail/CardInfo/InfoGroup/CheckButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_checkButton;

	[AutoBind("./Detail/ButtonGroup/ButtonSwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buttonState;

	[AutoBind("./Detail/ButtonGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_confirmButton;

	[AutoBind("./Detail/ButtonGroup/SaveButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_fileButton;

	[AutoBind("./Detail/ButtonGroup/SaveButton_01", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_saveButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_fileButton.onClick.AddListener(OnFileClick);
		m_skillBtn.onClick.AddListener(OnSkillClick);
		m_relicItemPool.Setup(m_relicPrefab, m_relicParent);
	}

	public UIProcess CreateUIProcess(bool _1, bool _1)
	{
		CommonUIStateController mainStateCtrl = m_mainStateCtrl;
		string text;
		if (_1)
		{
			text = (_1 ? "Show" : "Show1");
		}
		else
		{
			text = "Close";
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(mainStateCtrl, text);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView(bool _1, bool _1, XiyouGameInfo _1)
	{
		InitInfo(_1);
		m_conditionText.SetActiveSafely(_1);
		m_difficultyConditionText.SetActiveSafely(_1);
		m_buttonState.SetToUIStateExtra((_1 && !_1) ? "ConfirmAndSaveButtons" : "ConfirmButton");
	}

	public void RefreshUIState(bool _1)
	{
		m_buttonState.SetToUIStateExtra(_1 ? "SaveButton_01" : "ConfirmAndSaveButtons");
		m_saveState.SetToUIStateExtra(_1 ? "Move" : "Back");
	}

	private void InitInfo(XiyouGameInfo _1)
	{
		ConfigDataXiyouDifficultyEffectInfo configDataXiyouDifficultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouDifficultyEffectInfo(_1.DifficultyConfId);
		m_difficultyNumText.text = configDataXiyouDifficultyEffectInfo.Name;
		string empty = string.Empty;
		foreach (KeyValuePair<int, ConfigDataXiyouDifficultyEffectInfo> item in ConfigDataLoader.Instance.GetAllConfigDataXiyouDifficultyEffectInfo())
		{
			if (item.Value.PreDifficulty <= configDataXiyouDifficultyEffectInfo.Level)
			{
				empty = item.Value.Name;
			}
		}
		m_difficultyConditionText.text = empty;
		SouShenCardGroupInfo cardGroupInfo = _1.CardGroupInfo;
		int num = cardGroupInfo._0024nLb();
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(num);
		m_heroImage.sprite = UIUtility.GetHeadIconWithSkin(configDataSouShenMonsterRefinerInfo.GetCharacterId(), _1: false);
		m_skillImage.sprite = AssetUtility.GetSprite(configDataSouShenMonsterRefinerInfo.SepllIcon);
		m_costNumText.text = configDataSouShenMonsterRefinerInfo.MonsterRefinerSpellCost.ToString();
		bool flag = configDataSouShenMonsterRefinerInfo.SpellEffects.IsNullOrEmpty();
		bool flag2 = configDataSouShenMonsterRefinerInfo.TalentId.IsNullOrEmpty();
		bool flag3 = flag && !flag2;
		bool flag4 = flag & flag2;
		m_costGroup.SetActiveSafely(!flag4 && !flag3);
		m_passiveTag.SetActiveSafely(flag3);
		m_relicItemPool.Deactive();
		foreach (XiyouRelicInfo visibleRelic in _1.GetVisibleRelicList())
		{
			bool _2 = false;
			XiYouRogueRelicItemUIController xiYouRogueRelicItemUIController = m_relicItemPool.Allocate(out _2);
			if (_2)
			{
				xiYouRogueRelicItemUIController.Init();
				xiYouRogueRelicItemUIController.EventOnRelicItemClick += OnRelicItemClick;
			}
			xiYouRogueRelicItemUIController.UpdateItem(visibleRelic);
		}
		m_heroCardNumText.text = cardGroupInfo.CharacterCards.Count.ToString();
		int num2 = 0;
		foreach (KeyValuePair<int, int> monsterCardId in cardGroupInfo.MonsterCardIds)
		{
			num2 += monsterCardId.Value;
		}
		m_monsterCardNumText.text = num2.ToString();
		num2 = 0;
		foreach (KeyValuePair<int, int> spellCardId in cardGroupInfo.SpellCardIds)
		{
			num2 += spellCardId.Value;
		}
		m_spiritCardNumText.text = num2.ToString();
		m_roadNumText.text = _1.CompletedWayPointIdList.Count.ToString();
		int num3 = 0;
		ConfigDataXiyouGameInfo configDataXiyouGameInfo = ConfigDataLoader.Instance.GetConfigDataXiyouGameInfo(_1.GameConfId);
		if (configDataXiyouGameInfo.CompleteFacultyPoint.Count >= _1.Level && _1.Level > 0)
		{
			int num4 = 26;
			ConfigDataCurrencyInfo configDataCurrencyInfo = ConfigDataLoader.Instance.GetConfigDataCurrencyInfo(num4);
			long num5 = GameStaticVar.gamePlayer._0024WkD(StatisticalDataType.CurrencyGot, num4);
			num3 = (int)Math.Min(val2: configDataXiyouGameInfo.CompleteFacultyPoint.get_Item(_1.Level - 1), val1: configDataCurrencyInfo.AccumulateGotMax - num5);
			num3 = Math.Max(num3, 0);
		}
		m_talentNumText.text = num3.ToString();
	}

	private void OnRelicItemClick(XiYouRogueRelicItemUIController _1)
	{
		_1.OnDefaultButtonClick(null);
	}

	private void OnSkillClick()
	{
		if (ActionOnSkillClick != null)
		{
			ActionOnSkillClick();
		}
	}

	private void OnFileClick()
	{
		if (ActionOnFileClick != null)
		{
			ActionOnFileClick();
		}
	}
}
