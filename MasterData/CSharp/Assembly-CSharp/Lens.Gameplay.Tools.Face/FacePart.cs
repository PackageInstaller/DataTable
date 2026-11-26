using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Lens.Gameplay.Tools.Face;

[ExecuteInEditMode]
public class FacePart : MonoBehaviour
{
	private static readonly int m_billboardRot = Shader.PropertyToID("_BillboardRot");

	private static readonly int m_faceGradient = Shader.PropertyToID("_FaceGradient");

	private static readonly int m_faceGradientColor = Shader.PropertyToID("_FaceGradientColor");

	private static readonly int m_faceGradientPow = Shader.PropertyToID("_FaceGradientPow");

	private static readonly int m_faceGradientOffset = Shader.PropertyToID("_FaceGradientOffset");

	private static readonly int m_faceFrontDir = Shader.PropertyToID("_FaceFrontDir");

	private static readonly int m_faceLeftDir = Shader.PropertyToID("_FaceLeftDir");

	private Renderer m_renderer;

	private Material m_material;

	[Header("黑脸属性")]
	[Range(0f, 1f)]
	public float faceGradient;

	public Color faceColor = Color.black;

	[Range(0f, 1f)]
	public float facePow = 1f;

	[Range(0f, 1f)]
	public float faceOffset = 1f;

	public Renderer Renderer
	{
		get
		{
			return m_renderer;
		}
		set
		{
			m_renderer = value;
			if (!m_renderer)
			{
				return;
			}
			Material[] array = m_renderer.MaterialsGet("FacePart");
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].name.Contains("face"))
				{
					m_material = array[i];
					break;
				}
			}
		}
	}

	public bool HasSetup
	{
		get
		{
			if (m_renderer != null)
			{
				return m_material != null;
			}
			return false;
		}
	}

	public void OnEnable()
	{
	}

	public void UpdateBlackFace()
	{
		if (Application.isPlaying)
		{
			m_material.SetFloat(m_faceGradient, faceGradient);
			m_material.SetColor(m_faceGradientColor, faceColor);
			m_material.SetFloat(m_faceGradientPow, facePow);
			m_material.SetFloat(m_faceGradientOffset, faceOffset);
		}
	}
}
