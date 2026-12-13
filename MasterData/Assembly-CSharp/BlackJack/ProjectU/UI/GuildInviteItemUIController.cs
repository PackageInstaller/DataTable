using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildInviteItemUIController : ScrollItemBaseUIController
{
	private GuildSimpleInfo m_info;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTxt;

	[AutoBind("./ButtonGroup/RefuseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_refuseBtn;

	[AutoBind("./ButtonGroup/AgreeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_agreeBtn;

	public event Action<GuildSimpleInfo> EventOnAgree;

	public event Action<GuildSimpleInfo> EventOnRefuse;

	public void OnInit()
	{
		Init(this);
		m_refuseBtn.onClick.AddListener(OnRefuseBtnClick);
		m_agreeBtn.onClick.AddListener(OnAgreeBtnClick);
	}

	public void UpdateInfo(GuildSimpleInfo _1)
	{
		m_info = _1;
		m_nameTxt.text = ((_1 != null) ? _1.GuildName : string.Empty);
	}

	private void OnRefuseBtnClick()
	{
		if (EventOnRefuse != null)
		{
			EventOnRefuse(m_info);
		}
	}

	private void OnAgreeBtnClick()
	{
		if (EventOnAgree != null)
		{
			EventOnAgree(m_info);
		}
	}
}
