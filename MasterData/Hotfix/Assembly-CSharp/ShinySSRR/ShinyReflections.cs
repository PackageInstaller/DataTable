using System;
using System.Collections.Generic;
using UnityEngine;

namespace ShinySSRR;

[ExecuteInEditMode]
public class ShinyReflections : MonoBehaviour
{
	public class EHMOMHCJCAE
	{
		public Renderer PIKMELFJMGI;

		public Material[] EHCDBDADGOM;

		public readonly List<Material> OFFPMPMEDHD = new List<Material>();

		private readonly List<Material> BPIGFMCHBPA = new List<Material>();

		public bool GMGOIDMFEID;

		public bool CCBHILFOGIJ;

		public Collider KILFPECINGN;

		public bool BEGLFDCKGCF;

		public Bounds ODGFEJMAAND;

		public void LPGHBBNLIFA(Material ACCCNMHNJBJ)
		{
			GMGOIDMFEID = true;
			PIKMELFJMGI.GetSharedMaterials(OFFPMPMEDHD);
			KILFPECINGN = PIKMELFJMGI.GetComponent<Collider>();
			BEGLFDCKGCF = false;
			if (PIKMELFJMGI.isPartOfStaticBatch && KILFPECINGN == null)
			{
				MeshFilter component = PIKMELFJMGI.GetComponent<MeshFilter>();
				if (component != null)
				{
					Mesh sharedMesh = component.sharedMesh;
					if (sharedMesh != null)
					{
						int subMeshStartIndex = ((MeshRenderer)PIKMELFJMGI).subMeshStartIndex;
						ODGFEJMAAND = sharedMesh.GetSubMesh(subMeshStartIndex).bounds;
						int count = OFFPMPMEDHD.Count;
						for (int i = 1; i < count; i++)
						{
							ODGFEJMAAND.Encapsulate(sharedMesh.GetSubMesh(subMeshStartIndex + i).bounds);
						}
						BEGLFDCKGCF = true;
					}
				}
			}
			if (EHCDBDADGOM == null || EHCDBDADGOM.Length != OFFPMPMEDHD.Count)
			{
				EHCDBDADGOM = new Material[OFFPMPMEDHD.Count];
			}
			for (int j = 0; j < EHCDBDADGOM.Length; j++)
			{
				if (EHCDBDADGOM[j] != null)
				{
					UnityEngine.Object.DestroyImmediate(EHCDBDADGOM[j]);
				}
				EHCDBDADGOM[j] = UnityEngine.Object.Instantiate(ACCCNMHNJBJ);
			}
		}

