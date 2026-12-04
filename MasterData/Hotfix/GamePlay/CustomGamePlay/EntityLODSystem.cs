using System;
using System.Collections.Generic;
using System.Diagnostics;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class EntityLODSystem : ExecuteSystemBase<Game>, IInitializeSystem, ISystem, IResetable
{
	protected LODProfilerData _mLODProfilerData = new LODProfilerData();

	protected IMatcher _monsterMatcher;

	protected IMatcher _roleShowVisualMatcher;

	protected const int ActiveMinForMonsterLOD = 32;

	protected EntityLODConfig[] _lodConfigs = new EntityLODConfig[4];

	protected uint _densityCheckInterval = 5u;

	protected float _densityThreshold = 0.8f;

	protected Dictionary<uint, EntityLODLevel> _entityLODLevels = new Dictionary<uint, EntityLODLevel>();

	protected Dictionary<EntityLODLevel, int> _currentLODCounts = new Dictionary<EntityLODLevel, int>();

	protected uint _lastDensityCheckTime;

	protected float _lodDistanceForNormal = 80f;

	protected float _lodDistanceForElite = 100f;

	protected float _lodDistanceSqrForNormal;

	protected float _lodDistanceSqrForElite;

	protected uint _checkInterval = 3u;

	protected Dictionary<uint, uint> _lastCheckTimes = new Dictionary<uint, uint>();

	protected bool AllActickMode;

	protected List<uint> _activeMonsterEntities = new List<uint>(32);

	protected HashSet<uint> _activeMonsterSet = new HashSet<uint>();

	protected void ConfigureLOD(EntityLODLevel level, float distance, uint interval, int maxMonsters, float smoothness)
	{
		if ((int)level < _lodConfigs.Length)
		{
			_lodConfigs[(int)level] = new EntityLODConfig
			{
				Distance = distance,
				DistanceSqr = distance * distance,
				CheckInterval = interval,
				MaxMonsters = maxMonsters,
				TransitionSmoothness = smoothness
			};
		}
	}

	public EntityLODSystem(IMatcher matcher)
		: base(matcher)
	{
		InitCounts();
	}

	private void InitCounts()
	{
		_currentLODCounts.Clear();
		foreach (EntityLODLevel value in Enum.GetValues(typeof(EntityLODLevel)))
		{
			_currentLODCounts[value] = 0;
		}
	}

	public void Initialize()
	{
		OnInitialize();
	}

	public void Reset()
	{
		OnReset();
	}

	public override void Execute()
	{
		World world = GetWorld();
		OnExecute(world);
	}

	public virtual void OnInitialize()
	{
	}

	public virtual void OnReset()
	{
		_activeMonsterEntities.Clear();
		_activeMonsterSet.Clear();
		_lastCheckTimes.Clear();
		_entityLODLevels.Clear();
		InitCounts();
	}

	public virtual bool OnExecute(World world)
	{
		Entity[] entities = m_Context.GetEntities(_monsterMatcher);
		if (GameModeUtils.IsARAMorARAMRankMode(world))
		{
			AllActickMode = true;
		}
		if (AllActickMode)
		{
			CheckProcessWillRemoveMonster(world);
			Entity[] array = entities;
			foreach (Entity monster in array)
			{
				AddToActiveList(world, monster);
			}
			return false;
		}
		return true;
	}

	protected void CheckProcessWillRemoveMonster(World world)
	{
		if (_activeMonsterEntities.Count <= 0)
		{
			return;
		}
		for (int num = _activeMonsterEntities.Count - 1; num >= 0; num--)
		{
			uint num2 = _activeMonsterEntities[num];
			Entity entity = world.GetEntity(num2);
			if (num2 == 0 || entity == null || !PawnUtil.IsAlive(entity))
			{
				_activeMonsterEntities.RemoveAt(num);
				_activeMonsterSet.Remove(num2);
				if (_lastCheckTimes.ContainsKey(num2))
				{
					_lastCheckTimes.Remove(num2);
				}
				if (_entityLODLevels.TryGetValue(num2, out var value))
				{
					if (_currentLODCounts.ContainsKey(value) && _currentLODCounts[value] > 0)
					{
						_currentLODCounts[value]--;
					}
					_entityLODLevels.Remove(num2);
				}
			}
		}
	}

	protected void AddToActiveList(World world, Entity monster)
	{
		if (!_activeMonsterSet.Contains(monster.ID))
		{
			_activeMonsterEntities.Add(monster.ID);
			_activeMonsterSet.Add(monster.ID);
			if (!monster.HasTag(49))
			{
				monster.AddTag(49);
			}
		}
	}

	protected bool IsActiveMonsterEntity(uint id)
	{
		return _activeMonsterSet.Contains(id);
	}

	protected void RemoveFromActiveList(World world, Entity monster)
	{
		uint iD = monster.ID;
		if (!_activeMonsterSet.Contains(iD))
		{
			if (monster.HasTag(49))
			{
				monster.RemoveTag(49);
			}
			return;
		}
		_activeMonsterSet.Remove(iD);
		if (_activeMonsterEntities.Contains(iD))
		{
			_activeMonsterEntities.Remove(iD);
		}
		if (monster.HasTag(49))
		{
			monster.RemoveTag(49);
		}
	}

	protected bool IsPerformingAction(Entity monster)
	{
		VelocityComponent component = monster.GetComponent<VelocityComponent>();
		if (component != null)
		{
			return !component.UnTickable;
		}
		return false;
	}

	protected void UpdateLODDensity()
	{
		if (GetWorld().CommandFrame - _lastDensityCheckTime >= _densityCheckInterval)
		{
			_lastDensityCheckTime = GetWorld().CommandFrame;
		}
	}

	protected EntityLODLevel CalculateLODLevel(Entity monster, float sqrDist)
	{
		if (monster.HasTag(50))
		{
			return EntityLODLevel.High;
		}
		for (int i = 0; i < _lodConfigs.Length; i++)
		{
			if (i < 3 && sqrDist <= _lodConfigs[i].DistanceSqr)
			{
				EntityLODLevel entityLODLevel = (EntityLODLevel)i;
				if (!_currentLODCounts.TryGetValue(entityLODLevel, out var value))
				{
					return entityLODLevel;
				}
				if (value < _lodConfigs[i].MaxMonsters)
				{
					return entityLODLevel;
				}
			}
		}
		return EntityLODLevel.Low;
	}

	protected bool UpdateLODState(World world, Entity monster, EntityLODLevel newLevel)
	{
		uint iD = monster.ID;
		bool flag = _entityLODLevels.TryGetValue(iD, out var value);
		if (flag && value != newLevel && _currentLODCounts.ContainsKey(value) && _currentLODCounts[value] > 0)
		{
			_currentLODCounts[value]--;
		}
		if (!_currentLODCounts.ContainsKey(newLevel))
		{
			_currentLODCounts[newLevel] = 0;
		}
		if (!flag || value != newLevel)
		{
			_currentLODCounts[newLevel]++;
		}
		_entityLODLevels[iD] = newLevel;
		return newLevel < EntityLODLevel.Inactive;
	}

	[Conditional("DEBUG")]
	protected void ProfilerBeginFrame(int count)
	{
	}

	[Conditional("DEBUG")]
	protected void ProfilerRecordDecision(EntityLODLevel level, LODActiveReason reason)
	{
	}

	[Conditional("DEBUG")]
	protected void ProfilerEndFrame()
	{
	}
}
