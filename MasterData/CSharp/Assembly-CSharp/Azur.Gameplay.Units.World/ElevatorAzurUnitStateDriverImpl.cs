using System;
using Lens.Framework;

namespace Azur.Gameplay.Units.World;

public class ElevatorAzurUnitStateDriverImpl : IAzurUnitStateDriverImpl, IClass
{
	private WorldUnit m_Unit;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		_ = m_Unit;
		m_Unit = null;
	}

	public void SetWorldUnit(WorldUnit unit)
	{
		m_Unit = unit;
	}

	public IAzurUnitStateBehavior GetBehaviorForStep(bool stateComplete, int stateStep)
	{
		if (!stateComplete)
		{
			return GetAndInit((ElevatorNotRepairedStateBehavior b) =>
			{
				b.Init(m_Unit);
			});
		}
		return GetAndInit((ElevatorRepairedStateBehavior b) =>
		{
			b.Init(m_Unit);
		});
	}

	private static IAzurUnitStateBehavior GetAndInit<T>(Action<T> init) where T : class, IAzurUnitStateBehavior
	{
		T val = ClassManager.Get<T>();
		init(val);
		return val;
	}
}
