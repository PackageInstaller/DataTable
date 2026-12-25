using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FriendGroupUIController : UIControllerBase
{
	[AutoBind("./GroupIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_groupIconImage;

	[AutoBind("./GroupIconImage/HeadFrameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_groupHeadFrameTransform;

	[AutoBind("./ChatButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_chatButton;

	[AutoBind("./WatchStaffButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_watchStaffButton;

	[AutoBind("./StateGroup/OnLineText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_onlinePlayerNumText;

	[AutoBind("./GroupNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_groupNameText;

	public event Action<FriendGroupUIController> EventOnWatchGroupStaffButtonClick;

	public event Action<FriendGroupUIController> EventOnChatButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_chatButton.onClick.AddListener(OnChatButtonClick);
		m_watchStaffButton.onClick.AddListener(OnWatchStaffButtonClick);
	}

	private void OnChatButtonClick()
	{
		if (EventOnChatButtonClick != null)
		{
			EventOnChatButtonClick(this);
		}
	}

	private void OnWatchStaffButtonClick()
	{
		if (EventOnWatchGroupStaffButtonClick != null)
		{
			EventOnWatchGroupStaffButtonClick(this);
		}
	}
}
