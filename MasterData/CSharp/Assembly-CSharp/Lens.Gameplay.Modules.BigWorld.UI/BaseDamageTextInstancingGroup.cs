using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class BaseDamageTextInstancingGroup
{
	private DamageTextCompare m_compare = new DamageTextCompare();

	protected List<DamageText> m_data;

	protected const int CAPACITY = 256;

	protected Matrix4x4[] m_matrix;

	protected Vector4[] m_color1;

	protected Vector4[] m_color2;

	protected Vector4[] m_color3;

	protected float[] m_flashPercent;

	protected float[] m_alphaPercent;

	protected Vector4[] m_sweepColor;

	protected Vector4[] m_darkenColor;

	protected float[] m_sweepValue;

	protected float[] m_sweepWidth;

	protected float[] m_sweepInterval;

	protected MaterialPropertyBlock m_property;

	protected static readonly int s_flash = Shader.PropertyToID("_flash");

	protected static readonly int s_alpha = Shader.PropertyToID("_alpha");

	protected static readonly int s_stencil = Shader.PropertyToID("_Stencil");

	protected static readonly int s_sweepColor = Shader.PropertyToID("_SweepColor");

	protected static readonly int s_darkenColor = Shader.PropertyToID("_DarkenColor");

	protected static readonly int s_sweepWidth = Shader.PropertyToID("_SweepWidth");

	protected static readonly int s_sweepValue = Shader.PropertyToID("_SweepValue");

	protected static readonly int s_sweepInterval = Shader.PropertyToID("_SweepInter");

	protected static readonly int s_mainTextureUv = Shader.PropertyToID("_MainTex_UV");

	protected static readonly int s_color1 = Shader.PropertyToID("_color1");

	protected static readonly int s_color2 = Shader.PropertyToID("_color2");

	protected static readonly int s_color3 = Shader.PropertyToID("_color3");

	public Mesh mesh;

	public Material material;

	public virtual void Initialize(Mesh m, Material mat)
	{
		mesh = m;
		material = mat;
		m_data = new List<DamageText>(256);
		m_matrix = new Matrix4x4[1023];
		m_color1 = new Vector4[1023];
		m_color2 = new Vector4[1023];
		m_color3 = new Vector4[1023];
		m_flashPercent = new float[1023];
		m_alphaPercent = new float[1023];
		m_property = new MaterialPropertyBlock();
		m_sweepColor = new Vector4[1023];
		m_darkenColor = new Vector4[1023];
		m_sweepValue = new float[1023];
		m_sweepWidth = new float[1023];
		m_sweepInterval = new float[1023];
	}

	public virtual void Dispose()
	{
		m_matrix = new Matrix4x4[1024];
		m_flashPercent = null;
		m_alphaPercent = null;
		m_property = null;
		m_data.Clear();
	}

	public int GetTextCount()
	{
		return m_data.Count;
	}

	public void ClearDamage()
	{
		m_data.Clear();
	}

	public void AddDamageText(DamageText txt)
	{
		m_data.Add(txt);
	}

	public void Sort()
	{
		m_data.Sort(m_compare);
	}

	public virtual void Renderer(float deltaTime)
	{
	}
}
