using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Rendering;
using UnityEngine;
using UnityEngine.Playables;

namespace IQIGame.Onigao.GamePlay;

internal sealed class CelPointLightBinding : IDisposable
{
	public struct LightState
	{
		public Gradient Gradient;

		public Color NearColor;

		public Color FarColor;

		public float Intensity;

		public float Range;

		public Vector2 SmoothRange;

		public Vector3 Position;

		public Quaternion LocalRotation;
	}

	private static readonly Dictionary<(PlayableGraph Graph, CelLight Light), CelPointLightBinding> LightOwners = new Dictionary<(PlayableGraph, CelLight), CelPointLightBinding>();

	private readonly PlayableGraph _graph;

	private readonly PlayableDirector _director;

	private readonly CelPointLightTrack _track;

	private readonly GradientColorKey[] _colorKeys = new GradientColorKey[2];

	private readonly GradientAlphaKey[] _alphaKeys = new GradientAlphaKey[2];

	private UnitEffectClip _sourceEffect;

	private CelPointLightSource _source;

	private CelPointLightLifetime _lifetime;

	private GameObject _root;

	private CelLight _light;

	private string _boundPath;

	private LightState _original;

	private UnityEngine.Object _previewBinding;

	private Gradient _animatedGradient;

	private bool _hasSnapshot;

	private bool _positionWritten;

	private bool _rotationWritten;

	private bool _disposed;

	private string _lastError;

	public LightState Original => _original;

	public CelPointLightBinding(PlayableGraph graph, PlayableDirector director, CelPointLightTrack track)
	{
		if (!graph.IsValid())
		{
			throw new ArgumentException("点光绑定需要有效的 PlayableGraph。", "graph");
		}
		_graph = graph;
		_director = director;
		_track = track;
	}

	public bool TryBind(object playerData)
	{
		if (_disposed || _track == null)
		{
			return false;
		}
		if (_sourceEffect != _track.SourceEffect)
		{
			Release();
			_sourceEffect = _track.SourceEffect;
			_source = ((_sourceEffect != null) ? new CelPointLightSource(_graph, _sourceEffect) : null);
		}
		if (_hasSnapshot && _boundPath != _track.LightPath)
		{
			Release();
		}
		if (_source != null && _source.TryGetRoot(out var root) && root != null && root.activeInHierarchy)
		{
			if (_hasSnapshot && _root == root && _light != null && _light.type == CelLight.LightType.Point)
			{
				return true;
			}
			Release();
			if (!CelPointLightTrack.TryResolveLight(root, _track.LightPath, out var light, out var error))
			{
				ReportError(error);
				return false;
			}
			return TakeTarget(root, light);
		}
		if (_hasSnapshot && (object)_root != null)
		{
			Release();
		}
		if (Application.isPlaying)
		{
			Release();
			if (_track.SourceEffect == null)
			{
				ReportError("未配置来源特效 Clip；场景拖拽绑定需要先采集为可在 Runtime 解析的关系");
			}
			return false;
		}
		CelLight celLight = ((_director != null) ? (_director.GetGenericBinding(_track) as CelLight) : (playerData as CelLight));
		if (celLight == null)
		{
			Release();
			return false;
		}
		if (_hasSnapshot && _light == celLight && _light.type == CelLight.LightType.Point)
		{
			return true;
		}
		Release();
		return TakeTarget(null, celLight);
	}

	private bool TakeTarget(GameObject root, CelLight light)
	{
		if (light.type != CelLight.LightType.Point)
		{
			ReportError("目标 [" + light.name + "] 是平行光，点光轨道拒绝控制");
			return false;
		}
		if (light.color == null)
		{
			ReportError("点光 [" + light.name + "] 缺少 Gradient 颜色配置");
			return false;
		}
		if (!TryAcquireLight(light))
		{
			ReportError("点光 [" + light.name + "] 同时被其它点光轨道控制，请把混合片段放在同一轨道");
			return false;
		}
		_root = root;
		_light = light;
		_boundPath = _track.LightPath;
		_original = new LightState
		{
			Gradient = light.color,
			NearColor = light.color.Evaluate(0f),
			FarColor = light.color.Evaluate(1f),
			Intensity = light.intensity,
			Range = light.range,
			SmoothRange = light.smoothRange,
			Position = light.transform.localPosition,
			LocalRotation = light.transform.localRotation
		};
		_animatedGradient = new Gradient();
		_hasSnapshot = true;
		if (Application.isPlaying && root != null)
		{
			_lifetime = root.GetComponent<CelPointLightLifetime>();
			if (_lifetime == null)
			{
				_lifetime = root.AddComponent<CelPointLightLifetime>();
				_lifetime.hideFlags = HideFlags.DontSave | HideFlags.HideInInspector;
			}
			_lifetime.AddBinding(this);
		}
		if (_director != null)
		{
			_previewBinding = (Application.isPlaying ? null : _director.GetGenericBinding(_track));
			_director.SetGenericBinding(_track, light);
		}
		return true;
	}

