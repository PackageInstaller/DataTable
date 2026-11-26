using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Azur;
using WorldPartition;

namespace Lens.Gameplay.Managers.WorldScene;

public class ReflectionCellModuleRuntime : ICellModuleRuntime, IDisposable
{
	private ReflectionWPBakeData bakeData;

	private ReflectionConfigData configData;

	private Transform reflectionRoot;

	private bool isMobile;

	private CellManager cellManager;

	private Dictionary<int, CellStatus> cellStates = new Dictionary<int, CellStatus>();

	private Dictionary<int, ReflectionWPBakeData.CellReflectionEntry> cellIndexToEntry = new Dictionary<int, ReflectionWPBakeData.CellReflectionEntry>();

	private Dictionary<int, ReflectionStreaming.ReflectionData> loadedProbes = new Dictionary<int, ReflectionStreaming.ReflectionData>();

	private Dictionary<int, int> probeRefCounts = new Dictionary<int, int>();

	private Dictionary<int, ReflectionProbeUpdateFeature.ReflectionParam> activeProbeParams = new Dictionary<int, ReflectionProbeUpdateFeature.ReflectionParam>();

	private Dictionary<int, HashSet<int>> cellActiveProbes = new Dictionary<int, HashSet<int>>();

	private static Stack<ReflectionProbe> cachedProbes = new Stack<ReflectionProbe>();

	private int globalProbeIndex = -1;

	private ReflectionStreaming.ReflectionData globalReflectionData;

	private ReflectionProbeUpdateFeature.ReflectionParam globalReflectionParam;

	private Transform globalReflectionTransform;

	public void OnRuntimeContextInit(RuntimeContext context)
	{
	}

	public void Initialize(ReflectionWPBakeData data, ReflectionConfigData config, Transform root, bool mobile, CellManager cManager)
	{
		bakeData = data;
		configData = config;
		reflectionRoot = root;
		isMobile = mobile;
		cellManager = cManager;
		globalProbeIndex = data.GlobalProbeIndex;
		if (bakeData.CellEntries != null)
		{
			ReflectionWPBakeData.CellReflectionEntry[] cellEntries = bakeData.CellEntries;
			for (int i = 0; i < cellEntries.Length; i++)
			{
				ReflectionWPBakeData.CellReflectionEntry value = cellEntries[i];
				cellIndexToEntry.set_Item(value.CellIndex, value);
			}
		}
		InitGlobalReflection();
	}

