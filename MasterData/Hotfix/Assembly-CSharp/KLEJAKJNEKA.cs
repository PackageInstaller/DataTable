using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF.DarKov;
using GF.DarKov.ECS;
using GF2.FixedMath;
using LogEngine;
using UnityEngine;

public class KLEJAKJNEKA : AGGEPOIHAFN
{
	[CompilerGenerated]
	private readonly NGMLMJAJHOB EJAPLIMBBDH__BackingField;

	[CompilerGenerated]
	private readonly BLEKOOPAKGK HIMPIFDIPLN__BackingField;

	[CompilerGenerated]
	private NOIBENINIII GNHCMGBLKCJ__BackingField;

	private const float IMGHBENFILC = 20f;

	private const float JKHGIIHBDMG = 1000f;

	private const float GMGGGMPOOAI = 2000f;

	protected GameObject NMNGGKPJHLD;

	private Vector3 PIFNOCONPBJ = Vector3.one;

	private float MPGKAOFAEMI = 1f;

	private bool HNHKOOLDBGA;

	private Queue<JHBBJCFBLBE> DILHLAJGMPK = new Queue<JHBBJCFBLBE>(10);

	private DarKovEntityMono PPHCLIAOENL;

	private LODCustomGroup EGMNGJHACHK;

	private bool LMHHBLLPAFA;

	private CharacterPostPoseDispatcher OOJHFOEIEAM;

	private static readonly List<Renderer> DPJFCHMAHFO = new List<Renderer>(32);

	private DarKovEntityMono LAJNLONPPKF;

	private const string OHHFOBBHIAK = "NavBody";

	public IHLEDOIGKOP IABOKNHGMBC;

	public MIECEMOCLCI GOLBCMEINMP;

	public KOGLJBPFAHL NNGDJJABHDA;

	public PKEJKOFDCKN PJIODNIEEJE;

	public LNDGHOPKAGA BPOJHEEGLDH;

	public MDIFMECMFIB EGJELEAFKJK;

	public AHPEGDPMPOL KDKDGPDFAFK;

	public MABJLJNPCID KIAONMANDFJ;

	public NCHICOFPNLD BCHDIMOFAML;

	public JDMPEKPMNHN IFCDPELMMHM;

	public HJALJOBEKEB FDPIFBEFCFO;

	public MKDMKPALHHE KBDEGDOJFMC;

	public CMOHPJLNALB NCBKGBNBNGB;

	public BIDGEDHFFJD BGKHMNBJOPK;

	public NKENAEMBPHG FOLIEJIAIGB;

	public BMNMHDHPOFM OGPHKCFNMJD;

	public EDLCIOJNLFA EEPKBEMOADE;

	public MKMEFPNEBKJ HDMGLLMKIIL;

	public LCPHGNJAMJD EFOMFGNLMMJ;

	public GAJJNHHGHDE BPFABMGOEDJ;

	public PDDEIOLIPNL LLAIPCJBKDP;

	public NBADJKHKOBL GNJAEJBHCEL;

	public EJGCMHOIHOJ NBMFAAGPFLD;

	public JKBFHAPANPH GBOFGMNDING;

	public NGMLMJAJHOB MNBPAODDDJG
	{
		[CompilerGenerated]
		get
		{
			return EJAPLIMBBDH__BackingField;
		}
	}

	public BLEKOOPAKGK LGEIODCKPEC
	{
		[CompilerGenerated]
		get
		{
			return HIMPIFDIPLN__BackingField;
		}
	}

	public NOIBENINIII MAOHHLJACDI
	{
		[CompilerGenerated]
		get
		{
			return GNHCMGBLKCJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GNHCMGBLKCJ__BackingField = value;
		}
	}

	protected override bool LHLHGHCAKGB
	{
		get
		{
			switch (MAOHHLJACDI?.EOOGFICNNAN)
			{
			case GAOIAFMJJNA.EnemyEntity:
			case GAOIAFMJJNA.NpcEntity:
			case GAOIAFMJJNA.BulletEntity:
				return true;
			default:
				return false;
			}
		}
	}

