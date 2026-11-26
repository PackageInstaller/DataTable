using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story.ResStream;
using UnityEngine;
using UnityEngine.Pool;

[ExecuteAlways]
public class EffectAutoMultiCol : SubEffectBase, ITImelineRetarget, ITImelineRetarget<MonoBehaviour>, IStreamRefHolder
{
	private struct MultiColorState
	{
		public bool hasColor;

		public Color color;

		public bool hasEnable;

		public float enable;

		public bool hasAlpha;

		public float alpha;

		public bool hasFadeClip;

		public float fadeClip;
	}

	private const string Owner = "EffectAutoMultiCol";

	[Header("Renderer")]
	public GameObject characterRoot;

	[Header("Renderer Set 1 (支持白名单)")]
	public List<Renderer> renderers = new List<Renderer>();

	public string[] cullings = new string[0];

	public bool useWhitelist;

	public string[] whitelist = new string[0];

	public bool isCullingBodyEffectMesh;

	[ColorUsage(true, true)]
	public Color effectMultiColor = Color.white;

	[Header("Renderer Set 2 (第一套剩余，可二次culling)")]
	public List<Renderer> renderers2 = new List<Renderer>();

	public string[] cullings2 = new string[0];

	[ColorUsage(true, true)]
	public Color effectMultiColor2 = Color.white;

	public bool enableEffectMultiColor;

	[Header("Effect Fade Settings")]
	[Range(0f, 1f)]
	public float effectFadeControl = 1f;

	public bool enableFadeClip = true;

	[Range(0f, 1f)]
	public float fadeClip = 1f;

	private readonly HashSet<Material> materials = new HashSet<Material>();

	private BiologyAvatar m_avatar;

	private MaterialPropertyBlock materialPropertyBlock;

	private readonly Dictionary<Renderer, MultiColorState> originalStates = new Dictionary<Renderer, MultiColorState>();

	public bool IsTimelineMainCharacter
	{
		get
		{
			if (characterRoot != null)
			{
				return characterRoot.name.Equals("pre_1_15_199002");
			}
			return false;
		}
	}

	public EStreamRefHolder HolderKind => EStreamRefHolder.EffectAutoMultiCol;

	protected override void OnEnable()
	{
		base.OnEnable();
		if (characterRoot == null)
		{
			characterRoot = gameObject;
		}
		SetAvatar(characterRoot.GetComponentInChildren<BiologyAvatar>());
		CollectRenderer();
		materials.Clear();
		EnsurePropertyBlock();
		enableEffectMultiColor = true;
	}

	private void OnDisable()
	{
		enableEffectMultiColor = false;
		RestoreOriginalStates();
		materials.Clear();
		renderers.Clear();
		renderers2.Clear();
		SetAvatar(null);
	}

	private void Update()
	{
		if (renderers != null)
		{
			SetMaterialMultiColor();
			if (enableEffectMultiColor)
			{
				SetMaterialMultiColorEnable(10f);
			}
			else
			{
				SetMaterialMultiColorEnable(0f);
			}
		}
	}

	private void OnDestroy()
	{
		enableEffectMultiColor = false;
		RestoreOriginalStates();
		materials.Clear();
		SetAvatar(null);
	}

	public GameObject GetCharacterRoot()
	{
		return characterRoot;
	}

	public void ReTarget(GameObject newTarget)
	{
		RestoreOriginalStates();
		SetAvatar(null);
		characterRoot = newTarget;
		SetAvatar((newTarget != null) ? newTarget.GetComponentInChildren<BiologyAvatar>() : null);
		renderers.Clear();
		renderers2.Clear();
		if (newTarget != null)
		{
			CollectRenderer();
		}
		materials.Clear();
		enableEffectMultiColor = true;
		SetMaterialMultiColorEnable(10f);
	}

	public void BindTarget(IModel model)
	{
		Bind(model);
	}

	public void UnBindTarget()
	{
		UnBind();
	}

	protected override void Bind(IModel model)
	{
		RestoreOriginalStates();
		SetAvatar(null);
		if (characterRoot == null)
		{
			characterRoot = gameObject;
		}
		characterRoot = model.gameObject;
		renderers.Clear();
		renderers2.Clear();
		materials.Clear();
		if (gameObject.activeSelf)
		{
			SetAvatar(characterRoot.GetComponentInChildren<BiologyAvatar>());
			CollectRenderer();
			enableEffectMultiColor = true;
			SetMaterialMultiColorEnable(10f);
		}
	}

