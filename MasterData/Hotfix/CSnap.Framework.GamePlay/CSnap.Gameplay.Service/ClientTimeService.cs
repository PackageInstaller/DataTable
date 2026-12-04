using CSnap.Core;
using UnityEngine;

namespace CSnap.Gameplay.Service;

public class ClientTimeService : ITimeService, IService
{
	public EServiceType ServiceType => EServiceType.TimeService;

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

	public float RealTimeSinceStartup()
	{
		return Time.realtimeSinceStartup;
	}

	public float DeltaTime()
	{
		return Time.deltaTime;
	}

	public float CurrentTime()
	{
		return Time.time;
	}

	public int UpdateFrameExecuteCount()
	{
		return Time.frameCount;
	}
}
