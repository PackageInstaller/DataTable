using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TrainingMaterialSet;

public class TrainingLevelMaterialsDarken : MonoBehaviour
{
	[Serializable]
	public struct MaterialProperty
	{
		public bool isEffectMat;

		public Material mat;

		public string smoothnessName;

		public float smoothness;

		public string baseColorName;

		public Color baseColor;

		public string emisionColorName;

		public Color emisionColor;
	}

	[JDIMOFDFJIA]
	public List<MaterialProperty> matProps;

	public List<Renderer> exceptRenderers;

	[Range(0f, 1f)]
	public float lerp;

	[Range(0f, 1f)]
	public float baseColorScale = 1f;

	[Range(0f, 2f)]
	public float emissionColorScale = 1f;

	[Range(0f, 1f)]
	public float smoothnessScale = 1f;

	[Range(0f, 1f)]
	public float effectBaseColorScale = 1f;

	public int materialCount;

	private List<Renderer> AJIMMKEHFMD;

	private float NOEONPADLCJ;

	private void Update()
	{
	}

	public void ABJEMBJNIND()
	{
		lerp = 0f;
		foreach (MaterialProperty matProp in matProps)
		{
			if (!(matProp.mat == null))
			{
				if (matProp.smoothnessName != string.Empty)
				{
					matProp.mat.SetFloat(matProp.smoothnessName, matProp.smoothness);
				}
				if (matProp.baseColorName != string.Empty)
				{
					matProp.mat.SetColor(matProp.baseColorName, matProp.baseColor);
				}
				if (matProp.emisionColorName != string.Empty)
				{
					matProp.mat.SetColor(matProp.emisionColorName, matProp.emisionColor);
				}
			}
		}
	}

	private unsafe void OnDisable()
	{
		//IL_0003: Invalid comparison between Unknown and F8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((double)/*Error near IL_0005: Stack underflow*/ <= *(double*)(nint)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void BELAEHFJCEE()
	{
		AJIMMKEHFMD = GetComponentsInChildren<Renderer>().ToList();
		matProps = new List<MaterialProperty>();
		foreach (Renderer item2 in AJIMMKEHFMD)
		{
			if (!exceptRenderers.Contains(item2))
			{
				MaterialProperty item = default;
				Material material = (item.mat = item2.sharedMaterial);
				bool flag = true;
				switch (material.shader.name)
				{
				case "gf_shader/scene/env_unlit":
					item.isEffectMat = false;
					item.baseColorName = "_BaseColor";
					item.baseColor = material.GetColor(item.baseColorName);
					break;
				case "gf_shader/scene/pbr_env_standard":
					item.isEffectMat = false;
					item.baseColorName = "_BaseColor";
					item.baseColor = material.GetColor(item.baseColorName);
					item.emisionColorName = "_EmissionColor";
					item.emisionColor = material.GetColor(item.emisionColorName);
					item.smoothnessName = "_Smoothness";
					item.smoothness = material.GetFloat(item.smoothnessName);
					break;
				case "gf_shader/vfx/Particle_Base_Bland_Fast":
					item.isEffectMat = true;
					item.baseColorName = "_FixColor";
					item.baseColor = material.GetColor(item.baseColorName);
					break;
				default:
					flag = false;
					break;
				}
				if (flag && !matProps.Contains(item))
				{
					matProps.Add(item);
				}
			}
		}
		materialCount = matProps.Count;
	}

	private unsafe void OnDestroy()
	{
		//IL_0003: Invalid comparison between Unknown and F8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((double)/*Error near IL_0005: Stack underflow*/ <= *(double*)(nint)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void MHNKOHJPJHE()
	{
		if (NOEONPADLCJ == lerp)
		{
			return;
		}
		float t = (float)Math.Round(lerp, 2);
		foreach (MaterialProperty matProp in matProps)
		{
			if (matProp.mat == null)
			{
				continue;
			}
			if (!matProp.isEffectMat)
			{
				if (matProp.baseColorName != string.Empty)
				{
					matProp.mat.SetColor(matProp.baseColorName, Color.Lerp(matProp.baseColor, baseColorScale * matProp.baseColor, t));
				}
			}
			else if (matProp.baseColorName != string.Empty)
			{
				matProp.mat.SetColor(matProp.baseColorName, Color.Lerp(matProp.baseColor, effectBaseColorScale * matProp.baseColor, t));
			}
			if (matProp.smoothnessName != string.Empty)
			{
				matProp.mat.SetFloat(matProp.smoothnessName, Mathf.Lerp(matProp.smoothness, smoothnessScale * matProp.smoothness, t));
			}
			if (matProp.emisionColorName != string.Empty)
			{
				matProp.mat.SetColor(matProp.emisionColorName, Color.Lerp(matProp.emisionColor, emissionColorScale * matProp.emisionColor, t));
			}
		}
		NOEONPADLCJ = lerp;
	}

	private void Start()
	{
		materialCount = matProps.Count;
	}
}