		public void IAJIFEOJJJG(ShinyReflections PJIBLJBPEAO, ShinyScreenSpaceRaytracedReflections KFAPMJIMGLB)
		{
			if (PJIBLJBPEAO.subMeshSettings == null)
			{
				PJIBLJBPEAO.subMeshSettings = new SubMeshSettingsData[0];
			}
			float num = 0f;
			int num2 = ((EHCDBDADGOM != null) ? EHCDBDADGOM.Length : 0);
			for (int i = 0; i < num2; i++)
			{
				Material material = EHCDBDADGOM[i];
				Material material2 = OFFPMPMEDHD.get_Item(i);
				Texture texture = PJIBLJBPEAO.customSmoothnessMap;
				float num3 = PJIBLJBPEAO.smoothness;
				float num4 = PJIBLJBPEAO.metallic;
				if (PJIBLJBPEAO.perSubMeshSmoothness && i < PJIBLJBPEAO.subMeshSettings.Length)
				{
					num4 = PJIBLJBPEAO.subMeshSettings[i].metallic;
					num3 = PJIBLJBPEAO.subMeshSettings[i].smoothness;
				}
				Texture texture2 = PJIBLJBPEAO.normalMap;
				float value = PJIBLJBPEAO.normalMapStrength;
				bool flag = false;
				bool flag2 = false;
				if (material2 != null)
				{
					if (PJIBLJBPEAO.smoothnessSource == JFMHJONKGMN.Material)
					{
						if (!string.IsNullOrEmpty(PJIBLJBPEAO.materialReflectivityPropertyName) && material2.HasProperty(PJIBLJBPEAO.materialReflectivityPropertyName))
						{
							num4 = material2.GetFloat(PJIBLJBPEAO.materialReflectivityPropertyName);
						}
						else if (material2.HasProperty(NBFCLHDDBNA.JENNMIBFGDN))
						{
							num4 = material2.GetFloat(NBFCLHDDBNA.JENNMIBFGDN);
						}
						if (!string.IsNullOrEmpty(PJIBLJBPEAO.materialSmoothnessIntensityPropertyName) && material2.HasProperty(PJIBLJBPEAO.materialSmoothnessIntensityPropertyName))
						{
							num3 = material2.GetFloat(PJIBLJBPEAO.materialSmoothnessIntensityPropertyName);
						}
						else if (material2.HasProperty(NBFCLHDDBNA.LGNLLABGMKN))
						{
							num3 = material2.GetFloat(NBFCLHDDBNA.LGNLLABGMKN);
						}
						if (!string.IsNullOrEmpty(PJIBLJBPEAO.materialSmoothnessMapPropertyName) && material2.HasProperty(PJIBLJBPEAO.materialSmoothnessMapPropertyName))
						{
							texture = material2.GetTexture(PJIBLJBPEAO.materialSmoothnessMapPropertyName);
						}
						else if (material2.HasProperty(NBFCLHDDBNA.BBICKOLAMHG))
						{
							texture = material2.GetTexture(NBFCLHDDBNA.BBICKOLAMHG);
						}
						if (!string.IsNullOrEmpty(PJIBLJBPEAO.materialNormalMapPropertyName) && material2.HasProperty(PJIBLJBPEAO.materialNormalMapPropertyName))
						{
							texture2 = material2.GetTexture(PJIBLJBPEAO.materialNormalMapPropertyName);
						}
						else if (material2.HasProperty(NBFCLHDDBNA.LOADBEJNOIB))
						{
							texture2 = material2.GetTexture(NBFCLHDDBNA.LOADBEJNOIB);
						}
						if (!string.IsNullOrEmpty(PJIBLJBPEAO.materialNormalMapScalePropertyName) && material2.HasProperty(PJIBLJBPEAO.materialNormalMapScalePropertyName))
						{
							value = material2.GetFloat(NBFCLHDDBNA.NLNDGGCDEBD);
						}
					}
					else if (material2.HasProperty(NBFCLHDDBNA.LFPLAOOIIHC))
					{
						num3 *= material2.GetColor(NBFCLHDDBNA.LFPLAOOIIHC).a;
					}
					else if (material2.HasProperty(NBFCLHDDBNA.AJHKFGAHIEL))
					{
						num3 *= material2.GetColor(NBFCLHDDBNA.AJHKFGAHIEL).a;
					}
					if (texture != null)
					{
						material.SetTexture(NBFCLHDDBNA.CGKFNODPJBG, texture);
						material.EnableKeyword("SSR_SMOOTHNESSMAP");
						flag = true;
					}
					if (texture2 != null)
					{
						material.SetTexture(NBFCLHDDBNA.LOADBEJNOIB, texture2);
						if (material2.HasProperty(NBFCLHDDBNA.FGGGCEDHBLN))
						{
							material.SetVector(NBFCLHDDBNA.LCMLNHALPOD, material2.GetVector(NBFCLHDDBNA.FGGGCEDHBLN));
						}
						material.SetFloat(NBFCLHDDBNA.NLNDGGCDEBD, value);
						material.EnableKeyword("SSR_NORMALMAP");
						flag2 = true;
					}
				}
				if (!flag)
				{
					material.DisableKeyword("SSR_SMOOTHNESSMAP");
				}
				if (!flag2)
				{
					material.DisableKeyword("SSR_NORMALMAP");
				}
				if (KFAPMJIMGLB.reflectionsWorkflow == HKNMMLBEFLE.MetallicAndSmoothness)
				{
					num += num4;
					material.EnableKeyword("SSR_METALLIC_WORKFLOW");
				}
				else
				{
					num += num3;
					material.DisableKeyword("SSR_METALLIC_WORKFLOW");
				}
				if (PJIBLJBPEAO.overrideGlobalSettings)
				{
					if (PJIBLJBPEAO.jitter > 0f)
					{
						material.EnableKeyword("SSR_JITTER");
					}
					else
					{
						material.DisableKeyword("SSR_JITTER");
					}
					if (PJIBLJBPEAO.refineThickness)
					{
						material.EnableKeyword("SSR_THICKNESS_FINE");
					}
					else
					{
						material.DisableKeyword("SSR_THICKNESS_FINE");
					}
					material.SetVector(NBFCLHDDBNA.DKECMJPNMBI, new Vector4(PJIBLJBPEAO.thicknessFine * PJIBLJBPEAO.thickness, KFAPMJIMGLB.smoothnessThreshold.value, 0f, 0f));
					material.SetVector(NBFCLHDDBNA.BDICAGCBKPI, new Vector4(PJIBLJBPEAO.jitter, PJIBLJBPEAO.contactHardening + 0.0001f, KFAPMJIMGLB.reflectionsMultiplier.value, num4));
					material.SetVector(NBFCLHDDBNA.BGGNIDLJNPG, new Vector4(PJIBLJBPEAO.thickness, PJIBLJBPEAO.sampleCount, PJIBLJBPEAO.binarySearchIterations, PJIBLJBPEAO.maxRayLength));
					material.SetVector(NBFCLHDDBNA.GOPBOOBKABH, new Vector4(num3, PJIBLJBPEAO.fresnel, PJIBLJBPEAO.fuzzyness + 1f, PJIBLJBPEAO.decay));
				}
				else
				{
					if (KFAPMJIMGLB.jitter.value > 0f)
					{
						material.EnableKeyword("SSR_JITTER");
					}
					else
					{
						material.DisableKeyword("SSR_JITTER");
					}
					if (KFAPMJIMGLB.refineThickness.value)
					{
						material.EnableKeyword("SSR_THICKNESS_FINE");
					}
					else
					{
						material.DisableKeyword("SSR_THICKNESS_FINE");
					}
					material.SetVector(NBFCLHDDBNA.DKECMJPNMBI, new Vector4(KFAPMJIMGLB.thicknessFine.value * KFAPMJIMGLB.thickness.value, KFAPMJIMGLB.smoothnessThreshold.value, 0f, 0f));
					material.SetVector(NBFCLHDDBNA.BDICAGCBKPI, new Vector4(KFAPMJIMGLB.jitter.value, KFAPMJIMGLB.contactHardening.value + 0.0001f, KFAPMJIMGLB.reflectionsMultiplier.value, num4));
					material.SetVector(NBFCLHDDBNA.BGGNIDLJNPG, new Vector4(KFAPMJIMGLB.thickness.value, KFAPMJIMGLB.sampleCount.value, KFAPMJIMGLB.binarySearchIterations.value, KFAPMJIMGLB.maxRayLength.value));
					material.SetVector(NBFCLHDDBNA.GOPBOOBKABH, new Vector4(num3, KFAPMJIMGLB.fresnel.value, KFAPMJIMGLB.fuzzyness.value + 1f, KFAPMJIMGLB.decay.value));
				}
			}
			CCBHILFOGIJ = num == 0f;
		}

