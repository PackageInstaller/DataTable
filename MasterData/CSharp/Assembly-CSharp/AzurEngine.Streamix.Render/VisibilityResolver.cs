using System.Collections.Generic;
using AzurEngine.Streamix.Archetype;
using AzurEngine.Streamix.Core;

namespace AzurEngine.Streamix.Render;

public class VisibilityResolver
{
	public struct VisResolverDebugStats
	{
		public int TotalCommands;

		public int AddToPassCount;

		public int RemoveFromPassCount;

		public int ReassignLodCount;

		public int PendingTotal;
	}

	private static readonly IStreamixLogger sLog = StreamixLogger.Register("VisibilityResolver");

	private readonly ArchetypeRegistry m_Registry;

	private readonly InstanceManager m_InstanceManager;

	private readonly List<VisibilityCommand> m_Commands = new List<VisibilityCommand>(256);

	private readonly Dictionary<EShaderPassType, HashSet<int>> m_PendingCommands = new Dictionary<EShaderPassType, HashSet<int>>();

	private readonly HashSet<int> m_FramePendingInstances = new HashSet<int>();

	private readonly HashSet<int> m_FrameRetrySet = new HashSet<int>();

	private readonly HashSet<int> m_FrameToRemoveSet = new HashSet<int>();

	private VisResolverDebugStats m_LastStats;

	public VisResolverDebugStats LastDebugStats => m_LastStats;

	public VisibilityResolver(ArchetypeRegistry registry, InstanceManager instanceManager)
	{
		m_Registry = registry;
		m_InstanceManager = instanceManager;
	}

	public List<VisibilityCommand> GetCommands()
	{
		return m_Commands;
	}

	public void EmitAddToPass(int instanceIndex, EShaderPassType pass)
	{
		if (!m_InstanceManager.TryGetInstanceDataByIndex(instanceIndex, out var instanceData))
		{
			sLog.Error("Instance {0} not found", instanceIndex);
			return;
		}
		instanceData.SetVisible(pass, visible: true);
		if (!instanceData.ShouldDraw)
		{
			return;
		}
		if (!m_Registry.TryGetArchetype(instanceData.ArchetypeId, out var archetype))
		{
			sLog.Error("Archetype {0} not found for instance {1}", instanceData.ArchetypeId, instanceIndex);
		}
		else
		{
			if (!(archetype is ArchetypePrefabData archetypePrefabData))
			{
				return;
			}
			if (!m_PendingCommands.TryGetValue(pass, out var value))
			{
				value = new HashSet<int>();
				m_PendingCommands.set_Item(pass, value);
			}
			LodLoadState lodLoadState = archetypePrefabData.GetLodLoadState(instanceData.CurrentLod);
			switch (lodLoadState)
			{
			case LodLoadState.Loaded:
				m_Commands.Add(new VisibilityCommand(instanceIndex, VisCommandType.AddToPass, pass, instanceData.CurrentLod));
				value.Remove(instanceIndex);
				return;
			case LodLoadState.Broken:
				sLog.Warn("Instance {0} LOD {1} broken, skip AddToPass", instanceIndex, instanceData.CurrentLod);
				value.Remove(instanceIndex);
				return;
			}
			if (archetypePrefabData.AsyncLoad && (lodLoadState == LodLoadState.Unload || lodLoadState == LodLoadState.Loading))
			{
				sLog.Warn("Instance {0} LOD {1} not loaded, pending AddToPass", instanceIndex, instanceData.CurrentLod);
				value.Add(instanceIndex);
				m_FramePendingInstances.Add(instanceIndex);
			}
			else
			{
				sLog.Error("Instance {0} LOD {1} not loaded, skip AddToPass", instanceIndex, instanceData.CurrentLod);
			}
		}
	}

	public void EmitRemoveFromPass(int instanceIndex, EShaderPassType pass)
	{
		if (m_PendingCommands.TryGetValue(pass, out var value))
		{
			value.Remove(instanceIndex);
		}
		if (!m_InstanceManager.TryGetInstanceDataByIndex(instanceIndex, out var instanceData))
		{
			sLog.Error("Instance {0} not found", instanceIndex);
			return;
		}
		instanceData.SetVisible(pass, visible: false);
		if (instanceData.ShouldDraw)
		{
			m_Commands.Add(new VisibilityCommand(instanceIndex, VisCommandType.RemoveFromPass, pass, -1));
		}
	}

