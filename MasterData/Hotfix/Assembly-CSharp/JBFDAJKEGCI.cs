using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF.DarKov;
using GF.DarKov.FogOfWar.SDF;
using GF2.Audio.Component;
using UnityEngine;

public class JBFDAJKEGCI
{
	private enum ICGHNIHFHJP
	{
		Float,
		Color
	}

	private sealed class JKNOMALGCDL
	{
		public Renderer AOLFOMDJIEE;

		public Material DOMEKLJOAAB;

		public MaterialPropertyBlock ECOIIGPOGLM;

		public MaterialPropertyBlock FMIDEIOBDJG;

		public int CGLMJMGLELH;

		public int NJAPFKJDJBP;

		public ICGHNIHFHJP HDCHGNJBKCA;

		public float LHFACEEMEGF;

		public Color LLNHBBAOEEH;

		public JKNOMALGCDL()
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
	}

	public enum MPPFKEMIPCM
	{
		None,
		Delay,
		Playing,
		Stop,
		Fading,
		Free
	}

	private static readonly int FCIGIBOJNAJ = Shader.PropertyToID("_AdditionalAlpha");

	private static readonly int KPOPOCICBAF = Shader.PropertyToID("_Alpha");

	private static readonly int BHBEKNBDLFE = Shader.PropertyToID("_BaseColor");

	private static readonly int KLKNAFKGAGJ = Shader.PropertyToID("_Color");

	private static readonly int GJIHDICLAIM = Shader.PropertyToID("_TintColor");

	private static readonly int JKMDFILECDL = Shader.PropertyToID("_MainColor");

	[CompilerGenerated]
	private uint KFKEFDHDNNB__BackingField;

	[CompilerGenerated]
	private GameObject FDJFHGGFAFM__BackingField;

	[CompilerGenerated]
	private string BDOHFDHKBFD__BackingField;

	[CompilerGenerated]
	private MPPFKEMIPCM FFOFOBKPMKD__BackingField;

	private ParticleSystem[] BGHEIEEEKJM;

	private Animator[] OALDDLDNFNP;

	private AnimatorCullingMode[] KMPDOHKAMOI;

	private Renderer[] BKALDFGNOGO;

	private bool[] MNADKJFKOBM;

	private readonly List<ParticleSystem> FJIMJOHEADF = new List<ParticleSystem>();

	private VisionExtraSourceProxy[] MEMGHBPGOED;

	private bool[] OFDDABCOOKM;

	private bool BJPPNEPFPCE;

	private bool CMDHMAMIPGN;

	private bool MDHKHJMLLIM = true;

	private bool DPANGECIDPE;

	private ParticleSystemCullingMode[] AMFAJJMMHJP;

	[CompilerGenerated]
	private OMJJHMKPEPB HCKHGAAOBON__BackingField;

	private bool NFADIBMJBDK;

	private readonly List<JKNOMALGCDL> JCGDOMINDGN = new List<JKNOMALGCDL>();

	private EffectAudioComponent LFJOMPDEELN;

	private float CKMIGLNLFDP;

	private float DPHKEFKMHEI;

	private float BDIGBGOMBEJ;

	private float OABLKEALCBB;

	private float NNGMBEAHCCB;

	private bool IBPCBJDEALB;

	private Transform JOKBPJBDIFE;

	private Vector3 ICMFBPPPCLK;

	private bool HHEBGOHFFKH;

	private NOIBENINIII FNBOHDCIINM;

	private GameObject LNFFGKADAEP;

	private bool LCAIGILNNHH;

	private int PGMHPAJOMKK;

	public uint DECAHODEMEC
	{
		[CompilerGenerated]
		get
		{
			return KFKEFDHDNNB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KFKEFDHDNNB__BackingField = value;
		}
	}

	public GameObject EDPOGPNNNLI
	{
		[CompilerGenerated]
		get
		{
			return FDJFHGGFAFM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FDJFHGGFAFM__BackingField = value;
		}
	}

	public string LPKNPCOLKDJ
	{
		[CompilerGenerated]
		get
		{
			return BDOHFDHKBFD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BDOHFDHKBFD__BackingField = value;
		}
	}

