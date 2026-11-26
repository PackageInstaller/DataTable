using System;
using Azur.Gameplay.Units.World;
using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur;

public class PuzzleChestAzurUnitStateDriverImpl : IAzurUnitStateDriverImpl, IClass
{
	private WorldUnit m_Unit;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		m_Unit = null;
	}

	public void SetWorldUnit(WorldUnit unit)
	{
		m_Unit = unit;
	}

	public IAzurUnitStateBehavior GetBehaviorForStep(bool stateComplete, int stateStep)
	{
		if (!stateComplete && stateStep == 0)
		{
			return GetAndInit((PuzzleChestNotRepairedStateBehavior b) =>
			{
				b.Init(m_Unit);
			});
		}
		return GetAndInit((PuzzleChestRepairedStateBehavior b) =>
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
