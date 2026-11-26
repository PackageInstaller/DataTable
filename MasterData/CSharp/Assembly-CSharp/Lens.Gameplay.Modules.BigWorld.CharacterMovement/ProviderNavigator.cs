using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CharacterMovement;

public class ProviderNavigator : INavigator
{
	public Vector3 Displacement { get; set; }

	public bool Running { get; set; }

	public Func<EntityHandle, bool> StateCheckHandler { get; set; }

	public Vector3 GetDirection()
	{
		return Displacement.normalized;
	}

	public float GetVelocity()
	{
		return Displacement.magnitude;
	}

	public bool StateCheckAndChange(EntityHandle entity)
	{
		if (StateCheckHandler != null)
		{
			return StateCheckHandler(entity);
		}
		return true;
	}

	public bool IsRunning()
	{
		return Running;
	}
}
