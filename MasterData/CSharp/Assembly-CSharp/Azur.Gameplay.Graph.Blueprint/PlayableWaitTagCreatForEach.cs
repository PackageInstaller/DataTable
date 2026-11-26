using System;
using System.Collections.Generic;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 等待玩法组每个对象创建完成【根据Tag】", 0)]
[Category("世界/玩法")]
[Description("监听指定Tag下每个玩法对象创建完成，每创建成功一个对象输出一次")]
public class PlayableWaitTagCreatForEach : BasePlayableFlowNode
{
	private FlowOutput m_Out;

	private FlowOutput m_OutEachCreated;

	private ValueInput<string> m_Tag;

	private readonly Dictionary<int, Action<AzurUnitInstanceComponentBase>> m_CbMap = new Dictionary<int, Action<AzurUnitInstanceComponentBase>>();

	private readonly Dictionary<int, Action<PlayableObject>> m_OldCbMap = new Dictionary<int, Action<PlayableObject>>();

	private readonly Dictionary<int, PlayableObjectBase> m_ObjMap = new Dictionary<int, PlayableObjectBase>();

	private readonly Dictionary<int, PlayableObject> m_OldObjMap = new Dictionary<int, PlayableObject>();

	private readonly List<int> m_IndexList = new List<int>();

	private EntityHandle m_CreatedEntity;

	private int m_CreatedIndex;

	private int m_RequestVersion;

	private bool m_IsListening;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		AddFlowInput("停止监听", OnStopListenInput);
		m_Out = AddFlowOutput("Out");
		m_OutEachCreated = AddFlowOutput("每个对象创建成功");
		m_Tag = AddValueInput<string>("Tag");
		AddValueOutput("Entity", () => m_CreatedEntity);
		AddValueOutput("Index", () => m_CreatedIndex);
		AddValueOutput("IndexList", () => m_IndexList);
	}

	private void OnFlowInput(Flow f)
	{
		CleanupCallbacks();
		m_RequestVersion++;
		m_IsListening = true;
		m_CreatedEntity = null;
		m_CreatedIndex = 0;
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
				OnInstanceCreated(comp);
			}
		};
		m_CbMap.set_Item(obj.id, action);
		obj.RegisterInstanceCreateCallback(action, invokeCallbackIfCreated: true);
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
		Action<PlayableObject> value = (PlayableObject playableObj) =>
		{
			if (m_IsListening && localVersion == m_RequestVersion)
			{
				OnOldEntityCreated(playableObj);
			}
		};
		m_OldCbMap.set_Item(obj.id, value);
		obj.OnEntityCreated -= value;
		obj.OnEntityCreated += value;
		if (obj.entity != null || obj.entityHandle != null)
		{
			OnOldEntityCreated(obj);
		}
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

	private void OnInstanceCreated(AzurUnitInstanceComponentBase instanceComponentBase)
	{
		if (instanceComponentBase?.belongObject != null)
		{
			m_CreatedIndex = instanceComponentBase.belongObject.id;
			if (instanceComponentBase is WorldUnitInstanceComponent worldUnitInstanceComponent)
			{
				m_CreatedEntity = worldUnitInstanceComponent.entityHandle;
			}
			else if (instanceComponentBase is EnemyGroupInstanceComponent enemyGroupInstanceComponent)
			{
				m_CreatedEntity = enemyGroupInstanceComponent.enemyGroup?.GetEnemyUnitByEnemyIndex(0)?.Entity;
			}
			else
			{
				m_CreatedEntity = null;
			}
			m_OutEachCreated.Call(default);
		}
	}

	private void OnOldEntityCreated(PlayableObject playableObj)
	{
		if (playableObj != null)
		{
			m_CreatedIndex = playableObj.id;
			if (playableObj.IsEnemyGroup())
			{
				m_CreatedEntity = playableObj.enemyGroup?.GetEnemyUnitByEnemyIndex(0)?.Entity;
			}
			else
			{
				m_CreatedEntity = playableObj.entityHandle;
			}
			m_OutEachCreated.Call(default);
		}
	}

	private void CleanupCallbacks()
	{
		foreach (KeyValuePair<int, Action<AzurUnitInstanceComponentBase>> item in m_CbMap)
		{
			if (m_ObjMap.TryGetValue(item.Key, out var value))
			{
				value?.UnregisterInstanceCreateCallback(item.Value);
			}
		}
		m_CbMap.Clear();
		foreach (KeyValuePair<int, Action<PlayableObject>> item2 in m_OldCbMap)
		{
			if (m_OldObjMap.TryGetValue(item2.Key, out var value2) && value2 != null)
			{
				value2.OnEntityCreated -= item2.Value;
			}
		}
		m_OldCbMap.Clear();
		m_OldObjMap.Clear();
	}
}
