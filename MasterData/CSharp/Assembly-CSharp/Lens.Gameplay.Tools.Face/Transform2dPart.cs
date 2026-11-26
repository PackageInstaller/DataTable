using System;
using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Lens.Gameplay.Tools.Face;

[Serializable]
public class Transform2dPart : BasePart
{
	protected static readonly int m_translateX = Shader.PropertyToID("_TranslateX");

	protected static readonly int m_translateY = Shader.PropertyToID("_TranslateY");

	protected static readonly int m_rotate = Shader.PropertyToID("_Rotate");

	protected static readonly int m_scaleTop = Shader.PropertyToID("_ScaleTop");

	protected static readonly int m_scaleBottom = Shader.PropertyToID("_ScaleBottom");

	protected static readonly int m_scaleLeft = Shader.PropertyToID("_ScaleLeft");

	protected static readonly int m_scaleRight = Shader.PropertyToID("_ScaleRight");

	protected static readonly int m_depthOffset = Shader.PropertyToID("_Offset");

	protected static readonly int m_tilingOffsetSwitch = Shader.PropertyToID("_TilingOffsetSwitch");

	private static readonly int m_transparency = Shader.PropertyToID("_Transparency");

	[Header("贴图Transform")]
	[Range(-0.5f, 0.5f)]
	public float translateX;

	[Range(-0.5f, 0.5f)]
	public float translateY;

	[Range(-180f, 180f)]
	public float rotate;

	[Range(0f, 2f)]
	public float scaleTop = 1f;

	[Range(0f, 2f)]
	public float scaleBottom = 1f;

	[Range(0f, 2f)]
	public float scaleLeft = 1f;

	[Range(0f, 2f)]
	public float scaleRight = 1f;

	[Range(-0.2f, 0f)]
	public float depthOffset = -0.05f;

	public bool tilingOffsetSwitch;

	[Header("脸颊透明")]
	[Range(0f, 1f)]
	public float transparency = 1f;

	public override void UpdatePart(string genus, string subgenus, string character, int overrideIndex = int.MinValue, bool overrideCommon = false)
	{
		base.UpdatePart(genus, subgenus, character, overrideIndex, overrideCommon);
		UpdateTransform2d();
	}

	protected void UpdateTransform2d()
	{
		if (Application.isPlaying)
		{
			m_partMat = m_renderer.MaterialGet("Transform2dPart");
			m_partMat.SetFloat(m_translateX, translateX);
			m_partMat.SetFloat(m_translateY, translateY);
			m_partMat.SetFloat(m_rotate, rotate);
			m_partMat.SetFloat(m_scaleTop, scaleTop);
			m_partMat.SetFloat(m_scaleBottom, scaleBottom);
			m_partMat.SetFloat(m_scaleLeft, scaleLeft);
			m_partMat.SetFloat(m_scaleRight, scaleRight);
			m_partMat.SetFloat(m_transparency, transparency);
			m_partMat.SetFloat(m_depthOffset, depthOffset);
			m_partMat.SetFloat(m_tilingOffsetSwitch, tilingOffsetSwitch ? 1 : 0);
		}
	}
}
