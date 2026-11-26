using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Modules.BigWorld.Core.Effect;

[DisallowMultipleComponent]
public class EffectStateSwitcher : MonoBehaviour
{
	public enum EffectState
	{
		A,
		B
	}

	[Serializable]
	public class TransformSnapshot
	{
		public Vector3 localPosition;

		public Vector3 localEulerAngles;

		public Vector3 localScale = Vector3.one;
	}

	[Serializable]
	public class ParticleSnapshot
	{
		public float emissionRateOverTime;

		public float shapeLength;

		public bool hasShapeLength;
	}

	[Serializable]
	public class PartConfig
	{
		public string name;

		public Transform target;

		public ParticleSystem particle;

		public bool applyTransform = true;

		public bool applyParticle = true;
	}

	[Serializable]
	public class PartSnapshot
	{
		public TransformSnapshot transform = new TransformSnapshot();

		public ParticleSnapshot particle = new ParticleSnapshot();
	}

	[Serializable]
	public class StateData
	{
		public TransformSnapshot rootTransform = new TransformSnapshot();

		public bool applyRootTransform = true;

		public List<PartSnapshot> parts = new List<PartSnapshot>();
	}

	[SerializeField]
	private List<PartConfig> _parts = new List<PartConfig>();

	[SerializeField]
	private StateData _stateA = new StateData();

	[SerializeField]
	private StateData _stateB = new StateData();

	[NonSerialized]
	private EffectState _currentStateDisplay;

	public EffectState CurrentState
	{
		get
		{
			return _currentStateDisplay;
		}
		private set
		{
			_currentStateDisplay = value;
		}
	}

	public IReadOnlyList<PartConfig> Parts => _parts;

	private void Awake()
	{
		if (_parts == null || _parts.Count == 0)
		{
			CollectParts();
		}
	}

	[ContextMenu("收集子部位")]
	public void CollectParts()
	{
		Dictionary<Transform, PartConfig> dictionary = new Dictionary<Transform, PartConfig>();
		foreach (PartConfig part in _parts)
		{
			if (part != null && part.target != null && !dictionary.ContainsKey(part.target))
			{
				dictionary.Add(part.target, part);
			}
		}
		List<PartConfig> list = new List<PartConfig>();
		ParticleSystem[] componentsInChildren = GetComponentsInChildren<ParticleSystem>(includeInactive: true);
		foreach (ParticleSystem particleSystem in componentsInChildren)
		{
			Transform transform = particleSystem.transform;
			if (dictionary.TryGetValue(transform, out var value))
			{
				if (value.particle == null)
				{
					value.particle = particleSystem;
				}
				list.Add(value);
				dictionary.Remove(transform);
			}
			else
			{
				list.Add(new PartConfig
				{
					name = particleSystem.name,
					target = transform,
					particle = particleSystem,
					applyTransform = true,
					applyParticle = true
				});
			}
		}
		foreach (KeyValuePair<Transform, PartConfig> item in dictionary)
		{
			list.Add(item.Value);
		}
		_parts = list;
	}

	[ContextMenu("状态A/采集当前场景为状态A")]
	public void CaptureAsStateA()
	{
		CaptureCurrent(_stateA);
	}

	[ContextMenu("状态A/应用状态A到场景")]
	public void ApplyStateA()
	{
		SwitchTo(EffectState.A, force: true);
	}

	[ContextMenu("状态B/采集当前场景为状态B")]
	public void CaptureAsStateB()
	{
		CaptureCurrent(_stateB);
	}

	[ContextMenu("状态B/应用状态B到场景")]
	public void ApplyStateB()
	{
		SwitchTo(EffectState.B, force: true);
	}

	public void SwitchTo(EffectState state, bool force = false)
	{
		if (force || state != CurrentState)
		{
			ApplyState((state == EffectState.A) ? _stateA : _stateB);
			CurrentState = state;
		}
	}

	public void LerpStates(float t)
	{
		if (_stateA == null || _stateB == null)
		{
			return;
		}
		if (_stateA.applyRootTransform || _stateB.applyRootTransform)
		{
			LerpTransform(transform, _stateB.rootTransform, _stateA.rootTransform, t);
		}
		int num = Mathf.Min(_parts.Count, Mathf.Min(_stateA.parts.Count, _stateB.parts.Count));
		for (int i = 0; i < num; i++)
		{
			PartConfig partConfig = _parts.get_Item(i);
			if (partConfig == null)
			{
				continue;
			}
			PartSnapshot partSnapshot = _stateA.parts.get_Item(i);
			PartSnapshot partSnapshot2 = _stateB.parts.get_Item(i);
			if (partSnapshot != null && partSnapshot2 != null)
			{
				if (partConfig.applyTransform && partConfig.target != null)
				{
					LerpTransform(partConfig.target, partSnapshot2.transform, partSnapshot.transform, t);
				}
				if (partConfig.applyParticle && partConfig.particle != null)
				{
					LerpParticle(partConfig.particle, partSnapshot2.particle, partSnapshot.particle, t);
				}
			}
		}
	}