	public MPPFKEMIPCM BFNMHCFDELN
	{
		[CompilerGenerated]
		get
		{
			return FFOFOBKPMKD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FFOFOBKPMKD__BackingField = value;
		}
	}

	public bool OGIBJMPHBCJ => BFNMHCFDELN == MPPFKEMIPCM.Free;

	public OMJJHMKPEPB FOGGPDJOKBP
	{
		[CompilerGenerated]
		get
		{
			return HCKHGAAOBON__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HCKHGAAOBON__BackingField = value;
		}
	}

	private void JCOOOOBBBJL()
	{
		foreach (JKNOMALGCDL item in JCGDOMINDGN)
		{
			if (item != null && !(item.AOLFOMDJIEE == null) && item.FMIDEIOBDJG != null)
			{
				if (item.FMIDEIOBDJG.isEmpty)
				{
					item.AOLFOMDJIEE.SetPropertyBlock(null, item.CGLMJMGLELH);
				}
				else
				{
					item.AOLFOMDJIEE.SetPropertyBlock(item.FMIDEIOBDJG, item.CGLMJMGLELH);
				}
			}
		}
	}

	private void ODJAPPDHBEH()
	{
		FHOLNIFFCIC();
		MBPAENOEJEA();
	}

	public void FEFCMDCNIAL(string LJOKKHADJFE, GameObject BPNAMLNEDMJ)
	{
		LPKNPCOLKDJ = LJOKKHADJFE;
		EDPOGPNNNLI = BPNAMLNEDMJ;
		if (!(EDPOGPNNNLI != null))
		{
			return;
		}
		if (BPNAMLNEDMJ.GetComponent<AttachedEffectRoot>() == null)
		{
			BPNAMLNEDMJ.AddComponent<AttachedEffectRoot>();
		}
		BGHEIEEEKJM = BPNAMLNEDMJ.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
		OALDDLDNFNP = BPNAMLNEDMJ.GetComponentsInChildren<Animator>(includeInactive: true);
		KMPDOHKAMOI = new AnimatorCullingMode[OALDDLDNFNP.Length];
		AMFAJJMMHJP = new ParticleSystemCullingMode[BGHEIEEEKJM.Length];
		BKALDFGNOGO = BPNAMLNEDMJ.GetComponentsInChildren<Renderer>(includeInactive: true);
		MNADKJFKOBM = new bool[BKALDFGNOGO.Length];
		if (BGHEIEEEKJM != null)
		{
			ParticleSystem[] bGHEIEEEKJM = BGHEIEEEKJM;
			foreach (ParticleSystem particleSystem in bGHEIEEEKJM)
			{
				if (particleSystem.main.loop)
				{
					OABLKEALCBB = -1f;
					break;
				}
				OABLKEALCBB = Mathf.Max(OABLKEALCBB, particleSystem.main.duration + particleSystem.main.startDelay.constant);
			}
		}
		LFJOMPDEELN = EDPOGPNNNLI.GetComponent<EffectAudioComponent>();
		MEMGHBPGOED = BPNAMLNEDMJ.GetComponentsInChildren<VisionExtraSourceProxy>(includeInactive: true);
		OFDDABCOOKM = new bool[MEMGHBPGOED.Length];
		for (int j = 0; j < MEMGHBPGOED.Length; j++)
		{
			OFDDABCOOKM[j] = MEMGHBPGOED[j] != null && MEMGHBPGOED[j].enabled;
		}
	}

	public void GBCNPCHKCBF()
	{
		MDHKHJMLLIM = true;
		FOGGPDJOKBP = OMJJHMKPEPB.Unknown;
		BCCHCLDFHNE();
		FJIMJOHEADF.Clear();
		DECAHODEMEC = 0u;
		NNGMBEAHCCB = 0f;
		CKMIGLNLFDP = 0f;
		BDIGBGOMBEJ = 0f;
		DPHKEFKMHEI = 0f;
		IBPCBJDEALB = false;
		ODJAPPDHBEH();
		BFNMHCFDELN = MPPFKEMIPCM.Free;
	}

