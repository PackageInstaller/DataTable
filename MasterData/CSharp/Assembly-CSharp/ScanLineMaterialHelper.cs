using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Pool;

[ExecuteInEditMode]
[DefaultExecutionOrder(5)]
public class ScanLineMaterialHelper : SubEffectBase
{
	[Header("Renderer")]
	public GameObject root;

	public List<Renderer> renderers = new List<Renderer>();

	public string[] cullings = new string[0];

	public Material material;

	[Header("Debug")]
	public bool useSharedMaterial;

	public bool removeMaterial;

	private readonly List<Material> tempSharedMaterials = new List<Material>();

	protected override void OnEnable()
	{
		base.OnEnable();
		if (root == null)
		{
			root = gameObject;
		}
		renderers.Clear();
		if (gameObject.activeSelf)
		{
			CollectRenderer();
			AddMaterial();
		}
	}

	public void Initialize()
	{
		renderers.Clear();
		if (gameObject.activeSelf)
		{
			CollectRenderer();
			AddMaterial();
		}
	}

	private void OnDisable()
	{
		if (removeMaterial)
		{
			RemoveMaterial();
		}
		renderers.Clear();
	}

	private void Update()
	{
	}

	public void CollectRenderer()
	{
		renderers.Clear();
		if (root == null)
		{
			return;
		}
		List<Renderer> list = CollectionPool<List<Renderer>, Renderer>.Get();
		root.GetComponentsInChildren(list);
		foreach (Renderer item in list)
		{
			string text = item.name;
			bool flag = false;
			int length = text.Length;
			if (cullings != null)
			{
				for (int i = 0; i < cullings.Length; i++)
				{
					string text2 = cullings[i];
					if (text2 != null)
					{
						int length2 = text2.Length;
						if (length <= length2 && text.IndexOf(text2, StringComparison.Ordinal) >= 0)
						{
							flag = true;
							break;
						}
					}
				}
			}
			if (text.IndexOf("_sl", StringComparison.Ordinal) >= 0 && !flag)
			{
				renderers.Add(item);
			}
		}
		CollectionPool<List<Renderer>, Renderer>.Release(list);
	}

	private void AddMaterial()
	{
		if (this.material == null)
		{
			return;
		}
		string value = this.material.name;
		foreach (Renderer renderer in renderers)
		{
			if (renderer == null)
			{
				continue;
			}
			tempSharedMaterials.Clear();
			renderer.GetSharedMaterials(tempSharedMaterials);
			bool flag = false;
			for (int num = tempSharedMaterials.Count - 1; num >= 0; num--)
			{
				Material material = tempSharedMaterials.get_Item(num);
				if (!(material == null) && material.name.Contains(value))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				tempSharedMaterials.Add(useSharedMaterial ? this.material : new Material(this.material));
				renderer.SetSharedMaterials(tempSharedMaterials);
			}
		}
	}

	private void RemoveMaterial()
	{
		if (this.material == null || root == null)
		{
			return;
		}
		string value = this.material.name;
		bool flag = true;
		EffectMaterialHelper[] componentsInChildren = root.GetComponentsInChildren<EffectMaterialHelper>();
		foreach (EffectMaterialHelper effectMaterialHelper in componentsInChildren)
		{
			if (effectMaterialHelper.GetInstanceID() != GetInstanceID() && effectMaterialHelper.material != null && effectMaterialHelper.material.name.Contains(value))
			{
				flag = false;
			}
		}
		if (!flag)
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
			int count = tempSharedMaterials.Count;
			for (int num = tempSharedMaterials.Count - 1; num >= 0; num--)
			{
				Material material = tempSharedMaterials.get_Item(num);
				if (!(material == null) && material.name.Contains(value))
				{
					tempSharedMaterials.RemoveAt(num);
				}
			}
			if (tempSharedMaterials.Count != count)
			{
				renderer.SetSharedMaterials(tempSharedMaterials);
			}
		}
	}
}
