using System.Collections.Generic;
using Lens.Framework.Tools.RuntimeInspectorNamespace;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class AvoidHeatMapBehavior : SteeringBehavior
{
	private EntityHandle _MaxHeatEntity;

	private EEntityTypeFilter _AvoidDetectTypeMask = EEntityTypeFilter.Alive;

	private EntityHandle _tarEntity;

	private Vector3 lastPos;

	private List<EntityHandle> _resultHeroList = new List<EntityHandle>();

	private List<EntityHandle> _resultMonsterList = new List<EntityHandle>();

	private float _HeatDetectRange = 100f;

	private float _MaxHeatValue;

	private float _HeatThresHold = 0.1f;

	private float _BrakingWeight = 1f;

	private float _IsMoveThresh = 0.25f;

	private bool _IsBlocked;

	private float _BlockTimer;

	private float _BlockTimeThress = 1f;

	public EntityHandle TarEntity
	{
		get
		{
			return _tarEntity;
		}
		set
		{
			_tarEntity = value;
		}
	}

	public override void Init(EntityHandle entity, DoMoveSystem _system)
	{
		base.Init(entity, _system);
		Priority = 100;
	}

	public override bool IsFinished()
	{
		return _IsBlocked;
	}

	public override void OnReset()
	{
		_MaxHeatValue = 0f;
		_IsBlocked = false;
		_BlockTimer = 0f;
		_MaxHeatEntity = null;
		_tarEntity = null;
		_resultHeroList.Clear();
		_resultMonsterList.Clear();
		base.OnReset();
	}

	public override void Decorate(DoMoveState state)
	{
		GetMaxHeat(out _MaxHeatEntity);
		if (_MaxHeatEntity == null || _MaxHeatValue <= 0f || _MaxHeatEntity.GetEntity<AliveEntity>().data.aliveState != EEntityAliveState.Alive)
		{
			return;
		}
		Vector3 dir = _MaxHeatEntity.GetEntity<AliveEntity>().data.transform.worldPosition - m_entity.GetEntity<AliveEntity>().data.transform.worldPosition;
		dir = m_entity.GetEntity<AliveEntity>().data.transform.InverseTransformDirection(dir).toXZ().normalized;
		float num = 1f;
		if (dir.x > 0f)
		{
			num = -1f;
		}
		float num2 = _BrakingWeight * (2f - _BrakingWeight);
		float x = num * (1f + _MaxHeatValue / 8f);
		float z = 1f - num2 - _MaxHeatValue / 8f;
		Vector3 vector = new Vector3(x, 0f, z);
		vector = Vector3.ClampMagnitude(vector, 1f);
		Vector3 vector2 = m_entity.GetEntity<AliveEntity>().transform.rotation * vector;
		if (Vector3.Distance(m_entity.GetEntity<AliveEntity>().transform.position, lastPos).square() < _IsMoveThresh)
		{
			vector2 = -m_entity.GetEntity<AliveEntity>().transform.forward;
			_BlockTimer += TimeManager.globalDeltaTime;
			if (_BlockTimer > _BlockTimeThress && !_IsBlocked)
			{
				_IsBlocked = true;
			}
		}
		else
		{
			_IsBlocked = false;
			_BlockTimer = 0f;
		}
		vector2.y = 0f;
		state.TargetDirection = vector2;
		state.TargetVelocity = vector2 * state.TargetVelocity.magnitude;
		lastPos = m_entity.GetEntity<AliveEntity>().transform.position;
	}

	private void GetMaxHeat(out EntityHandle _MaxHeatEntity)
	{
		_MaxHeatEntity = null;
		ETargetType targetCampType = ETargetType.Ally;
		if (m_entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Pet)
		{
			targetCampType = ETargetType.Enemy;
		}
		else if (m_entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Monster)
		{
			targetCampType = ETargetType.Ally;
		}
		ECampTypeFilter targetCampType2 = LockUtility.GetTargetCampType(m_entity.GetEntity<AliveEntity>().data.campType, targetCampType);
		if ((targetCampType2 & ECampTypeFilter.Player) != 0)
		{
			List<EntityHandle> allHeroes = EntityManager.GetAllHeroes();
			allHeroes = GetInRangeHeroEntitys(allHeroes);
			_MaxHeatValue = CalMaxHeatValueEntity(allHeroes, out _MaxHeatEntity);
		}
		else if ((targetCampType2 & ECampTypeFilter.Monster) != 0)
		{
			List<EntityHandle> allMonsters = EntityManager.GetAllMonsters();
			allMonsters = GetInRangeMonsterEntitys(allMonsters);
			_MaxHeatValue = CalMaxHeatValueEntity(allMonsters, out _MaxHeatEntity);
		}
	}

	private List<EntityHandle> GetInRangeHeroEntitys(List<EntityHandle> sources)
	{
		if (sources != null && sources.Count > 0)
		{
			_resultHeroList.Clear();
			foreach (EntityHandle source in sources)
			{
				Entity entity = source.entity;
				float num = Vector3.Distance(entity.data.transform.position, m_entity.GetEntity<AliveEntity>().data.transform.position);
				Vector3 vector = m_entity.GetEntity<AliveEntity>().data.transform.InverseTransformPoint(entity.data.transform.worldPosition);
				if (!(num <= _HeatDetectRange) || !(vector.z > 0f))
				{
					continue;
				}
				if (_tarEntity != null && _tarEntity.IsNull())
				{
					if (_tarEntity != source)
					{
						_resultHeroList.Add(source);
					}
				}
				else
				{
					_resultHeroList.Add(source);
				}
			}
			return _resultHeroList;
		}
		return null;
	}

	private List<EntityHandle> GetInRangeMonsterEntitys(List<EntityHandle> sources)
	{
		if (sources != null && sources.Count > 0)
		{
			_resultMonsterList.Clear();
			foreach (EntityHandle source in sources)
			{
				Entity entity = source.entity;
				float num = Vector3.Distance(entity.data.transform.position, m_entity.GetEntity<AliveEntity>().data.transform.position);
				Vector3 vector = m_entity.GetEntity<AliveEntity>().data.transform.InverseTransformPoint(entity.data.transform.worldPosition);
				if (!(num <= _HeatDetectRange) || !(vector.z > 0f))
				{
					continue;
				}
				if (_tarEntity != null && _tarEntity.IsValid())
				{
					if (_tarEntity != source)
					{
						_resultMonsterList.Add(source);
					}
				}
				else
				{
					_resultMonsterList.Add(source);
				}
			}
			return _resultMonsterList;
		}
		return null;
	}

	private float CalMaxHeatValueEntity<T>(List<T> entities, out EntityHandle maxHeatEntity) where T : EntityHandle
	{
		if (entities == null || entities.Count == 0)
		{
			maxHeatEntity = null;
			return 0f;
		}
		float num = 0f;
		EntityHandle entityHandle = null;
		foreach (T entity in entities)
		{
			AliveEntity aliveEntity = entity.entity as AliveEntity;
			if (aliveEntity.data.campType == ECampType.Player)
			{
				continue;
			}
			float avoidnessHeatLevel = aliveEntity.data.unitPropertyConfig.avoidnessHeatLevel;
			float avoidnessHeatDecayRate = aliveEntity.data.unitPropertyConfig.avoidnessHeatDecayRate;
			float num2 = Vector3.Distance(aliveEntity.data.transform.position, m_entity.GetEntity<AliveEntity>().data.transform.position);
			float num3 = CalZeroHeatDistance(avoidnessHeatLevel, avoidnessHeatDecayRate);
			if (num2 < num3)
			{
				float num4 = CalHeatAtDistance(avoidnessHeatLevel, avoidnessHeatDecayRate, num2);
				if (num4 > num)
				{
					num = num4;
					entityHandle = entity;
				}
			}
		}
		maxHeatEntity = entityHandle;
		return num;
	}

	private float CalZeroHeatDistance(float initialHeat, float heatDecayRate)
	{
		return (0f - Mathf.Log(_HeatThresHold / initialHeat)) / heatDecayRate;
	}

	private static float CalHeatAtDistance(float initialHeat, float heatDecayRate, float distance)
	{
		return initialHeat * Mathf.Exp((0f - heatDecayRate) * distance);
	}
}
