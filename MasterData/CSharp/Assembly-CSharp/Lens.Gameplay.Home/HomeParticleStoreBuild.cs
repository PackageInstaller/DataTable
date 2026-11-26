using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Home;

public class HomeParticleStoreBuild : BaseHomeBuild
{
	public HomeParticleStoreBuild(uint blockGroupType, uint blockId)
		: base(blockGroupType, blockId)
	{
	}

	protected override void _AddCustomComponent(EntityHandle handle, HomeObjectEntity entity)
	{
		base._AddCustomComponent(handle, entity);
		entity.GetAddComponent<HomeParticleStoreComponent>(handle);
	}
}
