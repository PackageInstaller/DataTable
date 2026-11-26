namespace Lens.Gameplay.Modules.Azur.HUD2;

public interface IDriverGlobalHook
{
	void OnDispatcherCreated(HUDDispatchContext _context)
	{
	}

	void OnDispatcherTick(HUDDispatchContext _context)
	{
	}

	void OnDispatcherDisposing(HUDDispatchContext _context)
	{
	}
}
