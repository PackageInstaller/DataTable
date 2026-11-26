using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable;

public class TriggerAreaComponent : PlayableObjectComponent, IDynamicAreaUpdatePos
{
	private AzurUnitInstanceComponentBase m_InstanceComponentBase;

	private ObjectTriggerAreaConfig m_Config;

	private HashSet<ObjectTriggerAreaConfig.EAutoActivationControlPoint> m_ActivatePoints = new HashSet<ObjectTriggerAreaConfig.EAutoActivationControlPoint>();

	private HashSet<ObjectTriggerAreaConfig.EAutoActivationControlPoint> m_InactivatePoints = new HashSet<ObjectTriggerAreaConfig.EAutoActivationControlPoint>();

	private uint m_AreaCheckSid;

	private Action<AliveEntity> m_OnEntityEnter;

	private Action<AliveEntity> m_OnEntityExit;

	public PlayableObjectSpawner playableObjectSpawner => m_Target as PlayableObjectSpawner;

	public bool initialized { get; private set; }

	protected override void OnCreate()
	{
		Initialize();
		CheckAndApplyAutoActivation(ObjectTriggerAreaConfig.EAutoActivationControlPoint.PlayableObjectCreate);
	}

	protected override void OnInit()
	{
		RegisterEventCallbacks();
	}

	protected override void OnDispose()
	{
		InactivateAreaCheckInternal();
		UnregisterEventCallbacks();
		initialized = false;
		m_Config = null;
		m_ActivatePoints.Clear();
		m_InactivatePoints.Clear();
		m_OnEntityEnter = null;
		m_OnEntityExit = null;
	}

	public Vector3 UpdatePos()
	{
		PlayableObjectBase playableObjectBase = this.playableObjectBase;
		if (playableObjectBase != null)
		{
			if (m_InstanceComponentBase != null)
			{
				if (m_InstanceComponentBase.TryGetWorldPosition(out var pos))
				{
					return pos;
				}
			}
			else if (playableObjectSpawner?.sealedUnit != null)
			{
				m_InstanceComponentBase = playableObjectSpawner.sealedUnit.GetComponent<AzurUnitInstanceComponentBase>();
				if (m_InstanceComponentBase != null && m_InstanceComponentBase.TryGetWorldPosition(out var pos2))
				{
					return pos2;
				}
			}
			return playableObjectBase.Pos;
		}
		PlayableObject playableObject = this.playableObject;
		if (playableObject != null)
		{
			WorldEntity entity = playableObject.entity;
			if (entity != null)
			{
				return entity.transform.worldPosition;
			}
			if (playableObject.enemyGroup != null)
			{
				return playableObject.enemyGroup.GroupCenter;
			}
			return playableObject.Pos;
		}
		return Vector3.zero;
	}

	public void ActivateAreaCheck()
	{
		ActivateAreaCheckInternal();
	}

	public void InactivateAreaCheck()
	{
		InactivateAreaCheckInternal();
	}

	private void Initialize()
	{
		if (initialized)
		{
			return;
		}
		m_Config = null;
		m_ActivatePoints.Clear();
		m_InactivatePoints.Clear();
		ObjectTriggerAreaConfig objectTriggerAreaConfig = playableObject?.Cfg?.triggerAreaConfig;
		if (objectTriggerAreaConfig == null || objectTriggerAreaConfig.worldAreaConfigId == 0 || TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetData(objectTriggerAreaConfig.worldAreaConfigId) == null)
		{
			return;
		}
		initialized = true;
		m_Config = objectTriggerAreaConfig;
		foreach (ObjectTriggerAreaConfig.EAutoActivationControlPoint autoActivatePoint in m_Config.autoActivatePoints)
		{
			if (autoActivatePoint != ObjectTriggerAreaConfig.EAutoActivationControlPoint.None)
			{
				m_ActivatePoints.Add(autoActivatePoint);
			}
		}
		foreach (ObjectTriggerAreaConfig.EAutoActivationControlPoint autoInactivatePoint in m_Config.autoInactivatePoints)
		{
			if (autoInactivatePoint != ObjectTriggerAreaConfig.EAutoActivationControlPoint.None)
			{
				m_InactivatePoints.Add(autoInactivatePoint);
			}
		}
	}

