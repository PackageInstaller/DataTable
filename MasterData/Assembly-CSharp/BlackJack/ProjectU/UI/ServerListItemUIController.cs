using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ServerListItemUIController : UIControllerBase
{
	public Action<int> EventOnToggleSelected;

	private LoginUIServerInfo.ServerInfo m_serverInfo;

	private LoginUIServerInfo.ExistCharInfo m_existChar;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_confirm;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_root;

	[AutoBind("./Detail/ServerNameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_serverName;

	[AutoBind("./Detail/New", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_new;

	[AutoBind("./ServerState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_serverState;

	[AutoBind("./Detail/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_charRoot;

	[AutoBind("./Detail/CharImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_charImage;

	[AutoBind("./Detail/CharImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_charLevel;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_select;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_confirm", OnConfirm);
	}

	public void UpdateInfo(LoginUIServerInfo.ServerInfo _1, LoginUIServerInfo.ExistCharInfo _1, bool _1)
	{
		m_serverInfo = _1;
		m_serverName.text = m_serverInfo.m_serverName;
		m_new.SetActiveSafely(m_serverInfo.m_isNewServer);
		m_root.SetToUIStateExtra("Show");
		m_serverState.SetToUIStateExtra(ServerState2String());
		m_existChar = _1;
		m_select.SetActiveSafely(_1);
		if (m_existChar == null)
		{
			m_charRoot.SetActiveSafely(_1: false);
			return;
		}
		m_charRoot.SetActiveSafely(_1: true);
		m_charLevel.text = m_existChar.PlayerLevel.ToString();
		m_charImage.sprite = AssetUtility.GetSprite(UIUtility.GetHeadSmallIconNameByHeadIcon(m_existChar.HeadIcon));
	}

	private string ServerState2String()
	{
		if (m_serverInfo.GetState() == LoginUIServerInfo.ServerInfo.State.Hot)
		{
			return "Hot";
		}
		if (m_serverInfo.GetState() == LoginUIServerInfo.ServerInfo.State.Crowded)
		{
			return "Crowd";
		}
		if (m_serverInfo.GetState() == LoginUIServerInfo.ServerInfo.State.Normal)
		{
			return "Fluency";
		}
		if (m_serverInfo.GetState() == LoginUIServerInfo.ServerInfo.State.Maintain)
		{
			return "Safeguard";
		}
		return "";
	}

	private void OnConfirm(UIControllerBase _1)
	{
		if (EventOnToggleSelected != null)
		{
			EventOnToggleSelected(m_serverInfo.GetServerId());
		}
	}
}
