using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CfgTable;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public abstract class TEntityGroupCtrl : TModuleController
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadEntity_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EntityLoadState> _003C_003Et__builder;

		public Entity effectEntity;

		public Transform parent;

		public Vector3 offset;

		private UniTask<EntityLoadState>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			EntityLoadState result2;
			try
			{
				UniTask<EntityLoadState>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = effectEntity.Load().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				EntityLoadState result = awaiter.GetResult();
				if (result == EntityLoadState.Error)
				{
					result2 = EntityLoadState.Error;
				}
				else
				{
					Transform transform = effectEntity.gameObject.transform;
					if (parent != null)
					{
						transform.SetParent(parent, worldPositionStays: false);
					}
					else
					{
						transform.SetParent(ManagerCenter.Entity.transform, worldPositionStays: false);
					}
					transform.localPosition = offset;
					result2 = result;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private EntityGroup _entityViewPool;

	private HashSet<Entity> _entityViews = new HashSet<Entity>();

	public abstract EntityPoolGroupType groupType { get; }

	protected override void OnModuleGameplayInit()
	{
		ManagerCenter.Entity.EnableGroup((int)groupType);
		_entityViewPool = ManagerCenter.Entity.GetEntityGroup((int)groupType);
	}

	protected override void OnSceneLoaded()
	{
	}

	public Entity CreateEntity(int resCid)
	{
		CfgResource cfgResource = TableCenter.resource.Get(resCid);
		return CreateEntity(cfgResource.Url);
	}

	public Entity CreateEntity(string effectPath)
	{
		Entity entity = ManagerCenter.Entity.Get(effectPath, _entityViewPool);
		_entityViews.Add(entity);
		return entity;
	}

	protected Transform GetBindPoint(TViewEntity entity, EntityBindPointCommonType bindPointId)
	{
		if (entity.transform == null || entity.transform.isValueNull)
		{
			return null;
		}
		EntityBindPointComponent entityBindPointComponent = entity.AddComponentWithPool<EntityBindPointComponent>(ETComponentType.EntityBindPoint);
		if (entityBindPointComponent == null)
		{
			LogGame.LogError("entity上找不到EntityBindPointComponent。");
			return null;
		}
		return entityBindPointComponent.GetBindPoint(bindPointId);
	}

	public UniTask<EntityLoadState> LoadEntity(Entity effectEntity, TViewEntity entity, EntityBindPointCommonType bindPointId, Vector3 offset = default(Vector3))
	{
		Transform bindPoint = GetBindPoint(entity, bindPointId);
		return LoadEntity(effectEntity, bindPoint, offset);
	}

	[AsyncStateMachine(typeof(_003CLoadEntity_003Ed__10))]
	public UniTask<EntityLoadState> LoadEntity(Entity effectEntity, Transform parent, Vector3 offset = default(Vector3))
	{
		_003CLoadEntity_003Ed__10 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<EntityLoadState>.Create();
		stateMachine.effectEntity = effectEntity;
		stateMachine.parent = parent;
		stateMachine.offset = offset;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public virtual void HideEntity(Entity entity)
	{
		if (entity != null)
		{
			if (_entityViews.Remove(entity))
			{
				_entityViewPool.HideEntity(entity);
			}
			else
			{
				LogGame.LogError("TEntityGroupCtrl.HideEntity _entityViews中没有找到entity");
			}
		}
	}

	protected override void OnDispose()
	{
		foreach (Entity entityView in _entityViews)
		{
			_entityViewPool.HideEntity(entityView);
		}
		_entityViews.Clear();
		ManagerCenter.Entity.DisableGroup((int)groupType);
	}
}
