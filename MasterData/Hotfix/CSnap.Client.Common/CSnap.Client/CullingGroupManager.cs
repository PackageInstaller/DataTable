using System;
using System.Collections.Generic;
using CSnap.Core;
using Newtonsoft.Json;
using UnityEngine;

namespace CSnap.Client;

public class CullingGroupManager : MonoSingleton<CullingGroupManager>
{
	[Serializable]
	public struct CullingGroupConfig
	{
		public float[] distances;

		public int maxRadiusUseDistanceLOD;

		public float[] screenFillRatios;
	}

	private const string CONFIG_PATH = "Assets/GameRes/ConfigAsset/EntityCullingGroup/CullingGroupConfigs.json";

	private readonly Dictionary<CullingGroupType, int> _type2Index = new Dictionary<CullingGroupType, int>(4);

	private readonly List<CullingGroupWrapper> _cullingGroups = new List<CullingGroupWrapper>(4);

	private readonly Dictionary<CullingGroupType, CullingGroupConfig> _configs = new Dictionary<CullingGroupType, CullingGroupConfig>(4);

	private ScreenCoverageLOD _screenCoverageLOD;

	protected override void Init()
	{
		TextAsset textAsset = AssetFacadeAdapter.LoadAsset<TextAsset>("Assets/GameRes/ConfigAsset/EntityCullingGroup/CullingGroupConfigs.json");
		if (textAsset != null)
		{
			bool flag = false;
			Dictionary<string, CullingGroupConfig>? dictionary = JsonConvert.DeserializeObject<Dictionary<string, CullingGroupConfig>>(textAsset.text);
			if (dictionary.TryGetValue("entity", out var value))
			{
				_configs.Add(CullingGroupType.Entity, value);
				CreateCullingGroup(CullingGroupType.Entity, value.distances);
				if (value.maxRadiusUseDistanceLOD > 0)
				{
					flag = true;
				}
			}
			if (dictionary.TryGetValue("hud", out var value2))
			{
				_configs.Add(CullingGroupType.HUD, value2);
				CreateCullingGroup(CullingGroupType.HUD, value2.distances);
				if (value.maxRadiusUseDistanceLOD > 0)
				{
					flag = true;
				}
			}
			if (dictionary.TryGetValue("vfx", out var value3))
			{
				_configs.Add(CullingGroupType.VFX, value3);
				CreateCullingGroup(CullingGroupType.VFX, value3.distances);
				if (value.maxRadiusUseDistanceLOD > 0)
				{
					flag = true;
				}
			}
			if (flag)
			{
				_screenCoverageLOD = new ScreenCoverageLOD(_configs);
			}
		}
		Application.quitting += OnApplicationQuitting;
	}

	private void OnApplicationQuitting()
	{
		Application.quitting -= OnApplicationQuitting;
		Dispose();
	}

	private new void OnDestroy()
	{
		Dispose();
	}

	protected override void Dispose()
	{
		if (_cullingGroups != null)
		{
			foreach (CullingGroupWrapper cullingGroup in _cullingGroups)
			{
				cullingGroup?.Dispose();
			}
			_cullingGroups.Clear();
			_type2Index.Clear();
		}
		if (_screenCoverageLOD != null)
		{
			_screenCoverageLOD.Dispose();
			_screenCoverageLOD = null;
		}
	}

	private void Update()
	{
		OnTick();
	}

	private void OnTick()
	{
		foreach (CullingGroupWrapper cullingGroup in _cullingGroups)
		{
			cullingGroup.UpdateElements();
		}
		_screenCoverageLOD?.OnUpdate();
	}

	private void CreateCullingGroup(CullingGroupType type, float[] distanceLODs, int capacity = 256)
	{
		if (distanceLODs != null && distanceLODs.Length != 0 && !_type2Index.TryGetValue(type, out var value))
		{
			CullingGroupWrapper item = new CullingGroupWrapper(type, distanceLODs, capacity);
			_cullingGroups.Add(item);
			value = _cullingGroups.Count - 1;
			_type2Index.Add(type, value);
		}
	}

	public CullingGroupWrapper GetCullingGroup(CullingGroupType type)
	{
		if (_type2Index.TryGetValue(type, out var value))
		{
			return _cullingGroups.get_Item(value);
		}
		return null;
	}

	public void SetupCullingGroup(CullingGroupType type, Camera targetCamera, Transform transform)
	{
		GetCullingGroup(type)?.SetUp(targetCamera, transform);
	}

	public void SetupCullingGroup(CullingGroupType type, Camera targetCamera, Vector3 point)
	{
		GetCullingGroup(type)?.SetUp(targetCamera, point);
	}

	public void TearDownCullingGroup(CullingGroupType type)
	{
		GetCullingGroup(type)?.TearDown();
	}

	public void AddElement(ICullingGroup element)
	{
		if (!MonoSingleton<CullingGroupManager>.m_HasInit || !_configs.TryGetValue(element.CullingGroupType, out var value))
		{
			return;
		}
		if (value.maxRadiusUseDistanceLOD > 0)
		{
			if (element.BoundingSphereRadius <= (float)value.maxRadiusUseDistanceLOD)
			{
				GetCullingGroup(element.CullingGroupType)?.AddElement(element);
			}
			else
			{
				_screenCoverageLOD?.AddElement(element);
			}
		}
		else
		{
			GetCullingGroup(element.CullingGroupType)?.AddElement(element);
		}
	}

	public void RemoveElement(CullingGroupType cullingGroupType, int elementId)
	{
		if (MonoSingleton<CullingGroupManager>.m_HasInit)
		{
			if (_screenCoverageLOD != null && _screenCoverageLOD.HasElement(elementId))
			{
				_screenCoverageLOD.RemoveElement(elementId);
			}
			else
			{
				GetCullingGroup(cullingGroupType)?.RemoveElement(elementId);
			}
		}
	}

	public ICullingGroup GetElement(CullingGroupType type, int index)
	{
		return GetCullingGroup(type)?.GetElement(index);
	}

	public int QueryIndices(CullingGroupType type, bool visible, int distanceIndex, int[] result)
	{
		return GetCullingGroup(type)?.QueryIndices(visible, distanceIndex, result) ?? 0;
	}
}
