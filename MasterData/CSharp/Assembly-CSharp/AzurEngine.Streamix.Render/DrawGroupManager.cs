using System;
using System.Collections.Generic;
using AzurEngine.Streamix.Archetype;
using AzurEngine.Streamix.Core;
using AzurEngine.Streamix.Utils;
using TaggedAlloc;
using Unity.Collections;
using Unity.Jobs;
using Unity.Profiling;
using UnityEngine;

namespace AzurEngine.Streamix.Render;

public class DrawGroupManager
{
	private static readonly IStreamixLogger sLog = StreamixLogger.Register("DrawGroupManager");

	private static readonly ProfilerMarker s_MarkerProcess = new ProfilerMarker("Streamix::DGM.ProcessCmds");

	private static readonly ProfilerMarker s_MarkerReassign = new ProfilerMarker("Streamix::DGM.ReassignLod");

	private static readonly ProfilerMarker s_MarkerFlush = new ProfilerMarker("Streamix::DGM.FlushDirty");

	private static readonly ProfilerMarker s_MarkerFlushProps = new ProfilerMarker("Streamix::DGM.FlushProperties");

	private static readonly ProfilerMarker s_MarkerFlushTransform = new ProfilerMarker("Streamix::DGM.FlushTransform");

	private static readonly ProfilerMarker s_MarkerSyncDirty = new ProfilerMarker("Streamix::DGM.SyncDirtyFlags");

	private static readonly ProfilerMarker s_MarkerDraw = new ProfilerMarker("Streamix::DGM.SubmitDraw");

	private static readonly ProfilerMarker s_MarkerClean = new ProfilerMarker("Streamix::DGM.CleanEmpty");

	private readonly Dictionary<DrawGroupKey, List<DrawGroup>> m_GroupMap = new Dictionary<DrawGroupKey, List<DrawGroup>>();

	private const int kInitialGroupCapacity = 32;

	private readonly List<DrawGroup> m_ActiveGroups = new List<DrawGroup>(32);

	private DrawGroup[] m_Groups;

	private int m_Capacity = 32;

	private readonly IdAllocator m_groupIdAllocator = new IdAllocator(32);

	private readonly InstanceManager m_InstanceManager;

	private readonly TransformProcessor m_TransformProcessor;

	private readonly ArchetypeRegistry m_Registry;

	private NativeList<IntPtr> m_GroupMatricesPtrs;

	private NativeList<IntPtr> m_GroupSlotToInstancePtrs;

	private NativeList<int> m_GroupInstanceCounts;

	private NativeList<DirtyFlags> m_InstanceDirtyFlags;

	private bool m_IsDisposed;

	public DrawGroupManager(InstanceManager manager, TransformProcessor processor, ArchetypeRegistry registry)
	{
		m_InstanceManager = manager;
		m_TransformProcessor = processor;
		m_Registry = registry;
		PoolClassBase<DrawGroup>.Warmup(32);
		PoolClassBase<PropertyArray<float>>.Warmup(32);
		PoolClassBase<PropertyArray<Vector4>>.Warmup(32);
		m_Groups = new DrawGroup[32];
		m_GroupMatricesPtrs = NativeTools.CreateList<IntPtr>(32, NativeTagId.StreamixRender);
		m_GroupSlotToInstancePtrs = NativeTools.CreateList<IntPtr>(32, NativeTagId.StreamixRender);
		m_GroupInstanceCounts = NativeTools.CreateList<int>(32, NativeTagId.StreamixRender);
		m_InstanceDirtyFlags = NativeTools.CreateList<DirtyFlags>(manager.InstanceCapacity, NativeTagId.StreamixRender);
	}

	private DrawGroup GetGroupById(int id)
	{
		if ((uint)id >= (uint)m_Capacity)
		{
			return null;
		}
		return m_Groups[id];
	}

	private void EnsureGroupCapacity(int id)
	{
		if (id >= m_Capacity)
		{
			int num;
			for (num = m_Capacity; num <= id; num *= 2)
			{
			}
			DrawGroup[] array = new DrawGroup[num];
			Array.Copy(m_Groups, array, m_Capacity);
			m_Groups = array;
			m_GroupMatricesPtrs.Resize(num, NativeArrayOptions.ClearMemory);
			m_GroupSlotToInstancePtrs.Resize(num, NativeArrayOptions.ClearMemory);
			m_GroupInstanceCounts.Resize(num, NativeArrayOptions.ClearMemory);
			m_Capacity = num;
		}
	}

