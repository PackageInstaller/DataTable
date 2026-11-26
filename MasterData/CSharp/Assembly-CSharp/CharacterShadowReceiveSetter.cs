using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class CharacterShadowReceiveSetter : MonoBehaviour
{
	public List<GameObject> characterList = new List<GameObject>();

	public List<Material> materialList = new List<Material>();

	private int _DisableShadowReceive = Shader.PropertyToID("_DisableShadowReceive");

	private void Update()
	{
		GetAllMaterial();
		foreach (Material material in materialList)
		{
			material.SetFloat(_DisableShadowReceive, 1f);
			material.EnableKeyword("_DISABLE_SHADOW_RECEIVE");
		}
	}

	private void OnDisable()
	{
		foreach (Material material in materialList)
		{
			if (material != null)
			{
				material.SetFloat(_DisableShadowReceive, 0f);
				material.DisableKeyword("_DISABLE_SHADOW_RECEIVE");
			}
		}
	}

	public void GetAllMaterial()
	{
		materialList.Clear();
		foreach (GameObject character in characterList)
		{
			if (character == null)
			{
				continue;
			}
			SkinnedMeshRenderer[] componentsInChildren = character.GetComponentsInChildren<SkinnedMeshRenderer>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				Material[] sharedMaterials = componentsInChildren[i].sharedMaterials;
				foreach (Material material in sharedMaterials)
				{
					if (material != null && !materialList.Contains(material))
					{
						materialList.Add(material);
					}
				}
			}
		}
	}
}
