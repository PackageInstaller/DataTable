using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XuanYuanSwordMainUIController : UIControllerBase
{
	private static string m_buttonNormalStateName = "Select";

	private static string m_buttonLockStateName = "Lock";

	private static string m_buttonDoingStateName = "Doing";

	[AutoBind("./RightButtonGroup/StoryButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStoryButtonStateCtrl;

	[AutoBind("./RightButtonGroup/BossButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bossChallengeStateCtrl;

	[AutoBind("./LeftButtonGroup/StoreButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_storeButton;

	[AutoBind("./LeftButtonGroup/MagicButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_illustratedBookButton;

	[AutoBind("./LeftButtonGroup/ChallengeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_challengeRewardButton;

	[AutoBind("./RightButtonGroup/StoryButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_mainStoryButton;

	[AutoBind("./RightButtonGroup/BossButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bossChallengeButton;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./PlayerCurrency/Times/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_remainTime;

	[AutoBind("./RightButtonGroup/BossButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bossChallengeRedPoint;

	[AutoBind("./RightButtonGroup/GiftTreeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_talentTreeButton;

	[AutoBind("./RightButtonGroup/GiftTreeButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_talentTreeButtonState;

	public event Action EventOnMainStoryButtonClick;

	public event Action EventOnBossChallengeButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_mainStoryButton", OnMainStoryButtonClick);
		SetButtonClickListener("m_bossChallengeButton", OnBossChallengeButtonClick);
	}

	public UIProcess GetShowOrHideUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdateRemainChallengeTime(int p1, int p2)
	{
		m_remainTime.text = $"<color=#F39800FF>{p1}</color>/{p2}";
	}

	public void UpdateButtonState(int p1)
	{
		m_mainStoryButtonStateCtrl.SetToUIStateExtra(XuanYuanSwordMainUtil.IsClimbingTower(p1) ? m_buttonDoingStateName : m_buttonNormalStateName);
		m_bossChallengeStateCtrl.SetToUIStateExtra(XianJianChallengeUtils.CheckXianJianChallenge(p1: false) ? m_buttonNormalStateName : m_buttonLockStateName);
		m_talentTreeButtonState.SetToUIStateExtra(XuanYuanSwordMainUtil.IsClimbingTower(p1) ? "Lock" : "Normal");
	}

	private void OnMainStoryButtonClick(UIControllerBase p1)
	{
		if (EventOnMainStoryButtonClick != null)
		{
			EventOnMainStoryButtonClick();
		}
	}

	private void OnBossChallengeButtonClick(UIControllerBase p1)
	{
		if (EventOnBossChallengeButtonClick != null)
		{
			EventOnBossChallengeButtonClick();
		}
	}
}
