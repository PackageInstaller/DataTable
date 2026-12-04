using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace IQIGame.Onigao.GamePlay;

[ExecuteAlways]
public class ExArcRegion : ExArcRegionBase
{
	[SerializeField]
	private Transform _centreDot;

	[SerializeField]
	private Transform _leftSide;

	[SerializeField]
	private Transform _rightSide;

	[SerializeField]
	private Transform _centre;

	[SerializeField]
	[Range(0f, 1f)]
	[FormerlySerializedAs("_progress")]
	private float _fillProgress;

	[SerializeField]
	[Min(0f)]
	private float _innerRadius;

	[SerializeField]
	private MeshRenderer[] _maskedCentres;

	private static readonly int ArcShaderID = Shader.PropertyToID("_Arc");

	private static readonly int AngleShaderID = Shader.PropertyToID("_Angle");

	private static readonly int ProgressShaderID = Shader.PropertyToID("_Progress");

	private static readonly int InnerRadiusShaderID = Shader.PropertyToID("_InnerRadius");

	private float _curArc;

	public float lerp = 0.2f;

	public float FillProgress
	{
		get
		{
			return _fillProgress;
		}
		set
		{
			_fillProgress = Mathf.Clamp01(value);
		}
	}

	public float InnerRadius
	{
		get
		{
			return _innerRadius;
		}
		set
		{
			_innerRadius = Mathf.Max(0f, value);
		}
	}

	public override float LeftAngle => Angle + transform.eulerAngles.y - _curArc / 2f;

	public override float RightAngle => Angle + transform.eulerAngles.y + _curArc / 2f;

	private Dictionary<Renderer, MaterialPropertyBlock> _matProperties { get; set; } = new Dictionary<Renderer, MaterialPropertyBlock>();

	private void OnEnable()
	{
		_curArc = 0f;
	}

	private void Update()
	{
		if (!(_centreDot == null) && !(_leftSide == null) && !(_rightSide == null) && !(_centre == null))
		{
			_centreDot.gameObject.SetActive(_innerRadius <= 0f);
			_centreDot.localPosition = Vector3.up * 0.01f;
			_centreDot.localScale = Radius * Vector3.one * 0.3f;
			_centre.localPosition = Vector3.zero;
			_centre.localScale = Radius * 2f * Vector3.one;
			Vector3 localEulerAngles = _leftSide.localEulerAngles;
			float num = LeftAngle - transform.eulerAngles.y;
			_leftSide.localEulerAngles = new Vector3(localEulerAngles.x, num, localEulerAngles.z);
			_leftSide.localPosition = Vector3.up * 0.01f + new Vector3(Mathf.Sin(num * ((float)Math.PI / 180f)), 0f, Mathf.Cos(num * ((float)Math.PI / 180f))) * _innerRadius;
			_leftSide.localScale = Mathf.Max(0f, Radius - _innerRadius) * (Vector3.one * 1.2f);
			localEulerAngles = _rightSide.localEulerAngles;
			float num2 = RightAngle - transform.eulerAngles.y;
			_rightSide.localEulerAngles = new Vector3(localEulerAngles.x, num2, localEulerAngles.z);
			_rightSide.localPosition = Vector3.up * 0.01f + new Vector3(Mathf.Sin(num2 * ((float)Math.PI / 180f)), 0f, Mathf.Cos(num2 * ((float)Math.PI / 180f))) * _innerRadius;
			_rightSide.localScale = Mathf.Max(0f, Radius - _innerRadius) * (Vector3.one * 1.2f);
			for (int i = 0; i < _maskedCentres.Length; i++)
			{
				MeshRenderer meshRenderer = _maskedCentres[i];
				MaterialPropertyBlock materialBlock = GetMaterialBlock(meshRenderer);
				materialBlock.SetFloat(ArcShaderID, 1f - _curArc / 360f);
				materialBlock.SetFloat(AngleShaderID, Mathf.Repeat((Angle - 90f) % 360f, 360f) / 360f);
				materialBlock.SetFloat(ProgressShaderID, Mathf.Clamp01(_fillProgress));
				materialBlock.SetFloat(InnerRadiusShaderID, (Radius > 0f) ? Mathf.Clamp01(_innerRadius / Radius) : 0f);
				meshRenderer.SetPropertyBlock(materialBlock);
			}
			if (Math.Abs(_curArc - Arc) > 1f)
			{
				_curArc = Mathf.Lerp(_curArc, Arc, lerp);
			}
			else
			{
				_curArc = Arc;
			}
		}
	}

	private MaterialPropertyBlock GetMaterialBlock(Renderer render)
	{
		if (_matProperties.TryGetValue(render, out var value))
		{
			return value;
		}
		value = new MaterialPropertyBlock();
		render.GetPropertyBlock(value);
		_matProperties.set_Item(render, value);
		return value;
	}
}