	public void Apply(Color nearColor, Color farColor, float intensity, float range, Vector2 smoothRange, Vector3 position, bool animatePosition, Quaternion rotation, bool animateRotation)
	{
		if (!_hasSnapshot)
		{
			return;
		}
		if (_light == null || _light.type != CelLight.LightType.Point)
		{
			Release();
			return;
		}
		_colorKeys[0] = new GradientColorKey(nearColor, 0f);
		_colorKeys[1] = new GradientColorKey(farColor, 1f);
		_alphaKeys[0] = new GradientAlphaKey(nearColor.a, 0f);
		_alphaKeys[1] = new GradientAlphaKey(farColor.a, 1f);
		_animatedGradient.SetKeys(_colorKeys, _alphaKeys);
		_light.color = _animatedGradient;
		_light.intensity = intensity;
		_light.range = range;
		_light.smoothRange = smoothRange;
		if (animatePosition)
		{
			_light.transform.localPosition = position;
			_positionWritten = true;
		}
		else if (_positionWritten)
		{
			_light.transform.localPosition = _original.Position;
			_positionWritten = false;
		}
		if (animateRotation)
		{
			_light.transform.localRotation = rotation;
			_rotationWritten = true;
		}
		else if (_rotationWritten)
		{
			_light.transform.localRotation = _original.LocalRotation;
			_rotationWritten = false;
		}
	}

	private bool TryAcquireLight(CelLight light)
	{
		(PlayableGraph, CelLight) key = (_graph, light);
		if (LightOwners.TryGetValue(key, out var value))
		{
			return value == this;
		}
		LightOwners.Add(key, this);
		return true;
	}

	private void ReleaseLight(CelLight light)
	{
		if ((object)light != null)
		{
			(PlayableGraph, CelLight) key = (_graph, light);
			if (LightOwners.TryGetValue(key, out var value) && value == this)
			{
				LightOwners.Remove(key);
			}
		}
	}

	public void Release()
	{
		if (!_hasSnapshot)
		{
			return;
		}
		CelLight light = _light;
		LightState original = _original;
		bool positionWritten = _positionWritten;
		bool rotationWritten = _rotationWritten;
		UnityEngine.Object previewBinding = _previewBinding;
		CelPointLightLifetime lifetime = _lifetime;
		_hasSnapshot = false;
		_positionWritten = false;
		_rotationWritten = false;
		_light = null;
		_root = null;
		_boundPath = null;
		_previewBinding = null;
		_animatedGradient = null;
		_lifetime = null;
		if (lifetime != null)
		{
			lifetime.RemoveBinding(this);
		}
		try
		{
			if (light != null && light.type == CelLight.LightType.Point)
			{
				light.color = original.Gradient;
				light.intensity = original.Intensity;
				light.range = original.Range;
				light.smoothRange = original.SmoothRange;
				if (positionWritten)
				{
					light.transform.localPosition = original.Position;
				}
				if (rotationWritten)
				{
					light.transform.localRotation = original.LocalRotation;
				}
			}
			if (_director != null && _director.GetGenericBinding(_track) == light)
			{
				if (previewBinding != null)
				{
					_director.SetGenericBinding(_track, previewBinding);
				}
				else
				{
					_director.ClearGenericBinding(_track);
				}
			}
		}
		finally
		{
			ReleaseLight(light);
		}
	}

	public void ReportError(string message)
	{
		if (!(_lastError == message))
		{
			_lastError = message;
			LogGame.LogError("点光轨道 [" + _track.name + "] 绑定/采样失败：" + message);
		}
	}

	public void ClearError()
	{
		_lastError = null;
	}

	public void Dispose()
	{
		if (!_disposed)
		{
			_disposed = true;
			_source = null;
			_sourceEffect = null;
			Release();
		}
	}
}
