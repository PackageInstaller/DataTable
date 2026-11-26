using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace VirtualTexture;

public class VTManager
{
	private static VTManager s_inst;

	private HashSet<VTObject> _vtSet = new HashSet<VTObject>();

	private List<VTObject> _vts = new List<VTObject>();

	private bool _featureInitialized;

	public static VTManager Inst
	{
		get
		{
			if (s_inst == null)
			{
				s_inst = new VTManager();
			}
			return s_inst;
		}
	}

	public static bool IsValid
	{
		get
		{
			if (s_inst != null)
			{
				return s_inst._vts.Count > 0;
			}
			return false;
		}
	}

	public uint Regist(VTObject obj)
	{
		EnsureFeatureInitialized();
		if (_vts.Count >= 16)
		{
			Debug.LogError($"{Time.frameCount} shader feedback 数据目前只支持4位，最多使用16张vt");
			return uint.MaxValue;
		}
		if (_vtSet.Add(obj))
		{
			_vts.Add(obj);
			return (uint)(_vts.Count - 1);
		}
		return (uint)_vts.IndexOf(obj);
	}

	public void EnsureFeatureInitialized()
	{
		if (_featureInitialized)
		{
			return;
		}
		if (VTFinalizerFeature.IsInitialized)
		{
			_featureInitialized = true;
			return;
		}
		UniversalRenderPipelineAsset asset = UniversalRenderPipeline.asset;
		if (asset != null)
		{
			ScriptableRenderer scriptableRenderer = asset.scriptableRenderer;
			if (scriptableRenderer != null)
			{
				VTFinalizerFeature.TryAddToRenderer(scriptableRenderer);
				_featureInitialized = VTFinalizerFeature.IsInitialized;
				_ = _featureInitialized;
			}
		}
	}

	public void UnRegist(VTObject obj)
	{
		if (_vtSet.Remove(obj))
		{
			_vts.Remove(obj);
		}
	}

	public void ProcessFeedback(uint4 data)
	{
	}
}
