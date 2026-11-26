using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.Modules.Story.NpcDialog;

public class NpcBookHandler : INpcDialogHandler
{
	private NpcDialogPlayer _player;

	private NpcDialogItemData _data;

	private bool _isShowBook;

	public NpcBookHandler(NpcDialogPlayer player, NpcDialogItemData data)
	{
		_player = player;
		_data = data;
		_isShowBook = false;
	}

	public void Play()
	{
		ShowBook();
	}

	public void Stop()
	{
		if (_isShowBook)
		{
			_isShowBook = false;
		}
	}

	public bool CanPlayNext()
	{
		return !_isShowBook;
	}

	public void OnUpdate(float deltaTime)
	{
	}

	private void ShowBook()
	{
		if (int.TryParse(_data.expandParams, out var result))
		{
			_isShowBook = true;
			Action val = () =>
			{
				_isShowBook = false;
				_player.PlayNext();
			};
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.Set("seriesId", result);
			luaOptions.Set("forceShow", val: true);
			luaOptions.Set("closeCB", val);
			UIManager.Open("pageLibraryBookBrowse", luaOptions);
		}
		else
		{
			_player.PlayNext();
		}
	}
}
