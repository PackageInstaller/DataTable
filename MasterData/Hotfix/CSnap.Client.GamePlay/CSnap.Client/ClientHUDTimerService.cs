using System.Collections;
using CSnap.Core;

namespace CSnap.Client;

public class ClientHUDTimerService : IService
{
	public EServiceType ServiceType => World.GetServiceType("ClientHUDTimerService");

	public void Update(float deltaTime)
	{
	}

	public void Initialize()
	{
	}

	public void PostInitialize()
	{
	}

	public void PreShutdown()
	{
	}

	public void Shutdown()
	{
	}

	public void Reset()
	{
	}

	public uint AddTimer(IEnumerator routine, float intervalTime = 0f)
	{
		return MonoSingleton<TimerManager>.Instance.AddTimer(routine, intervalTime);
	}
}
