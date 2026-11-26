using Azur.Gameplay.Core.Event;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.CulTrial;

public abstract class CulTrialBaseController : ICulTrialController
{
	public CulTrialManager m_CulTrialMgr => AzurWorld.culTrialMgr;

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

	public void RegisterEvent(ECulTrialEvent type, IEventDispatcher<ECulTrialEvent>.Listener listener)
	{
		m_CulTrialMgr.RegisterEvent(type, listener);
	}

	public void UnregisterEvent(ECulTrialEvent type, IEventDispatcher<ECulTrialEvent>.Listener listener)
	{
		m_CulTrialMgr.UnregisterEvent(type, listener);
	}
}