	protected override void UnBind()
	{
		enableEffectMultiColor = false;
		RestoreOriginalStates();
		materials.Clear();
		renderers.Clear();
		renderers2.Clear();
		SetAvatar(null);
		characterRoot = null;
	}

	public void RefreshMat()
	{
		Update();
	}

	public void FillMaterial(Renderer renderer)
	{
		if (!renderer)
		{
			return;
		}
		Material[] array = ((!Application.isPlaying) ? renderer.sharedMaterials : renderer.MaterialsGet("EffectAutoMultiCol"));
		if (array != null)
		{
			Material[] array2 = array;
			foreach (Material item in array2)
			{
				materials.Add(item);
			}
		}
	}

	public void Initialize()
	{
		renderers.Clear();
		renderers2.Clear();
		CollectRenderer();
		enableEffectMultiColor = true;
	}

	private void SetMaterialMultiColor()
	{
		ApplyMultiColor(renderers, effectMultiColor);
		ApplyMultiColor(renderers2, effectMultiColor2);
	}

	private void ApplyMultiColor(List<Renderer> targetRenderers, Color color)
	{
		if (targetRenderers == null || targetRenderers.Count == 0)
		{
			return;
		}
		MaterialPropertyBlock materialPropertyBlock = EnsurePropertyBlock();
		EffectUtility.MultiColorArgs args = new EffectUtility.MultiColorArgs
		{
			color = color
		};
		foreach (Renderer targetRenderer in targetRenderers)
		{
			if ((bool)targetRenderer)
			{
				targetRenderer.AZGetPropertyBlock("EffectAutoMultiCol", materialPropertyBlock);
				EffectUtility.SetMultiColor(materialPropertyBlock, in args);
				EffectUtility.SetFXFadeControl(materialPropertyBlock, effectFadeControl);
				if (enableFadeClip)
				{
					EffectUtility.SetFadeClip(materialPropertyBlock, fadeClip);
				}
				targetRenderer.AZSetPropertyBlock("EffectAutoMultiCol", materialPropertyBlock);
			}
		}
	}

	private void SetMaterialMultiColorEnable(float enabled)
	{
		ApplyMultiColorEnable(renderers, enabled, effectMultiColor);
		ApplyMultiColorEnable(renderers2, enabled, effectMultiColor2);
	}

	private void ApplyMultiColorEnable(List<Renderer> targetRenderers, float enabled, Color color)
	{
		if (targetRenderers == null || targetRenderers.Count == 0)
		{
			return;
		}
		MaterialPropertyBlock materialPropertyBlock = EnsurePropertyBlock();
		foreach (Renderer targetRenderer in targetRenderers)
		{
			if ((bool)targetRenderer)
			{
				targetRenderer.AZGetPropertyBlock("EffectAutoMultiCol", materialPropertyBlock);
				EffectUtility.SetMultiColorEnable(materialPropertyBlock, enabled, color);
				targetRenderer.AZSetPropertyBlock("EffectAutoMultiCol", materialPropertyBlock);
			}
		}
	}

	public void CollectRenderer()
	{
		if (characterRoot == null)
		{
			return;
		}
		List<Renderer> list = CollectionPool<List<Renderer>, Renderer>.Get();
		characterRoot.GetComponentsInChildren(list);
		foreach (Renderer item in list)
		{
			bool flag = false;
			if (useWhitelist)
			{
				if (whitelist != null)
				{
					string[] array = whitelist;
					foreach (string value in array)
					{
						if (item.name.Contains(value))
						{
							flag = true;
							break;
						}
					}
				}
			}
			else
			{
				bool flag2 = false;
				if (cullings != null)
				{
					string[] array = cullings;
					foreach (string value2 in array)
					{
						if (item.name.Contains(value2))
						{
							flag2 = true;
							break;
						}
					}
				}
				if (!flag2)
				{
					flag = isCullingBodyEffectMesh || !item.name.Contains("mesh_");
				}
			}
			if (flag)
			{
				renderers.Add(item);
				continue;
			}
			bool flag3 = false;
			if (cullings2 != null)
			{
				string[] array = cullings2;
				foreach (string value3 in array)
				{
					if (item.name.Contains(value3))
					{
						flag3 = true;
						break;
					}
				}
			}
			if (!flag3)
			{
				renderers2.Add(item);
			}
		}
		CollectionPool<List<Renderer>, Renderer>.Release(list);
		BackupOriginalStates();
	}

