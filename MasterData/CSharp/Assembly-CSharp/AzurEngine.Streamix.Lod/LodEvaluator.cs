using System;
using System.Collections.Generic;
using AzurEngine.Streamix.Archetype;
using AzurEngine.Streamix.Core;
using Unity.Collections;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;

namespace AzurEngine.Streamix.Lod;

public class LodEvaluator
{
	public struct LodDebugStats
	{
		public int VisibleCount;

		public int TotalCount;

		public int TransitionCount;

		public int CheckProgress;

		public int MaxEntryId;

		public int Lod0;

		public int Lod1;

		public int Lod2;

		public int Lod3;

		public int Lod4;

		public int Lod5;
	}

	public static readonly ProfilerMarker UpdatePrepare = new ProfilerMarker("UpdatePrepare");

	public static readonly ProfilerMarker UpdateVisible = new ProfilerMarker("UpdateVisible");

	public static readonly ProfilerMarker UpdateInvisible = new ProfilerMarker("UpdateInvisible");

	private static readonly IStreamixLogger sLog = StreamixLogger.Register("LodEvaluator");

	private readonly ArchetypeRegistry m_Registry;

	private readonly InstanceManager m_Manager;

	private readonly List<LodTransition> m_Transitions = new List<LodTransition>(64);

	private readonly HashSet<int> m_TrackEntries = new HashSet<int>(64);

	private readonly List<int> m_TrackEntryList = new List<int>(64);

	private const int k_CheckLodPerFrame = 100;

	private int m_NextCheckVisibleEntry;

	private int m_NextCheckInvisibleEntry;

	private int m_MaxEntryId;

	private float m_CameraAngleTan;

	private Vector3 m_CameraPosition;

	private float m_LodBias;

	private static readonly Color[] kLodColors = new Color[6]
	{
		Color.green,
		Color.blue,
		Color.yellow,
		Color.red,
		Color.magenta,
		Color.black
	};

	private LodDebugStats m_LastStats;

	public bool DebugUiVisible;

	public bool DebugShowAllEntries;

	public bool DebugDrawEnabled;

	private bool m_HasDiagnosticSource;

	public LodDebugStats LastDebugStats => m_LastStats;

	public LodEvaluator(ArchetypeRegistry registry, InstanceManager manager)
	{
		m_Registry = registry;
		m_Manager = manager;
	}

	public void TrackEntry(int entryId)
	{
		if (entryId >= 0 && m_TrackEntries.Add(entryId))
		{
			m_TrackEntryList.Add(entryId);
		}
	}

	public void UntrackEntry(int entryId)
	{
		if (entryId >= 0 && m_TrackEntries.Remove(entryId))
		{
			m_TrackEntryList.Remove(entryId);
		}
	}

	public void Update(Camera camera, NativeArray<Bounds> entryBounds, int maxEntryId)
	{
		if (maxEntryId < 0)
		{
			m_Transitions.Clear();
			ClearDebugData();
		}
		else if (!(camera == null))
		{
			if (!entryBounds.IsCreated)
			{
				sLog.Error("Invalid native array");
				return;
			}
			if (entryBounds.Length <= maxEntryId)
			{
				sLog.Error("Invalid native array Length, maxEntryId {0}, entryBounds.Length {1}", maxEntryId, entryBounds.Length);
				return;
			}
			m_Transitions.Clear();
			m_MaxEntryId = maxEntryId;
			m_CameraAngleTan = Mathf.Tan(MathF.PI / 180f * camera.fieldOfView * 0.5f);
			m_CameraPosition = camera.transform.position;
			m_LodBias = QualitySettings.lodBias;
			m_HasDiagnosticSource = true;
			CheckVisibleEntry(in entryBounds);
			CheckInvisibleEntry(in entryBounds);
			CollectLodPhaseDebug(in entryBounds);
		}
	}

