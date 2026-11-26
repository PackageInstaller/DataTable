using System.Collections.Generic;
using System.Linq;
using AK.Wwise;
using Gameplay.Manager.WorldScene.Sound.Runtime;
using Lens.Framework;
using Lens.Framework.Core;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

public class WorldSceneSoundManager : Singleton<WorldSceneSoundManager>
{
	private WorldSoundTriggerSystem m_worldSoundTriggerSystem;

	private SoundRuntimeContext m_soundRuntimeContext;

	public Dictionary<int, WorldSceneSoundWrap> wrapDict = new Dictionary<int, WorldSceneSoundWrap>();

	public Dictionary<int, WorldSceneSoundObstruction> obstructionDataDict = new Dictionary<int, WorldSceneSoundObstruction>();

	public Dictionary<int, WorldSceneMultiPositionSoundWrap> worldSceneMultiPositionSoundWrapDic = new Dictionary<int, WorldSceneMultiPositionSoundWrap>();

	public Dictionary<int, WorldSceneCurveMultiSoundWrap> curveMultiSoundWrapDict = new Dictionary<int, WorldSceneCurveMultiSoundWrap>();

	private Dictionary<int, int[]> m_wpCellSoundHashes = new Dictionary<int, int[]>();

	private Dictionary<int, int[]> m_wpCellMultiGroupIds = new Dictionary<int, int[]>();

	private string m_wpSceneName;

	private string m_wpPlatformName;

	public override void Initialize(Options options = null)
	{
		m_worldSoundTriggerSystem = new WorldSoundTriggerSystem();
		m_worldSoundTriggerSystem.Init(LayerMask.GetMask("AudioTrigger"), 1f, 10);
		UpdateSource.AddUpdateEventHandler(Update, "WorldSceneSound");
	}

	public static void InitContext(SoundRuntimeContext soundRuntimeContext)
	{
		Singleton<WorldSceneSoundManager>.p_instance.m_soundRuntimeContext = soundRuntimeContext;
	}

	public static void SetCurveMultiSoundData(string sceneName, string platformName, ref CurveRuntimeInfo curve)
	{
		if (Singleton<WorldSceneSoundManager>.p_instance != null)
		{
			if (!Singleton<WorldSceneSoundManager>.p_instance.curveMultiSoundWrapDict.TryGetValue(curve.curveHash, out var value))
			{
				value = BaseCacheData<WorldSceneCurveMultiSoundWrap>.Get();
				value.SetData(sceneName, platformName, ref curve, Singleton<WorldSceneSoundManager>.p_instance.m_soundRuntimeContext);
				Singleton<WorldSceneSoundManager>.p_instance.curveMultiSoundWrapDict.Add(curve.curveHash, value);
			}
			else
			{
				value.AddReference();
			}
		}
	}

	public static void RemoveCurveMultiSoundData(ref CurveRuntimeInfo curve)
	{
		if (Singleton<WorldSceneSoundManager>.p_instance != null && Singleton<WorldSceneSoundManager>.p_instance.curveMultiSoundWrapDict.TryGetValue(curve.curveHash, out var value) && value.RemoveReference())
		{
			Singleton<WorldSceneSoundManager>.p_instance.curveMultiSoundWrapDict.Remove(curve.curveHash);
			BaseCacheData<WorldSceneCurveMultiSoundWrap>.Return(value);
		}
	}

	public static void SetMultiPositionSoundData(string sceneName, string platformName, ref MultiSoundGroupRuntime multiSoundsGroupInfo)
	{
		if (Singleton<WorldSceneSoundManager>.p_instance != null)
		{
			if (!Singleton<WorldSceneSoundManager>.p_instance.worldSceneMultiPositionSoundWrapDic.TryGetValue(multiSoundsGroupInfo.groupId, out var value))
			{
				value = BaseCacheData<WorldSceneMultiPositionSoundWrap>.Get();
				value.SetData(sceneName, platformName, ref multiSoundsGroupInfo, Singleton<WorldSceneSoundManager>.p_instance.m_soundRuntimeContext);
				Singleton<WorldSceneSoundManager>.p_instance.worldSceneMultiPositionSoundWrapDic.Add(multiSoundsGroupInfo.groupId, value);
			}
			else
			{
				value.AddReference();
			}
		}
	}

