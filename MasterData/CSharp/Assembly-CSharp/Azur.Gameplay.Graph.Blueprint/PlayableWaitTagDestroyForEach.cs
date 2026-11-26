using System;
using System.Collections.Generic;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 监听玩法组每个对象销毁【根据Tag】", 0)]
[Category("世界/玩法")]
[Description("监听指定Tag下每个玩法对象销毁（含AOI出范围销毁），每销毁一个对象输出一次")]
public class PlayableWaitTagDestroyForEach : BasePlayableFlowNode
{
	private FlowOutput m_Out;

	private FlowOutput m_OutEachDestroyed;

	private ValueInput<string> m_Tag;

	private readonly Dictionary<int, Action<AzurUnitInstanceComponentBase>> m_CbMap = new Dictionary<int, Action<AzurUnitInstanceComponentBase>>();

	private readonly Dictionary<int, Action<PlayableObject, int>> m_OldCbMap = new Dictionary<int, Action<PlayableObject, int>>();

	private readonly Dictionary<int, PlayableObjectBase> m_ObjMap = new Dictionary<int, PlayableObjectBase>();

	private readonly Dictionary<int, PlayableObject> m_OldObjMap = new Dictionary<int, PlayableObject>();

	private readonly List<int> m_IndexList = new List<int>();

	private EntityHandle m_DestroyedEntity;

	private int m_DestroyedIndex;

	private int m_RequestVersion;

	private bool m_IsListening;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		AddFlowInput("停止监听", OnStopListenInput);
		m_Out = AddFlowOutput("Out");
		m_OutEachDestroyed = AddFlowOutput("每个对象销毁");
		m_Tag = AddValueInput<string>("Tag");
		AddValueOutput("Entity", () => m_DestroyedEntity);
		AddValueOutput("Index", () => m_DestroyedIndex);
		AddValueOutput("IndexList", () => m_IndexList);
	}

	private void OnFlowInput(Flow f)
	{
		CleanupCallbacks();
		m_RequestVersion++;
		m_IsListening = true;
		m_DestroyedEntity = null;
		m_DestroyedIndex = 0;
		m_IndexList.Clear();
		m_ObjMap.Clear();
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			m_Out.Call(f);
			return;
		}
		string value = m_Tag.value;
		if (string.IsNullOrEmpty(value))
		{
			m_Out.Call(f);
			return;
		}
		if (playableUnit.useNewPlayableFramework)
		{
			List<PlayableObjectBase> resultList = new List<PlayableObjectBase>();
			if (!playableUnit.TryGetPlayableObjects(value, ref resultList))
			{
				m_Out.Call(f);
				return;
			}
			foreach (PlayableObjectBase item in resultList)
			{
				RegisterNewPlayableObject(item);
			}
		}
		else
		{
			foreach (PlayableObject item2 in playableUnit.FindPlayableObjects(value))
			{
				RegisterOldPlayableObject(item2);
			}
		}
		m_Out.Call(f);
	}

	private void RegisterNewPlayableObject(PlayableObjectBase obj)
	{
		if (obj == null || m_ObjMap.ContainsKey(obj.id))
		{
			return;
		}
		m_IndexList.Add(obj.id);
		m_ObjMap.set_Item(obj.id, obj);
		int localVersion = m_RequestVersion;
		Action<AzurUnitInstanceComponentBase> action = (AzurUnitInstanceComponentBase comp) =>
		{
			if (m_IsListening && localVersion == m_RequestVersion)
			{
				OnInstanceDestroyed(comp);
			}
		};
		m_CbMap.set_Item(obj.id, action);
		obj.RegisterInstanceDestroyCallback(action);
	}

	private void RegisterOldPlayableObject(PlayableObject obj)
	{
		if (obj == null || m_OldObjMap.ContainsKey(obj.id))
		{
			return;
		}
		m_IndexList.Add(obj.id);
		m_OldObjMap.set_Item(obj.id, obj);
		int localVersion = m_RequestVersion;
		Action<PlayableObject, int> value = (PlayableObject playableObj, int _) =>
		{
			if (m_IsListening && localVersion == m_RequestVersion)
			{
				OnOldEntityDestroyed(playableObj);
			}
		};
		m_OldCbMap.set_Item(obj.id, value);
		obj.OnEntityDestroy -= value;
		obj.OnEntityDestroy += value;
	}

	private void OnStopListenInput(Flow f)
	{
		m_IsListening = false;
		CleanupCallbacks();
		m_Out.Call(f);
	}

	protected override void OnStop()
	{
		m_IsListening = false;
		CleanupCallbacks();
	}

	private void OnInstanceDestroyed(AzurUnitInstanceComponentBase instanceComponentBase)
	{
		if (instanceComponentBase?.belongObject != null)
		{
			m_DestroyedIndex = instanceComponentBase.belongObject.id;
			if (instanceComponentBase is WorldUnitInstanceComponent worldUnitInstanceComponent)
			{
				m_DestroyedEntity = worldUnitInstanceComponent.entityHandle;
			}
			else if (instanceComponentBase is EnemyGroupInstanceComponent enemyGroupInstanceComponent)
			{
				m_DestroyedEntity = enemyGroupInstanceComponent.enemyGroup?.GetEnemyUnitByEnemyIndex(0)?.Entity;
			}
			else
			{
				m_DestroyedEntity = null;
			}
			m_OutEachDestroyed.Call(default);
		}
	}

	private void OnOldEntityDestroyed(PlayableObject playableObj)
	{
		if (playableObj != null)
		{
			m_DestroyedIndex = playableObj.id;
			if (playableObj.IsEnemyGroup())
			{
				m_DestroyedEntity = playableObj.enemyGroup?.GetEnemyUnitByEnemyIndex(0)?.Entity;
			}
			else
			{
				m_DestroyedEntity = playableObj.entityHandle;
			}
			m_OutEachDestroyed.Call(default);
		}
	}

	private void CleanupCallbacks()
	{
		foreach (KeyValuePair<int, Action<AzurUnitInstanceComponentBase>> item in m_CbMap)
		{
			if (m_ObjMap.TryGetValue(item.Key, out var value))
			{
				value?.UnregisterInstanceDestroyCallback(item.Value);
			}
		}
		m_CbMap.Clear();
		foreach (KeyValuePair<int, Action<PlayableObject, int>> item2 in m_OldCbMap)
		{
			if (m_OldObjMap.TryGetValue(item2.Key, out var value2) && value2 != null)
			{
				value2.OnEntityDestroy -= item2.Value;
			}
		}
		m_OldCbMap.Clear();
		m_OldObjMap.Clear();
	}
}