	public void ProcessCommands(List<VisibilityCommand> commands)
	{
		using (s_MarkerProcess.Auto())
		{
			foreach (VisibilityCommand command in commands)
			{
				int instanceIndex = command.InstanceIndex;
				if (m_InstanceManager.IsSlotAlive(instanceIndex))
				{
					switch (command.Type)
					{
					case VisCommandType.AddToPass:
						AddInstanceToPass(instanceIndex, command.PassType);
						break;
					case VisCommandType.RemoveFromPass:
						RemoveInstanceFromPass(instanceIndex, command.PassType);
						break;
					case VisCommandType.ReassignLod:
						ReassignLod(instanceIndex, command.LodLevel);
						break;
					}
				}
			}
		}
	}

	private DrawGroup FindOrCreateGroup(in DrawGroupKey key, ArchetypePrefabData archetype, Dictionary<string, bool> keywords)
	{
		if (m_GroupMap.TryGetValue(key, out var value))
		{
			for (int num = value.Count - 1; num >= 0; num--)
			{
				DrawGroup drawGroup = value.get_Item(num);
				if (drawGroup != null && drawGroup.InstanceCount < 511)
				{
					if (drawGroup.Archetype == archetype)
					{
						return drawGroup;
					}
					sLog.Warn("FindOrCreateGroup: stale DrawGroup {0} for archetypeId {1}, destroy and recreate", drawGroup.GroupId, key.ArchetypeId);
					DestroyGroup(drawGroup);
				}
			}
			if (value.Count == 0)
			{
				m_GroupMap.set_Item(key, value);
			}
		}
		else
		{
			value = new List<DrawGroup>();
			m_GroupMap.set_Item(key, value);
		}
		int lodLevel = key.LodLevel;
		int rendererIndex = key.RendererIndex;
		LodRendererInfo rendererInfo = archetype.LodRenderers[lodLevel][rendererIndex];
		MaterialCacheKey cacheKey = new MaterialCacheKey(lodLevel, rendererIndex, key.DefaultMask, key.KeywordMask, key.PassType, key.ShaderOverrideId);
		archetype.MaterialCache.GetOrCreate(in cacheKey, in rendererInfo, keywords, m_Registry.ShaderInfoCache, m_Registry.ShaderOverrideRegistry, archetype);
		DrawGroup drawGroup2 = PoolClassBase<DrawGroup>.Get();
		int groupId = m_groupIdAllocator.Allocate();
		drawGroup2.Init(groupId, in key, archetype);
		EnsureGroupCapacity(drawGroup2.GroupId);
		m_Groups[drawGroup2.GroupId] = drawGroup2;
		m_ActiveGroups.Add(drawGroup2);
		value.Add(drawGroup2);
		return drawGroup2;
	}

