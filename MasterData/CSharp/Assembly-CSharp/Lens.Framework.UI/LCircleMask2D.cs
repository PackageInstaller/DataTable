using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Utility;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[ExecuteAlways]
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public class LCircleMask2D : MaterialOverriderUIBehaviour, IUnbindable
{
	public static readonly int _AlphaMask = Shader.PropertyToID("_AlphaMask");

	public static readonly int _AlphaMaskCurve = Shader.PropertyToID("_AlphaMaskCurve");

	public static readonly int _AlphaMaskRect = Shader.PropertyToID("_AlphaMaskRect");

	public UIMaskConfig config;

	public Vector4 padding = new Vector4(0f, 0f, 0f, 0f);

	public float range = 100f;

	public float smoothWidth = 10f;

	public float squarePower = 1f;

	private Dictionary<MaskableGraphic, bool> m_graphic2DMaskable = new Dictionary<MaskableGraphic, bool>();

	private Dictionary<Material, Material> m_overrideMaterial = new Dictionary<Material, Material>();

	private Canvas canvas;

	private CommandBuffer commandBuffer;

	private Vector2 rectSize;

	private Vector2 rectPosition;

	public override void AddGraphic(MaskableGraphic graphic)
	{
		if (!m_graphic2DMaskable.ContainsKey(graphic))
		{
			m_graphic2DMaskable.set_Item(graphic, graphic.maskable);
		}
	}

	public override void RemoveGraphic(MaskableGraphic graphic)
	{
		if (m_graphic2DMaskable.TryGetValue(graphic, out var _))
		{
			m_graphic2DMaskable.Remove(graphic);
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		foreach (MaskableGraphic item in m_graphic2DMaskable.Keys.ToList())
		{
			item.RecalculateClipping();
			item.SetMaterialDirty();
		}
		RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
	}

	protected override void OnDisable()
	{
		foreach (MaskableGraphic item in m_graphic2DMaskable.Keys.ToList())
		{
			item.RecalculateClipping();
			item.SetMaterialDirty();
		}
		RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		ClearBindings();
	}

	public void ClearBindings()
	{
		foreach (Material value in m_overrideMaterial.Values)
		{
			AssetManager.Instance.DestroyNewAsset(value);
		}
		m_overrideMaterial.Clear();
		foreach (KeyValuePair<MaskableGraphic, bool> item in m_graphic2DMaskable)
		{
			item.Key.maskable = item.Value;
		}
	}

	private void OnBeginCameraRendering(ScriptableRenderContext context, Camera camera)
	{
		foreach (Material value in m_overrideMaterial.Values)
		{
			UpdateMaterial(value);
		}
	}

	private void UpdateGraphicsMaterials()
	{
		Graphic[] componentsInChildren = GetComponentsInChildren<Graphic>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			_ = componentsInChildren[i];
		}
	}

	protected override void OnCanvasHierarchyChanged()
	{
		foreach (Material value in m_overrideMaterial.Values)
		{
			UpdateMaterial(value);
		}
	}

	public override Material GetOverrideMaterial(Material origin)
	{
		if (m_overrideMaterial.TryGetValue(origin, out var value))
		{
			return value;
		}
		if (config.target.Count == 0)
		{
			return null;
		}
		Shader shader = config.target.get_Item(0);
		for (int i = 0; i < Mathf.Min(config.origin.Count, config.target.Count); i++)
		{
			Shader shader2 = config.origin.get_Item(i);
			if (origin.shader.name == shader2.name)
			{
				shader = config.target.get_Item(i);
			}
		}
		value = AssetManager.Instance.NewMaterial("LCircleMask2D", origin);
		value.shader = shader;
		m_overrideMaterial.set_Item(origin, value);
		value.EnableKeyword("CIRCLE_MASK");
		return value;
	}

	private void UpdateMaterial(Material mat)
	{
		RectTransform component = GetComponent<RectTransform>();
		rectSize = component.rect.size / component.lossyScale.xy();
		rectPosition = component.position / component.lossyScale.xy();
		rectSize.x -= padding.x + padding.z;
		rectSize.y -= padding.y + padding.w;
		rectPosition.x += (padding.x - padding.z) / 2f;
		rectPosition.y += (padding.y - padding.w) / 2f;
		Vector4 value = new Vector4
		{
			x = rectPosition.x - rectSize.x / 2f,
			y = rectPosition.y - rectSize.y / 2f,
			z = rectPosition.x + rectSize.x / 2f,
			w = rectPosition.y + rectSize.y / 2f
		};
		mat.SetVector(_AlphaMaskCurve, new Vector4(range, smoothWidth, squarePower, 0f));
		mat.SetVector(_AlphaMaskRect, value);
	}
}
