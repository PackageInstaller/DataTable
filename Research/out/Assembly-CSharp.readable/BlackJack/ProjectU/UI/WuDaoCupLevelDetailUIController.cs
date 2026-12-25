using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WuDaoCupLevelDetailUIController : UIControllerBase
{
	private const int MaxAffixItemCount = 5;

	private const int MaxChallengeAchievementItemCount = 3;

	private readonly List<WuDaoCupAffixItemUIController> m_affixItemCtrlList = new List<WuDaoCupAffixItemUIController>();

	private readonly List<WuDaoCupAffixDescItemUIController> m_descPopupItemCtrlList = new List<WuDaoCupAffixDescItemUIController>();

	private readonly List<int> m_currentAffixIdList = new List<int>();

	private readonly List<WuDaoCupChallengeAchievementItemUIController> m_challengeAchievementItemCtrlList = new List<WuDaoCupChallengeAchievementItemUIController>();

	private ConfigDataBattleSceneInfo m_challengeAchievementBattleConfig;

	private Sprite m_defaultChampionHeadSprite;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBGButton;

	[AutoBind("./Detail/FightButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_fightButton;

	[AutoBind("./Detail/SweepButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sweepButton;

	[AutoBind("./Detail/TitleGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Detail/LevelGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelNameText;

	[AutoBind("./Detail/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_mapImage;

	[AutoBind("./Detail/ConditionGroup/TipsText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./Detail/ConditionGroup/TipsText1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_banDescText;

	[AutoBind("./Detail/KeyWordGroup/KeyWord", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_affixItemPrefab;

	[AutoBind("./Detail/DescPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_descPopup;

	[AutoBind("./Detail/DescPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_descPopupStateCtrl;

	[AutoBind("./Detail/DescPrefab/ClickArea", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descPopupCloseButton;

	[AutoBind("./Detail/DescPrefab/Group1", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_descPopupItemPrefab;

	[AutoBind("./Detail/FetterGroup/DescScorllView/Viewport/Content/DescText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_championBuffInfoTxt;

	[AutoBind("./Detail/FetterGroup/AchGroup", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_challengeAchievementGroup;

	[AutoBind("./Detail/FetterGroup/AchGroup/Item1", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_challengeAchievementItem1;

	[AutoBind("./Detail/FetterGroup/AchGroup/Item2", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_challengeAchievementItem2;

	[AutoBind("./Detail/FetterGroup/AchGroup/Item3", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_challengeAchievementItem3;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_descPopupCloseButton", OnDescPopupCloseButtonClick);
		m_affixItemPrefab.SetActiveSafely(p2: false);
		m_descPopupItemPrefab.SetActiveSafely(p2: false);
		m_descPopup.SetActiveSafely(p2: false);
		InitChallengeAchievementItems();
		m_challengeAchievementGroup.SetActiveSafely(p2: false);
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		if (m_mainStateCtrl == null)
		{
			return null;
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdatePanel(WuDaoCupSectItemData p1)
	{
		if (p1 == null)
		{
			UpdateMapImage(null);
			UpdateAffixItems(null);
			UpdateChallengeAchievements(null, null);
			return;
		}
		ConfigDataWuDaoCupLevelInfo levelConfig = p1.LevelConfig;
		ConfigDataWuDaoCupProsperityInfo configDataWuDaoCupProsperityInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupProsperityInfo(levelConfig.Prosperity);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(levelConfig.BattleSceneId);
		string p2 = levelConfig.Name + "·" + configDataWuDaoCupProsperityInfo.Name;
		m_titleText.SetTextSafely(p2);
		m_levelNameText.SetTextSafely(configDataBattleSceneInfo.DefaultNpcLevel);
		m_descText.SetTextSafely(configDataBattleSceneInfo.AttackWinDesc);
		m_banDescText.SetTextSafely(p1.SectConfig.BannedDesc);
		bool canSweep = p1.CanSweep;
		m_sweepButton.SetActiveSafely(canSweep);
		m_fightButton.SetActiveSafely(!p1.IsFinished && !canSweep);
		HideDescPopup();
		UpdateMapImage(configDataBattleSceneInfo);
		UpdateAffixItems(levelConfig);
		UpdateChallengeAchievements(p1, configDataBattleSceneInfo);
		if (m_championBuffInfoTxt != null && p1.SectConfig != null && !p1.SectConfig.ChampionBuffIds.IsNullOrEmpty())
		{
			int p3 = p1.SectConfig.ChampionBuffIds.get_Item(0);
			ConfigDataWuDaoCupChampionBuffInfo configDataWuDaoCupChampionBuffInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupChampionBuffInfo(p3);
			m_championBuffInfoTxt.text = ((configDataWuDaoCupChampionBuffInfo != null) ? configDataWuDaoCupChampionBuffInfo.Desc : string.Empty);
		}
	}

	private void UpdateMapImage(ConfigDataBattleSceneInfo p1)
	{
		if (!(m_mapImage == null))
		{
			string text = ((p1 != null) ? p1.MinMap : string.Empty);
			m_mapImage.sprite = ((!string.IsNullOrEmpty(text)) ? AssetUtility.GetSprite(text) : null);
		}
	}

	private void UpdateAffixItems(ConfigDataWuDaoCupLevelInfo p1)
	{
		RepeatedField<int> repeatedField = p1?.AffixList;
		m_currentAffixIdList.Clear();
		if (repeatedField != null)
		{
			for (int i = 0; i < repeatedField.Count; i++)
			{
				m_currentAffixIdList.Add(repeatedField.get_Item(i));
			}
		}
		int num = ((repeatedField != null) ? Mathf.Min(5, repeatedField.Count) : 0);
		EnsureAffixItemCount(num);
		for (int j = 0; j < m_affixItemCtrlList.Count; j++)
		{
			bool flag = j < num;
			m_affixItemCtrlList.get_Item(j).SetActiveSafely(flag);
			if (flag)
			{
				m_affixItemCtrlList.get_Item(j).UpdateItem(repeatedField.get_Item(j));
			}
		}
	}

	private void InitChallengeAchievementItems()
	{
		m_challengeAchievementItemCtrlList.Clear();
		AddChallengeAchievementItem(m_challengeAchievementItem1);
		AddChallengeAchievementItem(m_challengeAchievementItem2);
		AddChallengeAchievementItem(m_challengeAchievementItem3);
	}

	private void AddChallengeAchievementItem(GameObject p1)
	{
		if (!(p1 == null))
		{
			WuDaoCupChallengeAchievementItemUIController wuDaoCupChallengeAchievementItemUIController = GameObjectUtility.AddControllerToGameObject<WuDaoCupChallengeAchievementItemUIController>(p1);
			wuDaoCupChallengeAchievementItemUIController.EventOnClick += OnChallengeAchievementItemClick;
			m_challengeAchievementItemCtrlList.Add(wuDaoCupChallengeAchievementItemUIController);
		}
	}

	private void UpdateChallengeAchievements(WuDaoCupSectItemData p1, ConfigDataBattleSceneInfo p2)
	{
		if (!(m_challengeAchievementGroup != null) || m_challengeAchievementItemCtrlList.Count <= 0)
		{
			return;
		}
		bool flag = p1 != null && p1.SectConfig != null && p1.SectConfig.IsChallenge;
		m_challengeAchievementGroup.SetActiveSafely(flag);
		if (!flag)
		{
			m_challengeAchievementBattleConfig = null;
			return;
		}
		m_challengeAchievementBattleConfig = p2;
		for (int i = UpdateBattleAchievements(p2); i < m_challengeAchievementItemCtrlList.Count; i++)
		{
			m_challengeAchievementItemCtrlList.get_Item(i).SetActiveSafely(p2: false);
		}
	}

	private int UpdateBattleAchievements(ConfigDataBattleSceneInfo p1)
	{
		List<ConfigDataBattleAchievementInfo> list = BattleHelper._0024HVb(p1, BattleType.BattleType_WuDaoCup);
		if (list == null || list.Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (ConfigDataBattleAchievementInfo item in list)
		{
			if (item != null && !item.IsHide)
			{
				if (num >= m_challengeAchievementItemCtrlList.Count || num >= 3)
				{
					break;
				}
				string p2 = ((!string.IsNullOrEmpty(item.Desc)) ? item.Desc : item.Name);
				bool p3 = AchievementUtility.IsAchievementCompleted(item.ID);
				m_challengeAchievementItemCtrlList.get_Item(num).SetActiveSafely(p2: true);
				m_challengeAchievementItemCtrlList.get_Item(num).UpdateItem(p2, p3);
				num++;
			}
		}
		return num;
	}

	private void OnChallengeAchievementItemClick()
	{
		if (m_challengeAchievementBattleConfig != null)
		{
			AchievementUITask.Show(m_challengeAchievementBattleConfig, p2: true, BattleType.BattleType_WuDaoCup);
		}
	}

	private void EnsureAffixItemCount(int p1)
	{
		if (!(m_affixItemPrefab == null))
		{
			while (m_affixItemCtrlList.Count < p1)
			{
				GameObject p2 = Object.Instantiate(m_affixItemPrefab, m_affixItemPrefab.transform.parent, worldPositionStays: false);
				p2.SetActiveSafely(p2: true);
				WuDaoCupAffixItemUIController wuDaoCupAffixItemUIController = GameObjectUtility.AddControllerToGameObject<WuDaoCupAffixItemUIController>(p2);
				wuDaoCupAffixItemUIController.EventOnClick += OnAffixItemClick;
				m_affixItemCtrlList.Add(wuDaoCupAffixItemUIController);
			}
		}
	}

	private void OnAffixItemClick(int p1)
	{
		ShowDescPopup();
	}

	private void OnDescPopupCloseButtonClick(UIControllerBase p1)
	{
		HideDescPopup();
	}

	private void ShowDescPopup()
	{
		m_descPopup.SetActiveSafely(p2: true);
		if (!UpdateDescPopupItems())
		{
			m_descPopup.SetActiveSafely(p2: false);
		}
		else
		{
			m_descPopupStateCtrl.SetToUIStateExtra("Show");
		}
	}

	private bool UpdateDescPopupItems()
	{
		EnsureDescPopupItemCount(m_currentAffixIdList.Count);
		int num = 0;
		foreach (int currentAffixId in m_currentAffixIdList)
		{
			ConfigDataWuDaoCupAffixInfo configDataWuDaoCupAffixInfo = ConfigDataLoader.Instance.GetConfigDataWuDaoCupAffixInfo(currentAffixId);
			if (configDataWuDaoCupAffixInfo != null)
			{
				if (num >= m_descPopupItemCtrlList.Count)
				{
					break;
				}
				m_descPopupItemCtrlList.get_Item(num).SetActiveSafely(p2: true);
				m_descPopupItemCtrlList.get_Item(num).UpdateItem(configDataWuDaoCupAffixInfo);
				num++;
			}
		}
		for (int i = num; i < m_descPopupItemCtrlList.Count; i++)
		{
			m_descPopupItemCtrlList.get_Item(i).SetActiveSafely(p2: false);
		}
		return num > 0;
	}

	private void EnsureDescPopupItemCount(int p1)
	{
		if (!(m_descPopupItemPrefab == null))
		{
			while (m_descPopupItemCtrlList.Count < p1)
			{
				GameObject p2 = Object.Instantiate(m_descPopupItemPrefab, m_descPopupItemPrefab.transform.parent, worldPositionStays: false);
				p2.SetActiveSafely(p2: true);
				WuDaoCupAffixDescItemUIController item = GameObjectUtility.AddControllerToGameObject<WuDaoCupAffixDescItemUIController>(p2);
				m_descPopupItemCtrlList.Add(item);
			}
		}
	}

	private void HideDescPopup()
	{
		m_descPopupStateCtrl.SetToUIStateExtra("Close");
		m_descPopup.SetActiveSafely(p2: false);
	}
}