	private void AddInstanceToPass(int idx, EShaderPassType pass)
	{
		if (!m_InstanceManager.TryGetInstanceDataByIndex(idx, out var instanceData))
		{
			sLog.Error("AddInstanceToPass: InstanceData not found for index {0}", idx);
		}
		else
		{
			if (!instanceData.ShouldDraw)
			{
				return;
			}
			if (instanceData.HasPass(pass))
			{
				sLog.Warn("Instance {0} already in pass {1}", idx, pass);
				return;
			}
			if (!m_Registry.TryGetArchetype(instanceData.ArchetypeId, out var archetype))
			{
				sLog.Error("AddInstanceToPass: archetype {0} not found for instance {1}", instanceData.ArchetypeId, idx);
				return;
			}
			if (!(archetype is ArchetypePrefabData archetypePrefabData))
			{
				sLog.Error("AddInstanceToPass: archetype {0} is not a prefab for instance {1}", instanceData.ArchetypeId, idx);
				return;
			}
			int num = instanceData.CurrentLod;
			if (num < 0 || num >= archetypePrefabData.LodCount)
			{
				sLog.Error("AddInstanceToPass: LOD {0} out of range [0, {1}) for instance {2}, archetype '{3}'", num, archetypePrefabData.LodCount, idx, archetype.Name);
				return;
			}
			if (!archetypePrefabData.IsLodReady(num))
			{
				if (!archetypePrefabData.GetFallbackLod(num, out var fallback))
				{
					sLog.Error("AddInstanceToPass: No valid LOD for instance {0}, archetype '{1}', lod {2}, fallback {3}", idx, archetypePrefabData.Name, num, fallback);
					return;
				}
				num = fallback;
				instanceData.SetCurrentLod(fallback);
			}
			if (archetypePrefabData.HasLodRenderers(num))
			{
				Dictionary<string, bool> keywords = instanceData.Keywords;
				for (int i = 0; i < archetypePrefabData.LodRenderers[num].Length; i++)
				{
					int effectiveSetId = GetEffectiveSetId(archetypePrefabData, instanceData.ShaderOverride, num, i);
					KeywordMaskBuilder maskBuilder = GetMaskBuilder(archetypePrefabData, instanceData.ArchetypeId, num, i, effectiveSetId);
					if (maskBuilder == null)
					{
						sLog.Error("AddInstanceToPass: MaskBuilder null for archetype '{0}', lod={1}, renderer={2}", instanceData.ArchetypeId, num, i);
						continue;
					}
					long keywordMask = maskBuilder.BuildKeywordMask(keywords);
					DrawGroup drawGroup = FindOrCreateGroup(new DrawGroupKey(archetypePrefabData.ArchetypeId, num, i, maskBuilder.DefaultMask, keywordMask, pass, effectiveSetId), archetypePrefabData, keywords);
					if (drawGroup == null)
					{
						sLog.Error("AddInstanceToPass: FindOrCreateGroup failed for archetype '{0}', lod={1}, renderer={2}", instanceData.ArchetypeId, num, i);
						continue;
					}
					int slotInGroup = drawGroup.AddInstance(idx);
					instanceData.GetOrCreateDrawRenderInfos().Add(new DrawRenderInfo(drawGroup.GroupId, slotInGroup, i, pass));
				}
				m_InstanceManager.MarkDirty(idx, DirtyFlags.Transform | DirtyFlags.Properties);
			}
			else
			{
				sLog.Error("AddInstanceToPass: archetype {0} has no LodRenderers [{1}] for instance {2}", instanceData.ArchetypeId, num, idx);
			}
			instanceData.AddPass(pass);
		}
	}

	private void UpdateMovedInstance(DrawGroup group, int movedInstanceIdx, int newSlotInGroup)
	{
		if (!m_InstanceManager.TryGetInstanceDataByIndex(movedInstanceIdx, out var instanceData))
		{
			sLog.Error("UpdateMovedMembership: InstanceData not found for index {0}", movedInstanceIdx);
			return;
		}
		if (instanceData.HasDrawRenderInfos)
		{
			List<DrawRenderInfo> drawRenderInfosReadOnly = instanceData.DrawRenderInfosReadOnly;
			for (int num = drawRenderInfosReadOnly.Count - 1; num >= 0; num--)
			{
				DrawRenderInfo drawRenderInfo = drawRenderInfosReadOnly.get_Item(num);
				if (drawRenderInfo.DrawGroupId == group.GroupId)
				{
					drawRenderInfosReadOnly.set_Item(num, new DrawRenderInfo(drawRenderInfo.DrawGroupId, newSlotInGroup, drawRenderInfo.RendererIndex, drawRenderInfo.PassType));
					break;
				}
			}
		}
		if (instanceData.PropertiesReadOnly != null)
		{
			PushCachedProperties(group, newSlotInGroup, instanceData.PropertiesReadOnly);
		}
	}

