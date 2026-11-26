using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Core.MMap;
using Azur.Gameplay.Log;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

public class WorldSceneMultiPositionSoundWrap : BaseCacheData<WorldSceneMultiPositionSoundWrap>
{
	public List<AudioSourceWrap> m_wrapList = new List<AudioSourceWrap>();

	private string m_sceneName;

	private Dictionary<VString, List<SoundRuntime>> m_soundDataDic = new Dictionary<VString, List<SoundRuntime>>();

	private string m_platformName;

	private bool m_isInitialize;

	private int m_referenceCount;

	private int m_hashIdCount;

	private SoundRuntimeContext m_soundRuntimeContext;

	public void SetData(string sceneName, string platformName, ref MultiSoundGroupRuntime multiSoundsGroupInfo, SoundRuntimeContext context)
	{
		m_soundRuntimeContext = context;
		m_isInitialize = false;
		m_referenceCount = 1;
		m_wrapList.Clear();
		m_soundDataDic.Clear();
		m_sceneName = sceneName;
		m_platformName = platformName;
		ReadOnlySpan<int> multiGroupSoundIndices = m_soundRuntimeContext.GetMultiGroupSoundIndices(in multiSoundsGroupInfo);
		for (int i = 0; i < multiGroupSoundIndices.Length; i++)
		{
			int soundIndex = multiGroupSoundIndices.get_Item(i);
			ref SoundRuntime soundByIndex = ref m_soundRuntimeContext.GetSoundByIndex(soundIndex);
			if (!m_soundDataDic.TryGetValue(soundByIndex.eventId, out var value))
			{
				value = new List<SoundRuntime>();
				m_soundDataDic.Add(soundByIndex.eventId, value);
			}
			value.Add(soundByIndex);
		}
		foreach (KeyValuePair<VString, List<SoundRuntime>> item2 in m_soundDataDic)
		{
			if (item2.Value.Count <= 0)
			{
				continue;
			}
			List<SoundRuntime> value2 = item2.Value;
			if (value2.Count <= 0)
			{
				continue;
			}
			SoundMultiData[] array = new SoundMultiData[value2.Count];
			AkMultiPositionType multiPositionType = (AkMultiPositionType)value2.get_Item(0).multiPositionType;
			for (int j = 0; j < value2.Count; j++)
			{
				SoundMultiData soundMultiData = default;
				SoundRuntime soundRuntime = value2.get_Item(j);
				soundMultiData.position = soundRuntime.position;
				soundMultiData.forward = soundRuntime.forward;
				soundMultiData.up = soundRuntime.up;
				soundMultiData.needObstruction = soundRuntime.needObstruction == 1;
				soundMultiData.fadeTime = soundRuntime.fadeTime;
				soundMultiData.layerMask = soundRuntime.layerMask;
				soundMultiData.maxDistance = soundRuntime.maxDistance;
				soundMultiData.refreshInterval = soundRuntime.refreshInterval;
				soundMultiData.obstructionType = (WwiseObstructionType)soundRuntime.obstructionType;
				array[j] = soundMultiData;
				if ((uint)multiPositionType != soundRuntime.multiPositionType)
				{
					MJLog.LogError("The AkMultiPositionType of the sound effect in the big world is different.:{0}", item2.Key.value);
				}
			}
			AudioSourceWrap item = AudioManager.CreateSource(item2.Key);
			if (item.IsValid())
			{
				item.SetAudioGameObject(null);
				item.SetAutoRelease(isAutoRelease: false);
				item.SetMultiplePositions(array, multiPositionType);
				m_wrapList.Add(item);
			}
			item.Play();
		}
	}

	public void SetDataWP(string sceneName, string platformName, ref WPSoundRuntimeData.CellMultiSoundGroupRuntime group, SoundRuntime[] allCellMultiGroupSounds)
	{
		m_isInitialize = false;
		m_referenceCount = 1;
		m_wrapList.Clear();
		m_soundDataDic.Clear();
		m_sceneName = sceneName;
		m_platformName = platformName;
		m_soundRuntimeContext = null;
		for (int i = 0; i < group.soundCount; i++)
		{
			SoundRuntime item = allCellMultiGroupSounds[group.soundStart + i];
			if (!m_soundDataDic.TryGetValue(item.eventId, out var value))
			{
				value = new List<SoundRuntime>();
				m_soundDataDic.Add(item.eventId, value);
			}
			value.Add(item);
		}
		foreach (KeyValuePair<VString, List<SoundRuntime>> item3 in m_soundDataDic)
		{
			List<SoundRuntime> value2 = item3.Value;
			if (value2.Count == 0)
			{
				continue;
			}
			SoundMultiData[] array = new SoundMultiData[value2.Count];
			AkMultiPositionType multiPositionType = (AkMultiPositionType)value2.get_Item(0).multiPositionType;
			for (int j = 0; j < value2.Count; j++)
			{
				SoundRuntime soundRuntime = value2.get_Item(j);
				array[j] = new SoundMultiData
				{
					position = soundRuntime.position,
					forward = soundRuntime.forward,
					up = soundRuntime.up,
					needObstruction = (soundRuntime.needObstruction == 1),
					fadeTime = soundRuntime.fadeTime,
					layerMask = soundRuntime.layerMask,
					maxDistance = soundRuntime.maxDistance,
					refreshInterval = soundRuntime.refreshInterval,
					obstructionType = (WwiseObstructionType)soundRuntime.obstructionType
				};
				if ((uint)multiPositionType != soundRuntime.multiPositionType)
				{
					MJLog.LogError("The AkMultiPositionType of the sound effect in the big world is different.:{0}", item3.Key.value);
				}
			}
			AudioSourceWrap item2 = AudioManager.CreateSource(item3.Key);
			if (item2.IsValid())
			{
				item2.SetAudioGameObject(null);
				item2.SetAutoRelease(isAutoRelease: false);
				item2.SetMultiplePositions(array, multiPositionType);
				m_wrapList.Add(item2);
			}
			item2.Play();
		}
	}

	public void Dispose()
	{
		for (int i = 0; i < m_wrapList.Count; i++)
		{
			AudioManager.FreeSource(m_wrapList.get_Item(i));
		}
		m_sceneName = string.Empty;
		m_platformName = string.Empty;
		m_isInitialize = false;
		m_referenceCount = 0;
		m_wrapList.Clear();
		m_soundDataDic.Clear();
		version++;
	}

	public void AddReference()
	{
		m_referenceCount++;
	}

	public bool RemoveReference()
	{
		m_referenceCount--;
		if (m_referenceCount == 0)
		{
			Dispose();
			return true;
		}
		return false;
	}
}