	private void CheckAndApplyAutoActivation(ObjectTriggerAreaConfig.EAutoActivationControlPoint controlPoint)
	{
		if (initialized)
		{
			if (m_InactivatePoints.Contains(controlPoint))
			{
				InactivateAreaCheckInternal();
			}
			else if (m_ActivatePoints.Contains(controlPoint))
			{
				ActivateAreaCheckInternal();
			}
		}
	}

	private void ActivateAreaCheckInternal()
	{
		if (initialized && iPlayableObject != null && m_AreaCheckSid == 0 && AzurWorld.areaManager.AddDynamicAreaCheck(m_Config.worldAreaConfigId, m_Config.isDynamic ? this : null, iPlayableObject.Pos, out var uid, OnAreaUnitIn, OnAreaUnitOut, null, m_Config.areaTriggerConfigId))
		{
			m_AreaCheckSid = uid;
		}
	}

	private void InactivateAreaCheckInternal()
	{
		if (m_AreaCheckSid != 0)
		{
			AzurWorld.areaManager.RemoveAreaCheck(m_AreaCheckSid);
			m_AreaCheckSid = 0u;
		}
	}

	private void OnAreaUnitIn(IAreaUint areaUint, bool isCharacterChange)
	{
	}

	private void OnAreaUnitOut(IAreaUint areaUint, bool isCharacterChange)
	{
	}

	private void RegisterEventCallbacks()
	{
		if (!initialized)
		{
			return;
		}
		PlayableUnitNode playableUnitNode = null;
		PlayableObject playableObject = this.playableObject;
		if (playableObject != null && playableObject.belongUnit != null)
		{
			if (playableObject.IsEnemyGroup())
			{
				playableObject.OnEnemyGroupCreated -= OnLegacyObjAllEnemyCreated;
				playableObject.OnEnemyGroupCreated += OnLegacyObjAllEnemyCreated;
				playableObject.OnEnemyGroupDestroy -= OnLegacyObjAllEnemyDestroy;
				playableObject.OnEnemyGroupDestroy += OnLegacyObjAllEnemyDestroy;
			}
			else
			{
				playableObject.OnEntityCreated -= OnLegacyObjEntityCreated;
				playableObject.OnEntityCreated += OnLegacyObjEntityCreated;
				playableObject.OnEntityDestroy -= OnLegacyObjEntityDestroy;
				playableObject.OnEntityDestroy += OnLegacyObjEntityDestroy;
			}
			playableUnitNode = playableObject.belongUnit.node;
		}
		PlayableObjectBase playableObjectBase = this.playableObjectBase;
		if (playableObjectBase != null && playableObjectBase.belongUnit != null)
		{
			playableUnitNode = playableObjectBase.belongUnit.node;
			if (playableObjectBase is PlayableObjectSpawner playableObjectSpawner)
			{
				if (playableObjectSpawner.sealedUnit != null)
				{
					AzurUnitInstanceComponentBase component = playableObjectSpawner.sealedUnit.GetComponent<AzurUnitInstanceComponentBase>();
					if (component != null)
					{
						component.InternalOnInstanceCreated -= OnInstanceCreated;
						component.InternalOnInstanceCreated += OnInstanceCreated;
						component.InternalOnInstanceDestroy -= OnInstanceDestroy;
						component.InternalOnInstanceDestroy += OnInstanceDestroy;
						goto IL_01b3;
					}
				}
				AzurUnitCreateComponent component2 = playableObjectSpawner.GetComponent<AzurUnitCreateComponent>();
				if (component2 != null)
				{
					component2.onUnitInitializedInternal = (Action<AzurUnitCreateComponent>)Delegate.Remove(component2.onUnitInitializedInternal, new Action<AzurUnitCreateComponent>(OnObjectSpawnerSealedUnitCreated));
					component2.onUnitInitializedInternal = (Action<AzurUnitCreateComponent>)Delegate.Combine(component2.onUnitInitializedInternal, new Action<AzurUnitCreateComponent>(OnObjectSpawnerSealedUnitCreated));
				}
			}
		}
		goto IL_01b3;
		IL_01b3:
		if (playableUnitNode != null)
		{
			playableUnitNode.OnPlayableStartEvent -= OnPlayableStart;
			playableUnitNode.OnPlayableStartEvent += OnPlayableStart;
		}
	}