	private void RemoveInstanceFromPass(int idx, EShaderPassType pass)
	{
		if (!m_InstanceManager.TryGetInstanceDataByIndex(idx, out var instanceData))
		{
			sLog.Error("RemoveInstanceFromPass: InstanceData not found for index {0}", idx);
		}
		else
		{
			if (!instanceData.ShouldDraw)
			{
				return;
			}
			if (instanceData.HasDrawRenderInfos)
			{
				List<DrawRenderInfo> drawRenderInfosReadOnly = instanceData.DrawRenderInfosReadOnly;
				for (int num = drawRenderInfosReadOnly.Count - 1; num >= 0; num--)
				{
					DrawRenderInfo drawRenderInfo = drawRenderInfosReadOnly.get_Item(num);
					if (drawRenderInfo.PassType == pass)
					{
						DrawGroup groupById = GetGroupById(drawRenderInfo.DrawGroupId);
						if (groupById == null)
						{
							sLog.Warn("RemoveInstanceFromPass: DrawGroup {0} not found for instance {1}, skip", drawRenderInfo.DrawGroupId, idx);
							drawRenderInfosReadOnly.RemoveAt(num);
						}
						else
						{
							groupById.RemoveInstance(drawRenderInfo.SlotInGroup, out var movedInstanceIndex);
							if (movedInstanceIndex >= 0)
							{
								UpdateMovedInstance(groupById, movedInstanceIndex, drawRenderInfo.SlotInGroup);
							}
							drawRenderInfosReadOnly.RemoveAt(num);
						}
					}
				}
			}
			instanceData.RemovePass(pass);
		}
	}

	private void PushCachedProperties(DrawGroup group, int slot, InstanceProperty cache)
	{
		using (s_MarkerFlushProps.Auto())
		{
			if (cache == null)
			{
				return;
			}
			Dictionary<int, float> floatPropertiesReadOnly = cache.FloatPropertiesReadOnly;
			if (floatPropertiesReadOnly != null)
			{
				foreach (KeyValuePair<int, float> item in floatPropertiesReadOnly)
				{
					group.SetFloat(slot, item.Key, item.Value);
				}
			}
			Dictionary<int, Vector4> vectorPropertiesReadOnly = cache.VectorPropertiesReadOnly;
			if (vectorPropertiesReadOnly == null)
			{
				return;
			}
			foreach (KeyValuePair<int, Vector4> item2 in vectorPropertiesReadOnly)
			{
				group.SetVector(slot, item2.Key, item2.Value);
			}
		}
	}

	private void ReassignLod(int idx, int newLod)
	{
		if (!m_InstanceManager.TryGetInstanceDataByIndex(idx, out var instanceData))
		{
			sLog.Error("ReassignLod: InstanceData not found for index {0}", idx);
		}
		else
		{
			if (!instanceData.ShouldDraw)
			{
				return;
			}
			if (!m_Registry.TryGetArchetype(instanceData.ArchetypeId, out var archetype))
			{
				sLog.Error("ReassignLod: archetype {0} not found for instance {1}", instanceData.ArchetypeId, idx);
				return;
			}
			if (!(archetype is ArchetypePrefabData archetypePrefabData))
			{
				sLog.Error("ReassignLod: archetype {0} is not a prefab for instance {1}", instanceData.ArchetypeId, idx);
				return;
			}
			if (newLod < 0 || newLod >= archetypePrefabData.LodCount)
			{
				sLog.Error("ReassignLod: newLod {0} out of range [0, {1}) for instance {2}, archetype '{3}'", newLod, archetypePrefabData.LodCount, idx, archetypePrefabData.Name);
				return;
			}
			if (newLod == instanceData.CurrentLod)
			{
				sLog.Warn("ReassignLod: Instance {0} already at LOD {1}, skip", idx, newLod);
				return;
			}
			if (!archetypePrefabData.IsLodReady(newLod))
			{
				sLog.Warn("ReassignLod: LOD {0} not ready for instance {1}, skip", newLod, idx);
				return;
			}
			List<DrawRenderInfo> drawRenderInfosReadOnly = instanceData.DrawRenderInfosReadOnly;
			if (drawRenderInfosReadOnly != null && drawRenderInfosReadOnly.Count > 0)
			{
				for (int num = drawRenderInfosReadOnly.Count - 1; num >= 0; num--)
				{
					DrawRenderInfo drawRenderInfo = drawRenderInfosReadOnly.get_Item(num);
					DrawGroup groupById = GetGroupById(drawRenderInfo.DrawGroupId);
					if (groupById == null)
					{
						sLog.Warn("ReassignLod: DrawGroup {0} not found, skip", drawRenderInfo.DrawGroupId);
					}
					else
					{
						groupById.RemoveInstance(drawRenderInfo.SlotInGroup, out var movedInstanceIndex);
						if (movedInstanceIndex >= 0)
						{
							UpdateMovedInstance(groupById, movedInstanceIndex, drawRenderInfo.SlotInGroup);
						}
					}
				}
				drawRenderInfosReadOnly.Clear();
			}
			instanceData.SetCurrentLod(newLod);
			byte passMask = instanceData.PassMask;
			instanceData.ClearPassMask();
			if ((passMask & instanceData.PassToBit(EShaderPassType.Default)) != 0)
			{
				AddInstanceToPass(idx, EShaderPassType.Default);
			}
			if ((passMask & instanceData.PassToBit(EShaderPassType.GBuffer)) != 0)
			{
				AddInstanceToPass(idx, EShaderPassType.GBuffer);
			}
			if ((passMask & instanceData.PassToBit(EShaderPassType.ShadowCaster)) != 0)
			{
				AddInstanceToPass(idx, EShaderPassType.ShadowCaster);
			}
		}
	}

