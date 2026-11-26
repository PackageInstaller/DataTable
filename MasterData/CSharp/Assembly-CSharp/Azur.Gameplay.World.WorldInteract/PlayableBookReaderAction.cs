using Azur.Gameplay.Log;
using Azur.Gameplay.UI;

namespace Azur.Gameplay.World.WorldInteract;

public class PlayableBookReaderAction : WorldInteractActionBase
{
	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		return base.CanTrigger(inRange, data);
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		WorldInteractData data = Data;
		if (reason == WorldInteractActionInvoker.InteractReason.BtnClick)
		{
			OpenBookReader(data);
		}
	}

	private static void OpenBookReader(WorldInteractData data)
	{
		if (!TryGetBookBrowseId(data, out var bookBrowseId))
		{
			MJLog.LogError("交互配置错误：invalid bookBrowseId param: {0}", data?.overrideParam, ELogModule.Playable);
			return;
		}
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.Set("bookBrowseId", bookBrowseId);
		luaOptions.Set("forceShowBookId", bookBrowseId);
		UIManager.Open("pageLibraryBookBrowse", luaOptions);
	}

	private static bool TryGetBookBrowseId(WorldInteractData data, out int bookBrowseId)
	{
		bookBrowseId = 0;
		if (int.TryParse(data?.overrideParam?.Trim(), out bookBrowseId))
		{
			return bookBrowseId > 0;
		}
		return false;
	}
}
