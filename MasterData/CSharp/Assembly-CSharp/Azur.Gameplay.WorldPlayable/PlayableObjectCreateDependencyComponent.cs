using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableObjectCreateDependencyComponent : PlayableObjectComponent
{
	private ICreateDependencyAdapter m_Adapter;

	private List<int> m_ConfigDependencyIds;

	private List<int> m_DependencyIds;

	private Action m_PendingCreate;

	private bool m_PlayableObjectsReady;

	private bool m_CreateRequested;

	private bool m_IsActive;

	internal int ConfigDependencyCount => m_ConfigDependencyIds?.Count ?? 0;

	protected override void OnCreate()
	{
		CopyDependencyConfig();
		if (ConfigDependencyCount != 0)
		{
			if (playableObject != null)
			{
				m_Adapter = new LegacyCreateDependencyAdapter(playableObject);
			}
			else if (playableObjectBase != null)
			{
				m_Adapter = new SpawnerCreateDependencyAdapter(playableObjectBase);
			}
			Activate();
		}
	}

	protected override void OnDispose()
	{
		CancelCreateRequest();
		Deactivate();
		m_Adapter?.Dispose();
		m_Adapter = null;
		m_ConfigDependencyIds = null;
		m_DependencyIds = null;
		m_PlayableObjectsReady = false;
	}

	internal void OnPlayableObjectsCreated()
	{
		if (m_Adapter != null)
		{
			Activate();
			m_PlayableObjectsReady = true;
			ResolveDependencies();
			TryResumePendingCreate();
		}
	}

	internal void OnPlayableObjectsDestroying()
	{
		CancelCreateRequest();
		Deactivate();
		m_DependencyIds?.Clear();
		m_PlayableObjectsReady = false;
	}

	internal void CancelCreateRequest()
	{
		m_CreateRequested = false;
		m_PendingCreate = null;
	}

	internal bool TryBlockCreate(Action resumeCreate)
	{
		if (ConfigDependencyCount == 0)
		{
			return false;
		}
		m_CreateRequested = true;
		if (m_PendingCreate != null)
		{
			return true;
		}
		if (m_PlayableObjectsReady && AreDependenciesCreated())
		{
			return false;
		}
		m_PendingCreate = resumeCreate;
		return true;
	}

	internal void OnDependencyCreated(int dependencyId)
	{
		TryResumePendingCreate();
	}

	internal void OnDependencyDestroyed(int dependencyId)
	{
		if (m_CreateRequested && m_Adapter != null)
		{
			if (m_Adapter.IsOwnerInstanceCreatingOrCreated())
			{
				m_Adapter.DestroyOwnerByDependency();
			}
			if (m_PendingCreate == null)
			{
				m_Adapter.RecreateOwnerByDependency();
			}
		}
	}

	internal void OnOwnerInstanceCreatedOrAvailable()
	{
		TryResumePendingCreate();
	}

	internal void OnOwnerInstanceDestroyed()
	{
		if (m_CreateRequested && m_PendingCreate == null && m_Adapter != null)
		{
			m_Adapter.RecreateOwnerByDependency();
			TryResumePendingCreate();
		}
	}

	internal void LogMissingDependency(int dependencyId)
	{
		MJLog.LogError("【玩法子对象】【创建依赖】依赖对象不存在或类型不支持 playableId:{0} objectId:{1} dependencyId:{2}", GetPlayableId(), GetOwnerObjectId(), dependencyId, ELogModule.Playable);
	}

	private void Activate()
	{
		if (!m_IsActive && m_Adapter != null)
		{
			m_IsActive = true;
			m_Adapter.Activate(this);
		}
	}

	private void Deactivate()
	{
		if (m_IsActive)
		{
			m_Adapter?.Deactivate();
			m_IsActive = false;
		}
	}

	private void TryResumePendingCreate()
	{
		Action pendingCreate = m_PendingCreate;
		if (pendingCreate != null && m_PlayableObjectsReady && AreDependenciesCreated() && m_Adapter != null && !m_Adapter.IsOwnerInstanceCreatingOrCreated())
		{
			m_PendingCreate = null;
			m_Adapter.SetOwnerIgnoreAoi(ignore: true);
			pendingCreate();
		}
	}

	private void CopyDependencyConfig()
	{
		m_ConfigDependencyIds?.Clear();
		List<int> list = (playableObject?.Cfg ?? playableObjectBase?.Cfg)?.createDependencyObjectIds;
		if (list != null && list.Count != 0)
		{
			if (m_ConfigDependencyIds == null)
			{
				m_ConfigDependencyIds = new List<int>(list.Count);
			}
			for (int i = 0; i < list.Count; i++)
			{
				m_ConfigDependencyIds.Add(list.get_Item(i));
			}
		}
	}

	private void ResolveDependencies()
	{
		m_Adapter.ClearDependencySubscriptions();
		m_DependencyIds?.Clear();
		if (ConfigDependencyCount == 0)
		{
			return;
		}
		PlayableObjectConfig ownerConfig = m_Adapter.OwnerConfig;
		if (ownerConfig == null)
		{
			return;
		}
		if (ownerConfig.dynamicsPropertyType == EPlayableObjectDynamicsPropertyType.EnemyGroup)
		{
			MJLog.LogError("【玩法子对象】【创建依赖】怪物组暂不支持配置创建依赖 playableId:{0} objectId:{1}", GetPlayableId(), GetOwnerObjectId(), ELogModule.Playable);
			return;
		}
		if (HasDependencyCycle())
		{
			MJLog.LogError("【玩法子对象】【创建依赖】存在循环依赖，当前对象的创建依赖已忽略 playableId:{0} objectId:{1}", GetPlayableId(), GetOwnerObjectId(), ELogModule.Playable);
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		for (int i = 0; i < m_ConfigDependencyIds.Count; i++)
		{
			int num = m_ConfigDependencyIds.get_Item(i);
			if (num == GetOwnerObjectId())
			{
				MJLog.LogError("【玩法子对象】【创建依赖】不能依赖自身 playableId:{0} objectId:{1}", GetPlayableId(), GetOwnerObjectId(), ELogModule.Playable);
			}
			else if (!hashSet.Add(num))
			{
				MJLog.LogError("【玩法子对象】【创建依赖】重复配置依赖 playableId:{0} objectId:{1} dependencyId:{2}", GetPlayableId(), GetOwnerObjectId(), num, ELogModule.Playable);
			}
			else if (m_Adapter.TrySubscribeDependency(num))
			{
				if (m_DependencyIds == null)
				{
					m_DependencyIds = new List<int>(ConfigDependencyCount);
				}
				m_DependencyIds.Add(num);
			}
		}
	}

	private bool HasDependencyCycle()
	{
		int ownerObjectId = GetOwnerObjectId();
		for (int i = 0; i < ConfigDependencyCount; i++)
		{
			HashSet<int> visitedObjectIds = new HashSet<int>();
			if (HasDependencyPath(m_ConfigDependencyIds.get_Item(i), ownerObjectId, visitedObjectIds))
			{
				return true;
			}
		}
		return false;
	}

	private bool HasDependencyPath(int currentObjectId, int targetObjectId, HashSet<int> visitedObjectIds)
	{
		if (currentObjectId == targetObjectId)
		{
			return true;
		}
		if (!visitedObjectIds.Add(currentObjectId) || !m_Adapter.TryGetDependencyConfig(currentObjectId, out var objectConfig))
		{
			return false;
		}
		List<int> createDependencyObjectIds = objectConfig.createDependencyObjectIds;
		if (createDependencyObjectIds == null)
		{
			return false;
		}
		for (int i = 0; i < createDependencyObjectIds.Count; i++)
		{
			if (HasDependencyPath(createDependencyObjectIds.get_Item(i), targetObjectId, visitedObjectIds))
			{
				return true;
			}
		}
		return false;
	}

	private bool AreDependenciesCreated()
	{
		for (int i = 0; i < (m_DependencyIds?.Count ?? 0); i++)
		{
			if (!m_Adapter.IsDependencyCreated(m_DependencyIds.get_Item(i)))
			{
				return false;
			}
		}
		return true;
	}

	private int GetPlayableId()
	{
		return (m_Adapter?.OwnerUnit?.id).GetValueOrDefault();
	}

	private int GetOwnerObjectId()
	{
		return m_Adapter?.OwnerObjectId ?? (-1);
	}
}
