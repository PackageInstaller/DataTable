using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class SBSectReportItemDetailUIController : ScrollItemBaseUIController
{
	public Action<ulong> ActionOnRevengeBtnClick;

	public Action<SBSectChallengeReportCityInfo> ActionOnShareClick;

	public Action<SBSectChallengeReportCityInfo> ActionOnPlayClick;

	private ulong m_instanceId;

	private SBSectChallengeReportCityInfo m_cityData;

	[AutoBind("./RevengeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_revengeBtn;

	[AutoBind("./RevengeButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_revengeBtnState;

	[AutoBind("./ReviewButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_reviewButtonBtn;

	[AutoBind("./ReviewButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_reviewButtonBtnState;

	[AutoBind("./ShareButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_shareButtonButtonBtn;

	[AutoBind("./StateTextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./PosGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_posCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_revengeBtn.OnClick.AddListener(OnRevengeBtnClick);
		m_reviewButtonBtn.OnClick.AddListener(OnReviewBtnClick);
		m_shareButtonButtonBtn.OnClick.AddListener(OnShareBtnClick);
	}

	public void UpdateView(SBSectChallengeReportCityInfo _1, SBSectChallengeReportInfo _1, bool _1)
	{
		m_cityData = _1;
		m_instanceId = 0uL;
		if (_1 == null || !(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		m_instanceId = _1.Id;
		string text = projectUPlayerContext.GamePlayer._0024ojD();
		m_reviewButtonBtn.SetActiveSafely(_1 != null);
		m_shareButtonButtonBtn.SetActiveSafely(_1 != null);
		_ = _1.AttackPlayer.UserId;
		bool flag = _1 == null;
		SBSectChallengeReportRevengeState sBSectChallengeReportRevengeState = _1._0024wlb(text);
		bool flag2 = (!flag && sBSectChallengeReportRevengeState != SBSectChallengeReportRevengeState.None) & _1;
		m_revengeBtn.SetActiveSafely(flag2 && projectUPlayerContext.GamePlayer._0024NDe());
		if (m_revengeBtn.gameObject.activeSelf)
		{
			m_revengeBtn.interactable = sBSectChallengeReportRevengeState == SBSectChallengeReportRevengeState.CanRevenge;
			CommonUIStateController revengeBtnState = m_revengeBtnState;
			string text2;
			if (m_revengeBtn.interactable)
			{
				text2 = "Normal";
			}
			else
			{
				text2 = ((sBSectChallengeReportRevengeState == SBSectChallengeReportRevengeState.BeRevenged) ? "Grey2" : "Grey");
			}
			revengeBtnState.SetToUIStateExtra(text2);
		}
		int num = 1;
		string text3;
		if (flag || _1.CityId == num)
		{
			text3 = "Sect";
		}
		else if (_1.CityId == 2)
		{
			text3 = "Front";
		}
		else
		{
			text3 = ((_1.CityId == 3) ? "Middle" : "Back");
		}
		m_posCtrl.SetToUIStateExtra(text3);
		bool flag3 = !flag && _1.IsWin;
		string text4;
		if (flag)
		{
			text4 = "Run";
		}
		else
		{
			text4 = (flag3 ? "Win" : "Lose");
		}
		m_stateCtrl.SetToUIStateExtra(text4);
	}

	private void OnRevengeBtnClick()
	{
		if (m_instanceId != 0L && ActionOnRevengeBtnClick != null)
		{
			ActionOnRevengeBtnClick(m_instanceId);
		}
	}

	private void OnReviewBtnClick()
	{
		if (m_cityData != null && ActionOnPlayClick != null)
		{
			ActionOnPlayClick(m_cityData);
		}
	}

	private void OnShareBtnClick()
	{
		if (m_cityData != null && ActionOnPlayClick != null)
		{
			ActionOnShareClick(m_cityData);
		}
	}
}
