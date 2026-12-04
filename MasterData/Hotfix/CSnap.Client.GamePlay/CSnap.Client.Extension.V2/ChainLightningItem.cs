#define LOG_PUBLISH
using System;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CSnap.Client.Extension.V2;

[Serializable]
public class ChainLightningItem : LineExtensionItemBase
{
	private FNotifyChainJumpInfo _notifyInfo;

	private ChainLightningConfig _config;

	private World _ownerWorld;

	public void Init(World world, FNotifyChainJumpInfo info, ChainLightningConfig config)
	{
		_notifyInfo = info;
		_config = config;
		_ownerWorld = world;
	}

	public override void OnDispose()
	{
		base.OnDispose();
		_notifyInfo = default;
		_config = null;
	}

	public override void OnUpdate(float delta)
	{
		if (!_initialized || !renderer.gameObject.activeInHierarchy || _ownerWorld == null)
		{
			return;
		}
		Entity entity = _ownerWorld.GetEntity(_notifyInfo.LastStayEntityId);
		Entity entity2 = _ownerWorld.GetEntity(_notifyInfo.CurrentStayEntityId);
		if (entity == null || entity2 == null)
		{
			return;
		}
		EntityActor entityActor = _ownerWorld.GetEntityActor<IEntityActor>(entity) as EntityActor;
		EntityActor entityActor2 = _ownerWorld.GetEntityActor<IEntityActor>(entity2) as EntityActor;
		if ((object)entityActor == null || (object)entityActor2 == null)
		{
			return;
		}
		Vector3 vector = entity.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos().ToVector3();
		Vector3 vector2 = entity2.GetComponent<BaseCombatActorComponent>().BaseCombatActor.GetLogicPos().ToVector3();
		Vector3 position;
		Vector3 position2;
		if (_config.ChainEffectSocketName != null)
		{
			Transform transform = entityActor.FindLogicSocketWithInheritor<BaseMeshLoaderLogicSocket>()?.FindTransformFromAvatarMesh(_config.ChainEffectSocketName);
			if ((object)transform == null)
			{
				Log.Error($"[Effect]Can't find LogicSocket {_config.ChainEffectSocketName} on Entity {entity.ID}");
				position = vector;
			}
			else
			{
				position = transform.position;
			}
			Transform transform2 = entityActor2.FindLogicSocketWithInheritor<BaseMeshLoaderLogicSocket>()?.FindTransformFromAvatarMesh(_config.ChainEffectSocketName);
			if ((object)transform2 == null)
			{
				Log.Error($"[Effect]Can't find LogicSocket {_config.ChainEffectSocketName} on Entity {entity2.ID}");
				position2 = vector2;
			}
			else
			{
				position2 = transform2.position;
			}
		}
		else
		{
			position = vector;
			position2 = vector2;
		}
		renderer.SetPosition(0, position);
		renderer.SetPosition(1, position2);
	}
}
