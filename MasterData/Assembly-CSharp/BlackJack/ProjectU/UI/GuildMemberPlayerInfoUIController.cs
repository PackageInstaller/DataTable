using System;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildMemberPlayerInfoUIController : MonoBehaviour
{
	private ButtonEx m_leaveUnion;

	private ButtonEx m_vp;

	private ButtonEx m_kickOut;

	private ButtonEx m_transfer;

	private ButtonEx m_dissoulution;

	private ButtonEx m_impeach;

	private ButtonEx m_pvpButton;

	private ButtonEx m_pvpAreaButton;

	public event Action EventOnKickOut;

	public event Action EventOnVice;

	public event Action EventOnDemise;

	public event Action EventOnDissolve;

	public event Action EventOnImpeach;

	public event Action EventOnPvpButtonClick;

	private void Awake()
	{
		m_leaveUnion = transform.Find("Detail/Button/LeaveUnion").GetComponent<ButtonEx>();
		m_vp = transform.Find("Detail/Button/Vp").GetComponent<ButtonEx>();
		m_kickOut = transform.Find("Detail/Button/KnokOut").GetComponent<ButtonEx>();
		m_transfer = transform.Find("Detail/Button/Transfer").GetComponent<ButtonEx>();
		m_dissoulution = transform.Find("Detail/Button/Dissolution").GetComponent<ButtonEx>();
		m_impeach = transform.Find("Detail/Button/Impeach").GetComponent<ButtonEx>();
		m_pvpButton = transform.Find("Detail/Button/Discuss").GetComponent<ButtonEx>();
		m_pvpAreaButton = transform.Find("Detail/Button/TopArenaDiscuss").GetComponent<ButtonEx>();
		m_vp.onClick.AddListener(OnViceBtnClick);
		m_kickOut.onClick.AddListener(OnKickOutBtnClick);
		m_transfer.onClick.AddListener(OnDemiseBtnClick);
		m_impeach.onClick.AddListener(OnImpeachBtnClick);
		m_leaveUnion.SetActiveSafely(_1: false);
		m_vp.SetActiveSafely(_1: true);
		m_kickOut.SetActiveSafely(_1: true);
		m_transfer.SetActiveSafely(_1: true);
		m_dissoulution.SetActiveSafely(_1: false);
	}

	public void ShowInfo(string _1)
	{
		GuildTitle titleByUserId = GuildUIUtil.GetTitleByUserId(_1);
		GuildMemberInfo myGuildMemberInfo = GuildUIUtil.GetMyGuildMemberInfo();
		bool flag = ((myGuildMemberInfo != null && myGuildMemberInfo.Title == GuildTitle.Chairman) ? true : false);
		bool flag2 = ((myGuildMemberInfo != null && myGuildMemberInfo.Title == GuildTitle.ViceChairman) ? true : false);
		bool flag3 = ((myGuildMemberInfo != null && myGuildMemberInfo.Title == GuildTitle.Elite) ? true : false);
		bool flag4 = flag | flag2;
		m_kickOut.SetActiveSafely(flag4 && myGuildMemberInfo.Title > titleByUserId);
		m_vp.GetComponent<CommonUIStateController>().SetToUIStateExtra((titleByUserId == GuildTitle.ViceChairman) ? "RevokeVp" : "SetVp");
		m_vp.SetActiveSafely(flag);
		m_transfer.SetActiveSafely(flag && titleByUserId == GuildTitle.ViceChairman);
		m_transfer.transform.Find("Text").GetComponent<Text>().text = ((_1 == GuildUIUtil.GetDemiseTargetId()) ? ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildCancelTransfer) : ConfigDataUtils._0024KGb(StringTableId.StringTableId_GuildTransfer));
		m_impeach.SetActiveSafely((flag2 | flag3) && titleByUserId == GuildTitle.Chairman);
		m_pvpButton.SetActiveSafely(_1 != GameStaticVar.gamePlayer._0024PeD());
		m_pvpAreaButton.SetActiveSafely(_1 != GameStaticVar.gamePlayer._0024PeD());
	}

	private void OnKickOutBtnClick()
	{
		if (EventOnKickOut != null)
		{
			EventOnKickOut();
		}
	}

	private void OnViceBtnClick()
	{
		if (EventOnVice != null)
		{
			EventOnVice();
		}
	}

	private void OnDemiseBtnClick()
	{
		if (EventOnDemise != null)
		{
			EventOnDemise();
		}
	}

	private void OnImpeachBtnClick()
	{
		if (EventOnImpeach != null)
		{
			EventOnImpeach();
		}
	}

	private void OnPvpButtonClick()
	{
		if (EventOnPvpButtonClick != null)
		{
			EventOnPvpButtonClick();
		}
	}
}
