using System;
using AK.Wwise;
using Azur.Core.MMap;
using Azur.Gameplay.Log;
using Lens.Gameplay.Managers.WorldScene.Streaming;

namespace Gameplay.Manager.WorldScene.Sound.Runtime;

public class WorldSceneCurveMultiSoundWrap : BaseCacheData<WorldSceneCurveMultiSoundWrap>
{
	private AudioSourceWrap m_wrap;

	private string m_sceneName;

	private string m_platformName;

	private bool m_isInitialize;

	private int m_referenceCount;

	private SoundRuntimeContext m_soundRuntimeContext;

	private CurveRuntimeInfo m_curveRuntimeInfo;

	public void SetData(string sceneName, string platformName, ref CurveRuntimeInfo curve, SoundRuntimeContext context)
	{
		m_soundRuntimeContext = context;
		m_isInitialize = false;
		m_referenceCount = 1;
		m_sceneName = sceneName;
		m_platformName = platformName;
		m_curveRuntimeInfo = curve;
		ReadOnlySpan<int> curveSoundIndices = m_soundRuntimeContext.GetCurveSoundIndices(in curve);
		if (curveSoundIndices.Length <= 0)
		{
			return;
		}
		SoundMultiData[] array = new SoundMultiData[curveSoundIndices.Length];
		ref SoundRuntime soundByIndex = ref m_soundRuntimeContext.GetSoundByIndex(curveSoundIndices.get_Item(0));
		AkMultiPositionType multiPositionType = (AkMultiPositionType)soundByIndex.multiPositionType;
		VString eventId = soundByIndex.eventId;
		for (int i = 0; i < curveSoundIndices.Length; i++)
		{
			int soundIndex = curveSoundIndices.get_Item(i);
			ref SoundRuntime soundByIndex2 = ref m_soundRuntimeContext.GetSoundByIndex(soundIndex);
			array[i] = new SoundMultiData
			{
				position = soundByIndex2.position,
				forward = soundByIndex2.forward,
				up = soundByIndex2.up,
				needObstruction = (soundByIndex2.needObstruction == 1),
				fadeTime = soundByIndex2.fadeTime,
				layerMask = soundByIndex2.layerMask,
				maxDistance = soundByIndex2.maxDistance,
				refreshInterval = soundByIndex2.refreshInterval,
				obstructionType = (WwiseObstructionType)soundByIndex2.obstructionType
			};
			if ((uint)multiPositionType != soundByIndex2.multiPositionType)
			{
				MJLog.LogError("The AkMultiPositionType of the sound effect in the big world is different.:{0}", soundByIndex2.eventId.value);
			}
		}
		m_wrap = AudioManager.CreateSource(eventId);
		if (m_wrap.IsValid())
		{
			m_wrap.SetAudioGameObject(null);
			m_wrap.SetAutoRelease(isAutoRelease: false);
			m_wrap.SetMultiplePositions(array, multiPositionType);
			m_wrap.Play();
		}
	}

	public void Dispose()
	{
		AudioManager.FreeSource(m_wrap);
		m_sceneName = string.Empty;
		m_platformName = string.Empty;
		m_isInitialize = false;
		m_referenceCount = 0;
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