	private void CaptureCurrent(StateData data)
	{
		if (_parts == null || _parts.Count == 0)
		{
			CollectParts();
		}
		CaptureTransform(transform, data.rootTransform);
		data.parts.Clear();
		for (int i = 0; i < _parts.Count; i++)
		{
			PartConfig partConfig = _parts.get_Item(i);
			PartSnapshot partSnapshot = new PartSnapshot();
			if (partConfig != null)
			{
				if (partConfig.target != null)
				{
					CaptureTransform(partConfig.target, partSnapshot.transform);
				}
				if (partConfig.particle != null)
				{
					CaptureParticle(partConfig.particle, partSnapshot.particle);
				}
			}
			data.parts.Add(partSnapshot);
		}
	}

	private static void CaptureTransform(Transform t, TransformSnapshot snap)
	{
		snap.localScale = t.localScale;
	}

	private static void CaptureParticle(ParticleSystem ps, ParticleSnapshot snap)
	{
		snap.emissionRateOverTime = ps.emission.rateOverTime.constant;
		ParticleSystem.ShapeModule shape = ps.shape;
		snap.hasShapeLength = ShapeHasLength(shape.shapeType);
		snap.shapeLength = (snap.hasShapeLength ? shape.length : 0f);
	}

	private void ApplyState(StateData data)
	{
		if (data == null)
		{
			return;
		}
		if (data.applyRootTransform)
		{
			ApplyTransform(transform, data.rootTransform);
		}
		int num = Mathf.Min(_parts.Count, data.parts.Count);
		for (int i = 0; i < num; i++)
		{
			PartConfig partConfig = _parts.get_Item(i);
			PartSnapshot partSnapshot = data.parts.get_Item(i);
			if (partConfig != null && partSnapshot != null)
			{
				if (partConfig.applyTransform && partConfig.target != null)
				{
					ApplyTransform(partConfig.target, partSnapshot.transform);
				}
				if (partConfig.applyParticle && partConfig.particle != null)
				{
					ApplyParticle(partConfig.particle, partSnapshot.particle);
				}
			}
		}
	}

	private static void ApplyTransform(Transform t, TransformSnapshot snap)
	{
		t.localScale = snap.localScale;
	}

	private static void ApplyParticle(ParticleSystem ps, ParticleSnapshot snap)
	{
		ParticleSystem.EmissionModule emission = ps.emission;
		ParticleSystem.MinMaxCurve rateOverTime = emission.rateOverTime;
		rateOverTime.constant = snap.emissionRateOverTime;
		emission.rateOverTime = rateOverTime;
		if (snap.hasShapeLength)
		{
			ParticleSystem.ShapeModule shape = ps.shape;
			if (ShapeHasLength(shape.shapeType))
			{
				shape.length = snap.shapeLength;
			}
		}
	}

	private static bool ShapeHasLength(ParticleSystemShapeType type)
	{
		if (type == ParticleSystemShapeType.Cone || type == ParticleSystemShapeType.ConeVolume)
		{
			return true;
		}
		return false;
	}

	private static void LerpTransform(Transform t, TransformSnapshot a, TransformSnapshot b, float lerp)
	{
		t.localScale = Vector3.LerpUnclamped(a.localScale, b.localScale, lerp);
	}

	private static void LerpParticle(ParticleSystem ps, ParticleSnapshot a, ParticleSnapshot b, float lerp)
	{
		ParticleSystem.EmissionModule emission = ps.emission;
		ParticleSystem.MinMaxCurve rateOverTime = emission.rateOverTime;
		rateOverTime.constant = Mathf.LerpUnclamped(a.emissionRateOverTime, b.emissionRateOverTime, lerp);
		emission.rateOverTime = rateOverTime;
		if (a.hasShapeLength && b.hasShapeLength)
		{
			ParticleSystem.ShapeModule shape = ps.shape;
			if (ShapeHasLength(shape.shapeType))
			{
				shape.length = Mathf.LerpUnclamped(a.shapeLength, b.shapeLength, lerp);
			}
		}
	}
}
