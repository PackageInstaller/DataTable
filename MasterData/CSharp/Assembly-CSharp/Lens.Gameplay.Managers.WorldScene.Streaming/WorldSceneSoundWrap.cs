using System;
using AK.Wwise;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

public class WorldSceneSoundWrap : BaseCacheData<WorldSceneSoundWrap>
{
	public AudioSourceWrap wrap;

	private int m_referenceCount;

	private AssetHandle m_streamingHandle;

	private AssetHandle m_areaStreamingHandle;

	private string m_sceneName;

	private string m_platformName;

	private Vector3 m_listenerPos;

	private SoundRuntimeContext m_soundRuntimeContext;

	private bool m_areaInitialize;

	private int m_soundHashId;

	private int m_soundAreaHahsId;

	private bool m_isWPMode;

	private SoundRuntime m_wpSoundData;

	private SoundAreaRuntime m_wpAreaData;

	private Vector3[] m_wpAllCellAreaPoints;

	public void SetData(string sceneName, string platformName, int hashId, SoundRuntimeContext context)
	{
		m_soundRuntimeContext = context;
		m_soundHashId = hashId;
		m_soundAreaHahsId = 0;
		m_areaInitialize = false;
		m_sceneName = sceneName;
		m_platformName = platformName;
		m_referenceCount = 1;
		ref SoundRuntime soundByHash = ref m_soundRuntimeContext.GetSoundByHash(m_soundHashId);
		if (!soundByHash.eventId.isValid)
		{
			return;
		}
		wrap = AudioManager.CreateSource(soundByHash.eventId);
		if (!wrap.IsValid())
		{
			return;
		}
		wrap.SetAudioGameObject(null);
		wrap.SetAutoRelease(isAutoRelease: false);
		wrap.SetPositionUpdateFrame(5);
		if (soundByHash.needObstruction == 1)
		{
			wrap.SetObstructData(soundByHash.fadeTime, soundByHash.layerMask, soundByHash.maxDistance, soundByHash.refreshInterval, (WwiseObstructionType)soundByHash.obstructionType);
		}
		if (soundByHash.areaHashId != 0)
		{
			m_soundAreaHahsId = soundByHash.areaHashId;
			if (m_soundRuntimeContext.TryGetAreaByHash(m_soundAreaHahsId, out var area))
			{
				ReadOnlySpan<Vector3> areaPoints = m_soundRuntimeContext.GetAreaPoints(m_soundAreaHahsId);
				UpdateSourcePos(area.GetAreaClosestPoint(m_listenerPos, areaPoints), Vector3.forward, Vector3.up);
				wrap.Play();
				m_areaInitialize = true;
			}
		}
		else
		{
			UpdateSourcePos(soundByHash.position, soundByHash.forward, soundByHash.up);
			wrap.Play();
		}
	}

	public void AddReference()
	{
		m_referenceCount++;
	}

	public void SetDataWP(string sceneName, string platformName, ref SoundRuntime soundData, SoundAreaRuntime areaData, Vector3[] allCellAreaPoints)
	{
		m_isWPMode = true;
		m_wpSoundData = soundData;
		m_soundRuntimeContext = null;
		m_soundHashId = soundData.hashId;
		m_soundAreaHahsId = soundData.areaHashId;
		m_areaInitialize = false;
		m_sceneName = sceneName;
		m_platformName = platformName;
		m_referenceCount = 1;
		if (!soundData.eventId.isValid)
		{
			return;
		}
		wrap = AudioManager.CreateSource(soundData.eventId);
		if (wrap.IsValid())
		{
			wrap.SetAudioGameObject(null);
			wrap.SetAutoRelease(isAutoRelease: false);
			wrap.SetPositionUpdateFrame(5);
			if (soundData.needObstruction == 1)
			{
				wrap.SetObstructData(soundData.fadeTime, soundData.layerMask, soundData.maxDistance, soundData.refreshInterval, (WwiseObstructionType)soundData.obstructionType);
			}
			if (soundData.areaHashId != 0 && allCellAreaPoints != null)
			{
				m_wpAreaData = areaData;
				m_wpAllCellAreaPoints = allCellAreaPoints;
				UpdateSourcePos(areaData.GetAreaClosestPoint(points: new ReadOnlySpan<Vector3>(allCellAreaPoints, areaData.pointStart, areaData.pointCount), listenerPos: m_listenerPos), Vector3.forward, Vector3.up);
				wrap.Play();
				m_areaInitialize = true;
			}
			else
			{
				UpdateSourcePos(soundData.position, soundData.forward, soundData.up);
				wrap.Play();
			}
		}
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

	public void Update(Vector3 listenerPos)
	{
		m_listenerPos = listenerPos;
		if (m_areaInitialize)
		{
			if (m_isWPMode)
			{
				ReadOnlySpan<Vector3> points = new ReadOnlySpan<Vector3>(m_wpAllCellAreaPoints, m_wpAreaData.pointStart, m_wpAreaData.pointCount);
				UpdateSourcePos(m_wpAreaData.GetAreaClosestPoint(listenerPos, points), Vector3.forward, Vector3.up);
			}
			else
			{
				ref SoundAreaRuntime areaByHash = ref m_soundRuntimeContext.GetAreaByHash(m_soundAreaHahsId);
				ReadOnlySpan<Vector3> areaPoints = m_soundRuntimeContext.GetAreaPoints(m_soundAreaHahsId);
				UpdateSourcePos(areaByHash.GetAreaClosestPoint(listenerPos, areaPoints), Vector3.forward, Vector3.up);
			}
		}
	}

	private void UpdateSourcePos(Vector3 localPos, Vector3 front, Vector3 top)
	{
		wrap.UpdateSourceWorldPositionOnce(localPos, front, top);
	}

	public void Dispose()
	{
		AudioManager.FreeSource(wrap);
		m_streamingHandle?.Release();
		m_streamingHandle = null;
		m_areaStreamingHandle?.Release();
		m_areaStreamingHandle = null;
		m_areaInitialize = false;
		m_isWPMode = false;
		m_wpAllCellAreaPoints = null;
		wrap = default;
		m_referenceCount = 0;
		m_sceneName = string.Empty;
		m_platformName = string.Empty;
		version++;
	}
}