	private void HandleShaderReassignment(InstanceData instData)
	{
		using (s_MarkerReassign.Auto())
		{
			if (instData != null && instData.HasDrawRenderInfos)
			{
				ReassignInstanceDrawGroups(instData, compareKeywordMask: false);
			}
		}
	}

	private void HandleKeywordReassignment(InstanceData instData)
	{
		using (s_MarkerReassign.Auto())
		{
			if (instData != null && instData.HasDrawRenderInfos)
			{
				ReassignInstanceDrawGroups(instData, compareKeywordMask: true);
			}
		}
	}

	private void ReassignInstanceDrawGroups(InstanceData instData, bool compareKeywordMask)
	{
		List<DrawRenderInfo> drawRenderInfosReadOnly = instData.DrawRenderInfosReadOnly;
		Dictionary<string, bool> keywords = instData.Keywords;
		int archetypeId = instData.ArchetypeId;
		int currentLod = instData.CurrentLod;
		if (!m_Registry.TryGetArchetype(archetypeId, out var archetype))
		{
			sLog.Error("ReassignInstanceDrawGroups: archetype {0} not found for instance {1}", instData.ArchetypeId, instData.Index);
			return;
		}
		if (!(archetype is ArchetypePrefabData archetypePrefabData))
		{
			sLog.Error("ReassignInstanceDrawGroups: archetype {0} is not a prefab for instance {1}", instData.ArchetypeId, instData.Index);
			return;
		}
		if (!archetypePrefabData.HasLodRenderers(currentLod))
		{
			sLog.Warn("ReassignInstanceDrawGroups: archetype {0} has no renderers for lod {1}, skip", archetypePrefabData.Name, currentLod);
			return;
		}
		for (int num = drawRenderInfosReadOnly.Count - 1; num >= 0; num--)
		{
			DrawRenderInfo drawRenderInfo = drawRenderInfosReadOnly.get_Item(num);
			DrawGroup groupById = GetGroupById(drawRenderInfo.DrawGroupId);
			if (groupById == null)
			{
				sLog.Warn("ReassignInstanceDrawGroups: old DrawGroup {0} not found for instance {1}, skip", drawRenderInfo.DrawGroupId, instData.Index);
			}
			else
			{
				int effectiveSetId = GetEffectiveSetId(archetypePrefabData, instData.ShaderOverride, currentLod, drawRenderInfo.RendererIndex);
				KeywordMaskBuilder maskBuilder = GetMaskBuilder(archetypePrefabData, archetypeId, currentLod, drawRenderInfo.RendererIndex, effectiveSetId);
				if (maskBuilder == null)
				{
					sLog.Warn("ReassignInstanceDrawGroups: MaskBuilder null for archetype {0}, lod={1}, renderer={2}, skip", archetypeId, currentLod, drawRenderInfo.RendererIndex);
				}
				else
				{
					long num2 = maskBuilder.BuildKeywordMask(keywords);
					if (!compareKeywordMask || num2 != groupById.Key.KeywordMask || effectiveSetId != groupById.Key.ShaderOverrideId)
					{
						DrawGroupKey key = new DrawGroupKey(archetypeId, currentLod, drawRenderInfo.RendererIndex, maskBuilder.DefaultMask, num2, drawRenderInfo.PassType, effectiveSetId);
						if (compareKeywordMask || !key.Equals(groupById.Key))
						{
							DrawGroup drawGroup = FindOrCreateGroup(in key, archetypePrefabData, keywords);
							if (drawGroup == null)
							{
								sLog.Error("ReassignInstanceDrawGroups: newGroup == null for archetype {0}, lod={1}, renderer={2}, skip", archetypeId, currentLod, drawRenderInfo.RendererIndex);
							}
							else
							{
								groupById.RemoveInstance(drawRenderInfo.SlotInGroup, out var movedInstanceIndex);
								if (movedInstanceIndex >= 0)
								{
									UpdateMovedInstance(groupById, movedInstanceIndex, drawRenderInfo.SlotInGroup);
								}
								int num3 = drawGroup.AddInstance(instData.Index);
								m_TransformProcessor.GetMatrix(instData.Index, out var matrix);
								drawGroup.SetTransform(num3, in matrix);
								drawRenderInfosReadOnly.set_Item(num, new DrawRenderInfo(drawGroup.GroupId, num3, drawRenderInfo.RendererIndex, drawRenderInfo.PassType));
							}
						}
					}
				}
			}
		}
	}

