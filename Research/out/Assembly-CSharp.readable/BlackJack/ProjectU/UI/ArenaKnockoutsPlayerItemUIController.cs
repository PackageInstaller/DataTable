using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArenaKnockoutsPlayerItemUIController : UIControllerBase
{
	public ArenaKnockoutsPlayerInfo m_knockoutsPlayerInfo;

	public int m_matchIndexInGroup;

	public int m_playerIndexInMatch;

	public ArenaKnockoutsGroupType m_knockoutsGroupType;

	public string m_templateText;

	[AutoBind("./PlayerHeadFrame/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImage;

	[AutoBind("./PlayerNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerNameText;

	[AutoBind("./ServerText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_serverText;

	[AutoBind("./RightBottomButtonGroup/BetButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_ticketButton;

	[AutoBind("./RightBottomButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightIconUIStateController;

	[AutoBind("./NumberText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_ticketNumberText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_playerItemUIStateController;

	[AutoBind("./EmptyNewText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_emptyNewText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_templateText = m_emptyNewText.text;
	}

	public void SetPlayerInfo(bool p1)
	{
		if (p1 || m_knockoutsPlayerInfo.IsEmpty)
		{
			m_knockoutsPlayerInfo = ArenaKnockoutsPlayerInfo.Create(m_knockoutsGroupType, m_matchIndexInGroup, m_playerIndexInMatch);
			m_templateText = m_emptyNewText.text;
		}
	}

	public void RefreshUI(bool p1)
	{
		SetPlayerInfo(p1);
		Debug.Log("StartRefreshPlayerItemUI");
		if (m_knockoutsPlayerInfo.IsEmpty)
		{
			if (m_knockoutsGroupType == ArenaKnockoutsGroupType.Finals)
			{
				m_playerItemUIStateController.SetToUIStateExtra("EmptyNew");
				ArenaKnockoutsGroupType p2 = (ArenaKnockoutsGroupType)(m_matchIndexInGroup * 2 + m_playerIndexInMatch + 1);
				m_emptyNewText.text = string.Format(m_templateText, ArenaKnockoutsHelper.GetGroupTxt(p2));
			}
			else
			{
				m_playerItemUIStateController.SetToUIStateExtra("Empty");
			}
		}
		else
		{
			m_heroImage.sprite = m_knockoutsPlayerInfo.PlayerImg;
			m_playerNameText.text = m_knockoutsPlayerInfo.m_playerName;
			m_serverText.text = m_knockoutsPlayerInfo.m_serverName;
			string p3 = m_knockoutsPlayerInfo.LatestPlayerUIState(m_knockoutsGroupType, out var p4);
			m_playerItemUIStateController.SetToUIStateExtra(p3);
			SetTicketText(p4);
		}
	}

	private void SetTicketText(bool p1)
	{
		if (!ArenaKnockoutsHelper.IsTicketFuncActive() || !p1)
		{
			m_ticketNumberText.SetActiveSafely(p2: false);
			return;
		}
		m_ticketNumberText.SetActiveSafely(p2: true);
		m_ticketNumberText.text = m_knockoutsPlayerInfo.TicketNum.ToString();
	}
}
