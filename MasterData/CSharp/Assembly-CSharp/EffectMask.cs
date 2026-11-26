using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
[DisallowMultipleComponent]
public class EffectMask : Mask
{
	private List<EffectRendererMask> m_controllers = new List<EffectRendererMask>();

	[SerializeField]
	private bool m_UnmaskGraphic = true;

	[NonSerialized]
	private Graphic m_Graphic;

	[NonSerialized]
	private Material m_MaskMaterial;

	[NonSerialized]
	private Material m_UnmaskMaterial;

	public bool UnmaskGraphic
	{
		get
		{
			return m_UnmaskGraphic;
		}
		set
		{
			if (m_UnmaskGraphic == value)
			{
				return;
			}
			m_UnmaskGraphic = value;
			if (graphic != null)
			{
				graphic.canvasRenderer.hasPopInstruction = UnmaskGraphic;
				if (!UnmaskGraphic)
				{
					graphic.canvasRenderer.popMaterialCount = 0;
				}
				graphic.SetMaterialDirty();
			}
		}
	}

	public new Graphic graphic => m_Graphic ?? (m_Graphic = GetComponent<Graphic>());

	public void RegisterController(EffectRendererMask controller)
	{
		m_controllers.Add(controller);
		SetEffectMask();
	}

	public void UnregisterController(EffectRendererMask controller)
	{
		m_controllers.Remove(controller);
		controller.ResetValues();
	}

	public override bool MaskEnabled()
	{
		return IsActive();
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if (graphic != null)
		{
			graphic.canvasRenderer.hasPopInstruction = UnmaskGraphic;
			graphic.SetMaterialDirty();
			if (graphic is MaskableGraphic)
			{
				(graphic as MaskableGraphic).isMaskingGraphic = true;
			}
		}
		SetEffectMask();
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		if (graphic != null)
		{
			graphic.SetMaterialDirty();
			graphic.canvasRenderer.hasPopInstruction = false;
			graphic.canvasRenderer.popMaterialCount = 0;
			if (graphic is MaskableGraphic)
			{
				(graphic as MaskableGraphic).isMaskingGraphic = false;
			}
		}
		StencilMaterial.Remove(m_MaskMaterial);
		m_MaskMaterial = null;
		StencilMaterial.Remove(m_UnmaskMaterial);
		m_UnmaskMaterial = null;
		MaskUtilities.NotifyStencilStateChanged(this);
		ResetMaskValue();
	}

	public override bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
	{
		if (!isActiveAndEnabled)
		{
			return true;
		}
		return RectTransformUtility.RectangleContainsScreenPoint(rectTransform, sp, eventCamera);
	}

	public override Material GetModifiedMaterial(Material baseMaterial)
	{
		if (!MaskEnabled())
		{
			return baseMaterial;
		}
		Transform stopAfter = MaskUtilities.FindRootSortOverrideCanvas(transform);
		int stencilDepth = MaskUtilities.GetStencilDepth(transform, stopAfter);
		if (stencilDepth >= 8)
		{
			Debug.LogWarning("Attempting to use a stencil mask with depth > 8", gameObject);
			return baseMaterial;
		}
		int num = 1 << stencilDepth;
		if (num == 1)
		{
			Material maskMaterial = StencilMaterial.Add(baseMaterial, 1, StencilOp.Keep, CompareFunction.Disabled, (ColorWriteMask)0);
			StencilMaterial.Remove(m_MaskMaterial);
			m_MaskMaterial = maskMaterial;
			Material unmaskMaterial = StencilMaterial.Add(baseMaterial, 1, StencilOp.Zero, CompareFunction.Always, (ColorWriteMask)0);
			StencilMaterial.Remove(m_UnmaskMaterial);
			m_UnmaskMaterial = unmaskMaterial;
			if (UnmaskGraphic)
			{
				graphic.canvasRenderer.hasPopInstruction = true;
				graphic.canvasRenderer.popMaterialCount = 1;
				graphic.canvasRenderer.SetPopMaterial(m_UnmaskMaterial, 0);
			}
			else
			{
				graphic.canvasRenderer.hasPopInstruction = false;
				graphic.canvasRenderer.popMaterialCount = 0;
			}
			return m_MaskMaterial;
		}
		Material maskMaterial2 = StencilMaterial.Add(baseMaterial, num | (num - 1), StencilOp.Keep, CompareFunction.Disabled, (ColorWriteMask)0);
		StencilMaterial.Remove(m_MaskMaterial);
		m_MaskMaterial = maskMaterial2;
		Material unmaskMaterial2 = StencilMaterial.Add(baseMaterial, num - 1, StencilOp.Replace, CompareFunction.Equal, (ColorWriteMask)0, num - 1, num | (num - 1));
		StencilMaterial.Remove(m_UnmaskMaterial);
		m_UnmaskMaterial = unmaskMaterial2;
		if (UnmaskGraphic)
		{
			graphic.canvasRenderer.hasPopInstruction = true;
			graphic.canvasRenderer.popMaterialCount = 1;
			graphic.canvasRenderer.SetPopMaterial(m_UnmaskMaterial, 0);
		}
		else
		{
			graphic.canvasRenderer.hasPopInstruction = false;
			graphic.canvasRenderer.popMaterialCount = 0;
		}
		return m_MaskMaterial;
	}

	public void SetEffectMask()
	{
		if (!MaskEnabled())
		{
			return;
		}
		Transform stopAfter = MaskUtilities.FindRootSortOverrideCanvas(transform);
		int stencilDepth = MaskUtilities.GetStencilDepth(transform, stopAfter);
		if (stencilDepth >= 8)
		{
			Debug.LogWarning("Attempting to use a stencil mask with depth > 8", gameObject);
			return;
		}
		int num = 1 << stencilDepth;
		if (num == 1)
		{
			SetMaskValue();
		}
		else
		{
			SetMaskValue(num - 1, StencilOp.Replace, CompareFunction.Equal, 0, num - 1, num | (num - 1));
		}
	}

	private void SetMaskValue(int stencilID = 1, StencilOp operation = StencilOp.Replace, CompareFunction compareFunction = CompareFunction.Always, int colorWriteMask = 0, int readMask = 1, int writeMask = 1)
	{
		foreach (EffectRendererMask controller in m_controllers)
		{
			controller.SetMaskValue(stencilID, operation, compareFunction, colorWriteMask, readMask, writeMask);
			controller.ApplyValues();
		}
	}

	private void ResetMaskValue()
	{
		foreach (EffectRendererMask controller in m_controllers)
		{
			controller.ResetValues();
		}
	}
}
