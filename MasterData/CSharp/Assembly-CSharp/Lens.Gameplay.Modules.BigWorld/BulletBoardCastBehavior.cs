using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

public class BulletBoardCastBehavior : SkillBehaviorBase
{
	private int m_bulletCastType;

	private AliveEntity m_entity;

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_bulletCastType = data.ReadAs<ConfigBulletBoardCastBehaviorData>().bulletCastType;
		m_entity = entity.entity as AliveEntity;
	}

	public override void Start()
	{
		base.Start();
		m_entity.handler.skillEventHandler.BroadBulletBoardCastEvent(skillId, m_bulletCastType);
	}

	public override void OnReset()
	{
		base.OnReset();
		m_entity = null;
		m_bulletCastType = 0;
	}
}
