using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CelebrifyStoryMainUICtrl : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_stateCtrl;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_quitBtn;

	[AutoBind("./Root/GameStartButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_gameStartBtn;

	[AutoBind("./Root/GameStartButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_gameStartState;

	[AutoBind("./Root/ButtonGroup/RightBottomGroup/RewardButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_hallOfFameBtn;

	[AutoBind("./Root/ButtonGroup/RightBottomGroup/FriendnessButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_endingsCollectionBtn;

	[AutoBind("./Root/ButtonGroup/AchievementButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_achievementBtn;

	[AutoBind("./Root/MainTitleGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explanationBtn;

	public event Action EventOnQuitBtnClick;

	public event Action EventOnGameStartBtnClick;

	public event Action EventOnHallOfFameBtnClick;

	public event Action EventOnEndingCollectionBtnClick;

	public event Action EventOnAchievementBtnClick;

	public event Action EventOnExplanationBtnBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_quitBtn.onClick.AddListener(OnQuitBntClick);
		m_gameStartBtn.onClick.AddListener(OnGameStartBntClick);
		m_hallOfFameBtn.onClick.AddListener(OnHallOfFameBntClick);
		m_endingsCollectionBtn.onClick.AddListener(OnEndingCollectionBntClick);
		m_achievementBtn.onClick.AddListener(OnAchievementBntClick);
		m_explanationBtn.onClick.AddListener(OnExplanationBntClick);
	}

	public UIProcess CreateShowUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(CelebrityStoryEntryInfo p1)
	{
		SetStartGameButton(p1._0024Kgb());
	}

	private void OnQuitBntClick()
	{
		if (EventOnQuitBtnClick != null)
		{
			EventOnQuitBtnClick();
		}
	}

	private void OnGameStartBntClick()
	{
		if (EventOnGameStartBtnClick != null)
		{
			EventOnGameStartBtnClick();
		}
	}

	private void OnHallOfFameBntClick()
	{
		if (EventOnHallOfFameBtnClick != null)
		{
			EventOnHallOfFameBtnClick();
		}
	}

	private void OnEndingCollectionBntClick()
	{
		if (EventOnEndingCollectionBtnClick != null)
		{
			EventOnEndingCollectionBtnClick();
		}
	}

	private void OnAchievementBntClick()
	{
		if (EventOnAchievementBtnClick != null)
		{
			EventOnAchievementBtnClick();
		}
	}

	private void OnExplanationBntClick()
	{
		if (EventOnExplanationBtnBtnClick != null)
		{
			EventOnExplanationBtnBtnClick();
		}
	}

	private void SetStartGameButton(bool p1)
	{
		if (p1)
		{
			m_gameStartState.SetToUIStateExtra("New");
		}
		else
		{
			m_gameStartState.SetToUIStateExtra("Continue");
		}
	}
}
