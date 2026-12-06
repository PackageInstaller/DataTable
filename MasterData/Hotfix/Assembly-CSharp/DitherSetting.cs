using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteInEditMode]
public class DitherSetting : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class AAHPINIKKDI
	{
		public Action onComplete;

		public AAHPINIKKDI()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void OHCFFCINCAO()
		{
			onComplete?.Invoke();
		}
	}

	public bool isSceneObject;

	public bool shouldHolographic;

	public bool enableHolographicScanline = true;

	[ColorUsage(false, true)]
	public Color holographicColor = Color.white;

	[Range(0f, 1f)]
	public float holographicIntensity;

	public float holographicWidth = 1f;

	[Range(0f, 1f)]
	public float concealLerp;

	private List<Material> MAAKMFCLGLP = new List<Material>();

	private static readonly int BGHCOIDEDOD = Shader.PropertyToID("_AdditionalAlpha");

	private Material ICMBEOPCLAF;

	private float JNDCHMHNEMO = 1f;

	private bool CNPPKHNJMKP = true;

	private Color NLJMEFPAJBC = Color.white;

	private Shader ACDGNJKOCLH;

	private List<Shader> HHBDJJPEPCG;

	private List<GameObject> PAMNLFODPPF;

	private readonly List<AttachedEffectRoot> JEOCPNKBHFP = new List<AttachedEffectRoot>();

	private bool OKOHIAAKACK;

	private Renderer[] EOIMICDKFHN;

	private ShadowCastingMode[] HMPMAPKJIPK;

	private readonly Dictionary<Renderer, ShadowCastingMode> LLDJEHKAECO = new Dictionary<Renderer, ShadowCastingMode>();

	private bool BGKDJINBLFL;

	private const float NELGLPHHFBH = 0.05f;

	private TweenerCore<float, float, FloatOptions> MNOEHNCOEOF;

	public void OGAJPHOPEJG()
	{
		shouldHolographic = false;
		concealLerp = 0f;
		enableHolographicScanline = false;
		holographicIntensity = 0f;
		APNGOKOPEDD();
	}

	public void NNOLNKIPFIB(Material GBHHJDCNCLH)
	{
		if (ICMBEOPCLAF == GBHHJDCNCLH)
		{
			LFNPCDPDEIE();
			return;
		}
		if (ICMBEOPCLAF != null)
		{
			ICMBEOPCLAF.SetFloat(BGHCOIDEDOD, JNDCHMHNEMO);
		}
		ICMBEOPCLAF = GBHHJDCNCLH;
		if (ICMBEOPCLAF != null)
		{
			JNDCHMHNEMO = ICMBEOPCLAF.GetFloat(BGHCOIDEDOD);
		}
		LFNPCDPDEIE();
	}

	private void LFNPCDPDEIE()
	{
		if (ICMBEOPCLAF != null)
		{
			ICMBEOPCLAF.SetFloat(BGHCOIDEDOD, JNDCHMHNEMO * (1f - Mathf.Clamp01(holographicIntensity)));
		}
	}

	public void BMGGPHHCIEH()
	{
		HCMIFHAGIBM();
		NPKADIPOBLI();
		APNGOKOPEDD();
	}

	private void OnDestroy()
	{
		NNOLNKIPFIB(null);
		PAMNLFODPPF = null;
		if (null != ACDGNJKOCLH)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(ACDGNJKOCLH);
		}
		if (MAAKMFCLGLP != null)
		{
			foreach (Material item in MAAKMFCLGLP)
			{
				if (item != null)
				{
					UnityEngine.Object.DestroyImmediate(item);
				}
			}
		}
		NPKADIPOBLI();
		LLDJEHKAECO.Clear();
	}

	public float JHIDADOAIIF()
	{
		return holographicIntensity;
	}

	public void APNGOKOPEDD()
	{
		if (!OKOHIAAKACK)
		{
			IKOCNDLCPEB();
		}
		LFNPCDPDEIE();
		for (int i = 0; i < MAAKMFCLGLP.Count; i++)
		{
			if (!MAAKMFCLGLP.get_Item(i) || MAAKMFCLGLP.get_Item(i) == ICMBEOPCLAF)
			{
				continue;
			}
			if (isSceneObject && Application.isPlaying && HHBDJJPEPCG.Count == MAAKMFCLGLP.Count)
			{
				if (shouldHolographic)
				{
					MAAKMFCLGLP.get_Item(i).shader = ACDGNJKOCLH;
				}
				else
				{
					MAAKMFCLGLP.get_Item(i).shader = HHBDJJPEPCG.get_Item(i);
				}
			}
			GCFILGHFDMN.GLGNLIEPAEE(MAAKMFCLGLP.get_Item(i), CNPPKHNJMKP, shouldHolographic);
			GCFILGHFDMN.KFDOOBPJEHC(MAAKMFCLGLP.get_Item(i), enableHolographicScanline);
			if (shouldHolographic)
			{
				GCFILGHFDMN.HPAFEHIIFFH(MAAKMFCLGLP.get_Item(i), holographicIntensity);
				GCFILGHFDMN.LPFOILBJLOJ(MAAKMFCLGLP.get_Item(i), holographicColor);
				GCFILGHFDMN.IABOOAMNHFC(MAAKMFCLGLP.get_Item(i), holographicWidth);
				GCFILGHFDMN.FPOOEBMHDEL(MAAKMFCLGLP.get_Item(i), NLJMEFPAJBC, holographicIntensity);
				GCFILGHFDMN.GKIGCMNOPFK(MAAKMFCLGLP.get_Item(i), concealLerp);
			}
		}
	}

	public void IHBGFNGGAFK(bool KGLHBNLBMMA)
	{
		FIKMMBCNLNH();
		if (EOIMICDKFHN == null || HMPMAPKJIPK == null)
		{
			return;
		}
		for (int i = 0; i < EOIMICDKFHN.Length; i++)
		{
			Renderer renderer = EOIMICDKFHN[i];
			if (!(renderer == null))
			{
				renderer.shadowCastingMode = (KGLHBNLBMMA ? HMPMAPKJIPK[i] : ShadowCastingMode.Off);
			}
		}
	}

	private void FIKMMBCNLNH()
	{
		if (BGKDJINBLFL)
		{
			return;
		}
		BGKDJINBLFL = true;
		List<Renderer> list = new List<Renderer>();
		GetComponentsInChildren(includeInactive: true, list);
		if (PAMNLFODPPF != null && PAMNLFODPPF.Count > 0)
		{
			for (int i = 0; i < PAMNLFODPPF.Count; i++)
			{
				GameObject gameObject = PAMNLFODPPF.get_Item(i);
				if (!(gameObject == null))
				{
					gameObject.GetComponentsInChildren(includeInactive: true, list);
				}
			}
		}
		GetComponentsInChildren(includeInactive: true, JEOCPNKBHFP);
		EALADCLKPEO(list);
		if (PAMNLFODPPF != null)
		{
			for (int j = 0; j < PAMNLFODPPF.Count; j++)
			{
				if (!(PAMNLFODPPF.get_Item(j) == null))
				{
					PAMNLFODPPF.get_Item(j).GetComponentsInChildren(includeInactive: true, JEOCPNKBHFP);
					EALADCLKPEO(list);
				}
			}
		}
		EOIMICDKFHN = list.ToArray();
		HMPMAPKJIPK = new ShadowCastingMode[EOIMICDKFHN.Length];
		for (int k = 0; k < EOIMICDKFHN.Length; k++)
		{
			Renderer renderer = EOIMICDKFHN[k];
			if (renderer == null)
			{
				HMPMAPKJIPK[k] = ShadowCastingMode.Off;
				continue;
			}
			if (!LLDJEHKAECO.TryGetValue(renderer, out var value))
			{
				value = renderer.shadowCastingMode;
				LLDJEHKAECO.set_Item(renderer, value);
			}
			HMPMAPKJIPK[k] = value;
		}
	}

	public void PKGDDBCKBHL()
	{
		NPKADIPOBLI();
		FIKMMBCNLNH();
	}

	public void NMHFALKNLKK()
	{
		foreach (Material item in MAAKMFCLGLP)
		{
			GCFILGHFDMN.NJMNEIHBOFB(item);
		}
	}

	public void DAIKNLPJHPG()
	{
		HCMIFHAGIBM();
		NPKADIPOBLI();
	}

	private void EALADCLKPEO(List<Renderer> AJIMMKEHFMD)
	{
		if (JEOCPNKBHFP.Count == 0)
		{
			return;
		}
		for (int num = AJIMMKEHFMD.Count - 1; num >= 0; num--)
		{
			Renderer renderer = AJIMMKEHFMD.get_Item(num);
			if (renderer != null && AttachedEffectRoot.FPALKCAPAFH(renderer.transform, JEOCPNKBHFP))
			{
				AJIMMKEHFMD.RemoveAt(num);
			}
		}
	}

	public void PEKBBHHIAFM()
	{
		if (EOIMICDKFHN == null || HMPMAPKJIPK == null)
		{
			return;
		}
		for (int i = 0; i < EOIMICDKFHN.Length; i++)
		{
			Renderer renderer = EOIMICDKFHN[i];
			if (renderer != null && i < HMPMAPKJIPK.Length)
			{
				renderer.shadowCastingMode = HMPMAPKJIPK[i];
			}
		}
	}

	public void HFAMJKHDJDC(float GMOBBPEAJFL, float MKLGCENPBKL, bool MKHDLMMIPJG = false, Action NBMEINEPCOJ = null)
	{
		AAHPINIKKDI CS_0024_003C_003E8__locals2 = new AAHPINIKKDI();
		CS_0024_003C_003E8__locals2.onComplete = NBMEINEPCOJ;
		if (enabled)
		{
			MNOEHNCOEOF?.Kill(MKHDLMMIPJG);
			MNOEHNCOEOF = DOTween.To(JHIDADOAIIF, NECEMOAABOB, GMOBBPEAJFL, MKLGCENPBKL).OnComplete(() =>
			{
				CS_0024_003C_003E8__locals2.onComplete?.Invoke();
			});
		}
	}

	public void AJACGKGABHO()
	{
		MNOEHNCOEOF?.Kill();
		MNOEHNCOEOF = null;
		shouldHolographic = false;
		holographicIntensity = 0f;
		concealLerp = 0f;
		APNGOKOPEDD();
		NNOLNKIPFIB(null);
	}

	private bool KMAFFEMMPPL()
	{
		if (!(holographicIntensity > 0.05f))
		{
			return concealLerp > 0f;
		}
		return true;
	}

	private bool LKHPILINIKD(Renderer PIKMELFJMGI)
	{
		if (ICMBEOPCLAF == null)
		{
			return false;
		}
		Material[] sharedMaterials = PIKMELFJMGI.sharedMaterials;
		if (sharedMaterials.Length == 0)
		{
			return false;
		}
		for (int i = 0; i < sharedMaterials.Length; i++)
		{
			if (sharedMaterials[i] != ICMBEOPCLAF)
			{
				return false;
			}
		}
		return true;
	}

	public void CCNBBOEMFBM(float IMBDBDFDNLH)
	{
		MNOEHNCOEOF?.Kill();
		MNOEHNCOEOF = null;
		NECEMOAABOB(IMBDBDFDNLH);
	}

	private void NPKADIPOBLI()
	{
		EOIMICDKFHN = null;
		HMPMAPKJIPK = null;
		BGKDJINBLFL = false;
	}

	public void NECEMOAABOB(float PPOHPBNCOJC)
	{
		holographicIntensity = PPOHPBNCOJC;
		shouldHolographic = KMAFFEMMPPL();
		APNGOKOPEDD();
	}

	private void HCMIFHAGIBM()
	{
		if (MAAKMFCLGLP == null)
		{
			MAAKMFCLGLP = new List<Material>();
		}
		MAAKMFCLGLP.Clear();
		if (HHBDJJPEPCG == null)
		{
			HHBDJJPEPCG = new List<Shader>();
		}
		HHBDJJPEPCG.Clear();
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>(includeInactive: true);
		GetComponentsInChildren(includeInactive: true, JEOCPNKBHFP);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (AttachedEffectRoot.FPALKCAPAFH(componentsInChildren[i].transform, JEOCPNKBHFP) || LKHPILINIKD(componentsInChildren[i]))
			{
				continue;
			}
			if (Application.isPlaying)
			{
				Material[] materials = componentsInChildren[i].materials;
				foreach (Material material in materials)
				{
					MAAKMFCLGLP.Add(material);
					HHBDJJPEPCG.Add(material.shader);
				}
			}
			else
			{
				MAAKMFCLGLP.AddRange(componentsInChildren[i].sharedMaterials);
			}
		}
		if (PAMNLFODPPF == null || PAMNLFODPPF.Count <= 0)
		{
			return;
		}
		foreach (GameObject item in PAMNLFODPPF)
		{
			if (item == null)
			{
				continue;
			}
			Renderer[] componentsInChildren2 = item.GetComponentsInChildren<Renderer>(includeInactive: true);
			item.GetComponentsInChildren(includeInactive: true, JEOCPNKBHFP);
			for (int k = 0; k < componentsInChildren2.Length; k++)
			{
				if (AttachedEffectRoot.FPALKCAPAFH(componentsInChildren2[k].transform, JEOCPNKBHFP) || LKHPILINIKD(componentsInChildren2[k]))
				{
					continue;
				}
				if (Application.isPlaying)
				{
					Material[] materials = componentsInChildren2[k].materials;
					foreach (Material material2 in materials)
					{
						MAAKMFCLGLP.Add(material2);
						HHBDJJPEPCG.Add(material2.shader);
					}
				}
				else
				{
					MAAKMFCLGLP.AddRange(componentsInChildren2[k].sharedMaterials);
				}
			}
		}
	}

	private void IKOCNDLCPEB()
	{
		HCMIFHAGIBM();
		foreach (Material item in MAAKMFCLGLP)
		{
			if (GCFILGHFDMN.DPNEOEOJADF(item, out var DEMILDDLMBN))
			{
				NLJMEFPAJBC = DEMILDDLMBN;
			}
		}
		CNPPKHNJMKP = IFONOONFFFM.GBAGPDADFNN();
		if (null == ACDGNJKOCLH)
		{
			ACDGNJKOCLH = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Shader>("Assets/ShaderLab/GF2URP/environment/gf_env_InteractionEffect.shader");
		}
		OKOHIAAKACK = true;
	}

	private void OnEnable()
	{
		IKOCNDLCPEB();
	}

	public void LLCALHCPFGM(List<GameObject> IGGGAMCABOJ)
	{
		PAMNLFODPPF = new List<GameObject>();
		PAMNLFODPPF.AddRange(IGGGAMCABOJ);
		HCMIFHAGIBM();
		NPKADIPOBLI();
	}

	public void OOBCAFEOAGD(float HNCOOLDLPDC)
	{
		concealLerp = HNCOOLDLPDC;
		shouldHolographic = KMAFFEMMPPL();
		APNGOKOPEDD();
	}
}
