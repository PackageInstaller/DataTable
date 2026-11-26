using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;

[AddComponentMenu("NodeCanvas/Behaviour Tree Owner")]
public class BehaviourTreeOwner : GraphOwner<BehaviourTree>
{
	public bool repeat
	{
		get
		{
			if (!(behaviour != null))
			{
				return true;
			}
			return behaviour.repeat;
		}
		set
		{
			if (behaviour != null)
			{
				behaviour.repeat = value;
			}
		}
	}

	public float updateInterval
	{
		get
		{
			if (!(behaviour != null))
			{
				return 0f;
			}
			return behaviour.updateInterval;
		}
		set
		{
			if (behaviour != null)
			{
				behaviour.updateInterval = value;
			}
		}
	}

	public Status rootStatus
	{
		get
		{
			if (!(behaviour != null))
			{
				return Status.Resting;
			}
			return behaviour.rootStatus;
		}
	}

	public Status Tick()
	{
		if (behaviour == null)
		{
			return Status.Resting;
		}
		UpdateBehaviour(entity.deltaTimeFrame);
		return behaviour.rootStatus;
	}
}