	private void HELLCGFPEIE(float JOBJBBLOBDP)
	{
		JOBJBBLOBDP = Mathf.Clamp01(JOBJBBLOBDP);
		foreach (JKNOMALGCDL item in JCGDOMINDGN)
		{
			if (item != null && !(item.AOLFOMDJIEE == null) && item.ECOIIGPOGLM != null)
			{
				if (item.HDCHGNJBKCA == ICGHNIHFHJP.Float)
				{
					item.ECOIIGPOGLM.SetFloat(item.NJAPFKJDJBP, item.LHFACEEMEGF * JOBJBBLOBDP);
				}
				else
				{
					Color lLNHBBAOEEH = item.LLNHBBAOEEH;
					lLNHBBAOEEH.a = item.LLNHBBAOEEH.a * JOBJBBLOBDP;
					item.ECOIIGPOGLM.SetColor(item.NJAPFKJDJBP, lLNHBBAOEEH);
				}
				item.AOLFOMDJIEE.SetPropertyBlock(item.ECOIIGPOGLM, item.CGLMJMGLELH);
			}
		}
	}

	public void ENFDHFMONIK(uint BELEJMIPJMO)
	{
		DECAHODEMEC = BELEJMIPJMO;
		BFNMHCFDELN = MPPFKEMIPCM.None;
	}

