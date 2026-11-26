using System;
using Lens.Framework;

namespace Azur.Gameplay.Units.World;

public class NpcAzurUnitStateDriverImpl : IAzurUnitStateDriverImpl, IClass
{
	private class NpcCompletedStateBehavior : IAzurUnitStateBehavior, IClass
	{
		private WorldUnit m_Unit;

		private int m_Step;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void Init(WorldUnit unit, int step)
		{
			m_Unit = unit;
			m_Step = step;
		}

		public void OnReset()
		{
			m_Unit = null;
			m_Step = 0;
		}

		public void OnEnterState()
		{
		}

		public void OnUpdateState(float deltaTime)
		{
		}

		public void OnExitState()
		{
		}
	}

	private class NpcIdleStateBehavior : IAzurUnitStateBehavior, IClass
	{
		private WorldUnit m_Unit;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void Init(WorldUnit unit)
		{
			m_Unit = unit;
		}

		public void OnReset()
		{
			m_Unit = null;
		}

		public void OnEnterState()
		{
		}

		public void OnUpdateState(float deltaTime)
		{
		}

		public void OnExitState()
		{
		}
	}

	private class NpcActiveStateBehavior : IAzurUnitStateBehavior, IClass
	{
		private WorldUnit m_Unit;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void Init(WorldUnit unit)
		{
			m_Unit = unit;
		}

		public void OnReset()
		{
			m_Unit = null;
		}

		public void OnEnterState()
		{
		}

		public void OnUpdateState(float deltaTime)
		{
		}

		public void OnExitState()
		{
		}
	}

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
		if (!stateComplete)
		{
			switch (stateStep)
			{
			case 0:
				return GetAndInit((NpcIdleStateBehavior b) =>
				{
					b.Init(m_Unit);
				});
			case 1:
				return GetAndInit((NpcActiveStateBehavior b) =>
				{
					b.Init(m_Unit);
				});
			}
		}
		else
		{
			switch (stateStep)
			{
			case 0:
				return GetAndInit((NpcCompletedStateBehavior b) =>
				{
					b.Init(m_Unit, 0);
				});
			case 1:
				return GetAndInit((NpcCompletedStateBehavior b) =>
				{
					b.Init(m_Unit, 1);
				});
			}
		}
		return null;
	}

	private static IAzurUnitStateBehavior GetAndInit<T>(Action<T> init) where T : class, IAzurUnitStateBehavior
	{
		T val = ClassManager.Get<T>();
		init(val);
		return val;
	}
}
