using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class CombatActorCompositeOrgan : CombatActor
{
	public CombatActorCompositeOrgan(World pWorld, Entity attachedEntity)
		: base(pWorld, attachedEntity)
	{
	}

	public void InitAuthority(World _world, Entity _entity, in CompositeOrganSpawnInfo _spawnInfo)
	{
		InitNetInfo(_world, _entity, in _spawnInfo);
	}

	private void InitNetInfo(World _world, Entity _entity, in CompositeOrganSpawnInfo _spawnInfo)
	{
		CompositeOrganNetDataComponent component = _entity.GetComponent<CompositeOrganNetDataComponent, Game>();
		component.InstanceId = _spawnInfo.InstanceId;
		component.EventName = _spawnInfo.EventName;
		component.CompositeOrganType = _spawnInfo.CompositeOrganType;
	}

	public override void OnInitialize(params object[] args)
	{
		PreBaseInitialize();
		base.OnInitialize(args);
		AfterBaseInitialize();
	}

	private void PreBaseInitialize()
	{
		InitModelData();
	}

	private void AfterBaseInitialize()
	{
	}

	private void InitModelData()
	{
		CompositeOrganNetDataComponent component = AttachedEntity.GetComponent<CompositeOrganNetDataComponent, Game>();
		AttachedEntity.GetComponent<CompositeOrganModeDataComponent, Game>().Init(AttachedWorld, component.InstanceId);
	}

	public CompositeOrganInstance GetInstanceXls()
	{
		if (AttachedEntity == null)
		{
			return null;
		}
		return AttachedEntity.GetComponent<CompositeOrganModeDataComponent, Game>()?.InstanceXls;
	}
}
