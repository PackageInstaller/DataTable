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

	public void UpdateView(SBSectChallengeReportCityInfo p1, SBSectChallengeReportInfo p2, bool p3)
	{
		m_cityData = p1;
		m_instanceId = 0uL;
		if (p2 == null || !(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		m_instanceId = p2.Id;
		string p4 = projectUPlayerContext.GamePlayer._0024qkD();
		m_reviewButtonBtn.SetActiveSafely(p1 != null);
		m_shareButtonButtonBtn.SetActiveSafely(p1 != null);
		_ = p2.AttackPlayer.UserId;
		bool flag = p1 == null;
		SBSectChallengeReportRevengeState sBSectChallengeReportRevengeState = p2._0024cmb(p4);
		bool flag2 = (!flag && sBSectChallengeReportRevengeState != SBSectChallengeReportRevengeState.None) & p3;
		m_revengeBtn.SetActiveSafely(flag2 && projectUPlayerContext.GamePlayer._0024wEe());
		if (m_revengeBtn.gameObject.activeSelf)
		{
			m_revengeBtn.interactable = sBSectChallengeReportRevengeState == SBSectChallengeReportRevengeState.CanRevenge;
			CommonUIStateController revengeBtnState = m_revengeBtnState;
			string p5;
			if (m_revengeBtn.interactable)
			{
				p5 = "Normal";
			}
			else
			{
				p5 = ((sBSectChallengeReportRevengeState == SBSectChallengeReportRevengeState.BeRevenged) ? "Grey2" : "Grey");
			}
			revengeBtnState.SetToUIStateExtra(p5);
		}
		int num = 1;
		string p6;
		if (flag || p1.CityId == num)
		{
			p6 = "Sect";
		}
		else if (p1.CityId == 2)
		{
			p6 = "Front";
		}
		else
		{
			p6 = ((p1.CityId == 3) ? "Middle" : "Back");
		}
		m_posCtrl.SetToUIStateExtra(p6);
		bool flag3 = !flag && p1.IsWin;
		string p7;
		if (flag)
		{
			p7 = "Run";
		}
		else
		{
			p7 = (flag3 ? "Win" : "Lose");
		}
		m_stateCtrl.SetToUIStateExtra(p7);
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
