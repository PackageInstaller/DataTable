using System;
using System.Collections.Generic;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 等待玩法组对象创建完成【根据Tag】", 0)]
[Category("世界/玩法")]
[Description("仅检测指定Tag对象是否全部创建完成")]
public class CheckPlayableObjectsCreatedByTag : BasePlayableFlowNode
{
	private FlowOutput m_Out;

	private FlowOutput m_OutTimeout;

	private ValueInput<List<string>> m_Tags;

	private ValueInput<float> m_MaxWaitSeconds;

	private ValueInput<bool> m_PassIfEmpty;

	private readonly List<int> m_AllIds = new List<int>();

	private readonly HashSet<int> m_PendingIds = new HashSet<int>();

	private readonly Dictionary<int, Action<AzurUnitInstanceComponentBase>> m_CbMap = new Dictionary<int, Action<AzurUnitInstanceComponentBase>>();

	private readonly Dictionary<int, PlayableObjectBase> m_ObjMap = new Dictionary<int, PlayableObjectBase>();

	private Flow m_Flow;

	private bool m_Waiting;

	private float m_Elapsed;

	private int m_RequestVersion;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_Out = AddFlowOutput("Out");
		m_OutTimeout = AddFlowOutput("Timeout");
		m_Tags = AddValueInput<List<string>>("TagList");
		m_MaxWaitSeconds = AddValueInput<float>("最大等待秒数").SetDefaultAndSerializedValue(0f);
		m_PassIfEmpty = AddValueInput<bool>("无对象时是否直接通过").SetDefaultAndSerializedValue(v: true);
		AddValueOutput("IndexList", () => m_AllIds);
		AddValueOutput("PendingCount", () => m_PendingIds.Count);
	}

	private void OnFlowInput(Flow f)
	{
		CleanupCallbacks();
		m_Flow = f;
		m_Waiting = false;
		m_Elapsed = 0f;
		m_RequestVersion++;
		m_AllIds.Clear();
		m_PendingIds.Clear();
		m_ObjMap.Clear();
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			m_OutTimeout.Call(f);
			return;
		}
		List<string> value = m_Tags.value;
		if (value == null || value.Count == 0)
		{
			m_Out.Call(f);
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (string item in value)
		{
			if (string.IsNullOrEmpty(item))
			{
				continue;
			}
			List<PlayableObjectBase> resultList = new List<PlayableObjectBase>();
			if (!playableUnit.TryGetPlayableObjects(item, ref resultList))
			{
				continue;
			}
			foreach (PlayableObjectBase item2 in resultList)
			{
				if (item2 == null || !hashSet.Add(item2.id))
				{
					continue;
				}
				m_AllIds.Add(item2.id);
				m_ObjMap.set_Item(item2.id, item2);
				if (item2.TryGetWorldEntity(out var entityHandle) && entityHandle != null && entityHandle.IsValid())
				{
					continue;
				}
				m_PendingIds.Add(item2.id);
				int localVersion = m_RequestVersion;
				Action<AzurUnitInstanceComponentBase> cb = null;
				cb = (AzurUnitInstanceComponentBase comp) =>
				{
					if (m_Waiting && localVersion == m_RequestVersion && comp?.belongObject != null)
					{
						int id = comp.belongObject.id;
						if (m_PendingIds.Remove(id))
						{
							if (m_ObjMap.TryGetValue(id, out var value2))
							{
								value2.UnregisterInstanceCreateCallback(cb);
							}
							if (m_PendingIds.Count == 0)
							{
								FinishSuccess();
							}
						}
					}
				};
				m_CbMap.set_Item(item2.id, cb);
				item2.RegisterInstanceCreateCallback(cb, invokeCallbackIfCreated: true);
			}
		}
		if (m_AllIds.Count == 0)
		{
			if (m_PassIfEmpty.value)
			{
				m_Out.Call(f);
			}
			else
			{
				m_OutTimeout.Call(f);
			}
		}
		else if (m_PendingIds.Count == 0)
		{
			m_Out.Call(f);
		}
		else
		{
			m_Waiting = true;
			StartUpdateRunning();
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (!m_Waiting)
		{
			return;
		}
		float value = m_MaxWaitSeconds.value;
		if (!(value <= 0f))
		{
			m_Elapsed += deltaTime;
			if (m_Elapsed >= value)
			{
				m_Waiting = false;
				StopUpdateRunning();
				CleanupCallbacks();
				m_OutTimeout.Call(default);
			}
		}
	}

	protected override void OnStop()
	{
		m_Waiting = false;
		StopUpdateRunning();
		CleanupCallbacks();
	}

	private void FinishSuccess()
	{
		if (m_Waiting)
		{
			m_Waiting = false;
			StopUpdateRunning();
			CleanupCallbacks();
			m_Out.Call(default);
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
		m_PendingIds.Clear();
	}
}