		public void PHEIOHCLKNJ(Material LNOPKGFNIFH)
		{
			if (!GMGOIDMFEID || PIKMELFJMGI == null)
			{
				return;
			}
			PIKMELFJMGI.GetSharedMaterials(BPIGFMCHBPA);
			int count = BPIGFMCHBPA.Count;
			if (count != OFFPMPMEDHD.Count)
			{
				LPGHBBNLIFA(LNOPKGFNIFH);
				return;
			}
			for (int i = 0; i < count; i++)
			{
				if (BPIGFMCHBPA.get_Item(i) != OFFPMPMEDHD.get_Item(i))
				{
					LPGHBBNLIFA(LNOPKGFNIFH);
					break;
				}
			}
		}
	}

	[Tooltip("Prevent this object from receiving reflections")]
	public bool ignore;

	[Tooltip("On which objects should reflections apply")]
	public IOHJHDMBCAE scope;

	[Tooltip("Include only objects matching this layer mask")]
	public LayerMask layerMask = -1;

	[Tooltip("Include only objects including this text")]
	public string nameFilter;

	[Tooltip("Optionally specify which submeshes can receive reflections. Set this to 0 to apply reflections to all submeshes.")]
	public int subMeshMask;

	[Header("Material Features")]
	[Tooltip("Source for the smoothness map")]
	public JFMHJONKGMN smoothnessSource = JFMHJONKGMN.Material;

