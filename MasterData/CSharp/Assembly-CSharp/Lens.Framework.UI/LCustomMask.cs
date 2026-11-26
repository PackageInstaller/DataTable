using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core.Asset;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[ExecuteAlways]
public class LCustomMask : MaterialOverriderUIBehaviour
{
	public static readonly int _AlphaMask = Shader.PropertyToID("_AlphaMask");

	public static readonly int _AlphaMaskCurve = Shader.PropertyToID("_AlphaMaskCurve");

	public static readonly int _AlphaMaskRect = Shader.PropertyToID("_AlphaMaskRect");

	public UIMaskConfig config;

	public Texture maskTexture;

	[HideInInspector]
	public Vector4 padding = new Vector4(0f, 0f, 1f, 1f);

	public float baseValue;

	public float power = 1f;

	public float squarePower;

	private Dictionary<MaskableGraphic, bool> m_graphic2DMaskable = new Dictionary<MaskableGraphic, bool>();

	private Dictionary<Material, Material> m_overrideMaterial = new Dictionary<Material, Material>();

	public override void AddGraphic(MaskableGraphic graphic)
	{
		if (!m_graphic2DMaskable.ContainsKey(graphic))
		{
			m_graphic2DMaskable.set_Item(graphic, graphic.maskable);
			graphic.maskable = false;
		}
	}

	public override void RemoveGraphic(MaskableGraphic graphic)
	{
		if (m_graphic2DMaskable.TryGetValue(graphic, out var value))
		{
			graphic.maskable = value;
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
	}

	protected override void OnDisable()
	{
		foreach (MaskableGraphic item in m_graphic2DMaskable.Keys.ToList())
		{
			item.RecalculateClipping();
			item.SetMaterialDirty();
		}
	}

	protected override void OnDestroy()
	{
		foreach (Material value in m_overrideMaterial.Values)
		{
			AssetManager.Instance.DestroyNewAsset(value);
		}
		base.OnDestroy();
		foreach (KeyValuePair<MaskableGraphic, bool> item in m_graphic2DMaskable)
		{
			item.Key.maskable = item.Value;
		}
	}

	private void Update()
	{
		foreach (Material value in m_overrideMaterial.Values)
		{
			UpdateMaterial(value);
		}
	}

	protected override void OnCanvasHierarchyChanged()
	{
		foreach (Material value in m_overrideMaterial.Values)
		{
			UpdateMaterial(value);
		}
		RebindTexture();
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
		for (int i = 0; i < math.min(config.origin.Count, config.target.Count); i++)
		{
			Shader shader2 = config.origin.get_Item(i);
			if (origin.shader.name == shader2.name)
			{
				shader = config.target.get_Item(i);
			}
		}
		value = AssetManager.Instance.NewMaterial("LCustomMask", origin);
		value.shader = shader;
		value.SetTexture(_AlphaMask, maskTexture);
		m_overrideMaterial.set_Item(origin, value);
		value.DisableKeyword("CIRCLE_MASK");
		return value;
	}

	public void RebindTexture()
	{
		foreach (Material value in m_overrideMaterial.Values)
		{
			value.SetTexture(_AlphaMask, maskTexture);
		}
	}

	private void UpdateMaterial(Material mat)
	{
		mat.SetVector(_AlphaMaskCurve, new Vector4(baseValue, power, squarePower, 0f));
		float x = padding.x;
		float y = padding.y;
		float num = padding.z - padding.x;
		float num2 = padding.w - padding.y;
		mat.SetVector(_AlphaMaskRect, new Vector4(x, y, 1f / num, 1f / num2));
	}

	public static Rect RectTransformToScreenSpace(RectTransform transform)
	{
		Vector2 vector = Vector2.Scale(transform.rect.size, transform.lossyScale);
		return new Rect((Vector2)transform.position - vector * 0.5f, vector);
	}

	private void OnDrawGizmosSelected()
	{
		RectTransform component = GetComponentInParent<Canvas>().GetComponent<RectTransform>();
		if (!(component == null))
		{
			Vector2 vector = Vector2.Scale(component.rect.size, component.lossyScale);
			Vector3 vector2 = component.position + component.right * vector.x * 0.5f * (1f - 2f * (1f - padding.z)) + component.up * vector.y * 0.5f * (1f - 2f * padding.y);
			Vector3 to = component.position - component.right * vector.x * 0.5f * (1f - 2f * padding.x) + component.up * vector.y * 0.5f * (1f - 2f * padding.y);
			Vector3 vector3 = component.position + component.right * vector.x * 0.5f * (1f - 2f * (1f - padding.z)) - component.up * vector.y * 0.5f * (1f - 2f * (1f - padding.w));
			Vector3 vector4 = component.position - component.right * vector.x * 0.5f * (1f - 2f * padding.x) - component.up * vector.y * 0.5f * (1f - 2f * (1f - padding.w));
			Gizmos.color = Color.yellow;
			Gizmos.DrawLine(vector2, to);
			Gizmos.DrawLine(vector4, to);
			Gizmos.DrawLine(vector4, vector3);
			Gizmos.DrawLine(vector3, vector2);
		}
	}
}