	public void PADJHECFOCO(float MKLGCENPBKL = 0f, float LDFDKFBCNIF = 0f, float NLNEEDPPHFH = 0f, bool PNCJBBDPKBN = false)
	{
		NNGMBEAHCCB = MKLGCENPBKL;
		if (PNCJBBDPKBN && MKLGCENPBKL == 0f)
		{
			NNGMBEAHCCB = OABLKEALCBB;
		}
		CKMIGLNLFDP = LDFDKFBCNIF;
		DPHKEFKMHEI = NLNEEDPPHFH;
		if (DPHKEFKMHEI > 0f && !LCAIGILNNHH)
		{
			ONMJABAIBKA();
		}
		if (CKMIGLNLFDP == 0f)
		{
			PADJHECFOCO();
		}
		else
		{
			EDPOGPNNNLI.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		IBPCBJDEALB = PNCJBBDPKBN;
	}

	private bool PEJHICBBGMK()
	{
		if (LNFFGKADAEP != null)
		{
			return IEEJMMAGEII(FNBOHDCIINM) == LNFFGKADAEP;
		}
		return false;
	}

	private void FDDILFGPGKE()
	{
		if (MEMGHBPGOED == null)
		{
			return;
		}
		for (int i = 0; i < MEMGHBPGOED.Length; i++)
		{
			if (MEMGHBPGOED[i] != null)
			{
				MEMGHBPGOED[i].enabled = OFDDABCOOKM[i];
			}
		}
	}

	private void PADJHECFOCO()
	{
		JCOOOOBBBJL();
		FDDILFGPGKE();
		if (BGHEIEEEKJM != null)
		{
			ParticleSystem[] bGHEIEEEKJM = BGHEIEEEKJM;
			foreach (ParticleSystem particleSystem in bGHEIEEEKJM)
			{
				if (!(particleSystem == null))
				{
					particleSystem.Clear();
					particleSystem.Play();
				}
			}
		}
		DKHJHPCBNON();
		BFNMHCFDELN = MPPFKEMIPCM.Playing;
	}

	internal void Update(float PHLIBECGKMO)
	{
		if (OGIBJMPHBCJ)
		{
			return;
		}
		if (EDPOGPNNNLI == null)
		{
			FHOLNIFFCIC();
			DMAIBPDOCDD.DFEEPCCOFGG.NALMLFBHNBK(this);
			return;
		}
		BCCHCLDFHNE();
		if (BJPPNEPFPCE)
		{
			return;
		}
		if (BFNMHCFDELN == MPPFKEMIPCM.Fading)
		{
			GKLHEKIKCFF();
			BDIGBGOMBEJ = Mathf.Max(0f, BDIGBGOMBEJ - PHLIBECGKMO);
			float jOBJBBLOBDP = ((DPHKEFKMHEI > 0f) ? (BDIGBGOMBEJ / DPHKEFKMHEI) : 0f);
			HELLCGFPEIE(jOBJBBLOBDP);
			if (BDIGBGOMBEJ <= 0f)
			{
				OFCHJEBIIKP();
				DMAIBPDOCDD.DFEEPCCOFGG.NALMLFBHNBK(this);
			}
		}
		else
		{
			if (BFNMHCFDELN == MPPFKEMIPCM.Stop || OGIBJMPHBCJ)
			{
				return;
			}
			if (CKMIGLNLFDP > 0f)
			{
				CKMIGLNLFDP -= PHLIBECGKMO;
				if (CKMIGLNLFDP <= 0f)
				{
					if (EDPOGPNNNLI != null)
					{
						EDPOGPNNNLI.KJKHOEOBEPE(JLDANEKNAAH: true);
						PADJHECFOCO();
					}
					else
					{
						BFNMHCFDELN = MPPFKEMIPCM.Playing;
					}
				}
				else
				{
					BFNMHCFDELN = MPPFKEMIPCM.Delay;
				}
			}
			if (!(NNGMBEAHCCB > 0f))
			{
				return;
			}
			NNGMBEAHCCB -= PHLIBECGKMO;
			if (NNGMBEAHCCB <= 0f)
			{
				if (IBPCBJDEALB)
				{
					DMAIBPDOCDD.DFEEPCCOFGG.NALMLFBHNBK(this);
				}
				else
				{
					OFCHJEBIIKP();
				}
			}
		}
	}

	private static GameObject IEEJMMAGEII(NOIBENINIII AGFOOEIJDHF)
	{
		KLEJAKJNEKA kLEJAKJNEKA = AGFOOEIJDHF?.NKGLAKNLJJM?.DIMLPEDMIBI;
		if (kLEJAKJNEKA == null)
		{
			return null;
		}
		if (!kLEJAKJNEKA.MPLBMOBPADA(out var BPNAMLNEDMJ))
		{
			return null;
		}
		return BPNAMLNEDMJ;
	}

	private void ONMJABAIBKA()
	{
		LCAIGILNNHH = true;
		JCGDOMINDGN.Clear();
		PGMHPAJOMKK = 0;
		if (EDPOGPNNNLI == null)
		{
			return;
		}
		Renderer[] componentsInChildren = EDPOGPNNNLI.GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer renderer in componentsInChildren)
		{
			if (renderer == null)
			{
				continue;
			}
			Material[] sharedMaterials = renderer.sharedMaterials;
			if (sharedMaterials == null)
			{
				continue;
			}
			for (int j = 0; j < sharedMaterials.Length; j++)
			{
				Material material = sharedMaterials[j];
				if (!(material == null))
				{
					if (CPCJKMFJDEM(renderer, j, material, FCIGIBOJNAJ, out var IEELGIJIDAL) || CPCJKMFJDEM(renderer, j, material, KPOPOCICBAF, out IEELGIJIDAL) || ILONIJBEKLA(renderer, j, material, BHBEKNBDLFE, out IEELGIJIDAL) || ILONIJBEKLA(renderer, j, material, KLKNAFKGAGJ, out IEELGIJIDAL) || ILONIJBEKLA(renderer, j, material, GJIHDICLAIM, out IEELGIJIDAL) || ILONIJBEKLA(renderer, j, material, JKMDFILECDL, out IEELGIJIDAL))
					{
						JCGDOMINDGN.Add(IEELGIJIDAL);
					}
					else
					{
						PGMHPAJOMKK++;
					}
				}
			}
		}
	}

	public void OFCHJEBIIKP(bool GBDIEGOIIHH = false)
	{
		if (BGHEIEEEKJM != null)
		{
			ParticleSystem[] bGHEIEEEKJM = BGHEIEEEKJM;
			foreach (ParticleSystem particleSystem in bGHEIEEEKJM)
			{
				if (!(particleSystem == null))
				{
					particleSystem.Stop();
					if (GBDIEGOIIHH)
					{
						particleSystem.Clear();
					}
				}
			}
		}
		LFJOMPDEELN?.OFCHJEBIIKP();
		ODJAPPDHBEH();
		BFNMHCFDELN = MPPFKEMIPCM.Stop;
	}

	private void GKLHEKIKCFF()
	{
		if (HHEBGOHFFKH)
		{
			return;
		}
		if (JOKBPJBDIFE == null || !PEJHICBBGMK())
		{
			FHOLNIFFCIC();
			return;
		}
		EDPOGPNNNLI.transform.position = JOKBPJBDIFE.TransformPoint(ICMFBPPPCLK);
		if (!NFADIBMJBDK)
		{
			EDPOGPNNNLI.transform.rotation = JOKBPJBDIFE.rotation;
		}
	}

