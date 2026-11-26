using System;
using System.Collections.Generic;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story.ResStream;
using UnityEngine;
using UnityEngine.Pool;

[ExecuteInEditMode]
[DefaultExecutionOrder(10)]
public class EffectCommonHelper : SubEffectBase, ITImelineRetarget, ITImelineRetarget<MonoBehaviour>, IStreamRefHolder
{
	private const string Owner = "EffectCommonHelper";

	private static readonly int ZWriteModeID = Shader.PropertyToID("_ZWriteMode");

	private const string EffectShaderName = "Lens Render Pipeline/Effect/Common";

	private const string SpiritFXShaderName = "Lens Render Pipeline/Effect/SpiritFX";

	private const string ExpressionShaderName = "Lens Render Pipeline/Character/Expression";

	private const string CharaTransparentShaderName = "Lens Render Pipeline/Character/Standard_Transparent";

	[Header("Renderer")]
	public GameObject characterRoot;

	public List<Renderer> renderers = new List<Renderer>();

	public bool onlySkinedMeshRenderer;

	public bool excludeCharacterMesh;

	public bool includeCharacterTransparent;

	public string[] cullings = new string[0];

	public bool cullWeapon;

	public string[] weaponCullings = new string[0];

	public string[] weaponAllowlist = new string[0];

	public bool cullNonWeapon;

	public string[] nonWeaponCullings = new string[0];

	public string[] nonWeaponAllowlist = new string[0];

	[Header("Main")]
	[ColorUsage(true, true)]
	public Color color = Color.white;

	[Range(-0.001f, 0.001f)]
	public float depthOffset;

	[Space(10f)]
	[Header("Fresnel")]
	public float fresnelPower;

	public float fresnelScale = 5f;

	[ColorUsage(true, true)]
	public Color fresnelColor = Color.white;

	public int fresnelMode;

	[Space(10f)]
	[Header("SpiritFX")]
	public bool includeSpiritFX;

	[Space(10f)]
	[Header("Expression")]
	public bool includeExpression;

	[Header("RenderState")]
	public bool enableRenderState;

	public int zwriteMode;

	public int renderQueue = 3000;

	private MaterialPropertyBlock propertyBlock;

	private readonly List<Material> tempSharedMaterials = new List<Material>();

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

	private bool IsUsingNewCullingMode
	{
		get
		{
			if (!cullWeapon && !cullNonWeapon && (weaponCullings == null || weaponCullings.Length == 0) && (nonWeaponCullings == null || nonWeaponCullings.Length == 0) && (weaponAllowlist == null || weaponAllowlist.Length == 0))
			{
				if (nonWeaponAllowlist != null)
				{
					return nonWeaponAllowlist.Length != 0;
				}
				return false;
			}
			return true;
		}
	}

	public EStreamRefHolder HolderKind => EStreamRefHolder.EffectCommonHelper;

	protected override void OnEnable()
	{
		base.OnEnable();
		if (characterRoot == null)
		{
			characterRoot = gameObject;
		}
		EnsurePropertyBlock();
		CollectRenderer();
	}

	private void OnDisable()
	{
		ClearPropertyBlock();
		renderers.Clear();
		propertyBlock = null;
	}

	public GameObject GetCharacterRoot()
	{
		return characterRoot;
	}

	public void ReTarget(GameObject newTarget)
	{
		ClearPropertyBlock();
		renderers.Clear();
		characterRoot = newTarget;
		CollectRenderer();
	}

	protected override void Bind(IModel model)
	{
		ClearPropertyBlock();
		renderers.Clear();
		characterRoot = model.gameObject;
		if (gameObject.activeSelf)
		{
			EnsurePropertyBlock();
			CollectRenderer();
		}
	}

	protected override void UnBind()
	{
		ClearPropertyBlock();
		renderers.Clear();
	}

	private void Update()
	{
		SetRenderState();
		if (!includeSpiritFX && !includeExpression)
		{
			SetPropertyBlock();
		}
		else
		{
			ClearPropertyBlock();
		}
	}

	private void CollectRenderer()
	{
		renderers.Clear();
		if (characterRoot == null)
		{
			return;
		}
		if (onlySkinedMeshRenderer)
		{
			List<SkinnedMeshRenderer> list = CollectionPool<List<SkinnedMeshRenderer>, SkinnedMeshRenderer>.Get();
			characterRoot.GetComponentsInChildren(list);
			foreach (SkinnedMeshRenderer item in list)
			{
				TryCollectRenderer(item);
			}
			list.Clear();
			CollectionPool<List<SkinnedMeshRenderer>, SkinnedMeshRenderer>.Release(list);
			return;
		}
		List<Renderer> list2 = CollectionPool<List<Renderer>, Renderer>.Get();
		characterRoot.GetComponentsInChildren(list2);
		foreach (Renderer item2 in list2)
		{
			TryCollectRenderer(item2);
		}
		list2.Clear();
		CollectionPool<List<Renderer>, Renderer>.Release(list2);
	}

	private static bool MatchesPattern(string name, string pattern)
	{
		int num = name.IndexOf(pattern, StringComparison.Ordinal);
		if (num < 0)
		{
			return false;
		}
		int num2 = num + pattern.Length;
		if (num2 != name.Length && name.get_Chars(num2) != '_')
		{
			return char.IsDigit(name.get_Chars(num2));
		}
		return true;
	}