	public Texture customSmoothnessMap;

	[Tooltip("Custom material property name for the smoothness map")]
	public string materialSmoothnessMapPropertyName = "_MetallicGlossMap";

	[Tooltip("Custom material property name for the metallic intensity")]
	public string materialReflectivityPropertyName = "_Metallic";

	[Tooltip("Custom material property name for the smoothness intensity")]
	public string materialSmoothnessIntensityPropertyName = "_Smoothness";

	[Tooltip("Smoothness value used if material has no smoothness property.")]
	[Range(0f, 1f)]
	public float smoothness = 0.75f;

	[Tooltip("Metallic value used if material has no metallic property.")]
	[Range(0f, 1f)]
	public float metallic = 1f;

	[Tooltip("Apply a different smoothness multiplier per submesh")]
	public bool perSubMeshSmoothness;

	[Tooltip("Smoothness values per each submesh")]
	public SubMeshSettingsData[] subMeshSettings;

	[Tooltip("The normal/bump map")]
	public Texture normalMap;

	[Tooltip("The normal map strength")]
	public float normalMapStrength = 1f;

	[Tooltip("Custom material property name for the normal map")]
	public string materialNormalMapPropertyName = "_BumpMap";

	[Tooltip("Custom material property name for the normal map strength")]
	public string materialNormalMapScalePropertyName = "_BumpScale";

	[Header("Raytracing Settings")]
	public bool overrideGlobalSettings;

	[Tooltip("Max number of samples used during the raymarch loop")]
	[Range(4f, 128f)]
	public int sampleCount = 16;

	[HideInInspector]
	public float stepSize;

	[Tooltip("Maximum reflection distance")]
	public float maxRayLength;

	[Tooltip("Assumed thickness of geometry in the depth buffer before binary search")]
	public float thickness = 0.3f;

	[Tooltip("Number of refinements steps when a reflection hit is found")]
	[Range(0f, 16f)]
	public int binarySearchIterations = 6;

	[Tooltip("Increase accuracy of reflection hit after binary search by discarding points further than a reduced thickness.")]
	public bool refineThickness;

	[Tooltip("Assumed thickness of geometry in the depth buffer after binary search")]
	[Range(0.005f, 1f)]
	public float thicknessFine = 0.05f;

	[Tooltip("Reflection decay with distance to reflective point")]
	public float decay = 2f;

	[Range(0f, 1f)]
	[Tooltip("Reduces reflection based on view angle")]
	public float fresnel = 0.75f;

	[Min(0f)]
	[Tooltip("Ray dispersion with distance")]
	public float fuzzyness;

	[Tooltip("Makes sharpen reflections near objects")]
	public float contactHardening;

	[Tooltip("Jitter helps smoothing edges")]
	[Range(0f, 1f)]
	public float jitter = 0.3f;

	[NonSerialized]
	public static readonly List<ShinyReflections> instances = new List<ShinyReflections>();

	[NonSerialized]
	public readonly List<EHMOMHCJCAE> ssrRenderers = new List<EHMOMHCJCAE>();

	[NonSerialized]
	public readonly List<Renderer> renderers = new List<Renderer>();

	[NonSerialized]
	public static bool needUpdateMaterials;

	public void MCIFOFGCJKH(JPCIKGINNHJ AIHIBIFENJL)
	{
		switch (AIHIBIFENJL)
		{
		case JPCIKGINNHJ.Fast:
			sampleCount = 16;
			maxRayLength = 6f;
			binarySearchIterations = 4;
			thickness = 0.5f;
			refineThickness = false;
			jitter = 0.3f;
			break;
		case JPCIKGINNHJ.Medium:
			sampleCount = 24;
			maxRayLength = 12f;
			binarySearchIterations = 5;
			refineThickness = false;
			break;
		case JPCIKGINNHJ.High:
			sampleCount = 48;
			maxRayLength = 24f;
			binarySearchIterations = 6;
			refineThickness = false;
			thicknessFine = 0.05f;
			break;
		case JPCIKGINNHJ.Superb:
			sampleCount = 88;
			maxRayLength = 48f;
			binarySearchIterations = 7;
			refineThickness = true;
			thicknessFine = 0.02f;
			break;
		case JPCIKGINNHJ.Ultra:
			sampleCount = 128;
			maxRayLength = 64f;
			binarySearchIterations = 8;
			refineThickness = true;
			thicknessFine = 0.02f;
			break;
		}
		OOBMAFNFHCM();
	}

