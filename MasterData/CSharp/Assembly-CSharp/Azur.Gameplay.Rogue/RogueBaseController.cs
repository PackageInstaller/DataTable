using Azur.Gameplay.Core.Event;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Rogue;

public abstract class RogueBaseController : IRogueController
{
	public RogueManager m_RogueMgr => AzurWorld.rogueMgr;

	public void Create()
	{
		OnCreate();
	}

	public void Dispose()
	{
		OnDispose();
	}

	public abstract void OnCreate();

	public abstract void OnDispose();

	public void RegisterEvent(ERogueEvent type, IEventDispatcher<ERogueEvent>.Listener listener)
	{
		m_RogueMgr.RegisterEvent(type, listener);
	}

	public void UnregisterEvent(ERogueEvent type, IEventDispatcher<ERogueEvent>.Listener listener)
	{
		m_RogueMgr.UnregisterEvent(type, listener);
	}
}
