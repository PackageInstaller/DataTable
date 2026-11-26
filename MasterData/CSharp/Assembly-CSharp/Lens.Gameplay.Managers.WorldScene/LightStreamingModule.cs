using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Rendering.Azur.Internal;

namespace Lens.Gameplay.Managers.WorldScene;

public abstract class LightStreamingModule
{
	protected readonly StreamingLightRenderer m_lightRenderer = new StreamingLightRenderer();

	public StreamingLightRenderer LightRenderer => m_lightRenderer;

	public Transform TraceTransform { get; set; }

	public abstract byte OwnerId();

	public virtual void UpdateInMainThread(Transform _transmit, NativeArray<float> weatherMaxGroupLightArray)
	{
		TraceTransform = _transmit;
		m_lightRenderer.UpdateInMainThread(_transmit, weatherMaxGroupLightArray);
	}

	public virtual void SetLayer(int targetLayer)
	{
		m_lightRenderer.SetLayer(targetLayer);
	}

	public virtual void ResetLayer()
	{
		m_lightRenderer.ResetLayer();
	}

	public virtual int CurrentLayer()
	{
		return m_lightRenderer.CurrentLayer();
	}

	public virtual JobHandle ScheduleIncrementalJobs(JobHandle dependsOn, NativeArray<float> weatherMaxGroupLightArray)
	{
		return m_lightRenderer.ScheduleIncrementalJobs(dependsOn, weatherMaxGroupLightArray);
	}

	public virtual JobHandle ScheduleIntensityUpdateJob(JobHandle dependsOn, NativeArray<float> weatherMaxGroupLightArray)
	{
		return m_lightRenderer.ScheduleIntensityUpdateJob(dependsOn, weatherMaxGroupLightArray);
	}

	public virtual void NotifyIntensitySync()
	{
		m_lightRenderer.NotifyIntensitySync();
	}

	public virtual void OnJobCompleted()
	{
		m_lightRenderer.OnJobCompleted();
	}

	public virtual void Clear()
	{
		m_lightRenderer.Clear();
		TraceTransform = null;
	}

	public DebugItemStatus DebugGetLightLoadedStatus(int lightId)
	{
		if (!LightRenderer.TryGetLightEntry(lightId, out var lightEntry))
		{
			return DebugItemStatus.Unload;
		}
		if (!(LightRenderer.GetLightInfo(MultiLightManager.GetInstance(), ref lightEntry, out var valid).IsShowing(isPlaying: true) & valid))
		{
			return DebugItemStatus.Cached;
		}
		return DebugItemStatus.Loaded;
	}
}
