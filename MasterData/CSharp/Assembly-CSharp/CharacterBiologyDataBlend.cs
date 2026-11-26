using System.Collections.Generic;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Story.ResStream;
using UnityEngine;

[ExecuteAlways]
public class CharacterBiologyDataBlend : MonoBehaviour, ITImelineRetarget, ITImelineRetarget<MonoBehaviour>, IStreamRefHolder
{
	private sealed class ColorBinding
	{
		public string propertyName;

		public Color originColor;

		public CustomColor destination;
	}

	private sealed class FloatBinding
	{
		public string propertyName;

		public float originValue;

		public CustomFloat destination;
	}

	private sealed class TextureBinding
	{
		public string propertyName;

		public Texture originTexture;

		public CustomTex destination;
	}

	private sealed class RendererParameters
	{
		public readonly List<CustomColor> colors = new List<CustomColor>();

		public readonly List<CustomFloat> floats = new List<CustomFloat>();

		public readonly List<CustomTex> textures = new List<CustomTex>();

		public void Add(CustomBase parameter)
		{
			if (parameter is CustomColor item)
			{
				if (!colors.Contains(item))
				{
					colors.Add(item);
				}
			}
			else if (parameter is CustomFloat item2)
			{
				if (!floats.Contains(item2))
				{
					floats.Add(item2);
				}
			}
			else if (parameter is CustomTex item3 && !textures.Contains(item3))
			{
				textures.Add(item3);
			}
		}
	}

	private sealed class RendererBinding
	{
		public Renderer renderer;

		public MaterialPropertyBlock propertyBlock;

		public readonly List<ColorBinding> colors = new List<ColorBinding>();

		public readonly List<FloatBinding> floats = new List<FloatBinding>();

		public readonly List<TextureBinding> textures = new List<TextureBinding>();
	}

	private const string PropertyBlockOwner = "CharacterBiologyDataBlend";

	public GameObject target;

	public MatParamAsset destColorTemplate;

	[Range(0f, 1f)]
	public float alpha;

	private float previousAlpha = -1f;

	private readonly List<RendererBinding> bindings = new List<RendererBinding>();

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

	public EStreamRefHolder HolderKind => EStreamRefHolder.CharacterBiologyDataBlend;

	public void ReTarget(GameObject newTarget)
	{
		ResumeData();
		target = newTarget;
		BindChange();
	}

	public GameObject GetCharacterRoot()
	{
		return target;
	}

	public void Update()
	{
		if (bindings.Count != 0 && !(Mathf.Abs(previousAlpha - alpha) < 1E-05f))
		{
			BlendData();
		}
	}

