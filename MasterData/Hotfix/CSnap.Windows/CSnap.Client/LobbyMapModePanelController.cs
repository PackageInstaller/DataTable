using System.Collections.Generic;
using CSnap.UIFramework;
using cfg.common;

namespace CSnap.Client;

public class LobbyMapModePanelController : APanelController
{
	private MonoLobbyMapModePanelController monoData;

	private int _lobbyGameModeId;

	private List<GameModeRules> _listGMR = new List<GameModeRules>();

	private int _leftTabIndex;

	protected override void OnOpen()
	{
		Signals.Get<LobbyMapModePanelRefreshSignal>().AddListener(OnLobbyMapModePanelRefreshSignal);
	}

	protected override void OnClose()
	{
		Signals.Get<LobbyMapModePanelRefreshSignal>().RemoveListener(OnLobbyMapModePanelRefreshSignal);
		_listGMR.Clear();
		_lobbyGameModeId = 0;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void Refresh()
	{
		_listGMR.Clear();
		_leftTabIndex = 0;
		foreach (GameModeRules data in PbConfigManager.GetTables().TbGameModeRules.DataList)
		{
			if (data.ModeId == _lobbyGameModeId)
			{
				_listGMR.Add(data);
			}
		}
		monoData.scrollList.ClearSelect();
		monoData.scrollList.Clear();
		monoData.scrollList.SetSelectChangeCallback(OnLeftTabSelectChange);
		monoData.scrollList.UpdateScrollView(_listGMR, _leftTabIndex);
	}

	private void OnLeftTabSelectChange(int oldIndex, int newIndex)
	{
		if (newIndex >= 0 && newIndex < _listGMR.Count)
		{
			_leftTabIndex = newIndex;
			GameModeRules gameModeRules = _listGMR.get_Item(newIndex);
			monoData.txtDes.SetTBText(gameModeRules.ModeRules);
			monoData.scrollMap.Clear();
			monoData.scrollMap.UpdateScrollView(gameModeRules.MapId);
		}
	}

	private void OnLobbyMapModePanelRefreshSignal(int id)
	{
		if (_lobbyGameModeId != id)
		{
			_lobbyGameModeId = id;
			Refresh();
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLobbyMapModePanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
