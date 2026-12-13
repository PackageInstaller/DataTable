using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PlayerDetailUIController : UIControllerBase
{
	private UserSummary m_curFocusPlayerInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_root;

	[AutoBind("./Frame/Chat", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_chatButton;

	[AutoBind("./Close", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_closeButton;

	public event Action<UserSummary> EventOnChangePrivateChatPlayer;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_chatButton", OnPlayerPrivateChatButtonClick);
		SetButtonClickListener("m_closeButton", OnPlayerDetailCloseButtonClick);
	}

	public void UpdateAndShowInfo(UserSummary _1)
	{
		m_root.SetActiveSafely(_1: true);
		m_curFocusPlayerInfo = _1;
	}

	private void OnPlayerDetailCloseButtonClick(UIControllerBase _1 = null)
	{
		m_root.SetActiveSafely(_1: false);
		m_curFocusPlayerInfo = null;
	}

	private void OnPlayerPrivateChatButtonClick(UIControllerBase _1)
	{
		if (m_curFocusPlayerInfo != null)
		{
			if (EventOnChangePrivateChatPlayer != null)
			{
				EventOnChangePrivateChatPlayer(m_curFocusPlayerInfo);
			}
			OnPlayerDetailCloseButtonClick();
		}
	}
}
