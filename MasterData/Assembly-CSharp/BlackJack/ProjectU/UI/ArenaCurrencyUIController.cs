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
		m_addCrystal.SetActiveSafely(p2: true);
		m_addTicket.SetActiveSafely(p2: true);
		SetButtonClickListener("m_honorBtn", (UIControllerBase p1) =>
		{
			OnGetPath(ItemType.ItemType_Currency, 34);
		});
		SetButtonClickListener("m_crystalBtn", (UIControllerBase p1) =>
		{
			OnGetPath(ItemType.ItemType_Currency, 2);
		});
		SetButtonClickListener("m_ticketBtn", (UIControllerBase p1) =>
		{
			OnGetPath(ItemType.ItemType_Item, ArenaHelper.m_arenaTicketItemId);
		});
	}

	public void UpdateArenaTicket(int p1)
	{
		int num = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_ArenaGivenTicketMaxNums);
		m_ticket.text = $"{p1}/{num}";
	}

	public void UpdateHonor(long p1)
	{
		m_honor.text = p1.ToString();
	}

	public void UpdateCrystal(long p1)
	{
		m_crystal.text = p1.ToString();
	}

	private void OnGetPath(ItemType p1, int p2)
	{
		if (EventOnGetPath != null)
		{
			EventOnGetPath(p1, p2);
		}
	}
}
