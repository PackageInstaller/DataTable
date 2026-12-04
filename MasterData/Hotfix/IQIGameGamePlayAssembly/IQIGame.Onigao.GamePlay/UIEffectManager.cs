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

public class UIEffectManager : Singleton<UIEffectManager>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadEntity_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EntityLoadState> _003C_003Et__builder;

		public UIEffectEntityView effectEntity;

		public Transform parentTrans;

		public Vector3 offset;

		private int _003CentityId_003E5__2;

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
					_003CentityId_003E5__2 = effectEntity.Id;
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
				if (effectEntity.Id != _003CentityId_003E5__2 || (result != EntityLoadState.CompleteFromPool && result != EntityLoadState.CompleteByLoad))
				{
					result2 = EntityLoadState.Error;
				}
				else
				{
					Transform transform = effectEntity.gameObject.transform;
					if (parentTrans != null)
					{
						transform.SetParent(parentTrans, worldPositionStays: false);
					}
					else
					{
						transform.SetParent(ManagerCenter.Entity.transform, worldPositionStays: false);
					}
					if (effectEntity.Id != _003CentityId_003E5__2)
					{
						result2 = EntityLoadState.Error;
					}
					else
					{
						transform.localPosition = offset;
						result2 = result;
					}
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

	private HashSet<Entity> _entityViews = new HashSet<Entity>();

	private static readonly ListPoolImpl<KeyValuePair<int, Entity>> HideSnapshotPool = new ListPoolImpl<KeyValuePair<int, Entity>>();

	private EntityGroup _entityViewPool;

	private EntityGroup entityViewPool
	{
		get
		{
			if (_entityViewPool == null)
			{
				_entityViewPool = ManagerCenter.Entity.GetEntityGroup(16);
			}
			return _entityViewPool;
		}
	}

	private UIEffectManager()
	{
	}

	public UIEffectEntityView CreateEntity(int resCid)
	{
		CfgResource cfgResource = TableCenter.resource.Get(resCid);
		return CreateEntity(cfgResource.Url);
	}

	public UIEffectEntityView CreateEntity(string effectPath)
	{
		Entity entity = ManagerCenter.Entity.Get(effectPath, entityViewPool);
		_entityViews.Add(entity);
		return entity as UIEffectEntityView;
	}

	[AsyncStateMachine(typeof(_003CLoadEntity_003Ed__8))]
	public UniTask<EntityLoadState> LoadEntity(UIEffectEntityView effectEntity, Transform parentTrans, Vector3 offset = default(Vector3))
	{
		_003CLoadEntity_003Ed__8 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<EntityLoadState>.Create();
		stateMachine.effectEntity = effectEntity;
		stateMachine.parentTrans = parentTrans;
		stateMachine.offset = offset;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public virtual void HideEntity(UIEffectEntityView effect)
	{
		if (effect != null && _entityViews.Remove(effect))
		{
			_entityViewPool.HideEntity(effect);
		}
	}

	public void HideAll()
	{
		List<KeyValuePair<int, Entity>> list = HideSnapshotPool.Get();
		try
		{
			foreach (Entity entityView in _entityViews)
			{
				list.Add(new KeyValuePair<int, Entity>(entityView.Id, entityView));
			}
			foreach (KeyValuePair<int, Entity> item in list)
			{
				Entity value = item.Value;
				if (value.Id == item.Key && _entityViews.Remove(value))
				{
					_entityViewPool.HideEntity(value);
				}
			}
		}
		finally
		{
			HideSnapshotPool.Put(list);
		}
	}
}