	public void BindChange()
	{
		ResumeData();
		bindings.Clear();
		previousAlpha = -1f;
		CustomMatParam customMatParam = ((destColorTemplate != null) ? destColorTemplate.data : null);
		if (target == null || customMatParam == null)
		{
			return;
		}
		BiologyAvatar componentInChildren = target.GetComponentInChildren<BiologyAvatar>(includeInactive: true);
		if (componentInChildren == null)
		{
			return;
		}
		List<SkinnedMeshRenderer> targetRenderers = new List<SkinnedMeshRenderer>();
		FindTargetRenderers(customMatParam, componentInChildren, targetRenderers);
		Dictionary<Renderer, RendererParameters> dictionary = new Dictionary<Renderer, RendererParameters>();
		AddParameters(customMatParam.customColors, componentInChildren, targetRenderers, dictionary);
		AddParameters(customMatParam.customFloats, componentInChildren, targetRenderers, dictionary);
		AddParameters(customMatParam.customTextures, componentInChildren, targetRenderers, dictionary);
		foreach (KeyValuePair<Renderer, RendererParameters> item in dictionary)
		{
			Renderer key = item.Key;
			RendererBinding rendererBinding = new RendererBinding
			{
				renderer = key,
				propertyBlock = new MaterialPropertyBlock()
			};
			key.AZGetPropertyBlock("CharacterBiologyDataBlend", rendererBinding.propertyBlock);
			Material[] sharedMaterials = key.sharedMaterials;
			Material material = ((sharedMaterials != null && sharedMaterials.Length != 0) ? sharedMaterials[0] : null);
			foreach (CustomColor color in item.Value.colors)
			{
				Color originColor;
				if (rendererBinding.propertyBlock.HasColor(color.key))
				{
					originColor = rendererBinding.propertyBlock.GetColor(color.key);
				}
				else
				{
					originColor = ((material != null && material.HasProperty(color.key)) ? material.GetColor(color.key) : default(Color));
				}
				rendererBinding.colors.Add(new ColorBinding
				{
					propertyName = color.key,
					originColor = originColor,
					destination = color
				});
			}
			foreach (CustomFloat @float in item.Value.floats)
			{
				float originValue;
				if (rendererBinding.propertyBlock.HasFloat(@float.key))
				{
					originValue = rendererBinding.propertyBlock.GetFloat(@float.key);
				}
				else
				{
					originValue = ((material != null && material.HasProperty(@float.key)) ? material.GetFloat(@float.key) : 0f);
				}
				rendererBinding.floats.Add(new FloatBinding
				{
					propertyName = @float.key,
					originValue = originValue,
					destination = @float
				});
			}
			foreach (CustomTex texture2 in item.Value.textures)
			{
				Texture texture;
				if (rendererBinding.propertyBlock.HasTexture(texture2.key))
				{
					texture = rendererBinding.propertyBlock.GetTexture(texture2.key);
				}
				else
				{
					texture = ((material != null && material.HasProperty(texture2.key)) ? material.GetTexture(texture2.key) : null);
				}
				if (!(texture == null))
				{
					rendererBinding.textures.Add(new TextureBinding
					{
						propertyName = texture2.key,
						originTexture = texture,
						destination = texture2
					});
				}
			}
			if (rendererBinding.colors.Count > 0 || rendererBinding.floats.Count > 0 || rendererBinding.textures.Count > 0)
			{
				bindings.Add(rendererBinding);
			}
		}
	}

	private static void FindTargetRenderers(CustomMatParam data, BiologyAvatar biologyAvatar, List<SkinnedMeshRenderer> targetRenderers)
	{
		targetRenderers.Clear();
		if (data.rendererNames != null && data.rendererNames.Count > 0)
		{
			foreach (string rendererName in data.rendererNames)
			{
				if (!string.IsNullOrEmpty(rendererName))
				{
					AddRenderer(biologyAvatar.GetRenderer(rendererName));
				}
			}
			return;
		}
		if (data.colorType == NewMatParamConfigSO.ChangeColorType.eye)
		{
			AddRenderer(biologyAvatar.GetRenderer("mesh_eyel"));
			AddRenderer(biologyAvatar.GetRenderer("mesh_eyer"));
			AddRenderer(biologyAvatar.GetRenderer("mesh_eye"));
		}
		else if (data.colorType == NewMatParamConfigSO.ChangeColorType.hair)
		{
			AddRenderer(biologyAvatar.GetRenderer("mesh_hair"));
		}
		else
		{
			PartAsset.PartType partType = PartAsset.PartType.none;
			CollectPartTypes(data.customColors, ref partType);
			CollectPartTypes(data.customFloats, ref partType);
			CollectPartTypes(data.customTextures, ref partType);
			biologyAvatar.GetRenderersByType(targetRenderers, partType);
		}
		void AddRenderer(SkinnedMeshRenderer renderer)
		{
			if (renderer != null && !targetRenderers.Contains(renderer))
			{
				targetRenderers.Add(renderer);
			}
		}
	}

	private static void CollectPartTypes<T>(T[] parameters, ref PartAsset.PartType partType) where T : CustomBase
	{
		if (parameters == null)
		{
			return;
		}
		foreach (T val in parameters)
		{
			if (val != null && (val.rendererNames == null || val.rendererNames.Count == 0))
			{
				partType |= val.partType;
			}
		}
	}

