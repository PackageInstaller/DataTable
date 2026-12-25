using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XuanYuanSelectDifficultyUIController : UIControllerBase
{
	private int m_difficulty;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/InfoGroup1/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmBtn;

	[AutoBind("./Detail/InfoGroup1/DifficultyChangeGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_difficultyTxt;

	[AutoBind("./Detail/InfoGroup1/DifficultyChangeGroup/LeftButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_LeftBtn;

	[AutoBind("./Detail/InfoGroup1/DifficultyChangeGroup/RightButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rightBtn;

	[AutoBind("./Detail/InfoGroup1/DifficultyChangeInfoGroup/InfoDetailGroup/InfoDetail1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_effectBtn1;

	[AutoBind("./Detail/InfoGroup1/DifficultyChangeInfoGroup/InfoDetailGroup/InfoDetail2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_effectBtn2;

	[AutoBind("./Detail/InfoGroup1/DifficultyChangeInfoGroup/InfoDetailGroup/InfoDetail1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_effectTxt1;

	[AutoBind("./Detail/InfoGroup1/DifficultyChangeInfoGroup/InfoDetailGroup/InfoDetail2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_effectTxt2;

	[AutoBind("./Detail/InfoGroup1/DifficultyChangeInfoGroup/InfoDetailGroup/DifficultTextGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlockDifficulty;

	[AutoBind("./Detail/InfoGroup1/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_content;

	[AutoBind("./Detail/InfoGroup1/RestrictButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_restrictCtrl;

	[AutoBind("./Detail/InfoGroup1/TipsGroup", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_restrictTip;

	[AutoBind("./Detail/InfoGroup1/SkillButton1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_skillBtn1;

	[AutoBind("./Detail/InfoGroup1/SkillButton2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_skillBtn2;

	[AutoBind("./Detail/InfoGroup1/SkillButton3", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_skillBtn3;

	[AutoBind("./Detail/InfoGroup1/RestrictButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_restrictBtn;

	[AutoBind("./Detail/InfoGroup1/RestrictState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_restrictState;

	public bool IsRestrictOpen { get; private set; }

	public UIProcess CreateUIProcess(string p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, p1, p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_LeftBtn", OnLeftBtnClick);
		SetButtonClickListener("m_rightBtn", OnRightBtnClick);
		SetButtonClickListener("m_restrictBtn", OnRestrictBtnClick);
		SetButtonClickListener("m_effectBtn1", OnEffect1BtnClick);
		SetButtonClickListener("m_effectBtn2", OnEffect2BtnClick);
		m_content.GetChild(0).gameObject.AddComponent<XuanYuanSelectDifficultyItemUIController>();
	}

	public void UpdateView(int p1)
	{
		m_difficulty = p1;
		FillTotalDifficultyItems();
		UpdateDifficultyState();
	}

	private void OnLeftBtnClick(UIControllerBase p1)
	{
		m_difficulty = Mathf.Max(0, m_difficulty - 1);
		UpdateDifficultyState();
	}

	private void OnRightBtnClick(UIControllerBase p1)
	{
		m_difficulty = Mathf.Min(m_difficulty + 1, GetMaxDifficulty());
		UpdateDifficultyState();
	}

	private void OnRestrictBtnClick(UIControllerBase p1)
	{
		UpdateRestrictOpen(!IsRestrictOpen);
	}

	private void OnEffect1BtnClick(UIControllerBase p1)
	{
		CommonItemIconUIController.ShowDefaultItemClickDesc(ItemType.ItemType_Item, ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_ClimbTowerTalentItemID), m_effectBtn1.gameObject);
	}

	private void OnEffect2BtnClick(UIControllerBase p1)
	{
	}

	private void UpdateDifficultyState()
	{
		int maxDifficulty = GetMaxDifficulty();
		m_difficulty = Mathf.Max(0, m_difficulty);
		m_difficulty = Mathf.Min(m_difficulty, maxDifficulty);
		m_difficultyTxt.text = m_difficulty.ToString();
		bool flag = m_difficulty <= 0;
		bool flag2 = m_difficulty >= maxDifficulty;
		m_LeftBtn.interactable = !flag;
		m_rightBtn.interactable = !flag2;
		m_LeftBtn.GetComponent<CommonUIStateController>().SetToUIStateExtra(flag ? "Gray" : "Normal", p2: true, p3: false);
		m_rightBtn.GetComponent<CommonUIStateController>().SetToUIStateExtra(flag2 ? "Gray" : "Normal", p2: true, p3: false);
		UpdateRestrict();
		UpdateDifficultyItemState();
		UpdateDifficultyEffect();
	}

	private void FillTotalDifficultyItems()
	{
		int count = ConfigDataLoader.Instance.GetAllConfigDataClimbTowerDifficultyInfo().Count;
		if (m_content.childCount > count)
		{
			for (int i = count; i < m_content.childCount; i++)
			{
				m_content.GetChild(i).SetActiveSafely(p2: false);
			}
		}
		for (int j = 0; j < m_content.childCount && j < count; j++)
		{
			m_content.GetChild(j).SetActiveSafely(p2: true);
		}
		Transform child = m_content.GetChild(0);
		int num = count - m_content.childCount;
		for (int k = 0; k < num; k++)
		{
			GameObjectUtility.CreateObject(child.gameObject, m_content);
		}
		if (num > 0)
		{
			Canvas.ForceUpdateCanvases();
		}
	}

	private void UpdateDifficultyItemState()
	{
		int difficulty = m_difficulty;
		for (int i = 0; i < m_content.childCount; i++)
		{
			XuanYuanSelectDifficultyItemUIController component = m_content.GetChild(i).GetComponent<XuanYuanSelectDifficultyItemUIController>();
			if (component.gameObject.activeSelf)
			{
				component.UpdateSelect(difficulty);
			}
		}
		RectTransform component2 = m_content.parent.GetComponent<RectTransform>();
		int num = 0;
		float b = m_content.rect.size.y - component2.rect.size.y;
		b = Mathf.Max(0f, b);
		int index = Mathf.Max(difficulty, 0);
		RectTransform component3 = m_content.GetChild(index).GetComponent<RectTransform>();
		float y = m_content.anchoredPosition.y;
		float a = y;
		if (component3.anchoredPosition.y + y >= -10f)
		{
			a = 0f - component3.anchoredPosition.y - 20f;
		}
		else if (0f - component3.anchoredPosition.y - y >= component2.rect.size.y - component3.rect.size.y)
		{
			a = 0f - component3.anchoredPosition.y - component2.rect.size.y + component3.rect.size.y + 10f;
		}
		a = Mathf.Max(a, num);
		a = Mathf.Min(a, b);
		m_content.anchoredPosition = new Vector2(m_content.anchoredPosition.x, a);
	}

	private int GetMaxDifficulty()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return 0;
		}
		int count = ConfigDataLoader.Instance.GetAllConfigDataClimbTowerDifficultyInfo().Count;
		int towerId = XuanYuanSwordTowerClimbData.Instance.TowerId;
		int b = projectUPlayerContext.GamePlayer._0024qpD(towerId);
		return Mathf.Min(count, b);
	}

	public static int GetServerDifficulty()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return 0;
		}
		int towerId = XuanYuanSwordTowerClimbData.Instance.TowerId;
		return projectUPlayerContext.GamePlayer._0024qpD(towerId);
	}

	private void UpdateRestrict()
	{
		int num = XuanYuanSwordTowerClimbData.Instance.SelectRestrictIds?.Count ?? 0;
		UpdateRestrictOpen(num > 0);
	}

	private void UpdateRestrictOpen(bool p1)
	{
		bool flag = ConfigDataLoader.Instance.GetConfigDataClimbTowerDifficultyInfo(m_difficulty)?.OpenLimitator ?? false;
		ConfigDataClimbTowerDifficultyInfo configDataClimbTowerDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerDifficultyInfo(m_difficulty);
		IsRestrictOpen = p1 & flag;
		m_restrictState.SetToUIStateExtra(flag ? "RestrictUnlock" : "RestrictLock", p2: true, p3: false);
		if (null != m_unlockDifficulty && configDataClimbTowerDifficultyInfo != null)
		{
			m_unlockDifficulty.text = configDataClimbTowerDifficultyInfo.UnlockDifficulty.ToString();
			m_unlockDifficulty.transform.parent.SetActiveSafely(configDataClimbTowerDifficultyInfo.UnlockDifficulty > GetServerDifficulty() && !IsRestrictOpen);
		}
		if (!flag)
		{
			m_restrictBtn.GetComponent<CommonUIStateController>().SetToUIStateExtra("Close", p2: true);
			return;
		}
		List<int> selectRestrictIds = XuanYuanSwordTowerClimbData.Instance.SelectRestrictIds;
		int num = selectRestrictIds?.Count ?? 0;
		m_restrictBtn.GetComponent<CommonUIStateController>().SetToUIStateExtra(IsRestrictOpen ? "Open" : "Close", p2: true);
		if (IsRestrictOpen)
		{
			m_skillBtn1.GetComponent<CommonUIStateController>().SetToUIStateExtra((num > 0) ? "Skill" : "None", p2: true, p3: false);
			m_skillBtn2.GetComponent<CommonUIStateController>().SetToUIStateExtra((num > 1) ? "Skill" : "None", p2: true, p3: false);
			m_skillBtn3.GetComponent<CommonUIStateController>().SetToUIStateExtra((num > 2) ? "Skill" : "None", p2: true, p3: false);
			if (num > 0)
			{
				UpdateRestrictImage(m_skillBtn1.transform.Find("Image").GetComponent<Image>(), selectRestrictIds.get_Item(0));
			}
			if (num > 1)
			{
				UpdateRestrictImage(m_skillBtn2.transform.Find("Image").GetComponent<Image>(), selectRestrictIds.get_Item(1));
			}
			if (num > 2)
			{
				UpdateRestrictImage(m_skillBtn3.transform.Find("Image").GetComponent<Image>(), selectRestrictIds.get_Item(2));
			}
		}
	}

	private void UpdateRestrictImage(Image p1, int p2)
	{
		ConfigDataClimbTowerLimitatorInfo configDataClimbTowerLimitatorInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerLimitatorInfo(p2);
		ConfigDataBattleAssistInfo configDataBattleAssistInfo = ((configDataClimbTowerLimitatorInfo != null) ? ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(configDataClimbTowerLimitatorInfo.Param) : null);
		if (configDataBattleAssistInfo != null && !(null == p1))
		{
			p1.sprite = AssetUtility.GetSprite(configDataBattleAssistInfo.Icon);
		}
	}

	private void UpdateDifficultyEffect()
	{
		ConfigDataClimbTowerDifficultyInfo configDataClimbTowerDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerDifficultyInfo(m_difficulty);
		int num = ((configDataClimbTowerDifficultyInfo != null) ? (configDataClimbTowerDifficultyInfo.TalentPointAddition / 100) : 0);
		int num2 = ((configDataClimbTowerDifficultyInfo != null) ? (configDataClimbTowerDifficultyInfo.CurrencyAddition / 100) : 0);
		m_effectTxt1.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_XuanYuanSwordDifficultyAddHint1), num + "%");
		m_effectTxt2.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_XuanYuanSwordDifficultyAddHint2), num2 + "%");
	}
}
