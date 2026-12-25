using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RiftLevelDescUIController : UIControllerBase
{
	private ConfigDataRiftSectionInfo m_info;

	private RiftSectionBehavieInfo m_sectionBehavieInfo;

	private List<CommonItemIconUIController> m_itemLst = new List<CommonItemIconUIController>();

	private bool m_isShow;

	[AutoBind("./Detail/StageInfoGroup/ButtonGroup/SweepButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sweepButton;

	[AutoBind("./Detail/StageInfoGroup/ButtonGroup/AttackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_attackButton;

	[AutoBind("./Detail/StageInfoGroup/EnergyValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyValueText;

	[AutoBind("./Detail/StageInfoGroup/DaliyValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_daliyValueText;

	[AutoBind("./Detail/StageInfoGroup/DifficultValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_difficultValueText;

	[AutoBind("./Detail/StageInfoGroup/StageLevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_stageLevelText;

	[AutoBind("./Detail/StageInfoGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/ItemDummy4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy4;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy3;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy2;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy1;

	[AutoBind("./Detail/StageInfoGroup/ChestGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_boxValueText;

	[AutoBind("./Detail/StageInfoGroup/ChestGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_boxGroup;

	[AutoBind("./Detail/StageInfoGroup/AchGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_achGroup;

	[AutoBind("./Detail/StageInfoGroup/AchGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_achValueTxt;

	[AutoBind("./Detail/StageInfoGroup/AchGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_achBtn;

	[AutoBind("./Detail/StageInfoGroup/AchGroup/BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_achBgBtn;

	[AutoBind("./Detail/StageInfoGroup/WinConditionGroup/ConditionGroup/ConditionText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_winConditionText;

	[AutoBind("./Detail/StageInfoGroup/StoryGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./Detail/StageInfoGroup/StarGroup/AchImage1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_starObj1;

	[AutoBind("./Detail/StageInfoGroup/StarGroup/AchImage2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_starObj2;

	[AutoBind("./Detail/StageInfoGroup/StarGroup/AchImage3", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_starObj3;

	[AutoBind("./Detail/StageInfoGroup/StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starGroup;

	[AutoBind("./Detail/StageInfoGroup/MapImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_mapImage;

	[AutoBind("./Detail/StageInfoGroup/GradeImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_passImage;

	[AutoBind("./Detail/StageInfoGroup/GradeImage2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_perfectImage;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	public event Action<int, int> EventOnRaidRiftLevel;

	public event Action<int, RiftSectionContentType> EventOnAttackCb;

	public void ShowDescView(ConfigDataRiftSectionInfo p1, RiftSectionBehavieInfo p2)
	{
		m_info = p1;
		m_sectionBehavieInfo = p2;
		m_panelState.SetActiveSafely(p2: true);
		if (!m_isShow)
		{
			m_panelState.SetToUIStateExtra("Show");
		}
		m_isShow = true;
		UpdateInfo();
	}

	public void HideDescView()
	{
		m_panelState.SetActiveSafely(p2: false);
		m_isShow = false;
	}

	private void CloseDescView()
	{
		m_panelState.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			m_isShow = false;
			m_panelState.SetActiveSafely(p2: false);
		});
	}

	public bool IsDescActive()
	{
		return m_panelState.gameObject.activeInHierarchy;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_bgButton", OnCloseBtnCb);
		SetButtonClickListener("m_achBtn", AchBtnCb);
		SetButtonClickListener("m_achBgBtn", AchBtnCb);
		SetButtonClickListener("m_sweepButton", OnRaidBtnCb);
		SetButtonClickListener("m_attackButton", OnAttackBtnCb);
		GameObject[] array = new GameObject[4] { m_itemDummy1, m_itemDummy2, m_itemDummy3, m_itemDummy4 };
		for (int i = 0; i < array.Length; i++)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
			PrefabControllerCreater.CreateAllControllers(gameObject);
			gameObject.transform.SetParent(array[i].transform, worldPositionStays: false);
			CommonItemIconUIController component = gameObject.GetComponent<CommonItemIconUIController>();
			m_itemLst.Add(component);
		}
	}

	private void UpdateInfo()
	{
		if (m_info.RiftLevelInfo.BattleSceneInfo != null && !string.IsNullOrEmpty(m_info.RiftLevelInfo.BattleSceneInfo.MinMap))
		{
			m_mapImage.sprite = AssetUtility.GetSprite(m_info.RiftLevelInfo.BattleSceneInfo.MinMap);
		}
		string text = ConfigDataUtils._0024Shb(m_info.DescStrKey);
		if (text.Contains("\\n"))
		{
			text = text.Replace("\\n", "\n");
		}
		m_descText.text = text;
		m_nameText.text = ConfigDataUtils._0024Shb(m_info.NameNumStrKey) + " " + ConfigDataUtils._0024Shb(m_info.NameStrKey);
		m_stageLevelText.text = ConfigDataUtils._0024Shb(m_info.ChapterInfo.ChapterIndexStrKey);
		if (m_info.RiftLevelInfo != null)
		{
			m_difficultValueText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_CharacterLevel) + m_info.RiftLevelInfo.DefaultNpcLevel;
		}
		m_stageLevelText.SetActiveSafely(p2: false);
		m_passImage.SetActiveSafely(p2: false);
		m_perfectImage.SetActiveSafely(p2: false);
		m_sweepButton.SetActiveSafely(p2: false);
		UIUtility.SetImageGray(m_sweepButton.gameObject);
		if (m_info.SectionBehavieType == RiftSectionBehavieType.RiftSectionBehavieType_Scenario && m_info.ChapterInfo.Hard != RiftChapterDifficult.RiftChapterDifficult_Difficult)
		{
			m_sweepButton.SetActiveSafely(p2: true);
		}
		if (m_sectionBehavieInfo.m_isCompleted)
		{
			if (IsPrefectComplete())
			{
				m_perfectImage.SetActiveSafely(p2: true);
			}
			else
			{
				m_passImage.SetActiveSafely(p2: true);
			}
			if (m_sectionBehavieInfo.m_levelInfo != null && m_sectionBehavieInfo.m_levelInfo.m_grade == RiftSectionGradeType.RiftSectionGradeType_S)
			{
				UIUtility.SetImageDefault(m_sweepButton.gameObject);
			}
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(m_info.RiftLevelInfo.BattleSceneId);
		if (configDataBattleSceneInfo != null)
		{
			m_winConditionText.text = ConfigDataUtils._0024Shb(configDataBattleSceneInfo.AttackWinDescStrKey);
			int battleShowAchNum = RiftUtils.GetBattleShowAchNum(m_sectionBehavieInfo.m_achievements);
			int battleShowAchNum2 = RiftUtils.GetBattleShowAchNum(configDataBattleSceneInfo.BattleAchievementIds);
			m_achValueTxt.text = battleShowAchNum + "/" + battleShowAchNum2;
			m_boxValueText.text = m_sectionBehavieInfo.m_treasureBoxIds.Count + "/" + configDataBattleSceneInfo.BattleTreasureBoxIds.Count;
			m_achGroup.SetActiveSafely(p2: true);
			m_boxGroup.SetActiveSafely(p2: true);
			if (battleShowAchNum2 == 0)
			{
				m_achGroup.SetActiveSafely(p2: false);
			}
			if (configDataBattleSceneInfo.BattleTreasureBoxIds.Count == 0)
			{
				m_boxGroup.gameObject.SetActiveSafely(p2: false);
			}
		}
		m_energyValueText.text = (m_sectionBehavieInfo.m_isCompleted ? m_info.RiftLevelInfo.EnergySuccess.ToString() : m_info.RiftLevelInfo.FirstEnergySuccess.ToString());
		ShowStar();
		ShowDropItems();
	}

	private void ShowStar()
	{
		m_starGroup.SetActiveSafely(p2: false);
		RiftSectionBehavieType sectionBehavieType = m_info.SectionBehavieType;
		if (!m_sectionBehavieInfo.m_isUnlock || sectionBehavieType != RiftSectionBehavieType.RiftSectionBehavieType_Scenario || m_info.SectionContentType != RiftSectionContentType.RiftSectionContentType_Battle)
		{
			return;
		}
		m_starGroup.SetActiveSafely(p2: true);
		Image[] array = new Image[3] { m_starObj1, m_starObj2, m_starObj3 };
		int num = (int)((m_sectionBehavieInfo.m_levelInfo != null) ? m_sectionBehavieInfo.m_levelInfo.m_grade : RiftSectionGradeType.RiftSectionGradeType_None);
		for (int i = 0; i < array.Length; i++)
		{
			if (i < num)
			{
				UIUtility.SetImageDefault(array[i].gameObject);
			}
			else
			{
				UIUtility.SetImageGray(array[i].gameObject);
			}
		}
	}

	private void ShowDropItems()
	{
		int p = m_info.FirstRewardDropId;
		if (m_sectionBehavieInfo.m_isCompleted)
		{
			p = m_info.RiftLevelInfo.DropId;
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(p, out var p2);
		for (int i = 0; i < m_itemLst.Count; i++)
		{
			CommonItemIconUIController commonItemIconUIController = m_itemLst.get_Item(i);
			if (i < p2.Count)
			{
				BagItem bagItem = p2.get_Item(i);
				commonItemIconUIController.SetActiveSafely(p2: true);
				commonItemIconUIController.SetItemInfo(bagItem, bagItem.m_count > 0);
				commonItemIconUIController.RegisterDefaultItemClick();
			}
			else
			{
				commonItemIconUIController.SetActiveSafely(p2: false);
			}
		}
	}

	private bool IsPrefectComplete()
	{
		if (m_info == null || m_info.RiftLevelInfo == null || m_info.RiftLevelInfo.BattleSceneInfo == null)
		{
			return false;
		}
		if (m_sectionBehavieInfo == null || m_sectionBehavieInfo.m_levelInfo == null || !m_sectionBehavieInfo.m_isCompleted)
		{
			return false;
		}
		RiftSectionBehavieType sectionBehavieType = m_info.SectionBehavieType;
		ConfigDataBattleSceneInfo battleSceneInfo = m_info.RiftLevelInfo.BattleSceneInfo;
		bool flag = RiftUtils.GetBattleShowAchNum(m_sectionBehavieInfo.m_achievements) == RiftUtils.GetBattleShowAchNum(battleSceneInfo.BattleAchievementIds);
		bool flag2 = m_sectionBehavieInfo.m_treasureBoxIds.Count == battleSceneInfo.BattleTreasureBoxIds.Count;
		bool flag3 = m_sectionBehavieInfo.m_levelInfo.m_grade == RiftSectionGradeType.RiftSectionGradeType_S;
		if (sectionBehavieType == RiftSectionBehavieType.RiftSectionBehavieType_Scenario)
		{
			return flag & flag2 & flag3;
		}
		return false;
	}

	private void OnCloseBtnCb(UIControllerBase p1)
	{
		CloseDescView();
	}

	private void AchBtnCb(UIControllerBase p1)
	{
		int battleSceneId = m_info.RiftLevelInfo.BattleSceneId;
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(battleSceneId);
		if (configDataBattleSceneInfo != null)
		{
			AchievementUITask.Show(configDataBattleSceneInfo);
		}
	}

	private void OnRaidBtnCb(UIControllerBase p1)
	{
		if (CanSectionRaid() && EventOnRaidRiftLevel != null)
		{
			EventOnRaidRiftLevel(m_info.ID, 1);
		}
	}

	private void OnAttackBtnCb(UIControllerBase p1)
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(m_info.ID);
		if (configDataRiftSectionInfo == null)
		{
			Debug.LogError("in StartRiftBattleHappening,confRiftSectionInfo is null ");
		}
		else
		{
			if ((configDataRiftSectionInfo.RiftLevelInfo != null && UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_SectionLock, configDataRiftSectionInfo.RiftLevelInfo.BattleSceneId)) || !CanSectionStart())
			{
				return;
			}
			if (MessageBox.NeedConfirm(ENMessageBoxConfirmMask.FightHardRiftLevel) && isHardDifficult())
			{
				MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_RiftFightHardLevelHint), () =>
				{
					StartBattleHappening();
				}, null, (bool flag) =>
				{
					MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.FightHardRiftLevel, !flag);
				}, ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerNotHint));
			}
			else
			{
				StartBattleHappening();
			}
		}
	}

	private void StartBattleHappening()
	{
		Singleton<HappeningManager>.Instance.StartBattleHappening(BattleType.BattleType_Rift, m_info.ID);
		BattleStaticVar.PreIntent = UIManager.Instance.FindUITaskWithName(typeof(RiftMapUITask).Name)?.CurrentIntent;
	}

	private bool isHardDifficult()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || m_info == null || m_info.RiftLevelInfo == null)
		{
			return false;
		}
		int num = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_FightHardRiftLevel);
		return m_info.RiftLevelInfo.DefaultNpcLevel - projectUPlayerContext.GamePlayer._0024wjD() >= num;
	}

	private bool CanSectionStart()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (m_info == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return false;
		}
		int p = 0;
		bool flag = projectUPlayerContext.GamePlayer._0024pXD(m_info.ID, out p);
		if (!flag)
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(p);
		}
		return flag;
	}

	private bool CanSectionRaid()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (m_info == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return false;
		}
		int p = 0;
		bool flag = projectUPlayerContext.GamePlayer._0024QXD(m_info.ID, 1, out p);
		if (!flag)
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(p);
		}
		return flag;
	}
}
