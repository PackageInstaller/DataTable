using Azur.Gameplay.Core.Event;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Abyss;

public abstract class AbyssBaseController : IAbyssController
{
	public AbyssManager m_AbyssMgr => AzurWorld.abyssMgr;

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

	public void RegisterEvent(EAbyssEvent type, IEventDispatcher<EAbyssEvent>.Listener listener)
	{
		m_AbyssMgr.RegisterEvent(type, listener);
	}

	public void UnregisterEvent(EAbyssEvent type, IEventDispatcher<EAbyssEvent>.Listener listener)
	{
		m_AbyssMgr.UnregisterEvent(type, listener);
	}
}
