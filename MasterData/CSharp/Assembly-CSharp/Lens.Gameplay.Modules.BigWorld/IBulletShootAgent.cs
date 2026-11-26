using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public interface IBulletShootAgent : IClass
{
	float curTime { get; }

	BulletShoot bulletShoot { get; set; }

	void UpdateTime();

	void Init();
}
