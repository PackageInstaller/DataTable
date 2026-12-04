using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class PayloadCheckCollisionProxy : MonoBehaviour, IAirBox
{
	public bool CheckBlockMovement(Entity _targetEntity)
	{
		if (_targetEntity == null)
		{
			return false;
		}
		World world = _targetEntity.GetEntityWorld() as World;
		if (!LevelUtils.ChecKWorldValid(world))
		{
			return false;
		}
		PayloadGameModeComponent singletonComponent = world.GetSingletonComponent<PayloadGameModeComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return false;
		}
		if (_targetEntity.ID == singletonComponent.PayloadEntityId)
		{
			return false;
		}
		return true;
	}
}
