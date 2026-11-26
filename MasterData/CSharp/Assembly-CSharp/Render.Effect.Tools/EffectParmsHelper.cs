using System.Collections.Generic;
using UnityEngine;

namespace Render.Effect.Tools;

[RequireComponent(typeof(EffectMaterialHelper))]
[ExecuteInEditMode]
public class EffectParmsHelper : MonoBehaviour
{
	public enum ControlType
	{
		ByMaterial,
		ByRenderer
	}

	public ControlType controlType;

	public Material targetMaterial;

	public List<Material> targetMaterials = new List<Material>();

	public Renderer targetRenderer;

	public int materialIndex;

	public List<Renderer> targetRenderers = new List<Renderer>();

	public List<int> materialIndexs = new List<int>();

	[Space]
	[Header("Float")]
	[Space]
	public bool useParam1;

	public string param1Name = "_AlphaIntensity";

	public float param1Value = 1f;

	public bool useParam2;

	public string param2Name = "";

	public float param2Value = 1f;

	public bool useParam3;

	public string param3Name = "";

	public float param3Value = 1f;

	[Space]
	[Header("Color")]
	[Space]
	public bool useColorParam1;

	public string paramColor1Name = "_Color";

	[ColorUsage(true, true)]
	public Color paramColor1Value = Color.white;

	public bool useColorParam2;

	public string paramColor2Name = "";

	[ColorUsage(true, true)]
	public Color paramColor2Value = Color.white;

	public bool useColorParam3;

	public string paramColor3Name = "";

	[ColorUsage(true, true)]
	public Color paramColor3Value = Color.white;

	private List<Material> _controlMaterials = new List<Material>();

	public void ChangeTargetToList()
	{
		if (controlType == ControlType.ByMaterial && targetMaterial != null && !targetMaterials.Contains(targetMaterial))
		{
			targetMaterials.Add(targetMaterial);
			targetMaterial = null;
		}
		else if (controlType == ControlType.ByRenderer && targetRenderer != null && !targetRenderers.Contains(targetRenderer))
		{
			targetRenderers.Add(targetRenderer);
			materialIndexs.Add(materialIndex);
		}
	}

	private void OnEnable()
	{
		ChangeTargetToList();
	}

	private void OnValidate()
	{
		SetControlMaterial();
	}

	private void SetControlMaterial()
	{
		_controlMaterials.Clear();
		if (controlType == ControlType.ByRenderer)
		{
			if (targetRenderers != null)
			{
				for (int i = 0; i < targetRenderers.Count; i++)
				{
					_controlMaterials.Add(targetRenderers.get_Item(i).sharedMaterials[materialIndexs.get_Item(i)]);
				}
			}
			return;
		}
		EffectMaterialHelper[] components = GetComponents<EffectMaterialHelper>();
		if (components != null && components.Length != 0)
		{
			EffectMaterialHelper[] array = components;
			foreach (EffectMaterialHelper effectMaterialHelper in array)
			{
				_controlMaterials.Add(effectMaterialHelper.insMaterial);
			}
		}
		if (targetMaterials != null)
		{
			for (int k = 0; k < targetMaterials.Count; k++)
			{
				_controlMaterials.Add(targetMaterials.get_Item(k));
			}
		}
	}

	private void Update()
	{
		SetControlMaterial();
		if (_controlMaterials == null)
		{
			return;
		}
		foreach (Material controlMaterial in _controlMaterials)
		{
			if (!(controlMaterial == null))
			{
				if (useParam1)
				{
					controlMaterial.SetFloat(param1Name, param1Value);
				}
				if (useParam2)
				{
					controlMaterial.SetFloat(param2Name, param2Value);
				}
				if (useParam3)
				{
					controlMaterial.SetFloat(param3Name, param3Value);
				}
				if (useColorParam1)
				{
					controlMaterial.SetColor(paramColor1Name, paramColor1Value);
				}
				if (useColorParam2)
				{
					controlMaterial.SetColor(paramColor2Name, paramColor2Value);
				}
				if (useColorParam3)
				{
					controlMaterial.SetColor(paramColor3Name, paramColor3Value);
				}
			}
		}
	}
}
