using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleVoteRetreatUIController : UIControllerBase
{
	private readonly List<CommonUIStateController> m_statusList = new List<CommonUIStateController>();

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainUIState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_blackBGButton;

	[AutoBind("./Detail/StatusGroup/Status1", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_status1;

	[AutoBind("./Detail/StatusGroup/Status2", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_status2;

	[AutoBind("./Detail/StatusGroup/Status3", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_status3;

	[AutoBind("./Detail/Bottom", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_bottomUIState;

	[AutoBind("./Detail/Bottom/RefuseButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_refuseTimeText;

	[AutoBind("./Detail/Bottom/RefuseButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_refuseButton;

	[AutoBind("./Detail/Bottom/AcceptButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_acceptButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_statusList.Add(m_status1);
		m_statusList.Add(m_status2);
		m_statusList.Add(m_status3);
		m_statusList.ForEach((CommonUIStateController p1) =>
		{
			p1.SetActiveSafely(p2: false);
		});
	}

	public override void Clear()
	{
		base.Clear();
		m_statusList.Clear();
	}

	public void UpdateInfo(TeamQuitVoteInfo p1, int p2)
	{
		if (p1 == null)
		{
			return;
		}
		for (int i = 0; i < m_statusList.Count; i++)
		{
			m_statusList.get_Item(i).SetActiveSafely(p2 > i);
		}
		for (int j = 0; j < p2 && m_statusList.Count > j; j++)
		{
			CommonUIStateController commonUIStateController = m_statusList.get_Item(j);
			if (p1.m_voteResults.Count > j)
			{
				UpdatePlayerStatus(commonUIStateController, p1.m_voteResults.get_Item(j).Value);
			}
			else
			{
				commonUIStateController.SetToUIStateExtra("Wait");
			}
		}
		if (!p1._0024xcb(BattleStaticVar.hostTeamControllerId))
		{
			m_bottomUIState.SetToUIStateExtra("ShowButtons");
		}
		else
		{
			m_bottomUIState.SetToUIStateExtra("WaitForOthers");
		}
	}

	public void UpdateCountDownText(int p1)
	{
		if (p1 < 0)
		{
			p1 = 0;
		}
		m_refuseTimeText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_BattleVoteOfRefuseText), p1);
	}

	public void UpdateVoteResult(bool p1)
	{
		m_bottomUIState.SetToUIStateExtra(p1 ? "QuitingBattle" : "BattleContinue");
	}

	private void UpdatePlayerStatus(CommonUIStateController p1, TeamVoteStatus p2)
	{
		switch (p2)
		{
		case TeamVoteStatus.Favour:
			p1.SetToUIStateExtra("Accept");
			break;
		case TeamVoteStatus.Against:
		case TeamVoteStatus.Abstentions:
			p1.SetToUIStateExtra("Refuse");
			break;
		default:
			p1.SetToUIStateExtra("Wait");
			break;
		}
	}
}
