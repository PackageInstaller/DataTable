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

	private void OnCloseBtnClicked(UIControllerBase _1)
	{
		SetActive(false, true);
		if (EventOnCloseBtnClicked != null)
		{
			EventOnCloseBtnClicked();
		}
	}

	private void OnSweepBtnClicked(UIControllerBase _1)
	{
		if (EventOnSweepBtnClicked != null)
		{
			EventOnSweepBtnClicked();
		}
	}

	public BuddhaOldRegionSweepUICtrl SetActive(bool _1, bool _1)
	{
		if (_1 && gameObject.activeSelf == _1)
		{
			_1 = false;
		}
		if (_1)
		{
			m_panelStateCtrl.SetToUIStateExtra(_1 ? "Show" : "Close", _1: false, _1: true, delegate
			{
				gameObject.SetActiveSafely(_1);
			});
		}
		else
		{
			m_panelStateCtrl.SetToUIStateExtra(_1 ? "Show" : "Close", true);
			gameObject.SetActiveSafely(_1);
		}
		return this;
	}

	public BuddhaOldRegionSweepUICtrl SetAchievementText(int _1, int _1)
	{
		m_txtAchievement.SetTextSafely($"{_1}/{_1}");
		return this;
	}

	public BuddhaOldRegionSweepUICtrl SetHighestScoreText(int _1)
	{
		m_txtHighestScore.SetTextSafely(_1);
		return this;
	}
}
