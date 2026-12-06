using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.Rendering.Universal;

[DisallowMultipleComponent]
[ExecuteInEditMode]
public class FurnitureEffectController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class AKKPEICHCIL
	{
		public FurnitureEffectController _003C_003E4__this;

		public Action onComplete;

		public AKKPEICHCIL()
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

		internal void MAEMPIGLIAB()
		{
			_003C_003E4__this.enableDisolve = false;
			_003C_003E4__this.enableAlphaDiscard = false;
			_003C_003E4__this.APNGOKOPEDD();
			onComplete?.Invoke();
		}
	}

	private static FurnitureEffectConfig EEGDOONFLIB;

	[CompilerGenerated]
	private bool FNFFLILGCDD__BackingField;

	[Header("Holographic")]
	public bool enableHolographicScanline = true;

	[ColorUsage(false, true)]
	public Color holographicColor = new Color(0.7443532f, 1.457003f, 1.654119f);

	[Range(0f, 1f)]
	public float holographicIntensity = 0.028f;

	public float holographicWidth = 642f;

	public float concealLerp = 0.26f;

	private bool CPMIFODOBEH;

	[Header("Dissolve")]
	public bool enableDisolve;

	public bool enableAlphaDiscard = true;

	[Range(0f, 1f)]
	public float dissolveProgress;

	public Texture2D patternTex;

	public Vector2 patternTexTilling = new Vector2(100f, 100f);

	public Texture2D noiseTex;

	public Vector2 noiseTexTilling = new Vector2(10f, 10f);

	[Range(0f, 0.2f)]
	public float noiseScale = 0.16f;

	[ColorUsage(false, true)]
	public Color edgeColor = new Color(240f / 255f, 4.988235f, 5.992157f, 1f);

	[Range(0.01f, 0.1f)]
	public float edgeWidth = 0.0749f;

	public float dissolveSpeed = 1f;

	public float duration = 1f;

	public FurnitureEffectConfig config;

	private Shader MBNCPHOJAFD;

	private List<Material> LPMIADLJBGL = new List<Material>();

	private List<Shader> ONFDBDDJOLN = new List<Shader>();

	private Renderer[] AJIMMKEHFMD;

	public Vector2 boundsMinMax;

	private bool AEHODJMDLLG;

	private TweenerCore<float, float, FloatOptions> FBMKJFEOOIM;

	public static FurnitureEffectConfig CDOGOMPJBML
	{
		get
		{
			if (EEGDOONFLIB == null)
			{
				EEGDOONFLIB = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<FurnitureEffectConfig>("Assets/ConfigPrefab/EffectConfig/FurnitureEffectConfig.asset");
			}
			return EEGDOONFLIB;
		}
	}

	public bool EDCGFGJODLK
	{
		[CompilerGenerated]
		get
		{
			return FNFFLILGCDD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FNFFLILGCDD__BackingField = value;
		}
	}

	private void LNKOIPPNONB(float PPOHPBNCOJC)
	{
		dissolveProgress = PPOHPBNCOJC;
		APNGOKOPEDD();
	}

	private float HANBBFKAKAI()
	{
		return dissolveProgress;
	}

	public void EBIFONPHEJO(Action NBMEINEPCOJ = null)
	{
		NBMJCLBDBJJ(1f, 0f, GFCBFIPMLAD: false, NBMEINEPCOJ);
	}

	private void PFJLKGOJPCO()
	{
		if (AEHODJMDLLG)
		{
			Renderer[] aJIMMKEHFMD = AJIMMKEHFMD;
			foreach (Renderer renderer in aJIMMKEHFMD)
			{
				DHJIEMODKDC(renderer.bounds);
			}
		}
	}

	public void NFHMBEGNHLH()
	{
		MDBPAFEKEED(KGLHBNLBMMA: false);
		CPMIFODOBEH = false;
		APNGOKOPEDD();
	}

	public void OFIBOPNLAJI()
	{
		MDBPAFEKEED(KGLHBNLBMMA: true);
		CPMIFODOBEH = true;
		APNGOKOPEDD();
	}

	public void MDBPAFEKEED(bool KGLHBNLBMMA)
	{
		if (AJIMMKEHFMD == null)
		{
			return;
		}
		if (KGLHBNLBMMA)
		{
			Renderer[] aJIMMKEHFMD = AJIMMKEHFMD;
			foreach (Renderer renderer in aJIMMKEHFMD)
			{
				if ((renderer != null && renderer is MeshRenderer) || renderer is SkinnedMeshRenderer)
				{
					renderer.renderingLayerMask |= 2u;
				}
			}
			if (EDCGFGJODLK != KGLHBNLBMMA)
			{
				ContourLineRenderPass.RendererCounter.Increase(this);
			}
			DMAIBPDOCDD.KHNJGALMAJD.NJLOFFMNKMH(GOFMHFCEKDM.FurnitureSelect);
		}
		else
		{
			Renderer[] aJIMMKEHFMD = AJIMMKEHFMD;
			foreach (Renderer renderer2 in aJIMMKEHFMD)
			{
				if ((renderer2 != null && renderer2 is MeshRenderer) || renderer2 is SkinnedMeshRenderer)
				{
					renderer2.renderingLayerMask &= 4294967293u;
				}
			}
			if (EDCGFGJODLK != KGLHBNLBMMA)
			{
				ContourLineRenderPass.RendererCounter.Decrease(this);
			}
		}
		EDCGFGJODLK = KGLHBNLBMMA;
	}

	private void OnDisable()
	{
		FBMKJFEOOIM?.Kill();
		FBMKJFEOOIM = null;
		enableAlphaDiscard = false;
		enableDisolve = false;
		NFHMBEGNHLH();
		DHNEGLBJFMF();
	}

	private Vector2 KIABLHOEFHC(Renderer[] PNGPPMGNPNC)
	{
		float num = float.NegativeInfinity;
		float num2 = float.PositiveInfinity;
		foreach (Renderer renderer in PNGPPMGNPNC)
		{
			if (renderer.bounds.max.y > num)
			{
				num = renderer.bounds.max.y;
			}
			if (renderer.bounds.min.y < num2)
			{
				num2 = renderer.bounds.min.y;
			}
		}
		return new Vector2(num2, num);
	}

	private void OOJNBDNLHOK(Material GBHHJDCNCLH, Shader MGCLDCEJCGD)
	{
		if (GBHHJDCNCLH != null && MGCLDCEJCGD != null)
		{
			int renderQueue = GBHHJDCNCLH.renderQueue;
			GBHHJDCNCLH.shader = MGCLDCEJCGD;
			GBHHJDCNCLH.renderQueue = renderQueue;
		}
	}

	private void FGGGPIPPPHF()
	{
		AEHODJMDLLG = !AEHODJMDLLG;
	}

	private void OnDestroy()
	{
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(MBNCPHOJAFD);
		if (LPMIADLJBGL != null)
		{
			foreach (Material item in LPMIADLJBGL)
			{
				if (item != null)
				{
					UnityEngine.Object.DestroyImmediate(item);
				}
			}
		}
		KNEJIENLBIO();
	}

	public void ELIBEAICKCL(GameObject IEELGIJIDAL = null)
	{
		if (LPMIADLJBGL.Count > 0)
		{
			DHNEGLBJFMF();
			LPMIADLJBGL.Clear();
			ONFDBDDJOLN.Clear();
			boundsMinMax = new Vector2(float.PositiveInfinity, float.NegativeInfinity);
		}
		if (IEELGIJIDAL == null)
		{
			IEELGIJIDAL = gameObject;
		}
		Renderer[] componentsInChildren = IEELGIJIDAL.GetComponentsInChildren<MeshRenderer>(includeInactive: true);
		AJIMMKEHFMD = componentsInChildren;
		if (AJIMMKEHFMD == null || AJIMMKEHFMD.Length == 0)
		{
			return;
		}
		boundsMinMax = KIABLHOEFHC(AJIMMKEHFMD);
		for (int i = 0; i < AJIMMKEHFMD.Length; i++)
		{
			Material[] materials = AJIMMKEHFMD[i].materials;
			foreach (Material material in materials)
			{
				LPMIADLJBGL.Add(material);
				ONFDBDDJOLN.Add(material.shader);
			}
		}
	}

	public void NBMJCLBDBJJ(float ABLMEECPNBD, float GMOBBPEAJFL, bool GFCBFIPMLAD, Action NBMEINEPCOJ = null)
	{
		AKKPEICHCIL CS_0024_003C_003E8__locals6 = new AKKPEICHCIL();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.onComplete = NBMEINEPCOJ;
		enableDisolve = true;
		enableAlphaDiscard = GFCBFIPMLAD;
		dissolveProgress = ABLMEECPNBD;
		float mKLGCENPBKL = (boundsMinMax.y - boundsMinMax.x) / dissolveSpeed;
		HBPIFPBDAKA(GMOBBPEAJFL, mKLGCENPBKL, MKHDLMMIPJG: false, () =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.enableDisolve = false;
			CS_0024_003C_003E8__locals6._003C_003E4__this.enableAlphaDiscard = false;
			CS_0024_003C_003E8__locals6._003C_003E4__this.APNGOKOPEDD();
			CS_0024_003C_003E8__locals6.onComplete?.Invoke();
		});
	}

	private void OnEnable()
	{
		config = CDOGOMPJBML;
		IMPHIKGPAIN(config);
		if (MBNCPHOJAFD == null)
		{
			MBNCPHOJAFD = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Shader>("Assets/ShaderLab/GF2URP/environment/gf_env_InteractionEffect.shader");
		}
		ELIBEAICKCL();
	}

	public void APNGOKOPEDD()
	{
		for (int i = 0; i < LPMIADLJBGL.Count; i++)
		{
			Material material = LPMIADLJBGL.get_Item(i);
			if (!material)
			{
				continue;
			}
			if (ONFDBDDJOLN.Count == LPMIADLJBGL.Count)
			{
				if (CPMIFODOBEH || enableDisolve)
				{
					OOJNBDNLHOK(material, MBNCPHOJAFD);
				}
				else
				{
					OOJNBDNLHOK(material, ONFDBDDJOLN.get_Item(i));
				}
			}
			GCFILGHFDMN.GLGNLIEPAEE(LPMIADLJBGL.get_Item(i), FHPFHBGAHFB: false, CPMIFODOBEH);
			if (CPMIFODOBEH)
			{
				GCFILGHFDMN.HPAFEHIIFFH(LPMIADLJBGL.get_Item(i), holographicIntensity);
				GCFILGHFDMN.LPFOILBJLOJ(LPMIADLJBGL.get_Item(i), holographicColor);
				GCFILGHFDMN.IABOOAMNHFC(LPMIADLJBGL.get_Item(i), holographicWidth);
				GCFILGHFDMN.GKIGCMNOPFK(LPMIADLJBGL.get_Item(i), concealLerp);
			}
			if (enableDisolve)
			{
				material.EnableKeyword(GGHGJJOLADO.AJAMGONCNAO);
				material.SetTexture(POFNDIAEJJE.BBMNCGDAPGJ, patternTex);
				material.SetTextureScale(POFNDIAEJJE.BBMNCGDAPGJ, patternTexTilling);
				material.SetTexture(POFNDIAEJJE.GPEEOJPJBGL, noiseTex);
				material.SetTextureScale(POFNDIAEJJE.GPEEOJPJBGL, noiseTexTilling);
				material.SetColor(GGHGJJOLADO.CNPBBGGEAAG, edgeColor);
				material.SetFloat(GGHGJJOLADO.APOEBCNIKNC, noiseScale);
				material.SetFloat(GGHGJJOLADO.EEHAJOHENAP, edgeWidth);
				material.SetVector(value: new Vector4(boundsMinMax.x, boundsMinMax.y - boundsMinMax.x, dissolveProgress, 1f), nameID: POFNDIAEJJE.CAPKOHOGHEM);
			}
			else
			{
				material.DisableKeyword(GGHGJJOLADO.AJAMGONCNAO);
			}
			if (enableAlphaDiscard)
			{
				material.EnableKeyword(GGHGJJOLADO.FBMBBDLKFOA);
			}
			else
			{
				material.DisableKeyword(GGHGJJOLADO.FBMBBDLKFOA);
			}
		}
	}

	public void FABCPIFDHNL(Action NBMEINEPCOJ = null)
	{
		NBMJCLBDBJJ(1f, 0f, GFCBFIPMLAD: true, NBMEINEPCOJ);
	}

	private void DHJIEMODKDC(Bounds DFADCJIPDON)
	{
		Vector3 center = DFADCJIPDON.center;
		Vector3 vector = DFADCJIPDON.size / 2f;
		Vector3[] array = new Vector3[8];
		for (int i = 0; i < 8; i++)
		{
			float x = (((i & 1) == 1) ? vector.x : (0f - vector.x));
			float y = (((i & 2) == 2) ? vector.y : (0f - vector.y));
			float z = (((i & 4) == 4) ? vector.z : (0f - vector.z));
			array[i] = center + new Vector3(x, y, z);
		}
		Debug.DrawLine(array[0], array[1], Color.red, 0.1f);
		Debug.DrawLine(array[1], array[3], Color.red, 0.1f);
		Debug.DrawLine(array[3], array[2], Color.red, 0.1f);
		Debug.DrawLine(array[2], array[0], Color.red, 0.1f);
		Debug.DrawLine(array[4], array[5], Color.red, 0.1f);
		Debug.DrawLine(array[5], array[7], Color.red, 0.1f);
		Debug.DrawLine(array[7], array[6], Color.red, 0.1f);
		Debug.DrawLine(array[6], array[4], Color.red, 0.1f);
		Debug.DrawLine(array[0], array[4], Color.red, 0.1f);
		Debug.DrawLine(array[1], array[5], Color.red, 0.1f);
		Debug.DrawLine(array[2], array[6], Color.red, 0.1f);
		Debug.DrawLine(array[3], array[7], Color.red, 0.1f);
	}

	public void IMPHIKGPAIN(FurnitureEffectConfig OHOBGIGFMNL)
	{
		if (!(OHOBGIGFMNL == null))
		{
			holographicColor = OHOBGIGFMNL.holographicColor;
			holographicIntensity = OHOBGIGFMNL.holographicIntensity;
			holographicWidth = OHOBGIGFMNL.holographicWidth;
			concealLerp = OHOBGIGFMNL.concealLerp;
			patternTex = OHOBGIGFMNL.patternTex;
			patternTexTilling = OHOBGIGFMNL.patternTexTilling;
			noiseTex = OHOBGIGFMNL.noiseTex;
			noiseTexTilling = OHOBGIGFMNL.noiseTexTilling;
			noiseScale = OHOBGIGFMNL.noiseScale;
			edgeColor = OHOBGIGFMNL.edgeColor;
			edgeWidth = OHOBGIGFMNL.edgeWidth;
			dissolveSpeed = OHOBGIGFMNL.dissolveSpeed;
		}
	}

	private void Update()
	{
	}

	public void CJPJABJNIAP(Action NBMEINEPCOJ = null, bool OMJCBKBCKKJ = false)
	{
		NBMJCLBDBJJ(0f, 1f, GFCBFIPMLAD: true, NBMEINEPCOJ);
		FBMKJFEOOIM.SetUpdate(OMJCBKBCKKJ);
	}

	public void OPFJHEEBKNN(Action NBMEINEPCOJ = null)
	{
		NBMJCLBDBJJ(0f, 1f, GFCBFIPMLAD: false, NBMEINEPCOJ);
	}

	private void DHNEGLBJFMF()
	{
		for (int i = 0; i < LPMIADLJBGL.Count; i++)
		{
			Material material = LPMIADLJBGL.get_Item(i);
			if ((bool)material && ONFDBDDJOLN.Count == LPMIADLJBGL.Count)
			{
				OOJNBDNLHOK(material, ONFDBDDJOLN.get_Item(i));
			}
		}
	}

	public void HBPIFPBDAKA(float GMOBBPEAJFL, float MKLGCENPBKL, bool MKHDLMMIPJG = false, TweenCallback NBMEINEPCOJ = null)
	{
		float num = (duration = Mathf.Clamp(MKLGCENPBKL, 1f, 2f));
		FBMKJFEOOIM?.Kill(MKHDLMMIPJG);
		FBMKJFEOOIM = DOTween.To(HANBBFKAKAI, LNKOIPPNONB, GMOBBPEAJFL, num).OnComplete(NBMEINEPCOJ);
	}

	private void KNEJIENLBIO()
	{
		AJIMMKEHFMD = null;
		LPMIADLJBGL.Clear();
		ONFDBDDJOLN.Clear();
	}
}