	private int GetEffectiveSetId(ArchetypePrefabData prefab, in ShaderOverrideHandle setHandle, int lod, int rendererIndex)
	{
		ShaderOverrideRegistry shaderOverrideRegistry = m_Registry.ShaderOverrideRegistry;
		if (!setHandle.IsValid || !shaderOverrideRegistry.Validate(in setHandle))
		{
			return 0;
		}
		int num = setHandle.Index + 1;
		if (!shaderOverrideRegistry.RendererHasOverride(prefab, num, lod, rendererIndex))
		{
			return 0;
		}
		return num;
	}

	private KeywordMaskBuilder GetMaskBuilder(ArchetypePrefabData prefab, int archetypeId, int lod, int rendererIndex, int effectiveSetId)
	{
		if (effectiveSetId > 0)
		{
			return m_Registry.ShaderOverrideRegistry.GetMaskBuilder(archetypeId, effectiveSetId, lod, rendererIndex, prefab);
		}
		return prefab.GetMaskBuilder(lod, rendererIndex) ?? m_Registry.GetMaskBuilder(archetypeId, lod, rendererIndex);
	}

	private void SyncDirtyFlags()
	{
		using (s_MarkerSyncDirty.Auto())
		{
			DirtyFlags[] dirtyFlagsArr = m_InstanceManager.DirtyFlagsArr;
			if (dirtyFlagsArr.Length != m_InstanceDirtyFlags.Length)
			{
				m_InstanceDirtyFlags.Resize(dirtyFlagsArr.Length, NativeArrayOptions.ClearMemory);
			}
			NativeArray<DirtyFlags>.Copy(dirtyFlagsArr, 0, m_InstanceDirtyFlags.AsArray(), 0, m_InstanceManager.AllocatedSlots);
		}
	}

	private void FlushDirtyTransform()
	{
		using (s_MarkerFlushTransform.Auto())
		{
			if (m_InstanceManager.DirtyTransformCount <= 0)
			{
				return;
			}
			int count = m_ActiveGroups.Count;
			for (int i = 0; i < count; i++)
			{
				DrawGroup drawGroup = m_ActiveGroups.get_Item(i);
				if (drawGroup != null)
				{
					m_GroupMatricesPtrs.set_Item(i, drawGroup.MatricesPtr);
					m_GroupSlotToInstancePtrs.set_Item(i, drawGroup.SlotToInstancePtr);
					m_GroupInstanceCounts.set_Item(i, drawGroup.InstanceCount);
				}
			}
			SyncDirtyFlags();
			IJobParallelForExtensions.Schedule(new DrawGroupTransformFlushJob
			{
				groupMatricesPtrs = m_GroupMatricesPtrs.AsArray(),
				groupSlotToInstancePtrs = m_GroupSlotToInstancePtrs.AsArray(),
				groupInstanceCounts = m_GroupInstanceCounts.AsArray(),
				instanceDirtyFlags = m_InstanceDirtyFlags.AsArray(),
				sourceMatrixArr = m_TransformProcessor.MatrixArr,
				transformDirtyBit = DirtyFlags.Transform,
				activeGroupCount = count
			}, count, 1).Complete();
		}
	}

