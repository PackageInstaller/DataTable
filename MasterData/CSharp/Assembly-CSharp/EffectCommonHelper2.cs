using System.Collections.Generic;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Pool;

[ExecuteInEditMode]
[DefaultExecutionOrder(10)]
public class EffectCommonHelper2 : SubEffectBase
{
	[Header("Renderer")]
	public GameObject characterRoot;

	public Material material;

	public List<Material> materials = new List<Material>();

	public bool onlySkinedMeshRenderer;

	public bool excludeCharacterMesh;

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

	private readonly List<Material> tempSharedMaterials = new List<Material>();

	protected override void OnEnable()
	{
		base.OnEnable();
		if (characterRoot == null)
		{
			characterRoot = gameObject;
		}
		materials.Clear();
		CollectMaterials();
		SetMaterialParams();
	}

	private void OnDisable()
	{
		materials.Clear();
	}

	protected override void Bind(IModel model)
	{
		materials.Clear();
		characterRoot = model.gameObject;
		if (gameObject.activeSelf)
		{
			CollectMaterials();
			SetMaterialParams();
		}
	}

	protected override void UnBind()
	{
		materials.Clear();
	}

	private void Update()
	{
		SetMaterialParams();
	}

	private void CollectMaterials()
	{
		materials.Clear();
		if (characterRoot == null || material == null)
		{
			return;
		}
		string matName = material.name;
		if (onlySkinedMeshRenderer)
		{
			List<SkinnedMeshRenderer> list = CollectionPool<List<SkinnedMeshRenderer>, SkinnedMeshRenderer>.Get();
			characterRoot.GetComponentsInChildren(list);
			foreach (SkinnedMeshRenderer item in list)
			{
				CollectMaterials(item, matName);
			}
			list.Clear();
			CollectionPool<List<SkinnedMeshRenderer>, SkinnedMeshRenderer>.Release(list);
			return;
		}
		List<Renderer> list2 = CollectionPool<List<Renderer>, Renderer>.Get();
		characterRoot.GetComponentsInChildren(list2);
		foreach (Renderer item2 in list2)
		{
			CollectMaterials(item2, matName);
		}
		list2.Clear();
		CollectionPool<List<Renderer>, Renderer>.Release(list2);
	}

	private void CollectMaterials(Renderer r, string matName)
	{
		if (excludeCharacterMesh && r.name.Contains("mesh_"))
		{
			return;
		}
		tempSharedMaterials.Clear();
		r.GetSharedMaterials(tempSharedMaterials);
		foreach (Material tempSharedMaterial in tempSharedMaterials)
		{
			if ((bool)tempSharedMaterial && tempSharedMaterial.name.Contains(matName))
			{
				materials.Add(tempSharedMaterial);
			}
		}
		tempSharedMaterials.Clear();
	}

	private void SetMaterialParams()
	{
		foreach (Material material in materials)
		{
			if (!(material == null))
			{
				EffectUtility.EffectCommonArgs args = new EffectUtility.EffectCommonArgs
				{
					color = color,
					depthOffset = depthOffset,
					fresnelPower = fresnelPower,
					fresnelScale = fresnelScale,
					fresnelColor = fresnelColor,
					fresnelMode = fresnelMode
				};
				EffectUtility.SetEffectCommon(material, in args);
			}
		}
	}

	private void ClearMaterialParams()
	{
	}
}