	private void UnregisterEventCallbacks()
	{
		if (!initialized)
		{
			return;
		}
		PlayableUnitNode playableUnitNode = null;
		PlayableObject playableObject = this.playableObject;
		if (playableObject != null && playableObject.belongUnit != null)
		{
			if (playableObject.IsEnemyGroup())
			{
				playableObject.OnEnemyGroupCreated -= OnLegacyObjAllEnemyCreated;
				playableObject.OnEnemyGroupDestroy -= OnLegacyObjAllEnemyDestroy;
			}
			else
			{
				playableObject.OnEntityCreated -= OnLegacyObjEntityCreated;
				playableObject.OnEntityDestroy -= OnLegacyObjEntityDestroy;
			}
			playableUnitNode = playableObject.belongUnit.node;
		}
		PlayableObjectBase playableObjectBase = this.playableObjectBase;
		if (playableObjectBase != null && playableObjectBase.belongUnit != null)
		{
			playableUnitNode = playableObjectBase.belongUnit.node;
			if (playableObjectBase is PlayableObjectSpawner { sealedUnit: not null } playableObjectSpawner)
			{
				AzurUnitInstanceComponentBase component = playableObjectSpawner.sealedUnit.GetComponent<AzurUnitInstanceComponentBase>();
				if (component != null)
				{
					component.InternalOnInstanceCreated -= OnInstanceCreated;
					component.InternalOnInstanceDestroy -= OnInstanceDestroy;
				}
			}
		}
		if (playableUnitNode != null)
		{
			playableUnitNode.OnPlayableStartEvent -= OnPlayableStart;
		}
	}

	private void OnObjectSpawnerSealedUnitCreated(AzurUnitCreateComponent unitCreateComponent)
	{
		if (unitCreateComponent == null)
		{
			return;
		}
		unitCreateComponent.onUnitInitializedInternal = (Action<AzurUnitCreateComponent>)Delegate.Remove(unitCreateComponent.onUnitInitializedInternal, new Action<AzurUnitCreateComponent>(OnObjectSpawnerSealedUnitCreated));
		if (!initialized)
		{
			return;
		}
		PlayableObjectSpawner playableObjectSpawner = this.playableObjectSpawner;
		if (playableObjectSpawner != null && playableObjectSpawner.sealedUnit != null)
		{
			AzurUnitInstanceComponentBase component = playableObjectSpawner.sealedUnit.GetComponent<AzurUnitInstanceComponentBase>();
			if (component != null)
			{
				component.InternalOnInstanceCreated -= OnInstanceCreated;
				component.InternalOnInstanceCreated += OnInstanceCreated;
				component.InternalOnInstanceDestroy -= OnInstanceDestroy;
				component.InternalOnInstanceDestroy += OnInstanceDestroy;
			}
		}
	}

	private void OnPlayableStart(PlayableUnit playableUnit)
	{
		CheckAndApplyAutoActivation(ObjectTriggerAreaConfig.EAutoActivationControlPoint.PlayableStart);
	}

	private void OnInstanceCreated(AzurUnitInstanceComponentBase comp)
	{
		CheckAndApplyAutoActivation(ObjectTriggerAreaConfig.EAutoActivationControlPoint.ObjectInstanceCreate);
	}

	private void OnInstanceDestroy(AzurUnitInstanceComponentBase comp)
	{
		CheckAndApplyAutoActivation(ObjectTriggerAreaConfig.EAutoActivationControlPoint.ObjectInstanceDestroy);
	}

	private void OnLegacyObjAllEnemyCreated(PlayableObject legacyObj)
	{
		CheckAndApplyAutoActivation(ObjectTriggerAreaConfig.EAutoActivationControlPoint.ObjectInstanceCreate);
	}

	private void OnLegacyObjAllEnemyDestroy(PlayableObject legacyObj)
	{
		CheckAndApplyAutoActivation(ObjectTriggerAreaConfig.EAutoActivationControlPoint.ObjectInstanceDestroy);
	}

	private void OnLegacyObjEntityCreated(PlayableObject legacyObj)
	{
		CheckAndApplyAutoActivation(ObjectTriggerAreaConfig.EAutoActivationControlPoint.ObjectInstanceCreate);
	}

	private void OnLegacyObjEntityDestroy(PlayableObject legacyObj, int entityId)
	{
		CheckAndApplyAutoActivation(ObjectTriggerAreaConfig.EAutoActivationControlPoint.ObjectInstanceDestroy);
	}
}
