using Azur.Core.MMap;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public interface IShootOwner
{
	bool CanShoot { get; }

	int skillId { get; set; }

	int skillIndex { get; set; }

	Matrix4x4 GetShootMatrix4x4();

	Matrix4x4 GetShotPointMatrix4x4(ConfigBulletShootDataConfig bulletShootDataConfig);

	void Init(ConfigBulletShootDataConfig bulletShootDataConfig, EntityHandle _skillOwner, EntityHandle _shootOwner);
}
