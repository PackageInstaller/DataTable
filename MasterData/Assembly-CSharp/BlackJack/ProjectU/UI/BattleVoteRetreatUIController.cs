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
		m_statusList.ForEach((CommonUIStateController commonUIStateController) =>
		{
			commonUIStateController.SetActiveSafely(_1: false);
		});
	}

	public override void Clear()
	{
		base.Clear();
		m_statusList.Clear();
	}

	public void UpdateInfo(TeamQuitVoteInfo _1, int _1)
	{
		if (_1 == null)
		{
			return;
		}
		for (int i = 0; i < m_statusList.Count; i++)
		{
			m_statusList.get_Item(i).SetActiveSafely(_1 > i);
		}
		for (int j = 0; j < _1 && m_statusList.Count > j; j++)
		{
			CommonUIStateController commonUIStateController = m_statusList.get_Item(j);
			if (_1.m_voteResults.Count > j)
			{
				UpdatePlayerStatus(commonUIStateController, _1.m_voteResults.get_Item(j).Value);
			}
			else
			{
				commonUIStateController.SetToUIStateExtra("Wait");
			}
		}
		if (!_1._0024QBb(BattleStaticVar.hostTeamControllerId))
		{
			m_bottomUIState.SetToUIStateExtra("ShowButtons");
		}
		else
		{
			m_bottomUIState.SetToUIStateExtra("WaitForOthers");
		}
	}

	public void UpdateCountDownText(int _1)
	{
		if (_1 < 0)
		{
			_1 = 0;
		}
		m_refuseTimeText.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_BattleVoteOfRefuseText), _1);
	}

	public void UpdateVoteResult(bool _1)
	{
		m_bottomUIState.SetToUIStateExtra(_1 ? "QuitingBattle" : "BattleContinue");
	}

	private void UpdatePlayerStatus(CommonUIStateController _1, TeamVoteStatus _1)
	{
		switch (_1)
		{
		case TeamVoteStatus.Favour:
			_1.SetToUIStateExtra("Accept");
			break;
		case TeamVoteStatus.Against:
		case TeamVoteStatus.Abstentions:
			_1.SetToUIStateExtra("Refuse");
			break;
		default:
			_1.SetToUIStateExtra("Wait");
			break;
		}
	}
}
