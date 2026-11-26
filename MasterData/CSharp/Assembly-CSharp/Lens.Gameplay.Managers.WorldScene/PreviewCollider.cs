using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Lens.Gameplay.Managers.WorldScene;

public class PreviewCollider : MonoBehaviour
{
	private void Start()
	{
		transform.parent = null;
		transform.position = Vector3.zero;
		transform.eulerAngles = Vector3.zero;
		transform.localScale = Vector3.one;
		AutoAddCustomCollider();
		CustomCollider[] array = Object.FindObjectsOfType<CustomCollider>();
		foreach (CustomCollider customCollider in array)
		{
			InitCollider(customCollider);
		}
	}

	public static List<GameObject> GetAllRootObjects()
	{
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < SceneManager.sceneCount; i++)
		{
			GameObject[] rootGameObjects = SceneManager.GetSceneAt(i).GetRootGameObjects();
			foreach (GameObject item in rootGameObjects)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private List<CustomCollider> AutoAddCustomCollider()
	{
		List<CustomCollider> list = new List<CustomCollider>();
		ColliderIgnoreShaderConfig colliderIgnoreShaderConfig = Object.FindObjectOfType<ColliderIgnoreShaderConfig>();
		List<Renderer> list2 = new List<Renderer>();
		List<LODGroup> list3 = new List<LODGroup>();
		List<CustomLodGroup> list4 = new List<CustomLodGroup>();
		foreach (GameObject allRootObject in GetAllRootObjects())
		{
			List<Transform> list5 = new List<Transform>();
			Transform item = allRootObject.transform.FindInChildrenTransform("[Model]", includeHidden: false);
			list5.Add(item);
			foreach (Transform item2 in list5)
			{
				if (!(item2 != null) || !item2.gameObject.activeInHierarchy)
				{
					continue;
				}
				for (int i = 0; i < item2.childCount; i++)
				{
					Transform child = item2.GetChild(i);
					if (!child.gameObject.activeInHierarchy || ((child.gameObject.name == "[Standalone]" || child.gameObject.name == "[Mobile]") && child.gameObject.name != "[Standalone]"))
					{
						continue;
					}
					list2.AddRange(child.GetComponentsInChildren<Renderer>());
					list3.AddRange(child.GetComponentsInChildren<LODGroup>());
					CustomLodGroup[] componentsInChildren = child.GetComponentsInChildren<CustomLodGroup>();
					CustomLodGroup[] array = componentsInChildren;
					for (int j = 0; j < array.Length; j++)
					{
						Component[] componentsInChildren2 = array[j].gameObject.GetComponentsInChildren<Component>(includeInactive: true);
						foreach (Component component in componentsInChildren2)
						{
							if (!component.gameObject.activeInHierarchy && component is Renderer)
							{
								list2.Add(component as Renderer);
							}
						}
					}
					list4.AddRange(componentsInChildren);
				}
			}
		}
		HashSet<Renderer> hashSet = new HashSet<Renderer>();
		foreach (LODGroup item3 in list3)
		{
			if (!(item3 != null))
			{
				continue;
			}
			LOD[] lODs = item3.GetLODs();
			for (int l = 0; l < lODs.Length; l++)
			{
				LOD lOD = lODs[l];
				if (lOD.renderers == null)
				{
					continue;
				}
				Renderer[] renderers = lOD.renderers;
				foreach (Renderer renderer in renderers)
				{
					if (renderer != null)
					{
						hashSet.Add(renderer);
					}
				}
			}
			if (!(item3.GetComponent<CustomCollider>() == null) || !(item3.GetComponent<ColliderIgnore>() == null) || !(item3.GetComponentInParent<ColliderIgnore>() == null))
			{
				continue;
			}
			bool flag = true;
			if (colliderIgnoreShaderConfig != null && colliderIgnoreShaderConfig.ignoreList != null && colliderIgnoreShaderConfig.ignoreList.Count > 0)
			{
				LOD[] lODs2 = item3.GetLODs();
				if (lODs2 != null)
				{
					LOD[] array2 = lODs2;
					for (int j = 0; j < array2.Length; j++)
					{
						LOD lOD2 = array2[j];
						if (lOD2.renderers != null)
						{
							Renderer[] renderers = lOD2.renderers;
							foreach (Renderer renderer2 in renderers)
							{
								if (renderer2 != null)
								{
									Material[] sharedMaterials = renderer2.sharedMaterials;
									foreach (Material material in sharedMaterials)
									{
										if (material != null && material.shader != null && !colliderIgnoreShaderConfig.ignoreList.Contains(material.shader))
										{
											flag = false;
											break;
										}
									}
								}
								if (!flag)
								{
									break;
								}
							}
						}
						if (!flag)
						{
							break;
						}
					}
				}
			}
			else
			{
				flag = false;
			}
			if (!flag)
			{
				list.Add(item3.gameObject.AddComponent<CustomCollider>());
			}
		}
		foreach (CustomLodGroup item4 in list4)
		{
			if (!(item4 != null))
			{
				continue;
			}
			CustomLod[] lODs3 = item4.GetLODs();
			foreach (CustomLod customLod in lODs3)
			{
				if (customLod.renderers == null)
				{
					continue;
				}
				Renderer[] renderers = customLod.renderers;
				foreach (Renderer renderer3 in renderers)
				{
					if (renderer3 != null)
					{
						hashSet.Add(renderer3);
					}
				}
			}
			if (!(item4.GetComponent<CustomCollider>() == null) || !(item4.GetComponent<ColliderIgnore>() == null) || !(item4.GetComponentInParent<ColliderIgnore>() == null))
			{
				continue;
			}
			bool flag2 = true;
			if (colliderIgnoreShaderConfig != null && colliderIgnoreShaderConfig.ignoreList != null && colliderIgnoreShaderConfig.ignoreList.Count > 0)
			{
				CustomLod[] lODs4 = item4.GetLODs();
				if (lODs4 != null)
				{
					CustomLod[] array3 = lODs4;
					foreach (CustomLod customLod2 in array3)
					{
						if (customLod2.renderers != null)
						{
							Renderer[] renderers = customLod2.renderers;
							foreach (Renderer renderer4 in renderers)
							{
								if (renderer4 != null)
								{
									Material[] sharedMaterials = renderer4.sharedMaterials;
									foreach (Material material2 in sharedMaterials)
									{
										if (material2 != null && material2.shader != null && !colliderIgnoreShaderConfig.ignoreList.Contains(material2.shader))
										{
											flag2 = false;
											break;
										}
									}
								}
								if (!flag2)
								{
									break;
								}
							}
						}
						if (!flag2)
						{
							break;
						}
					}
				}
			}
			else
			{
				flag2 = false;
			}
			if (!flag2)
			{
				list.Add(item4.gameObject.AddComponent<CustomCollider>());
			}
		}
		foreach (Renderer item5 in list2)
		{
			if (hashSet.Contains(item5) || !(item5.GetComponent<CustomCollider>() == null) || !(item5.GetComponent<ColliderIgnore>() == null) || !(item5.GetComponentInParent<ColliderIgnore>() == null))
			{
				continue;
			}
			bool flag3 = true;
			if (colliderIgnoreShaderConfig != null && colliderIgnoreShaderConfig.ignoreList != null && colliderIgnoreShaderConfig.ignoreList.Count > 0)
			{
				Material[] sharedMaterials = item5.sharedMaterials;
				foreach (Material material3 in sharedMaterials)
				{
					if (material3 != null && material3.shader != null && !colliderIgnoreShaderConfig.ignoreList.Contains(material3.shader))
					{
						flag3 = false;
						break;
					}
				}
			}
			else
			{
				flag3 = false;
			}
			if (!flag3)
			{
				list.Add(item5.gameObject.AddComponent<CustomCollider>());
			}
		}
		return list;
	}

	private void InitCollider(CustomCollider customCollider)
	{
		if (customCollider.ColliderTypeByPlatform == EColliderType.Box)
		{
			GameObject gameObject = new GameObject("[box-collider-" + customCollider.gameObject.name + "]");
			gameObject.transform.SetParent(transform);
			BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();
			boxCollider.center = customCollider.CenterByPlatform;
			boxCollider.size = customCollider.SizeByPlatform;
			boxCollider.isTrigger = customCollider.isTrigger;
			gameObject.transform.localPosition = customCollider.transform.position;
			gameObject.transform.eulerAngles = customCollider.transform.eulerAngles;
			gameObject.transform.localScale = customCollider.transform.lossyScale;
		}
		else if (customCollider.ColliderTypeByPlatform == EColliderType.Sphere)
		{
			GameObject gameObject2 = new GameObject("[sphere-collider-" + customCollider.gameObject.name + "]");
			gameObject2.transform.SetParent(transform);
			SphereCollider sphereCollider = gameObject2.AddComponent<SphereCollider>();
			sphereCollider.center = customCollider.CenterByPlatform;
			sphereCollider.radius = customCollider.RadiusByPlatform;
			sphereCollider.isTrigger = customCollider.isTrigger;
			gameObject2.transform.localPosition = customCollider.transform.position;
			gameObject2.transform.eulerAngles = customCollider.transform.eulerAngles;
			gameObject2.transform.localScale = customCollider.transform.lossyScale;
		}
		else if (customCollider.ColliderTypeByPlatform == EColliderType.Capsule)
		{
			GameObject gameObject3 = new GameObject("[capsule-collider-" + customCollider.gameObject.name + "]");
			gameObject3.transform.SetParent(transform);
			CapsuleCollider capsuleCollider = gameObject3.AddComponent<CapsuleCollider>();
			capsuleCollider.center = customCollider.CenterByPlatform;
			capsuleCollider.radius = customCollider.RadiusByPlatform;
			capsuleCollider.isTrigger = customCollider.isTrigger;
			capsuleCollider.height = customCollider.HeightByPlatform;
			capsuleCollider.direction = (int)customCollider.CapsuleDirectionByPlatform;
			gameObject3.transform.localPosition = customCollider.transform.position;
			gameObject3.transform.eulerAngles = customCollider.transform.eulerAngles;
			gameObject3.transform.localScale = customCollider.transform.lossyScale;
		}
		else
		{
			if (customCollider.LodMeshesByPlatform.Count <= 0)
			{
				return;
			}
			Meshes meshes = customCollider.LodMeshesByPlatform.get_Item(0);
			if (meshes == null)
			{
				return;
			}
			foreach (MeshFilter mesh in meshes.meshes)
			{
				if ((bool)mesh && mesh.gameObject.activeInHierarchy && (bool)mesh.sharedMesh)
				{
					MeshCollider meshCollider = mesh.gameObject.AddComponent<MeshCollider>();
					meshCollider.sharedMesh = mesh.sharedMesh;
					meshCollider.convex = customCollider.convex;
					meshCollider.isTrigger = customCollider.isTrigger;
				}
			}
		}
	}
}