	private void CheckVisibleEntry(in NativeArray<Bounds> entryBounds)
	{
		int count = m_TrackEntryList.Count;
		int num = Mathf.Min(100, count);
		int num2 = m_NextCheckVisibleEntry;
		for (int i = m_NextCheckVisibleEntry; i < count; i++)
		{
			int num3 = m_TrackEntryList.get_Item(i);
			num2 = i;
			int instanceByEntry = m_Manager.GetInstanceByEntry(num3);
			if (m_Manager.TryGetInstanceDataByIndex(instanceByEntry, out var instanceData) && instanceData.ShouldDraw && instanceData.IsVisibleInViewport)
			{
				CheckInstanceLod(instanceData, entryBounds.get_Item(num3));
				num--;
				if (num <= 0)
				{
					break;
				}
			}
		}
		m_NextCheckVisibleEntry = ((count > 0) ? ((num2 + 1) % count) : 0);
	}

	private void CheckInvisibleEntry(in NativeArray<Bounds> entryBounds)
	{
		int count = m_TrackEntryList.Count;
		int num = Mathf.Min(50, count);
		int num2 = m_NextCheckInvisibleEntry;
		for (int i = m_NextCheckInvisibleEntry; i < count; i++)
		{
			int num3 = m_TrackEntryList.get_Item(i);
			num2 = i;
			int instanceByEntry = m_Manager.GetInstanceByEntry(num3);
			if (m_Manager.TryGetInstanceDataByIndex(instanceByEntry, out var instanceData) && instanceData.ShouldDraw && !instanceData.IsVisibleInViewport)
			{
				CheckInstanceLod(instanceData, entryBounds.get_Item(num3));
				num--;
				if (num <= 0)
				{
					break;
				}
			}
		}
		m_NextCheckInvisibleEntry = ((count > 0) ? ((num2 + 1) % count) : 0);
	}

	private void CheckInstanceLod(InstanceData instanceData, in Bounds bounds)
	{
		if (instanceData != null)
		{
			if (!m_Registry.TryGetArchetype(instanceData.ArchetypeId, out var archetype))
			{
				sLog.Error("Instance {0} Archetype {1} not found", instanceData.Index, instanceData.ArchetypeId);
			}
			else
			{
				if (!(archetype is ArchetypePrefabData archetypePrefabData))
				{
					return;
				}
				if (archetypePrefabData.LodCount > 1)
				{
					float num = bounds.size.y * 0.5f / m_CameraAngleTan;
					float num2 = math.distance(m_CameraPosition, bounds.center);
					int num3 = archetypePrefabData.LodCount - 1;
					for (int i = 0; i < archetypePrefabData.LodCount; i++)
					{
						float num4 = 1f;
						if (i < 3)
						{
							num4 = archetypePrefabData.LodSrths.c0.get_Item(i);
						}
						else if (i < 6)
						{
							num4 = archetypePrefabData.LodSrths.c1.get_Item(i - 3);
						}
						if (num2 * num4 < num * m_LodBias)
						{
							num3 = i;
							break;
						}
					}
					if (archetypePrefabData.AsyncLoad)
					{
						if (archetypePrefabData.IsLodBroken(instanceData.CurrentLod))
						{
							int available;
							if (archetypePrefabData.GetFallbackLod(instanceData.CurrentLod, out var fallback))
							{
								num3 = fallback;
							}
							else if (archetypePrefabData.GetAvailableLod(instanceData.CurrentLod, out available))
							{
								num3 = available;
							}
							else
							{
								sLog.Error("CheckEntryLod Found Instance {0} Archetype {1} Lod {2} broken and can't get fallback or available", instanceData.Index, instanceData.ArchetypeId, instanceData.CurrentLod);
							}
						}
						if (archetypePrefabData.IsLodBroken(num3))
						{
							num3 = ((!archetypePrefabData.GetAvailableLod(num3, out var available2)) ? instanceData.CurrentLod : available2);
						}
						switch (archetypePrefabData.GetLodLoadState(num3))
						{
						case LodLoadState.Unload:
							m_Registry.RequestLodData(archetype, num3);
							break;
						case LodLoadState.Broken:
							sLog.Error("CheckEntryLod: all LODs broken for instance {0}, archetype '{1}', skip transition", instanceData.Index, archetype.Name);
							break;
						}
					}
					instanceData.SetRequiredLod(num3);
					if (instanceData.RequiredLod != instanceData.CurrentLod && archetypePrefabData.IsLodReady(instanceData.RequiredLod))
					{
						m_Transitions.Add(new LodTransition
						{
							InstanceIndex = instanceData.Index,
							FromLod = instanceData.CurrentLod,
							ToLod = instanceData.RequiredLod
						});
						m_Manager.TryGetGeneration(instanceData.Index, out var generation);
						StreamixTracer.Record(StreamixEventType.LodTransition, instanceData.Index, instanceData.ArchetypeId, instanceData.CurrentLod, instanceData.RequiredLod, generation);
					}
				}
				else if (archetypePrefabData.AsyncLoad && archetypePrefabData.IsLodBroken(0))
				{
					sLog.Error("CheckEntryLod: single LOD broken for instance {0}, archetype '{1}', disable draw", instanceData.Index, archetype.Name);
					instanceData.SetShouldDraw(shouldDraw: false);
				}
			}
		}
		else
		{
			sLog.Error("Instance == null");
		}
	}

