using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.ShatteredPlatform;

public interface IMidiShootStateControl
{
	void SetEntityAimPoint(EntityHandle entity, Vector3 aimPoint, EntityHandle target);

	void AimSkillCast(EntityHandle entity, int skillId);

	void ShotSkillCast(EntityHandle entity, int skillId);

	void AimStop(EntityHandle entity);
}
