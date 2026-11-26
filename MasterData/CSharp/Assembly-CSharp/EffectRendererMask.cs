using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteAlways]
public class EffectRendererMask : MonoBehaviour
{
	public static int ShaderPropertyID_Stencil = Shader.PropertyToID("_Stencil");

	public static int ShaderPropertyID_StencilComp = Shader.PropertyToID("_StencilComp");

	public static int ShaderPropertyID_StencilOp = Shader.PropertyToID("_StencilOp");

	public static int ShaderPropertyID_StencilWriteMask = Shader.PropertyToID("_StencilWriteMask");

	public static int ShaderPropertyID_StencilReadMask = Shader.PropertyToID("_StencilReadMask");

	public static int ShaderPropertyID_ColorMask = Shader.PropertyToID("_ColorMask");

	public EffectMask Controller;

	private bool m_RenderersDirty = true;

	private List<Renderer> m_Renderers = new List<Renderer>();

	private static List<Renderer> s_TempList_Rdr = new List<Renderer>();

	private static MaterialPropertyBlock s_PropertyBlock;

	private int m_StencilID = 1;

	private StencilOp m_StencilOp = StencilOp.Replace;

	private CompareFunction m_CompareFunction = CompareFunction.Always;

	private int m_ColorWriteMask;

	private int m_ReadMask = 1;

	private int m_WriteMask = 1;

	private bool m_HasAppliedValues;

	public List<Renderer> Renderers
	{
		get
		{
			if (m_RenderersDirty)
			{
				CollectRenderersInChildren();
				m_RenderersDirty = false;
			}
			return m_Renderers;
		}
	}

	private void Awake()
	{
		CollectRenderersInChildren();
	}

	private void OnEnable()
	{
		if (Controller == null)
		{
			GetComponentInParent<EffectMask>();
		}
		if ((bool)Controller)
		{
			Controller.RegisterController(this);
		}
	}

	private void OnDisable()
	{
		if ((bool)Controller)
		{
			ResetValues();
			Controller.UnregisterController(this);
		}
	}

	private void OnTransformChildrenChanged()
	{
		SetRenderersDirty();
		if ((bool)Controller && Controller.isActiveAndEnabled)
		{
			ResetValues();
			CollectRenderersInChildren();
			ApplyValues();
		}
	}

	public void SetRenderersDirty()
	{
		m_RenderersDirty = true;
	}

	private void CollectRenderersInChildren()
	{
		m_Renderers.Clear();
		GetComponentsInChildren(includeInactive: true, s_TempList_Rdr);
		m_Renderers.AddRange(s_TempList_Rdr);
		s_TempList_Rdr.Clear();
	}

	public void ApplyValues()
	{
		if (s_PropertyBlock == null)
		{
			s_PropertyBlock = new MaterialPropertyBlock();
		}
		foreach (Renderer renderer in Renderers)
		{
			renderer.AZGetPropertyBlock("EffectRendererMask", s_PropertyBlock);
			s_PropertyBlock.SetFloat(ShaderPropertyID_Stencil, m_StencilID);
			s_PropertyBlock.SetFloat(ShaderPropertyID_StencilComp, (float)m_CompareFunction);
			s_PropertyBlock.SetFloat(ShaderPropertyID_StencilOp, (float)m_StencilOp);
			s_PropertyBlock.SetFloat(ShaderPropertyID_ColorMask, m_ColorWriteMask);
			s_PropertyBlock.SetFloat(ShaderPropertyID_StencilReadMask, m_ReadMask);
			s_PropertyBlock.SetFloat(ShaderPropertyID_StencilWriteMask, m_WriteMask);
			renderer.AZSetPropertyBlock("EffectRendererMask", s_PropertyBlock);
		}
		m_HasAppliedValues = true;
	}

	public void ResetValues()
	{
		if (s_PropertyBlock == null)
		{
			s_PropertyBlock = new MaterialPropertyBlock();
		}
		foreach (Renderer renderer in Renderers)
		{
			renderer.AZGetPropertyBlock("EffectRendererMask", s_PropertyBlock);
			s_PropertyBlock.SetFloat(ShaderPropertyID_Stencil, 0f);
			s_PropertyBlock.SetFloat(ShaderPropertyID_StencilComp, 0f);
			s_PropertyBlock.SetFloat(ShaderPropertyID_StencilOp, 0f);
			s_PropertyBlock.SetFloat(ShaderPropertyID_ColorMask, 0f);
			s_PropertyBlock.SetFloat(ShaderPropertyID_StencilReadMask, 255f);
			s_PropertyBlock.SetFloat(ShaderPropertyID_StencilWriteMask, 255f);
			renderer.AZSetPropertyBlock("EffectRendererMask", s_PropertyBlock);
		}
		m_HasAppliedValues = false;
	}

	public void ReapplyPropertyBlockValues()
	{
		if (isActiveAndEnabled && m_HasAppliedValues)
		{
			ApplyValues();
		}
	}

	public void SetMaskValue(int stencilID = 1, StencilOp operation = StencilOp.Replace, CompareFunction compareFunction = CompareFunction.Always, int colorWriteMask = 0, int readMask = 1, int writeMask = 1)
	{
		m_StencilID = stencilID;
		m_StencilOp = operation;
		m_ColorWriteMask = colorWriteMask;
		m_ReadMask = readMask;
		m_WriteMask = writeMask;
		m_CompareFunction = compareFunction;
	}
}
