using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(DecalProjector))]
public class EffectDecalModifier_Legacy : MonoBehaviour
{
	[Serializable]
	public class PropAndCurve
	{
		public string name;

		public AnimationCurve curve;
	}

	public float time = 1f;

	public Gradient color;

	public bool linearColor;

	public PropAndCurve[] propCurves;

	private DecalProjector _decal;

	private Material _mat;

	private int[] nameIDs;

	private float _timeElapse;

	private void OnEnable()
	{
		Reset();
	}

	private void Update()
	{
		Sample(Time.deltaTime);
	}

	public void Sample(float deltaTime)
	{
		_timeElapse += deltaTime;
		if (!(_mat != null))
		{
			return;
		}
		for (int i = 0; i < propCurves.Length; i++)
		{
			if (i < propCurves.Length && propCurves[i].curve != null)
			{
				_mat.SetFloat(nameIDs[i], propCurves[i].curve.Evaluate(_timeElapse / time));
			}
		}
		Color color = this.color.Evaluate(_timeElapse / time);
		_mat.SetColor("_MainColor", linearColor ? color.linear : color);
	}

	public void Reset()
	{
		_decal = GetComponent<DecalProjector>();
		_mat = _decal.material;
		if (_mat != null)
		{
			Color color = this.color.Evaluate(0f);
			_mat.SetColor("_MainColor", linearColor ? color.linear : color);
			if (propCurves.Length != 0)
			{
				nameIDs = new int[propCurves.Length];
				for (int i = 0; i < propCurves.Length; i++)
				{
					nameIDs[i] = Shader.PropertyToID(propCurves[i].name);
					if (i < propCurves.Length && propCurves[i].curve != null)
					{
						_mat.SetFloat(nameIDs[i], propCurves[i].curve.Evaluate(0f));
					}
				}
			}
		}
		if (time <= 0f)
		{
			time = 1f;
		}
		_timeElapse = 0f;
	}
}