	public bool IMLCFJJHCGA()
	{
		if (OGIBJMPHBCJ)
		{
			return false;
		}
		if (BFNMHCFDELN == MPPFKEMIPCM.Fading)
		{
			return true;
		}
		if (DPHKEFKMHEI > 0f && EDPOGPNNNLI != null && BFNMHCFDELN != MPPFKEMIPCM.Stop)
		{
			OPIIEDOFNHD();
			return true;
		}
		if (BFNMHCFDELN != MPPFKEMIPCM.Stop)
		{
			OFCHJEBIIKP();
		}
		return false;
	}

	public void DKHJHPCBNON()
	{
		if (LFJOMPDEELN != null)
		{
			LFJOMPDEELN.PADJHECFOCO();
		}
	}

	public void IKFEKJOELCN(Vector3 OPADFCOKLIM)
	{
		if (!(EDPOGPNNNLI == null))
		{
			EDPOGPNNNLI.transform.position = OPADFCOKLIM;
		}
	}

	public void PADJHECFOCO(OCPKMAPNEAI EFKLPICPEEE)
	{
		HHEBGOHFFKH = EFKLPICPEEE.BHKAODMKAHP;
		FOGGPDJOKBP = EFKLPICPEEE.IMJEPJKHLDA;
		AHPPCKAIMPI(EFKLPICPEEE.OPADFCOKLIM, EFKLPICPEEE.LLKOLAIIBDB, EFKLPICPEEE.NLEPJEHDPIN);
		if (EFKLPICPEEE.GFNPAGLLMBF != null)
		{
			HHENKMBDAJB(EFKLPICPEEE.GFNPAGLLMBF, EFKLPICPEEE.DEPHEPBBEPG, EFKLPICPEEE.MLFEHHBOKDK);
			if (HHEBGOHFFKH)
			{
				EDPOGPNNNLI.transform.localScale = Vector3.one;
			}
			NFADIBMJBDK = EFKLPICPEEE.HNNMPOKMMOM == MLNDPCGMJNM.AlwaysPos;
		}
		PADJHECFOCO(EFKLPICPEEE.MKLGCENPBKL, EFKLPICPEEE.LDFDKFBCNIF, EFKLPICPEEE.NLNEEDPPHFH, EFKLPICPEEE.PNCJBBDPKBN);
		BCCHCLDFHNE();
	}

	public void AHPPCKAIMPI(Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB, Vector3 NLEPJEHDPIN)
	{
		if (!(EDPOGPNNNLI == null))
		{
			EDPOGPNNNLI.transform.rotation = LLKOLAIIBDB;
			EDPOGPNNNLI.transform.position = OPADFCOKLIM;
			EDPOGPNNNLI.transform.localScale = NLEPJEHDPIN;
		}
	}

