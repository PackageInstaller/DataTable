using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ServerListCharaUIController : UIControllerBase
{
	public Action<int> EventOnCharaSelected;

	private LoginUIServerInfo.ServerInfo m_serverInfo;

	private LoginUIServerInfo.ExistCharInfo m_existChar;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_confirm;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_root;

	[AutoBind("./CharIconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_charImage;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_charName;

	[AutoBind("./LevelText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_charLevel;

	[AutoBind("./ServerNameTitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_serverName;

	[AutoBind("./ServerNameTimeText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_serverTime;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_confirm", OnConfirm);
	}

	public void UpdateInfo(LoginUIServerInfo.ServerInfo _1, LoginUIServerInfo.ExistCharInfo _1)
	{
		m_serverInfo = _1;
		m_existChar = _1;
		if (m_existChar == null)
		{
			m_root.SetActiveSafely(_1: false);
			return;
		}
		m_root.SetActiveSafely(_1: true);
		m_charName.text = m_existChar.Name;
		m_charLevel.text = m_existChar.PlayerLevel.ToString();
		m_serverName.text = m_serverInfo.m_serverName;
		m_serverTime.text = LastLoginTimeDescription(m_existChar.LastLoginHours);
		m_charImage.sprite = AssetUtility.GetSprite(UIUtility.GetHeadSmallIconNameByHeadIcon(m_existChar.HeadIcon));
	}

	private string LastLoginTimeDescription(int _1)
	{
		if (_1 < 24)
		{
			return string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_XFormat_X_Hour), _1);
		}
		if (_1 < 720)
		{
			return string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_XFormat_X_Day), _1 / 24);
		}
		return string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_XFormat_X_Month), _1 / 24 / 30);
	}

	private void OnConfirm(UIControllerBase _1)
	{
		if (EventOnCharaSelected != null)
		{
			EventOnCharaSelected(m_serverInfo.GetServerId());
		}
	}
}
