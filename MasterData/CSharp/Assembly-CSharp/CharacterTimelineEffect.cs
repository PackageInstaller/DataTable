using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class CharacterTimelineEffect : MonoBehaviour
{
	[Header("Face Gradient")]
	public Color gradientColor = Color.white;

	[Range(0f, 2f)]
	public float gradientValue;

	[Range(0.001f, 0.5f)]
	public float gradientSmoothness = 0.3f;

	private List<Material> allMat = new List<Material>();

	private int _UseTimelineEffect = Shader.PropertyToID("_UseTimelineEffect");

	private int _FaceGradientColor = Shader.PropertyToID("_FaceGradientColor");

	private int _GradientValue = Shader.PropertyToID("_GradientValue");

	private int _GradientSmoothness = Shader.PropertyToID("_GradientSmoothness");

	private bool isStart = true;

	private void OnEnable()
	{
		isStart = true;
	}

	private void Update()
	{
		if (isStart)
		{
			GetAllMat();
		}
		SetCharacterParam();
	}

	public void GetAllMat()
	{
		allMat.Clear();
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Material[] sharedMaterials = componentsInChildren[i].sharedMaterials;
			foreach (Material item in sharedMaterials)
			{
				allMat.Add(item);
			}
		}
		isStart = false;
	}

	private void OnDisable()
	{
		foreach (Material item in allMat)
		{
			if (!(item == null))
			{
				item.SetFloat(_UseTimelineEffect, 0f);
			}
		}
	}

	public void SetCharacterParam()
	{
		foreach (Material item in allMat)
		{
			if (!(item == null))
			{
				item.SetFloat(_UseTimelineEffect, 1f);
				item.SetColor(_FaceGradientColor, gradientColor);
				item.SetFloat(_GradientValue, gradientValue);
				item.SetFloat(_GradientSmoothness, gradientSmoothness);
			}
		}
	}
}
