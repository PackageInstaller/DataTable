using System.Collections.Generic;
using UnityEngine;

public class RogueStartPanelCtrl : WMBaseDialog
{
	public GameObject Group;

	private int _themeId = 801;

	private List<int> _tickets = new List<int>();

	private Dictionary<int, int> _haveChoseCards = new Dictionary<int, int>();

	private int _remainCost;

	private int _maxCost;

	private List<TicketItemCtrl> _items = new List<TicketItemCtrl>();

	public static RogueStartPanelCtrl GetDialog()
	{
		RogueStartPanelCtrl rogueStartPanelCtrl = LogicUtils.AddChild<RogueStartPanelCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/Rogue/RogueStartPanel", -1, string.Empty);
		Common.InitFullRect(rogueStartPanelCtrl.transform);
		return rogueStartPanelCtrl;
	}

	public void GetRogueStartInfo()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("themeId", (object)_themeId);
		RpcClient.inst.RpcWait("main.logic_rogue.on_getRogueStartInfo", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			Dictionary<string, object> dictionary3 = dictionary2.get_Item("startInfo") as Dictionary<string, object>;
			List<object> list = dictionary3.get_Item("startTickets") as List<object>;
			_tickets.Clear();
			for (int i = 0; i < list.Count; i++)
			{
				_tickets.Add(int.Parse(list.get_Item(i).ToString()));
			}
			Dictionary<string, object> dictionary4 = dictionary3.get_Item("haveChoseCard") as Dictionary<string, object>;
			_haveChoseCards.Clear();
			foreach (KeyValuePair<string, object> item in dictionary4)
			{
				_haveChoseCards.Add(int.Parse(item.Key), int.Parse(item.Value.ToString()));
			}
			_remainCost = int.Parse(dictionary3.get_Item("remainCost").ToString());
			_maxCost = int.Parse(dictionary3.get_Item("maxCost").ToString());
			ShowTickets();
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
		});
	}

	private void ShowTickets()
	{
		if (_items.Count > 0)
		{
			for (int i = 0; i < _items.Count; i++)
			{
				_items.get_Item(i).Init(_themeId, _tickets.get_Item(i), i, ShowCards);
			}
			return;
		}
		for (int j = 0; j < _tickets.Count; j++)
		{
			TicketItemCtrl ticketItemCtrl = TicketItemCtrl.Show(Group);
			ticketItemCtrl.Init(_themeId, _tickets.get_Item(j), j, ShowCards);
			_items.Add(ticketItemCtrl);
		}
	}

	private void ShowCards(int index)
	{
	}

	public void RefreshStart()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("themeId", (object)_themeId);
		RpcClient.inst.RpcWait("main.logic_rogue.on_RefreshStart", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			Dictionary<string, object> dictionary3 = dictionary2.get_Item("startInfo") as Dictionary<string, object>;
			List<object> list = dictionary3.get_Item("startTickets") as List<object>;
			_tickets.Clear();
			for (int i = 0; i < list.Count; i++)
			{
				_tickets.Add(int.Parse(list.get_Item(i).ToString()));
			}
			Dictionary<string, object> dictionary4 = dictionary3.get_Item("haveChoseCard") as Dictionary<string, object>;
			_haveChoseCards.Clear();
			foreach (KeyValuePair<string, object> item in dictionary4)
			{
				_haveChoseCards.Add(int.Parse(item.Key), int.Parse(item.Value.ToString()));
			}
			_remainCost = int.Parse(dictionary3.get_Item("remainCost").ToString());
			_maxCost = int.Parse(dictionary3.get_Item("maxCost").ToString());
			ShowTickets();
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
		});
	}

	public void CloseDialog()
	{
		HideDialog();
	}
}