	private void InitGlobalReflection()
	{
		if (configData == null || globalProbeIndex < 0 || globalProbeIndex >= configData.probeBakingInfos.Count)
		{
			return;
		}
		globalReflectionData = new ReflectionStreaming.ReflectionData
		{
			id = (ushort)globalProbeIndex,
			probeBakingInfo = configData.probeBakingInfos.get_Item(globalProbeIndex)
		};
		ProbeBakingInfo probeBakingInfo = globalReflectionData.probeBakingInfo;
		if (isMobile || probeBakingInfo.useColorTex)
		{
			if (probeBakingInfo.extra.colorTex != null)
			{
				string cubemapPath = ReflectionConstants.GetCubemapPath(probeBakingInfo.extra.colorTex);
				if (AzurAssets.CheckLocationValid(cubemapPath))
				{
					globalReflectionData.colorHandle = AssetManager.Instance.LoadAssetSync<Cubemap>(cubemapPath, EAssetOperationModule.World);
					globalReflectionData.color = globalReflectionData.colorHandle.GetAsset<Cubemap>();
				}
			}
		}
		else if (probeBakingInfo.extra.albedoTex != null && probeBakingInfo.extra.normalTex != null && probeBakingInfo.extra.worldPositionTex != null)
		{
			string cubemapPath2 = ReflectionConstants.GetCubemapPath(probeBakingInfo.extra.albedoTex);
			string cubemapPath3 = ReflectionConstants.GetCubemapPath(probeBakingInfo.extra.normalTex);
			string cubemapPath4 = ReflectionConstants.GetCubemapPath(probeBakingInfo.extra.worldPositionTex);
			if (AzurAssets.CheckLocationValid(cubemapPath2) && AzurAssets.CheckLocationValid(cubemapPath3) && AzurAssets.CheckLocationValid(cubemapPath4))
			{
				globalReflectionData.albedoHandle = AssetManager.Instance.LoadAssetSync<Cubemap>(cubemapPath2, EAssetOperationModule.World);
				globalReflectionData.albedo = globalReflectionData.albedoHandle.GetAsset<Cubemap>();
				globalReflectionData.normalHandle = AssetManager.Instance.LoadAssetSync<Cubemap>(cubemapPath3, EAssetOperationModule.World);
				globalReflectionData.normal = globalReflectionData.normalHandle.GetAsset<Cubemap>();
				globalReflectionData.worldPositionHandle = AssetManager.Instance.LoadAssetSync<Cubemap>(cubemapPath4, EAssetOperationModule.World);
				globalReflectionData.worldposition = globalReflectionData.worldPositionHandle.GetAsset<Cubemap>();
			}
		}
		if (globalReflectionTransform == null)
		{
			globalReflectionTransform = new GameObject("WP_GlobalReflectionProbe").transform;
			globalReflectionTransform.SetParent(reflectionRoot);
			globalReflectionTransform.localPosition = Vector3.zero;
			globalReflectionTransform.localRotation = Quaternion.identity;
			globalReflectionTransform.localScale = Vector3.one;
		}
		ReflectionProbe reflectionProbe = globalReflectionTransform.gameObject.AddComponent<ReflectionProbe>();
		SetReflectionParams(reflectionProbe, probeBakingInfo);
		reflectionProbe.mode = ReflectionProbeMode.Custom;
		reflectionProbe.enabled = true;
		globalReflectionParam = new ReflectionProbeUpdateFeature.ReflectionParam
		{
			probe = reflectionProbe,
			isGlobal = true
		};
		if (isMobile || probeBakingInfo.useColorTex)
		{
			globalReflectionParam.texColor = globalReflectionData.color;
			globalReflectionParam.useColorTex = probeBakingInfo.useColorTex;
		}
		else
		{
			globalReflectionParam.texAlbedo = globalReflectionData.albedo;
			globalReflectionParam.texNormal = globalReflectionData.normal;
			globalReflectionParam.texWorldPosition = globalReflectionData.worldposition;
		}
		if (isMobile)
		{
			ReflectionProbeUpdateFeature.MobileReflectionProbe = globalReflectionParam.texColor;
		}
		else
		{
			ReflectionProbeUpdateFeature.RegisterReflection(globalProbeIndex, globalReflectionParam);
		}
	}

	public CellStatus GetCurrentState(int cellIndex)
	{
		if (cellStates.TryGetValue(cellIndex, out var value))
		{
			return value;
		}
		if (!cellIndexToEntry.ContainsKey(cellIndex))
		{
			return CellStatus.NoData;
		}
		return CellStatus.Unloaded;
	}

	public void SetCellState(int cellIndex, CellStatus targetState)
	{
		switch (targetState)
		{
		case CellStatus.Loaded:
		{
			if (cellStates.TryGetValue(cellIndex, out var value) && value == CellStatus.Activated)
			{
				DeactivateCell(cellIndex);
			}
			else
			{
				LoadCell(cellIndex);
			}
			break;
		}
		case CellStatus.Activated:
			ActivateCell(cellIndex);
			break;
		case CellStatus.Unloaded:
			UnloadCell(cellIndex);
			break;
		}
	}

	public CellModuleMemoryReport GetCellMemoryReport(int cellIndex)
	{
		int num = 0;
		if (cellIndexToEntry.TryGetValue(cellIndex, out var value) && value.ProbeIndices != null)
		{
			num = value.ProbeIndices.Length;
		}
		return new CellModuleMemoryReport
		{
			ModuleName = "Reflection",
			BakeDataBytes = num * 2,
			UnityObjectBytes = 0L,
			RuntimeOverheadBytes = num * 64
		};
	}