	private void OPIIEDOFNHD()
	{
		BDIGBGOMBEJ = DPHKEFKMHEI;
		BFNMHCFDELN = MPPFKEMIPCM.Fading;
		if (!HHEBGOHFFKH)
		{
			MBPAENOEJEA();
		}
		AEIPAIKGNKC();
		if (BGHEIEEEKJM != null)
		{
			ParticleSystem[] bGHEIEEEKJM = BGHEIEEEKJM;
			foreach (ParticleSystem particleSystem in bGHEIEEEKJM)
			{
				if (!(particleSystem == null))
				{
					particleSystem.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmitting);
				}
			}
		}
		LFJOMPDEELN?.OFCHJEBIIKP();
		ICIOJEPCABA();
	}

	private void PIGGEMKMDAP()
	{
		if (EDPOGPNNNLI == null)
		{
			return;
		}
		bool flag = !MDHKHJMLLIM || CMDHMAMIPGN;
		if (flag == DPANGECIDPE)
		{
			return;
		}
		for (int i = 0; i < BKALDFGNOGO.Length; i++)
		{
			Renderer renderer = BKALDFGNOGO[i];
			if (!(renderer == null))
			{
				if (flag)
				{
					MNADKJFKOBM[i] = renderer.forceRenderingOff;
				}
				renderer.forceRenderingOff = flag || MNADKJFKOBM[i];
			}
		}
		for (int j = 0; j < BGHEIEEEKJM.Length; j++)
		{
			ParticleSystem particleSystem = BGHEIEEEKJM[j];
			if (!(particleSystem == null))
			{
				ParticleSystem.MainModule main = particleSystem.main;
				if (flag)
				{
					AMFAJJMMHJP[j] = main.cullingMode;
				}
				main.cullingMode = (flag ? ParticleSystemCullingMode.AlwaysSimulate : AMFAJJMMHJP[j]);
			}
		}
		for (int k = 0; k < OALDDLDNFNP.Length; k++)
		{
			Animator animator = OALDDLDNFNP[k];
			if (!(animator == null))
			{
				if (flag)
				{
					KMPDOHKAMOI[k] = animator.cullingMode;
				}
				animator.cullingMode = ((!flag) ? KMPDOHKAMOI[k] : AnimatorCullingMode.AlwaysAnimate);
			}
		}
		DPANGECIDPE = flag;
	}

	private static bool ILONIJBEKLA(Renderer PIKMELFJMGI, int CLPOJKOAPAM, Material GBHHJDCNCLH, int DJNFPLOFLIE, out JKNOMALGCDL IEELGIJIDAL)
	{
		IEELGIJIDAL = null;
		if (PIKMELFJMGI == null || GBHHJDCNCLH == null || !GBHHJDCNCLH.HasProperty(DJNFPLOFLIE))
		{
			return false;
		}
		Color color = GBHHJDCNCLH.GetColor(DJNFPLOFLIE);
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		MaterialPropertyBlock materialPropertyBlock2 = new MaterialPropertyBlock();
		PIKMELFJMGI.GetPropertyBlock(materialPropertyBlock, CLPOJKOAPAM);
		PIKMELFJMGI.GetPropertyBlock(materialPropertyBlock2, CLPOJKOAPAM);
		IEELGIJIDAL = new JKNOMALGCDL
		{
			AOLFOMDJIEE = PIKMELFJMGI,
			DOMEKLJOAAB = GBHHJDCNCLH,
			ECOIIGPOGLM = materialPropertyBlock,
			FMIDEIOBDJG = materialPropertyBlock2,
			CGLMJMGLELH = CLPOJKOAPAM,
			NJAPFKJDJBP = DJNFPLOFLIE,
			HDCHGNJBKCA = ICGHNIHFHJP.Color,
			LLNHBBAOEEH = color
		};
		return true;
	}

	private void MBPAENOEJEA()
	{
		if (EDPOGPNNNLI != null && DarKovGameRoot.Ins != null && DarKovGameRoot.Ins.EffectRoot != null)
		{
			Transform transform = DarKovGameRoot.Ins.EffectRoot.transform;
			if (EDPOGPNNNLI.transform.parent != transform)
			{
				EDPOGPNNNLI.transform.SetParent(transform);
			}
		}
	}

	private void AEIPAIKGNKC()
	{
		foreach (JKNOMALGCDL item in JCGDOMINDGN)
		{
			if (item != null && !(item.AOLFOMDJIEE == null) && !(item.DOMEKLJOAAB == null) && item.ECOIIGPOGLM != null && item.FMIDEIOBDJG != null)
			{
				item.AOLFOMDJIEE.GetPropertyBlock(item.ECOIIGPOGLM, item.CGLMJMGLELH);
				item.AOLFOMDJIEE.GetPropertyBlock(item.FMIDEIOBDJG, item.CGLMJMGLELH);
				if (item.HDCHGNJBKCA == ICGHNIHFHJP.Float)
				{
					item.LHFACEEMEGF = item.DOMEKLJOAAB.GetFloat(item.NJAPFKJDJBP);
				}
				else
				{
					item.LLNHBBAOEEH = item.DOMEKLJOAAB.GetColor(item.NJAPFKJDJBP);
				}
			}
		}
	}

	private void ICIOJEPCABA()
	{
		if (MEMGHBPGOED == null)
		{
			return;
		}
		for (int i = 0; i < MEMGHBPGOED.Length; i++)
		{
			if (MEMGHBPGOED[i] != null)
			{
				MEMGHBPGOED[i].enabled = false;
			}
		}
	}

	internal void BCCHCLDFHNE()
	{
		if (EDPOGPNNNLI == null || OGIBJMPHBCJ)
		{
			return;
		}
		MADPHEKFNMM mADPHEKFNMM = MADPHEKFNMM.IMEHFOJFKKB;
		CMDHMAMIPGN = FOGGPDJOKBP == OMJJHMKPEPB.Gameplay && mADPHEKFNMM != null && mADPHEKFNMM.DBLGDPELFAF.LKHEGHDHKDB;
		PIGGEMKMDAP();
		bool flag = FOGGPDJOKBP == OMJJHMKPEPB.Gameplay && ANONFFFAHIH.EJCBMNDMHIE;
		if (flag == BJPPNEPFPCE)
		{
			return;
		}
		BJPPNEPFPCE = flag;
		if (flag)
		{
			ParticleSystem[] bGHEIEEEKJM = BGHEIEEEKJM;
			foreach (ParticleSystem particleSystem in bGHEIEEEKJM)
			{
				if (particleSystem != null && particleSystem.isPlaying)
				{
					FJIMJOHEADF.Add(particleSystem);
					particleSystem.Pause(withChildren: false);
				}
			}
			LFJOMPDEELN?.OFCHJEBIIKP();
			return;
		}
		foreach (ParticleSystem item in FJIMJOHEADF)
		{
			if (item != null && item.isPaused)
			{
				item.Play(withChildren: false);
			}
		}
		FJIMJOHEADF.Clear();
	}

	private static bool CPCJKMFJDEM(Renderer PIKMELFJMGI, int CLPOJKOAPAM, Material GBHHJDCNCLH, int DJNFPLOFLIE, out JKNOMALGCDL IEELGIJIDAL)
	{
		IEELGIJIDAL = null;
		if (PIKMELFJMGI == null || GBHHJDCNCLH == null || !GBHHJDCNCLH.HasProperty(DJNFPLOFLIE))
		{
			return false;
		}
		float lHFACEEMEGF = GBHHJDCNCLH.GetFloat(DJNFPLOFLIE);
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		MaterialPropertyBlock materialPropertyBlock2 = new MaterialPropertyBlock();
		PIKMELFJMGI.GetPropertyBlock(materialPropertyBlock, CLPOJKOAPAM);
		PIKMELFJMGI.GetPropertyBlock(materialPropertyBlock2, CLPOJKOAPAM);
		IEELGIJIDAL = new JKNOMALGCDL
		{
			AOLFOMDJIEE = PIKMELFJMGI,
			DOMEKLJOAAB = GBHHJDCNCLH,
			ECOIIGPOGLM = materialPropertyBlock,
			FMIDEIOBDJG = materialPropertyBlock2,
			CGLMJMGLELH = CLPOJKOAPAM,
			NJAPFKJDJBP = DJNFPLOFLIE,
			HDCHGNJBKCA = ICGHNIHFHJP.Float,
			LHFACEEMEGF = lHFACEEMEGF
		};
		return true;
	}

	private void FHOLNIFFCIC()
	{
		JOKBPJBDIFE = null;
		FNBOHDCIINM = null;
		LNFFGKADAEP = null;
		HHEBGOHFFKH = false;
	}

	public void HHENKMBDAJB(Transform IEELGIJIDAL, Vector3 MKEMAJFGGCH, NOIBENINIII AGFOOEIJDHF)
	{
		if (!(EDPOGPNNNLI == null) && !(IEELGIJIDAL == null))
		{
			JOKBPJBDIFE = IEELGIJIDAL;
			ICMFBPPPCLK = MKEMAJFGGCH;
			FNBOHDCIINM = AGFOOEIJDHF;
			LNFFGKADAEP = IEEJMMAGEII(AGFOOEIJDHF);
			EDPOGPNNNLI.transform.SetParent(IEELGIJIDAL);
			EDPOGPNNNLI.transform.localPosition = MKEMAJFGGCH;
			EDPOGPNNNLI.transform.localRotation = Quaternion.identity;
		}
	}

	public void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		MDHKHJMLLIM = KGLHBNLBMMA;
		PIGGEMKMDAP();
	}
}
