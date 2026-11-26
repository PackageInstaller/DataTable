using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.World.WorldInteract;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Units.World;

public class InteractionComponent : AzurUnitComponent
{
	private int m_customId = int.MinValue;

	private Dictionary<int, int> m_CustomDataSid = new Dictionary<int, int>();

	private BiDictionary<int, WorldInteractCustomData> m_CustomDataDic = new BiDictionary<int, WorldInteractCustomData>();

	private List<DynamicInteract> m_DynamicInteractList = new List<DynamicInteract>();

	private bool m_HasSetDynamicInteractToEntity;

	private bool m_HasSetDynamicInteractToWorldGoItem;

	private List<WorldInteractCustomData> m_CustomDataList = new List<WorldInteractCustomData>();

	private Dictionary<int, int> m_Custom2TaskId = new Dictionary<int, int>();

	private List<int> m_ToDeleteInteractIdList = new List<int>();

	public WorldUnit TargetUnit { get; private set; }

	protected override void OnCreate()
	{
		TargetUnit = m_Target as WorldUnit;
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.LateUpdateTaskServerData, OnTaskDataChanged);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskChangeTraceTask, OnTaskDataChanged);
	}

	protected override void OnDispose()
	{
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.LateUpdateTaskServerData, OnTaskDataChanged);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskChangeTraceTask, OnTaskDataChanged);
		TargetUnit = null;
		for (int i = 0; i < m_CustomDataList.Count; i++)
		{
			ClassManager.Free(m_CustomDataList.get_Item(i));
		}
		m_CustomDataList.Clear();
		m_CustomDataDic.Clear();
		m_CustomDataSid.Clear();
		m_Custom2TaskId.Clear();
		m_HasSetDynamicInteractToEntity = false;
		m_HasSetDynamicInteractToWorldGoItem = false;
		m_customId = 0;
	}

	public void RefreshInteract()
	{
		SetInteractToEntity();
		SetInteractToWorldGoItem();
	}

	private void SetInteractToEntity()
	{
		EntityHandle entityTarget = GetEntityTarget();
		if (entityTarget == null)
		{
			return;
		}
		for (int i = 0; i < m_CustomDataList.Count; i++)
		{
			WorldInteractCustomData worldInteractCustomData = m_CustomDataList.get_Item(i);
			int key = m_CustomDataDic.Reverse.get_Item(worldInteractCustomData);
			AddCustomInteract(entityTarget, worldInteractCustomData, m_Custom2TaskId.get_Item(key));
			m_CustomDataSid.set_Item(key, worldInteractCustomData.sId);
			m_CustomDataDic.Remove(key);
		}
		if (m_CustomDataList.Count > 0)
		{
			m_CustomDataList.Clear();
		}
		if (!m_HasSetDynamicInteractToEntity)
		{
			for (int j = 0; j < m_DynamicInteractList.Count; j++)
			{
				int id = m_DynamicInteractList.get_Item(j).id;
				string param = m_DynamicInteractList.get_Item(j).param;
				AzurWorld.InteractMgr.AddInteractByConfigId(entityTarget, id, param);
			}
			m_HasSetDynamicInteractToEntity = true;
		}
	}

	private void SetInteractToWorldGoItem()
	{
		if (!(TargetUnit is WorldGoItem worldGoItem))
		{
			return;
		}
		for (int i = 0; i < m_CustomDataList.Count; i++)
		{
			WorldInteractCustomData worldInteractCustomData = m_CustomDataList.get_Item(i);
			worldGoItem.AddCustomInteraction(worldInteractCustomData);
			int key = m_CustomDataDic.Reverse.get_Item(worldInteractCustomData);
			m_CustomDataSid.set_Item(key, worldInteractCustomData.sId);
			m_CustomDataDic.Remove(key);
			if (!worldInteractCustomData.isOwnershipTaken)
			{
				ClassManager.Free(worldInteractCustomData);
			}
		}
		if (m_CustomDataList.Count > 0)
		{
			m_CustomDataList.Clear();
		}
		if (!m_HasSetDynamicInteractToWorldGoItem)
		{
			for (int j = 0; j < m_DynamicInteractList.Count; j++)
			{
				int id = m_DynamicInteractList.get_Item(j).id;
				string param = m_DynamicInteractList.get_Item(j).param;
				worldGoItem.AddInteraction(id, null, param);
			}
			m_HasSetDynamicInteractToWorldGoItem = true;
		}
	}

	public bool SetInteractData(WorldInteractCustomData data, int taskId, out int customId)
	{
		m_customId++;
		customId = m_customId;
		EntityHandle entityTarget = GetEntityTarget();
		WorldGoItem worldGoItem = TargetUnit as WorldGoItem;
		m_Custom2TaskId.set_Item(m_customId, taskId);
		if (entityTarget == null && (worldGoItem == null || worldGoItem.WorldGoItemInstance?.gameObject == null))
		{
			m_CustomDataList.Add(data);
			m_CustomDataDic[m_customId] = data;
			return true;
		}
		if (entityTarget != null)
		{
			AddCustomInteract(entityTarget, data, taskId);
		}
		else
		{
			AddGoItemCustomInteract(worldGoItem, data);
		}
		m_CustomDataSid.set_Item(m_customId, data.sId);
		return true;
	}

	private void AddGoItemCustomInteract(WorldGoItem worldGoItem, WorldInteractCustomData data)
	{
		worldGoItem.AddCustomInteraction(data);
		if (!data.isOwnershipTaken)
		{
			ClassManager.Free(data);
		}
	}

	private void AddCustomInteract(EntityHandle handle, WorldInteractCustomData data, int taskId)
	{
		WorldInteractObject worldInteractObject = AzurWorld.InteractMgr.AddInteractByConfigId(handle, data.interactId, null, checkConflict: false);
		_ = data.interactId;
		_ = data.sId;
		if (worldInteractObject != null)
		{
			worldInteractObject.InitCustomData(data);
			_ = data.sId;
		}
		else
		{
			ClassManager.Free(data);
		}
		RefreshHud(taskId, isShow: true);
	}

	public bool RemoveInteractData(int customId)
	{
		WorldInteractCustomData worldInteractCustomData = null;
		m_CustomDataSid.TryGetValue(customId, out var value);
		if (m_CustomDataSid.ContainsKey(customId))
		{
			EntityHandle entityTarget = GetEntityTarget();
			if (entityTarget == null)
			{
				RemoveWorldInteractBySid(value);
				m_CustomDataSid.Remove(customId);
			}
			else
			{
				AzurWorld.InteractMgr.RemoveInteractBySId(entityTarget, m_CustomDataSid.get_Item(customId));
				m_CustomDataSid.Remove(customId);
			}
		}
		if (m_Custom2TaskId.TryGetValue(customId, out var value2))
		{
			if (GetEntityTarget() != null)
			{
				GetEntityTarget().IsValid();
			}
			else
				_ = 0;
			RefreshHud(value2, isShow: false);
		}
		m_Custom2TaskId.Remove(customId);
		if (!m_CustomDataDic.ContainsKey(customId))
		{
			return false;
		}
		worldInteractCustomData = m_CustomDataDic[customId];
		if (m_CustomDataList.Contains(worldInteractCustomData))
		{
			m_CustomDataList.Remove(worldInteractCustomData);
		}
		m_CustomDataDic.Remove(customId);
		if (!worldInteractCustomData.isOwnershipTaken)
		{
			ClassManager.Free(worldInteractCustomData);
		}
		return true;
	}

	private EntityHandle GetEntityTarget()
	{
		if (TargetUnit == null)
		{
			return null;
		}
		return TargetUnit.GetInstance<WorldEntity>()?.BindHandle;
	}

	public bool CanSetInteractData(int customId)
	{
		if (m_CustomDataSid.ContainsKey(customId))
		{
			return false;
		}
		if (m_CustomDataDic.ContainsKey(customId))
		{
			return false;
		}
		return true;
	}

	public bool HasValidInteractData(int customId)
	{
		if (!m_CustomDataSid.TryGetValue(customId, out var value))
		{
			return false;
		}
		return AzurWorld.InteractMgr.GetWorldInteract(value) != null;
	}

	public bool IsInteractEnabled(int customId)
	{
		if (!m_CustomDataSid.TryGetValue(customId, out var value))
		{
			return true;
		}
		return AzurWorld.InteractMgr.GetWorldInteract(value)?.IsEnabled ?? true;
	}

	public void RemoveInteract()
	{
		foreach (int value in m_CustomDataSid.Values)
		{
			RemoveWorldInteractBySid(value);
		}
		m_CustomDataDic.Clear();
		m_CustomDataSid.Clear();
		m_HasSetDynamicInteractToEntity = false;
		m_HasSetDynamicInteractToWorldGoItem = false;
		if (m_CustomDataList.Count > 0)
		{
			for (int i = 0; i < m_CustomDataList.Count; i++)
			{
				ClassManager.Free(m_CustomDataList.get_Item(i));
			}
			m_CustomDataList.Clear();
		}
		if (GetEntityTarget() != null)
		{
			GetEntityTarget().IsValid();
		}
		else
			_ = 0;
		foreach (int value2 in m_Custom2TaskId.Values)
		{
			RefreshHud(value2, isShow: false);
		}
		m_Custom2TaskId.Clear();
	}

	private void RemoveWorldInteractBySid(int sid)
	{
		if (sid != 0)
		{
			AzurWorld.InteractMgr.RemoveWorldInteract(sid);
		}
	}

	public void AddDynamicInteract(DynamicInteract data)
	{
		m_DynamicInteractList.Add(data);
	}

	public void RefreshHud(int taskId, bool isShow)
	{
		EntityHandle entityTarget = GetEntityTarget();
		if (entityTarget != null && entityTarget.IsValid() && taskId != 0)
		{
			TaskTipHUDArgs taskTipHUDArgs = ClassManager.Get<TaskTipHUDArgs>();
			bool flag = AzurWorld.TaskMgr.HasStartNpcTask(taskId);
			AzurWorld.TaskMgr.GetIsTraceTask(taskId);
			AzurWorld.TaskMgr.HasExecuteTaskById(taskId);
			AzurWorld.TaskMgr.IsFinishTask(taskId);
			AzurWorld.TaskMgr.GetTraceTaskId();
			if (flag)
			{
				taskTipHUDArgs.IsShow = AzurWorld.TaskMgr.ShouldShowNpcStartTaskTip(taskId, isShow);
			}
			else
			{
				taskTipHUDArgs.IsShow = false;
			}
			taskTipHUDArgs.TaskId = taskId;
			entityTarget.GetEntity<AliveEntity>().Transmit(ETransmitType.TaskTipHUD, taskTipHUDArgs);
			taskTipHUDArgs.Free();
		}
	}

	private void OnTaskDataChanged(ETaskEvent id, VarList args)
	{
		m_ToDeleteInteractIdList.Clear();
		EntityHandle entityTarget = GetEntityTarget();
		if (entityTarget == null || !entityTarget.IsValid())
		{
			return;
		}
		int traceTaskId = AzurWorld.TaskMgr.GetTraceTaskId();
		bool flag = false;
		foreach (KeyValuePair<int, int> item in m_Custom2TaskId)
		{
			int key = item.Key;
			int value = item.Value;
			m_CustomDataSid.TryGetValue(key, out var value2);
			if (AzurWorld.InteractMgr.GetWorldInteract(value2) != null && value == traceTaskId)
			{
				flag = true;
			}
		}
		foreach (KeyValuePair<int, int> item2 in m_Custom2TaskId)
		{
			int key2 = item2.Key;
			int value3 = item2.Value;
			m_CustomDataSid.TryGetValue(key2, out var value4);
			if (AzurWorld.InteractMgr.GetWorldInteract(value4) == null)
			{
				RefreshHud(value3, isShow: false);
			}
			else
			{
				RefreshHud(value3, !flag);
			}
		}
	}
}