	public void EmitReassignLod(int instanceIndex, int newLod)
	{
		if (!m_InstanceManager.TryGetInstanceDataByIndex(instanceIndex, out var instanceData))
		{
			sLog.Error("Instance {0} not found", instanceIndex);
		}
		else
		{
			if (!instanceData.ShouldDraw)
			{
				return;
			}
			if (!m_Registry.TryGetArchetype(instanceData.ArchetypeId, out var archetype))
			{
				sLog.Error("Archetype {0} not found for instance {1}", instanceData.ArchetypeId, instanceIndex);
			}
			else
			{
				if (!(archetype is ArchetypePrefabData archetypePrefabData))
				{
					return;
				}
				switch (archetypePrefabData.GetLodLoadState(newLod))
				{
				case LodLoadState.Loaded:
					if (instanceData.HasDrawRenderInfos)
					{
						m_Commands.Add(new VisibilityCommand(instanceIndex, VisCommandType.ReassignLod, EShaderPassType.Default, newLod));
					}
					else
					{
						instanceData.SetCurrentLod(newLod);
					}
					break;
				case LodLoadState.Broken:
					sLog.Warn("Instance {0} LOD {1} broken, skip ReassignLod", instanceIndex, newLod);
					break;
				default:
					if (archetypePrefabData.AsyncLoad)
					{
						sLog.Warn("Instance {0} LOD {1} not loaded, skip ReassignLod", instanceIndex, newLod);
					}
					else
					{
						sLog.Error("Instance {0} LOD {1} not loaded, skip ReassignLod", instanceIndex, newLod);
					}
					break;
				}
			}
		}
	}

	public void Update()
	{
		foreach (KeyValuePair<EShaderPassType, HashSet<int>> pendingCommand in m_PendingCommands)
		{
			EShaderPassType key = pendingCommand.Key;
			m_FrameRetrySet.UnionWith(pendingCommand.Value);
			m_FrameRetrySet.ExceptWith(m_FramePendingInstances);
			foreach (int item in m_FrameRetrySet)
			{
				ArchetypeData archetype;
				if (!m_InstanceManager.TryGetInstanceDataByIndex(item, out var instanceData))
				{
					sLog.Error("Instance {0} not found", item);
					m_FrameToRemoveSet.Add(item);
				}
				else if (!instanceData.ShouldDraw)
				{
					sLog.Warn("Instance {0} should not draw, skip AddToPass", item);
					m_FrameToRemoveSet.Add(item);
				}
				else if (!m_Registry.TryGetArchetype(instanceData.ArchetypeId, out archetype))
				{
					sLog.Error("Archetype {0} not found for instance {1}", instanceData.ArchetypeId, item);
					m_FrameToRemoveSet.Add(item);
				}
				else if (archetype is ArchetypePrefabData archetypePrefabData)
				{
					switch (archetypePrefabData.GetLodLoadState(instanceData.CurrentLod))
					{
					case LodLoadState.Loaded:
						m_Commands.Add(new VisibilityCommand(item, VisCommandType.AddToPass, key, instanceData.CurrentLod));
						m_FrameToRemoveSet.Add(item);
						break;
					case LodLoadState.Broken:
						sLog.Warn("Pending instance {0} LOD {1} broken, removing from pending", item, instanceData.CurrentLod);
						m_FrameToRemoveSet.Add(item);
						break;
					}
				}
			}
			pendingCommand.Value.ExceptWith(m_FrameToRemoveSet);
			m_FrameRetrySet.Clear();
			m_FrameToRemoveSet.Clear();
		}
		m_FramePendingInstances.Clear();
		m_FrameRetrySet.Clear();
		m_FrameToRemoveSet.Clear();
	}

	public void Clear()
	{
		m_Commands.Clear();
	}

	public void Dispose()
	{
		m_Commands.Clear();
		m_PendingCommands.Clear();
		m_FramePendingInstances.Clear();
		m_FrameRetrySet.Clear();
		m_FrameToRemoveSet.Clear();
	}

	public void SnapshotDebugStats()
	{
		m_LastStats = default;
		m_LastStats.TotalCommands = m_Commands.Count;
		foreach (VisibilityCommand command in m_Commands)
		{
			switch (command.Type)
			{
			case VisCommandType.AddToPass:
				m_LastStats.AddToPassCount++;
				break;
			case VisCommandType.RemoveFromPass:
				m_LastStats.RemoveFromPassCount++;
				break;
			case VisCommandType.ReassignLod:
				m_LastStats.ReassignLodCount++;
				break;
			}
		}
		int num = 0;
		foreach (KeyValuePair<EShaderPassType, HashSet<int>> pendingCommand in m_PendingCommands)
		{
			num += pendingCommand.Value.Count;
		}
		m_LastStats.PendingTotal = num;
	}
}
