using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(50)]
public class CantCatchBehavior : SkillBehaviorBase
{
	private EntityHandle _monsterEntity;

	public override string behaviorName { get; set; } = "CantCatchBehavior";

	public override void Start()
	{
		base.Start();
		if (_monsterEntity.entity is MonsterEntity monsterEntity && monsterEntity.data.catchProperty != null)
		{
			monsterEntity.data.catchProperty.SetSkillCanCatch(_skillCanCatch: false);
		}
	}

	public override void End()
	{
		base.End();
		if (_monsterEntity.entity is MonsterEntity monsterEntity && monsterEntity.data.catchProperty != null)
		{
			monsterEntity.data.catchProperty.SetSkillCanCatch(_skillCanCatch: true);
		}
	}

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		_monsterEntity = entity;
	}

	public override void OnReset()
	{
		base.OnReset();
		_monsterEntity = null;
	}
}