	private static void AddParameters<T>(T[] parameters, BiologyAvatar biologyAvatar, List<SkinnedMeshRenderer> targetRenderers, Dictionary<Renderer, RendererParameters> rendererParameters) where T : CustomBase
	{
		if (parameters == null)
		{
			return;
		}
		foreach (T val in parameters)
		{
			if (val == null || string.IsNullOrEmpty(val.key))
			{
				continue;
			}
			if (val.rendererNames == null || val.rendererNames.Count == 0)
			{
				foreach (SkinnedMeshRenderer targetRenderer in targetRenderers)
				{
					AddRendererParameter(targetRenderer, val, rendererParameters);
				}
				continue;
			}
			foreach (string rendererName in val.rendererNames)
			{
				if (!string.IsNullOrEmpty(rendererName))
				{
					SkinnedMeshRenderer skinnedMeshRenderer = targetRenderers.Find((SkinnedMeshRenderer item) => item != null && item.name == rendererName);
					if (skinnedMeshRenderer == null)
					{
						skinnedMeshRenderer = biologyAvatar.GetRenderer(rendererName);
					}
					AddRendererParameter(skinnedMeshRenderer, val, rendererParameters);
				}
			}
		}
	}

	private static void AddRendererParameter(Renderer renderer, CustomBase parameter, Dictionary<Renderer, RendererParameters> rendererParameters)
	{
		if (!(renderer == null))
		{
			if (!rendererParameters.TryGetValue(renderer, out var value))
			{
				value = new RendererParameters();
				rendererParameters.Add(renderer, value);
			}
			value.Add(parameter);
		}
	}

	public void BlendData()
	{
		previousAlpha = alpha;
		foreach (RendererBinding binding in bindings)
		{
			if (binding.renderer == null)
			{
				continue;
			}
			binding.renderer.AZGetPropertyBlock("CharacterBiologyDataBlend", binding.propertyBlock);
			foreach (ColorBinding color in binding.colors)
			{
				Color value = Color.Lerp(color.originColor, color.destination.value, alpha);
				binding.propertyBlock.SetColor(color.propertyName, value);
			}
			foreach (FloatBinding @float in binding.floats)
			{
				float value2 = Mathf.Lerp(@float.originValue, @float.destination.value, alpha);
				binding.propertyBlock.SetFloat(@float.propertyName, value2);
			}
			foreach (TextureBinding texture2 in binding.textures)
			{
				Texture texture = ((alpha > 0f && texture2.destination.value != null) ? texture2.destination.value : texture2.originTexture);
				if (texture != null)
				{
					binding.propertyBlock.SetTexture(texture2.propertyName, texture);
				}
			}
			binding.renderer.AZSetPropertyBlock("CharacterBiologyDataBlend", binding.propertyBlock);
		}
	}

	public void ResumeData()
	{
		foreach (RendererBinding binding in bindings)
		{
			if (binding.renderer == null)
			{
				continue;
			}
			binding.renderer.AZGetPropertyBlock("CharacterBiologyDataBlend", binding.propertyBlock);
			foreach (ColorBinding color in binding.colors)
			{
				binding.propertyBlock.SetColor(color.propertyName, color.originColor);
			}
			foreach (FloatBinding @float in binding.floats)
			{
				binding.propertyBlock.SetFloat(@float.propertyName, @float.originValue);
			}
			foreach (TextureBinding texture in binding.textures)
			{
				if (texture.originTexture != null)
				{
					binding.propertyBlock.SetTexture(texture.propertyName, texture.originTexture);
				}
			}
			binding.renderer.AZSetPropertyBlock("CharacterBiologyDataBlend", binding.propertyBlock);
		}
	}

	public void OnDisable()
	{
		ResumeData();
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
