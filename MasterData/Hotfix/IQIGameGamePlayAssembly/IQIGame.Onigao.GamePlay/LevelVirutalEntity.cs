using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

internal class LevelVirutalEntity : LevelPlayBaseEntity
{
	public override uint MaxStore => 20u;

	public DynLevelEntity dynEntity { get; protected set; }

	public override int id => dynEntity.id;

	public override float x => dynEntity.x;

	public override float y => dynEntity.y;

	public override float z => dynEntity.z;

	public override int dirEuler => dynEntity.dirEuler;

	public override bool active => dynEntity.active;

	public override byte interactType => dynEntity.interactType;

	public override BVHBounds2D bvhBounds { get; set; }

	public override TransformAgent transform => null;

	public override string name => dynEntity.name;

	public override int viewRange => dynEntity.levelEntityConfig.viewRange;

	public override int viewAngle => dynEntity.levelEntityConfig.viewAngle;

	public override int bodyBlockRadius => 0;

	public override float defaultMeterSpeed => 1f;

	public override bool hasBuildinInteract => HasInteractServiceInConfig();

	public override bool isMoving => false;

	public override bool isAvailable => false;

	private void Init(DynLevelEntity dynEntity)
	{
		this.dynEntity = dynEntity;
	}

	public static LevelVirutalEntity CreateEntity(DynLevelEntity dynEntity)
	{
		LevelVirutalEntity levelVirutalEntity = ClassPool<LevelVirutalEntity>.Get();
		levelVirutalEntity.Init(dynEntity);
		levelVirutalEntity.OnEntityCreate();
		return levelVirutalEntity;
	}

	public override DynLevelEntity GetDynLevelEntity()
	{
		return dynEntity;
	}

	public override LevelBuffHolder GetBuffHolder()
	{
		return dynEntity.buffHolder;
	}

	public override void EntityAddComponents()
	{
	}

	public override void SetEntityActive(bool active)
	{
		dynEntity.SetActive(active);
		base.SetEntityActive(active);
	}

	public override void OnEntityBirth()
	{
	}

	public override bool ContainTag(ushort tagId)
	{
		return dynEntity.tags.Contains(tagId);
	}

	public override AnimatorAgent GetAnimator()
	{
		return null;
	}

	public override void OnPoolReset()
	{
		base.OnPoolReset();
		dynEntity = null;
		bvhBounds = default;
	}
}
