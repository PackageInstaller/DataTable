using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class CharacterRimSetter : MonoBehaviour
{
	public List<GameObject> characterList = new List<GameObject>();

	private List<Material> materialList = new List<Material>();

	[Header("RimLight")]
	public Color rimColor = Color.white;

	[Range(0f, 10f)]
	public float rimLightIntensity = 1f;

	[Range(0f, 1f)]
	public float fresnelMin = 0.6f;

	[Range(0f, 1f)]
	public float fresnelMax = 0.9f;

	private int oldListCount;

	private int _RimColor = Shader.PropertyToID("_RimColor");

	private int _RimIntensity = Shader.PropertyToID("_RimIntensity");

	private int _FresnelMin = Shader.PropertyToID("_FresnelMin");

	private int _FresnelMax = Shader.PropertyToID("_FresnelMax");

	private void OnEnable()
	{
		oldListCount = characterList.Count;
		GetAllMaterial();
	}

	private void Update()
	{
		if (oldListCount != characterList.Count)
		{
			GetAllMaterial();
			oldListCount = characterList.Count;
		}
		fresnelMin = Mathf.Clamp(fresnelMin, 0f, fresnelMax - 0.001f);
		SetMaterialsProperty();
	}

	private void OnDisable()
	{
		foreach (Material material in materialList)
		{
			material.SetFloat(_RimIntensity, 0f);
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
			Renderer[] componentsInChildren = character.GetComponentsInChildren<Renderer>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				Material[] materials = componentsInChildren[i].materials;
				foreach (Material item in materials)
				{
					if (!materialList.Contains(item))
					{
						materialList.Add(item);
					}
				}
			}
		}
	}

	private void SetMaterialsProperty()
	{
		foreach (Material material in materialList)
		{
			material.SetColor(_RimColor, rimColor);
			material.SetFloat(_RimIntensity, rimLightIntensity);
			material.SetFloat(_FresnelMax, fresnelMax);
			material.SetFloat(_FresnelMin, fresnelMin);
		}
	}
}