	public override float KFFJPGBCAGE
	{
		get
		{
			if (MAOHHLJACDI == null)
			{
				return 2000f;
			}
			if (MAOHHLJACDI.EOOGFICNNAN == GAOIAFMJJNA.BulletEntity)
			{
				return 1000f;
			}
			NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
			float num = ((nOIBENINIII == null) ? 0f : Vector3.Distance(nOIBENINIII.FGFGFDDKLPC, MAOHHLJACDI.FGFGFDDKLPC));
			if (!(num <= 20f))
			{
				return 2000f + num;
			}
			return num;
		}
	}

	public Vector3 IMLIPDGHFHP => PIFNOCONPBJ;

	public Transform FMFKPIGFEJD
	{
		get
		{
			try
			{
				if (null == NMNGGKPJHLD)
				{
					NMNGGKPJHLD = ECFIMKGGDPN();
				}
				return NMNGGKPJHLD.transform;
			}
			catch (Exception ex)
			{
				NMNGGKPJHLD = ECFIMKGGDPN();
				ICGIBJMKKJL.HCACLDKOOCC("SafeTransform 安全获取节点失败,产生一个新的节点,该节点容易导致显示异常 name = {0} error = {}", NMNGGKPJHLD.name, ex.ToString());
				return NMNGGKPJHLD.transform;
			}
		}
	}

	public DarKovEntityMono EIGGEDKDLMN
	{
		get
		{
			if (LAJNLONPPKF != null)
			{
				return LAJNLONPPKF;
			}
			Transform transform = FMFKPIGFEJD;
			if (transform == null)
			{
				return null;
			}
			Transform transform2 = transform.Find("NavBody");
			if (transform2 == null)
			{
				transform2 = new GameObject("NavBody").transform;
				transform2.SetParent(transform, worldPositionStays: false);
			}
			transform2.localPosition = Vector3.zero;
			transform2.localRotation = Quaternion.identity;
			LAJNLONPPKF = transform2.gameObject.GGIKAPJFCNL<DarKovEntityMono>();
			return LAJNLONPPKF;
		}
	}

	public GameObject PECNJHLPLBO
	{
		get
		{
			if (null == NMNGGKPJHLD)
			{
				NMNGGKPJHLD = ECFIMKGGDPN();
			}
			return NMNGGKPJHLD;
		}
	}

	public BAGDELDIAIK KEKHHLLMHOM => DABMFHCKJLB<BAGDELDIAIK>(EFJLNFIEACH.DarKovAniCtrl);

	public GBNGPAHJFBK LBHIPPJPBMD => DABMFHCKJLB<GBNGPAHJFBK>(EFJLNFIEACH.DarKovEntityLgpComp);

	public EDHKKBONHBB GDILGDJLAPC => DABMFHCKJLB<EDHKKBONHBB>(EFJLNFIEACH.DarKovRagDollComp);

	public EEPFACLAADJ KCIBLBOIOAI => DABMFHCKJLB<EEPFACLAADJ>(EFJLNFIEACH.DkNavMeshMonoComp);

	private void CEFLAAABDFH(Animator LDOKOOMOGGG)
	{
		try
		{
			FMFKPIGFEJD.position += LDOKOOMOGGG.deltaPosition;
			FMFKPIGFEJD.rotation *= LDOKOOMOGGG.deltaRotation;
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
		}
	}

	public T BBCNAEMHLJA<T>(PPBJMMAKNFO DKAEPOJLGIC) where T : BOKNLBMHDEO, new()
	{
		T val = LGEIODCKPEC.KDKIIMDDIBM<T>(DKAEPOJLGIC);
		val.NNJDAHJEGLB(this);
		DJKBHEPMEBF(val);
		return val;
	}

