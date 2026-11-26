using System;
using System.Collections.Generic;
using AzurEngine.Streamix;
using Lens.Gameplay.Managers.WorldScene.Retile;
using TaggedAlloc;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using UnityEngine.Rendering.Azur.Internal;
using WorldPartition;

namespace Lens.Gameplay.Managers.WorldScene;

public class LightStreaming
{
	private string Mobile = "Mobile";

	private string m_sceneName;

	private string m_platformName;

	private StreamixHandle m_streamixHandle;

	private Camera m_camera;

	private readonly List<LightStreamingModule> m_modules = new List<LightStreamingModule>();

	private BlockLightStreamer m_blockStreamer = new BlockLightStreamer();

	private LightCellModuleRuntime m_LightCellModuleRuntime;

	private JobHandle m_jobHandle;

	private NativeArray<float> m_weatherMaxGroupLightArray;

	private bool m_intensityUpdateDirty;

	public BlockLightStreamer BlockStreamer => m_blockStreamer;

	public LightCellModuleRuntime LightCellModuleRuntime => m_LightCellModuleRuntime;

	public string SceneName => m_sceneName;

	public void Initialize(string _sceneName, string _platformName, StreamixHandle streamixHandle, Camera camera)
	{
		m_sceneName = _sceneName;
		m_platformName = _platformName;
		m_streamixHandle = streamixHandle;
		m_camera = camera;
		m_modules.Add(m_blockStreamer);
		m_blockStreamer.Initialize(_sceneName, _platformName, streamixHandle, camera);
		if ((UniversalRenderPipeline.asset.sceneRendererData as AzurRendererData).punctualLightSettings.allowPunctualLightsShadowCaster)
		{
			PunctualLightShadowCasterPass.DrawMode = PunctualLightShadowCasterPass.PunctualLightShadowDrawMode.RebuildFromBaked;
		}
		if (!m_weatherMaxGroupLightArray.IsCreated)
		{
			m_weatherMaxGroupLightArray = NativeTagFactory.CreateArray<float>(3, Allocator.Persistent, NativeArrayOptions.ClearMemory, NativeTagId.LightStreaming);
		}
	}

	public bool GetControlGroupEnabled(int contorlGroupId)
	{
		return m_blockStreamer.GetControlGroupEnabled(contorlGroupId);
	}

	public void SetControlGroupEnabled(int contorlGroupId, bool enable)
	{
		m_blockStreamer.SetControlGroupEnabled(contorlGroupId, enable);
	}

	public void DebugChangeIntensity(byte ownerId, ushort lightId, float newIntensity)
	{
		CompleteAllRenderers();
		StreamingLightRenderer streamingLightRenderer = FindRenderer(ownerId);
		LightIndexEntry lightEntry = streamingLightRenderer.GetLightEntry(lightId);
		ref MultiLightInfo lightInfo = ref streamingLightRenderer.GetLightInfo(MultiLightManager.GetInstance(), ref lightEntry, out var valid);
		if (valid)
		{
			lightInfo.adjustedIntensity = newIntensity;
			MultiLightManager.GetInstance().GetLightInfoListBuffer().ManuallySyncData(isRead2Write: true, lightEntry.LightIndex);
			MakeIntensityRefreshDirty();
		}
	}

	public void MakeIntensityRefreshDirty()
	{
		m_intensityUpdateDirty = true;
	}

	public void UpdateLightIntensityByWeather(float[] maxGroupLightArray)
	{
		if (m_weatherMaxGroupLightArray.IsCreated)
		{
			bool flag = false;
			for (int i = 0; i < m_weatherMaxGroupLightArray.Length; i++)
			{
				if (Mathf.Abs(m_weatherMaxGroupLightArray.get_Item(i) - maxGroupLightArray[i]) > Mathf.Epsilon)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return;
			}
		}
		CompleteAllRenderers();
		if (!m_weatherMaxGroupLightArray.IsCreated)
		{
			m_weatherMaxGroupLightArray = NativeTagFactory.CreateArray<float>(3, Allocator.Persistent, NativeArrayOptions.ClearMemory, NativeTagId.LightStreaming);
		}
		m_weatherMaxGroupLightArray.CopyFrom(maxGroupLightArray);
		MakeIntensityRefreshDirty();
	}

