using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RiftReviewDifficultySelectionUIController : UIControllerBase
{
	private StateToggleGroup m_toggleGroup = new StateToggleGroup();

	private RiftChapterDifficult m_currDifficulty = RiftChapterDifficult.RiftChapterDifficult_Hard;

	private RiftChapterDifficult m_selectedDifficulty = RiftChapterDifficult.RiftChapterDifficult_Hard;

	private List<Text> m_levelText = new List<Text>();

	private List<Transform> m_awardGroup = new List<Transform>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIStateController;

	[AutoBind("./Detail/MidGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_currLevelUIStateController;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackBGButton;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_confirmBtn;

	[AutoBind("./Detail/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_cancelBtn;

	[AutoBind("./Detail/MidGroup/HardGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_hardButton;

	[AutoBind("./Detail/MidGroup/ChallengeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_challengeButton;

	[FormerlySerializedAs("m_hardImageGroup")]
	[AutoBind("./Detail/MidGroup/HardGroup/AwardGroup/AwardImageDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_hardAwardImageGroup;

	[AutoBind("./Detail/MidGroup/ChallengeGroup/AwardGroup/AwardImageDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_challengeAwardImageGroup;

	[AutoBind("./Detail/MidGroup/HardGroup/LevelGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_hardLevelText;

	[AutoBind("./Detail/MidGroup/ChallengeGroup/LevelGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_challengeLevelText;

	public event Action<RiftChapterDifficult> EventOnConfirmButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_toggleGroup._0024USb(m_challengeButton);
		m_toggleGroup._0024USb(m_hardButton);
		m_hardButton._0024xSb(RiftChapterDifficult.RiftChapterDifficult_Hard);
		m_challengeButton._0024xSb(RiftChapterDifficult.RiftChapterDifficult_Difficult);
		m_toggleGroup.actionOnSelectionChanged = OnSelectionChanged;
		m_levelText.AddRange(new Text[2] { m_hardLevelText, m_challengeLevelText });
		m_awardGroup.AddRange(new Transform[2] { m_hardAwardImageGroup, m_challengeAwardImageGroup });
		SetButtonClickListener("m_confirmBtn", OnConfirmButtonClick);
	}

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIStateController, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(RiftChapterDifficult _1, RiftChapterDifficult _1)
	{
		m_selectedDifficulty = _1;
		m_currDifficulty = _1;
		UpdateLevelUIState();
		UpdateLevelText();
		UpdateLevelAwardImage();
	}

	private void UpdateLevelUIState()
	{
		switch (m_selectedDifficulty)
		{
		case RiftChapterDifficult.RiftChapterDifficult_Hard:
			m_toggleGroup._0024tSb(m_hardButton, _1: true);
			break;
		case RiftChapterDifficult.RiftChapterDifficult_Difficult:
			m_toggleGroup._0024tSb(m_challengeButton, _1: true);
			break;
		}
		switch (m_currDifficulty)
		{
		case RiftChapterDifficult.RiftChapterDifficult_Hard:
			m_currLevelUIStateController.SetToUIStateExtra("Hard", true);
			break;
		case RiftChapterDifficult.RiftChapterDifficult_Difficult:
			m_currLevelUIStateController.SetToUIStateExtra("Challenge", true);
			break;
		case RiftChapterDifficult.RiftChapterDifficult_Normal:
			break;
		}
	}

	private void UpdateLevelText()
	{
		int num = 0;
		foreach (ConfigDataRiftReviewDifficultyInfo value in ConfigDataLoader.Instance.GetAllConfigDataRiftReviewDifficultyInfo().Values)
		{
			m_levelText.get_Item(num).text = value.RecommendLevel.ToString();
			num++;
		}
	}

	private void UpdateLevelAwardImage()
	{
		int num = 0;
		foreach (ConfigDataRiftReviewDifficultyInfo value in ConfigDataLoader.Instance.GetAllConfigDataRiftReviewDifficultyInfo().Values)
		{
			Image[] componentsInChildren = m_awardGroup.get_Item(num).GetComponentsInChildren<Image>();
			RepeatedField<RiftShowReward> maxReward = value.MaxReward;
			int num2 = 0;
			foreach (RiftShowReward item in maxReward)
			{
				Sprite sprite = AssetUtility.GetSprite(UIUtility.GetItemIcon(item.ItemId, ItemType.ItemType_Item));
				if (sprite != null)
				{
					componentsInChildren[num2].sprite = sprite;
					componentsInChildren[num2].SetEnableSafely(_1: true);
				}
				else
				{
					componentsInChildren[num2].sprite = null;
					componentsInChildren[num2].color = Color.white;
					componentsInChildren[num2].SetEnableSafely(_1: true);
				}
				num2++;
			}
			num++;
		}
	}

	private void OnConfirmButtonClick(UIControllerBase _1)
	{
		if (EventOnConfirmButtonClick != null)
		{
			EventOnConfirmButtonClick(m_selectedDifficulty);
		}
	}

	private void OnSelectionChanged(ToggleStateBtnUIController _1)
	{
		m_selectedDifficulty = (RiftChapterDifficult)_1._0024XSb();
	}
}
