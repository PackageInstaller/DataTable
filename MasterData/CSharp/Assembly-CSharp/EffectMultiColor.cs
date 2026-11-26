using System.Collections.Generic;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Story.ResStream;
using UnityEngine;

[ExecuteAlways]
public class EffectMultiColor : MonoBehaviour, ITImelineRetarget, ITImelineRetarget<MonoBehaviour>, IStreamRefHolder
{
	public List<Renderer> renderers = new List<Renderer>();

	public bool enableAutoLum;

	public float manualMaxLum = 1f;

	public bool enableGradient;

	public Gradient gradient;

	public Texture2D effectMultiColorTex;

	[ColorUsage(true, true)]
	public Color effectMultiColor = Color.white;

	public GameObject target;

	private List<Material> materials = new List<Material>();

	private float autoMaxLum = 0.001f;

	private string[] shaderParam = new string[8] { "_RampDebugColor1", "_RampDebugColor2", "_RampDebugColor3", "_RampDebugColor4", "_RampDebugColor5", "_RampDebugColor6", "_RampDebugColor7", "_RampDebugColor8" };

	private int _EffectMultiColorTex { get; } = Shader.PropertyToID("_EffectMultiColorTex");

	private int _RampDebugColorLumMax { get; } = Shader.PropertyToID("_RampDebugColorLumMax");

	public bool IsTimelineMainCharacter
	{
		get
		{
			if (target != null)
			{
				return target.name.Equals("pre_1_15_199002");
			}
			return false;
		}
	}

	public EStreamRefHolder HolderKind => EStreamRefHolder.EffectMultiColor;

	public GameObject GetCharacterRoot()
	{
		return target;
	}

	public void ReTarget(GameObject newTarget)
	{
		target = newTarget;
		renderers.Clear();
		if (newTarget != null)
		{
			Renderer[] componentsInChildren = newTarget.GetComponentsInChildren<Renderer>();
			foreach (Renderer renderer in componentsInChildren)
			{
				if (renderer != null)
				{
					renderers.Add(renderer);
				}
			}
		}
		RefreshMaterials();
	}

	private void RefreshMaterials()
	{
		materials.Clear();
		foreach (Renderer renderer in renderers)
		{
			if (!renderer)
			{
				continue;
			}
			if (Application.isPlaying)
			{
				if (renderer.materials != null)
				{
					materials.AddRange(renderer.materials);
				}
			}
			else if (renderer.sharedMaterials != null)
			{
				materials.AddRange(renderer.sharedMaterials);
			}
		}
	}

	private void OnEnable()
	{
		RefreshMaterials();
		SetMaterialMultiColorEnable(1f);
	}

	private void SetMaterialMultiColorEnable(float enabled)
	{
		autoMaxLum = 0.001f;
		if (materials == null)
		{
			return;
		}
		foreach (Material material in materials)
		{
			if ((bool)material)
			{
				EffectUtility.SetMultiColorEnable(material, enabled);
				autoMaxLum = CompareLuminance(material, "_Color", autoMaxLum);
				autoMaxLum = CompareLuminance(material, "_MainColor", autoMaxLum);
				autoMaxLum = CompareLuminance(material, "_SubColor", autoMaxLum);
				autoMaxLum = CompareLuminance(material, "_TintColor", autoMaxLum);
			}
		}
		foreach (Material material2 in materials)
		{
			if ((bool)material2)
			{
				material2.SetFloat(_RampDebugColorLumMax, enableAutoLum ? autoMaxLum : manualMaxLum);
			}
		}
	}

	private float CompareLuminance(Material m, string colorName, float autoMaxLum)
	{
		if (m.HasProperty(colorName) && CalculateLuminance(m.GetColor(colorName)) > autoMaxLum)
		{
			return CalculateLuminance(m.GetColor(colorName));
		}
		return autoMaxLum;
	}

	private float CalculateLuminance(Color color)
	{
		return 0.2126729f * color.r + 0.7151522f * color.g + 0.072175f * color.b;
	}

	private void SetMaterialMultiColor(Color color)
	{
		if (materials == null)
		{
			return;
		}
		foreach (Material material in materials)
		{
			if (!material)
			{
				continue;
			}
			EffectUtility.MultiColorArgs args = new EffectUtility.MultiColorArgs
			{
				color = color
			};
			EffectUtility.SetMultiColor(material, in args);
			if (enableGradient)
			{
				Color white = Color.white;
				for (int i = 0; i < Mathf.Min(gradient.colorKeys.Length, 8); i++)
				{
					white.r = gradient.colorKeys[i].color.r;
					white.g = gradient.colorKeys[i].color.g;
					white.b = gradient.colorKeys[i].color.b;
					white.a = gradient.colorKeys[i].time;
					material.SetColor(shaderParam[i], white);
				}
				white.r = gradient.colorKeys[gradient.colorKeys.Length - 1].color.r;
				white.g = gradient.colorKeys[gradient.colorKeys.Length - 1].color.g;
				white.b = gradient.colorKeys[gradient.colorKeys.Length - 1].color.b;
				white.a = 1f;
				for (int j = gradient.colorKeys.Length; j < 8; j++)
				{
					material.SetColor(shaderParam[j], white);
				}
				material.EnableKeyword("_GRADIENT_MULTICOLOR_DEBUG");
			}
			else
			{
				if ((bool)effectMultiColorTex)
				{
					material.SetTexture(_EffectMultiColorTex, effectMultiColorTex);
				}
				material.DisableKeyword("_GRADIENT_MULTICOLOR_DEBUG");
			}
		}
	}

	private void OnDisable()
	{
		SetMaterialMultiColorEnable(0f);
		materials.Clear();
	}

	private void OnDestroy()
	{
		SetMaterialMultiColorEnable(0f);
		materials.Clear();
	}

	private void Update()
	{
		SetMaterialMultiColor(effectMultiColor);
	}

	public void CaptureStreamRefs(List<StreamRefSlot> outSlots)
	{
		if (!(target == null) && !(target == gameObject))
		{
			outSlots.Add(new StreamRefSlot
			{
				slot = 0,
				target = target.transform
			});
		}
	}

	public void RestoreStreamRef(int slot, Transform newTarget)
	{
		if (slot == 0)
		{
			ReTarget(newTarget.gameObject);
		}
	}
}
