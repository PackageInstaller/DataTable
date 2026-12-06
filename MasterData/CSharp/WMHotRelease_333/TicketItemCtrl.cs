using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TicketItemCtrl : HotBehaviour
{
	public Text Name;

	private int _themeId;

	private int _index;

	private int _ticketId;

	private CallBackInt _callback;

	public static TicketItemCtrl Show(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Rogue/TicketItem", -1, string.Empty).GetHotComponent<TicketItemCtrl>();
	}

	public void Init(int themeId, int ticketId, int index, CallBackInt callback)
	{
		_themeId = themeId;
		_index = index;
		_ticketId = ticketId;
		_callback = callback;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicRogueTicketConfig.get_Item(ticketId);
		Name.text = readOnlyDictionary.get_Item("name");
	}

	public void OnClick()
	{
		if (_callback != null)
		{
			_callback(_index);
		}
	}
}
