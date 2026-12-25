using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SeasonAchievementDataUIController : UIControllerBase
{
	private GameObjectPool<SeasonDataAchievementTagUIController> m_tagPool = new GameObjectPool<SeasonDataAchievementTagUIController>();

	private GameObjectPool<SeasonDataAchievementProgressUIController> m_progressPool = new GameObjectPool<SeasonDataAchievementProgressUIController>();

	private List<SeasonDataAchievementTagGroupUIController> m_tagGroupCtrls = new List<SeasonDataAchievementTagGroupUIController>();

	private bool m_isSettingMode;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgBtn;

	[AutoBind("./FrameAndHeadPanel/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./FrameAndHeadPanel/BGImages/ToggleGroup/HeadToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_defaultToggleBtn;

	[AutoBind("./FrameAndHeadPanel/BGImages/ToggleGroup/FrameToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_settingToggleBtn;

	[AutoBind("./FrameAndHeadPanel/BGImages/ToggleGroup/HeadToggle", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_defaultToggleBtnState;

	[AutoBind("./FrameAndHeadPanel/BGImages/ToggleGroup/FrameToggle", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_settingToggleBtnState;

	[AutoBind("./FrameAndHeadPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_tabContentState;

	[AutoBind("./FrameAndHeadPanel/NameTagScrollView/Viewport/Content/ItemGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_achieveTagProto;

	[AutoBind("./FrameAndHeadPanel/NameTagScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_achieveTagRoot;

	[AutoBind("./FrameAndHeadPanel/ChengJiuScrollView/Viewport/Content/MissionItemPrefab", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_achieveProgressProto;

	[AutoBind("./FrameAndHeadPanel/ChengJiuScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_achieveProgressRoot;

	[AutoBind("./HeadPanel", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_selectedTagsRoot;

	[AutoBind("./FrameAndHeadPanel/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_saveBtn;

	[AutoBind("./FrameAndHeadPanel/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_saveBtnState;

	public List<int> InitUnlockAchIds => GameStaticVar.gamePlayer._0024KYD()?.AchieveTagIds ?? new List<int>();

	public List<int> CurrentSelectedTagIds => (from p1 in m_tagGroupCtrls
		where p1.TagId >= 0
		select p1.TagId).ToList();

	public Action<List<int>> ActionOnCloseBtnClick { get; set; }

	public Action<List<int>> ActionOnSaveBtnClick { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bgBtn.AddClickListener(OnCloseBtnClick);
		m_closeBtn.AddClickListener(OnCloseBtnClick);
		m_saveBtn.AddClickListener(OnSaveBtnClick);
		m_defaultToggleBtn.AddClickListener(() =>
		{
			m_isSettingMode = false;
			OnChangeToAchieveListTag();
		});
		m_settingToggleBtn.AddClickListener(() =>
		{
			m_isSettingMode = true;
			UpdateTabContent();
		});
		for (int num = 0; num < m_selectedTagsRoot.childCount; num++)
		{
			GameObject gameObject = m_selectedTagsRoot.GetChild(num).gameObject;
			if (gameObject.name.StartsWith("TagGroup"))
			{
				SeasonDataAchievementTagGroupUIController seasonDataAchievementTagGroupUIController = gameObject.AddPrefabController<SeasonDataAchievementTagGroupUIController>();
				seasonDataAchievementTagGroupUIController.ActionOnRemoveBtnClick = OnRemoveBtnClick;
				m_tagGroupCtrls.Add(seasonDataAchievementTagGroupUIController);
			}
		}
		m_tagPool.Setup(m_achieveTagProto, m_achieveTagRoot);
		m_progressPool.Setup(m_achieveProgressProto, m_achieveProgressRoot);
	}

	public void ShowUI(bool p1 = false, bool p2 = false)
	{
		m_mainState.SetToUIStateExtra("Show", p2);
		m_isSettingMode = p1;
		m_saveBtn.SetActiveSafely(p2: false);
		UpdateTabContent();
	}

	public void CloseUI(Action p1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (flag)
			{
				p1?.Invoke();
			}
		});
	}

	private void OnSaveBtnClick()
	{
		if (!m_saveBtnState.CheckCurrentUIState("Grey"))
		{
			ActionOnSaveBtnClick?.Invoke(CurrentSelectedTagIds);
		}
	}

	private void OnCloseBtnClick()
	{
		ActionOnCloseBtnClick?.Invoke(CurrentSelectedTagIds);
	}

	private void UpdateTabContent()
	{
		m_tabContentState.SetToUIStateExtra(m_isSettingMode ? "Common" : "List");
		PeakArenaAchieveInfo peakArenaAchieveInfo = GameStaticVar.gamePlayer._0024KYD();
		m_tagPool.Deactive();
		m_progressPool.Deactive();
		if (m_isSettingMode)
		{
			m_saveBtn.SetActiveSafely(p2: true);
			m_saveBtnState.SetToUIStateExtra("Grey");
			m_defaultToggleBtnState.SetToUIStateExtra("Unselect");
			m_settingToggleBtnState.SetToUIStateExtra("Select");
			if (peakArenaAchieveInfo == null || peakArenaAchieveInfo.UnlockAchIds.Count == 0)
			{
				m_tabContentState.SetToUIStateExtra("None");
				foreach (SeasonDataAchievementTagGroupUIController tagGroupCtrl in m_tagGroupCtrls)
				{
					tagGroupCtrl.UpdateInfo(0, m_isSettingMode);
				}
			}
			else
			{
				foreach (int item in peakArenaAchieveInfo.UnlockAchIds.OrderBy((int p1) => p1))
				{
					SeasonDataAchievementTagUIController seasonDataAchievementTagUIController = m_tagPool.Allocate();
					seasonDataAchievementTagUIController.UpdateInfo(item, peakArenaAchieveInfo.AchieveTagIds.Contains(item));
					seasonDataAchievementTagUIController.ActionOnBtnClick = OnTagBtnClick;
				}
			}
		}
		else
		{
			m_saveBtn.SetActiveSafely(p2: false);
			m_defaultToggleBtnState.SetToUIStateExtra("Select");
			m_settingToggleBtnState.SetToUIStateExtra("Unselect");
			foreach (ConfigDataPeakArenaAchieveInfo item2 in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaAchieveInfo().Values.OrderBy((ConfigDataPeakArenaAchieveInfo p1) => GameStaticVar.gamePlayer._0024TyD(p1.RelatedMissionId)).ToList())
			{
				m_progressPool.Allocate().UpdateInfo(item2);
			}
		}
		for (int num = 0; num < m_tagGroupCtrls.Count; num++)
		{
			if (peakArenaAchieveInfo != null && peakArenaAchieveInfo.AchieveTagIds.Count <= num)
			{
				m_tagGroupCtrls.get_Item(num).UpdateInfo(0, m_isSettingMode);
			}
			else
			{
				m_tagGroupCtrls.get_Item(num).UpdateInfo(peakArenaAchieveInfo?.AchieveTagIds.get_Item(num) ?? 0, m_isSettingMode);
			}
		}
	}

	private void OnTagBtnClick(int p1)
	{
		if (!m_isSettingMode)
		{
			return;
		}
		SeasonDataAchievementTagUIController seasonDataAchievementTagUIController = m_tagPool.GetList().FirstOrDefault((SeasonDataAchievementTagUIController seasonDataAchievementTagUIController2) => seasonDataAchievementTagUIController2.gameObject.activeSelf && seasonDataAchievementTagUIController2.TagId == p1);
		if (seasonDataAchievementTagUIController == null)
		{
			return;
		}
		SeasonDataAchievementTagGroupUIController seasonDataAchievementTagGroupUIController = m_tagGroupCtrls.FirstOrDefault((SeasonDataAchievementTagGroupUIController seasonDataAchievementTagGroupUIController3) => seasonDataAchievementTagGroupUIController3.TagId == p1);
		if (seasonDataAchievementTagGroupUIController != null)
		{
			seasonDataAchievementTagGroupUIController.UpdateInfo(0, m_isSettingMode);
			seasonDataAchievementTagUIController.UpdateInfo(p1, p2: false);
			m_saveBtnState.SetToUIStateExtra("Normal");
			return;
		}
		SeasonDataAchievementTagGroupUIController seasonDataAchievementTagGroupUIController2 = m_tagGroupCtrls.FirstOrDefault((SeasonDataAchievementTagGroupUIController seasonDataAchievementTagGroupUIController3) => seasonDataAchievementTagGroupUIController3.TagId <= 0);
		if (seasonDataAchievementTagGroupUIController2 != null)
		{
			seasonDataAchievementTagGroupUIController2.UpdateInfo(p1, m_isSettingMode);
			seasonDataAchievementTagUIController.UpdateInfo(p1, p2: true);
			m_saveBtnState.SetToUIStateExtra("Normal");
		}
	}

	private void OnRemoveBtnClick(int p1)
	{
		foreach (SeasonDataAchievementTagGroupUIController tagGroupCtrl in m_tagGroupCtrls)
		{
			if (tagGroupCtrl.TagId == p1)
			{
				tagGroupCtrl.UpdateInfo(0, m_isSettingMode);
			}
		}
		SeasonDataAchievementTagUIController seasonDataAchievementTagUIController = m_tagPool.GetList().FirstOrDefault((SeasonDataAchievementTagUIController seasonDataAchievementTagUIController2) => seasonDataAchievementTagUIController2.gameObject.activeSelf && seasonDataAchievementTagUIController2.TagId == p1);
		seasonDataAchievementTagUIController?.UpdateInfo(seasonDataAchievementTagUIController.TagId, p2: false);
		m_saveBtnState.SetToUIStateExtra("Normal");
	}

	private void OnChangeToAchieveListTag()
	{
		int count = Math.Max(0, CurrentSelectedTagIds.Count - InitUnlockAchIds.Count);
		List<int> second = InitUnlockAchIds.Concat(Enumerable.Repeat(0, count)).ToList();
		if (!CurrentSelectedTagIds.SequenceEqual(second))
		{
			MessageBox.Show(StringTableId.StringTableId_SeasonDataAchieveTagSaveTip, () =>
			{
				new PeakArenaAchieveTagSetReqNetTask(CurrentSelectedTagIds).Send((PeakArenaAchieveTagSetReqNetTask p1) =>
				{
					if (p1 != null && p1.Result == 0)
					{
						UpdateTabContent();
					}
				});
			}, UpdateTabContent);
		}
		else
		{
			UpdateTabContent();
		}
	}
}
