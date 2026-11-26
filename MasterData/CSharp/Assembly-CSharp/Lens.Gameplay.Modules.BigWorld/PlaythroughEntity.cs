using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PlaythroughEntity : AliveEntity
{
	[NonSerialized]
	public new PlaythroughData data;

	[NonSerialized]
	public new PlaythroughHandler handler;

	private Transform itemRoot;

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		this.data = data as PlaythroughData;
		if (handler != null)
		{
			this.handler = handler as PlaythroughHandler;
		}
		base.Ctor(data, handler);
		EntityManager.AddEntityOnRemoveHandler(onEntityRemove);
		EntityManager.AddOnEntityDeadHandler(OnEntityDead);
		itemRoot = GameObject.Find("[World-PlaythroughNode]").transform;
	}

	public override async UniTask Initialize(EntityHandle bindHandle, CancellationToken? _token = null)
	{
		await base.Initialize(bindHandle, _token);
	}

	private void OnEntityDead(EntityHandle handle)
	{
		if (handle.entity.data.entityType == EEntityType.Monster || handle.entity.data.entityType == EEntityType.Item)
		{
			handle.entity.OnDead();
			EntityManager.RemoveEntityWithEntityId(handle.entity.data.entityId);
		}
	}

	protected override async UniTask InitCom(CancellationToken? _token = null)
	{
		model = await ModelManager.Get(BattleConfigManager.Data.defaultEmptyModelPath.GetHashCode(), null, Vector3.zero, Quaternion.identity);
		_token?.ThrowIfCancellationRequested();
		data.transform.Initialize(model.gameObject);
		data.banishProperty.SetCanBeSelected(b: false);
		data.SetCanBeCollisionChecked(b: false);
	}

	private void onEntityRemove(EntityHandle handle)
	{
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await base.InitSystem(_token);
	}

	public override void OnReset()
	{
		base.OnReset();
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
	}
}
