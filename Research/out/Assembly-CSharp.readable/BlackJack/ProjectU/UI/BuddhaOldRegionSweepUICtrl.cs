using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BuddhaOldRegionSweepUICtrl : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBlackBG;

	[AutoBind("./Detail/BottomGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnSweep;

	[AutoBind("./Detail/InfoGroup/ChallengeAchievementGroup/NumGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtAchievement;

	[AutoBind("./Detail/InfoGroup/HighestScore/NumGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtHighestScore;

	public event Action EventOnCloseBtnClicked;

	public event Action EventOnSweepBtnClicked;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetHighestScoreText(0);
		SetAchievementText(0, 0);
		SetButtonClickListener("m_btnBlackBG", OnCloseBtnClicked);
		SetButtonClickListener("m_btnSweep", OnSweepBtnClicked);
	}

	private void OnCloseBtnClicked(UIControllerBase p1)
	{
		SetActive(p1: false, p2: true);
		if (EventOnCloseBtnClicked != null)
		{
			EventOnCloseBtnClicked();
		}
	}

	private void OnSweepBtnClicked(UIControllerBase p1)
	{
		if (EventOnSweepBtnClicked != null)
		{
			EventOnSweepBtnClicked();
		}
	}

	public BuddhaOldRegionSweepUICtrl SetActive(bool p1, bool p2)
	{
		if (p2 && gameObject.activeSelf == p1)
		{
			p2 = false;
		}
		if (p2)
		{
			m_panelStateCtrl.SetToUIStateExtra(p1 ? "Show" : "Close", p2: false, p3: true, (bool flag) =>
			{
				gameObject.SetActiveSafely(p1);
			});
		}
		else
		{
			m_panelStateCtrl.SetToUIStateExtra(p1 ? "Show" : "Close", p2: true);
			gameObject.SetActiveSafely(p1);
		}
		return this;
	}

	public BuddhaOldRegionSweepUICtrl SetAchievementText(int p1, int p2)
	{
		m_txtAchievement.SetTextSafely($"{p1}/{p2}");
		return this;
	}

	public BuddhaOldRegionSweepUICtrl SetHighestScoreText(int p1)
	{
		m_txtHighestScore.SetTextSafely(p1);
		return this;
	}
}
