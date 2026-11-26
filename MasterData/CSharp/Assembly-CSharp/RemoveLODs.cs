using System.Collections.Generic;
using AzurEngine.Streaming.HLOD.Runtime;
using Lens.Gameplay.Managers.WorldScene;
using UnityEngine;

public class RemoveLODs : MonoBehaviour
{
	public int keepLevel;

	public bool removed;

	public bool destoryed;

	[SerializeField]
	[Space(4f)]
	private List<Renderer> renderersToRemove = new List<Renderer>();

	private void Remove()
	{
		renderersToRemove.Clear();
		LODGroup[] componentsInChildren = gameObject.GetComponentsInChildren<LODGroup>();
		foreach (LODGroup lODGroup in componentsInChildren)
		{
			for (int j = 0; j < lODGroup.lodCount; j++)
			{
				bool flag = j == keepLevel || (keepLevel > j && j == lODGroup.lodCount - 1);
				Renderer[] renderers = lODGroup.GetLODs()[j].renderers;
				foreach (Renderer renderer in renderers)
				{
					if (!flag)
					{
						renderersToRemove.Add(renderer);
					}
					if (renderer?.gameObject != null)
					{
						renderer.gameObject.SetActive(flag);
					}
				}
			}
			lODGroup.enabled = false;
		}
		LODController[] componentsInChildren2 = gameObject.GetComponentsInChildren<LODController>();
		for (int i = 0; i < componentsInChildren2.Length; i++)
		{
			componentsInChildren2[i].enabled = false;
		}
		CustomCollider[] componentsInChildren3 = gameObject.GetComponentsInChildren<CustomCollider>();
		for (int i = 0; i < componentsInChildren3.Length; i++)
		{
			componentsInChildren3[i].enabled = false;
		}
		CollisionSoundTag[] componentsInChildren4 = gameObject.GetComponentsInChildren<CollisionSoundTag>();
		for (int i = 0; i < componentsInChildren4.Length; i++)
		{
			componentsInChildren4[i].enabled = false;
		}
		MeshCollider[] componentsInChildren5 = gameObject.GetComponentsInChildren<MeshCollider>();
		for (int i = 0; i < componentsInChildren5.Length; i++)
		{
			componentsInChildren5[i].enabled = false;
		}
		MeshFilter[] componentsInChildren6 = gameObject.GetComponentsInChildren<MeshFilter>(includeInactive: true);
		foreach (MeshFilter meshFilter in componentsInChildren6)
		{
			if (meshFilter.gameObject.name.ToLower().Contains("collision"))
			{
				meshFilter.gameObject.SetActive(value: false);
			}
		}
		removed = true;
	}

	private void Revert()
	{
		LODGroup[] componentsInChildren = gameObject.GetComponentsInChildren<LODGroup>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = true;
		}
		foreach (Renderer item in renderersToRemove)
		{
			item.gameObject.SetActive(value: true);
		}
		renderersToRemove.Clear();
		LODController[] componentsInChildren2 = gameObject.GetComponentsInChildren<LODController>(includeInactive: true);
		for (int i = 0; i < componentsInChildren2.Length; i++)
		{
			componentsInChildren2[i].enabled = true;
		}
		CustomCollider[] componentsInChildren3 = gameObject.GetComponentsInChildren<CustomCollider>(includeInactive: true);
		for (int i = 0; i < componentsInChildren3.Length; i++)
		{
			componentsInChildren3[i].enabled = true;
		}
		CollisionSoundTag[] componentsInChildren4 = gameObject.GetComponentsInChildren<CollisionSoundTag>(includeInactive: true);
		for (int i = 0; i < componentsInChildren4.Length; i++)
		{
			componentsInChildren4[i].enabled = true;
		}
		MeshCollider[] componentsInChildren5 = gameObject.GetComponentsInChildren<MeshCollider>(includeInactive: true);
		for (int i = 0; i < componentsInChildren5.Length; i++)
		{
			componentsInChildren5[i].enabled = true;
		}
		MeshFilter[] componentsInChildren6 = gameObject.GetComponentsInChildren<MeshFilter>(includeInactive: true);
		foreach (MeshFilter meshFilter in componentsInChildren6)
		{
			if (meshFilter.gameObject.name.ToLower().Contains("collision"))
			{
				meshFilter.gameObject.SetActive(value: true);
			}
		}
		removed = false;
	}

	private void Destory()
	{
		foreach (Renderer item in renderersToRemove)
		{
			Object.DestroyImmediate(item.gameObject);
		}
		renderersToRemove.Clear();
		LODGroup[] componentsInChildren = gameObject.GetComponentsInChildren<LODGroup>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Object.DestroyImmediate(componentsInChildren[i]);
		}
		LODController[] componentsInChildren2 = gameObject.GetComponentsInChildren<LODController>(includeInactive: true);
		for (int i = 0; i < componentsInChildren2.Length; i++)
		{
			Object.DestroyImmediate(componentsInChildren2[i]);
		}
		CustomCollider[] componentsInChildren3 = gameObject.GetComponentsInChildren<CustomCollider>(includeInactive: true);
		for (int i = 0; i < componentsInChildren3.Length; i++)
		{
			Object.DestroyImmediate(componentsInChildren3[i]);
		}
		CollisionSoundTag[] componentsInChildren4 = gameObject.GetComponentsInChildren<CollisionSoundTag>(includeInactive: true);
		for (int i = 0; i < componentsInChildren4.Length; i++)
		{
			Object.DestroyImmediate(componentsInChildren4[i]);
		}
		MeshCollider[] componentsInChildren5 = gameObject.GetComponentsInChildren<MeshCollider>(includeInactive: true);
		for (int i = 0; i < componentsInChildren5.Length; i++)
		{
			Object.DestroyImmediate(componentsInChildren5[i]);
		}
		MeshFilter[] componentsInChildren6 = gameObject.GetComponentsInChildren<MeshFilter>(includeInactive: true);
		foreach (MeshFilter meshFilter in componentsInChildren6)
		{
			if (meshFilter.gameObject.name.ToLower().Contains("collision"))
			{
				Object.DestroyImmediate(meshFilter.gameObject);
			}
		}
		destoryed = true;
	}
}