	public void FlushDirtyInstances()
	{
		using (s_MarkerFlush.Auto())
		{
			for (int num = m_InstanceManager.DirtyInstances.Count - 1; num >= 0; num--)
			{
				int idx = m_InstanceManager.DirtyInstances.get_Item(num);
				if (m_InstanceManager.TryGetInstanceDataByIndex(idx, out var instanceData))
				{
					DirtyFlags dirtyFlags = m_InstanceManager.GetDirtyFlags(idx);
					bool flag = (dirtyFlags & DirtyFlags.Shader) != 0;
					bool flag2 = (dirtyFlags & DirtyFlags.Keywords) != 0;
					bool num2 = ((dirtyFlags & DirtyFlags.Properties) != 0) | flag2 | flag;
					if (flag)
					{
						HandleShaderReassignment(instanceData);
					}
					else if (flag2)
					{
						HandleKeywordReassignment(instanceData);
					}
					if (num2)
					{
						List<DrawRenderInfo> drawRenderInfosReadOnly = instanceData.DrawRenderInfosReadOnly;
						if (drawRenderInfosReadOnly != null && drawRenderInfosReadOnly.Count != 0)
						{
							InstanceProperty propertiesReadOnly = instanceData.PropertiesReadOnly;
							if (propertiesReadOnly != null)
							{
								for (int num3 = drawRenderInfosReadOnly.Count - 1; num3 >= 0; num3--)
								{
									DrawRenderInfo drawRenderInfo = drawRenderInfosReadOnly.get_Item(num3);
									DrawGroup groupById = GetGroupById(drawRenderInfo.DrawGroupId);
									if (groupById != null)
									{
										PushCachedProperties(groupById, drawRenderInfo.SlotInGroup, propertiesReadOnly);
									}
								}
							}
						}
					}
				}
			}
			FlushDirtyTransform();
		}
	}

	public void Draw(IDrawBackend backend)
	{
		using (s_MarkerDraw.Auto())
		{
			backend.BeginFrame();
			float unscaledTime = Time.unscaledTime;
			foreach (DrawGroup activeGroup in m_ActiveGroups)
			{
				activeGroup.Draw(backend);
				m_Registry.MarkLodInUse(activeGroup.Key.ArchetypeId, activeGroup.Key.LodLevel, unscaledTime);
			}
			backend.EndFrame();
		}
	}

	public void RemoveAllRenderInfos(InstanceData instData)
	{
		if (instData == null)
		{
			sLog.Error("RemoveAllMemberships: InstanceData == null");
		}
		else
		{
			if (!instData.HasDrawRenderInfos)
			{
				return;
			}
			List<DrawRenderInfo> drawRenderInfosReadOnly = instData.DrawRenderInfosReadOnly;
			for (int num = drawRenderInfosReadOnly.Count - 1; num >= 0; num--)
			{
				DrawRenderInfo drawRenderInfo = drawRenderInfosReadOnly.get_Item(num);
				DrawGroup groupById = GetGroupById(drawRenderInfo.DrawGroupId);
				if (groupById != null)
				{
					groupById.RemoveInstance(drawRenderInfo.SlotInGroup, out var movedInstanceIndex);
					if (movedInstanceIndex >= 0)
					{
						UpdateMovedInstance(groupById, movedInstanceIndex, drawRenderInfo.SlotInGroup);
					}
				}
			}
			drawRenderInfosReadOnly.Clear();
		}
	}

	private void DestroyGroup(DrawGroup group)
	{
		if (group == null)
		{
			return;
		}
		if (group.InstanceCount > 0)
		{
			sLog.Warn("DestroyGroup: group {0} still has {1} instances (archetypeId={2})", group.GroupId, group.InstanceCount, group.Key.ArchetypeId);
		}
		m_ActiveGroups.Remove(group);
		if ((uint)group.GroupId < (uint)m_Capacity)
		{
			m_Groups[group.GroupId] = null;
		}
		if (m_GroupMap.TryGetValue(group.Key, out var value))
		{
			value.Remove(group);
			if (value.Count == 0)
			{
				m_GroupMap.Remove(group.Key);
			}
		}
		m_groupIdAllocator.Release(group.GroupId);
		PoolClassBase<DrawGroup>.Release(group);
	}

