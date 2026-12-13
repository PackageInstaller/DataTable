using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArenaCurrencyUIController : UIControllerBase
{
	[AutoBind("./Honor/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_honor;

	[AutoBind("./Honor", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_honorBtn;

	[AutoBind("./Crystal/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_crystal;

	[AutoBind("./Crystal/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_addCrystal;

	[AutoBind("./Crystal", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_crystalBtn;

	[AutoBind("./Tickets/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_ticket;

	[AutoBind("./Tickets/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_addTicket;

	[AutoBind("./Tickets", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_ticketBtn;

	public event Action<ItemType, int> EventOnGetPath;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_addCrystal.SetActiveSafely(_1: true);
		m_addTicket.SetActiveSafely(_1: true);
		SetButtonClickListener("m_honorBtn", delegate
		{
			OnGetPath(ItemType.ItemType_Currency, 34);
		});
		SetButtonClickListener("m_crystalBtn", delegate
		{
			OnGetPath(ItemType.ItemType_Currency, 2);
		});
		SetButtonClickListener("m_ticketBtn", delegate
		{
			OnGetPath(ItemType.ItemType_Item, ArenaHelper.m_arenaTicketItemId);
		});
	}

	public void UpdateArenaTicket(int _1)
	{
		int num = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_ArenaGivenTicketMaxNums);
		m_ticket.text = $"{_1}/{num}";
	}

	public void UpdateHonor(long _1)
	{
		m_honor.text = _1.ToString();
	}

	public void UpdateCrystal(long _1)
	{
		m_crystal.text = _1.ToString();
	}

	private void OnGetPath(ItemType _1, int _1)
	{
		if (EventOnGetPath != null)
		{
			EventOnGetPath(_1, _1);
		}
	}
}
