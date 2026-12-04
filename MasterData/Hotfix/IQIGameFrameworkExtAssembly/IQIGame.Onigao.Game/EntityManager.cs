using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.Game;

public class EntityManager : FrameMonoModule
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShow_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Entity> _003C_003Et__builder;

		public EntityManager _003C_003E4__this;

		public string entityAssetName;

		public int groupId;

		private Entity _003Centity_003E5__2;

		private UniTask<EntityLoadState>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			EntityManager entityManager = _003C_003E4__this;
			Entity result2;
			try
			{
				UniTask<EntityLoadState>.Awaiter awaiter;
				if (num != 0)
				{
					_003Centity_003E5__2 = entityManager.Get(entityAssetName, groupId);
					awaiter = _003Centity_003E5__2.Load().GetAwaiter();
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
				if (result == EntityLoadState.CompleteByLoad || result == EntityLoadState.CompleteFromPool)
				{
					result2 = _003Centity_003E5__2;
				}
				else
				{
					LogGame.LogError($"加载出错，EntityLoadState：{result}");
					result2 = null;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Centity_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Centity_003E5__2 = null;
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

	private static int s_SerialEntityID;

	[SerializeField]
	private EntityGroupInfo[] m_EntityGroupInfos;

	private Dictionary<int, EntityGroup> m_EntityGroups { get; set; }

	protected override void OnInit()
	{
		FrameworkEntry.MonoDriver.updateEvent += OnUpdate;
	}

	protected override void OnEnterGame()
	{
		m_EntityGroups = new Dictionary<int, EntityGroup>();
		for (int i = 0; i < m_EntityGroupInfos.Length; i++)
		{
			EntityGroupInfo entityGroupInfo = m_EntityGroupInfos[i];
			if (!entityGroupInfo.DoNotAddOnInit)
			{
				AddEntityGroup(entityGroupInfo.Id, entityGroupInfo.EntityType, entityGroupInfo.InstanceAutoReleaseInterval, entityGroupInfo.InstanceExpireTime, entityGroupInfo.SameResInstanceCapacity, entityGroupInfo.TotalInstanceCapacity);
			}
		}
	}

	public static int GenerateEntityID()
	{
		return ++s_SerialEntityID;
	}

	private void OnUpdate(float deltaTime, float unScaledDeltaTime)
	{
		foreach (KeyValuePair<int, EntityGroup> entityGroup in m_EntityGroups)
		{
			entityGroup.Value.OnUpdate(deltaTime, unScaledDeltaTime);
		}
	}

	private bool AddEntityGroup(int groupId, Type entityType, float instanceAutoReleaseInterval, float instanceExpireTime, int sameResCapacity, int totalCapacity)
	{
		if (groupId <= 0)
		{
			throw new FrameworkException($"Entity group name is invalid. [{groupId}]");
		}
		if (HasEntityGroup(groupId))
		{
			return false;
		}
		m_EntityGroups.Add(groupId, new EntityGroup(groupId, entityType, instanceAutoReleaseInterval, instanceExpireTime, sameResCapacity, totalCapacity));
		return true;
	}

	public bool EnableGroup(int groupId)
	{
		for (int i = 0; i < m_EntityGroupInfos.Length; i++)
		{
			EntityGroupInfo entityGroupInfo = m_EntityGroupInfos[i];
			if (entityGroupInfo.Id == groupId)
			{
				return AddEntityGroup(entityGroupInfo.Id, entityGroupInfo.EntityType, entityGroupInfo.InstanceAutoReleaseInterval, entityGroupInfo.InstanceExpireTime, entityGroupInfo.SameResInstanceCapacity, entityGroupInfo.TotalInstanceCapacity);
			}
		}
		return false;
	}

	public bool DisableGroup(int groupId)
	{
		EntityGroup entityGroup = GetEntityGroup(groupId);
		if (entityGroup == null)
		{
			return false;
		}
		entityGroup.Dispose();
		m_EntityGroups.Remove(groupId);
		return true;
	}

	public bool HasEntityGroup(int groupId)
	{
		if (groupId <= 0)
		{
			throw new FrameworkException($"Entity group name is invalid. [{groupId}]");
		}
		return m_EntityGroups.ContainsKey(groupId);
	}

	public Entity Get(string entityAssetName, int groupId)
	{
		if (string.IsNullOrEmpty(entityAssetName))
		{
			throw new FrameworkException("Entity asset name is invalid.");
		}
		if (groupId <= 0)
		{
			throw new FrameworkException($"Entity group is invalid. [{groupId}]");
		}
		EntityGroup entityGroup = GetEntityGroup(groupId);
		if (entityGroup == null)
		{
			throw new FrameworkException($"Entity group '{groupId}' is not exist.");
		}
		return Get(entityAssetName, entityGroup);
	}

	public Entity Get(string entityAssetName, EntityGroup entityGroup)
	{
		if (string.IsNullOrEmpty(entityAssetName))
		{
			LogGame.LogError("获取实体(EntityView)失败，参数entityAssetName为空。");
			return null;
		}
		return entityGroup.Get(GenerateEntityID(), entityAssetName);
	}

	[AsyncStateMachine(typeof(_003CShow_003Ed__16))]
	public UniTask<Entity> Show(string entityAssetName, int groupId)
	{
		_003CShow_003Ed__16 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<Entity>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.entityAssetName = entityAssetName;
		stateMachine.groupId = groupId;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void HideEntity(Entity entity)
	{
		if (entity == null)
		{
			throw new FrameworkException("Entity is null.");
		}
		if (entity.EntityGroup != null)
		{
			entity.EntityGroup.HideEntity(entity);
		}
	}

	public void HideAll()
	{
		foreach (KeyValuePair<int, EntityGroup> entityGroup in m_EntityGroups)
		{
			entityGroup.Value.HideAll();
		}
	}

	public EntityGroup GetEntityGroup(int groupId)
	{
		if (m_EntityGroups.TryGetValue(groupId, out var value))
		{
			return value;
		}
		return null;
	}

	protected override void OnShutdown()
	{
		if (m_EntityGroups == null)
		{
			return;
		}
		FrameworkEntry.MonoDriver.updateEvent -= OnUpdate;
		foreach (KeyValuePair<int, EntityGroup> entityGroup in m_EntityGroups)
		{
			entityGroup.Value.Dispose();
		}
		m_EntityGroups.Clear();
	}
}
