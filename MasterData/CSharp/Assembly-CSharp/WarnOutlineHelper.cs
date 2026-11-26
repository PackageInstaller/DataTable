using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class WarnOutlineHelper : MonoBehaviour
{
	public Material FriendMaterial;

	public List<GameObject> FriendObjs = new List<GameObject>();

	public Material EnemyMaterial;

	public List<GameObject> EnemyObjs = new List<GameObject>();

	private List<Material> tempMaterials = new List<Material>();

	public void Clear()
	{
		FriendObjs.Clear();
		EnemyObjs.Clear();
	}

	public void EnableEffect()
	{
		if ((bool)FriendMaterial)
		{
			foreach (GameObject friendObj in FriendObjs)
			{
				EnableEffect(friendObj, FriendMaterial);
			}
		}
		if (!EnemyMaterial)
		{
			return;
		}
		foreach (GameObject enemyObj in EnemyObjs)
		{
			EnableEffect(enemyObj, EnemyMaterial);
		}
	}

	public void DisableEffect()
	{
		if ((bool)FriendMaterial)
		{
			foreach (GameObject friendObj in FriendObjs)
			{
				DisableEffect(friendObj, FriendMaterial);
			}
		}
		if (!EnemyMaterial)
		{
			return;
		}
		foreach (GameObject enemyObj in EnemyObjs)
		{
			DisableEffect(enemyObj, EnemyMaterial);
		}
	}

	public void AddFriendObj(GameObject obj)
	{
		FriendObjs.Add(obj);
		EnableEffect(obj, FriendMaterial);
	}

	public void RemoveFriendObj(GameObject obj)
	{
		FriendObjs.Remove(obj);
		DisableEffect(obj, FriendMaterial);
	}

	public void AddEnemyObj(GameObject obj)
	{
		EnemyObjs.Add(obj);
		EnableEffect(obj, EnemyMaterial);
	}

	public void RemoveEnemyObj(GameObject obj)
	{
		EnemyObjs.Remove(obj);
		DisableEffect(obj, EnemyMaterial);
	}

	private void EnableEffect(GameObject obj, Material material)
	{
		SkinnedMeshRenderer[] componentsInChildren = obj.GetComponentsInChildren<SkinnedMeshRenderer>();
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
		{
			tempMaterials.Clear();
			tempMaterials.AddRange(skinnedMeshRenderer.sharedMaterials.Where((Material x) => x));
			if (!tempMaterials.Find((Material x) => x.name == material.name))
			{
				Material material2 = new Material(material);
				material2.name = material.name;
				tempMaterials.Add(material2);
			}
			skinnedMeshRenderer.sharedMaterials = tempMaterials.ToArray();
		}
	}

	private void DisableEffect(GameObject obj, Material material)
	{
		SkinnedMeshRenderer[] componentsInChildren = obj.GetComponentsInChildren<SkinnedMeshRenderer>();
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
		{
			tempMaterials.Clear();
			tempMaterials.AddRange(skinnedMeshRenderer.sharedMaterials.Where((Material x) => x));
			Material material2 = tempMaterials.Find((Material x) => x.name == material.name);
			if ((object)material2 != null)
			{
				tempMaterials.Remove(material2);
				Object.Destroy(material2);
			}
			skinnedMeshRenderer.sharedMaterials = tempMaterials.ToArray();
		}
	}
}