	public void SetLayer(int targetLayer)
	{
		MultiLightManager.GetInstance().SetLightLayer(targetLayer);
		foreach (LightStreamingModule module in m_modules)
		{
			module.SetLayer(targetLayer);
		}
		MakeIntensityRefreshDirty();
	}

	public void ResetLayer()
	{
		MultiLightManager.GetInstance().ResetLightLayer();
		foreach (LightStreamingModule module in m_modules)
		{
			module.ResetLayer();
		}
		MakeIntensityRefreshDirty();
	}

	public void FillEmptyConfig(RetileConfigs config)
	{
		m_blockStreamer.FillEmptyConfig(config);
	}

	public void RetileByGlobalConfig()
	{
		m_blockStreamer.RetileByGlobalConfig();
	}

	public void SetWPController(WPController controller)
	{
		if (m_LightCellModuleRuntime == null)
		{
			m_LightCellModuleRuntime = new LightCellModuleRuntime();
		}
		if (controller == null)
		{
			m_LightCellModuleRuntime.Clear();
			m_modules.Remove(m_LightCellModuleRuntime);
			return;
		}
		if (!m_modules.Contains(m_LightCellModuleRuntime))
		{
			m_modules.Add(m_LightCellModuleRuntime);
		}
		controller.RegisterModule(m_LightCellModuleRuntime);
		m_LightCellModuleRuntime.Initialize(m_sceneName, m_platformName, m_streamixHandle, m_camera);
	}

	public void Clear()
	{
		CompleteAllRenderers();
		m_sceneName = null;
		m_platformName = null;
		m_streamixHandle = default;
		m_camera = null;
		foreach (LightStreamingModule module in m_modules)
		{
			module.Clear();
		}
		m_modules.Clear();
		if (m_weatherMaxGroupLightArray.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_weatherMaxGroupLightArray);
		}
		m_intensityUpdateDirty = false;
		PunctualLightShadowCasterPass.DrawMode = PunctualLightShadowCasterPass.PunctualLightShadowDrawMode.RealtimeRender;
	}

	public void Update(Transform _transmit)
	{
		if (m_modules.Count == 0)
		{
			return;
		}
		CompleteAllRenderers();
		foreach (LightStreamingModule module in m_modules)
		{
			module.UpdateInMainThread(m_camera.transform, m_weatherMaxGroupLightArray);
		}
		ScheduleAllRenderers(m_camera.transform);
	}

	private void ScheduleAllRenderers(Transform transmit)
	{
		NativeArray<float> weatherMaxGroupLightArray = m_weatherMaxGroupLightArray;
		int num = 0;
		foreach (LightStreamingModule module in m_modules)
		{
			num += module.LightRenderer.IncrementAddedCount;
		}
		if (num > 0 || m_intensityUpdateDirty)
		{
			MultiLightManager.GetInstance().PrepareFrame(Math.Max(64, num));
		}
		JobHandle jobHandle = m_jobHandle;
		foreach (LightStreamingModule module2 in m_modules)
		{
			jobHandle = module2.ScheduleIncrementalJobs(jobHandle, weatherMaxGroupLightArray);
		}
		bool flag = m_intensityUpdateDirty;
		if (!flag)
		{
			foreach (LightStreamingModule module3 in m_modules)
			{
				if (module3.LightRenderer.HasIncrementalJob)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			jobHandle = m_modules.get_Item(0).ScheduleIntensityUpdateJob(jobHandle, weatherMaxGroupLightArray);
			foreach (LightStreamingModule module4 in m_modules)
			{
				module4.NotifyIntensitySync();
			}
		}
		m_intensityUpdateDirty = false;
		m_jobHandle = jobHandle;
	}

	public void CompleteAllRenderers()
	{
		if (m_jobHandle.Equals(default))
		{
			return;
		}
		m_jobHandle.Complete();
		m_jobHandle = default;
		MultiLightManager.GetInstance().Commit();
		foreach (LightStreamingModule module in m_modules)
		{
			module.OnJobCompleted();
		}
	}

	private LightStreamingModule FindModule(byte ownerId)
	{
		foreach (LightStreamingModule module in m_modules)
		{
			if (module.OwnerId() == ownerId)
			{
				return module;
			}
		}
		return m_blockStreamer;
	}

	private StreamingLightRenderer FindRenderer(byte ownerId)
	{
		return FindModule(ownerId).LightRenderer;
	}
}