	protected override void MHEEICBDOEE()
	{
		KEKHHLLMHOM?.INNFGFHDKOB(null);
		JHCMFMAHJEE();
		PPHCLIAOENL?.Reset();
		MPGKAOFAEMI = 0f;
		if ((bool)ENIBDIEHGGO)
		{
			ENIBDIEHGGO.transform.localScale = Vector3.one;
			ReplaceableModel component = ENIBDIEHGGO.GetComponent<ReplaceableModel>();
			component?.GCOIBHGFMOC();
			component?.MPAKJOFPDHC();
		}
		FDPIFBEFCFO?.HPMDBKKFOHO(this);
		LGEIODCKPEC?.DJGIEFHKCNL((JCMIIHNGEBA stateChange, KLEJAKJNEKA vh) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xB2*/;
		}, this);
		MAOHHLJACDI.LGEIODCKPEC?.DJGIEFHKCNL((JCMIIHNGEBA stateChange, KLEJAKJNEKA vh) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xB2*/;
		}, this);
		PPHCLIAOENL?.ADHBEFBCJOE();
		CNBFAFLHCAL();
		PPHCLIAOENL = null;
	}

	public void JDGFAEJOHFE(PPBJMMAKNFO DKAEPOJLGIC)
	{
		BOKNLBMHDEO eIKBPCDDPBM = LGEIODCKPEC.HFDJAMHIMAA(DKAEPOJLGIC);
		LGEIODCKPEC.BBLFBNKGGFJ(DKAEPOJLGIC);
		AEJJNIADODJ(eIKBPCDDPBM);
	}

	public void HOABFKJIHLC(JHBBJCFBLBE IPGDKGJKDNO, bool JBKBEFKAHBC = false)
	{
		MAOHHLJACDI.IKGMFACKCPA(IPGDKGJKDNO);
	}

	protected override void CPEILANIBLM(GameObject LLJMDMEOLKJ)
	{
		LMHHBLLPAFA = true;
		try
		{
			MAOHHLJACDI.NKGLAKNLJJM?.LKIBIDEMGAF();
			MAOHHLJACDI.IBIFHHAAPMB(KOIOGLNOFPH: true);
			MAOHHLJACDI.LGEIODCKPEC?.DJGIEFHKCNL((JCMIIHNGEBA stateChange, KLEJAKJNEKA vh) =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xB0*/;
			}, this);
			MAOHHLJACDI.LGEIODCKPEC?.DJGIEFHKCNL((JCMIIHNGEBA stateChange, KLEJAKJNEKA vh) =>
			{
				stateChange.OKGJPLHBPJC(vh);
			}, this);
			LGEIODCKPEC.DJGIEFHKCNL((JCMIIHNGEBA stateChange, KLEJAKJNEKA vh) =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xB0*/;
			}, this);
			KEKHHLLMHOM?.INNFGFHDKOB(MAOHHLJACDI);
			HMEMJBACNBC();
			CMMBCJDOKNM();
		}
		finally
		{
			ILCJBPFHIGG();
			ELKFEDPELII();
			GNJAEJBHCEL?.ELKFEDPELII();
		}
	}

	protected sealed override void BHIBONAEDFM(GameObject LLJMDMEOLKJ)
	{
		PPHCLIAOENL = LLJMDMEOLKJ.GGIKAPJFCNL<DarKovEntityMono>();
		PPHCLIAOENL.EPLBBKJENOF();
		FMFKPIGFEJD.name = MAOHHLJACDI.KDNGOJBGBPC?.OIHEGFCFBPG;
		PPHCLIAOENL.ACHFFPBFLIM(HOABFKJIHLC);
		PPHCLIAOENL.MFBDLKLKIKA(CEFLAAABDFH);
		LMCMDHILJAH();
		KPMHBENFBAN(MAOHHLJACDI.KDNGOJBGBPC.IMLIPDGHFHP);
		PCBBFPHFMNJ(HAMJCPFIONN: false);
		BCHDIMOFAML?.LAJIBDAFMOA(NGFAJNGIJAP: true);
	}

	public Vector3 DACBCIOGCBL()
	{
		if (!MPLBMOBPADA(out var _))
		{
			return BCHDIMOFAML.DAPGPDGCICH();
		}
		if (!ILMDGPGDHBI(PIMILFHPNJI.NameplateNode, out var DBJOIDADKOE))
		{
			return BCHDIMOFAML.DAPGPDGCICH();
		}
		return DBJOIDADKOE.position;
	}

	private void DOAPPMCBPFA()
	{
		LGEIODCKPEC?.DJGIEFHKCNL((ADJMHPEFECF c) =>
		{
			c.GMKECDAAICC();
		});
	}

	public KLEJAKJNEKA(NOIBENINIII LPBELFMCEEJ)
	{
		MAOHHLJACDI = LPBELFMCEEJ;
		EJAPLIMBBDH__BackingField = LPBELFMCEEJ.MNBPAODDDJG;
		HIMPIFDIPLN__BackingField = new BLEKOOPAKGK(this);
	}

	private void JHCMFMAHJEE()
	{
		if (OOJHFOEIEAM != null)
		{
			OOJHFOEIEAM.AfterFinalPose = null;
		}
		OOJHFOEIEAM = null;
	}

	public void DBFNAPFGDDE(HBEDBKCMDME BLBAOLKJKLI, bool EBBOKNPMCDD = false)
	{
		if (HKIAHPPIIPP)
		{
			KEKHHLLMHOM?.DBFNAPFGDDE(in BLBAOLKJKLI);
		}
	}

	private void CMMBCJDOKNM()
	{
		JHCMFMAHJEE();
		Transform transform = FMFKPIGFEJD;
		if (!(transform == null))
		{
			OOJHFOEIEAM = transform.GetComponent<CharacterPostPoseDispatcher>();
			if (OOJHFOEIEAM == null)
			{
				OOJHFOEIEAM = transform.gameObject.AddComponent<CharacterPostPoseDispatcher>();
			}
			OOJHFOEIEAM.AfterFinalPose = DOAPPMCBPFA;
		}
	}

	private void LMCMDHILJAH()
	{
		Transform transform = ENIBDIEHGGO.transform;
		Transform transform2 = FMFKPIGFEJD.transform;
		transform.SetParent(transform2);
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.identity;
		transform.localScale = Vector3.zero;
		switch (MAOHHLJACDI.EOOGFICNNAN)
		{
		case GAOIAFMJJNA.UnitCharacter:
			if (MAOHHLJACDI.BINOPALHLCI)
			{
				transform2.SetAsFirstSibling();
				PDCFIGGCOMI.IMEHFOJFKKB.ANOPBEOKMPD(transform2);
			}
			transform2.parent = DarKovGameRoot.Ins.PlayerRoot.transform;
			break;
		case GAOIAFMJJNA.EnemyEntity:
			transform2.parent = DarKovGameRoot.Ins.MonsterRoot.transform;
			break;
		case GAOIAFMJJNA.BulletEntity:
			transform2.parent = DarKovGameRoot.Ins.BulletRoot.transform;
			break;
		case GAOIAFMJJNA.InterationEntity:
			transform2.parent = DarKovGameRoot.Ins.DecoRoot.transform;
			break;
		default:
			transform2.parent = DarKovGameRoot.Ins.UnitRoot.transform;
			break;
		}
		transform2.SetSiblingIndex(1);
	}

	public T DABMFHCKJLB<T>(PPBJMMAKNFO DKAEPOJLGIC) where T : BOKNLBMHDEO
	{
		BLEKOOPAKGK bLEKOOPAKGK = LGEIODCKPEC;
		if (bLEKOOPAKGK == null)
		{
			return null;
		}
		return bLEKOOPAKGK.HFDJAMHIMAA<T>(DKAEPOJLGIC);
	}

	public bool KABMFOHBPCK<T>(out T[] COAFHLEADCK) where T : Component
	{
		if (!HKIAHPPIIPP)
		{
			COAFHLEADCK = null;
			return false;
		}
		COAFHLEADCK = PPHCLIAOENL.gameObject.GetComponentsInChildren<T>();
		return true;
	}

	public bool ILMDGPGDHBI(PIMILFHPNJI KGMKPMJLHDC, out Transform DBJOIDADKOE)
	{
		if (!PPHCLIAOENL)
		{
			DBJOIDADKOE = null;
			return false;
		}
		GBNGPAHJFBK gBNGPAHJFBK = LBHIPPJPBMD;
		if (gBNGPAHJFBK == null)
		{
			DBJOIDADKOE = PPHCLIAOENL.transform;
			return true;
		}
		return gBNGPAHJFBK.NKILJLHMNNJ(KGMKPMJLHDC, out DBJOIDADKOE);
	}

	private void DFFANPOFEMI(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
	}

	public override void GCOIBHGFMOC()
	{
		LGEIODCKPEC.ABDJHMBFMBN(DOPNDNCHIAB: false);
		PMOPOAMOAHO.KKEFBKJAOGA<KOHAGOENEEJ>().BBLFBNKGGFJ(LGEIODCKPEC);
		LGEIODCKPEC.GCOIBHGFMOC();
		BKGNHDEHBPE();
	}

	public sealed override bool FPNPPHIPMGF(bool HAMJCPFIONN)
	{
		return base.FPNPPHIPMGF(HAMJCPFIONN);
	}

	private void CNBFAFLHCAL()
	{
		if (!(ENIBDIEHGGO == null) && DFBFPIPEODI.IIIIEDEGGIB)
		{
			DPJFCHMAHFO.Clear();
			ENIBDIEHGGO.GetComponentsInChildren(includeInactive: true, DPJFCHMAHFO);
			if (DPJFCHMAHFO.Count > 0)
			{
				DFBFPIPEODI.IMEHFOJFKKB.GJNMIMOMKLH(DPJFCHMAHFO);
				DPJFCHMAHFO.Clear();
			}
		}
	}

	public T OMKOFFPGBEH<T>() where T : MonoBehaviour, new()
	{
		if (!HKIAHPPIIPP)
		{
			return null;
		}
		if (PPHCLIAOENL.TryGetComponent<T>(out var component))
		{
			return component;
		}
		return PPHCLIAOENL.gameObject.AddComponent<T>();
	}

	public void HGFIAPNJGNE(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
		if (!string.IsNullOrEmpty(BEDLNMOFOIA) && (!HKIAHPPIIPP || LMHHBLLPAFA))
		{
			DILHLAJGMPK.Enqueue(IPGDKGJKDNO);
		}
		else
		{
			AOBDBLGHADB(ref IPGDKGJKDNO);
		}
	}

	private void AEJJNIADODJ(BOKNLBMHDEO EIKBPCDDPBM)
	{
		if (EIKBPCDDPBM is IHLEDOIGKOP)
		{
			IABOKNHGMBC = null;
		}
		else if (EIKBPCDDPBM is MIECEMOCLCI)
		{
			GOLBCMEINMP = null;
		}
		else if (EIKBPCDDPBM is KOGLJBPFAHL)
		{
			NNGDJJABHDA = null;
		}
		else if (EIKBPCDDPBM is PKEJKOFDCKN)
		{
			PJIODNIEEJE = null;
		}
		else if (EIKBPCDDPBM is LNDGHOPKAGA)
		{
			BPOJHEEGLDH = null;
		}
		else if (EIKBPCDDPBM is MDIFMECMFIB)
		{
			EGJELEAFKJK = null;
		}
		else if (EIKBPCDDPBM is AHPEGDPMPOL)
		{
			KDKDGPDFAFK = null;
		}
		else if (EIKBPCDDPBM is MABJLJNPCID)
		{
			KIAONMANDFJ = null;
		}
		else if (EIKBPCDDPBM is NCHICOFPNLD)
		{
			BCHDIMOFAML = null;
		}
		else if (EIKBPCDDPBM is JDMPEKPMNHN)
		{
			IFCDPELMMHM = null;
		}
		else if (EIKBPCDDPBM is HJALJOBEKEB)
		{
			FDPIFBEFCFO = null;
		}
		else if (EIKBPCDDPBM is MKDMKPALHHE)
		{
			KBDEGDOJFMC = null;
		}
		else if (EIKBPCDDPBM is CMOHPJLNALB)
		{
			NCBKGBNBNGB = null;
		}
		else if (EIKBPCDDPBM is BIDGEDHFFJD)
		{
			BGKHMNBJOPK = null;
		}
		else if (EIKBPCDDPBM is NKENAEMBPHG)
		{
			FOLIEJIAIGB = null;
		}
		else if (EIKBPCDDPBM is BMNMHDHPOFM)
		{
			OGPHKCFNMJD = null;
		}
		else if (EIKBPCDDPBM is EDLCIOJNLFA)
		{
			EEPKBEMOADE = null;
		}
		else if (EIKBPCDDPBM is MKMEFPNEBKJ)
		{
			HDMGLLMKIIL = null;
		}
		else if (EIKBPCDDPBM is LCPHGNJAMJD)
		{
			EFOMFGNLMMJ = null;
		}
		else if (EIKBPCDDPBM is GAJJNHHGHDE)
		{
			BPFABMGOEDJ = null;
		}
		else if (EIKBPCDDPBM is PDDEIOLIPNL)
		{
			LLAIPCJBKDP = null;
		}
		else if (EIKBPCDDPBM is NBADJKHKOBL)
		{
			GNJAEJBHCEL = null;
		}
		else if (EIKBPCDDPBM is EJGCMHOIHOJ)
		{
			NBMFAAGPFLD = null;
		}
		else if (EIKBPCDDPBM is JKBFHAPANPH)
		{
			GBOFGMNDING = null;
		}
	}

	public fixV3 BLJNCBJEJJE()
	{
		return fixV3.EPKDOJLJKKD(FMFKPIGFEJD.position.NMDAOPHMADH(), fix64.MEKONCAOKFG(100));
	}

	public void HMEMJBACNBC(int JJDBINEHHEK = 1)
	{
		if (null == ENIBDIEHGGO)
		{
			return;
		}
		EGMNGJHACHK = ENIBDIEHGGO.GetComponent<LODCustomGroup>();
		if ((bool)EGMNGJHACHK)
		{
			FDPIFBEFCFO?.BPCMGOPACGG(this);
			EGMNGJHACHK.FMIGCLBEFLP(JJDBINEHHEK, BOGLNCMNGGG: false, EEDDFJCHJJD: false, () =>
			{
				OGAJPHOPEJG();
			});
			EGMNGJHACHK.FOILKELLMPC(JJDBINEHHEK);
		}
	}

	public override void BGEOHDGJPOC()
	{
		base.BGEOHDGJPOC();
		BKGNHDEHBPE();
		LGEIODCKPEC?.GCOIBHGFMOC();
	}

	public void BBCNAEMHLJA<T>() where T : BOKNLBMHDEO, new()
	{
		T val = LGEIODCKPEC.KDKIIMDDIBM<T>();
		val.NNJDAHJEGLB(this);
		DJKBHEPMEBF(val);
	}

	protected GameObject ECFIMKGGDPN()
	{
		NMNGGKPJHLD = DMAIBPDOCDD.LPHJOKMMPPM.ECFIMKGGDPN();
		NMNGGKPJHLD.transform.name = $"VirtualPoint_s{MAOHHLJACDI.EJNJEKKMDMC}_c{MAOHHLJACDI.EJNJEKKMDMC}";
		if (BCHDIMOFAML == null)
		{
			NMNGGKPJHLD.transform.position = MAOHHLJACDI.COAJIAIFHLN.NNIKPDKALCI;
			NMNGGKPJHLD.transform.rotation = MAOHHLJACDI.COAJIAIFHLN.GKNDENADGJN;
		}
		else
		{
			BCHDIMOFAML.LAJIBDAFMOA(NGFAJNGIJAP: true);
		}
		return NMNGGKPJHLD;
	}

	public T DABMFHCKJLB<T>() where T : BOKNLBMHDEO
	{
		if (DEDMMCPOGHD.EJFKOLNJNDA(typeof(T), out PPBJMMAKNFO DADOPOJBBPO))
		{
			BLEKOOPAKGK bLEKOOPAKGK = LGEIODCKPEC;
			if (bLEKOOPAKGK == null)
			{
				return null;
			}
			return bLEKOOPAKGK.HFDJAMHIMAA<T>(DADOPOJBBPO);
		}
		return null;
	}

	protected void BKGNHDEHBPE()
	{
		LAJNLONPPKF = null;
		if ((bool)NMNGGKPJHLD)
		{
			DMAIBPDOCDD.LPHJOKMMPPM.HNIBJBAELML(NMNGGKPJHLD);
			NMNGGKPJHLD = null;
		}
	}

	[CompilerGenerated]
	private void LECLDODBCKJ()
	{
		OGAJPHOPEJG();
	}

	public void ELKFEDPELII()
	{
		PCBBFPHFMNJ(HNHKOOLDBGA);
	}

	public Vector3 EKJFIIHOJHE()
	{
		return FMFKPIGFEJD.position;
	}

	public override bool PCBBFPHFMNJ(bool HAMJCPFIONN)
	{
		HNHKOOLDBGA = HAMJCPFIONN;
		HAMJCPFIONN &= !JOKEEIFCBEA.LEGGPMNJFIM(MAOHHLJACDI);
		MPGKAOFAEMI = (HAMJCPFIONN ? 1f : 0f);
		if (!HKIAHPPIIPP || null == ENIBDIEHGGO)
		{
			return false;
		}
		if (HAMJCPFIONN)
		{
			FPNPPHIPMGF(HAMJCPFIONN: true);
		}
		ENIBDIEHGGO.transform.localPosition = Vector3.zero;
		ENIBDIEHGGO.transform.localScale = PIFNOCONPBJ * MPGKAOFAEMI;
		return true;
	}

	private void DJKBHEPMEBF(BOKNLBMHDEO EIKBPCDDPBM)
	{
		if (EIKBPCDDPBM is IHLEDOIGKOP iABOKNHGMBC)
		{
			IABOKNHGMBC = iABOKNHGMBC;
		}
		else if (EIKBPCDDPBM is MIECEMOCLCI gOLBCMEINMP)
		{
			GOLBCMEINMP = gOLBCMEINMP;
		}
		else if (EIKBPCDDPBM is KOGLJBPFAHL nNGDJJABHDA)
		{
			NNGDJJABHDA = nNGDJJABHDA;
		}
		else if (EIKBPCDDPBM is PKEJKOFDCKN pJIODNIEEJE)
		{
			PJIODNIEEJE = pJIODNIEEJE;
		}
		else if (EIKBPCDDPBM is LNDGHOPKAGA bPOJHEEGLDH)
		{
			BPOJHEEGLDH = bPOJHEEGLDH;
		}
		else if (EIKBPCDDPBM is MDIFMECMFIB eGJELEAFKJK)
		{
			EGJELEAFKJK = eGJELEAFKJK;
		}
		else if (EIKBPCDDPBM is AHPEGDPMPOL kDKDGPDFAFK)
		{
			KDKDGPDFAFK = kDKDGPDFAFK;
		}
		else if (EIKBPCDDPBM is MABJLJNPCID kIAONMANDFJ)
		{
			KIAONMANDFJ = kIAONMANDFJ;
		}
		else if (EIKBPCDDPBM is NCHICOFPNLD bCHDIMOFAML)
		{
			BCHDIMOFAML = bCHDIMOFAML;
		}
		else if (EIKBPCDDPBM is JDMPEKPMNHN iFCDPELMMHM)
		{
			IFCDPELMMHM = iFCDPELMMHM;
		}
		else if (EIKBPCDDPBM is HJALJOBEKEB fDPIFBEFCFO)
		{
			FDPIFBEFCFO = fDPIFBEFCFO;
		}
		else if (EIKBPCDDPBM is MKDMKPALHHE kBDEGDOJFMC)
		{
			KBDEGDOJFMC = kBDEGDOJFMC;
		}
		else if (EIKBPCDDPBM is CMOHPJLNALB nCBKGBNBNGB)
		{
			NCBKGBNBNGB = nCBKGBNBNGB;
		}
		else if (EIKBPCDDPBM is BIDGEDHFFJD bGKHMNBJOPK)
		{
			BGKHMNBJOPK = bGKHMNBJOPK;
		}
		else if (EIKBPCDDPBM is NKENAEMBPHG fOLIEJIAIGB)
		{
			FOLIEJIAIGB = fOLIEJIAIGB;
		}
		else if (EIKBPCDDPBM is BMNMHDHPOFM oGPHKCFNMJD)
		{
			OGPHKCFNMJD = oGPHKCFNMJD;
		}
		else if (EIKBPCDDPBM is EDLCIOJNLFA eEPKBEMOADE)
		{
			EEPKBEMOADE = eEPKBEMOADE;
		}
		else if (EIKBPCDDPBM is MKMEFPNEBKJ hDMGLLMKIIL)
		{
			HDMGLLMKIIL = hDMGLLMKIIL;
		}
		else if (EIKBPCDDPBM is LCPHGNJAMJD eFOMFGNLMMJ)
		{
			EFOMFGNLMMJ = eFOMFGNLMMJ;
		}
		else if (EIKBPCDDPBM is GAJJNHHGHDE bPFABMGOEDJ)
		{
			BPFABMGOEDJ = bPFABMGOEDJ;
		}
		else if (EIKBPCDDPBM is PDDEIOLIPNL lLAIPCJBKDP)
		{
			LLAIPCJBKDP = lLAIPCJBKDP;
		}
		else if (EIKBPCDDPBM is NBADJKHKOBL gNJAEJBHCEL)
		{
			GNJAEJBHCEL = gNJAEJBHCEL;
		}
		else if (EIKBPCDDPBM is EJGCMHOIHOJ nBMFAAGPFLD)
		{
			NBMFAAGPFLD = nBMFAAGPFLD;
		}
		else if (EIKBPCDDPBM is JKBFHAPANPH gBOFGMNDING)
		{
			GBOFGMNDING = gBOFGMNDING;
		}
	}

	public T DABMFHCKJLB<T>(EFJLNFIEACH PAPJDGEPNMB) where T : KAPHADNMBFM, new()
	{
		if (PAPJDGEPNMB == EFJLNFIEACH.DkNavMeshMonoComp)
		{
			DarKovEntityMono darKovEntityMono = EIGGEDKDLMN;
			if (!(darKovEntityMono != null))
			{
				return null;
			}
			return darKovEntityMono.FLJLBNNPAIP<T>(PAPJDGEPNMB);
		}
		if (null == PPHCLIAOENL)
		{
			return null;
		}
		return PPHCLIAOENL.DABMFHCKJLB<T>(PAPJDGEPNMB);
	}

	public void KPMHBENFBAN(Vector3 NLEPJEHDPIN)
	{
		PIFNOCONPBJ = NLEPJEHDPIN;
		if (!(null == ENIBDIEHGGO))
		{
			ENIBDIEHGGO.transform.localScale = MPGKAOFAEMI * PIFNOCONPBJ;
		}
	}

	public override void LPGHBBNLIFA()
	{
		LGEIODCKPEC.LPGHBBNLIFA();
		LGEIODCKPEC.EEOPEAFLOCC();
		PMOPOAMOAHO.KKEFBKJAOGA<KOHAGOENEEJ>().KDKIIMDDIBM(LGEIODCKPEC);
		LGEIODCKPEC.ABDJHMBFMBN(DOPNDNCHIAB: true);
	}

	public T FLJLBNNPAIP<T>(EFJLNFIEACH PAPJDGEPNMB, bool OIEOHPEEMKO = true) where T : KAPHADNMBFM, new()
	{
		if (PAPJDGEPNMB == EFJLNFIEACH.DkNavMeshMonoComp)
		{
			DarKovEntityMono darKovEntityMono = EIGGEDKDLMN;
			if (!(darKovEntityMono != null))
			{
				return null;
			}
			return darKovEntityMono.FLJLBNNPAIP<T>(PAPJDGEPNMB);
		}
		if (!HKIAHPPIIPP)
		{
			return null;
		}
		if (null == PPHCLIAOENL)
		{
			if (!OIEOHPEEMKO)
			{
				LoggerHelper.Error($"entityV is NULL 可能是调用时机有问题 uid = {MAOHHLJACDI.EJNJEKKMDMC}");
			}
			return null;
		}
		return PPHCLIAOENL.FLJLBNNPAIP<T>(PAPJDGEPNMB);
	}

	public void OGAJPHOPEJG()
	{
		if (!(null == ENIBDIEHGGO))
		{
			if (KBDEGDOJFMC == null)
			{
				BBCNAEMHLJA<MKDMKPALHHE>(PPBJMMAKNFO.DarKovUnitMaterialVHComp);
			}
			KBDEGDOJFMC?.HKNEPIEJNNK(this);
		}
	}

	private void ILCJBPFHIGG()
	{
		try
		{
			while (DILHLAJGMPK.Count > 0)
			{
				JHBBJCFBLBE IPGDKGJKDNO = DILHLAJGMPK.Dequeue();
				AOBDBLGHADB(ref IPGDKGJKDNO);
			}
		}
		finally
		{
			LMHHBLLPAFA = false;
		}
	}

	private void AOBDBLGHADB(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
		DFFANPOFEMI(ref IPGDKGJKDNO);
		LGEIODCKPEC?.DJGIEFHKCNL((IAOOPEPOJDO receiveCommand, JHBBJCFBLBE _command) =>
		{
			receiveCommand.PMJGEMOPFGI(ref _command);
		}, IPGDKGJKDNO);
	}

	public Vector3 FMCKIKEBBJJ()
	{
		if (!ENIBDIEHGGO)
		{
			return MAOHHLJACDI.COAJIAIFHLN.KJHBGFCCFCE;
		}
		return ENIBDIEHGGO.transform.forward;
	}
}
