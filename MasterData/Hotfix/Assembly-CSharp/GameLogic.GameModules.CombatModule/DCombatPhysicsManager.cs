using System;
using UnityEngine;

namespace GameLogic.GameModules.CombatModule;

public class DCombatPhysicsManager : IDisposable, DCombatDefine.IFrameUpdator
{
	private Action _triggerUpdator;

	protected DCombatPhysicsManager()
	{
		Physics.autoSimulation = false;
		_triggerUpdator = WorldTrigger.EnterOuterUpdate();
	}

	public void Dispose()
	{
		Physics.autoSimulation = true;
		WorldTrigger.ExitOuterUpdate();
		_triggerUpdator = null;
	}

	public int GetTimeScale()
	{
		return 1;
	}

	public void Update(DCombatDefine.FrameWatch time)
	{
		if (time.serverControl)
		{
			if (time.played && time.phase == 0)
			{
				Physics.Simulate(time.deltaTime);
			}
		}
		else if (time.played)
		{
			Physics.Simulate(time.deltaTime);
		}
		_triggerUpdator?.Invoke();
	}

	public void Play()
	{
	}

	public void Stop()
	{
	}
}