	public void RemoveGroupsForArchetype(int archetypeId)
	{
		for (int num = m_ActiveGroups.Count - 1; num >= 0; num--)
		{
			DrawGroup drawGroup = m_ActiveGroups.get_Item(num);
			if (drawGroup == null)
			{
				m_ActiveGroups.RemoveAt(num);
			}
			else if (drawGroup.Key.ArchetypeId == archetypeId)
			{
				DestroyGroup(drawGroup);
			}
		}
	}

	public void CleanEmptyGroups()
	{
		using (s_MarkerClean.Auto())
		{
			for (int num = m_ActiveGroups.Count - 1; num >= 0; num--)
			{
				DrawGroup drawGroup = m_ActiveGroups.get_Item(num);
				if (drawGroup == null)
				{
					m_ActiveGroups.RemoveAt(num);
					sLog.Error("CleanEmptyGroups: null group {0} found in m_ActiveGroups", num);
				}
				else if (drawGroup.InstanceCount == 0)
				{
					if (drawGroup.MarkedForClean)
					{
						DestroyGroup(drawGroup);
					}
					else
					{
						drawGroup.MarkedForClean = true;
					}
				}
			}
		}
	}

	public void FlushIdAllocator()
	{
		m_groupIdAllocator.FlushPendingIds();
	}

	public void Clear()
	{
		sLog.Info("[DrawGroupManager] Clear ActiveGroups : {0}, Pool : {1}, Capacity : {2}", m_ActiveGroups.Count, PoolClassBase<DrawGroup>.Count, m_Capacity);
		if (m_Groups != null)
		{
			for (int i = 0; i < m_Groups.Length; i++)
			{
				if (m_Groups[i] != null)
				{
					PoolClassBase<DrawGroup>.Release(m_Groups[i]);
				}
				m_Groups[i] = null;
			}
		}
		m_GroupMap.Clear();
		m_ActiveGroups.Clear();
		m_groupIdAllocator.Reset();
	}

	public void Dispose()
	{
		if (!m_IsDisposed)
		{
			sLog.Info("[DrawGroupManager] Disposing...");
			for (int i = 0; i < m_Groups.Length; i++)
			{
				m_Groups[i]?.Dispose();
				m_Groups[i] = null;
			}
			PoolClassBase<DrawGroup>.Clear();
			m_groupIdAllocator.Reset();
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_GroupMatricesPtrs);
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_GroupSlotToInstancePtrs);
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_GroupInstanceCounts);
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_InstanceDirtyFlags);
			m_IsDisposed = true;
		}
	}

	public void CollectStats(out DrawGroupStats stats)
	{
		int count = m_ActiveGroups.Count;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int count2 = PoolClassBase<DrawGroup>.Count;
		foreach (DrawGroup activeGroup in m_ActiveGroups)
		{
			int instanceCount = activeGroup.InstanceCount;
			int submeshCount = activeGroup.SubmeshCount;
			num += instanceCount;
			num2 += submeshCount;
			switch (activeGroup.Key.PassType)
			{
			case EShaderPassType.GBuffer:
				num3++;
				num6 += instanceCount;
				break;
			case EShaderPassType.ShadowCaster:
				num4++;
				num7 += instanceCount;
				break;
			default:
				num5++;
				num8 += instanceCount;
				break;
			}
		}
		float num9 = 0f;
		for (int i = 0; i < m_Groups.Length; i++)
		{
			if (m_Groups[i] != null)
			{
				num9 += m_Groups[i].GetMemoryUsage();
			}
		}
		num9 += (float)(PoolClassBase<PropertyArray<float>>.Count * 511 * 4);
		num9 += (float)(PoolClassBase<PropertyArray<Vector4>>.Count * 511 * 4 * 4);
		stats = new DrawGroupStats
		{
			TotalGroups = count,
			TotalInstances = num,
			TotalDrawCalls = num2,
			GBufferGroups = num3,
			ShadowGroups = num4,
			DefaultGroups = num5,
			GBufferInstances = num6,
			ShadowInstances = num7,
			DefaultInstances = num8,
			MemoryUsageBytes = num9,
			DrawGroupPoolSize = count2,
			FloatArrayPoolSize = PoolClassBase<PropertyArray<float>>.Count,
			VectorArrayPoolSize = PoolClassBase<PropertyArray<Vector4>>.Count
		};
	}

	internal IdAllocatorStats GetGroupIdAllocatorStats()
	{
		return m_groupIdAllocator.GetStats();
	}
}
