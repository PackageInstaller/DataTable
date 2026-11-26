using System.Collections.Generic;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Pool;

[ExecuteInEditMode]
[DefaultExecutionOrder(9)]
public class FadeClipHelper : SubEffectBase
{
	private const string Owner = "FadeClipHelper";

	private const string CharacterStencilShaderToken = "Character/Stencil";

	private static readonly int FadeClipID = Shader.PropertyToID("_FadeClip");

	private static readonly Dictionary<int, bool> s_isCharacterStencilShader = new Dictionary<int, bool>(16);

	[Header("Renderer")]
	public GameObject characterRoot;

	public List<SkinnedMeshRenderer> renderers = new List<SkinnedMeshRenderer>();

	public string[] cullings = new string[0];

	public bool isPetCatch;

	private MaterialPropertyBlock props;

	private readonly List<Material> tempSharedMaterials = new List<Material>();

	protected override void OnEnable()
	{
		base.OnEnable();
		if (characterRoot == null)
		{
			characterRoot = gameObject;
		}
		EnsurePropertyBlock();
		renderers.Clear();
		CollectRenderer();
		SetProps();
	}

	private void OnDisable()
	{
		ClearProps();
		renderers.Clear();
		props = null;
	}

	protected override void Bind(IModel model)
	{
		ClearProps();
		renderers.Clear();
		characterRoot = model.gameObject;
		if (gameObject.activeSelf)
		{
			CollectRenderer();
			SetProps();
		}
	}

	protected override void UnBind()
	{
		ClearProps();
		renderers.Clear();
	}

	private void Update()
	{
		SetProps();
	}

	private void CollectRenderer()
	{
		if (characterRoot == null)
		{
			return;
		}
		List<SkinnedMeshRenderer> list = CollectionPool<List<SkinnedMeshRenderer>, SkinnedMeshRenderer>.Get();
		characterRoot.GetComponentsInChildren(list);
		foreach (SkinnedMeshRenderer item in list)
		{
			bool flag = false;
			string[] array = cullings;
			foreach (string value in array)
			{
				if (item.name.Contains(value))
				{
					flag = true;
					break;
				}
			}
			if (!flag && item.name.Contains("mesh_") && !renderers.Contains(item))
			{
				renderers.Add(item);
			}
		}
		list.Clear();
		CollectionPool<List<SkinnedMeshRenderer>, SkinnedMeshRenderer>.Release(list);
	}

	private void SetProps()
	{
		EnsurePropertyBlock();
		foreach (SkinnedMeshRenderer renderer in renderers)
		{
			if (null == renderer)
			{
				continue;
			}
			tempSharedMaterials.Clear();
			renderer.GetSharedMaterials(tempSharedMaterials);
			float value = ((tempSharedMaterials.Count > 0 && tempSharedMaterials.get_Item(0) != null) ? tempSharedMaterials.get_Item(0).GetFloat(FadeClipID) : 1f);
			EffectUtility.SetFadeClip(props, value);
			for (int i = 1; i < tempSharedMaterials.Count; i++)
			{
				Material material = tempSharedMaterials.get_Item(i);
				if (!(material == null) && !(material.shader == null) && !IsPetCatchStencilMaterial(material))
				{
					renderer.AZSetPropertyBlock("FadeClipHelper", props, i);
				}
			}
		}
		tempSharedMaterials.Clear();
	}

	private void ClearProps()
	{
		if (renderers == null || props == null)
		{
			return;
		}
		foreach (SkinnedMeshRenderer renderer in renderers)
		{
			if (null == renderer)
			{
				continue;
			}
			props.Clear();
			tempSharedMaterials.Clear();
			renderer.GetSharedMaterials(tempSharedMaterials);
			for (int i = 1; i < tempSharedMaterials.Count; i++)
			{
				Material material = tempSharedMaterials.get_Item(i);
				if (!(material == null) && !(material.shader == null) && !IsPetCatchStencilMaterial(material))
				{
					renderer.AZSetPropertyBlock("FadeClipHelper", props, i);
				}
			}
		}
		tempSharedMaterials.Clear();
	}

	private void EnsurePropertyBlock()
	{
		if (props == null)
		{
			props = new MaterialPropertyBlock();
		}
	}

	private bool IsPetCatchStencilMaterial(Material mat)
	{
		if (!isPetCatch)
		{
			return false;
		}
		Shader shader = mat.shader;
		int instanceID = shader.GetInstanceID();
		if (s_isCharacterStencilShader.TryGetValue(instanceID, out var value))
		{
			return value;
		}
		value = shader.name.Contains("Character/Stencil");
		s_isCharacterStencilShader.Add(instanceID, value);
		return value;
	}
}
