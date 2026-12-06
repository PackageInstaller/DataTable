using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Barrack.TimelineTool.BarrackTimelineCamera;
using CommonFrameWork;
using Framework.Model;
using GF2.Cutscene;
using GF2.Physics;
using UI._3DModel.FacilityBarrack;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public abstract class BOJFGPGNBNC : AEMIODFJKKJ, ENCNFDNCNNN, GCDEMCOHMAH
{
	[CompilerGenerated]
	private sealed class JGJEANEKOMI
	{
		public Action<PlayableDirector> onStepped;

		internal void KHHGKNKBIOH(PlayableDirector obj)
		{
			if ((bool)obj)
			{
				onStepped?.Invoke(obj);
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(obj.gameObject);
			}
		}

		public JGJEANEKOMI()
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

	[CompilerGenerated]
	private RagdollMonitor JFEADPAOBLM__BackingField;

	[CompilerGenerated]
	private Transform LJPHBGOPABI__BackingField;

	[CompilerGenerated]
	private HHJDAHGOEAP MFALKOMHDML__BackingField;

	[CompilerGenerated]
	private FKMFCFOHBLN FOKKANJMAIK__BackingField;

	[CompilerGenerated]
	private HGDAPNHKOBM JLCIPOIFFAC__BackingField;

	[CompilerGenerated]
	private AnimConfig OPAOPBKPKGD__BackingField;

	[CompilerGenerated]
	private bool BODFJCOJCJG__BackingField;

	[CompilerGenerated]
	private Transform BOECOKBFKFH__BackingField;

	[CompilerGenerated]
	private Transform FDDGLOPLIOH__BackingField;

	[CompilerGenerated]
	private GFAnimationEvent POMKBGJBIIH__BackingField;

	[CompilerGenerated]
	private bool FGMJNFCGPMF__BackingField;

	[CompilerGenerated]
	private IMMHBFHMCNC GGAMNECHMHA__BackingField;

	protected KIOINEHAAON DGHEKPKIGJO;

	private KMJEMIFKOOI LFPPIPOANDF;

	private KNCPGHPHDDK.KBKGELOJBNL MNOKHCPFDDD;

	private bool LFDFCHJDIEC;

	private float LPGOGJEPKAO;

	private PNKNHPBGGFG GHLCKLDJPIA;

	private MeshRenderer HIGCFDGCHEG;

	private Transform AFNBJIABPEO;

	private Dictionary<PIMILFHPNJI, PNKNHPBGGFG> MPMGABAJPGN = new Dictionary<PIMILFHPNJI, PNKNHPBGGFG>();

	[CompilerGenerated]
	private readonly bool CFGILCBNCDO__BackingField = true;

	[CompilerGenerated]
	private ModelLgpBehaviour FCBGGHDJOLE__BackingField;

	[CompilerGenerated]
	private LODCustomGroup JIEEFKMPFHI__BackingField;

	protected bool NHEHCKPBAGN;

	private int HIGIALGGBGK;

	[CompilerGenerated]
	private bool DDCHJJNLJDE__BackingField;

	private readonly List<AnimationClip> IIJGOGBCIOG = new List<AnimationClip>();

	private readonly List<GameObject> PFGMKMCIJBD = new List<GameObject>();

	private PlayableDirector DGHDEHALJAN;

	private const string MBJLKMHBPBA = "c_{0}_Cloth_{1}";

	public RagdollMonitor PJHLADMGOIM
	{
		[CompilerGenerated]
		get
		{
			return JFEADPAOBLM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JFEADPAOBLM__BackingField = value;
		}
	}

	public DFGCIEMFOOG PPLFOJFOEFD => LFPPIPOANDF;

	public Transform FDDBKBEGBNL
	{
		[CompilerGenerated]
		get
		{
			return LJPHBGOPABI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LJPHBGOPABI__BackingField = value;
		}
	}

	public HHJDAHGOEAP ACPDBHOHOEF
	{
		[CompilerGenerated]
		get
		{
			return MFALKOMHDML__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MFALKOMHDML__BackingField = value;
		}
	}

	public FKMFCFOHBLN LHMFELNJBPH
	{
		[CompilerGenerated]
		get
		{
			return FOKKANJMAIK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FOKKANJMAIK__BackingField = value;
		}
	}

	public HGDAPNHKOBM CIENNEBFEHB
	{
		[CompilerGenerated]
		get
		{
			return JLCIPOIFFAC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JLCIPOIFFAC__BackingField = value;
		}
	}

	public AnimConfig KHEOJPKDDPJ
	{
		[CompilerGenerated]
		get
		{
			return OPAOPBKPKGD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OPAOPBKPKGD__BackingField = value;
		}
	}

	public bool PMMBBFKOCED
	{
		get
		{
			if (!CIENNEBFEHB.LNJFPFIEJKP)
			{
				return JAODIHNOHNI;
			}
			return true;
		}
	}

	public bool JAODIHNOHNI
	{
		[CompilerGenerated]
		get
		{
			return BODFJCOJCJG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BODFJCOJCJG__BackingField = value;
		}
	}

	public Transform BIMLIPCAPBJ
	{
		[CompilerGenerated]
		get
		{
			return BOECOKBFKFH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BOECOKBFKFH__BackingField = value;
		}
	}

	public Transform HGHLEDBPONB
	{
		[CompilerGenerated]
		get
		{
			return FDDGLOPLIOH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FDDGLOPLIOH__BackingField = value;
		}
	}

	public GFAnimationEvent DJEOCHIHJOH
	{
		[CompilerGenerated]
		get
		{
			return POMKBGJBIIH__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			POMKBGJBIIH__BackingField = value;
		}
	}

	public bool GENHMNKEKID
	{
		[CompilerGenerated]
		get
		{
			return FGMJNFCGPMF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FGMJNFCGPMF__BackingField = value;
		}
	}

	public IMMHBFHMCNC ONIDKPLJLLL
	{
		[CompilerGenerated]
		get
		{
			return GGAMNECHMHA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GGAMNECHMHA__BackingField = value;
		}
	}

	public LHKHIPOIJKD KGKLBBJNEKO => DGHEKPKIGJO;

	protected virtual bool AGNHNECFBOD
	{
		[CompilerGenerated]
		get
		{
			return CFGILCBNCDO__BackingField;
		}
	}

	public virtual bool OGBAHCALEMB
	{
		get
		{
			return NHEHCKPBAGN;
		}
		set
		{
			if (value == NHEHCKPBAGN)
			{
				return;
			}
			NHEHCKPBAGN = value;
			if (NHEHCKPBAGN || !AGNHNECFBOD)
			{
				if (PPLFOJFOEFD.AFFJPPPMDLD)
				{
					PPLFOJFOEFD.GBJJDCJBILI = true;
				}
				CGALHNDBCOK.gameObject.SetActive(value: false);
			}
			else
			{
				CGALHNDBCOK.gameObject.SetActive(value: true);
				if (PPLFOJFOEFD.AFFJPPPMDLD)
				{
					PPLFOJFOEFD.GBJJDCJBILI = false;
				}
			}
		}
	}

	public float BBKECHPMGFP
	{
		get
		{
			return PPLFOJFOEFD.JENMMJFKBCO;
		}
		set
		{
			if (Mathf.Abs(value - 1f) > 0.0001f && Mathf.Abs(PPLFOJFOEFD.JENMMJFKBCO - 1f) > 0.001f)
			{
				Debug.LogError("动画器速度未重置就被继续设值，不合法");
			}
			else
			{
				PPLFOJFOEFD.JENMMJFKBCO = value;
			}
		}
	}

	public ModelLgpBehaviour APHJFHFCLKM
	{
		[CompilerGenerated]
		get
		{
			return FCBGGHDJOLE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FCBGGHDJOLE__BackingField = value;
		}
	}

	public LODCustomGroup MCJFBKBCHEO
	{
		[CompilerGenerated]
		get
		{
			return JIEEFKMPFHI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JIEEFKMPFHI__BackingField = value;
		}
	}

	public override Vector3 BMPKMJAHGJB
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0007: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 3;
			/*Error near IL_0008: Unknown opcode: 0xC1*/;
		}
		set
		{
			if (CGALHNDBCOK != null)
			{
				CGALHNDBCOK.localPosition = value;
			}
		}
	}

	public bool CKNJAEIGGBO
	{
		[CompilerGenerated]
		get
		{
			return DDCHJJNLJDE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DDCHJJNLJDE__BackingField = value;
		}
	}

	public void KDOLFPLKILA(float LDFDKFBCNIF, float MKLGCENPBKL)
	{
		AOJJHIILIGN(IMBDBDFDNLH: false);
		CKNJAEIGGBO = true;
		if (DGHEKPKIGJO != null)
		{
			Texture dILMMFILMGH = APEBDBONLFN.NEPNMLCOBMP(HICEHFOEPCO.eDisslove);
			DGHEKPKIGJO.KNEPBHAHGHF(dILMMFILMGH, LDFDKFBCNIF, MKLGCENPBKL);
		}
	}

	public override void GCOIBHGFMOC(bool MNNGPDJEIKF = true)
	{
		ILCJGPLKOLL();
		DHLPCBAEANH();
		HDFNBDGOOKE();
		DGHEKPKIGJO = null;
		MPMGABAJPGN.Clear();
		if (CGALHNDBCOK != null)
		{
			CGALHNDBCOK.SetParent(null, worldPositionStays: false);
		}
		base.GCOIBHGFMOC(MNNGPDJEIKF);
		FDDBKBEGBNL = null;
		AFNBJIABPEO = null;
		GHLCKLDJPIA = null;
		MNOKHCPFDDD = null;
		PJHLADMGOIM = null;
		CIENNEBFEHB = null;
		BIMLIPCAPBJ = null;
		HGHLEDBPONB = null;
		HIGCFDGCHEG = null;
		JAODIHNOHNI = false;
		HIGIALGGBGK = 0;
		ONIDKPLJLLL?.GCOIBHGFMOC();
		ONIDKPLJLLL = null;
	}

	private void JBCACFKEGJF(OOEDOMCFFAM OKOHJMONMDH, PMOFCMNLOIB NKODFLCLOKA, string MCIGEDGMPKK)
	{
		if (OKOHJMONMDH == null || FNBPEMFDKOM == null)
		{
			return;
		}
		bool flag = MCIGEDGMPKK.Contains(FFNJFLLKPJB.BarrackEntrance.ToString());
		bool flag2 = MCIGEDGMPKK.Contains(FFNJFLLKPJB.BarrackChangeClothes.ToString());
		if (!flag && !flag2)
		{
			return;
		}
		if (PFGMKMCIJBD.Count > 0)
		{
			foreach (GameObject item in PFGMKMCIJBD)
			{
				if ((bool)item)
				{
					item.SetActive(value: false);
					item.SetActive(value: true);
				}
			}
			return;
		}
		foreach (uint item2 in OKOHJMONMDH.AIDMFFPFLEH)
		{
			BDFHLHEJMNG dataById = LKPKEOCIFAI.NCAKCIHMPKG.GetDataById(item2);
			GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.FGFDKKNHMBE(dataById.FGKOPCBALLI);
			if (!(gameObject == null))
			{
				PFGMKMCIJBD.Add(gameObject);
				Transform parent = FNBPEMFDKOM.transform.Find(dataById.MMOIDFJDFAI);
				gameObject.transform.SetParent(parent);
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localEulerAngles = Vector3.zero;
				gameObject.transform.localScale = Vector3.one;
			}
		}
	}

	public override void Update()
	{
		base.Update();
		float deltaTime = Time.deltaTime;
		ACPDBHOHOEF?.Update(deltaTime);
		LHMFELNJBPH?.Update(deltaTime);
		IMIHJHLPNIN();
		if (CIENNEBFEHB.GCPANNOOBDF)
		{
			GGIIHKGPGNP();
		}
	}

	public void MBKEILJHHEO(string MCIGEDGMPKK, PMOFCMNLOIB NKODFLCLOKA, out double MKLGCENPBKL)
	{
		MKLGCENPBKL = 0.0;
		if (!string.IsNullOrWhiteSpace(MCIGEDGMPKK))
		{
			AnimationClip animationClip = Singleton<JIHMNDGPNMF>.Instance.GNAMJBPNPDH(MCIGEDGMPKK);
			if (!(animationClip == null))
			{
				MKLGCENPBKL = animationClip.length / Mathf.Max(NKODFLCLOKA.JENMMJFKBCO, 0.1f);
				IIJGOGBCIOG.Add(animationClip);
				PPLFOJFOEFD.PBJGKHMMOLM(animationClip);
			}
		}
	}

	public void ONFJGNOANJG(KNCPGHPHDDK.KBKGELOJBNL KMOOFNBODMM)
	{
		MNOKHCPFDDD = KMOOFNBODMM;
	}

	protected abstract void IKOCNDLCPEB(Transform BBLMDLANAKJ, bool EHPOKFBPGMB, out KIOINEHAAON IINKOPCEIEO);

	protected virtual bool KLJBGIBCMDM()
	{
		Vector3 position = NKKIJGDCLGA.NKAPEHMHMDB.transform.position;
		float magnitude = (CGALHNDBCOK.position - position).magnitude;
		float fLFFOBIOCPG = ((AFNBJIABPEO != null) ? (AFNBJIABPEO.position - position).magnitude : 0f);
		if (KBEBLHEANKM.IBGLEIJKDGN(NKKIJGDCLGA.NKAPEHMHMDB, CGALHNDBCOK.position, magnitude, KBEBLHEANKM.JIMGCKPPBOJ(), out var PFMMHOHNIAA) || (AFNBJIABPEO != null && KBEBLHEANKM.IBGLEIJKDGN(NKKIJGDCLGA.NKAPEHMHMDB, AFNBJIABPEO.position, fLFFOBIOCPG, KBEBLHEANKM.JIMGCKPPBOJ(), out PFMMHOHNIAA)))
		{
			return true;
		}
		return false;
	}

	private void KDKPBPDLFNC(PlayableDirector GJLMNAGABCP, bool AIHNDAKLADB)
	{
		if (GJLMNAGABCP == null)
		{
			return;
		}
		TimelineAsset timelineAsset = GJLMNAGABCP.playableAsset as TimelineAsset;
		if (timelineAsset == null || !AIHNDAKLADB)
		{
			return;
		}
		foreach (TrackAsset outputTrack in timelineAsset.GetOutputTracks())
		{
			TrackAsset current;
			if ((object)(current = outputTrack) == null)
			{
				continue;
			}
			List<IMarker> list = new List<IMarker>();
			foreach (IMarker marker in current.GetMarkers())
			{
				list.Add(marker);
			}
			foreach (IMarker item in list)
			{
				current.DeleteMarker(item);
			}
		}
		BarrackTimelineCameraBehaviour component = GJLMNAGABCP.gameObject.GetComponent<BarrackTimelineCameraBehaviour>();
		if ((bool)component)
		{
			UnityEngine.Object.Destroy(component);
		}
	}

	public void BNGCAIEBDAE(Color DEMILDDLMBN)
	{
		if (HIGIALGGBGK++ == 0 && DGHEKPKIGJO != null)
		{
			DGHEKPKIGJO.BNGCAIEBDAE(DEMILDDLMBN);
		}
	}

	public void BBKMBALAPPA()
	{
		if ((bool)DGHDEHALJAN)
		{
			FEBFGMODJPK.CBBIOKLAKDP(DGHDEHALJAN);
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(DGHDEHALJAN.gameObject);
			DGHDEHALJAN = null;
		}
		if (LFPPIPOANDF != null && LFPPIPOANDF.PPLFOJFOEFD != null)
		{
			BBKECHPMGFP = 1f;
		}
		foreach (AnimationClip item in IIJGOGBCIOG)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item);
		}
		IIJGOGBCIOG.Clear();
		foreach (GameObject item2 in PFGMKMCIJBD)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item2);
		}
		PFGMKMCIJBD.Clear();
		PPLFOJFOEFD.GCOIBHGFMOC();
	}

	public BOJFGPGNBNC(long FDJILAAJAHE)
		: base(FDJILAAJAHE)
	{
	}

	protected void DNOKEFJFPGD(HGDAPNHKOBM FMMAKAFCODO, KLFLCLAAAAC PAPJDGEPNMB, GameObject LLJMDMEOLKJ, bool OBKPJFDACDL = true, bool FHADDEDEOGD = true, bool EHPOKFBPGMB = true)
	{
		base.LPGHBBNLIFA(PAPJDGEPNMB, LLJMDMEOLKJ, OBKPJFDACDL);
		CIENNEBFEHB = FMMAKAFCODO;
		LFDFCHJDIEC = PAPJDGEPNMB == KLFLCLAAAAC.eGun || PAPJDGEPNMB == KLFLCLAAAAC.eEnemy || PAPJDGEPNMB == KLFLCLAAAAC.eSummoned;
		NHEHCKPBAGN = false;
		JAODIHNOHNI = false;
		CKNJAEIGGBO = false;
		if (LLJMDMEOLKJ != null)
		{
			KHEOJPKDDPJ = LLJMDMEOLKJ.GetComponentInChildren<AnimConfig>();
			if (KHEOJPKDDPJ == null)
			{
				KHEOJPKDDPJ = LLJMDMEOLKJ.AddComponent<AnimConfig>();
			}
			MCJFBKBCHEO = LLJMDMEOLKJ.GetComponent<LODCustomGroup>();
			if (FHADDEDEOGD)
			{
				RoleMeshHideOnStart[] componentsInChildren = LLJMDMEOLKJ.GetComponentsInChildren<RoleMeshHideOnStart>(includeInactive: true);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].KJKHOEOBEPE(JLDANEKNAAH: false);
				}
			}
			if (MCJFBKBCHEO != null)
			{
				MCJFBKBCHEO.MLMEEEDKBPA(DEGIKJNDPNE: true);
				MCJFBKBCHEO.OLAKMJHCFOA(ECACABAAFDJ: true);
				MCJFBKBCHEO.FPFPMMGJCFD(OBIMIJEHMMO: false);
			}
		}
		Transform transform = NLEJCFPPLII();
		if (transform != null)
		{
			ACPDBHOHOEF = new HHJDAHGOEAP(transform, KHEOJPKDDPJ);
			LHMFELNJBPH = new FKMFCFOHBLN(transform, KHEOJPKDDPJ);
			DJEOCHIHJOH = transform.GetComponent<GFAnimationEvent>();
			Animator component = transform.GetComponent<Animator>();
			LFPPIPOANDF = new KMJEMIFKOOI(component, GPNEDNDNELJ);
			LFPPIPOANDF.Update();
			HGNLOOCFFKE(transform);
			IKOCNDLCPEB(transform, EHPOKFBPGMB, out DGHEKPKIGJO);
			ONIDKPLJLLL = new IMMHBFHMCNC(this);
			KNIPECKACDN();
		}
	}

	protected virtual Transform NLEJCFPPLII()
	{
		return CGALHNDBCOK;
	}

	private void PBJGKHMMOLM(OOEDOMCFFAM OKOHJMONMDH, string AOPOLNGHEMK, string MCIGEDGMPKK, PMOFCMNLOIB NKODFLCLOKA, out double MKLGCENPBKL)
	{
		MKLGCENPBKL = 0.0;
		if (string.IsNullOrWhiteSpace(AOPOLNGHEMK) || string.IsNullOrWhiteSpace(MCIGEDGMPKK))
		{
			return;
		}
		AnimationClip animationClip = null;
		if (NKODFLCLOKA.PGNKHAHKBGE)
		{
			string bNDAAFFGFAA = string.Empty;
			string[] lobby_Stuffs = PlayPlayableClip.Lobby_Stuffs;
			foreach (string text in lobby_Stuffs)
			{
				if (MCIGEDGMPKK.Contains(text))
				{
					bNDAAFFGFAA = text;
					break;
				}
			}
			animationClip = Singleton<JIHMNDGPNMF>.Instance.IGMAGBGGDBA(AOPOLNGHEMK, bNDAAFFGFAA, MCIGEDGMPKK);
		}
		else
		{
			animationClip = Singleton<JIHMNDGPNMF>.Instance.PHPLBPIHNEF(AOPOLNGHEMK, MCIGEDGMPKK);
		}
		if (!(animationClip == null))
		{
			float num = NKODFLCLOKA.JENMMJFKBCO;
			if (num == 0f)
			{
				num = 0.1f;
			}
			BBKECHPMGFP = num;
			MKLGCENPBKL = animationClip.length / BBKECHPMGFP;
			IIJGOGBCIOG.Add(animationClip);
			PPLFOJFOEFD.PBJGKHMMOLM(animationClip);
			JBCACFKEGJF(OKOHJMONMDH, NKODFLCLOKA, MCIGEDGMPKK);
		}
	}

	private void CPCCNKDILEP(PlayableDirector GJLMNAGABCP, bool AIHNDAKLADB)
	{
		if (!GJLMNAGABCP || !(GJLMNAGABCP.playableAsset is TimelineAsset timelineAsset))
		{
			return;
		}
		foreach (TrackAsset rootTrack in timelineAsset.GetRootTracks())
		{
			if (rootTrack is GroupTrack groupTrack && !(groupTrack.name != "VFX"))
			{
				groupTrack.muted = AIHNDAKLADB;
			}
		}
		Transform transform = GJLMNAGABCP.transform.Find("VFX");
		if (!(transform == null))
		{
			transform.gameObject.SetActive(!AIHNDAKLADB);
		}
	}

	public void ICAOELBHGKJ()
	{
		JPEBBLBBPFD lBAGFFMFJLC = JPEBBLBBPFD.HKLKNDGMIDF(NLEJCFPPLII().gameObject, KLFLCLAAAAC, StageSide.NAN, MultiMeshMaterialSwitcher.AMIAAFKDOOL.Combat);
		DGHEKPKIGJO?.IGOLKHAFFFB(lBAGFFMFJLC);
	}

	public PNKNHPBGGFG MPJKALMKEDE(uint PAPJDGEPNMB)
	{
		if (MPMGABAJPGN.TryGetValue((PIMILFHPNJI)PAPJDGEPNMB, out var value))
		{
			return value;
		}
		return null;
	}

	public override void JFMPBAPKJHD(Transform IIHMKDNGOAA, bool MLMFBAEMDBM = false, bool DEOFNMNBAKN = true)
	{
		FDDBKBEGBNL = IIHMKDNGOAA;
		if (MLMFBAEMDBM)
		{
			CDGBJPIFIIN(IIHMKDNGOAA, DEOFNMNBAKN);
		}
	}

	private void GGIIHKGPGNP()
	{
		if (GENHMNKEKID && DGHEKPKIGJO != null && LFDFCHJDIEC && Time.time > LPGOGJEPKAO + 0.5f)
		{
			bool dOPNDNCHIAB = !KHEOJPKDDPJ.HideModelCoverRender && KLJBGIBCMDM();
			DGHEKPKIGJO.FELIHKPDNBG(dOPNDNCHIAB);
			LPGOGJEPKAO = Time.time;
		}
	}

	private void ILCJGPLKOLL()
	{
		ACPDBHOHOEF?.BGEOHDGJPOC();
		LHMFELNJBPH?.BGEOHDGJPOC();
	}

	private void LKCCCDICILE(PlayableDirector GJLMNAGABCP, GameObject PEDANDMBJDE)
	{
		if (!GJLMNAGABCP || !PEDANDMBJDE)
		{
			return;
		}
		ModelBonesGroup component = PEDANDMBJDE.GetComponent<ModelBonesGroup>();
		ModelLgpBehaviour component2 = PEDANDMBJDE.GetComponent<ModelLgpBehaviour>();
		foreach (PlayableBinding output in GJLMNAGABCP.playableAsset.outputs)
		{
			if (output.streamName == "Character")
			{
				GJLMNAGABCP.SetGenericBinding(output.sourceObject, PEDANDMBJDE);
			}
			else if (output.streamName.Contains("Weapon"))
			{
				GJLMNAGABCP.SetGenericBinding(output.sourceObject, component.Weapon);
			}
			else if (output.streamName.Contains("Load Effect Track") || output.streamName.Contains("PlayerCostumeEffect"))
			{
				GJLMNAGABCP.SetGenericBinding(output.sourceObject, component2);
			}
		}
	}

	private void LDMOJPJFNKL(PlayableDirector GJLMNAGABCP)
	{
		if ((bool)GJLMNAGABCP)
		{
			Transform transform = GJLMNAGABCP.transform.Find("VFX");
			if (!(transform == null))
			{
				transform.rotation = Quaternion.LookRotation(FNBPEMFDKOM.transform.forward);
			}
		}
	}

	public void BAAPGCDOJJP()
	{
		if (--HIGIALGGBGK == 0 && DGHEKPKIGJO != null)
		{
			DGHEKPKIGJO.BAAPGCDOJJP();
		}
	}

	protected virtual void HGNLOOCFFKE(Transform BBLMDLANAKJ)
	{
		APHJFHFCLKM = BBLMDLANAKJ.GetComponent<ModelLgpBehaviour>();
		if (APHJFHFCLKM == null)
		{
			Debug.LogError(string.Format("模型{0}的节点{1}找不到组件{2}", FNBPEMFDKOM, BBLMDLANAKJ.name, "ModelLgpBehaviour"), FNBPEMFDKOM);
			return;
		}
		for (int i = 0; i < APHJFHFCLKM.Lgps.Length; i++)
		{
			Lgp lgp = APHJFHFCLKM.Lgps[i];
			if (!MPMGABAJPGN.ContainsKey(lgp.LgpType))
			{
				if (lgp.LgpObject == null)
				{
					Debug.LogError($"模型{FNBPEMFDKOM}的节点{BBLMDLANAKJ.name}上的逻辑节点为空 type：{lgp.LgpType}", FNBPEMFDKOM);
					continue;
				}
				PNKNHPBGGFG value = new PNKNHPBGGFG(lgp.LgpObject);
				MPMGABAJPGN.Add(lgp.LgpType, value);
			}
		}
		if (CGALHNDBCOK != null)
		{
			PNKNHPBGGFG value2 = new PNKNHPBGGFG(CGALHNDBCOK.gameObject);
			MPMGABAJPGN.Add(PIMILFHPNJI.ModelRoot, value2);
		}
		AFNBJIABPEO = MPJKALMKEDE(PIMILFHPNJI.HeadNode)?.EEICGDNBCHC;
		BIMLIPCAPBJ = ABNIHCPIOEC.GMCFBEEBGEF(string.Empty, BBLMDLANAKJ.gameObject, ABNIHCPIOEC.MKKOIKKCGML.Part_Camera_Target);
		HGHLEDBPONB = MPJKALMKEDE(PIMILFHPNJI.RoleFootRootNode)?.EEICGDNBCHC;
	}

	public void PADJHECFOCO(OOEDOMCFFAM OKOHJMONMDH, string CNBMGONANMF, PMOFCMNLOIB NKODFLCLOKA, out double MKLGCENPBKL)
	{
		MKLGCENPBKL = 0.0;
		if (string.IsNullOrWhiteSpace(CNBMGONANMF))
		{
			return;
		}
		if (NKODFLCLOKA.LMMAHNBNLCA)
		{
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(NKODFLCLOKA.OMPKIALFHKL);
			if (dataById == null)
			{
				return;
			}
			CLHFHGJABNF dataById2 = LKPKEOCIFAI.DBHBPOIKAPB.GetDataById(dataById.HFEHAIICHFN);
			if (dataById2 == null)
			{
				return;
			}
			string text = dataById2.KDOFGHLOOCC + "Dorm";
			string lJOKKHADJFE = text + "/" + CNBMGONANMF.LDCKJACLBFO(text);
			GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.HCNPLIFFIEA(lJOKKHADJFE);
			if (gameObject == null)
			{
				return;
			}
			if (gameObject != null && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM != null && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI != null)
			{
				gameObject.transform.SetParent(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI.OBMLHAKFKBF);
			}
			if ((bool)DGHDEHALJAN)
			{
				DGHDEHALJAN.Stop();
				DGHDEHALJAN = null;
			}
			DGHDEHALJAN = gameObject.GetComponent<PlayableDirector>();
			if (!(DGHDEHALJAN == null))
			{
				string eEOJANDGDGI = ((OKOHJMONMDH != null) ? OKOHJMONMDH.NCLOICABMBP : text);
				FEBFGMODJPK.MJICDGNNLIP(DGHDEHALJAN, FDDBKBEGBNL.gameObject, eEOJANDGDGI, MOOEAIDOGJM: false, HGJBNJAKENI: true, DMMEEGPIEGH: true);
				NCBKFEMNGBI(DGHDEHALJAN, NKODFLCLOKA, (PlayableDirector BPNAMLNEDMJ) =>
				{
					DGHDEHALJAN = null;
				}, out MKLGCENPBKL);
			}
		}
		else
		{
			if (OKOHJMONMDH == null)
			{
				return;
			}
			string text2 = CNBMGONANMF.LDCKJACLBFO(OKOHJMONMDH.KLDKNABOGDF);
			string text3 = OKOHJMONMDH.KLDKNABOGDF + "/" + text2;
			string lJOKKHADJFE2 = "Assets/ConfigPrefab/Nonbattle_Timeline/Barrack_Timeline/" + text3 + ".prefab";
			if (Singleton<AHLDGDCHIPA>.Instance.GOLMNENDKEE(lJOKKHADJFE2))
			{
				GameObject gameObject2 = Singleton<JIHMNDGPNMF>.Instance.JLBDBEKGABD(text3, FNBPEMFDKOM.transform.parent);
				PlayableDirector component = gameObject2.GetComponent<PlayableDirector>();
				if (!(component == null))
				{
					if (gameObject2 != null && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM != null && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI != null)
					{
						gameObject2.transform.SetParent(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI.OBMLHAKFKBF);
					}
					NCBKFEMNGBI(component, NKODFLCLOKA, (PlayableDirector obj) =>
					{
						FEBFGMODJPK.CBBIOKLAKDP(obj);
					}, out MKLGCENPBKL);
					FEBFGMODJPK.NAPEBHPKMDG(component, FNBPEMFDKOM, OKOHJMONMDH.CIOLJELCCPD, MOOEAIDOGJM: false);
				}
			}
			else
			{
				text2 = CNBMGONANMF.LDCKJACLBFO(OKOHJMONMDH.HACANAMJBIG);
				PBJGKHMMOLM(OKOHJMONMDH, OKOHJMONMDH.HACANAMJBIG, text2, NKODFLCLOKA, out MKLGCENPBKL);
			}
		}
	}

	public bool JMPMDLNJKKJ()
	{
		return FNBPEMFDKOM.activeSelf;
	}

	public PNKNHPBGGFG MPJKALMKEDE(PIMILFHPNJI PAPJDGEPNMB)
	{
		if (MPMGABAJPGN == null)
		{
			if (FNBPEMFDKOM != null)
			{
				Debug.LogError($"model:{FNBPEMFDKOM}的LogicPoints为空");
			}
			return null;
		}
		if (MPMGABAJPGN.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return value;
		}
		return null;
	}

	private void NCBKFEMNGBI(PlayableDirector GJLMNAGABCP, PMOFCMNLOIB NKODFLCLOKA, Action<PlayableDirector> IEHMJBNHHCG, out double MKLGCENPBKL)
	{
		JGJEANEKOMI CS_0024_003C_003E8__locals2 = new JGJEANEKOMI();
		CS_0024_003C_003E8__locals2.onStepped = IEHMJBNHHCG;
		MKLGCENPBKL = 0.0;
		if (FNBPEMFDKOM == null || GJLMNAGABCP == null)
		{
			return;
		}
		MKLGCENPBKL = GJLMNAGABCP.duration;
		GOCKMBBIBDK(GJLMNAGABCP, AIHNDAKLADB: true);
		CPCCNKDILEP(GJLMNAGABCP, NKODFLCLOKA.CLPGONPNHKP);
		GJLMNAGABCP.transform.position = FNBPEMFDKOM.transform.position;
		GJLMNAGABCP.transform.rotation = Quaternion.LookRotation(-FNBPEMFDKOM.transform.forward);
		KDKPBPDLFNC(GJLMNAGABCP, AIHNDAKLADB: true);
		LKCCCDICILE(GJLMNAGABCP, FNBPEMFDKOM);
		GJLMNAGABCP.Evaluate();
		GJLMNAGABCP.Play();
		GJLMNAGABCP.stopped += (PlayableDirector obj) =>
		{
			if ((bool)obj)
			{
				CS_0024_003C_003E8__locals2.onStepped?.Invoke(obj);
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(obj.gameObject);
			}
		};
	}

	[CompilerGenerated]
	private void NCGIGLOPCFJ(PlayableDirector BPNAMLNEDMJ)
	{
		DGHDEHALJAN = null;
	}

	public void NODIIOAHHJP(string AIAFJJENNMK, PMOFCMNLOIB NKODFLCLOKA, out double MKLGCENPBKL)
	{
		MKLGCENPBKL = 0.0;
		AnimationClip animationClip = Singleton<JIHMNDGPNMF>.Instance.OJHCFODMOAB(AIAFJJENNMK);
		if (animationClip == null)
		{
			Debug.LogError("找不到动画路径 " + AIAFJJENNMK);
			return;
		}
		MKLGCENPBKL = animationClip.length / Mathf.Max(NKODFLCLOKA.JENMMJFKBCO, 0.1f);
		IIJGOGBCIOG.Add(animationClip);
		PPLFOJFOEFD.PBJGKHMMOLM(animationClip);
	}

	public override void ACCGEHLMDBC()
	{
		base.ACCGEHLMDBC();
		LFPPIPOANDF?.LMJEEKKJPBE();
		HDFNBDGOOKE();
		HCOAEHDBKID();
	}

	public void PFCMPBFODBB(float LDFDKFBCNIF, float MKLGCENPBKL, uint NIBPJNFAFLJ, uint FEEJEHECLHL, bool IEKENHGJGHD)
	{
		bool flag = NIBPJNFAFLJ == 3;
		MCJFBKBCHEO?.FPFPMMGJCFD(flag);
		if (HIGCFDGCHEG != null)
		{
			HIGCFDGCHEG.enabled = !flag;
		}
		Singleton<INILNBIPACN>.Instance.GHFKEKEHHMO(GPNEDNDNELJ, !flag);
		Singleton<OGNDAJIEOHA>.Instance.NCIIIHOMKHO.BGDKKBNMCFD(GPNEDNDNELJ, !flag);
		if (NIBPJNFAFLJ != 3)
		{
			DGHEKPKIGJO?.FIDAKHOOELG(LDFDKFBCNIF, MKLGCENPBKL, NIBPJNFAFLJ, FEEJEHECLHL, IEKENHGJGHD);
		}
		MCJFBKBCHEO?.OLAKMJHCFOA(NIBPJNFAFLJ == 0);
	}

	public virtual void IBHLNCGFODE(int MOOIAKONNFG)
	{
		OCPKOJOMJJE.IBHLNCGFODE(FNBPEMFDKOM, MOOIAKONNFG);
		Transform transform = NLEJCFPPLII();
		if (transform != null)
		{
			PJHLADMGOIM = transform.GetComponentInChildren<RagdollMonitor>();
			if (PJHLADMGOIM != null)
			{
				PJHLADMGOIM.PEBIPKBIGMG(KBEBLHEANKM.HICMEDNOCNN);
			}
		}
	}

	private void GCALKIDENMC(PlayableDirector GJLMNAGABCP, OOEDOMCFFAM OKOHJMONMDH, string CDHCPCNFDNO)
	{
		string text = ((OKOHJMONMDH == null) ? (CDHCPCNFDNO + "Dorm") : OKOHJMONMDH.NCLOICABMBP);
		string mCIGEDGMPKK = string.Format("c_{0}_Cloth_{1}", text, "Idle");
		AnimationClip animationClip = Singleton<JIHMNDGPNMF>.Instance.EDBJGLPKIDD(text, mCIGEDGMPKK);
		if (!animationClip)
		{
			return;
		}
		TimelineAsset timelineAsset = GJLMNAGABCP.playableAsset as TimelineAsset;
		if (!timelineAsset)
		{
			return;
		}
		foreach (PlayableBinding output in timelineAsset.outputs)
		{
			AnimationTrack animationTrack = output.sourceObject as AnimationTrack;
			if (!animationTrack)
			{
				continue;
			}
			foreach (TimelineClip clip in animationTrack.GetClips())
			{
				if (clip.asset is AnimationPlayableAsset animationPlayableAsset)
				{
					animationPlayableAsset.clip = animationClip;
				}
			}
		}
	}

	public void BCCBHNNPKFG(bool OACCKOMKNNB)
	{
		LFDFCHJDIEC = OACCKOMKNNB;
	}

	private void IMIHJHLPNIN()
	{
		GENHMNKEKID = CLMHKIKNFKA && FPDIBIPINNL();
	}

	private void HCOAEHDBKID()
	{
		ILCJGPLKOLL();
		CGALHNDBCOK.SetParent(null, worldPositionStays: false);
	}

	private void DHLPCBAEANH()
	{
		if (LFPPIPOANDF != null && LFPPIPOANDF.PPLFOJFOEFD != null)
		{
			LFPPIPOANDF.JENMMJFKBCO = 1f;
			LFPPIPOANDF.JEKKLONAJKK = true;
			LFPPIPOANDF.GBJJDCJBILI = false;
		}
		LFPPIPOANDF = null;
	}

	private void KNIPECKACDN()
	{
		GHLCKLDJPIA = MPJKALMKEDE(PIMILFHPNJI.NameplateNode);
		if (GHLCKLDJPIA == null)
		{
			Debug.LogError($"Model:{FNBPEMFDKOM} 找不到对应的 NameplateNode", FNBPEMFDKOM);
		}
		PNKNHPBGGFG pNKNHPBGGFG = MPJKALMKEDE(PIMILFHPNJI.RightWeaponNode);
		if (pNKNHPBGGFG != null)
		{
			HIGCFDGCHEG = pNKNHPBGGFG.EEICGDNBCHC.GetComponentInChildren<MeshRenderer>();
			if (HIGCFDGCHEG != null)
			{
				HIGCFDGCHEG.enabled = true;
			}
		}
	}

	private bool FPDIBIPINNL()
	{
		if (GHLCKLDJPIA != null)
		{
			Vector3 vector = NKKIJGDCLGA.NKAPEHMHMDB.WorldToViewportPoint(GHLCKLDJPIA.OPADFCOKLIM);
			if (vector.x >= 0f && vector.x <= 1f && vector.y >= 0f && vector.y <= 1f && vector.z > 0f)
			{
				return true;
			}
		}
		return false;
	}

	public void HDFNBDGOOKE()
	{
		if (DGHEKPKIGJO != null)
		{
			DGHEKPKIGJO.NIJCKENBIHJ();
		}
		CKNJAEIGGBO = false;
	}

	public void FOILKELLMPC(int JJDBINEHHEK, bool NFLBBPIPLCH = false)
	{
		MNOKHCPFDDD?.FOILKELLMPC(JJDBINEHHEK, NFLBBPIPLCH);
	}

	public void HGFIJFACHKA(bool NMBFAHLNFFF)
	{
		JAODIHNOHNI = NMBFAHLNFFF;
	}

	private void GOCKMBBIBDK(PlayableDirector GJLMNAGABCP, bool AIHNDAKLADB)
	{
		if (!GJLMNAGABCP)
		{
			return;
		}
		foreach (PlayableBinding output in GJLMNAGABCP.playableAsset.outputs)
		{
			if (output.streamName.Contains("CM vcam3") || output.streamName.Contains("Camera") || output.streamName.Contains("Camera1"))
			{
				TrackAsset trackAsset = output.sourceObject as TrackAsset;
				if (trackAsset != null)
				{
					trackAsset.muted = AIHNDAKLADB;
				}
			}
		}
		Camera[] componentsInChildren = GJLMNAGABCP.gameObject.GetComponentsInChildren<Camera>();
		if (componentsInChildren != null && componentsInChildren.Length != 0)
		{
			Camera[] array = componentsInChildren;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].gameObject.SetActive(!AIHNDAKLADB);
			}
		}
	}
}
