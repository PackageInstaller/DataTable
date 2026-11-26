using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Azur;

namespace Rendering.Debugging;

public static class URenderDebug
{
	private static int m_DefaultRendererIndex;

	private static bool m_Initialized;

	public static ScriptableRendererData[] rendererDataList { get; private set; }

	private static bool Valid
	{
		get
		{
			if (m_Initialized)
			{
				ScriptableRendererData[] array = rendererDataList;
				if (array != null)
				{
					return array.Length > 0;
				}
				return false;
			}
			m_Initialized = true;
			RenderPipelineAsset renderPipelineAsset = GraphicsSettings.renderPipelineAsset;
			if (renderPipelineAsset == null || !(renderPipelineAsset is UniversalRenderPipelineAsset targetObject))
			{
				return Valid;
			}
			rendererDataList = UReflection.GetFieldValue<ScriptableRendererData[]>(targetObject, "m_RendererDataList", BindingFlags.Instance | BindingFlags.NonPublic);
			m_DefaultRendererIndex = UReflection.GetFieldValue<int>(targetObject, "m_DefaultRendererIndex");
			return Valid;
		}
	}

	public static ScriptableRenderer GetScriptableRenderer(Camera _camera)
	{
		UniversalAdditionalCameraData universalAdditionalCameraData = _camera.GetUniversalAdditionalCameraData();
		if (!(universalAdditionalCameraData != null))
		{
			return null;
		}
		return universalAdditionalCameraData.scriptableRenderer as UniversalRenderer;
	}

	public static ScriptableRendererData GetScriptableRendererData(int _index)
	{
		if (!Valid)
		{
			return null;
		}
		int num = ((_index == -1) ? m_DefaultRendererIndex : _index);
		if (num < 0 || num >= rendererDataList.Length)
		{
			Debug.LogError($"[URenderDebug] Unable to access Invalid Renderer Index {num}");
			return null;
		}
		return rendererDataList[num];
	}

	public static ScriptableRendererData GetScriptableRendererData(Camera _camera)
	{
		if (!Valid)
		{
			return null;
		}
		return GetScriptableRendererData(UReflection.GetFieldValue<int>(_camera.GetUniversalAdditionalCameraData(), "m_RendererIndex"));
	}

	private static IEnumerable<ScriptableRendererFeature> GetAllFeatures(string _typeName)
	{
		if (!Valid)
		{
			yield break;
		}
		ScriptableRendererData[] array = rendererDataList;
		foreach (ScriptableRendererData scriptableRendererData in array)
		{
			if (scriptableRendererData == null || scriptableRendererData.rendererFeatures == null)
			{
				continue;
			}
			foreach (ScriptableRendererFeature feature in GetFeatures(scriptableRendererData, _typeName))
			{
				yield return feature;
			}
		}
	}

	private static IEnumerable<ScriptableRendererFeature> GetFeatures(ScriptableRendererData rendererData, string _typeName)
	{
		for (int i = rendererData.rendererFeatures.Count - 1; i >= 0; i--)
		{
			ScriptableRendererFeature scriptableRendererFeature = rendererData.rendererFeatures.get_Item(i);
			if (scriptableRendererFeature == null)
			{
				Debug.LogError($"Null Feature Found At {rendererData.name} : Index{i}");
			}
			else if (!(scriptableRendererFeature.GetType().Name != _typeName))
			{
				yield return scriptableRendererFeature;
			}
		}
	}

	public static bool SetAllFeatureActive(string _featureType, bool _active)
	{
		if (!Valid)
		{
			return false;
		}
		bool result = false;
		foreach (ScriptableRendererFeature allFeature in GetAllFeatures(_featureType))
		{
			result = true;
			allFeature.SetActive(_active);
		}
		return result;
	}

	public static bool SetFeatureActive(Camera _camera, string _featureName, bool _active)
	{
		if (!Valid)
		{
			return false;
		}
		bool result = false;
		foreach (ScriptableRendererFeature feature in GetFeatures(GetScriptableRendererData(_camera), _featureName))
		{
			result = true;
			feature.SetActive(_active);
		}
		return result;
	}

	public static bool SetFeatureActive<T>(Camera _camera, bool _active)
	{
		return SetFeatureActive(_camera, typeof(T).Name, _active);
	}

	public static bool GetFeatureActive(ScriptableRendererData _data, string _featureName)
	{
		if (!Valid)
		{
			return false;
		}
		using (IEnumerator<ScriptableRendererFeature> enumerator = GetFeatures(_data, _featureName).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				return enumerator.Current.isActive;
			}
		}
		return false;
	}

	public static bool GetFeatureActive<T>(ScriptableRendererData _data)
	{
		return GetFeatureActive(_data, typeof(T).Name);
	}

	public static bool GetFeatureActive<T>(Camera _camera)
	{
		return GetFeatureActive(_camera, typeof(T).Name);
	}

	public static bool GetFeatureActive(Camera _camera, string _featureName)
	{
		return GetFeatureActive(GetScriptableRendererData(_camera), _featureName);
	}

	public static T GetFeature<T>(Camera _camera) where T : ScriptableRendererFeature
	{
		if (!Valid)
		{
			return null;
		}
		using (IEnumerator<ScriptableRendererFeature> enumerator = GetFeatures(GetScriptableRendererData(_camera), "T").GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				return enumerator.Current as T;
			}
		}
		return null;
	}

	public static ScriptableRendererFeature GetFeature(Camera _camera, string _featureName)
	{
		if (!Valid)
		{
			return null;
		}
		using (IEnumerator<ScriptableRendererFeature> enumerator = GetFeatures(GetScriptableRendererData(_camera), _featureName).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				return enumerator.Current;
			}
		}
		return null;
	}
}
