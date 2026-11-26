using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Lens.Framework.UI;

public class LGraphicStencilSetter : LGraphicMaterialSetterBase
{
	[SerializeField]
	[Range(0f, 255f)]
	private int m_StencilValue;

	[SerializeField]
	[Range(0f, 255f)]
	private int m_StencilReadMask = 255;

	[SerializeField]
	[Range(0f, 255f)]
	private int m_StencilWriteMask = 255;

	[SerializeField]
	private StencilOp m_StencilOperation;

	[SerializeField]
	private CompareFunction m_StencilComparision = CompareFunction.Equal;

	public int StencilValue
	{
		get
		{
			return m_StencilValue;
		}
		set
		{
			value = math.clamp(value, 0, 255);
			if (m_StencilValue != value)
			{
				m_StencilValue = value;
				SetMaterialDirty();
			}
		}
	}

	public int StencilReadMask
	{
		get
		{
			return m_StencilReadMask;
		}
		set
		{
			value = math.clamp(value, 0, 255);
			if (m_StencilReadMask != value)
			{
				m_StencilReadMask = value;
				SetMaterialDirty();
			}
		}
	}

	public int StencilWriteMask
	{
		get
		{
			return m_StencilWriteMask;
		}
		set
		{
			value = math.clamp(value, 0, 255);
			if (m_StencilWriteMask != value)
			{
				m_StencilWriteMask = value;
				SetMaterialDirty();
			}
		}
	}

	public StencilOp StencilOperation
	{
		get
		{
			return m_StencilOperation;
		}
		set
		{
			if (m_StencilOperation != value)
			{
				m_StencilOperation = value;
				SetMaterialDirty();
			}
		}
	}

	public CompareFunction StencilComparision
	{
		get
		{
			return m_StencilComparision;
		}
		set
		{
			if (m_StencilComparision != value)
			{
				m_StencilComparision = value;
				SetMaterialDirty();
			}
		}
	}

	public override Material CreateModifiedMaterial(Material baseMaterial)
	{
		if (m_StencilValue <= 0)
		{
			return baseMaterial;
		}
		return StencilMaterial.Add(baseMaterial, m_StencilValue, m_StencilOperation, m_StencilComparision, ColorWriteMask.All, m_StencilReadMask, m_StencilWriteMask);
	}

	public override void ReleaseModifiedMaterial(Material baseMaterial)
	{
		StencilMaterial.Remove(baseMaterial);
	}

	public void SetStencil(int stencilValue, int stencilReadMask, int stencilWriteMask, StencilOp operation, CompareFunction comparision)
	{
		m_StencilValue = stencilValue;
		m_StencilReadMask = math.clamp(stencilReadMask, 0, 255);
		m_StencilWriteMask = math.clamp(stencilWriteMask, 0, 255);
		m_StencilOperation = operation;
		m_StencilComparision = comparision;
		SetMaterialDirty();
	}
}
