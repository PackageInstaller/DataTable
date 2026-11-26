using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PetBreak;

public class PetFlashAction : EntityAction
{
	public MyVector3 position;

	public Quaternion rotation;

	public EntityHandle petEntity;

	public override void OnEnter()
	{
		base.OnEnter();
		Vector3 vector3Parameter = p_blackBoard.GetVector3Parameter("petPlacePosition");
		Vector3 vector3Parameter2 = p_blackBoard.GetVector3Parameter("targetWorldPosition");
		if (petEntity.entity is AliveEntity aliveEntity)
		{
			aliveEntity.SafeSetPosition(vector3Parameter);
			aliveEntity.data.SetRotation(Quaternion.LookRotation(vector3Parameter2 - vector3Parameter));
		}
		else
		{
			petEntity.entity.data.SetPosition(vector3Parameter);
			petEntity.entity.data.SetRotation(Quaternion.LookRotation(vector3Parameter2 - vector3Parameter));
		}
	}

	public override bool IsFinished()
	{
		return true;
	}
}
