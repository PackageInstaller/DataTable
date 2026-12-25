using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class ArenaKnockoutsBattleBtnUIController : UIControllerBase
{
	public ProjectUPlayerContext m_playerContext;

	public ArenaKnockoutsGroupType m_knockoutsGroupType;

	public ArenaKnockoutsPlayerFightBtnType m_btnType;

	public PeakArenaPlayOffMatchupInfo m_matchUpInfo;

	public CommonUIStateController m_uiStateController;

	public ButtonEx m_button;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		Init();
	}

	public void SetBtnByMatchInfo(ArenaKnockoutsGroupType p1, PeakArenaPlayOffMatchupInfo p2)
	{
		m_knockoutsGroupType = p1;
		m_matchUpInfo = p2;
		SetBtnType();
		UpdateBtnUIByBtnType();
	}

	private void Init()
	{
		m_uiStateController = GetComponent<CommonUIStateController>();
		m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		m_button = GetComponent<ButtonEx>();
	}

	private void SetBtnType()
	{
		switch (m_playerContext.GamePlayer._0024mZd(m_matchUpInfo.MatchupId))
		{
		case ArenaKnockoutsMatchState.Fighting:
			if (IsFinalMatch())
			{
				m_btnType = ArenaKnockoutsPlayerFightBtnType.WatchBattle;
			}
			else
			{
				m_btnType = ArenaKnockoutsPlayerFightBtnType.Watch;
			}
			break;
		case ArenaKnockoutsMatchState.HasResult:
			m_btnType = ArenaKnockoutsPlayerFightBtnType.Replay;
			break;
		case ArenaKnockoutsMatchState.NotStarted:
			if (ArenaKnockoutsHelper.CheckIsTodayMatch(m_matchUpInfo))
			{
				if (ArenaKnockoutsHelper.CheckIsMatchCanFight(m_matchUpInfo))
				{
					m_btnType = ArenaKnockoutsPlayerFightBtnType.Duel;
					break;
				}
				Debug.Log("该轮次没有对手 隐藏对决按钮");
				m_btnType = ArenaKnockoutsPlayerFightBtnType.None;
			}
			else
			{
				Debug.Log("No Today match");
				m_btnType = ArenaKnockoutsPlayerFightBtnType.None;
			}
			break;
		case ArenaKnockoutsMatchState.NoMatch:
			Debug.Log("No match");
			m_btnType = ArenaKnockoutsPlayerFightBtnType.None;
			break;
		}
	}

	public void ResetBtn()
	{
		m_btnType = ArenaKnockoutsPlayerFightBtnType.None;
		m_uiStateController.SetToUIStateExtra("None", p2: true, p3: false);
	}

	private void UpdateBtnUIByBtnType()
	{
		if (m_matchUpInfo.Round == 4 || m_matchUpInfo.Round == 8)
		{
			return;
		}
		switch (m_btnType)
		{
		case ArenaKnockoutsPlayerFightBtnType.Duel:
			m_uiStateController.SetToUIStateExtra("DuelButton", p2: true, p3: false);
			break;
		case ArenaKnockoutsPlayerFightBtnType.None:
			if (!IsFinalMatch())
			{
				m_uiStateController.SetToUIStateExtra("None", p2: true, p3: false);
			}
			break;
		case ArenaKnockoutsPlayerFightBtnType.Replay:
			m_uiStateController.SetToUIStateExtra("ReplayButton", p2: true, p3: false);
			break;
		case ArenaKnockoutsPlayerFightBtnType.Watch:
			m_uiStateController.SetToUIStateExtra("WatchButton", p2: true, p3: false);
			break;
		case ArenaKnockoutsPlayerFightBtnType.WatchBattle:
			m_uiStateController.SetToUIStateExtra("WatchBattleButton", p2: true, p3: false);
			break;
		}
	}

	private bool IsFinalMatch()
	{
		return m_playerContext.GamePlayer._0024OZd(m_knockoutsGroupType, m_matchUpInfo.MatchupId);
	}
}