	public List<LodTransition> GetTransitions()
	{
		return m_Transitions;
	}

	public void Clear()
	{
		m_NextCheckVisibleEntry = 0;
		m_NextCheckInvisibleEntry = 0;
		m_Transitions.Clear();
		m_TrackEntries.Clear();
		m_TrackEntryList.Clear();
		ClearDebugData();
	}

	public void Dispose()
	{
		m_Transitions.Clear();
		m_TrackEntries.Clear();
		m_TrackEntryList.Clear();
	}

	public static Color LodColor(int lod)
	{
		return kLodColors[Mathf.Clamp(lod, 0, kLodColors.Length - 1)];
	}

	private void CollectLodPhaseDebug(in NativeArray<Bounds> entryBounds)
	{
		if (DebugUiVisible || DebugDrawEnabled)
		{
			CollectDebugDraw(in entryBounds);
			CollectDebugStats();
		}
	}

	private void CollectDebugStats()
	{
		if (!DebugUiVisible)
		{
			return;
		}
		m_LastStats = default;
		m_LastStats.MaxEntryId = m_MaxEntryId;
		m_LastStats.TransitionCount = m_Transitions.Count;
		m_LastStats.CheckProgress = m_NextCheckVisibleEntry;
		for (int i = 0; i <= m_MaxEntryId; i++)
		{
			int instanceByEntry = m_Manager.GetInstanceByEntry(i);
			if (!m_Manager.TryGetInstanceDataByIndex(instanceByEntry, out var instanceData))
			{
				continue;
			}
			bool isVisibleInViewport = instanceData.IsVisibleInViewport;
			if (isVisibleInViewport)
			{
				m_LastStats.VisibleCount++;
			}
			if ((DebugShowAllEntries || isVisibleInViewport) && m_Manager.TryGetInstanceDataByIndex(instanceByEntry, out var instanceData2))
			{
				m_LastStats.TotalCount++;
				switch (Mathf.Clamp(instanceData2.CurrentLod, 0, 5))
				{
				case 0:
					m_LastStats.Lod0++;
					break;
				case 1:
					m_LastStats.Lod1++;
					break;
				case 2:
					m_LastStats.Lod2++;
					break;
				case 3:
					m_LastStats.Lod3++;
					break;
				case 4:
					m_LastStats.Lod4++;
					break;
				case 5:
					m_LastStats.Lod5++;
					break;
				}
			}
		}
	}

	public void DrawLodDebugBounds()
	{
	}

	public void ClearDebugData()
	{
		m_LastStats = default;
		m_LastStats.MaxEntryId = m_MaxEntryId;
		m_LastStats.TransitionCount = 0;
		m_LastStats.CheckProgress = m_NextCheckVisibleEntry;
	}

	private void CollectDebugDraw(in NativeArray<Bounds> entryBounds)
	{
	}

	public LodDiagnosticSource CaptureDiagnosticSource()
	{
		return new LodDiagnosticSource
		{
			LodBias = m_LodBias,
			CameraAngleTan = m_CameraAngleTan,
			CameraPosition = m_CameraPosition,
			IsValid = m_HasDiagnosticSource
		};
	}
}