	private bool IsCulledByName(string rendererName)
	{
		bool flag = rendererName.Contains("mesh_weapon");
		if (IsUsingNewCullingMode)
		{
			if (flag)
			{
				if (weaponAllowlist != null && weaponAllowlist.Length != 0)
				{
					string[] array = weaponAllowlist;
					foreach (string text in array)
					{
						if (!string.IsNullOrEmpty(text) && MatchesPattern(rendererName, text))
						{
							return false;
						}
					}
					return true;
				}
				if (cullWeapon)
				{
					return true;
				}
				if (weaponCullings != null)
				{
					string[] array = weaponCullings;
					foreach (string text2 in array)
					{
						if (!string.IsNullOrEmpty(text2) && MatchesPattern(rendererName, text2))
						{
							return true;
						}
					}
				}
			}
			else
			{
				if (nonWeaponAllowlist != null && nonWeaponAllowlist.Length != 0)
				{
					string[] array = nonWeaponAllowlist;
					foreach (string text3 in array)
					{
						if (!string.IsNullOrEmpty(text3) && MatchesPattern(rendererName, text3))
						{
							return false;
						}
					}
					return true;
				}
				if (cullNonWeapon)
				{
					return true;
				}
				if (nonWeaponCullings != null)
				{
					string[] array = nonWeaponCullings;
					foreach (string text4 in array)
					{
						if (!string.IsNullOrEmpty(text4) && MatchesPattern(rendererName, text4))
						{
							return true;
						}
					}
				}
			}
			return false;
		}
		if (cullings != null)
		{
			string[] array = cullings;
			foreach (string text5 in array)
			{
				if (!string.IsNullOrEmpty(text5) && MatchesPattern(rendererName, text5))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void TryCollectRenderer(Renderer r)
	{
		if ((excludeCharacterMesh && r.name.Contains("mesh_")) || IsCulledByName(r.name))
		{
			return;
		}
		tempSharedMaterials.Clear();
		r.GetSharedMaterials(tempSharedMaterials);
		foreach (Material tempSharedMaterial in tempSharedMaterials)
		{
			if (!(tempSharedMaterial == null))
			{
				if (tempSharedMaterial.shader.name == "Lens Render Pipeline/Effect/Common")
				{
					renderers.Add(r);
				}
				if (includeSpiritFX && tempSharedMaterial.shader.name == "Lens Render Pipeline/Effect/SpiritFX")
				{
					renderers.Add(r);
				}
				if (includeExpression && tempSharedMaterial.shader.name == "Lens Render Pipeline/Character/Expression")
				{
					renderers.Add(r);
				}
				if (includeCharacterTransparent && tempSharedMaterial.shader.name == "Lens Render Pipeline/Character/Standard_Transparent")
				{
					renderers.Add(r);
				}
			}
		}
		tempSharedMaterials.Clear();
	}

	private void SetPropertyBlock()
	{
		EnsurePropertyBlock();
		foreach (Renderer renderer in renderers)
		{
			if (!(renderer == null))
			{
				renderer.AZGetPropertyBlock("EffectCommonHelper", propertyBlock);
				MaterialPropertyBlock block = propertyBlock;
				EffectUtility.EffectCommonArgs args = new EffectUtility.EffectCommonArgs
				{
					color = color,
					depthOffset = depthOffset,
					fresnelPower = fresnelPower,
					fresnelScale = fresnelScale,
					fresnelColor = fresnelColor,
					fresnelMode = fresnelMode
				};
				EffectUtility.SetEffectCommon(block, in args);
				renderer.AZSetPropertyBlock("EffectCommonHelper", propertyBlock);
			}
		}
	}

	private void SetRenderState()
	{
		if (!enableRenderState)
		{
			return;
		}
		foreach (Renderer renderer in renderers)
		{
			if (renderer == null)
			{
				continue;
			}
			tempSharedMaterials.Clear();
			renderer.GetSharedMaterials(tempSharedMaterials);
			foreach (Material tempSharedMaterial in tempSharedMaterials)
			{
				if ((bool)tempSharedMaterial)
				{
					if (tempSharedMaterial.shader.name == "Lens Render Pipeline/Effect/Common")
					{
						tempSharedMaterial.SetInt(ZWriteModeID, zwriteMode);
						tempSharedMaterial.renderQueue = renderQueue;
					}
					if (includeSpiritFX && tempSharedMaterial.shader.name == "Lens Render Pipeline/Effect/SpiritFX")
					{
						tempSharedMaterial.SetInt(ZWriteModeID, zwriteMode);
						tempSharedMaterial.renderQueue = renderQueue;
					}
					if (includeExpression && tempSharedMaterial.shader.name == "Lens Render Pipeline/Character/Expression")
					{
						tempSharedMaterial.SetInt(ZWriteModeID, zwriteMode);
						tempSharedMaterial.renderQueue = renderQueue;
					}
					if (includeCharacterTransparent && tempSharedMaterial.shader.name == "Lens Render Pipeline/Character/Standard_Transparent")
					{
						tempSharedMaterial.SetInt(ZWriteModeID, zwriteMode);
						tempSharedMaterial.renderQueue = renderQueue;
					}
				}
			}
		}
		tempSharedMaterials.Clear();
	}

	private void ClearPropertyBlock()
	{
		if (propertyBlock == null)
		{
			return;
		}
		foreach (Renderer renderer in renderers)
		{
			if (!(renderer == null))
			{
				propertyBlock.Clear();
				renderer.AZSetPropertyBlock("EffectCommonHelper", propertyBlock);
			}
		}
	}

	private void EnsurePropertyBlock()
	{
		if (propertyBlock == null)
		{
			propertyBlock = new MaterialPropertyBlock();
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
