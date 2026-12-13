using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FriendServerItemUIController : UIControllerBase
{
	private LoginUIServerInfo.ServerInfo m_serverInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Item", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemButton;

	[AutoBind("./Item/Text_1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText1;

	[AutoBind("./Item/BG/Image_DangQian", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_imageDangQian;

	[AutoBind("./Item/Text_2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText2;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<LoginUIServerInfo.ServerInfo> EventOnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemButton.onClick.AddListener(ItemBtnCb);
	}

	public void ShowView(LoginUIServerInfo.ServerInfo _1)
	{
		m_serverInfo = _1;
		if (m_serverInfo != null)
		{
			m_panelState.SetToUIStateExtra("Item");
			m_nameText1.text = m_serverInfo.m_serverName;
			m_nameText1.text = m_serverInfo.m_serverName;
			m_imageDangQian.SetActiveSafely(m_playerContext.ServerId == _1.m_serverId);
		}
		else
		{
			m_panelState.SetToUIStateExtra("Empty");
		}
	}

	private void ItemBtnCb()
	{
		if (EventOnClick != null && m_serverInfo != null)
		{
			EventOnClick(m_serverInfo);
		}
	}
}