	public static void RemoveMultiPositionSoundData(MultiSoundGroupRuntime multiSoundsGroupInfo)
	{
		if (Singleton<WorldSceneSoundManager>.p_instance != null && Singleton<WorldSceneSoundManager>.p_instance.worldSceneMultiPositionSoundWrapDic.TryGetValue(multiSoundsGroupInfo.groupId, out var value) && value.RemoveReference())
		{
			Singleton<WorldSceneSoundManager>.p_instance.worldSceneMultiPositionSoundWrapDic.Remove(multiSoundsGroupInfo.groupId);
			BaseCacheData<WorldSceneMultiPositionSoundWrap>.Return(value);
		}
	}

	public static void Play(string sceneName, string platformName, int hashId)
	{
		if (Singleton<WorldSceneSoundManager>.p_instance != null)
		{
			if (Singleton<WorldSceneSoundManager>.p_instance.wrapDict.TryGetValue(hashId, out var value))
			{
				value.AddReference();
				return;
			}
			value = BaseCacheData<WorldSceneSoundWrap>.Get();
			value.SetData(sceneName, platformName, hashId, Singleton<WorldSceneSoundManager>.p_instance.m_soundRuntimeContext);
			Singleton<WorldSceneSoundManager>.p_instance.wrapDict.Add(hashId, value);
		}
	}

	public static void Stop(int hashId)
	{
		if (Singleton<WorldSceneSoundManager>.p_instance != null && Singleton<WorldSceneSoundManager>.p_instance.wrapDict.TryGetValue(hashId, out var value) && value.RemoveReference())
		{
			BaseCacheData<WorldSceneSoundWrap>.Return(value);
			Singleton<WorldSceneSoundManager>.p_instance.wrapDict.Remove(hashId);
		}
	}

	public static void AddObstructionBounds(string sceneName, string platformName, int guid)
	{
		if (Singleton<WorldSceneSoundManager>.p_instance.obstructionDataDict.TryGetValue(guid, out var value))
		{
			value.AddReference();
			return;
		}
		value = BaseCacheData<WorldSceneSoundObstruction>.Get();
		value.SetData(sceneName, platformName, guid, Singleton<WorldSceneSoundManager>.p_instance.m_soundRuntimeContext);
		Singleton<WorldSceneSoundManager>.p_instance.obstructionDataDict.Add(guid, value);
	}

	public static void RemoveObstructionBounds(int guid)
	{
		if (Singleton<WorldSceneSoundManager>.p_instance.obstructionDataDict.TryGetValue(guid, out var value) && value.RemoveReference())
		{
			Singleton<WorldSceneSoundManager>.p_instance.obstructionDataDict.Remove(guid);
			BaseCacheData<WorldSceneSoundObstruction>.Return(value);
		}
	}

	public static List<WorldSceneSoundWrap> GetWraps()
	{
		return Singleton<WorldSceneSoundManager>.p_instance.wrapDict.Values.ToList();
	}

	public static void AddCheckTransform(Transform transform, bool isPlayer = false)
	{
		if (Singleton<WorldSceneSoundManager>.p_instance != null)
		{
			Singleton<WorldSceneSoundManager>.p_instance.m_worldSoundTriggerSystem?.AddCheckTransform(transform);
			AudioManager.AddOcclusionCheckTransform(transform, isPlayer);
		}
	}

	public static void RemoveCheckTransform(Transform transform, bool ignoreExit = false)
	{
		if (Singleton<WorldSceneSoundManager>.p_instance != null)
		{
			Singleton<WorldSceneSoundManager>.p_instance.m_worldSoundTriggerSystem?.RemoveCheckTransform(transform, ignoreExit);
			AudioManager.RemoveOcclusionCheckTransform(transform);
		}
	}

