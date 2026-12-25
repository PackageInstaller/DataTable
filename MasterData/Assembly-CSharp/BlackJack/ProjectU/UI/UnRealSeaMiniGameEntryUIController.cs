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

	public UIProcess CreateUIProcess(string p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiStateController, p1, p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateAchievementView(List<ILBGamePlayerProcessingMissionBase> p1, List<int> p2)
	{
		m_achievementUIController.UpdateView(p1, p2);
	}

	public void AchievementUIScrollToTop()
	{
		m_achievementUIController.m_listScrollView.ScrollToTop();
	}

	public void ClearAchievementUI()
	{
		m_achievementUIController.ClearOnClose();
	}

	public void RegisterRewardEvent(Action<int> p1)
	{
		m_achievementUIController.EventOnRewardBtnClick -= p1;
		m_achievementUIController.EventOnRewardBtnClick += p1;
	}

	public void UpdateGameNumTxt(int p1, int p2)
	{
		m_challengeNumText.text = $"{p1.ToString()}/{p2.ToString()}";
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
		m_achievementView.SetActiveSafely(p2: false);
	}

	private void OnCloseAchievementBtnClick(UIControllerBase p1)
	{
		if (EventOnAchievementCloseBtn != null)
		{
			EventOnAchievementCloseBtn();
		}
	}
}