	private void LoadCell(int cellIndex)
	{
		if (cellStates.ContainsKey(cellIndex) || !cellIndexToEntry.TryGetValue(cellIndex, out var value))
		{
			return;
		}
		if (value.ProbeIndices == null || value.ProbeIndices.Length == 0)
		{
			cellStates.set_Item(cellIndex, CellStatus.Loaded);
			return;
		}
		ushort[] probeIndices = value.ProbeIndices;
		foreach (ushort num in probeIndices)
		{
			if (num != globalProbeIndex)
			{
				IncrementProbeRefCount(num);
				if (!loadedProbes.ContainsKey(num))
				{
					LoadProbeData(num);
				}
			}
		}
		cellStates.set_Item(cellIndex, CellStatus.Loaded);
	}

	private void ActivateCell(int cellIndex)
	{
		if (!cellStates.TryGetValue(cellIndex, out var value))
		{
			LoadCell(cellIndex);
			if (!cellStates.TryGetValue(cellIndex, out value))
			{
				return;
			}
		}
		if (value < CellStatus.Loaded)
		{
			return;
		}
		if (!cellIndexToEntry.TryGetValue(cellIndex, out var value2) || value2.ProbeIndices == null)
		{
			cellStates.set_Item(cellIndex, CellStatus.Activated);
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		ushort[] probeIndices = value2.ProbeIndices;
		foreach (ushort num in probeIndices)
		{
			if (num != globalProbeIndex)
			{
				ReflectionStreaming.ReflectionData value3;
				if (activeProbeParams.ContainsKey(num))
				{
					hashSet.Add(num);
				}
				else if (loadedProbes.TryGetValue(num, out value3) && ((!isMobile && !value3.probeBakingInfo.useColorTex) ? (value3.albedo != null && value3.normal != null && value3.worldposition != null) : (value3.color != null)))
				{
					ReflectionProbe orCreateReflectionProbe = GetOrCreateReflectionProbe(value3);
					ReflectionProbeUpdateFeature.ReflectionParam reflectionParam = new ReflectionProbeUpdateFeature.ReflectionParam
					{
						probe = orCreateReflectionProbe,
						texAlbedo = value3.albedo,
						texNormal = value3.normal,
						texWorldPosition = value3.worldposition,
						texColor = value3.color,
						useColorTex = value3.probeBakingInfo.useColorTex
					};
					ReflectionProbeUpdateFeature.RegisterReflection(num, reflectionParam);
					activeProbeParams.set_Item((int)num, reflectionParam);
					hashSet.Add(num);
				}
			}
		}
		cellActiveProbes.set_Item(cellIndex, hashSet);
		cellStates.set_Item(cellIndex, CellStatus.Activated);
	}

	private void DeactivateCell(int cellIndex)
	{
		if (!cellStates.TryGetValue(cellIndex, out var value) || value != CellStatus.Activated)
		{
			return;
		}
		if (cellActiveProbes.TryGetValue(cellIndex, out var value2))
		{
			foreach (int item in value2)
			{
				if (!IsProbeUsedByOtherActiveCells(item, cellIndex) && activeProbeParams.TryGetValue(item, out var value3))
				{
					ReflectionProbeUpdateFeature.UnregisterReflection(item);
					ReleaseReflectionProbe(value3.probe);
					activeProbeParams.Remove(item);
				}
			}
			cellActiveProbes.Remove(cellIndex);
		}
		cellStates.set_Item(cellIndex, CellStatus.Loaded);
	}

	private void UnloadCell(int cellIndex)
	{
		if (!cellStates.TryGetValue(cellIndex, out var value))
		{
			return;
		}
		if (value == CellStatus.Activated)
		{
			DeactivateCell(cellIndex);
		}
		if (cellIndexToEntry.TryGetValue(cellIndex, out var value2) && value2.ProbeIndices != null)
		{
			ushort[] probeIndices = value2.ProbeIndices;
			foreach (ushort num in probeIndices)
			{
				if (num != globalProbeIndex)
				{
					ReleaseProbeRefCount(num);
				}
			}
		}
		cellStates.Remove(cellIndex);
	}

	private void LoadProbeData(int probeIndex)
	{
		if (probeIndex < 0 || probeIndex >= configData.probeBakingInfos.Count)
		{
			return;
		}
		ProbeBakingInfo probeBakingInfo = configData.probeBakingInfos.get_Item(probeIndex);
		ReflectionStreaming.ReflectionData reflectionData = new ReflectionStreaming.ReflectionData
		{
			id = (ushort)probeIndex,
			probeBakingInfo = probeBakingInfo
		};
		if (isMobile || probeBakingInfo.useColorTex)
		{
			if (probeBakingInfo.extra.colorTex != null)
			{
				string cubemapPath = ReflectionConstants.GetCubemapPath(probeBakingInfo.extra.colorTex);
				if (AzurAssets.CheckLocationValid(cubemapPath))
				{
					reflectionData.colorHandle = AssetManager.Instance.LoadAssetAsync<Cubemap>(cubemapPath, EAssetOperationModule.World, (AssetOperation operation) =>
					{
						reflectionData.color = operation.GetAsset<Cubemap>();
					});
				}
			}
		}
		else if (probeBakingInfo.extra.albedoTex != null && probeBakingInfo.extra.normalTex != null && probeBakingInfo.extra.worldPositionTex != null)
		{
			string cubemapPath2 = ReflectionConstants.GetCubemapPath(probeBakingInfo.extra.albedoTex);
			string cubemapPath3 = ReflectionConstants.GetCubemapPath(probeBakingInfo.extra.normalTex);
			string cubemapPath4 = ReflectionConstants.GetCubemapPath(probeBakingInfo.extra.worldPositionTex);
			if (AzurAssets.CheckLocationValid(cubemapPath2) && AzurAssets.CheckLocationValid(cubemapPath3) && AzurAssets.CheckLocationValid(cubemapPath4))
			{
				reflectionData.albedoHandle = AssetManager.Instance.LoadAssetAsync<Cubemap>(cubemapPath2, EAssetOperationModule.World, (AssetOperation handle) =>
				{
					reflectionData.albedo = handle.GetAsset<Cubemap>();
				});
				reflectionData.normalHandle = AssetManager.Instance.LoadAssetAsync<Cubemap>(cubemapPath3, EAssetOperationModule.World, (AssetOperation handle) =>
				{
					reflectionData.normal = handle.GetAsset<Cubemap>();
				});
				reflectionData.worldPositionHandle = AssetManager.Instance.LoadAssetAsync<Cubemap>(cubemapPath4, EAssetOperationModule.World, (AssetOperation handle) =>
				{
					reflectionData.worldposition = handle.GetAsset<Cubemap>();
				});
			}
		}
		loadedProbes.set_Item(probeIndex, reflectionData);
	}

	private void IncrementProbeRefCount(int probeIndex)
	{
		if (!probeRefCounts.ContainsKey(probeIndex))
		{
			probeRefCounts.set_Item(probeIndex, 1);
		}
		else
		{
			probeRefCounts.get_Item(probeIndex)++;
		}
	}

	private void ReleaseProbeRefCount(int probeIndex)
	{
		if (!probeRefCounts.ContainsKey(probeIndex))
		{
			return;
		}
		probeRefCounts.get_Item(probeIndex)--;
		if (probeRefCounts.get_Item(probeIndex) <= 0)
		{
			if (activeProbeParams.TryGetValue(probeIndex, out var value))
			{
				ReflectionProbeUpdateFeature.UnregisterReflection(probeIndex);
				ReleaseReflectionProbe(value.probe);
				activeProbeParams.Remove(probeIndex);
			}
			if (loadedProbes.TryGetValue(probeIndex, out var value2))
			{
				value2.albedoHandle.Dispose();
				value2.normalHandle.Dispose();
				value2.worldPositionHandle.Dispose();
				value2.colorHandle.Dispose();
				loadedProbes.Remove(probeIndex);
			}
			probeRefCounts.Remove(probeIndex);
		}
	}

	private bool IsProbeUsedByOtherActiveCells(int probeIndex, int excludeCellIndex)
	{
		foreach (KeyValuePair<int, HashSet<int>> cellActiveProbe in cellActiveProbes)
		{
			if (cellActiveProbe.Key != excludeCellIndex && cellActiveProbe.Value.Contains(probeIndex))
			{
				return true;
			}
		}
		return false;
	}

	private ReflectionProbe GetOrCreateReflectionProbe(ReflectionStreaming.ReflectionData data)
	{
		ReflectionProbe reflectionProbe;
		if (cachedProbes.Count > 0)
		{
			reflectionProbe = cachedProbes.Pop();
		}
		else
		{
			GameObject gameObject = new GameObject("WP_StreamingReflectionProbe");
			gameObject.transform.SetParent(reflectionRoot);
			reflectionProbe = gameObject.AddComponent<ReflectionProbe>();
		}
		reflectionProbe.mode = ReflectionProbeMode.Custom;
		SetReflectionParams(reflectionProbe, data.probeBakingInfo);
		reflectionProbe.enabled = true;
		return reflectionProbe;
	}

	private static void SetReflectionParams(ReflectionProbe probe, ProbeBakingInfo bakingInfo)
	{
		probe.importance = bakingInfo.importance;
		probe.intensity = bakingInfo.intensity;
		probe.boxProjection = bakingInfo.boxProjection;
		probe.blendDistance = bakingInfo.blendDistance;
		probe.center = bakingInfo.center.ToVector3();
		probe.size = bakingInfo.size.ToVector3();
	}

	private static void ReleaseReflectionProbe(ReflectionProbe probe)
	{
		if (!(probe == null))
		{
			probe.enabled = false;
			cachedProbes.Push(probe);
		}
	}

	private void ClearGlobalReflection()
	{
		if (globalReflectionData != null)
		{
			if (isMobile)
			{
				ReflectionProbeUpdateFeature.MobileReflectionProbe = null;
			}
			else
			{
				ReflectionProbeUpdateFeature.UnregisterReflection(globalProbeIndex);
			}
			if (globalReflectionTransform != null)
			{
				CoreUtils.Destroy(globalReflectionTransform.gameObject);
				globalReflectionTransform = null;
			}
			globalReflectionData.albedoHandle.Dispose();
			globalReflectionData.normalHandle.Dispose();
			globalReflectionData.worldPositionHandle.Dispose();
			globalReflectionData.colorHandle.Dispose();
			globalReflectionData = null;
			globalReflectionParam = null;
		}
	}

	public void Dispose()
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		ClearGlobalReflection();
		foreach (KeyValuePair<int, ReflectionProbeUpdateFeature.ReflectionParam> activeProbeParam in activeProbeParams)
		{
			ReflectionProbeUpdateFeature.UnregisterReflection(activeProbeParam.Key);
			ReleaseReflectionProbe(activeProbeParam.Value.probe);
		}
		activeProbeParams.Clear();
		foreach (KeyValuePair<int, ReflectionStreaming.ReflectionData> loadedProbe in loadedProbes)
		{
			loadedProbe.Value.albedoHandle.Dispose();
			loadedProbe.Value.normalHandle.Dispose();
			loadedProbe.Value.worldPositionHandle.Dispose();
			loadedProbe.Value.colorHandle.Dispose();
		}
		loadedProbes.Clear();
		Enumerator<ReflectionProbe> enumerator3 = cachedProbes.GetEnumerator();
		try
		{
			while (enumerator3.MoveNext())
			{
				ReflectionProbe current3 = enumerator3.Current;
				if (current3 != null)
				{
					CoreUtils.Destroy(current3.gameObject);
				}
			}
		}
		finally
		{
			((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
		}
		cachedProbes.Clear();
		cellStates.Clear();
		cellIndexToEntry.Clear();
		probeRefCounts.Clear();
		cellActiveProbes.Clear();
	}
}
