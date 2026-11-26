using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskWriteBehaviorTreeBlackboardControl : TaskBaseCommonControl
{
	private struct OriginalBlackboardValue
	{
		public int graphOwnerRid;

		public string key;

		public object value;

		public IBlackboard blackboard;

		public AliveEntity aliveEntity;
	}

	private struct TargetBlackboard
	{
		public int id;

		public IBlackboard blackboard;

		public AliveEntity aliveEntity;
	}

	private enum EPostWriteBehavior
	{
		PlayAnimation
	}

	private const float RefreshInterval = 0.3f;

	private const int ValueTypeInt = 0;

	private const int ValueTypeFloat = 1;

	private const int ValueTypeBool = 2;

	private const int ValueTypeString = 3;

	private const int ValueTypeVector3 = 4;

	private const int TargetTypeEnemyGroup = 1;

	private const string BlackboardKeySelfAnim = "selfAnim";

	private float m_Timer;

	private bool m_HasApplied;

	private readonly Dictionary<string, OriginalBlackboardValue> m_OriginalValues = new Dictionary<string, OriginalBlackboardValue>();

	private readonly List<TargetBlackboard> m_TargetBlackboards = new List<TargetBlackboard>();

	private TaskWriteBehaviorTreeBlackboardController m_Data => TryGetControllerData<TaskWriteBehaviorTreeBlackboardController>();

	protected override void OnCreateObject(TaskBaseCommonController controller, int taskId)
	{
		base.OnCreateObject(controller, taskId);
		m_Timer = 0f;
		m_HasApplied = false;
		TryApply();
	}

	public override void UpdateObject()
	{
		if (!m_HasApplied)
		{
			if (m_Timer > 0f)
			{
				m_Timer -= Time.deltaTime;
				return;
			}
			m_Timer = 0.3f;
			TryApply();
		}
	}

	public override void ResetObject()
	{
		RestoreBlackboardValues();
		m_OriginalValues.Clear();
		m_Timer = 0f;
		m_HasApplied = false;
		base.ResetObject();
	}

	public override bool IsStopObject()
	{
		return false;
	}

	public override bool IsCanDelete()
	{
		return CheckStateIsFinished();
	}

	public override bool CheckStateIsAlive()
	{
		if (base.CheckStateIsAlive() && CheckNowTransTask())
		{
			return m_Data != null;
		}
		return false;
	}

	private void TryApply()
	{
		TaskWriteBehaviorTreeBlackboardController data = m_Data;
		if (data == null || data.entries == null || data.entries.Count == 0)
		{
			m_HasApplied = true;
		}
		else
		{
			if (!CheckStateIsAlive() || !TryGetTargetBlackboards(m_TargetBlackboards))
			{
				return;
			}
			bool hasApplied = true;
			for (int i = 0; i < m_TargetBlackboards.Count; i++)
			{
				TargetBlackboard target = m_TargetBlackboards.get_Item(i);
				for (int j = 0; j < data.entries.Count; j++)
				{
					if (!ApplyEntry(target, data.entries.get_Item(j)))
					{
						hasApplied = false;
					}
				}
			}
			m_HasApplied = hasApplied;
		}
	}

	private bool ApplyEntry(TargetBlackboard target, TaskWriteBehaviorTreeBlackboardEntry entry)
	{
		if (entry == null || string.IsNullOrEmpty(entry.key))
		{
			return true;
		}
		switch (entry.valueType)
		{
		case 0:
			return SetBlackboardValueAndExecutePostBehavior(target, entry.key, entry.intValue);
		case 1:
			return SetBlackboardValueAndExecutePostBehavior(target, entry.key, entry.floatValue);
		case 2:
			return SetBlackboardValueAndExecutePostBehavior(target, entry.key, entry.boolValue);
		case 3:
		{
			string value2 = entry.stringValue ?? string.Empty;
			return SetBlackboardValueAndExecutePostBehavior(target, entry.key, value2);
		}
		case 4:
		{
			Vector3 value = ((entry.vectorValue != null) ? entry.vectorValue.ToVector3() : Vector3.zero);
			return SetBlackboardValueAndExecutePostBehavior(target, entry.key, value);
		}
		default:
			return false;
		}
	}

	private bool SetBlackboardValueAndExecutePostBehavior<T>(TargetBlackboard target, string key, T value)
	{
		bool flag = SetBlackboardValue(target, key, value);
		if (flag)
		{
			TryExecutePostWriteBehavior(target.aliveEntity, key, value);
		}
		return flag;
	}

	private bool SetBlackboardValue<T>(TargetBlackboard target, string key, T value)
	{
		IBlackboard blackboard = target.blackboard;
		if (blackboard == null)
		{
			return false;
		}
		Variable variable = blackboard.GetVariable(key);
		if (variable == null)
		{
			return false;
		}
		string cacheKey = GetCacheKey(target.id, key);
		if (!m_OriginalValues.ContainsKey(cacheKey))
		{
			m_OriginalValues.Add(cacheKey, new OriginalBlackboardValue
			{
				graphOwnerRid = target.id,
				key = key,
				value = variable.value,
				blackboard = blackboard,
				aliveEntity = target.aliveEntity
			});
		}
		try
		{
			variable.value = value;
		}
		catch
		{
			return false;
		}
		return true;
	}

	private void TryExecutePostWriteBehavior(AliveEntity aliveEntity, string key, object value)
	{
		if (TryGetPostWriteBehavior(key, out var behavior) && value != null && behavior == EPostWriteBehavior.PlayAnimation && value is string text && !string.IsNullOrEmpty(text))
		{
			aliveEntity?.PlayAnimation(text);
		}
	}

	private static bool TryGetPostWriteBehavior(string key, out EPostWriteBehavior behavior)
	{
		if (string.Equals(key, "selfAnim"))
		{
			behavior = EPostWriteBehavior.PlayAnimation;
			return true;
		}
		behavior = EPostWriteBehavior.PlayAnimation;
		return false;
	}

	private void RestoreBlackboardValues()
	{
		if (m_OriginalValues.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<string, OriginalBlackboardValue> originalValue in m_OriginalValues)
		{
			OriginalBlackboardValue value = originalValue.Value;
			IBlackboard blackboard = value.blackboard;
			if (blackboard == null && !TryGetRuntimeBlackboard(value.graphOwnerRid, out blackboard))
			{
				continue;
			}
			Variable variable = blackboard.GetVariable(value.key);
			if (variable != null)
			{
				try
				{
					variable.value = value.value;
					TryExecutePostWriteBehavior(value.aliveEntity, value.key, value.value);
				}
				catch
				{
				}
			}
		}
	}

	private bool TryGetTargetBlackboards(List<TargetBlackboard> targets)
	{
		targets.Clear();
		TaskWriteBehaviorTreeBlackboardController data = m_Data;
		if (data == null)
		{
			return false;
		}
		if (data.targetType == 1)
		{
			return TryGetEnemyGroupBlackboards(data.npcId, data.behaviorTreeId, targets);
		}
		if (!TryGetCurrentBlackboard(out var graphOwnerRid, out var blackboard, out var aliveEntity))
		{
			return false;
		}
		targets.Add(new TargetBlackboard
		{
			id = graphOwnerRid,
			blackboard = blackboard,
			aliveEntity = aliveEntity
		});
		return true;
	}

	private bool TryGetCurrentBlackboard(out int graphOwnerRid, out IBlackboard blackboard, out AliveEntity aliveEntity)
	{
		graphOwnerRid = 0;
		blackboard = null;
		aliveEntity = null;
		TaskWriteBehaviorTreeBlackboardController data = m_Data;
		if (data == null)
		{
			return false;
		}
		EntityHandle npcEntity = TaskHelper.GetNpcEntity(m_taskId, (ETaskNpcSelectType)data.npcType, data.mapId, data.npcId);
		if (npcEntity == null || !npcEntity.IsValid())
		{
			return false;
		}
		WorldEntity entity = npcEntity.GetEntity<WorldEntity>();
		if (entity == null || !entity.IsValid())
		{
			return false;
		}
		aliveEntity = npcEntity.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return false;
		}
		graphOwnerRid = entity.worldData?.CurrentBevTreeRID ?? 0;
		if (graphOwnerRid == 0)
		{
			return false;
		}
		return TryGetRuntimeBlackboard(graphOwnerRid, out blackboard);
	}

	private bool TryGetEnemyGroupBlackboards(long enemyGroupCreateId, int behaviorTreeId, List<TargetBlackboard> targets)
	{
		TaskObjectControlHandler taskObjectControlHandler = m_TaskCore?.GetBaseHandle<TaskObjectControlHandler>();
		EnemyGroupUnit enemyGroup = null;
		TaskCommonControlHandler taskCommonControlHandler = m_TaskCore?.GetBaseHandle<TaskCommonControlHandler>();
		if (taskCommonControlHandler != null)
		{
			using IEnumerator<ITaskCommonControl> enumerator = taskCommonControlHandler.GetCommonListYield().GetEnumerator();
			while (enumerator.MoveNext() && (!(enumerator.Current is TaskCreateBattleUnitControl taskCreateBattleUnitControl) || !taskCreateBattleUnitControl.TryGetEnemyGroup(m_taskId, enemyGroupCreateId, out enemyGroup)))
			{
			}
		}
		if (enemyGroup == null)
		{
			enemyGroup = (taskObjectControlHandler?.GetTaskObjectByTemplate<TaskEnemiesObject>(m_taskId, enemyGroupCreateId))?.group;
		}
		if (enemyGroup == null || !enemyGroup.IsAllEnemyEntityCreated())
		{
			return false;
		}
		TDWorldEnemyGroup data = TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(enemyGroup.GroupID);
		bool flag = false;
		for (int i = 0; i < enemyGroup.MaxEnemyCount; i++)
		{
			if (behaviorTreeId <= 0 || !(data != null) || data.GetEnemyAI(i) == behaviorTreeId)
			{
				int entityIDByEnemyIndex = enemyGroup.GetEntityIDByEnemyIndex(i);
				if (entityIDByEnemyIndex == 0)
				{
					flag = true;
				}
				else if (!TryAddEnemyGroupTarget(entityIDByEnemyIndex, targets))
				{
					flag = true;
				}
			}
		}
		if (targets.Count > 0)
		{
			return !flag;
		}
		return false;
	}

	private bool TryAddEnemyGroupTarget(int entityId, List<TargetBlackboard> targets)
	{
		EntityHandle entityHandle = EntityManager.GetMonsterEntity(entityId);
		if (entityHandle == null || !entityHandle.IsValid())
		{
			entityHandle = EntityManager.GetEntity(entityId);
		}
		if (entityHandle == null || !entityHandle.IsValid())
		{
			return false;
		}
		WorldEntity entity = entityHandle.GetEntity<WorldEntity>();
		AliveEntity entity2 = entityHandle.GetEntity<AliveEntity>();
		int valueOrDefault = (entity?.worldData?.CurrentBevTreeRID).GetValueOrDefault();
		if (valueOrDefault != 0 && TryGetRuntimeBlackboard(valueOrDefault, out var blackboard))
		{
			targets.Add(new TargetBlackboard
			{
				id = valueOrDefault,
				blackboard = blackboard,
				aliveEntity = entity2
			});
			return true;
		}
		IBlackboard blackboard2 = entity2?.ai?.graph?.blackboard;
		if (blackboard2 == null)
		{
			return false;
		}
		targets.Add(new TargetBlackboard
		{
			id = -entityId,
			blackboard = blackboard2,
			aliveEntity = entity2
		});
		return true;
	}

	private static bool TryGetRuntimeBlackboard(int graphOwnerRid, out IBlackboard blackboard)
	{
		blackboard = null;
		if (!AzurWorld.GraphOwnerMgr.GetAzurGraphOwner(graphOwnerRid, out var azurGraphOwner))
		{
			return false;
		}
		GraphOwner graphOwner = azurGraphOwner.GetGraphOwner();
		if (graphOwner == null)
		{
			return false;
		}
		if (!azurGraphOwner.CheckInitialized())
		{
			return false;
		}
		if (graphOwner.graph == null)
		{
			return false;
		}
		blackboard = graphOwner.graph.blackboard;
		return blackboard != null;
	}

	private static string GetCacheKey(int graphOwnerRid, string key)
	{
		return $"{graphOwnerRid}:{key}";
	}
}
