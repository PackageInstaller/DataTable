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

public class UnRealSeaSanGuoXHCMLevelPanelUIController : UIControllerBase
{
	public Action<int, int> EventOnBattleButtonClick;

	public Action<int> EventOnSectionButtonClick;

	private UnRealSeaSanGuoXHCMChapterInfo m_chapterInfo;

	private int m_settingId;

	private int m_dropId;

	private int m_currentLevelId;

	private List<CommonUIStateController> m_rewardItemStateCtrls = new List<CommonUIStateController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bigNodeBtn;

	[AutoBind("./TypeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_typeController;

	[AutoBind("./IconImageGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_iconController;

	[AutoBind("./Count/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_indexTxt;

	[AutoBind("./FlagGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_starStateCtrl;

	[AutoBind("./NameGoup/Name/ClearImage", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_completeObj;

	[AutoBind("./NameGoup/Name/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_title;

	[AutoBind("./NameGoup/RewardPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_levelPanelCtrl;

	[AutoBind("./NameGoup/RewardPanel/Root/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_levelButtonTopRoot;

	[AutoBind("./NameGoup/RewardPanel/Root/ButtonGroup/Root/NormalButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_levelButtonNormal;

	[AutoBind("./NameGoup/RewardPanel/Root/ButtonGroup/Root/ChallengeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_levelButtonHard;

	[AutoBind("./NameGoup/RewardPanel/Root/ButtonGroup/Root/GuiZhenButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_levelButtonDifficult;

	[AutoBind("./NameGoup/RewardPanel/Root/ButtonGroup/LevelRoot", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_npcLevelRoot;

	[AutoBind("./NameGoup/RewardPanel/Root/ButtonGroup/LevelRoot/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_npcLevelTxt;

	[AutoBind("./NameGoup/RewardPanel/Root/DetailGroup/Engry", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_energyGroup;

	[AutoBind("./NameGoup/RewardPanel/Root/DetailGroup/Engry/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyValueText;

	[AutoBind("./NameGoup/RewardPanel/Root/DetailGroup/BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_levelBattleBtn;

	[AutoBind("./NameGoup/RewardPanel/Root/DetailGroup/BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_levelBattleBtnCtrl;

	[AutoBind("./NameGoup/RewardPanel/Root/DetailGroup/ItemGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_levelReward1;

	[AutoBind("./NameGoup/RewardPanel/Root/DetailGroup/ItemGroup/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_levelReward2;

	[AutoBind("./NameGoup/RewardPanel/Root/DetailGroup/ItemGroup/Item3", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_levelReward3;

	public ConfigDataUnrealSeaInfo SeaInfoCnf { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rewardItemStateCtrls.Add(m_levelReward1);
		m_rewardItemStateCtrls.Add(m_levelReward2);
		m_rewardItemStateCtrls.Add(m_levelReward3);
		m_levelButtonNormal.onClick.AddListener(() =>
		{
			OnLevelButtonClick(UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Scenario);
		});
		m_levelButtonHard.onClick.AddListener(() =>
		{
			OnLevelButtonClick(UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Hard);
		});
		m_levelButtonDifficult.onClick.AddListener(() =>
		{
			OnLevelButtonClick(UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Difficult);
		});
		m_bigNodeBtn.onClick.AddListener(OnBigNodeBtnClick);
		m_levelBattleBtn.onClick.AddListener(OnLevelBattleBtnClick);
	}

	public void UpdateLevel(int p1, int p2, UnRealSeaSanGuoXHCMChapterInfo p3)
	{
		if (p3 == null)
		{
			return;
		}
		m_settingId = p1;
		m_chapterInfo = p3;
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(p3.ChapterId);
		if (configDataUnrealSeaInfo == null)
		{
			return;
		}
		SeaInfoCnf = configDataUnrealSeaInfo;
		m_indexTxt.SetTextSafely(configDataUnrealSeaInfo.Name);
		UpdateChapterTitle(m_chapterInfo.GetShowLevelID());
		bool isCompletedEx = p3.IsCompletedEx;
		m_completeObj.SetActiveSafely(isCompletedEx);
		UpdateTypeDetail(p1: false);
		m_iconController.SetToUIStateExtra(configDataUnrealSeaInfo.Scenario);
		if (!p3.IsDialgueChapter && p3.IsCompleteFirstLevel() && p3.LevelIdList.Count > 1)
		{
			_ = p3.LevelIdList;
			ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(p3.LevelIdList.get_Item(1));
			bool flag = configDataUnrealSeaLevelInfo != null && configDataUnrealSeaLevelInfo.ShowType == UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Difficult;
			if (!GameStaticVar.gamePlayer._0024qae(p3.LevelIdList.get_Item(1)))
			{
				m_starStateCtrl.SetToUIStateExtra("Normal");
			}
			else
			{
				m_starStateCtrl.SetToUIStateExtra(flag ? "GuiZhen" : "Hard");
			}
		}
		else
		{
			m_starStateCtrl.SetActiveSafely(p2: false);
		}
		ShowLevelDetail(p1: false, p2: true);
	}

	public void ShowLevelDetail(bool p1, bool p2 = false)
	{
		if (p1)
		{
			if (m_chapterInfo != null)
			{
				if (!m_chapterInfo.IsUnlocked(out var p3))
				{
					CommonUtility.ShowErrorCodeStringInfo(p3);
				}
				else
				{
					UpdateLevelDetail(m_settingId, m_chapterInfo.GetShowLevelID());
				}
			}
		}
		else
		{
			bool flag = m_chapterInfo.IsUnlocked(out var _);
			m_mainStateController.SetToUIStateExtra(flag ? "Normal" : "Lock");
			m_levelPanelCtrl.SetToUIStateExtra("Close", p2, p3: true, (bool flag2) =>
			{
				m_levelPanelCtrl.SetActiveSafely(p2: false);
			});
		}
	}

	private void OnBigNodeBtnClick()
	{
		if (m_chapterInfo != null)
		{
			if (!m_chapterInfo.IsUnlocked(out var p))
			{
				CommonUtility.ShowErrorCodeStringInfo(p);
			}
			else
			{
				EventOnSectionButtonClick?.Invoke(m_chapterInfo.ChapterId);
			}
		}
	}

	private void OnLevelBattleBtnClick()
	{
		if (m_chapterInfo != null)
		{
			EventOnBattleButtonClick?.Invoke(m_chapterInfo.ChapterId, m_currentLevelId);
		}
	}

	private void OnLevelButtonClick(UnrealSeaLevelInfotShowType p1)
	{
		if (m_chapterInfo == null)
		{
			return;
		}
		List<int> levelIdList = m_chapterInfo.LevelIdList;
		int num = 0;
		foreach (int item in levelIdList)
		{
			ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(item);
			if (configDataUnrealSeaLevelInfo != null && configDataUnrealSeaLevelInfo.ShowType == p1)
			{
				num = item;
				break;
			}
		}
		if (num > 0)
		{
			UpdateLevelDetail(m_settingId, num);
		}
	}

	private void UpdateChapterTitle(int p1)
	{
		ConfigDataUnrealSeaInfo configData = m_chapterInfo.ConfigData;
		if (configData == null)
		{
			return;
		}
		if (m_chapterInfo.IsDialgueChapter)
		{
			ConfigDataUnrealSeaDialogSectionInfo configDataUnrealSeaDialogSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(configData.DialogSectionId);
			m_title.SetTextSafely((configDataUnrealSeaDialogSectionInfo != null && !string.IsNullOrEmpty(configDataUnrealSeaDialogSectionInfo.Name)) ? configDataUnrealSeaDialogSectionInfo.Name : configData.Name);
			return;
		}
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(configData.BattleSectionId);
		if (configDataUnrealSeaBattleSectionInfo != null && !string.IsNullOrEmpty(configDataUnrealSeaBattleSectionInfo.Name))
		{
			m_title.SetTextSafely(configDataUnrealSeaBattleSectionInfo.Name);
			return;
		}
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(p1);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ((configDataUnrealSeaLevelInfo != null) ? ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataUnrealSeaLevelInfo.BattleSceneId) : null);
		m_title.SetTextSafely((configDataBattleSceneInfo != null) ? configDataBattleSceneInfo.SceneName : configData.Name);
	}

	private void UpdateLevelDetail(int p1, int p2)
	{
		if (m_chapterInfo == null)
		{
			return;
		}
		bool isDialgueChapter = m_chapterInfo.IsDialgueChapter;
		bool flag = false;
		int num = 0;
		UpdateChapterTitle(p2);
		m_mainStateController.SetToUIStateExtra("Choose");
		m_levelPanelCtrl.SetToUIStateExtra("Show", p2: false, p3: false);
		m_levelBattleBtnCtrl.SetToUIStateExtra(isDialgueChapter ? "Dialog" : "Battle");
		m_levelButtonTopRoot.SetActiveSafely(p2: false);
		if (isDialgueChapter)
		{
			flag = m_chapterInfo.IsCompleted;
			ConfigDataUnrealSeaDialogSectionInfo configDataUnrealSeaDialogSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(m_chapterInfo.ConfigData.DialogSectionId);
			if (configDataUnrealSeaDialogSectionInfo != null)
			{
				num = (UnRealSea3DBLZCUtil.IsPermanentSetting(p1) ? configDataUnrealSeaDialogSectionInfo.CommonRewardDropId : configDataUnrealSeaDialogSectionInfo.RewardDropId);
			}
		}
		else
		{
			ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(p2);
			if (configDataUnrealSeaLevelInfo == null)
			{
				return;
			}
			if (configDataUnrealSeaLevelInfo != null)
			{
				flag = GameStaticVar.gamePlayer._0024qae(p2);
				m_energyValueText.text = (flag ? "0" : configDataUnrealSeaLevelInfo.FirstEnergySuccess.ToString());
				m_energyGroup.SetActiveSafely(!flag);
				num = ((p1 > 0 && UnRealSea3DBLZCUtil.IsPermanentSetting(p1)) ? configDataUnrealSeaLevelInfo.CommonFirstRewardDropId : configDataUnrealSeaLevelInfo.FirstRewardDropId);
			}
		}
		if (!isDialgueChapter && m_chapterInfo.LevelIdList.Count > 1 && m_chapterInfo.IsCompleteFirstLevel())
		{
			m_levelButtonTopRoot.SetActiveSafely(p2: true);
			ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(p2);
			ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo3 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(m_chapterInfo.LevelIdList.get_Item(1));
			ButtonEx buttonEx;
			if (configDataUnrealSeaLevelInfo2.ShowType == UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Scenario)
			{
				buttonEx = m_levelButtonNormal;
			}
			else
			{
				buttonEx = ((configDataUnrealSeaLevelInfo2.ShowType == UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Hard) ? m_levelButtonHard : m_levelButtonDifficult);
			}
			bool flag2 = configDataUnrealSeaLevelInfo3 != null && configDataUnrealSeaLevelInfo3.ShowType == UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Hard;
			bool flag3 = configDataUnrealSeaLevelInfo3 != null && configDataUnrealSeaLevelInfo3.ShowType == UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Difficult;
			m_levelButtonHard.SetActiveSafely(flag2);
			m_levelButtonDifficult.SetActiveSafely(flag3);
			m_levelButtonNormal.GetComponent<CommonUIStateController>().SetToUIStateExtra((buttonEx == m_levelButtonNormal) ? "Select" : "Unselect");
			if (flag2)
			{
				m_levelButtonHard.GetComponent<CommonUIStateController>().SetToUIStateExtra((buttonEx == m_levelButtonHard) ? "Select" : "Unselect");
			}
			if (flag3)
			{
				m_levelButtonDifficult.GetComponent<CommonUIStateController>().SetToUIStateExtra((buttonEx == m_levelButtonDifficult) ? "Select" : "Unselect");
			}
			m_npcLevelRoot.SetActiveSafely(configDataUnrealSeaLevelInfo2.ShowType != UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Scenario);
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataUnrealSeaLevelInfo2.BattleSceneId);
			m_npcLevelTxt.text = string.Format(StringTableId.StringTableId_LevelFormat.GetString(), configDataBattleSceneInfo.DefaultNpcLevel);
		}
		if (m_dropId == num)
		{
			_ = p2 == m_currentLevelId;
		}
		else
			_ = 0;
		m_dropId = num;
		m_currentLevelId = p2;
		CommonLogicUtil.ConvertDropIdToBagItemBase(num, out var p3);
		int num2 = Mathf.Min(m_rewardItemStateCtrls.Count, p3.Count);
		for (int i = 0; i < num2; i++)
		{
			BagItem bagItem = p3.get_Item(i);
			CommonUIStateController commonUIStateController = m_rewardItemStateCtrls.get_Item(i);
			CommonItemIconUIController componentInChildren = commonUIStateController.gameObject.GetComponentInChildren<CommonItemIconUIController>();
			if (null == componentInChildren)
			{
				Transform transform = commonUIStateController.transform.Find("ItemDummy");
				transform = ((null == transform) ? commonUIStateController.transform : transform);
				componentInChildren = CommonItemIconUIController.CreateItemIcon(transform, bagItem, p3: true, p4: true);
			}
			else
			{
				componentInChildren.SetItemInfo(bagItem);
			}
			commonUIStateController.SetToUIStateExtra(flag ? "Got" : "Normal");
		}
		for (int j = num2; j < m_rewardItemStateCtrls.Count; j++)
		{
			m_rewardItemStateCtrls.get_Item(j).SetToUIStateExtra("Normal", p2: true);
			m_rewardItemStateCtrls.get_Item(j).SetActiveSafely(p2: false);
		}
	}

	private void UpdateTypeDetail(bool p1)
	{
		bool isDialgueChapter = m_chapterInfo.IsDialgueChapter;
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(m_chapterInfo.ConfigData.BattleSectionId);
		bool flag = configDataUnrealSeaBattleSectionInfo != null && configDataUnrealSeaBattleSectionInfo.ShowType == UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Boss;
		int p2 = 0;
		bool flag2 = p1 || (!m_chapterInfo.IsCompleted && m_chapterInfo.IsUnlocked(out p2));
		m_typeController.SetActiveSafely(flag2);
		if (flag2)
		{
			CommonUIStateController typeController = m_typeController;
			string p3;
			if (isDialgueChapter)
			{
				p3 = "Book";
			}
			else
			{
				p3 = (flag ? "Boss" : "Battle");
			}
			typeController.SetToUIStateExtra(p3);
		}
	}
}