	private void BackupOriginalStates()
	{
		BackupOriginalStates(renderers);
		BackupOriginalStates(renderers2);
	}

	private void BackupOriginalStates(List<Renderer> targetRenderers)
	{
		if (targetRenderers == null)
		{
			return;
		}
		MaterialPropertyBlock materialPropertyBlock = EnsurePropertyBlock();
		foreach (Renderer targetRenderer in targetRenderers)
		{
			if ((bool)targetRenderer && !originalStates.ContainsKey(targetRenderer))
			{
				targetRenderer.AZGetPropertyBlock("EffectAutoMultiCol", materialPropertyBlock);
				MultiColorState value = new MultiColorState
				{
					hasColor = materialPropertyBlock.HasColor(MaterialPropId.EffectMultiColor),
					hasEnable = materialPropertyBlock.HasFloat(MaterialPropId.EffectMultiColorEnable),
					hasAlpha = materialPropertyBlock.HasFloat(MaterialPropId.EffectMultiColorAlphaValue),
					hasFadeClip = materialPropertyBlock.HasFloat(MaterialPropId.FadeClip)
				};
				if (value.hasColor)
				{
					value.color = materialPropertyBlock.GetColor(MaterialPropId.EffectMultiColor);
				}
				if (value.hasEnable)
				{
					value.enable = materialPropertyBlock.GetFloat(MaterialPropId.EffectMultiColorEnable);
				}
				if (value.hasAlpha)
				{
					value.alpha = materialPropertyBlock.GetFloat(MaterialPropId.EffectMultiColorAlphaValue);
				}
				if (value.hasFadeClip)
				{
					value.fadeClip = materialPropertyBlock.GetFloat(MaterialPropId.FadeClip);
				}
				originalStates.Add(targetRenderer, value);
			}
		}
	}

	private void RestoreOriginalStates()
	{
		if (originalStates.Count == 0)
		{
			return;
		}
		MaterialPropertyBlock materialPropertyBlock = EnsurePropertyBlock();
		foreach (KeyValuePair<Renderer, MultiColorState> originalState in originalStates)
		{
			Renderer key = originalState.Key;
			if ((bool)key)
			{
				MultiColorState value = originalState.Value;
				key.AZGetPropertyBlock("EffectAutoMultiCol", materialPropertyBlock);
				materialPropertyBlock.SetFloat(MaterialPropId.EffectMultiColorEnable, value.hasEnable ? value.enable : 0f);
				if (value.hasColor)
				{
					materialPropertyBlock.SetColor(MaterialPropId.EffectMultiColor, value.color);
				}
				if (value.hasAlpha)
				{
					materialPropertyBlock.SetFloat(MaterialPropId.EffectMultiColorAlphaValue, value.alpha);
				}
				if (value.hasFadeClip)
				{
					materialPropertyBlock.SetFloat(MaterialPropId.FadeClip, value.fadeClip);
				}
				key.AZSetPropertyBlock("EffectAutoMultiCol", materialPropertyBlock);
			}
		}
		originalStates.Clear();
	}

	private MaterialPropertyBlock EnsurePropertyBlock()
	{
		return materialPropertyBlock ?? (materialPropertyBlock = new MaterialPropertyBlock());
	}

	private void OnPart_Update()
	{
		List<SkinnedMeshRenderer> toRelease = CollectionPool<List<SkinnedMeshRenderer>, SkinnedMeshRenderer>.Get();
		m_avatar?.GetRenderers(toRelease);
		CollectionPool<List<SkinnedMeshRenderer>, SkinnedMeshRenderer>.Release(toRelease);
	}

	private void SetAvatar(BiologyAvatar avatar)
	{
		if (!(m_avatar == avatar))
		{
			m_avatar?.RemoveAllPartUpdateListener(OnPart_Update);
			m_avatar = avatar;
			m_avatar?.AddAllPartUpdateListener(OnPart_Update);
		}
	}

	public void CaptureStreamRefs(List<StreamRefSlot> outSlots)
	{
		if (!(characterRoot == null) && !(characterRoot == gameObject))
		{
			outSlots.Add(new StreamRefSlot
			{
				slot = 0,
				target = characterRoot.transform
			});
		}
	}

	public void RestoreStreamRef(int slot, Transform target)
	{
		if (slot == 0)
		{
			ReTarget(target.gameObject);
		}
	}
}