	public new void Update()
	{
		AkAudioListener defaultListener = AudioManager.GetDefaultListener();
		if (defaultListener != null)
		{
			Vector3 position = defaultListener.transform.position;
			foreach (WorldSceneSoundWrap value in Singleton<WorldSceneSoundManager>.p_instance.wrapDict.Values)
			{
				value.Update(position);
			}
		}
		m_worldSoundTriggerSystem?.Update();
	}

	public static void SetWPSceneInfo(string sceneName, string platformName)
	{
		if (Singleton<WorldSceneSoundManager>.p_instance != null)
		{
			Singleton<WorldSceneSoundManager>.p_instance.m_wpSceneName = sceneName;
			Singleton<WorldSceneSoundManager>.p_instance.m_wpPlatformName = platformName;
		}
	}

	public static void RegisterCellSounds(int cellIndex, ref WPSoundRuntimeData.CellSoundRuntimeInfo cellInfo)
	{
		if (Singleton<WorldSceneSoundManager>.p_instance == null)
		{
			return;
		}
		string wpSceneName = Singleton<WorldSceneSoundManager>.p_instance.m_wpSceneName;
		string wpPlatformName = Singleton<WorldSceneSoundManager>.p_instance.m_wpPlatformName;
		int[] array = new int[cellInfo.sounds.Length];
		Dictionary<int, int> dictionary = null;
		if (cellInfo.areas.Length != 0)
		{
			dictionary = new Dictionary<int, int>(cellInfo.areas.Length);
			for (int i = 0; i < cellInfo.areas.Length; i++)
			{
				dictionary.set_Item(cellInfo.areas[i].hashId, i);
			}
		}
		for (int j = 0; j < cellInfo.sounds.Length; j++)
		{
			ref SoundRuntime reference = ref cellInfo.sounds[j];
			array[j] = reference.hashId;
			if (Singleton<WorldSceneSoundManager>.p_instance.wrapDict.TryGetValue(reference.hashId, out var value))
			{
				value.AddReference();
				continue;
			}
			SoundAreaRuntime areaData = default;
			Vector3[] allCellAreaPoints = null;
			if (reference.areaHashId != 0 && dictionary != null && dictionary.TryGetValue(reference.areaHashId, out var value2))
			{
				areaData = cellInfo.areas[value2];
				allCellAreaPoints = cellInfo.areaPoints;
			}
			WorldSceneSoundWrap worldSceneSoundWrap = BaseCacheData<WorldSceneSoundWrap>.Get();
			worldSceneSoundWrap.SetDataWP(wpSceneName, wpPlatformName, ref reference, areaData, allCellAreaPoints);
			Singleton<WorldSceneSoundManager>.p_instance.wrapDict.Add(reference.hashId, worldSceneSoundWrap);
		}
		Singleton<WorldSceneSoundManager>.p_instance.m_wpCellSoundHashes.set_Item(cellIndex, array);
		if (cellInfo.multiSoundGroups == null || cellInfo.multiSoundGroups.Length == 0)
		{
			return;
		}
		int[] array2 = new int[cellInfo.multiSoundGroups.Length];
		for (int k = 0; k < cellInfo.multiSoundGroups.Length; k++)
		{
			ref WPSoundRuntimeData.CellMultiSoundGroupRuntime reference2 = ref cellInfo.multiSoundGroups[k];
			array2[k] = reference2.groupId;
			if (Singleton<WorldSceneSoundManager>.p_instance.worldSceneMultiPositionSoundWrapDic.TryGetValue(reference2.groupId, out var value3))
			{
				value3.AddReference();
				continue;
			}
			value3 = BaseCacheData<WorldSceneMultiPositionSoundWrap>.Get();
			value3.SetDataWP(wpSceneName, wpPlatformName, ref reference2, cellInfo.multiGroupSounds);
			Singleton<WorldSceneSoundManager>.p_instance.worldSceneMultiPositionSoundWrapDic.Add(reference2.groupId, value3);
		}
		Singleton<WorldSceneSoundManager>.p_instance.m_wpCellMultiGroupIds.set_Item(cellIndex, array2);
	}