	private void OnDisable()
	{
		if (instances != null)
		{
			int num = instances.IndexOf(this);
			if (num >= 0)
			{
				instances.RemoveAt(num);
			}
		}
	}

	private void OnEnable()
	{
		if (smoothnessSource == (JFMHJONKGMN)2)
		{
			smoothnessSource = JFMHJONKGMN.Custom;
		}
		if (maxRayLength == 0f)
		{
			maxRayLength = Mathf.Max(0.1f, stepSize * (float)sampleCount);
		}
		OOBMAFNFHCM();
		instances.Add(this);
	}

	private void OnValidate()
	{
		fuzzyness = Mathf.Max(0f, fuzzyness);
		thickness = Mathf.Max(0.01f, thickness);
		thicknessFine = Mathf.Max(0.01f, thicknessFine);
		contactHardening = Mathf.Max(0f, contactHardening);
		decay = Mathf.Max(1f, decay);
		if (maxRayLength == 0f)
		{
			maxRayLength = stepSize * (float)sampleCount;
		}
		maxRayLength = Mathf.Max(0.1f, maxRayLength);
		OOBMAFNFHCM();
	}

	private void OnDrawGizmos()
	{
		for (int i = 0; i < ssrRenderers.Count; i++)
		{
			Bounds oDGFEJMAAND = ssrRenderers.get_Item(i).ODGFEJMAAND;
			Gizmos.DrawWireCube(oDGFEJMAAND.center, oDGFEJMAAND.size);
		}
	}

	private void OnDestroy()
	{
		if (ssrRenderers == null)
		{
			return;
		}
		for (int i = 0; i < ssrRenderers.Count; i++)
		{
			Material[] eHCDBDADGOM = ssrRenderers.get_Item(i).EHCDBDADGOM;
			if (eHCDBDADGOM == null)
			{
				continue;
			}
			for (int j = 0; j < eHCDBDADGOM.Length; j++)
			{
				if (eHCDBDADGOM[j] != null)
				{
					UnityEngine.Object.DestroyImmediate(eHCDBDADGOM[j]);
				}
			}
		}
	}

	public void OOBMAFNFHCM()
	{
		switch (scope)
		{
		case IOHJHDMBCAE.OnlyThisObject:
		{
			renderers.Clear();
			Renderer component2 = GetComponent<Renderer>();
			if (component2 != null)
			{
				renderers.Add(component2);
			}
			break;
		}
		case IOHJHDMBCAE.IncludeChildren:
		{
			GetComponentsInChildren(includeInactive: true, renderers);
			int count = renderers.Count;
			bool flag = !string.IsNullOrEmpty(nameFilter);
			for (int i = 0; i < count; i++)
			{
				Renderer renderer = renderers.get_Item(i);
				if (((1 << renderer.gameObject.layer) & (int)layerMask) == 0)
				{
					renderers.set_Item(i, (Renderer)null);
					continue;
				}
				if (flag && !renderer.name.Contains(nameFilter))
				{
					renderers.set_Item(i, (Renderer)null);
					continue;
				}
				ShinyReflections component = renderer.GetComponent<ShinyReflections>();
				if (component != null && component != this)
				{
					renderers.set_Item(i, (Renderer)null);
				}
			}
			break;
		}
		}
		int count2 = renderers.Count;
		ssrRenderers.Clear();
		if (ignore)
		{
			return;
		}
		for (int j = 0; j < count2; j++)
		{
			Renderer renderer2 = renderers.get_Item(j);
			if (!(renderer2 == null))
			{
				ShinyReflections component3 = renderer2.GetComponent<ShinyReflections>();
				if (!(component3 != null) || !component3.ignore)
				{
					EHMOMHCJCAE item = new EHMOMHCJCAE
					{
						PIKMELFJMGI = renderer2
					};
					ssrRenderers.Add(item);
				}
			}
		}
	}
}
