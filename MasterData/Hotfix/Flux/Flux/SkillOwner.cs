using CSnap.Core;
using Entitas;
using UnityEngine;

namespace Flux;

public class SkillOwner
{
	public Transform AttackerTF;

	public Transform EventOwnerTF;

	public ITriggerEventImpl triggerImpl;

	public World OwnerWorld;

	public uint OwnerEntityId;

	public Entity OwnerEntity => OwnerWorld?.GetEntity(OwnerEntityId);

	public SkillOwner()
	{
	}

	public SkillOwner(World world, uint ownerEntityId, Transform inEventOwnerTF)
	{
		EventOwnerTF = inEventOwnerTF;
		AttackerTF = EventOwnerTF;
		OwnerWorld = world;
		OwnerEntityId = ownerEntityId;
	}

	public static SkillOwner CopyNew(SkillOwner owner)
	{
		return new SkillOwner
		{
			EventOwnerTF = owner.EventOwnerTF,
			AttackerTF = owner.EventOwnerTF,
			OwnerWorld = owner.OwnerWorld,
			OwnerEntityId = owner.OwnerEntityId
		};
	}
}
