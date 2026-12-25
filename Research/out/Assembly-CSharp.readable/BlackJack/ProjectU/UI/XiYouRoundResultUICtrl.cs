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

	public UIProcess CreateUIProcess(bool p1, bool p2)
	{
		CommonUIStateController mainStateCtrl = m_mainStateCtrl;
		string p3;
		if (p1)
		{
			p3 = (p2 ? "Show" : "Show1");
		}
		else
		{
			p3 = "Close";
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(mainStateCtrl, p3);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView(bool p1, bool p2, XiyouGameInfo p3)
	{
		InitInfo(p3);
		m_conditionText.SetActiveSafely(p1);
		m_difficultyConditionText.SetActiveSafely(p1);
		m_buttonState.SetToUIStateExtra((p1 && !p2) ? "ConfirmAndSaveButtons" : "ConfirmButton");
	}

	public void RefreshUIState(bool p1)
	{
		m_buttonState.SetToUIStateExtra(p1 ? "SaveButton_01" : "ConfirmAndSaveButtons");
		m_saveState.SetToUIStateExtra(p1 ? "Move" : "Back");
	}

	private void InitInfo(XiyouGameInfo p1)
	{
		ConfigDataXiyouDifficultyEffectInfo configDataXiyouDifficultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouDifficultyEffectInfo(p1.DifficultyConfId);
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
		SouShenCardGroupInfo cardGroupInfo = p1.CardGroupInfo;
		int p2 = cardGroupInfo._0024Wmb();
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(p2);
		m_heroImage.sprite = UIUtility.GetHeadIconWithSkin(configDataSouShenMonsterRefinerInfo.GetCharacterId(), p2: false);
		m_skillImage.sprite = AssetUtility.GetSprite(configDataSouShenMonsterRefinerInfo.SepllIcon);
		m_costNumText.text = configDataSouShenMonsterRefinerInfo.MonsterRefinerSpellCost.ToString();
		bool flag = configDataSouShenMonsterRefinerInfo.SpellEffects.IsNullOrEmpty();
		bool flag2 = configDataSouShenMonsterRefinerInfo.TalentId.IsNullOrEmpty();
		bool flag3 = flag && !flag2;
		bool flag4 = flag & flag2;
		m_costGroup.SetActiveSafely(!flag4 && !flag3);
		m_passiveTag.SetActiveSafely(flag3);
		m_relicItemPool.Deactive();
		foreach (XiyouRelicInfo visibleRelic in p1.GetVisibleRelicList())
		{
			bool p3 = false;
			XiYouRogueRelicItemUIController xiYouRogueRelicItemUIController = m_relicItemPool.Allocate(out p3);
			if (p3)
			{
				xiYouRogueRelicItemUIController.Init();
				xiYouRogueRelicItemUIController.EventOnRelicItemClick += OnRelicItemClick;
			}
			xiYouRogueRelicItemUIController.UpdateItem(visibleRelic);
		}
		m_heroCardNumText.text = cardGroupInfo.CharacterCards.Count.ToString();
		int num = 0;
		foreach (KeyValuePair<int, int> monsterCardId in cardGroupInfo.MonsterCardIds)
		{
			num += monsterCardId.Value;
		}
		m_monsterCardNumText.text = num.ToString();
		num = 0;
		foreach (KeyValuePair<int, int> spellCardId in cardGroupInfo.SpellCardIds)
		{
			num += spellCardId.Value;
		}
		m_spiritCardNumText.text = num.ToString();
		m_roadNumText.text = p1.CompletedWayPointIdList.Count.ToString();
		int num2 = 0;
		ConfigDataXiyouGameInfo configDataXiyouGameInfo = ConfigDataLoader.Instance.GetConfigDataXiyouGameInfo(p1.GameConfId);
		if (configDataXiyouGameInfo.CompleteFacultyPoint.Count >= p1.Level && p1.Level > 0)
		{
			int num3 = 26;
			ConfigDataCurrencyInfo configDataCurrencyInfo = ConfigDataLoader.Instance.GetConfigDataCurrencyInfo(num3);
			long num4 = GameStaticVar.gamePlayer._0024OQD(StatisticalDataType.CurrencyGot, num3);
			num2 = (int)Math.Min(val2: configDataXiyouGameInfo.CompleteFacultyPoint.get_Item(p1.Level - 1), val1: configDataCurrencyInfo.AccumulateGotMax - num4);
			num2 = Math.Max(num2, 0);
		}
		m_talentNumText.text = num2.ToString();
	}

	private void OnRelicItemClick(XiYouRogueRelicItemUIController p1)
	{
		p1.OnDefaultButtonClick(null);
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
