using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class UnRealSeaMiniGameEntryUIController : UIControllerBase
{
	public UnRealSeaMiniGameEntryUITask m_entryUITask;

	private UnRealSeaMiniGameAchievementUIController m_achievementUIController;

	[AutoBind("./Root/Detail/StartButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_startGameBtn;

	[AutoBind("./Root/Detail/AchievementButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_achievementBtn;

	public ButtonEx m_descriptionBtn;

	[AutoBind("./Root/Detail/AchievementView", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_achievementView;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateController;

	[AutoBind("./Root/Detail/AchievementView/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./Root/Detail/TextGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_desButton;

	[AutoBind("./Root/Detail/ChallengePanel/ChallengeNumText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_challengeNumText;

	public event Action EventOnAchievementCloseBtn;

	public UIProcess CreateUIProcess(string _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiStateController, _1, false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateAchievementView(List<ILBGamePlayerProcessingMissionBase> _1, List<int> _1)
	{
		m_achievementUIController.UpdateView(_1, _1);
	}

	public void AchievementUIScrollToTop()
	{
		m_achievementUIController.m_listScrollView.ScrollToTop();
	}

	public void ClearAchievementUI()
	{
		m_achievementUIController.ClearOnClose();
	}

	public void RegisterRewardEvent(Action<int> _1)
	{
		m_achievementUIController.EventOnRewardBtnClick -= _1;
		m_achievementUIController.EventOnRewardBtnClick += _1;
	}

	public void UpdateGameNumTxt(int _1, int _1)
	{
		m_challengeNumText.text = $"{_1.ToString()}/{_1.ToString()}";
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitEntryUI();
	}

	private void InitEntryUI()
	{
		m_achievementUIController = GameObjectUtility.AddControllerToGameObject<UnRealSeaMiniGameAchievementUIController>(m_achievementView);
		m_achievementUIController.m_entryUITask = m_entryUITask;
		m_achievementUIController.SetButtonClickListener("m_backButton", OnCloseAchievementBtnClick);
		m_achievementView.SetActiveSafely(_1: false);
	}

	private void OnCloseAchievementBtnClick(UIControllerBase _1)
	{
		if (EventOnAchievementCloseBtn != null)
		{
			EventOnAchievementCloseBtn();
		}
	}
}