	public static void UnregisterCellSounds(int cellIndex)
	{
		if (Singleton<WorldSceneSoundManager>.p_instance == null)
		{
			return;
		}
		if (Singleton<WorldSceneSoundManager>.p_instance.m_wpCellSoundHashes.TryGetValue(cellIndex, out var value))
		{
			int[] array = value;
			for (int i = 0; i < array.Length; i++)
			{
				Stop(array[i]);
			}
			Singleton<WorldSceneSoundManager>.p_instance.m_wpCellSoundHashes.Remove(cellIndex);
		}
		if (Singleton<WorldSceneSoundManager>.p_instance.m_wpCellMultiGroupIds.TryGetValue(cellIndex, out var value2))
		{
			int[] array = value2;
			for (int i = 0; i < array.Length; i++)
			{
				RemoveMultiPositionSoundDataById(array[i]);
			}
			Singleton<WorldSceneSoundManager>.p_instance.m_wpCellMultiGroupIds.Remove(cellIndex);
		}
	}

	private static void RemoveMultiPositionSoundDataById(int groupId)
	{
		if (Singleton<WorldSceneSoundManager>.p_instance.worldSceneMultiPositionSoundWrapDic.TryGetValue(groupId, out var value) && value.RemoveReference())
		{
			Singleton<WorldSceneSoundManager>.p_instance.worldSceneMultiPositionSoundWrapDic.Remove(groupId);
			BaseCacheData<WorldSceneMultiPositionSoundWrap>.Return(value);
		}
	}

	public static void FreeAllSound()
	{
		if (Singleton<WorldSceneSoundManager>.p_instance == null)
		{
			return;
		}
		foreach (WorldSceneSoundWrap value in Singleton<WorldSceneSoundManager>.p_instance.wrapDict.Values)
		{
			value.Dispose();
			BaseCacheData<WorldSceneSoundWrap>.Return(value);
		}
		Singleton<WorldSceneSoundManager>.p_instance.wrapDict.Clear();
		foreach (WorldSceneMultiPositionSoundWrap value2 in Singleton<WorldSceneSoundManager>.p_instance.worldSceneMultiPositionSoundWrapDic.Values)
		{
			value2.Dispose();
			BaseCacheData<WorldSceneMultiPositionSoundWrap>.Return(value2);
		}
		Singleton<WorldSceneSoundManager>.p_instance.worldSceneMultiPositionSoundWrapDic.Clear();
		foreach (WorldSceneCurveMultiSoundWrap value3 in Singleton<WorldSceneSoundManager>.p_instance.curveMultiSoundWrapDict.Values)
		{
			value3.Dispose();
			BaseCacheData<WorldSceneCurveMultiSoundWrap>.Return(value3);
		}
		Singleton<WorldSceneSoundManager>.p_instance.curveMultiSoundWrapDict.Clear();
		foreach (WorldSceneSoundObstruction value4 in Singleton<WorldSceneSoundManager>.p_instance.obstructionDataDict.Values)
		{
			value4.Dispose();
			BaseCacheData<WorldSceneSoundObstruction>.Return(value4);
		}
		Singleton<WorldSceneSoundManager>.p_instance.obstructionDataDict.Clear();
		Singleton<WorldSceneSoundManager>.p_instance.m_wpCellSoundHashes.Clear();
		Singleton<WorldSceneSoundManager>.p_instance.m_wpCellMultiGroupIds.Clear();
		Singleton<WorldSceneSoundManager>.p_instance.m_worldSoundTriggerSystem?.Clear();
		Singleton<WorldSceneSoundManager>.p_instance.m_soundRuntimeContext = null;
	}

	public override void Dispose()
	{
		UpdateSource.RemoveUpdateEventHandler(Update);
		FreeAllSound();
		Singleton<WorldSceneSoundManager>.p_instance.m_worldSoundTriggerSystem?.Dispose();
		base.Dispose();
	}
}
