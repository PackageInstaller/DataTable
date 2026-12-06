using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Battle.Meta;
using GF2.FixedMath;
using GF2.Message;
using LogEngine;
using UnityEngine;

public class OIALCHEEDKB : CIIEOGNMMGP, ODNDGNACLCE, AANBDOODFMI, FHFLFCAJMLJ, GBGKODMIKAO, JPIBEPHOMCD, KFINOEEEPJJ, FAJMCJKBDIM
{
	private class EBKPCIFJNPL
	{
		private KAJALKHNKII KLOGPOEBPNN;

		private bool NDOMIJMNFLF;

		[CompilerGenerated]
		private readonly HCMEGELGGDA ADIALPMDHJP__BackingField;

		public HCMEGELGGDA HCMEGELGGDA
		{
			[CompilerGenerated]
			get
			{
				return ADIALPMDHJP__BackingField;
			}
		}

		public bool IKLFKFEDDOF()
		{
			if (NDOMIJMNFLF)
			{
				if (KLOGPOEBPNN != null)
				{
					KLOGPOEBPNN.KHLIIDKDIIM();
					KLOGPOEBPNN = null;
					return true;
				}
				throw new Exception("未知错误，尝试结束一个已经结束的任务");
			}
			return NDOMIJMNFLF;
		}

		private void KGNGHEFCHIO(UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
		{
			NDOMIJMNFLF = true;
		}

		public EBKPCIFJNPL(OIALCHEEDKB ICIFLLIKMHP, HCMEGELGGDA MJCGECFOFLP)
		{
			ADIALPMDHJP__BackingField = MJCGECFOFLP;
			if (MJCGECFOFLP != null)
			{
				if (MJCGECFOFLP is IMIPKEGHHMP iMIPKEGHHMP)
				{
					IMIPKEGHHMP iMIPKEGHHMP2 = iMIPKEGHHMP;
					HBNAENDIDKG fMMAKAFCODO = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(iMIPKEGHHMP2.MPFHIJHNEIP).HBEGGIDJPLC;
					KLOGPOEBPNN = ICIFLLIKMHP.KCDMJEEBMIH(fMMAKAFCODO, JJIHCAPFEHO.NJGGFEKFFDH(iMIPKEGHHMP2.OIPFDKCAJGA), iMIPKEGHHMP2.GOOJKACKHMK, KGNGHEFCHIO, iMIPKEGHHMP2);
					return;
				}
				if (MJCGECFOFLP is MJDGGFCLNLM mJDGGFCLNLM)
				{
					MJDGGFCLNLM mJDGGFCLNLM2 = mJDGGFCLNLM;
					HBNAENDIDKG fMMAKAFCODO2 = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(mJDGGFCLNLM2.MPFHIJHNEIP).HBEGGIDJPLC;
					KLOGPOEBPNN = ICIFLLIKMHP.KCDMJEEBMIH(fMMAKAFCODO2, 0u, new HGMCBKNLAEM(0u), KGNGHEFCHIO, mJDGGFCLNLM2);
					return;
				}
				if (MJCGECFOFLP is BALGKLDJEIK bALGKLDJEIK)
				{
					BALGKLDJEIK bALGKLDJEIK2 = bALGKLDJEIK;
					HBNAENDIDKG fMMAKAFCODO3 = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(bALGKLDJEIK2.MPFHIJHNEIP).HBEGGIDJPLC;
					KLOGPOEBPNN = ICIFLLIKMHP.KCDMJEEBMIH(fMMAKAFCODO3, bALGKLDJEIK2.GEHDGIPELJC, new HGMCBKNLAEM(0u), KGNGHEFCHIO, bALGKLDJEIK2);
					return;
				}
			}
			NDOMIJMNFLF = true;
			throw new NotImplementedException($"未支持的类型{MJCGECFOFLP?.GetType()}");
		}
	}

	private class KJAPCILADIM : KAJALKHNKII
	{
		private OHMJJOBIMHE DIBCIOFEPPC;

		private GameObject JOPHHGNACBO;

		private GameObject IGPALCCMPCN;

		private DPAAPGDMIKK GDFOAKDJKJA;

		private Action<UnityEngine.Object, object> JLFNPHFFEBK;

		private object CJCNPNHPIMH;

		[CompilerGenerated]
		private bool HFIAGJDPCIJ__BackingField;

		public bool ANCLLGMIGPE
		{
			[CompilerGenerated]
			get
			{
				return HFIAGJDPCIJ__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				HFIAGJDPCIJ__BackingField = value;
			}
		}

		private void OLPCKHONKCJ(string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object MJEDJNCLCDE)
		{
			JOPHHGNACBO = BPNAMLNEDMJ as GameObject;
			if (DIBCIOFEPPC.KAALBFPOOKC != null && DIBCIOFEPPC.KAALBFPOOKC.HOHEFNPLCLH != 0)
			{
				if (DIBCIOFEPPC.KAALBFPOOKC.FLIBLCGJDEE != 0)
				{
					EHFANEJCICO eHFANEJCICO = WeaponAssembler.DCKPDOMNDNO(DIBCIOFEPPC.KAALBFPOOKC.HOHEFNPLCLH, DIBCIOFEPPC.KAALBFPOOKC.FLIBLCGJDEE);
					Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI.CIANMMCMAFI().NHJHOMPELBK(eHFANEJCICO.IPFDFCDNOGE, GKFEALKNCGJ, DIBCIOFEPPC.KAALBFPOOKC.FLIBLCGJDEE);
				}
				else
				{
					Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI.CIANMMCMAFI().HOODHODJBCO(DIBCIOFEPPC.KAALBFPOOKC, GKFEALKNCGJ);
				}
			}
			else
			{
				GFAOHJMPFAO();
			}
		}

		public KJAPCILADIM(OHMJJOBIMHE KJLDMPIDMEC, Action<UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB)
		{
			DIBCIOFEPPC = KJLDMPIDMEC;
			JLFNPHFFEBK = JJKNCOLEFOO;
			CJCNPNHPIMH = LCHDHKPOFMB;
		}

		public void KHLIIDKDIIM()
		{
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.ILNCDBKKCJG(DIBCIOFEPPC, JOPHHGNACBO);
		}

		private void GKFEALKNCGJ(string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object MJEDJNCLCDE)
		{
			IGPALCCMPCN = BPNAMLNEDMJ as GameObject;
			if (IGPALCCMPCN == null)
			{
				LoggerHelper.Error("武器" + LJOKKHADJFE + "加载失败，无法完成武器配件装配！");
				AOAAKODPHIA();
				return;
			}
			if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM != null && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI != null)
			{
				IGPALCCMPCN.transform.SetParent(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI.BOANEGHBOGO);
			}
			WeaponAssembler component = IGPALCCMPCN.GetComponent<WeaponAssembler>();
			if (component == null)
			{
				LoggerHelper.Error("武器" + IGPALCCMPCN.name + "上没有挂载WeaponAssembler脚本，无法完成武器配件装配！");
				AOAAKODPHIA();
			}
			else
			{
				component.EMLMAJEFOJL(DIBCIOFEPPC.KAALBFPOOKC);
				AOAAKODPHIA();
			}
		}

		private void GFAOHJMPFAO()
		{
			if (JOPHHGNACBO != null)
			{
				JOPHHGNACBO.name = DIBCIOFEPPC.OIHEGFCFBPG;
				if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM != null && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI != null)
				{
					JOPHHGNACBO.transform.SetParent(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI.BOANEGHBOGO);
				}
			}
			ANCLLGMIGPE = true;
			JLFNPHFFEBK?.Invoke(JOPHHGNACBO, CJCNPNHPIMH);
		}

		private void NIJCKENBIHJ()
		{
			IGPALCCMPCN = null;
			JOPHHGNACBO = null;
			DIBCIOFEPPC = default;
			JLFNPHFFEBK = null;
			CJCNPNHPIMH = null;
		}

		public void LNKGGAMBIDN()
		{
			if (!Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.MNIKLKDLHDN(DIBCIOFEPPC, out JOPHHGNACBO))
			{
				if (DIBCIOFEPPC.DILOAJEMLCP)
				{
					Singleton<JIHMNDGPNMF>.Instance.EOHFFFHFAKI(DIBCIOFEPPC.OIHEGFCFBPG, OLPCKHONKCJ, DIBCIOFEPPC);
				}
				else
				{
					Singleton<JIHMNDGPNMF>.Instance.PFIPJOPMKJC(DIBCIOFEPPC, OLPCKHONKCJ, DIBCIOFEPPC);
				}
			}
			else
			{
				GFAOHJMPFAO();
			}
		}

		private void AOAAKODPHIA()
		{
			CMHOPOPCEID cMHOPOPCEID = new CMHOPOPCEID(IGPALCCMPCN);
			cMHOPOPCEID.ENLBOFHCEDO(JOPHHGNACBO);
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.CIANMMCMAFI().JEHIAAIGBFP(cMHOPOPCEID);
			IGPALCCMPCN.SetActive(value: false);
			GFAOHJMPFAO();
		}
	}

	[CompilerGenerated]
	private sealed class PBEFGPNHLJK
	{
		public long roleID;

		public bool isFromPlayRole;

		public JEMOHMDKCNI modelRole;

		public LODCustomGroup lodCustomGroup;

		public OIALCHEEDKB _003C_003E4__this;

		public PBEFGPNHLJK()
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

		internal void CGEPKGNDNHE()
		{
			if (roleID > 0)
			{
				if (isFromPlayRole)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(708u, roleID);
				}
				Singleton<INILNBIPACN>.Instance.OMGHFHJLMLE(roleID);
				if (modelRole is EDAIMMMNBCO eDAIMMMNBCO)
				{
					eDAIMMMNBCO.JMDDNNJMOKK(lodCustomGroup.FMCPIGLPNFB());
				}
				_003C_003E4__this.EPNMLFLMPJF(roleID)?.HCGPHEHLPAF();
			}
		}
	}

	private readonly Dictionary<int, List<long>> PDNLDPAIDCB = new Dictionary<int, List<long>>();

	private readonly List<int> EBPEOPGPBBI = new List<int>();

	private readonly Dictionary<long, BIGJNAILOBD> DFAFDNLMAHN = new Dictionary<long, BIGJNAILOBD>();

	private readonly global::BNCEPBILNNN<long, BIGJNAILOBD> HKHGFEKIIDP = new global::BNCEPBILNNN<long, BIGJNAILOBD>(EqualityComparer<long>.Default);

	private List<long> BFIGFLGGDOP = new List<long>();

	private JMNMNJJIMJF JDEMIHPEIPF;

	private readonly Dictionary<GameObject, GEDOJPFMCMG> CBFBIKFADHI = new Dictionary<GameObject, GEDOJPFMCMG>();

	private readonly Dictionary<GameObject, GEDOJPFMCMG> DOBOFBBJJEI = new Dictionary<GameObject, GEDOJPFMCMG>();

	private readonly Dictionary<long, GameObject> HFKJDPCFELG = new Dictionary<long, GameObject>();

	private List<KAJALKHNKII> KACPNBOMLMA = new List<KAJALKHNKII>();

	[CompilerGenerated]
	private bool LCBHGKFHALM__BackingField;

	private uint OLLGOGIAKFC;

	private global::MJMEAMOOOIG<string> BOHNPEMEPDK;

	protected MLGCBFDMNPA PEIMNEINELE;

	private KNCPGHPHDDK FPKLPEEMKJP = new KNCPGHPHDDK();

	private readonly Dictionary<long, GEDOJPFMCMG> LAGCEJFJMCP = new Dictionary<long, GEDOJPFMCMG>();

	private readonly Dictionary<long, BALGKLDJEIK> PKNJPFPMGJM = new Dictionary<long, BALGKLDJEIK>();

	protected readonly Dictionary<long, GEDOJPFMCMG> DBCBNICAPOI = new Dictionary<long, GEDOJPFMCMG>();

	protected readonly List<List<GEDOJPFMCMG>> MIPFEAGOMMP = new List<List<GEDOJPFMCMG>>();

	private Dictionary<int, List<int>> HNFIPCNGAMA = new Dictionary<int, List<int>>();

	private Dictionary<int, int> IFBKALBOBOJ = new Dictionary<int, int>();

	private Dictionary<int, int> IOOLDHJGPEH = new Dictionary<int, int>();

	private HashSet<long> EPOJPHDGDBG = new HashSet<long>();

	private HashSet<long> FHACMOOLNHL = new HashSet<long>();

	private List<EBKPCIFJNPL> CLDDOOJCDMC = new List<EBKPCIFJNPL>();

	private AKFJNFHECHA AADBNGBKGGD;

	[CompilerGenerated]
	private Transform OOHMDGCIBLD__BackingField;

	[CompilerGenerated]
	private Transform EHMOBOFADNG__BackingField;

	[CompilerGenerated]
	private Transform NEEGAMFJIIO__BackingField;

	private bool PAAEHHFIMHH = true;

	private List<IMIPKEGHHMP> CGPBFHFDNOF = new List<IMIPKEGHHMP>();

	private List<HCMEGELGGDA> CNLAJKMAGEP = new List<HCMEGELGGDA>();

	private readonly Dictionary<long, HDNNIADDKFP> FMPJEDHAGKD = new Dictionary<long, HDNNIADDKFP>();

	[CompilerGenerated]
	private bool CAJLCBADNGN__BackingField;

	public IReadOnlyDictionary<long, BIGJNAILOBD> JKJBKMHKIKK => DFAFDNLMAHN;

	public bool GOKNJPFNADH
	{
		[CompilerGenerated]
		get
		{
			return LCBHGKFHALM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LCBHGKFHALM__BackingField = value;
		}
	}

	public IReadOnlyDictionary<long, GEDOJPFMCMG> OLIDDNBAMOL => LAGCEJFJMCP;

	public Transform BOANEGHBOGO
	{
		[CompilerGenerated]
		get
		{
			return OOHMDGCIBLD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OOHMDGCIBLD__BackingField = value;
		}
	}

	public Transform KPJIBHDAFEJ
	{
		[CompilerGenerated]
		get
		{
			return EHMOBOFADNG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EHMOBOFADNG__BackingField = value;
		}
	}

	public Transform OBMLHAKFKBF
	{
		[CompilerGenerated]
		get
		{
			return NEEGAMFJIIO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NEEGAMFJIIO__BackingField = value;
		}
	}

	public bool HGINJPHMCPM
	{
		get
		{
			return PAAEHHFIMHH;
		}
		set
		{
			try
			{
				if (value == PAAEHHFIMHH)
				{
					return;
				}
				PAAEHHFIMHH = value;
				foreach (KeyValuePair<long, GEDOJPFMCMG> item in DBCBNICAPOI)
				{
					if (item.Value is HCMEGELGGDA { LADOMFNPHAO: false, JEMOHMDKCNI: var jEMOHMDKCNI } hCMEGELGGDA)
					{
						bool flag = jEMOHMDKCNI?.CIENNEBFEHB?.GCPANNOOBDF ?? true;
						hCMEGELGGDA.JEMOHMDKCNI?.KGKLBBJNEKO?.FELIHKPDNBG(value & flag);
					}
				}
				foreach (KeyValuePair<long, BALGKLDJEIK> item2 in PKNJPFPMGJM)
				{
					bool flag2 = item2.Value.JEMOHMDKCNI?.CIENNEBFEHB?.GCPANNOOBDF ?? true;
					item2.Value.JEMOHMDKCNI?.KGKLBBJNEKO?.FELIHKPDNBG(value & flag2);
				}
			}
			catch (Exception message)
			{
				Debug.LogError(message);
			}
		}
	}

	public bool MLOGJMAEHBN
	{
		[CompilerGenerated]
		get
		{
			return CAJLCBADNGN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CAJLCBADNGN__BackingField = value;
		}
	}

	public KAJALKHNKII CMMPGMKFJKM(int JGMDHHKINJM, Action<UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB)
	{
		KIGIFPPMDJM dataById = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(JGMDHHKINJM);
		HBNAENDIDKG fMMAKAFCODO = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(dataById.MPFHIJHNEIP).HBEGGIDJPLC;
		return KCDMJEEBMIH(fMMAKAFCODO, 0u, new HGMCBKNLAEM(0u), JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public GEDOJPFMCMG HEMPIMFMKFE(GameObject BPNAMLNEDMJ)
	{
		if (DOBOFBBJJEI.TryGetValue(BPNAMLNEDMJ, out var value))
		{
			return value;
		}
		return null;
	}

	public FEAOJHGABFL PICEMFNAOGB(long IHCHOJFOAAJ)
	{
		if (Unique.OJIMMBOMDAN(IHCHOJFOAAJ) == FEEBKCEFLHH.eGod)
		{
			return AADBNGBKGGD;
		}
		if (LAGCEJFJMCP.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return (FEAOJHGABFL)value;
		}
		return null;
	}

	private void DLKFNHMMAOM()
	{
		OLLGOGIAKFC--;
		if (OLLGOGIAKFC != 0)
		{
			return;
		}
		foreach (KAJALKHNKII item in KACPNBOMLMA)
		{
			item.KHLIIDKDIIM();
		}
		GOKNJPFNADH = true;
		KACPNBOMLMA.Clear();
	}

	private Dictionary<uint, uint> POELAKIFGMI(uint BPOPOCIFFPN, uint EKMJMNDJLJF)
	{
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(BPOPOCIFFPN, ignoreEmpty: true);
		if (dataById == null || dataById.JAIEIHPFGKG == 0)
		{
			return null;
		}
		return dataById.CLNBDIDKEEM(EKMJMNDJLJF);
	}

	public KAJALKHNKII LJHAALPIPJH(HGDAPNHKOBM FMMAKAFCODO, uint MFEDIPDEJIO, HGMCBKNLAEM CEJHDLDADJA, Action<UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB)
	{
		if (FMMAKAFCODO == null)
		{
			return null;
		}
		KJAPCILADIM kJAPCILADIM = new KJAPCILADIM(new OHMJJOBIMHE(FMMAKAFCODO, MFEDIPDEJIO, CEJHDLDADJA, EMNDLLPGMCB: true), JJKNCOLEFOO, LCHDHKPOFMB);
		kJAPCILADIM.LNKGGAMBIDN();
		return kJAPCILADIM;
	}

	public KAJALKHNKII JCEJGKIFNHB(uint MHNEDBJJAJC, Action<UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB)
	{
		KIGIFPPMDJM dataById = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(MHNEDBJJAJC);
		HBNAENDIDKG fMMAKAFCODO = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(dataById.MPFHIJHNEIP).HBEGGIDJPLC;
		return KCDMJEEBMIH(fMMAKAFCODO, 0u, new HGMCBKNLAEM(0u), JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public void HDGDKLFKELC(StageSide ECPLMNIMDGH, List<GEDOJPFMCMG> PLDNADKNAIA, bool BLPBOJNOLBM = false)
	{
		if (BLPBOJNOLBM)
		{
			PLDNADKNAIA.Clear();
		}
		StageSide stageSide = FEIGEFKHBMM.HJFNNPONCIM(ECPLMNIMDGH);
		foreach (KeyValuePair<long, GEDOJPFMCMG> item in DBCBNICAPOI)
		{
			GEDOJPFMCMG value = item.Value;
			if (value.HPMLIOLJFFH != StageSide.NAN && (value.HPMLIOLJFFH & stageSide) == value.HPMLIOLJFFH && EIDNMJOFNFF.IJPKLOCIJMI(value))
			{
				PLDNADKNAIA.Add(item.Value);
			}
		}
		foreach (BALGKLDJEIK value2 in PKNJPFPMGJM.Values)
		{
			if (value2.HPMLIOLJFFH != StageSide.NAN && (value2.HPMLIOLJFFH & stageSide) == value2.HPMLIOLJFFH && EIDNMJOFNFF.IJPKLOCIJMI(value2))
			{
				PLDNADKNAIA.Add(value2);
			}
		}
	}

	public KAJALKHNKII KCDMJEEBMIH(HGDAPNHKOBM FMMAKAFCODO, uint MFEDIPDEJIO, HGMCBKNLAEM CEJHDLDADJA, Action<UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB)
	{
		if (FMMAKAFCODO == null)
		{
			return null;
		}
		KJAPCILADIM kJAPCILADIM = new KJAPCILADIM(new OHMJJOBIMHE(FMMAKAFCODO, MFEDIPDEJIO, CEJHDLDADJA), JJKNCOLEFOO, LCHDHKPOFMB);
		kJAPCILADIM.LNKGGAMBIDN();
		return kJAPCILADIM;
	}

	public EDAIMMMNBCO IMKFGCICKMA(FOLIEOFGDCF IOJPEFJHEJM, OHMJJOBIMHE KJLDMPIDMEC, KLFLCLAAAAC PAPJDGEPNMB, int MOOIAKONNFG, Transform NMMILDIJDLE = null, bool NGBDPOEPMGK = false, uint IAILEOGEMGE = 0u, int CLNHKOKMOEG = 0, Dictionary<uint, uint> HGOOMFOMHFE = null, ReplaceableModel.NCAMMDGGFNF KGNOMAOHIJI = ReplaceableModel.NCAMMDGGFNF.Fight, bool? PKADNNLDGKN = null, LOFAFFKBFAG NGCFMHOJJAH = default(LOFAFFKBFAG))
	{
		EDAIMMMNBCO eDAIMMMNBCO = new EDAIMMMNBCO(IOJPEFJHEJM);
		eDAIMMMNBCO.DNOKEFJFPGD(KJLDMPIDMEC, PAPJDGEPNMB, FHADDEDEOGD: true, !NGCFMHOJJAH.JGFHDKGGEGJ);
		eDAIMMMNBCO.MOLKLIFPKMC(IAILEOGEMGE, HGOOMFOMHFE, CLNHKOKMOEG, KGNOMAOHIJI, PKADNNLDGKN);
		DNOKEFJFPGD(IOJPEFJHEJM.GPNEDNDNELJ, eDAIMMMNBCO, MOOIAKONNFG, NMMILDIJDLE, NGBDPOEPMGK, OIKBOGPMPMI: false, CLNHKOKMOEG);
		return eDAIMMMNBCO;
	}

	public bool BHMEHEDDGNI(uint JCMPGFFGENB, out BIGJNAILOBD PLDNADKNAIA)
	{
		foreach (KeyValuePair<long, BIGJNAILOBD> item in DFAFDNLMAHN)
		{
			if (item.Value.BHHDFGNPJGE.GPNEDNDNELJ == JCMPGFFGENB)
			{
				PLDNADKNAIA = item.Value;
				return true;
			}
		}
		PLDNADKNAIA = null;
		return false;
	}

	private void BKKEFMNKEAM()
	{
		foreach (KeyValuePair<int, List<long>> item in PDNLDPAIDCB)
		{
			if (item.Value != null && item.Value.Count != 0 && LAGCEJFJMCP.TryGetValue(item.Value.get_Item(0), out var value) && value is HCMEGELGGDA { OPBFJDLPIAP: not false } && !EBPEOPGPBBI.Contains(item.Key))
			{
				EBPEOPGPBBI.Add(item.Key);
			}
		}
	}

	public void AKJMBEHNBIP(IMIPKEGHHMP HNNHEFLCPOP)
	{
		foreach (IMIPKEGHHMP item in CGPBFHFDNOF)
		{
			if (item.GPNEDNDNELJ == HNNHEFLCPOP.GPNEDNDNELJ)
			{
				return;
			}
		}
		CGPBFHFDNOF.Add(HNNHEFLCPOP);
	}

	public void LIJMCFFFICI(StageSide ECPLMNIMDGH, List<JGLEJONPJJG> PLDNADKNAIA, bool BEGDDDMAHEJ = true)
	{
		if (BEGDDDMAHEJ)
		{
			PLDNADKNAIA.Clear();
		}
		StageSide stageSide = FEIGEFKHBMM.GIDOKNDIBFL(ECPLMNIMDGH);
		foreach (KeyValuePair<long, GEDOJPFMCMG> item in LAGCEJFJMCP)
		{
			JGLEJONPJJG value;
			if ((value = item.Value) != null && (value.HPMLIOLJFFH & stageSide) == value.HPMLIOLJFFH && value.HPMLIOLJFFH != StageSide.NAN)
			{
				PLDNADKNAIA.Add(value);
			}
		}
	}

	public void EPHPLPHGLJI(List<JCKKLPALODD> KGNMBIOBCLO)
	{
		KGNMBIOBCLO.AddRange(DFAFDNLMAHN.Values);
	}

	public IReadOnlyList<long> NHDJJBNMKBM(int FPFGDLHHJLN)
	{
		if (PDNLDPAIDCB.TryGetValue(FPFGDLHHJLN, out var value))
		{
			return value;
		}
		return Array.Empty<long>();
	}

	private IMIPKEGHHMP DOKAJNMPDIK(OFHBGHGAILP AELKCIIBIFL, bool BIAMBAMOOMC)
	{
		if (PEIMNEINELE.PHOLBPNDNGM.BEPLNHDONMN(AELKCIIBIFL.EMELMHEJHPF.JEPIDDBKLIN))
		{
			long num = PEIMNEINELE.PHOLBPNDNGM.HIHGMJKGBID(AELKCIIBIFL.EMELMHEJHPF.JEPIDDBKLIN);
			throw new InvalidOperationException($"地图点已经有人了 {AELKCIIBIFL.EMELMHEJHPF.JEPIDDBKLIN}  ID:{num}");
		}
		IMIPKEGHHMP iMIPKEGHHMP = new IMIPKEGHHMP(PEIMNEINELE, AELKCIIBIFL, FEEBKCEFLHH.ePlayer);
		if (BIAMBAMOOMC && IMIPKEGHHMP.MMLANJCHILJ.TryGetValue(iMIPKEGHHMP.GPNEDNDNELJ, out var value))
		{
			iMIPKEGHHMP.PIJKJHIFNKA(value);
		}
		DBCBNICAPOI.Add(iMIPKEGHHMP.GPNEDNDNELJ, iMIPKEGHHMP);
		LAGCEJFJMCP.Add(iMIPKEGHHMP.GPNEDNDNELJ, iMIPKEGHHMP);
		LNGBBDDIHDE(iMIPKEGHHMP);
		if (!iMIPKEGHHMP.CPBHCKIFHKK)
		{
			LFMMCNJHHEK(iMIPKEGHHMP);
		}
		else
		{
			iMIPKEGHHMP.NMCKJFPBEBM();
		}
		if (!BIAMBAMOOMC)
		{
			PEIMNEINELE.DBKDFKOEEIF.SendMessage(1u, iMIPKEGHHMP);
		}
		return iMIPKEGHHMP;
	}

	private HCMEGELGGDA INMFPNAKENN(HDMOGEFCEMI MJCKAFAFJCH)
	{
		HCMEGELGGDA hCMEGELGGDA = null;
		return MJCKAFAFJCH.BMNIEEOHEIA switch
		{
			HDMOGEFCEMI.LFMDPNHHEIK.Enemy => MJCKAFAFJCH.DMDLFEDPPDD.BMNIEEOHEIA switch
			{
				CMDBCCHBLFP.MMKODLMOEAC.MultiPartRole => IHGDJDCOEEJ(MJCKAFAFJCH.DMDLFEDPPDD.JLHMKBPLDGB, BIAMBAMOOMC: true), 
				CMDBCCHBLFP.MMKODLMOEAC.NpcFigureRole => HPLFLIMMGJE(MJCKAFAFJCH.DMDLFEDPPDD.NCHPJCAHFPK, BIAMBAMOOMC: true), 
				_ => throw new NotImplementedException($"未支持的类型{MJCKAFAFJCH.DMDLFEDPPDD.BMNIEEOHEIA}"), 
			}, 
			HDMOGEFCEMI.LFMDPNHHEIK.Player => DOKAJNMPDIK(MJCKAFAFJCH.NEPGIDBICHN, BIAMBAMOOMC: true), 
			HDMOGEFCEMI.LFMDPNHHEIK.Summoned => EPILMNNGJLF(MJCKAFAFJCH.MIPDEAGPMJL, BIAMBAMOOMC: true), 
			HDMOGEFCEMI.LFMDPNHHEIK.Mirage => EIMLLCAOAHO(MJCKAFAFJCH.BLJCCFNKEKI, BIAMBAMOOMC: true), 
			HDMOGEFCEMI.LFMDPNHHEIK.Support => GAFMNDBGLAO(MJCKAFAFJCH.NPEBCGMOLHB, KCICHNHNIBB: true), 
			_ => throw new NotImplementedException($"未支持的类型{MJCKAFAFJCH.BMNIEEOHEIA}"), 
		};
	}

	public EDAIMMMNBCO JPLGCLCAKBP(FOLIEOFGDCF IOJPEFJHEJM, GameObject LHJAMHOILAA, OHMJJOBIMHE KJLDMPIDMEC, KLFLCLAAAAC PAPJDGEPNMB, int MOOIAKONNFG, Transform NMMILDIJDLE = null, bool NGBDPOEPMGK = false, int CLNHKOKMOEG = 0)
	{
		EDAIMMMNBCO eDAIMMMNBCO = new EDAIMMMNBCO(IOJPEFJHEJM);
		eDAIMMMNBCO.POJOPDPABLL(KJLDMPIDMEC, LHJAMHOILAA, PAPJDGEPNMB);
		return eDAIMMMNBCO;
	}

	public void PBMJDBPOFGF(HCMEGELGGDA IOJPEFJHEJM)
	{
		DBCBNICAPOI.Remove(IOJPEFJHEJM.GPNEDNDNELJ);
		LAGCEJFJMCP.Remove(IOJPEFJHEJM.GPNEDNDNELJ);
		HNMOAMOEKND(IOJPEFJHEJM);
		FPKLPEEMKJP.MIAICPAECAA(IOJPEFJHEJM);
		PEIMNEINELE.PHOLBPNDNGM.JFPLOCGFHMP(IOJPEFJHEJM);
		Singleton<MessageSystemEx>.Instance.SendMessage(609u, IOJPEFJHEJM);
		EPOJPHDGDBG.Remove(IOJPEFJHEJM.GPNEDNDNELJ);
	}

	public void EDHBLPNAFME(List<JGLEJONPJJG> LCOMFGOKFPI)
	{
		if (LCOMFGOKFPI == null)
		{
			return;
		}
		LCOMFGOKFPI.Clear();
		foreach (KeyValuePair<long, BALGKLDJEIK> item in PKNJPFPMGJM)
		{
			LCOMFGOKFPI.Add(item.Value);
		}
		foreach (KeyValuePair<long, GEDOJPFMCMG> item2 in LAGCEJFJMCP)
		{
			if (item2.Value is OIHCGDHOFOO)
			{
				LCOMFGOKFPI.Add(item2.Value);
			}
		}
	}

	public BALGKLDJEIK GHCJCFBGJJA(NCNLJOAEJGK JCMPGFFGENB)
	{
		BALGKLDJEIK result = null;
		foreach (KeyValuePair<long, BALGKLDJEIK> item in PKNJPFPMGJM)
		{
			if (item.Value.BHHDFGNPJGE.GPNEDNDNELJ == JCMPGFFGENB.GPNEDNDNELJ)
			{
				result = item.Value;
			}
		}
		return result;
	}

	public void AAMGLDOEBCH(StageSide ECPLMNIMDGH, List<JGLEJONPJJG> PLDNADKNAIA, int AHBDNJBNMKM, bool BEGDDDMAHEJ = true)
	{
		if (BEGDDDMAHEJ)
		{
			PLDNADKNAIA.Clear();
		}
		switch (AHBDNJBNMKM)
		{
		case 2:
			ECPLMNIMDGH = FEIGEFKHBMM.HJFNNPONCIM(ECPLMNIMDGH);
			break;
		case 3:
			ECPLMNIMDGH = FEIGEFKHBMM.GIDOKNDIBFL(ECPLMNIMDGH);
			break;
		}
		foreach (KeyValuePair<long, BALGKLDJEIK> item in PKNJPFPMGJM)
		{
			if ((item.Value.HPMLIOLJFFH & ECPLMNIMDGH) == item.Value.HPMLIOLJFFH && item.Value.HPMLIOLJFFH != StageSide.NAN && item.Value.ABNKINHJJGO)
			{
				PLDNADKNAIA.Add(item.Value);
			}
		}
	}

	public KAJALKHNKII LJCNGEGLPNH(int JGMDHHKINJM, Action<UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB)
	{
		MODJOHAABAE dataById = LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(JGMDHHKINJM);
		CKHHAGIJBNH dataById2 = LKPKEOCIFAI.HKFCIPKNHAN.GetDataById(dataById.LHPMJICHMEA);
		return KCDMJEEBMIH(dataById2, 0u, new HGMCBKNLAEM(0u), JJKNCOLEFOO, LCHDHKPOFMB);
	}

	private void LKBLNBOGICP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((StageSide)DKMPBDOFJNA.PGLIFEADPLM == StageSide.Player1)
		{
			foreach (long item in EPOJPHDGDBG)
			{
				if (LAGCEJFJMCP.TryGetValue(item, out var value) && value is HCMEGELGGDA hCMEGELGGDA)
				{
					hCMEGELGGDA?.GENJAPLEAPK();
				}
				FHACMOOLNHL.Add(item);
				if (value is KMCFPLPHIFL aJCECMHHPDG)
				{
					FPKLPEEMKJP.MIAICPAECAA(aJCECMHHPDG);
				}
				if (!(value is JLHMKBPLDGB jLHMKBPLDGB))
				{
					continue;
				}
				foreach (OAPGPFCGHPA item2 in jLHMKBPLDGB.BONNJGHCNBD)
				{
					item2.GENJAPLEAPK();
					FPKLPEEMKJP.MIAICPAECAA(item2);
				}
			}
		}
		foreach (long item3 in FHACMOOLNHL)
		{
			EPOJPHDGDBG.Remove(item3);
		}
	}

	public GEDOJPFMCMG FCEHIPINJJN(long BJHIGAPDGBP)
	{
		if (Unique.OJIMMBOMDAN(BJHIGAPDGBP) == FEEBKCEFLHH.eGod)
		{
			return AADBNGBKGGD;
		}
		LAGCEJFJMCP.TryGetValue(BJHIGAPDGBP, out var value);
		return value;
	}

	public void MKHHAIJJNNG(StageSide ECPLMNIMDGH, List<GEDOJPFMCMG> PLDNADKNAIA, bool BLPBOJNOLBM = false, int PFNPEEJGDCC = 0)
	{
		if (BLPBOJNOLBM)
		{
			PLDNADKNAIA.Clear();
		}
		StageSide stageSide = FEIGEFKHBMM.GIDOKNDIBFL(ECPLMNIMDGH);
		foreach (KeyValuePair<long, GEDOJPFMCMG> item in DBCBNICAPOI)
		{
			GEDOJPFMCMG value = item.Value;
			if (value.HPMLIOLJFFH != StageSide.NAN && (value.HPMLIOLJFFH & stageSide) == value.HPMLIOLJFFH && EIDNMJOFNFF.IJPKLOCIJMI(value) && value.BNFMIPDHKBK == PFNPEEJGDCC)
			{
				PLDNADKNAIA.Add(value);
			}
		}
		foreach (BALGKLDJEIK value2 in PKNJPFPMGJM.Values)
		{
			if (value2.HPMLIOLJFFH != StageSide.NAN && (value2.HPMLIOLJFFH & stageSide) == value2.HPMLIOLJFFH && EIDNMJOFNFF.IJPKLOCIJMI(value2) && value2.BNFMIPDHKBK == PFNPEEJGDCC)
			{
				PLDNADKNAIA.Add(value2);
			}
		}
	}

	public bool LHLBGHPDBGC(GEDOJPFMCMG LHNLBNABPBD)
	{
		if (LHNLBNABPBD.LHDLJFHBFHA.Type == 11 && LHNLBNABPBD.HPMLIOLJFFH == Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.LEADNIFHFPD.PLPMIMIMGCB && LHNLBNABPBD is MJDGGFCLNLM mJDGGFCLNLM && mJDGGFCLNLM.LCJGEJKPIFD.FCNEJPPLACJ == 1)
		{
			return true;
		}
		return false;
	}

	public void AAMGLDOEBCH(StageSide ECPLMNIMDGH, List<JGLEJONPJJG> PLDNADKNAIA, bool IFPHGNFPGHP, bool BEGDDDMAHEJ = true)
	{
		if (BEGDDDMAHEJ)
		{
			PLDNADKNAIA.Clear();
		}
		ECPLMNIMDGH = (IFPHGNFPGHP ? FEIGEFKHBMM.HJFNNPONCIM(ECPLMNIMDGH) : FEIGEFKHBMM.GIDOKNDIBFL(ECPLMNIMDGH));
		foreach (KeyValuePair<long, BALGKLDJEIK> item in PKNJPFPMGJM)
		{
			if ((item.Value.HPMLIOLJFFH & ECPLMNIMDGH) == item.Value.HPMLIOLJFFH && item.Value.HPMLIOLJFFH != StageSide.NAN && item.Value.ABNKINHJJGO)
			{
				PLDNADKNAIA.Add(item.Value);
			}
		}
	}

	public void ADCIAMBGADF(int DONIJOKCEHD, bool DHKDDPFFMFE)
	{
		if (!PDNLDPAIDCB.TryGetValue(DONIJOKCEHD, out var value))
		{
			return;
		}
		foreach (long item in value)
		{
			HCMEGELGGDA hCMEGELGGDA = EPNMLFLMPJF(item);
			if (hCMEGELGGDA != null)
			{
				hCMEGELGGDA.OPBFJDLPIAP = DHKDDPFFMFE;
			}
		}
	}

	public void NCHBKNDCIJG(int DONIJOKCEHD, IReadOnlyList<int> GOPMKHOEIKO, int MFCKKAOJNPK)
	{
		if (!HNFIPCNGAMA.ContainsKey(DONIJOKCEHD))
		{
			HNFIPCNGAMA.Add(DONIJOKCEHD, global::CBJBMMNFNCJ<List<int>>.BPNNBLKPKGL());
		}
		foreach (int item in GOPMKHOEIKO)
		{
			HNFIPCNGAMA.get_Item(DONIJOKCEHD).Add(item);
		}
		IFBKALBOBOJ.set_Item(DONIJOKCEHD, MFCKKAOJNPK);
		IOOLDHJGPEH.set_Item(DONIJOKCEHD, MFCKKAOJNPK);
	}

	public IReadOnlyList<HCMEGELGGDA> IJELEMFGGKK()
	{
		return CNLAJKMAGEP;
	}

	public void JNHMOGMKKKL(int DONIJOKCEHD, bool DNLMCEGNIKP)
	{
		if (!EBPEOPGPBBI.Contains(DONIJOKCEHD))
		{
			if (DNLMCEGNIKP)
			{
				EBPEOPGPBBI.Add(DONIJOKCEHD);
			}
		}
		else if (!DNLMCEGNIKP)
		{
			EBPEOPGPBBI.Remove(DONIJOKCEHD);
		}
	}

	public void IEPGILMFPDJ(List<JGLEJONPJJG> AJBPPECDDKG, bool BEGDDDMAHEJ = true)
	{
		if (BEGDDDMAHEJ)
		{
			AJBPPECDDKG.Clear();
		}
		foreach (KeyValuePair<long, BALGKLDJEIK> item in PKNJPFPMGJM)
		{
			AJBPPECDDKG.Add(item.Value);
		}
	}

	public HDNNIADDKFP JOJMBLJNNMO(long MGCHOMNCHKJ)
	{
		FMPJEDHAGKD.TryGetValue(MGCHOMNCHKJ, out var value);
		return value;
	}

	private void NBEFJDCLNJB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!(DKMPBDOFJNA.PGLIFEADPLM is HCMEGELGGDA hCMEGELGGDA))
		{
			return;
		}
		if (hCMEGELGGDA.PAOLMDNGNAM)
		{
			if (hCMEGELGGDA.LADOMFNPHAO)
			{
				HOJCHHAOMME(hCMEGELGGDA);
				EPOJPHDGDBG.Remove(hCMEGELGGDA.GPNEDNDNELJ);
			}
		}
		else
		{
			EPOJPHDGDBG.Add(hCMEGELGGDA.GPNEDNDNELJ);
		}
	}

	private void HJOMJBKODMC()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(609u, NBEFJDCLNJB);
		Singleton<MessageSystemEx>.Instance.AddListener(25u, LKBLNBOGICP);
		Singleton<MessageSystemEx>.Instance.AddListener(101218u, HLMPIKBBPFL);
	}

	public void APFGDAHGAMK(long MGCHOMNCHKJ, List<BALGKLDJEIK> GKHEMOPCDKO)
	{
		if (GKHEMOPCDKO == null)
		{
			return;
		}
		foreach (KeyValuePair<long, BALGKLDJEIK> item in PKNJPFPMGJM)
		{
			HCMEGELGGDA hCMEGELGGDA = item.Value.CAHMGKCBHIH;
			if (hCMEGELGGDA != null && hCMEGELGGDA.GPNEDNDNELJ == MGCHOMNCHKJ)
			{
				GKHEMOPCDKO.Add(item.Value);
			}
		}
	}

	public HCMEGELGGDA MGCCHLCECLO()
	{
		return AADBNGBKGGD;
	}

	public void DMNHMEGEPBE(OAPGPFCGHPA BNNFONMDHPI, KIEPBCEDBIC FPGEFLMBLHH)
	{
		BNNFONMDHPI.DPFICIBAILK(FPGEFLMBLHH);
		KJJKAGPJBLG(BNNFONMDHPI, FPGEFLMBLHH);
	}

	public void HGCILAMAFNC(HGDAPNHKOBM FMMAKAFCODO, GameObject FPGEFLMBLHH, int NGCGOAEMBAC = 0)
	{
		CIANMMCMAFI().DPIPIJINEBF(FMMAKAFCODO, FPGEFLMBLHH, NGCGOAEMBAC);
	}

	public void EDLIOCMFPAN(EFCJHBOIIBF HLKMHNICBFH)
	{
		BIGJNAILOBD bIGJNAILOBD = JPOPHDOMOIH(HLKMHNICBFH.GPNEDNDNELJ);
		if (bIGJNAILOBD == null)
		{
			return;
		}
		if (bIGJNAILOBD.LADOMFNPHAO)
		{
			Debug.LogError($"尝试销毁一个已经销毁的交互物{HLKMHNICBFH.GPNEDNDNELJ}");
			return;
		}
		PEIMNEINELE.DBKDFKOEEIF.SendMessage(673u, bIGJNAILOBD.BHHDFGNPJGE.GPNEDNDNELJ, false);
		bIGJNAILOBD.BGEOHDGJPOC();
		if (bIGJNAILOBD.LPKHEECLCMA == LPKHEECLCMA.Evacuate)
		{
			Singleton<AHNCODGNMBN>.Instance.KFMIDGNPAFJ(bIGJNAILOBD.MGGGMPEFDMF);
		}
	}

	public JGLEJONPJJG OEMFNGFDJBO(long LGFOEJMHBII)
	{
		if (LAGCEJFJMCP.TryGetValue(LGFOEJMHBII, out var value) && value is OAPGPFCGHPA oAPGPFCGHPA)
		{
			return oAPGPFCGHPA.MJKGBIBNEHC;
		}
		return null;
	}

	public BIGJNAILOBD JPOPHDOMOIH(long IHCHOJFOAAJ)
	{
		DFAFDNLMAHN.TryGetValue(IHCHOJFOAAJ, out var value);
		return value;
	}

	public OAPGPFCGHPA NGGGDIOCAND(KEODDBIBANI AELKCIIBIFL, JLHMKBPLDGB NMMILDIJDLE)
	{
		OAPGPFCGHPA oAPGPFCGHPA = new OAPGPFCGHPA(PEIMNEINELE, NMMILDIJDLE, AELKCIIBIFL, FEEBKCEFLHH.eBodyPart);
		LAGCEJFJMCP.Add(oAPGPFCGHPA.GPNEDNDNELJ, oAPGPFCGHPA);
		LNGBBDDIHDE(oAPGPFCGHPA);
		DBCBNICAPOI.Add(oAPGPFCGHPA.GPNEDNDNELJ, oAPGPFCGHPA);
		return oAPGPFCGHPA;
	}

	private JLHMKBPLDGB IHGDJDCOEEJ(CDGIGKCKBGD AELKCIIBIFL, bool BIAMBAMOOMC)
	{
		long num = AELKCIIBIFL.JEIHABHDHOH.EMELMHEJHPF.GPNEDNDNELJ;
		uint num2 = AELKCIIBIFL.JEIHABHDHOH.EMELMHEJHPF.JEPIDDBKLIN;
		MODJOHAABAE dataById = LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(AELKCIIBIFL.JEIHABHDHOH.EMELMHEJHPF.FDGBMNHFJAL);
		if (PEIMNEINELE.PHOLBPNDNGM.EKJDFKIAJEG(num2, (uint)dataById.FMECABGLBPH, num))
		{
			Debug.LogError($"出生格已经被占用 id = {num} gridID = {num2} occupy_size = {dataById.FMECABGLBPH}");
			return null;
		}
		JLHMKBPLDGB jLHMKBPLDGB = new JLHMKBPLDGB(PEIMNEINELE, AELKCIIBIFL, FEEBKCEFLHH.eMultiPartRole);
		DBCBNICAPOI.Add(jLHMKBPLDGB.GPNEDNDNELJ, jLHMKBPLDGB);
		LAGCEJFJMCP.Add(jLHMKBPLDGB.GPNEDNDNELJ, jLHMKBPLDGB);
		LNGBBDDIHDE(jLHMKBPLDGB);
		GDNEMFGAHJN(jLHMKBPLDGB);
		IDNJPKGMLHF(jLHMKBPLDGB);
		if (!BIAMBAMOOMC)
		{
			PEIMNEINELE.DBKDFKOEEIF.SendMessage(1u, jLHMKBPLDGB);
		}
		return jLHMKBPLDGB;
	}

	public void ILNCDBKKCJG(OHMJJOBIMHE KJLDMPIDMEC, GameObject FPGEFLMBLHH, int NGCGOAEMBAC = 0)
	{
		CIANMMCMAFI().ILNCDBKKCJG(KJLDMPIDMEC, FPGEFLMBLHH, NGCGOAEMBAC);
	}

	public bool PLPLEMJALKB(uint ADGAEJOCILH, GEDOJPFMCMG MNIKBCJKIHK)
	{
		PEIMNEINELE.PHOLBPNDNGM.NJJPKLDFENA(ADGAEJOCILH, BFIGFLGGDOP);
		if (BFIGFLGGDOP.Count > 0)
		{
			foreach (long item in BFIGFLGGDOP)
			{
				if (JPOPHDOMOIH(item).CLMPJEPLJNH(MNIKBCJKIHK))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool DKOOOFFBLHD(long DCNHEFKLNCJ, long FBHOCIBOBCG)
	{
		GEDOJPFMCMG gEDOJPFMCMG = FCEHIPINJJN(DCNHEFKLNCJ);
		GEDOJPFMCMG gEDOJPFMCMG2 = FCEHIPINJJN(FBHOCIBOBCG);
		long num = ((!(gEDOJPFMCMG is OAPGPFCGHPA oAPGPFCGHPA)) ? gEDOJPFMCMG.GPNEDNDNELJ : oAPGPFCGHPA.HAGCIPIKHFH);
		long num2 = ((!(gEDOJPFMCMG2 is OAPGPFCGHPA oAPGPFCGHPA2)) ? gEDOJPFMCMG2.GPNEDNDNELJ : oAPGPFCGHPA2.HAGCIPIKHFH);
		return num == num2;
	}

	public void GONJNGLOBJL(StageSide ECPLMNIMDGH, List<JGLEJONPJJG> PLDNADKNAIA, bool BEGDDDMAHEJ = true)
	{
		if (BEGDDDMAHEJ)
		{
			PLDNADKNAIA.Clear();
		}
		foreach (KeyValuePair<long, GEDOJPFMCMG> item in LAGCEJFJMCP)
		{
			JGLEJONPJJG value;
			if ((value = item.Value) != null && (value.HPMLIOLJFFH & ECPLMNIMDGH) == value.HPMLIOLJFFH && value.HPMLIOLJFFH != StageSide.NAN)
			{
				PLDNADKNAIA.Add(value);
			}
		}
	}

	public IReadOnlyList<GEDOJPFMCMG> HPKLPFJDIEB(int PFNPEEJGDCC)
	{
		if (PFNPEEJGDCC < 0 || PFNPEEJGDCC >= MIPFEAGOMMP.Count)
		{
			return Array.Empty<GEDOJPFMCMG>();
		}
		return MIPFEAGOMMP.get_Item(PFNPEEJGDCC);
	}

	public OIHCGDHOFOO EIMLLCAOAHO(CLIPCMHDIHF AELKCIIBIFL, bool BIAMBAMOOMC = false)
	{
		OIHCGDHOFOO oIHCGDHOFOO = new OIHCGDHOFOO(PEIMNEINELE, AELKCIIBIFL, FEEBKCEFLHH.eMirage);
		LAGCEJFJMCP.Add(oIHCGDHOFOO.GPNEDNDNELJ, oIHCGDHOFOO);
		LNGBBDDIHDE(oIHCGDHOFOO);
		DBCBNICAPOI.Add(oIHCGDHOFOO.GPNEDNDNELJ, oIHCGDHOFOO);
		JEMOHMDKCNI jEMOHMDKCNI = BDNGFNALJDF(oIHCGDHOFOO, oIHCGDHOFOO.KJHHMPMPNLN);
		if (jEMOHMDKCNI != null)
		{
			NJHIKBONBEH(oIHCGDHOFOO, jEMOHMDKCNI);
			if (ODNEHKIEDOM.MMDNBGAFCCE(oIHCGDHOFOO.HPMLIOLJFFH, oIHCGDHOFOO.BHHDFGNPJGE, out var KJHBGFCCFCE))
			{
				jEMOHMDKCNI.KEDKDBNFCJF = KJHBGFCCFCE;
			}
		}
		oIHCGDHOFOO.KGOMPKAFNJO();
		jEMOHMDKCNI?.ONFJGNOANJG(FPKLPEEMKJP.FIGJFNGFKKN(oIHCGDHOFOO));
		if (!BIAMBAMOOMC)
		{
			PEIMNEINELE.DBKDFKOEEIF.SendMessage(1u, oIHCGDHOFOO);
			oIHCGDHOFOO.IILFOCDAFBK();
		}
		return oIHCGDHOFOO;
	}

	public bool FKNNEIIHFDK(GameObject FPGEFLMBLHH, HGMCBKNLAEM EGPCDADEGAM, out CMHOPOPCEID JFAPFGPBLIB)
	{
		if (null == FPGEFLMBLHH)
		{
			JFAPFGPBLIB = null;
			return false;
		}
		if (EGPCDADEGAM == null)
		{
			JFAPFGPBLIB = null;
			return false;
		}
		if (EGPCDADEGAM.HOHEFNPLCLH == 0)
		{
			JFAPFGPBLIB = null;
			return false;
		}
		return CIANMMCMAFI().NLMNDOAKOCN(FPGEFLMBLHH, out JFAPFGPBLIB);
	}

	public void CBALHGAKCHN(NCNLJOAEJGK AHPBDLGGLLM, List<BALGKLDJEIK> PLDNADKNAIA)
	{
		if (AHPBDLGGLLM == null || PLDNADKNAIA == null)
		{
			return;
		}
		PLDNADKNAIA.Clear();
		uint num = AHPBDLGGLLM.GPNEDNDNELJ;
		foreach (KeyValuePair<long, BALGKLDJEIK> item in PKNJPFPMGJM)
		{
			BALGKLDJEIK value = item.Value;
			if (value.BHHDFGNPJGE.GPNEDNDNELJ == num)
			{
				PLDNADKNAIA.Add(value);
			}
		}
	}

	public HCMEGELGGDA NGHBNNADNFB(OFHBGHGAILP AELKCIIBIFL)
	{
		HCMEGELGGDA hCMEGELGGDA = DOKAJNMPDIK(AELKCIIBIFL, BIAMBAMOOMC: false);
		if (!hCMEGELGGDA.CPBHCKIFHKK)
		{
			if (PEIMNEINELE.LEADNIFHFPD.PLPMIMIMGCB != hCMEGELGGDA.HPMLIOLJFFH || Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.OPHCNFHPCBI.DBDDOHAJMDM == 0)
			{
				if (Singleton<HAMNFKMOPPG>.Instance.JJDAJHBKBIB.TryGetValue(hCMEGELGGDA.BHHDFGNPJGE.GPNEDNDNELJ, out var value) && hCMEGELGGDA.MPFHIJHNEIP == value.MPFHIJHNEIP)
				{
					hCMEGELGGDA.JILALONNJLE.BMPKMJAHGJB = value.BEGGJMADLDC;
					hCMEGELGGDA.JILALONNJLE.KEDKDBNFCJF = value.KEDKDBNFCJF;
					value.LOAFBMMCJOG.KCCFLHAEGFG(((GameObject)hCMEGELGGDA.JILALONNJLE.JLJJLHALGAD).GetComponent<Animator>());
					hCMEGELGGDA.NHPOFICHDFB(value.ONNELPALJIH);
				}
				else
				{
					hCMEGELGGDA.IILFOCDAFBK();
				}
				JIOPDPDJLNI.GDHNBHAKEJD((GameObject)hCMEGELGGDA.AEMIODFJKKJ.JLJJLHALGAD);
			}
			else if (PEIMNEINELE.LEADNIFHFPD.PLPMIMIMGCB == hCMEGELGGDA.HPMLIOLJFFH && Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.OPHCNFHPCBI.DBDDOHAJMDM != 0)
			{
				hCMEGELGGDA.JEMOHMDKCNI.OGBAHCALEMB = true;
			}
		}
		return hCMEGELGGDA;
	}

	private void LNGBBDDIHDE(GEDOJPFMCMG LHNLBNABPBD)
	{
		int num = LHNLBNABPBD.BNFMIPDHKBK;
		for (int i = 0; i <= num; i++)
		{
			if (MIPFEAGOMMP.Count == i)
			{
				MIPFEAGOMMP.Add(new List<GEDOJPFMCMG>());
			}
		}
		MIPFEAGOMMP.get_Item(num).Add(LHNLBNABPBD);
	}

	public HCMEGELGGDA NDKHEIJFOGF(StageSide JHFANBOIACB)
	{
		foreach (KeyValuePair<long, GEDOJPFMCMG> item in DBCBNICAPOI)
		{
			if (item.Value is HCMEGELGGDA hCMEGELGGDA && hCMEGELGGDA.HPMLIOLJFFH == JHFANBOIACB)
			{
				return hCMEGELGGDA;
			}
		}
		return null;
	}

	public void HGABHEBAFOH(List<NCNLJOAEJGK> CJGGMGEDAPJ, int LBKOPCBBEBP = 0)
	{
		CJGGMGEDAPJ.Clear();
		List<NCNLJOAEJGK> list = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		if (EBPEOPGPBBI == null || EBPEOPGPBBI.Count == 0)
		{
			return;
		}
		HCMEGELGGDA hCMEGELGGDA = EPNMLFLMPJF(LBKOPCBBEBP);
		PJMCJFAEDFP pJMCJFAEDFP = null;
		if (LBKOPCBBEBP != 0 && hCMEGELGGDA != null && hCMEGELGGDA is MJDGGFCLNLM { OPBFJDLPIAP: not false })
		{
			pJMCJFAEDFP = PEIMNEINELE.JINMJKMEGOE.HEKPCLACADD(hCMEGELGGDA);
			foreach (long item in NHDJJBNMKBM(LHICNPPAMEJ(LBKOPCBBEBP)))
			{
				HCMEGELGGDA hCMEGELGGDA2 = EPNMLFLMPJF(item);
				if (hCMEGELGGDA2 != null && hCMEGELGGDA2 is MJDGGFCLNLM mJDGGFCLNLM2)
				{
					list.Clear();
					OEOECJDKKGM.HAFGBIKODGH(pJMCJFAEDFP, hCMEGELGGDA2.BHHDFGNPJGE, list, mJDGGFCLNLM2.LCDEHPKFBKJ);
					CIIBAHIJMGI(CJGGMGEDAPJ, list);
				}
			}
		}
		else
		{
			foreach (int item2 in EBPEOPGPBBI)
			{
				IReadOnlyList<long> readOnlyList = NHDJJBNMKBM(item2);
				if (readOnlyList.Count == 0)
				{
					continue;
				}
				foreach (long item3 in readOnlyList)
				{
					HCMEGELGGDA hCMEGELGGDA3 = EPNMLFLMPJF(item3);
					if (hCMEGELGGDA3 == null)
					{
						continue;
					}
					if (pJMCJFAEDFP == null)
					{
						pJMCJFAEDFP = PEIMNEINELE.JINMJKMEGOE.HEKPCLACADD(hCMEGELGGDA3);
					}
					if (hCMEGELGGDA3 is MJDGGFCLNLM mJDGGFCLNLM3)
					{
						if (mJDGGFCLNLM3.LCJGEJKPIFD.DKCGHDHPHEI != 1 && LBKOPCBBEBP == mJDGGFCLNLM3.GPNEDNDNELJ)
						{
							list.Clear();
							OEOECJDKKGM.HAFGBIKODGH(pJMCJFAEDFP, hCMEGELGGDA3.BHHDFGNPJGE, list, mJDGGFCLNLM3.LCDEHPKFBKJ);
							CIIBAHIJMGI(CJGGMGEDAPJ, list);
						}
						else if (mJDGGFCLNLM3.LCJGEJKPIFD.DKCGHDHPHEI == 1)
						{
							list.Clear();
							OEOECJDKKGM.HAFGBIKODGH(pJMCJFAEDFP, hCMEGELGGDA3.BHHDFGNPJGE, list, mJDGGFCLNLM3.LCDEHPKFBKJ);
							CIIBAHIJMGI(CJGGMGEDAPJ, list);
						}
					}
				}
			}
		}
		global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(list);
	}

	public GEDOJPFMCMG JLMABJHLONF(StageSide ECPLMNIMDGH)
	{
		foreach (KeyValuePair<long, GEDOJPFMCMG> item in DBCBNICAPOI)
		{
			GEDOJPFMCMG value = item.Value;
			if (value.HPMLIOLJFFH == ECPLMNIMDGH && value.GFBBPOKJGNF == GFBBPOKJGNF.kAlive && value.OHAAPMNAEPF && !LHLBGHPDBGC(value))
			{
				return value;
			}
		}
		return null;
	}

	private void MNNIFMGMAJC(GEDOJPFMCMG DJKCIMOBOCM)
	{
		GameObject gameObject = DJKCIMOBOCM.AEMIODFJKKJ?.JLJJLHALGAD as GameObject;
		if (gameObject == null)
		{
			return;
		}
		if (gameObject != null && CBFBIKFADHI.ContainsKey(gameObject))
		{
			CBFBIKFADHI.Remove(gameObject);
		}
		Collider[] array = DJKCIMOBOCM.AEMIODFJKKJ.DFGEHJCBKOF<Collider>();
		foreach (Collider collider in array)
		{
			if (DOBOFBBJJEI.ContainsKey(collider.gameObject))
			{
				DOBOFBBJJEI.Remove(collider.gameObject);
			}
		}
	}

	public void LCPNOHINCNO(BIGJNAILOBD IOJPEFJHEJM)
	{
		if (IOJPEFJHEJM.LPKHEECLCMA == LPKHEECLCMA.Evacuate)
		{
			Singleton<AHNCODGNMBN>.Instance.JCMDPKPDDDO(IOJPEFJHEJM);
		}
		else
		{
			string text = IOJPEFJHEJM.KGCABGMIPPL;
			if (IOJPEFJHEJM.AEMIODFJKKJ is GICFPANANOC gICFPANANOC)
			{
				if (string.Equals(text, gICFPANANOC.KGCABGMIPPL))
				{
					return;
				}
				CDIBCFOEMCA(gICFPANANOC.KGCABGMIPPL, gICFPANANOC.JLJJLHALGAD as GameObject, NPAPDIMPIKI: true);
			}
			if (!IOJPEFJHEJM.LADOMFNPHAO)
			{
				GICFPANANOC gICFPANANOC2 = new GICFPANANOC(text, IOJPEFJHEJM.GPNEDNDNELJ);
				GameObject gameObject = KMELIOFCLEM(text);
				gameObject.transform.SetParent(BOANEGHBOGO);
				gICFPANANOC2.LPGHBBNLIFA(KLFLCLAAAAC.eInteraction, gameObject);
				IOJPEFJHEJM.DPFICIBAILK(gICFPANANOC2);
				IOJPEFJHEJM.JMOAPFNJHJH();
				gICFPANANOC2.KEDKDBNFCJF = Quaternion.Euler(0f, IOJPEFJHEJM.IIBKEHMAMBA, 0f) * Vector3.forward;
			}
		}
		IOJPEFJHEJM.GEPPEOIPPOH(IOJPEFJHEJM.KCOENLDPDOC);
		IOJPEFJHEJM.PMOIEOFPAAJ(IOJPEFJHEJM.BGMELEHLILO);
	}

	private void DNOKEFJFPGD(long FDJILAAJAHE, JEMOHMDKCNI IPNOBKJIFPP, int MOOIAKONNFG, Transform NMMILDIJDLE, bool NGBDPOEPMGK, bool OIKBOGPMPMI = false, int CLNHKOKMOEG = 1)
	{
		PBEFGPNHLJK CS_0024_003C_003E8__locals31 = new PBEFGPNHLJK();
		CS_0024_003C_003E8__locals31.roleID = FDJILAAJAHE;
		CS_0024_003C_003E8__locals31.isFromPlayRole = OIKBOGPMPMI;
		CS_0024_003C_003E8__locals31.modelRole = IPNOBKJIFPP;
		CS_0024_003C_003E8__locals31._003C_003E4__this = this;
		Unique unique = new Unique(CS_0024_003C_003E8__locals31.roleID);
		string lOFOELMBDBM = CS_0024_003C_003E8__locals31.modelRole.JLJJLHALGAD.name + "_" + unique.BitId + "_" + unique.ID + "_" + (FEEBKCEFLHH)unique.Type/*cast due to constrained. prefix*/;
		if (!NGBDPOEPMGK)
		{
			if (HFKJDPCFELG.TryGetValue(CS_0024_003C_003E8__locals31.roleID, out var value))
			{
				if (value == null)
				{
					value = HIBMDGKDHCL.NDKNCMHFEBN(lOFOELMBDBM);
					NKPCJIMOOLG.HCACLDKOOCC($"创建model时在获取root缓存对象时，取到了空的trans，当前cache数量：{HFKJDPCFELG.Count}, 对象ID：{CS_0024_003C_003E8__locals31.roleID}");
				}
				HIBMDGKDHCL.OPEKOIPIKJL(value.transform, CS_0024_003C_003E8__locals31.modelRole);
			}
			else
			{
				GameObject gameObject = HIBMDGKDHCL.NDKNCMHFEBN(lOFOELMBDBM);
				HIBMDGKDHCL.OPEKOIPIKJL(gameObject.transform, CS_0024_003C_003E8__locals31.modelRole, MLMFBAEMDBM: true);
				HFKJDPCFELG.Add(CS_0024_003C_003E8__locals31.roleID, gameObject);
				if (NMMILDIJDLE != null)
				{
					CS_0024_003C_003E8__locals31.modelRole.FDDBKBEGBNL.SetParent(NMMILDIJDLE);
				}
				else
				{
					CS_0024_003C_003E8__locals31.modelRole.FDDBKBEGBNL.SetParent(BOANEGHBOGO);
				}
			}
		}
		else
		{
			HIBMDGKDHCL.OPEKOIPIKJL(HIBMDGKDHCL.NDKNCMHFEBN(lOFOELMBDBM).transform, CS_0024_003C_003E8__locals31.modelRole, MLMFBAEMDBM: true);
			if (NMMILDIJDLE != null)
			{
				CS_0024_003C_003E8__locals31.modelRole.FDDBKBEGBNL.SetParent(NMMILDIJDLE);
			}
			else
			{
				CS_0024_003C_003E8__locals31.modelRole.FDDBKBEGBNL.SetParent(BOANEGHBOGO);
			}
		}
		CS_0024_003C_003E8__locals31.modelRole.IBHLNCGFODE(MOOIAKONNFG);
		CS_0024_003C_003E8__locals31.lodCustomGroup = CS_0024_003C_003E8__locals31.modelRole.MCJFBKBCHEO;
		if (!(null != CS_0024_003C_003E8__locals31.lodCustomGroup))
		{
			return;
		}
		CS_0024_003C_003E8__locals31.lodCustomGroup.MLMEEEDKBPA();
		CS_0024_003C_003E8__locals31.lodCustomGroup.FMIGCLBEFLP(CLNHKOKMOEG, BOGLNCMNGGG: false, EEDDFJCHJJD: true, () =>
		{
			if (CS_0024_003C_003E8__locals31.roleID > 0)
			{
				if (CS_0024_003C_003E8__locals31.isFromPlayRole)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(708u, CS_0024_003C_003E8__locals31.roleID);
				}
				Singleton<INILNBIPACN>.Instance.OMGHFHJLMLE(CS_0024_003C_003E8__locals31.roleID);
				if (CS_0024_003C_003E8__locals31.modelRole is EDAIMMMNBCO eDAIMMMNBCO)
				{
					eDAIMMMNBCO.JMDDNNJMOKK(CS_0024_003C_003E8__locals31.lodCustomGroup.FMCPIGLPNFB());
				}
				CS_0024_003C_003E8__locals31._003C_003E4__this.EPNMLFLMPJF(CS_0024_003C_003E8__locals31.roleID)?.HCGPHEHLPAF();
			}
		});
		CS_0024_003C_003E8__locals31.lodCustomGroup.FOILKELLMPC(CLNHKOKMOEG, EEHMCOEDBDI: false, COCPLDFPOOD: true);
	}

	private uint BMBDHBFKOGL(OOIEGLOIPCN AELKCIIBIFL, out uint BBONDCJHMLM)
	{
		long num = AELKCIIBIFL.OLGAMPAGFCE;
		HCMEGELGGDA hCMEGELGGDA = PEIMNEINELE.DKOAFMOOAJI.EPNMLFLMPJF(num);
		if (hCMEGELGGDA != null)
		{
			BBONDCJHMLM = ((hCMEGELGGDA is IMIPKEGHHMP iMIPKEGHHMP) ? iMIPKEGHHMP.FOIFPEFLIJN.HJAMBANEMFE : 0u);
			return hCMEGELGGDA.FHLLOFEAJDN;
		}
		if (PEIMNEINELE.AHIHNDPHAFC.ICDGOHLHPMB.KHIPMAOJHBP(num, out var HNOBBGPDBPK))
		{
			foreach (GCENHIFKCIF item in HNOBBGPDBPK.IHFKPLBOKOJ())
			{
				GCENHIFKCIF.LOMKAGNKDEP lOMKAGNKDEP = item.BMNIEEOHEIA;
				if (lOMKAGNKDEP == GCENHIFKCIF.LOMKAGNKDEP.PlayerRoleBorn && item.MICOFEJBJJJ.EMELMHEJHPF.GPNEDNDNELJ == num)
				{
					BBONDCJHMLM = item.MICOFEJBJJJ.HJAMBANEMFE;
					return item.MICOFEJBJJJ.FHLLOFEAJDN;
				}
				if (lOMKAGNKDEP == GCENHIFKCIF.LOMKAGNKDEP.EnemyBorn && item.GNGPGLNOPKE.BMNIEEOHEIA == CMDBCCHBLFP.MMKODLMOEAC.NpcFigureRole && item.GNGPGLNOPKE.NCHPJCAHFPK.JEIHABHDHOH.EMELMHEJHPF.GPNEDNDNELJ == num)
				{
					int num2 = item.GNGPGLNOPKE.NCHPJCAHFPK.JEIHABHDHOH.EMELMHEJHPF.FDGBMNHFJAL;
					KIGIFPPMDJM dataById = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(num2);
					BBONDCJHMLM = 0u;
					return dataById.PJMIJMENMEB;
				}
				if (item.BMNIEEOHEIA == GCENHIFKCIF.LOMKAGNKDEP.AddMirageObject && item.DAJFPLCKBGP.EMELMHEJHPF.GPNEDNDNELJ == num)
				{
					long bJHIGAPDGBP = item.DAJFPLCKBGP.AEBGIGLHENM;
					GEDOJPFMCMG gEDOJPFMCMG = PEIMNEINELE.DKOAFMOOAJI.FCEHIPINJJN(bJHIGAPDGBP);
					if (gEDOJPFMCMG != null)
					{
						BBONDCJHMLM = ((gEDOJPFMCMG is IMIPKEGHHMP iMIPKEGHHMP2) ? iMIPKEGHHMP2.FOIFPEFLIJN.HJAMBANEMFE : 0u);
						return gEDOJPFMCMG.FHLLOFEAJDN;
					}
				}
			}
		}
		NKPCJIMOOLG.HCACLDKOOCC($"预加载召唤物时，未找到召唤者。召唤物id（battle_summoned表）：{AELKCIIBIFL.EMELMHEJHPF.FDGBMNHFJAL}");
		BBONDCJHMLM = 0u;
		return 0u;
	}

	private void KJJKAGPJBLG(GEDOJPFMCMG DJKCIMOBOCM, AEMIODFJKKJ FPGEFLMBLHH)
	{
		GameObject gameObject = FPGEFLMBLHH.JLJJLHALGAD as GameObject;
		if (gameObject != null && !CBFBIKFADHI.ContainsKey(gameObject))
		{
			CBFBIKFADHI.Add(gameObject, DJKCIMOBOCM);
		}
		Collider[] array = FPGEFLMBLHH.DFGEHJCBKOF<Collider>();
		foreach (Collider collider in array)
		{
			if (!DOBOFBBJJEI.ContainsKey(collider.gameObject))
			{
				DOBOFBBJJEI.Add(collider.gameObject, DJKCIMOBOCM);
			}
		}
	}

	public void GNHCPMOBOMB(StageSide ECPLMNIMDGH, List<GEDOJPFMCMG> PLDNADKNAIA, bool BLPBOJNOLBM = false)
	{
		if (BLPBOJNOLBM)
		{
			PLDNADKNAIA.Clear();
		}
		StageSide stageSide = FEIGEFKHBMM.HJFNNPONCIM(ECPLMNIMDGH);
		foreach (KeyValuePair<long, GEDOJPFMCMG> item in DBCBNICAPOI)
		{
			if (item.Value.HPMLIOLJFFH != StageSide.NAN && (item.Value.HPMLIOLJFFH & stageSide) == item.Value.HPMLIOLJFFH)
			{
				PLDNADKNAIA.Add(item.Value);
			}
		}
	}

	public OAPGPFCGHPA DCAENJJHFDA(long LGFOEJMHBII)
	{
		foreach (KeyValuePair<long, GEDOJPFMCMG> item in LAGCEJFJMCP)
		{
			if (item.Value is OAPGPFCGHPA oAPGPFCGHPA && oAPGPFCGHPA.GPNEDNDNELJ == LGFOEJMHBII)
			{
				return oAPGPFCGHPA;
			}
		}
		return null;
	}

	public GEDOJPFMCMG OPBKGIGJJMN(NCNLJOAEJGK JCMPGFFGENB)
	{
		if (JCMPGFFGENB == null)
		{
			return null;
		}
		GEDOJPFMCMG result = null;
		List<GEDOJPFMCMG> list = global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.BPNNBLKPKGL();
		List<uint> list2 = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		foreach (KeyValuePair<long, GEDOJPFMCMG> item in LAGCEJFJMCP)
		{
			list2.Clear();
			PEIMNEINELE.PHOLBPNDNGM.KFJIBPKCDIP(item.Value, list2);
			if (list2.Contains(JCMPGFFGENB.GPNEDNDNELJ))
			{
				list.Add(item.Value);
			}
		}
		if (list.Count > 1)
		{
			foreach (GEDOJPFMCMG item2 in list)
			{
				if (item2.ABNKINHJJGO)
				{
					result = item2;
					break;
				}
			}
		}
		else if (list.Count > 0)
		{
			result = list.get_Item(0);
		}
		global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.ReleaseGlobal(list);
		global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list2);
		return result;
	}

	private void HLMPIKBBPFL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MOCCCNLKKBG mOCCCNLKKBG = PEIMNEINELE.JINMJKMEGOE;
		int pFNPEEJGDCC = PEIMNEINELE.EDFGGBOLIEP.OEOKGIFEJKG;
		if (!mOCCCNLKKBG.BGNEONNDOFN.TryGetValue(PEIMNEINELE.EDFGGBOLIEP.OEOKGIFEJKG, out var value))
		{
			return;
		}
		foreach (KeyValuePair<long, HDNNIADDKFP> item in FMPJEDHAGKD)
		{
			CEINGCIKOHO(item.Value, value, pFNPEEJGDCC);
		}
	}

	private void FEMADGNPLAJ(HCMEGELGGDA IOJPEFJHEJM)
	{
		if (!Singleton<OGNDAJIEOHA>.Instance.CKLEBMNFDDA || PEIMNEINELE.NKGFNBPBCGI<FFLOGEICGNF>().EMJLFHOMIFE.PNMJLDNDKMG > 1 || IOJPEFJHEJM.JEMOHMDKCNI == null)
		{
			return;
		}
		NCNLJOAEJGK nCNLJOAEJGK = PEIMNEINELE.JINMJKMEGOE.CPOBJFOOOEL.NEDKDGICHKI;
		if (nCNLJOAEJGK != null)
		{
			int num = nCNLJOAEJGK.HMAFMFPMMAA - IOJPEFJHEJM.BHHDFGNPJGE.HMAFMFPMMAA;
			int num2 = nCNLJOAEJGK.PDJKLHDPGMC - IOJPEFJHEJM.BHHDFGNPJGE.PDJKLHDPGMC;
			if (num != 0 || num2 != 0)
			{
				Vector3 iMBDBDFDNLH = GLOHNDDICHG.CDEMOFHEOMC(AJOOKCLJMAP.AKDGIOJOCBG(new Vector3(num, 0f, num2)));
				IOJPEFJHEJM.JEMOHMDKCNI.KEDKDBNFCJF = iMBDBDFDNLH;
			}
		}
	}

	public void KAMNDFIFBOF(List<HDNNIADDKFP> FFCDKMPGJAO)
	{
		FFCDKMPGJAO.Clear();
		foreach (KeyValuePair<long, HDNNIADDKFP> item in FMPJEDHAGKD)
		{
			FFCDKMPGJAO.Add(item.Value);
		}
	}

	public void EFPBDGJFKMM(CMDBCCHBLFP JPIPJEJPOFN)
	{
		HCMEGELGGDA hCMEGELGGDA = JPIPJEJPOFN.BMNIEEOHEIA switch
		{
			CMDBCCHBLFP.MMKODLMOEAC.MultiPartRole => IHGDJDCOEEJ(JPIPJEJPOFN.JLHMKBPLDGB, BIAMBAMOOMC: false), 
			CMDBCCHBLFP.MMKODLMOEAC.NpcFigureRole => HPLFLIMMGJE(JPIPJEJPOFN.NCHPJCAHFPK, BIAMBAMOOMC: false), 
			_ => throw new NotImplementedException(), 
		};
		if (hCMEGELGGDA.CPBHCKIFHKK)
		{
			return;
		}
		FHIDFFIPLAC dataById = LKPKEOCIFAI.BCJLNMALBMP.GetDataById(JPIPJEJPOFN.EKNFKEKBCBK, ignoreEmpty: true);
		if (dataById == null || dataById.PEHPKKFOKGN == 0 || dataById.PEHPKKFOKGN == 10 || dataById.LHDBHFGNLEJ == 11)
		{
			if (Singleton<HAMNFKMOPPG>.Instance.JJDAJHBKBIB.TryGetValue(hCMEGELGGDA.BHHDFGNPJGE.GPNEDNDNELJ, out var value) && hCMEGELGGDA.MPFHIJHNEIP == value.MPFHIJHNEIP)
			{
				hCMEGELGGDA.JILALONNJLE.BMPKMJAHGJB = value.BEGGJMADLDC;
				hCMEGELGGDA.JILALONNJLE.KEDKDBNFCJF = value.KEDKDBNFCJF;
				value.LOAFBMMCJOG.KCCFLHAEGFG(((GameObject)hCMEGELGGDA.JILALONNJLE.JLJJLHALGAD).GetComponent<Animator>());
				hCMEGELGGDA.NHPOFICHDFB(value.ONNELPALJIH);
			}
			else
			{
				hCMEGELGGDA.IILFOCDAFBK();
			}
			JIOPDPDJLNI.GDHNBHAKEJD((GameObject)hCMEGELGGDA.AEMIODFJKKJ.JLJJLHALGAD);
		}
		else
		{
			hCMEGELGGDA.JEMOHMDKCNI.OGBAHCALEMB = true;
		}
	}

	public JLHMKBPLDGB NDFAPGOGLKI(long IHCHOJFOAAJ)
	{
		HCMEGELGGDA hCMEGELGGDA = EPNMLFLMPJF(IHCHOJFOAAJ);
		if (hCMEGELGGDA != null)
		{
			if (hCMEGELGGDA is JLHMKBPLDGB result)
			{
				return result;
			}
		}
		else
		{
			OAPGPFCGHPA oAPGPFCGHPA = DCAENJJHFDA(IHCHOJFOAAJ);
			if (oAPGPFCGHPA != null)
			{
				long bJHIGAPDGBP = oAPGPFCGHPA.HAGCIPIKHFH;
				hCMEGELGGDA = EPNMLFLMPJF(bJHIGAPDGBP);
				if (hCMEGELGGDA is JLHMKBPLDGB result2)
				{
					return result2;
				}
			}
		}
		return null;
	}

	public void KOLGOMADMEO()
	{
		foreach (KeyValuePair<long, GEDOJPFMCMG> item in LAGCEJFJMCP)
		{
			if (item.Value is HCMEGELGGDA hCMEGELGGDA)
			{
				hCMEGELGGDA.ICMOFECFKMA();
				hCMEGELGGDA.KOPOLCBDIDH?.KHMJEHGANKH(PEIMNEINELE.CDEGNKBJOIB, PEIMNEINELE.MFHPALHOEEK.PDAELJDCAJG);
			}
		}
		FFLOGEICGNF fFLOGEICGNF = PEIMNEINELE.NKGFNBPBCGI<FFLOGEICGNF>();
		OILMPPCEINN oILMPPCEINN = PEIMNEINELE.NKGFNBPBCGI<OILMPPCEINN>();
		foreach (KeyValuePair<uint, bool> item2 in fFLOGEICGNF.FNNBMONBEJP())
		{
			DNJBEJGCEKM message = new DNJBEJGCEKM(101200u, item2.Value, item2.Key);
			Singleton<MessageSystemEx>.Instance.SendMessage(message);
		}
		foreach (BOOLOCPEPFN item3 in fFLOGEICGNF.JLACLGKNGDE())
		{
			if (item3.BFNMHCFDELN == IFCEHBFCGPK.Create)
			{
				NKNHEHFKCNL dataById = LKPKEOCIFAI.JAMACLKOLKN.GetDataById(item3.BOEJKPDMCBH);
				if (dataById != null && !string.IsNullOrEmpty(dataById.MBMCALCMIOO) && LAGCEJFJMCP.TryGetValue(item3.OLGAMPAGFCE, out var value))
				{
					value.JIBEFBLHGEI(DCNCKLOKFJM: true);
					DCDGFNLILCJ iPGDKGJKDNO = BEBKIADNBIB.CNHKHAPHGND(value.LJBPBDCPGBG(), CJCAPLFODIM.FaceTarget, item3, value.LNEOJBMMHAL(), EEGOHJPONFO: true);
					oILMPPCEINN.PMGDPILBKOB(iPGDKGJKDNO);
				}
			}
		}
	}

	public void PDNNEGPDELJ(StageSide ECPLMNIMDGH, List<GEDOJPFMCMG> PLDNADKNAIA, bool GIPEKEEIOOH, bool HOPEMEIHGEJ = false)
	{
		PLDNADKNAIA.Clear();
		foreach (KeyValuePair<long, GEDOJPFMCMG> item in DBCBNICAPOI)
		{
			if (item.Value != null && item.Value.HPMLIOLJFFH == ECPLMNIMDGH)
			{
				PLDNADKNAIA.Add(item.Value);
			}
		}
		if (GIPEKEEIOOH)
		{
			foreach (KeyValuePair<long, BALGKLDJEIK> item2 in PKNJPFPMGJM)
			{
				if (item2.Value != null && item2.Value.HPMLIOLJFFH == ECPLMNIMDGH)
				{
					PLDNADKNAIA.Add(item2.Value);
				}
			}
		}
		if (!HOPEMEIHGEJ)
		{
			return;
		}
		foreach (KeyValuePair<long, HDNNIADDKFP> item3 in FMPJEDHAGKD)
		{
			if (item3.Value.HPMLIOLJFFH == ECPLMNIMDGH)
			{
				PLDNADKNAIA.Add(item3.Value);
			}
		}
	}

	public void CGEBGDMOMBO()
	{
		AADBNGBKGGD = new AKFJNFHECHA(PEIMNEINELE);
		EDAIMMMNBCO fPGEFLMBLHH = ALNNMLLBAKD(AADBNGBKGGD, AADBNGBKGGD.MPFHIJHNEIP, 0u, AADBNGBKGGD.GOOJKACKHMK, KLFLCLAAAAC.eGun, KBEBLHEANKM.JMFLNCCFENO, BOANEGHBOGO);
		NJHIKBONBEH(AADBNGBKGGD, fPGEFLMBLHH);
		AADBNGBKGGD.KGOMPKAFNJO();
	}

	private void CDIBCFOEMCA(string AIAFJJENNMK, GameObject LLJMDMEOLKJ, bool NPAPDIMPIKI)
	{
		BOHNPEMEPDK.PAGFAABHEIO(AIAFJJENNMK, LLJMDMEOLKJ, NPAPDIMPIKI);
	}

	public void NJHIKBONBEH(HCMEGELGGDA MJCGECFOFLP, JEMOHMDKCNI FPGEFLMBLHH)
	{
		FPGEFLMBLHH.KGKLBBJNEKO?.FELIHKPDNBG(FPGEFLMBLHH.CIENNEBFEHB.GCPANNOOBDF && PAAEHHFIMHH);
		MJCGECFOFLP.DPFICIBAILK(FPGEFLMBLHH);
		KJJKAGPJBLG(MJCGECFOFLP, FPGEFLMBLHH);
	}

	public LLFPNOOFPJE DGAMOHFHBEJ(long FDJILAAJAHE)
	{
		return EPNMLFLMPJF(FDJILAAJAHE);
	}

	public void HBFHFLNPJLO(StageSide ECPLMNIMDGH, List<GEDOJPFMCMG> PLDNADKNAIA, bool BLPBOJNOLBM = false)
	{
		if (BLPBOJNOLBM)
		{
			PLDNADKNAIA.Clear();
		}
		StageSide stageSide = FEIGEFKHBMM.GIDOKNDIBFL(ECPLMNIMDGH);
		foreach (KeyValuePair<long, BALGKLDJEIK> item in PKNJPFPMGJM)
		{
			if (item.Value.HPMLIOLJFFH != StageSide.NAN && (item.Value.HPMLIOLJFFH & stageSide) == item.Value.HPMLIOLJFFH)
			{
				PLDNADKNAIA.Add(item.Value);
			}
		}
	}

	public void Update()
	{
		foreach (KeyValuePair<long, GEDOJPFMCMG> item in LAGCEJFJMCP)
		{
			item.Value.Update();
		}
		foreach (KeyValuePair<long, BIGJNAILOBD> item2 in DFAFDNLMAHN)
		{
			item2.Value.Update();
		}
		FPKLPEEMKJP.Update();
		for (int num = CLDDOOJCDMC.Count - 1; num >= 0; num--)
		{
			EBKPCIFJNPL eBKPCIFJNPL = CLDDOOJCDMC.get_Item(num);
			if (eBKPCIFJNPL.IKLFKFEDDOF())
			{
				HCMEGELGGDA hCMEGELGGDA = eBKPCIFJNPL.HCMEGELGGDA;
				if (hCMEGELGGDA != null)
				{
					if (!(hCMEGELGGDA is MJDGGFCLNLM mJDGGFCLNLM))
					{
						if (!(hCMEGELGGDA is IMIPKEGHHMP iMIPKEGHHMP))
						{
							if (hCMEGELGGDA is BALGKLDJEIK bALGKLDJEIK)
							{
								BALGKLDJEIK iOJPEFJHEJM = bALGKLDJEIK;
								FNGKINFAFKG(iOJPEFJHEJM);
							}
						}
						else
						{
							IMIPKEGHHMP iOJPEFJHEJM2 = iMIPKEGHHMP;
							LFMMCNJHHEK(iOJPEFJHEJM2);
						}
					}
					else
					{
						MJDGGFCLNLM mJDGGFCLNLM2 = mJDGGFCLNLM;
						POGKEMFKGDD(mJDGGFCLNLM2);
						if (mJDGGFCLNLM2.LHDLJFHBFHA.Type != 11)
						{
							FEMADGNPLAJ(mJDGGFCLNLM2);
						}
					}
				}
				CLDDOOJCDMC.RemoveAt(num);
				eBKPCIFJNPL.HCMEGELGGDA.HCPJFJCKLDC();
			}
		}
	}

	public void KIFNFHFHAHE()
	{
		HHJMIOFNAOC dataById = LKPKEOCIFAI.EKAILJAPOFG.GetDataById(Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.DABMILPHGHA);
		if (dataById.ODPJICIGGMP.Length == 0 || (dataById.ODPJICIGGMP.Length == 1 && dataById.ODPJICIGGMP[0] == 0))
		{
			GOKNJPFNADH = true;
			return;
		}
		foreach (uint item2 in dataById.ODPJICIGGMP)
		{
			HAGAKAADOFL dataById2 = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(item2);
			OOEDOMCFFAM dataById3;
			if (dataById2.NFNNCOGKONI != 0)
			{
				dataById3 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(dataById2.NFNNCOGKONI);
			}
			else
			{
				PCODPEIDJAH dataById4 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(dataById2.PLGPDIPMBIF);
				dataById3 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(dataById4.LOOJIMMPAKK);
			}
			uint num = dataById3.DHHOFLAJEIH;
			uint cAPNJJLGAAK = dataById2.FBCJAAKEGHB;
			List<uint> eKMJMNDJLJF = dataById2.JGFJALEAGJM.ToList();
			HGMCBKNLAEM hGMCBKNLAEM = null;
			hGMCBKNLAEM = new HGMCBKNLAEM(cAPNJJLGAAK, eKMJMNDJLJF);
			HBNAENDIDKG fMMAKAFCODO = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(num).HBEGGIDJPLC;
			KAJALKHNKII item = KCDMJEEBMIH(fMMAKAFCODO, dataById2.GEHDGIPELJC, hGMCBKNLAEM, JMNBIJHEIBM, null);
			OLLGOGIAKFC++;
			KACPNBOMLMA.Add(item);
		}
	}

	public JMNMNJJIMJF CIANMMCMAFI()
	{
		return JDEMIHPEIPF;
	}

	[EGCLIHFPAFF]
	public void Init(INNEPKDCCGK LBAGFFMFJLC)
	{
		PEIMNEINELE = LBAGFFMFJLC as MLGCBFDMNPA;
		BOHNPEMEPDK = new global::MJMEAMOOOIG<string>(Singleton<AHLDGDCHIPA>.Instance);
		JDEMIHPEIPF = LBAGFFMFJLC.NKGFNBPBCGI<JMNMNJJIMJF>();
		FPKLPEEMKJP.LPGHBBNLIFA();
		BOANEGHBOGO = new GameObject("ModelRoleRoot").transform;
		KPJIBHDAFEJ = new GameObject("IKRoot").transform;
		OBMLHAKFKBF = new GameObject("TimelineRoot").transform;
		Singleton<BPKKMBMFOFD>.Instance.BLEGNBKGDFL();
		BOANEGHBOGO.position = Vector3.zero;
		GameObject gameObject = GameObject.Find("GrassInstanceRendering");
		MLOGJMAEHBN = gameObject != null;
		HJOMJBKODMC();
	}

	public int AACGCENCIHM(int DONIJOKCEHD)
	{
		if (IOOLDHJGPEH.TryGetValue(DONIJOKCEHD, out var value))
		{
			return value;
		}
		return 0;
	}

	public GEDOJPFMCMG MMMLBHMKOMN(GameObject BPNAMLNEDMJ)
	{
		if (CBFBIKFADHI.TryGetValue(BPNAMLNEDMJ, out var value))
		{
			return value;
		}
		return null;
	}

	private void ILDJPOBDBON()
	{
		foreach (KeyValuePair<long, GEDOJPFMCMG> item in LAGCEJFJMCP)
		{
			if (!(item.Value.AEMIODFJKKJ is JEMOHMDKCNI jEMOHMDKCNI))
			{
				continue;
			}
			if (item.Value is HCMEGELGGDA hCMEGELGGDA)
			{
				hCMEGELGGDA.MDDPIDOJCKF();
			}
			if (jEMOHMDKCNI is HCHPLKAFICM hCHPLKAFICM)
			{
				foreach (KIEPBCEDBIC item2 in hCHPLKAFICM.OGOPPAIMJID)
				{
					foreach (OMHLKPAOINB item3 in item2.JKJKJEOGMCO)
					{
						item3.ACCGEHLMDBC();
						HGCILAMAFNC(item3?.CIENNEBFEHB, item3?.JLJJLHALGAD as GameObject);
					}
				}
			}
			jEMOHMDKCNI.ACCGEHLMDBC();
			ILNCDBKKCJG(jEMOHMDKCNI.OHMJJOBIMHE, jEMOHMDKCNI.JLJJLHALGAD as GameObject);
			foreach (OMHLKPAOINB item4 in jEMOHMDKCNI.JKJKJEOGMCO)
			{
				HGCILAMAFNC(item4.CIENNEBFEHB, item4.JLJJLHALGAD as GameObject);
			}
		}
		foreach (KeyValuePair<long, BIGJNAILOBD> item5 in DFAFDNLMAHN)
		{
			if (item5.Value.AEMIODFJKKJ is GICFPANANOC gICFPANANOC)
			{
				CDIBCFOEMCA(gICFPANANOC.KGCABGMIPPL, item5.Value.AEMIODFJKKJ.JLJJLHALGAD as GameObject, NPAPDIMPIKI: true);
			}
		}
	}

	public int LHICNPPAMEJ(long FDJILAAJAHE)
	{
		foreach (KeyValuePair<int, List<long>> item in PDNLDPAIDCB)
		{
			if (item.Value.Contains(FDJILAAJAHE))
			{
				return item.Key;
			}
		}
		return -1;
	}

	public void DNHLLFLFPMJ(int DONIJOKCEHD, int MFCKKAOJNPK)
	{
		IOOLDHJGPEH.set_Item(DONIJOKCEHD, MFCKKAOJNPK);
	}

	public void JALDJMAKCLL(HCMEGELGGDA MJCGECFOFLP)
	{
		CLDDOOJCDMC.Add(new EBKPCIFJNPL(this, MJCGECFOFLP));
	}

	public IReadOnlyList<IMIPKEGHHMP> CGJHIIJCHAI()
	{
		return CGPBFHFDNOF;
	}

	public void LEKNHEIPLOL(StageSide ECPLMNIMDGH, List<JGLEJONPJJG> PLDNADKNAIA, bool BEGDDDMAHEJ = true)
	{
		if (BEGDDDMAHEJ)
		{
			PLDNADKNAIA.Clear();
		}
		StageSide stageSide = FEIGEFKHBMM.HJFNNPONCIM(ECPLMNIMDGH);
		foreach (KeyValuePair<long, GEDOJPFMCMG> item in LAGCEJFJMCP)
		{
			JGLEJONPJJG value;
			if ((value = item.Value) != null && (value.HPMLIOLJFFH & stageSide) == value.HPMLIOLJFFH && value.HPMLIOLJFFH != StageSide.NAN)
			{
				PLDNADKNAIA.Add(value);
			}
		}
	}

	public HCHPLKAFICM IDNJPKGMLHF(FOLIEOFGDCF IOJPEFJHEJM, uint LDFJDCILJAC, int MOOIAKONNFG, Transform NMMILDIJDLE = null, bool NGBDPOEPMGK = false)
	{
		CKHHAGIJBNH dataById = LKPKEOCIFAI.HKFCIPKNHAN.GetDataById(LDFJDCILJAC);
		HCHPLKAFICM hCHPLKAFICM = new HCHPLKAFICM(IOJPEFJHEJM);
		hCHPLKAFICM.DNOKEFJFPGD(dataById, KLFLCLAAAAC.eEnemy);
		DNOKEFJFPGD(IOJPEFJHEJM.GPNEDNDNELJ, hCHPLKAFICM, MOOIAKONNFG, NMMILDIJDLE, NGBDPOEPMGK);
		return hCHPLKAFICM;
	}

	public void KOGKHLGEGIB(float FFABEPFMOEI)
	{
		foreach (KeyValuePair<long, GEDOJPFMCMG> item in LAGCEJFJMCP)
		{
			if (item.Value is HCMEGELGGDA hCMEGELGGDA)
			{
				hCMEGELGGDA.IECHNNHOCHE(FFABEPFMOEI);
			}
		}
		Singleton<INILNBIPACN>.Instance.HDAABNMNMFA();
	}

	public bool NONAJJMDIBF(int DONIJOKCEHD)
	{
		return HNFIPCNGAMA.ContainsKey(DONIJOKCEHD);
	}

	public void FIODGKHBNAF(StageSide ECPLMNIMDGH, List<HCMEGELGGDA> PLDNADKNAIA)
	{
		PLDNADKNAIA.Clear();
		foreach (KeyValuePair<long, GEDOJPFMCMG> item in DBCBNICAPOI)
		{
			if (item.Value is HCMEGELGGDA hCMEGELGGDA && hCMEGELGGDA.HPMLIOLJFFH == ECPLMNIMDGH)
			{
				PLDNADKNAIA.Add(hCMEGELGGDA);
			}
		}
	}

	private void LIDAKILEMIM()
	{
		if (AADBNGBKGGD != null)
		{
			AADBNGBKGGD.KGOMPKAFNJO();
		}
	}

	public OMHLKPAOINB GOONLDHDCPM(uint KOKKEMABOMA, BOJFGPGNBNC ILNALANHKEO, uint GDHKHNFCGMG, PIMILFHPNJI NGKCHBJGEJN, Vector3 FOBCGNPMMCF, bool KCICHNHNIBB)
	{
		BPLKCNALLEI dataById = LKPKEOCIFAI.PIHOGHIPNFI.GetDataById(KOKKEMABOMA);
		if (dataById != null)
		{
			OMHLKPAOINB oMHLKPAOINB = new OMHLKPAOINB(ILNALANHKEO);
			oMHLKPAOINB.DNOKEFJFPGD(dataById, KLFLCLAAAAC.eAttachmentItem, BOANEGHBOGO);
			oMHLKPAOINB.DEBLAGNFEKJ(NGKCHBJGEJN, FOBCGNPMMCF, GDHKHNFCGMG);
			LODCustomGroup lODCustomGroup = oMHLKPAOINB.MCJFBKBCHEO;
			if (null != lODCustomGroup)
			{
				lODCustomGroup.MLMEEEDKBPA(DEGIKJNDPNE: true);
				lODCustomGroup.FOILKELLMPC(0);
			}
			if (ILNALANHKEO is FKIJHJBGOOL fKIJHJBGOOL)
			{
				fKIJHJBGOOL.GKAKGENMOGH(oMHLKPAOINB);
			}
			if (!KCICHNHNIBB)
			{
				GameObject gameObject = (GameObject)oMHLKPAOINB.JLJJLHALGAD;
				if (gameObject != null && gameObject.TryGetComponent<LCJDPNJFFDH>(out var component))
				{
					component.PADJHECFOCO();
				}
			}
			return oMHLKPAOINB;
		}
		return null;
	}

	private void CEINGCIKOHO(HDNNIADDKFP KDMNOIHHLHH, PJMCJFAEDFP MCFCFONAKIL, int PFNPEEJGDCC)
	{
		int num = int.MinValue;
		using (IEnumerator<uint> enumerator = MCFCFONAKIL.NDLMDKEGECG.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				num = (int)enumerator.Current;
			}
		}
		if (num < 0)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"无法获取支援单位战场点位 :战场{PFNPEEJGDCC}");
			return;
		}
		NCNLJOAEJGK jCMPGFFGENB = MCFCFONAKIL.EFNOKNLJFLE((uint)num);
		KDMNOIHHLHH.MPFFNAKKLCM(jCMPGFFGENB);
		KDMNOIHHLHH.DCGIHFDMHIJ((uint)PFNPEEJGDCC);
	}

	public KAJALKHNKII ACPJIPAGCHP(OOIEGLOIPCN AELKCIIBIFL, Action<UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB)
	{
		uint num = BMBDHBFKOGL(AELKCIIBIFL, out var BBONDCJHMLM);
		int num2 = AELKCIIBIFL.EMELMHEJHPF.FDGBMNHFJAL;
		HFJGCOAAHHK dataById = LKPKEOCIFAI.MJJMACOEBCN.GetDataById(num2);
		Dictionary<uint, uint> bBONDCJHMLM = POELAKIFGMI(num, BBONDCJHMLM);
		uint num3 = dataById.CEGFKGLBGCG(bBONDCJHMLM, num);
		HBNAENDIDKG fMMAKAFCODO = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(num3).HBEGGIDJPLC;
		return KCDMJEEBMIH(fMMAKAFCODO, 0u, new HGMCBKNLAEM(0u), JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public void HOHPDMHDIDC(StageSide ECPLMNIMDGH, List<JGLEJONPJJG> JPFCMHEDDEJ, bool BEGDDDMAHEJ = true)
	{
		if (BEGDDDMAHEJ)
		{
			JPFCMHEDDEJ.Clear();
		}
		StageSide stageSide = FEIGEFKHBMM.HJFNNPONCIM(ECPLMNIMDGH);
		foreach (KeyValuePair<long, GEDOJPFMCMG> item in LAGCEJFJMCP)
		{
			if (item.Value is HCMEGELGGDA hCMEGELGGDA && (hCMEGELGGDA.HPMLIOLJFFH & stageSide) == hCMEGELGGDA.HPMLIOLJFFH && hCMEGELGGDA.HPMLIOLJFFH != StageSide.NAN)
			{
				JPFCMHEDDEJ.Add(hCMEGELGGDA);
			}
		}
	}

	private GameObject KMELIOFCLEM(string AIAFJJENNMK)
	{
		return BOHNPEMEPDK.KIOMHMGBHLJ(AIAFJJENNMK);
	}

	public void FDCHEKJPFDJ(IBNIPDLJNJP MJCKAFAFJCH)
	{
		FPKLPEEMKJP.LPGHBBNLIFA();
		foreach (HLBPMHHKNDN item in MJCKAFAFJCH.ADGDJBBCJKF)
		{
			INKMBEFFHGM(item);
		}
		foreach (HDMOGEFCEMI item2 in MJCKAFAFJCH.JMBPCDFFAIA)
		{
			MPDMMGLLOPI(item2);
		}
		foreach (NFOEMANJCNG item3 in MJCKAFAFJCH.BONNJGHCNBD)
		{
			JJNDHJPDNEC(item3);
		}
		foreach (NIDHBBMKEJN item4 in MJCKAFAFJCH.KFNMHJOJCOP)
		{
			MNPPCPFKNCN(item4);
		}
		LIDAKILEMIM();
		BKKEFMNKEAM();
		Singleton<MessageSystemEx>.Instance.SendMessage(4294967194u, this);
	}

	public void GLAAAHLHGBA(HCMEGELGGDA MJCGECFOFLP)
	{
		FPKLPEEMKJP.MIAICPAECAA(MJCGECFOFLP);
	}

	private void OPJKLDMJOGL()
	{
		foreach (KeyValuePair<long, GameObject> item in HFKJDPCFELG)
		{
			UnityEngine.Object.Destroy(item.Value);
		}
	}

	public HCMEGELGGDA EPNMLFLMPJF(long BJHIGAPDGBP)
	{
		if (Unique.OJIMMBOMDAN(BJHIGAPDGBP) == FEEBKCEFLHH.eGod)
		{
			return AADBNGBKGGD;
		}
		if (LAGCEJFJMCP.TryGetValue(BJHIGAPDGBP, out var value) && value is HCMEGELGGDA result)
		{
			return result;
		}
		return null;
	}

	public int KBBHKLEOEHJ(int DONIJOKCEHD)
	{
		if (IFBKALBOBOJ.TryGetValue(DONIJOKCEHD, out var value))
		{
			return value;
		}
		return 0;
	}

	public bool MNIKLKDLHDN(OHMJJOBIMHE KJLDMPIDMEC, out GameObject BPNAMLNEDMJ)
	{
		return CIANMMCMAFI().MNIKLKDLHDN(KJLDMPIDMEC, out BPNAMLNEDMJ);
	}

	public void JHILCHBJGKA(StageSide ECPLMNIMDGH, List<JGLEJONPJJG> JPFCMHEDDEJ, bool BEGDDDMAHEJ = true)
	{
		if (BEGDDDMAHEJ)
		{
			JPFCMHEDDEJ.Clear();
		}
		StageSide stageSide = FEIGEFKHBMM.GIDOKNDIBFL(ECPLMNIMDGH);
		foreach (KeyValuePair<long, GEDOJPFMCMG> item in LAGCEJFJMCP)
		{
			if (item.Value is HCMEGELGGDA hCMEGELGGDA && (hCMEGELGGDA.HPMLIOLJFFH & stageSide) == hCMEGELGGDA.HPMLIOLJFFH && hCMEGELGGDA.HPMLIOLJFFH != StageSide.NAN)
			{
				JPFCMHEDDEJ.Add(hCMEGELGGDA);
			}
		}
	}

	private BIGJNAILOBD CDHAMJIPGJI(ONGHHHAJHKC AELKCIIBIFL)
	{
		BIGJNAILOBD bIGJNAILOBD = new BIGJNAILOBD(PEIMNEINELE, AELKCIIBIFL);
		DFAFDNLMAHN.Add(bIGJNAILOBD.GPNEDNDNELJ, bIGJNAILOBD);
		HKHGFEKIIDP.Add(bIGJNAILOBD.GPNEDNDNELJ, bIGJNAILOBD);
		bIGJNAILOBD.BEPDNMEENHG(PEIMNEINELE.JINMJKMEGOE.EFNOKNLJFLE(AELKCIIBIFL.BMIIGAFHLBN));
		PEIMNEINELE.DBKDFKOEEIF?.SendMessage(673u, bIGJNAILOBD.BHHDFGNPJGE.GPNEDNDNELJ, true);
		LCPNOHINCNO(bIGJNAILOBD);
		return bIGJNAILOBD;
	}

	private void LDCIFJMAMMB()
	{
	}

	public BIGJNAILOBD GEBAMCGNJLG(ONGHHHAJHKC AELKCIIBIFL)
	{
		BIGJNAILOBD bIGJNAILOBD = CDHAMJIPGJI(AELKCIIBIFL);
		PEIMNEINELE.DBKDFKOEEIF.SendMessage(1u, bIGJNAILOBD);
		return bIGJNAILOBD;
	}

	private void OFDOKLFLNKE()
	{
		foreach (KeyValuePair<long, GEDOJPFMCMG> item in LAGCEJFJMCP)
		{
			if (item.Value is HCMEGELGGDA hCMEGELGGDA)
			{
				hCMEGELGGDA.ACEBDKOGKLG();
			}
		}
		FMPJEDHAGKD.Clear();
		MIPFEAGOMMP.Clear();
		LAGCEJFJMCP.Clear();
		CBFBIKFADHI.Clear();
		DOBOFBBJJEI.Clear();
		PDNLDPAIDCB.Clear();
		EBPEOPGPBBI.Clear();
		DBCBNICAPOI.Clear();
		PKNJPFPMGJM.Clear();
		HNFIPCNGAMA.Clear();
		IFBKALBOBOJ.Clear();
		IOOLDHJGPEH.Clear();
		EPOJPHDGDBG.Clear();
		FHACMOOLNHL.Clear();
		CGPBFHFDNOF.Clear();
		CNLAJKMAGEP.Clear();
		EFJKBIHCEKD();
		LDCIFJMAMMB();
	}

	public GameObject GCHGCCJMOJD(HGDAPNHKOBM FMMAKAFCODO, bool MAIMINDFNBD = true)
	{
		return CIANMMCMAFI().CBCEPDNKIHG(FMMAKAFCODO, MAIMINDFNBD);
	}

	public BALGKLDJEIK EPILMNNGJLF(OOIEGLOIPCN AELKCIIBIFL, bool BIAMBAMOOMC = false)
	{
		BALGKLDJEIK bALGKLDJEIK = new BALGKLDJEIK(PEIMNEINELE, AELKCIIBIFL, FEEBKCEFLHH.eSummoned);
		PKNJPFPMGJM.Add(bALGKLDJEIK.GPNEDNDNELJ, bALGKLDJEIK);
		LAGCEJFJMCP.Add(bALGKLDJEIK.GPNEDNDNELJ, bALGKLDJEIK);
		LNGBBDDIHDE(bALGKLDJEIK);
		bALGKLDJEIK.AMFBOCKIDAL();
		DNDFNJJACFM dNDFNJJACFM = FNGKINFAFKG(bALGKLDJEIK);
		bALGKLDJEIK.KGOMPKAFNJO();
		if (bALGKLDJEIK.KOPOLCBDIDH.IDCCLAMGGML.BDCJABPHONE<bool>(DMOOGPNJBGB.CanTurnToEnemy) && ODNEHKIEDOM.MMDNBGAFCCE(bALGKLDJEIK.HPMLIOLJFFH, bALGKLDJEIK.BHHDFGNPJGE, out var KJHBGFCCFCE))
		{
			dNDFNJJACFM.KEDKDBNFCJF = KJHBGFCCFCE;
		}
		dNDFNJJACFM.ONFJGNOANJG(FPKLPEEMKJP.FIGJFNGFKKN(bALGKLDJEIK));
		bALGKLDJEIK.JEMOHMDKCNI?.FPNPPHIPMGF(IMBDBDFDNLH: true);
		if (!BIAMBAMOOMC)
		{
			JIOPDPDJLNI.GDHNBHAKEJD((GameObject)bALGKLDJEIK.AEMIODFJKKJ.JLJJLHALGAD);
			bALGKLDJEIK.IILFOCDAFBK();
		}
		return bALGKLDJEIK;
	}

	public void Release()
	{
		if (PEIMNEINELE == null)
		{
			return;
		}
		foreach (KeyValuePair<long, GEDOJPFMCMG> item in LAGCEJFJMCP)
		{
			item.Value.GCOIBHGFMOC();
		}
		if (AADBNGBKGGD != null)
		{
			AADBNGBKGGD.GCOIBHGFMOC();
			AADBNGBKGGD = null;
		}
		foreach (KeyValuePair<long, HDNNIADDKFP> item2 in FMPJEDHAGKD)
		{
			item2.Value.GCOIBHGFMOC();
		}
		LAGCEJFJMCP.Clear();
		FMPJEDHAGKD.Clear();
		DBCBNICAPOI.Clear();
		PKNJPFPMGJM.Clear();
		CLDDOOJCDMC.Clear();
		foreach (KeyValuePair<int, List<int>> item3 in HNFIPCNGAMA)
		{
			global::CBJBMMNFNCJ<List<int>>.ReleaseGlobal(item3.Value);
		}
		HNFIPCNGAMA.Clear();
		IFBKALBOBOJ.Clear();
		IOOLDHJGPEH.Clear();
		foreach (KeyValuePair<long, BIGJNAILOBD> item4 in DFAFDNLMAHN)
		{
			item4.Value.GCOIBHGFMOC();
		}
		DFAFDNLMAHN.Clear();
		HKHGFEKIIDP.Clear();
		JDEMIHPEIPF?.Release();
		FPKLPEEMKJP.GCOIBHGFMOC();
		CBFBIKFADHI.Clear();
		DOBOFBBJJEI.Clear();
		foreach (KeyValuePair<int, List<long>> item5 in PDNLDPAIDCB)
		{
			global::CBJBMMNFNCJ<List<long>>.ReleaseGlobal(item5.Value);
		}
		PDNLDPAIDCB.Clear();
		EBPEOPGPBBI.Clear();
		BOHNPEMEPDK?.BGEOHDGJPOC();
		HFKJDPCFELG.Clear();
		OPJKLDMJOGL();
		ALFCODKNEDA();
		EPOJPHDGDBG.Clear();
		FHACMOOLNHL.Clear();
		CGPBFHFDNOF.Clear();
		CNLAJKMAGEP.Clear();
		JDEMIHPEIPF = null;
		PEIMNEINELE = null;
	}

	public void GENJAPLEAPK(OHMJJOBIMHE KJLDMPIDMEC, GameObject IOJPEFJHEJM, DPAAPGDMIKK DPCBLCEADPL)
	{
		CIANMMCMAFI().GENJAPLEAPK(KJLDMPIDMEC, IOJPEFJHEJM, DPCBLCEADPL);
	}

	public GameObject FLIJFAFOMKP(OHMJJOBIMHE KJLDMPIDMEC, JEMOHMDKCNI IOJPEFJHEJM = null, bool MAIMINDFNBD = true)
	{
		return CIANMMCMAFI().MGHBIHNFAHG(KJLDMPIDMEC, MAIMINDFNBD);
	}

	private EDAIMMMNBCO LFMMCNJHHEK(IMIPKEGHHMP IOJPEFJHEJM)
	{
		StageSide stageSide = PEIMNEINELE.LEADNIFHFPD.PLPMIMIMGCB;
		DPAAPGDMIKK jADDBLEJOEA = IOJPEFJHEJM.EBIOPCOGKMC.KANONCMHDLH();
		EDAIMMMNBCO eDAIMMMNBCO = ALNNMLLBAKD(NGCFMHOJJAH: new LOFAFFKBFAG(OIKBOGPMPMI: true, DEDMOHPPFOD: false, BINGCINBMBG: false), IOJPEFJHEJM: IOJPEFJHEJM, LDFJDCILJAC: IOJPEFJHEJM.MPFHIJHNEIP, MFEDIPDEJIO: IOJPEFJHEJM.GEHDGIPELJC, BIHKLBCJIJH: IOJPEFJHEJM.GOOJKACKHMK, PAPJDGEPNMB: KLFLCLAAAAC.eGun, MOOIAKONNFG: (IOJPEFJHEJM.HPMLIOLJFFH == stageSide) ? KBEBLHEANKM.HFBHJCMDEBI : KBEBLHEANKM.EKCHDEJJGGA, NMMILDIJDLE: BOANEGHBOGO, NGBDPOEPMGK: false, JADDBLEJOEA: jADDBLEJOEA);
		NJHIKBONBEH(IOJPEFJHEJM, eDAIMMMNBCO);
		IOJPEFJHEJM.KGOMPKAFNJO();
		eDAIMMMNBCO.ONFJGNOANJG(FPKLPEEMKJP.FIGJFNGFKKN(IOJPEFJHEJM));
		return eDAIMMMNBCO;
	}

	public JGLEJONPJJG CPMIADLLDOB(NCNLJOAEJGK NBFCCOJHGKC, NCNLJOAEJGK HCOHOPBMPLC, CLNLAJGKDDA PAICNDDONKG)
	{
		PJMCJFAEDFP pJMCJFAEDFP = PEIMNEINELE.JINMJKMEGOE.HEKPCLACADD(HCOHOPBMPLC);
		MADPBOMAJEK BKOMKHOJFMB = PAICNDDONKG.HIMNGKNIIBB();
		StageSide gGNMENPODEC = PAICNDDONKG.GIHKAGKCKEL.HPMLIOLJFFH;
		if (BKOMKHOJFMB.HOGLEHGEDLB == 8)
		{
			foreach (KeyValuePair<long, GEDOJPFMCMG> item in LAGCEJFJMCP)
			{
				GEDOJPFMCMG value = item.Value;
				if ((value.ABNKINHJJGO || value is BALGKLDJEIK) && !value.LADOMFNPHAO && !value.CMDCHMKIDID && !value.IIKLIGKJFEH && (PAICNDDONKG.OHJJNCNJCCN.MEGJMOOCLBB != 1 || !FEIGEFKHBMM.OOGGGLJHJKG(value.HPMLIOLJFFH, gGNMENPODEC)) && CNCNIMPHOAM.MHNHBJJAJEH(value, PAICNDDONKG.OHJJNCNJCCN.GFNLOHAAFDH))
				{
					NCNLJOAEJGK oEKBDIEELED = CNCNIMPHOAM.EHPEGFOECKA(value, PAICNDDONKG.GIHKAGKCKEL, HCOHOPBMPLC, value.HCPKAHOHHNO);
					if (CNCNIMPHOAM.FLJJHHEKNAH(pJMCJFAEDFP, oEKBDIEELED, NBFCCOJHGKC, PAICNDDONKG.OHJJNCNJCCN.PFHJFKCBPHG, fix64.MEKONCAOKFG(0), PAICNDDONKG.OHJJNCNJCCN.GLIDOHHBBPO ? 1u : 0u, null, (CNCNIMPHOAM.KIODIPANMDI?)null))
					{
						return value;
					}
				}
			}
			return null;
		}
		List<NCNLJOAEJGK> PLDNADKNAIA = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		CNCNIMPHOAM.OLKDKINAABA(pJMCJFAEDFP, HCOHOPBMPLC, fix64.MEKONCAOKFG(0), in BKOMKHOJFMB, ref PLDNADKNAIA, null, (CNCNIMPHOAM.KIODIPANMDI?)null);
		GEDOJPFMCMG gEDOJPFMCMG = null;
		Unique dKHAJKOJBHF = PAICNDDONKG.GIHKAGKCKEL.LHDLJFHBFHA;
		foreach (NCNLJOAEJGK item2 in PLDNADKNAIA)
		{
			GEDOJPFMCMG gEDOJPFMCMG2 = OPBKGIGJJMN(item2);
			if (gEDOJPFMCMG2 != null && gEDOJPFMCMG2.BMIIGAFHLBN == item2.GPNEDNDNELJ && !Unique.DPCKPIFHMEG(gEDOJPFMCMG2.LHDLJFHBFHA, dKHAJKOJBHF) && (PAICNDDONKG.OHJJNCNJCCN.GLIDOHHBBPO || item2.HIIPEIBDAAI(HCOHOPBMPLC)) && (PAICNDDONKG.OHJJNCNJCCN.MEGJMOOCLBB != 1 || !FEIGEFKHBMM.OOGGGLJHJKG(gEDOJPFMCMG2.HPMLIOLJFFH, gGNMENPODEC)) && CNCNIMPHOAM.MHNHBJJAJEH(gEDOJPFMCMG2, PAICNDDONKG.OHJJNCNJCCN.GFNLOHAAFDH))
			{
				PEIMNEINELE.NAGCHEHLIDE.PNHJJGEINKO(NBFCCOJHGKC.GPNEDNDNELJ, out var PDDNCBMGJHJ);
				if (!NBFCCOJHGKC.LJENIPPOOHC && !NBFCCOJHGKC.AFLEEEPAHJC && pJMCJFAEDFP.NDINPIDCIKK(NBFCCOJHGKC) && pJMCJFAEDFP.BJLHJLFKMMM(NBFCCOJHGKC) && (PDDNCBMGJHJ == null || PDDNCBMGJHJ.MIEDEBMLGDC != PPDNHDBFLLD.CenterCover) && CNCNIMPHOAM.FLJJHHEKNAH(pJMCJFAEDFP, CNCNIMPHOAM.EHPEGFOECKA(gEDOJPFMCMG2, PAICNDDONKG.GIHKAGKCKEL, HCOHOPBMPLC, gEDOJPFMCMG2.HCPKAHOHHNO), NBFCCOJHGKC, PAICNDDONKG.OHJJNCNJCCN.PFHJFKCBPHG, fix64.MEKONCAOKFG(0), PAICNDDONKG.OHJJNCNJCCN.GLIDOHHBBPO ? 1u : 0u, null, (CNCNIMPHOAM.KIODIPANMDI?)null))
				{
					gEDOJPFMCMG = gEDOJPFMCMG2;
					break;
				}
			}
		}
		if (gEDOJPFMCMG == null && PAICNDDONKG.GIHKAGKCKEL is GEDOJPFMCMG gEDOJPFMCMG3 && CNCNIMPHOAM.MHNHBJJAJEH(gEDOJPFMCMG3, PAICNDDONKG.OHJJNCNJCCN.GFNLOHAAFDH) && (PAICNDDONKG.OHJJNCNJCCN.MEGJMOOCLBB != 1 || !FEIGEFKHBMM.OOGGGLJHJKG(gEDOJPFMCMG3.HPMLIOLJFFH, gGNMENPODEC)))
		{
			PEIMNEINELE.NAGCHEHLIDE.PNHJJGEINKO(NBFCCOJHGKC.GPNEDNDNELJ, out var PDDNCBMGJHJ2);
			if (!NBFCCOJHGKC.LJENIPPOOHC && !NBFCCOJHGKC.AFLEEEPAHJC && pJMCJFAEDFP.NDINPIDCIKK(NBFCCOJHGKC) && pJMCJFAEDFP.BJLHJLFKMMM(NBFCCOJHGKC) && (PDDNCBMGJHJ2 == null || PDDNCBMGJHJ2.MIEDEBMLGDC != PPDNHDBFLLD.CenterCover) && CNCNIMPHOAM.FLJJHHEKNAH(pJMCJFAEDFP, HCOHOPBMPLC, NBFCCOJHGKC, PAICNDDONKG.OHJJNCNJCCN.PFHJFKCBPHG, fix64.MEKONCAOKFG(0), PAICNDDONKG.OHJJNCNJCCN.GLIDOHHBBPO ? 1u : 0u, null, (CNCNIMPHOAM.KIODIPANMDI?)null))
			{
				gEDOJPFMCMG = gEDOJPFMCMG3;
			}
		}
		global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(PLDNADKNAIA);
		return gEDOJPFMCMG;
	}

	private void MNPPCPFKNCN(NIDHBBMKEJN CNHMNFDOLHH)
	{
		CDHAMJIPGJI(CNHMNFDOLHH.DLKHDPHKFON)?.FDCHEKJPFDJ(CNHMNFDOLHH);
	}

	public HDNNIADDKFP GAFMNDBGLAO(MDBINPBBLCA AELKCIIBIFL, bool KCICHNHNIBB)
	{
		HDNNIADDKFP hDNNIADDKFP = new HDNNIADDKFP(PEIMNEINELE, AELKCIIBIFL, FEEBKCEFLHH.eSupport);
		EDAIMMMNBCO eDAIMMMNBCO = ALNNMLLBAKD(hDNNIADDKFP, hDNNIADDKFP.MPFHIJHNEIP, 0u, hDNNIADDKFP.GOOJKACKHMK, KLFLCLAAAAC.eGun, KBEBLHEANKM.JMFLNCCFENO, BOANEGHBOGO);
		eDAIMMMNBCO.KGKLBBJNEKO?.FELIHKPDNBG(DOPNDNCHIAB: false);
		hDNNIADDKFP.DPFICIBAILK(eDAIMMMNBCO);
		hDNNIADDKFP.KGOMPKAFNJO();
		FMPJEDHAGKD.Add(hDNNIADDKFP.GPNEDNDNELJ, hDNNIADDKFP);
		LAGCEJFJMCP.Add(hDNNIADDKFP.GPNEDNDNELJ, hDNNIADDKFP);
		Singleton<MessageSystemEx>.Instance.SendMessage(96u, hDNNIADDKFP);
		Singleton<OGNDAJIEOHA>.Instance.EPECFMKCCGA = hDNNIADDKFP;
		if (!KCICHNHNIBB)
		{
			Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.INKNNNMLPBK.MBPCKMDPLPM(hDNNIADDKFP);
		}
		MOCCCNLKKBG mOCCCNLKKBG = PEIMNEINELE.JINMJKMEGOE;
		int pFNPEEJGDCC = PEIMNEINELE.EDFGGBOLIEP.OEOKGIFEJKG;
		if (mOCCCNLKKBG.BGNEONNDOFN.TryGetValue(PEIMNEINELE.EDFGGBOLIEP.OEOKGIFEJKG, out var value))
		{
			CEINGCIKOHO(hDNNIADDKFP, value, pFNPEEJGDCC);
		}
		return hDNNIADDKFP;
	}

	public void DMHEHLMCACA()
	{
		JDEMIHPEIPF = new BBHEKNMPJIL();
	}

	private void JMNBIJHEIBM(UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		((GameObject)BPNAMLNEDMJ).SetActive(value: false);
		LODCustomGroup componentInChildren = ((GameObject)BPNAMLNEDMJ).GetComponentInChildren<LODCustomGroup>();
		if (componentInChildren != null)
		{
			componentInChildren.FMIGCLBEFLP(1, BOGLNCMNGGG: false, EEDDFJCHJJD: false, DLKFNHMMAOM);
		}
		else
		{
			DLKFNHMMAOM();
		}
	}

	public KAJALKHNKII GIIGHGHJMAK(OFHBGHGAILP AELKCIIBIFL, Action<UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB)
	{
		uint num = 0u;
		uint num2 = AELKCIIBIFL.FHLLOFEAJDN;
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(num2);
		if (AELKCIIBIFL.EIJECAKIIIM == 2)
		{
			HAGAKAADOFL dataById2 = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(AELKCIIBIFL.EMELMHEJHPF.FDGBMNHFJAL);
			if (dataById2.MPFHIJHNEIP == 1)
			{
				CALCBGMAOGP cALCBGMAOGP = LKPKEOCIFAI.BLIPAEEMCPF(LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(dataById2.PMFHNCIIDAG).DGPPOOEPCPP);
				num = dataById?.DHHOFLAJEIH ?? cALCBGMAOGP.MPFHIJHNEIP;
			}
			else if (dataById2.MPFHIJHNEIP == 2)
			{
				num = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(dataById2.PMFHNCIIDAG).MPFHIJHNEIP;
			}
		}
		else
		{
			CALCBGMAOGP cALCBGMAOGP2 = LKPKEOCIFAI.BLIPAEEMCPF(LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(AELKCIIBIFL.EMELMHEJHPF.FDGBMNHFJAL).DGPPOOEPCPP);
			num = dataById?.DHHOFLAJEIH ?? cALCBGMAOGP2.MPFHIJHNEIP;
		}
		HBNAENDIDKG fMMAKAFCODO = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(num).HBEGGIDJPLC;
		return KCDMJEEBMIH(fMMAKAFCODO, JJIHCAPFEHO.NJGGFEKFFDH(AELKCIIBIFL.OIPFDKCAJGA), new HGMCBKNLAEM(AELKCIIBIFL.HHCCPINIOMA), JJKNCOLEFOO, LCHDHKPOFMB);
	}

	private void HNMOAMOEKND(GEDOJPFMCMG LHNLBNABPBD)
	{
		int num = LHNLBNABPBD.BNFMIPDHKBK;
		if (num >= 0 && num < MIPFEAGOMMP.Count)
		{
			MIPFEAGOMMP.get_Item(num).Remove(LHNLBNABPBD);
		}
	}

	public GEDOJPFMCMG GLFBKBMLNJM(uint BJHIGAPDGBP)
	{
		if (LAGCEJFJMCP != null)
		{
			foreach (KeyValuePair<long, GEDOJPFMCMG> item in LAGCEJFJMCP)
			{
				if (item.Value.MCGAGLHLLPG == BJHIGAPDGBP)
				{
					return item.Value;
				}
			}
		}
		return null;
	}

	public KAJALKHNKII JJPHMMIGGGJ(uint JGMDHHKINJM, HGDAPNHKOBM DLGFOKHNBBK, uint PLKKMNJJFEP, HGMCBKNLAEM EGPCDADEGAM, Action<UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB)
	{
		KPJEMJMDFLI dataById = LKPKEOCIFAI.GCKPKAJPLBG.GetDataById(JGMDHHKINJM);
		HGDAPNHKOBM hGDAPNHKOBM = DLGFOKHNBBK.DJLBNPHAHOE();
		uint mFEDIPDEJIO = 0u;
		if (dataById.NPKFEGFJDGB)
		{
			hGDAPNHKOBM.HGNEHDNOFMH = 4u;
		}
		else
		{
			mFEDIPDEJIO = PLKKMNJJFEP;
		}
		hGDAPNHKOBM.FOBBAJEKPEC = dataById.FOBBAJEKPEC;
		return KCDMJEEBMIH(hGDAPNHKOBM, mFEDIPDEJIO, EGPCDADEGAM, JJKNCOLEFOO, LCHDHKPOFMB);
	}

	public HCMEGELGGDA HFAJAKPAAPM(long IHCHOJFOAAJ, int LMKPFGKNIPN, StageSide ECPLMNIMDGH, int CGHLOLKOIKH, uint ADGAEJOCILH)
	{
		KIGIFPPMDJM dataById = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(LMKPFGKNIPN);
		PJMCJFAEDFP pJMCJFAEDFP = PEIMNEINELE.JINMJKMEGOE.ICELANLPIMM(ADGAEJOCILH);
		ADGAEJOCILH = OEOECJDKKGM.ICMAPPMEIIF(pJMCJFAEDFP, PEIMNEINELE.NAGCHEHLIDE, PEIMNEINELE.PHOLBPNDNGM, pJMCJFAEDFP.EFNOKNLJFLE(ADGAEJOCILH), dataById.AENAHKGIEBP);
		GJFCLNLAPOK aELKCIIBIFL = new GJFCLNLAPOK
		{
			JEIHABHDHOH = new KEODDBIBANI
			{
				EMELMHEJHPF = new NJMGPBBOCHA
				{
					GPNEDNDNELJ = IHCHOJFOAAJ,
					HPMLIOLJFFH = (int)ECPLMNIMDGH,
					JEPIDDBKLIN = ADGAEJOCILH,
					FDGBMNHFJAL = LMKPFGKNIPN,
					CBLHHMLLKCE = CGHLOLKOIKH,
					ABNKINHJJGO = true,
					BGNGHDPGLFL = 0u,
					NLNIOFKGBOH = new LOFHGBGKOJO
					{
						BDFDDDMNJBL = 0f,
						BOMFNOBHNJA = 0f,
						AOHJHBNOAIM = -1f
					}
				},
				DEGIHLKPONG = 0,
				MBKFGKEGDKO = 0,
				HGNGACCPDEC = false,
				OMPGGEAPCHA = 0
			},
			EJEIOJLGPKF = false,
			NKADKGAMLLJ = 0,
			EOJEDEBMOLB = 0,
			HMBAIKJEIPK = 0u
		};
		return HPLFLIMMGJE(aELKCIIBIFL, BIAMBAMOOMC: false);
	}

	public GameObject POMIDPGPJCF(HGMCBKNLAEM BIHKLBCJIJH)
	{
		return CIANMMCMAFI().OPICOFPMEHC(BIHKLBCJIJH, KKEDOCFPANC: true);
	}

	private HCHPLKAFICM IDNJPKGMLHF(JLHMKBPLDGB IOJPEFJHEJM)
	{
		HCHPLKAFICM hCHPLKAFICM = IDNJPKGMLHF(IOJPEFJHEJM, IOJPEFJHEJM.MPFHIJHNEIP, KBEBLHEANKM.EKCHDEJJGGA, BOANEGHBOGO);
		NJHIKBONBEH(IOJPEFJHEJM, hCHPLKAFICM);
		IOJPEFJHEJM.KGOMPKAFNJO();
		hCHPLKAFICM.ONFJGNOANJG(FPKLPEEMKJP.FIGJFNGFKKN(IOJPEFJHEJM));
		return hCHPLKAFICM;
	}

	public void CJDGEIJEMFD(HCMEGELGGDA IOJPEFJHEJM)
	{
		IOJPEFJHEJM.ACEBDKOGKLG();
		JEMOHMDKCNI jEMOHMDKCNI = IOJPEFJHEJM.JEMOHMDKCNI;
		jEMOHMDKCNI.ACCGEHLMDBC();
		ILNCDBKKCJG(jEMOHMDKCNI.OHMJJOBIMHE, jEMOHMDKCNI.JLJJLHALGAD as GameObject);
		foreach (OMHLKPAOINB item in jEMOHMDKCNI.JKJKJEOGMCO)
		{
			HGCILAMAFNC(item.CIENNEBFEHB, item.JLJJLHALGAD as GameObject);
		}
		MNNIFMGMAJC(IOJPEFJHEJM);
		DBCBNICAPOI.Remove(IOJPEFJHEJM.GPNEDNDNELJ);
		LAGCEJFJMCP.Remove(IOJPEFJHEJM.GPNEDNDNELJ);
		HNMOAMOEKND(IOJPEFJHEJM);
		FPKLPEEMKJP.MIAICPAECAA(IOJPEFJHEJM);
		PEIMNEINELE.PHOLBPNDNGM.JFPLOCGFHMP(IOJPEFJHEJM);
		EPOJPHDGDBG.Remove(IOJPEFJHEJM.GPNEDNDNELJ);
	}

	private void JJNDHJPDNEC(NFOEMANJCNG MJCKAFAFJCH)
	{
		DCAENJJHFDA(MJCKAFAFJCH.GPNEDNDNELJ)?.FDCHEKJPFDJ(MJCKAFAFJCH.CEDFJCHJGGN);
	}

	public GameObject BPOAHLAKGBP(LPFKNBIDLKJ GALBHBIPFOF)
	{
		return CIANMMCMAFI().FEGNBBPCILH(GALBHBIPFOF);
	}

	public void BNAPEFONOMC(StageSide ECPLMNIMDGH, List<GEDOJPFMCMG> PLDNADKNAIA, bool BLPBOJNOLBM = false)
	{
		if (BLPBOJNOLBM)
		{
			PLDNADKNAIA.Clear();
		}
		StageSide stageSide = FEIGEFKHBMM.GIDOKNDIBFL(ECPLMNIMDGH);
		foreach (KeyValuePair<long, GEDOJPFMCMG> item in DBCBNICAPOI)
		{
			if (item.Value.HPMLIOLJFFH != StageSide.NAN && (item.Value.HPMLIOLJFFH & stageSide) == item.Value.HPMLIOLJFFH)
			{
				PLDNADKNAIA.Add(item.Value);
			}
		}
	}

	public void KFODEJOPCIC(StageSide JHFANBOIACB, List<GEDOJPFMCMG> PLDNADKNAIA)
	{
		StageSide stageSide = FEIGEFKHBMM.HJFNNPONCIM(JHFANBOIACB);
		foreach (KeyValuePair<long, BALGKLDJEIK> item in PKNJPFPMGJM)
		{
			if ((stageSide & item.Value.HPMLIOLJFFH) == item.Value.HPMLIOLJFFH)
			{
				PLDNADKNAIA.Add(item.Value);
			}
		}
	}

	private DNDFNJJACFM FNGKINFAFKG(BALGKLDJEIK IOJPEFJHEJM)
	{
		HGDAPNHKOBM hGDAPNHKOBM = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(IOJPEFJHEJM.MPFHIJHNEIP).HBEGGIDJPLC;
		if (hGDAPNHKOBM != null)
		{
			DNDFNJJACFM dNDFNJJACFM = new DNDFNJJACFM(IOJPEFJHEJM);
			dNDFNJJACFM.DNOKEFJFPGD(new OHMJJOBIMHE(hGDAPNHKOBM, IOJPEFJHEJM.GEHDGIPELJC, IOJPEFJHEJM.GOOJKACKHMK), KLFLCLAAAAC.eSummoned);
			long num = IOJPEFJHEJM.GPNEDNDNELJ;
			string lOFOELMBDBM = $"{dNDFNJJACFM.JLJJLHALGAD.name}_{IOJPEFJHEJM.GPNEDNDNELJ}";
			if (HFKJDPCFELG.TryGetValue(num, out var value))
			{
				if (value == null)
				{
					value = HIBMDGKDHCL.NDKNCMHFEBN(lOFOELMBDBM);
					NKPCJIMOOLG.HCACLDKOOCC($"创建model时在获取root缓存对象时，取到了空的trans，当前cache数量：{HFKJDPCFELG.Count}, 对象ID：{num}");
				}
				HIBMDGKDHCL.OPEKOIPIKJL(value.transform, dNDFNJJACFM);
			}
			else
			{
				GameObject gameObject = HIBMDGKDHCL.NDKNCMHFEBN(lOFOELMBDBM);
				HIBMDGKDHCL.OPEKOIPIKJL(gameObject.transform, dNDFNJJACFM, MLMFBAEMDBM: true);
				HFKJDPCFELG.Add(num, gameObject);
				dNDFNJJACFM.FDDBKBEGBNL.SetParent(BOANEGHBOGO);
			}
			int mOOIAKONNFG = ((IOJPEFJHEJM.HPMLIOLJFFH == StageSide.Player1) ? KBEBLHEANKM.HFBHJCMDEBI : KBEBLHEANKM.EKCHDEJJGGA);
			dNDFNJJACFM.IBHLNCGFODE(mOOIAKONNFG);
			dNDFNJJACFM.JLJJLHALGAD.name += IOJPEFJHEJM.GPNEDNDNELJ;
			LODCustomGroup lODCustomGroup = dNDFNJJACFM.MCJFBKBCHEO;
			if (null != lODCustomGroup)
			{
				lODCustomGroup.FMIGCLBEFLP(1, BOGLNCMNGGG: false);
				lODCustomGroup.MLMEEEDKBPA(DEGIKJNDPNE: true);
				lODCustomGroup.FOILKELLMPC(1);
			}
			NJHIKBONBEH(IOJPEFJHEJM, dNDFNJJACFM);
			return dNDFNJJACFM;
		}
		return null;
	}

	public List<int> HAFPEJMLGIC(int DONIJOKCEHD)
	{
		return HNFIPCNGAMA.get_Item(DONIJOKCEHD);
	}

	private EDAIMMMNBCO POGKEMFKGDD(HCMEGELGGDA IOJPEFJHEJM)
	{
		EDAIMMMNBCO eDAIMMMNBCO = ALNNMLLBAKD(IOJPEFJHEJM, IOJPEFJHEJM.MPFHIJHNEIP, IOJPEFJHEJM.GEHDGIPELJC, IOJPEFJHEJM.GOOJKACKHMK, KLFLCLAAAAC.eEnemy, KBEBLHEANKM.EKCHDEJJGGA, BOANEGHBOGO);
		NJHIKBONBEH(IOJPEFJHEJM, eDAIMMMNBCO);
		IOJPEFJHEJM.KGOMPKAFNJO();
		eDAIMMMNBCO.ONFJGNOANJG(FPKLPEEMKJP.FIGJFNGFKKN(IOJPEFJHEJM));
		return eDAIMMMNBCO;
	}

	private void GDNEMFGAHJN(GEDOJPFMCMG LHNLBNABPBD)
	{
		if (!PDNLDPAIDCB.TryGetValue(LHNLBNABPBD.MBKFGKEGDKO, out var value))
		{
			value = global::CBJBMMNFNCJ<List<long>>.BPNNBLKPKGL();
			PDNLDPAIDCB.Add(LHNLBNABPBD.MBKFGKEGDKO, value);
		}
		value.Add(LHNLBNABPBD.GPNEDNDNELJ);
	}

	public EDAIMMMNBCO ALNNMLLBAKD(FOLIEOFGDCF IOJPEFJHEJM, uint LDFJDCILJAC, uint MFEDIPDEJIO, HGMCBKNLAEM BIHKLBCJIJH, KLFLCLAAAAC PAPJDGEPNMB, int MOOIAKONNFG, Transform NMMILDIJDLE = null, bool NGBDPOEPMGK = false, DPAAPGDMIKK JADDBLEJOEA = default(DPAAPGDMIKK), bool LDNLLAHEDIE = true, LOFAFFKBFAG NGCFMHOJJAH = default(LOFAFFKBFAG))
	{
		HBNAENDIDKG lJMIIGNOPLL = (LDNLLAHEDIE ? LKPKEOCIFAI.BFDPMJGGGML.GetDataById(LDFJDCILJAC).HBEGGIDJPLC : LKPKEOCIFAI.BFDPMJGGGML.GetDataById(LDFJDCILJAC));
		EDAIMMMNBCO eDAIMMMNBCO = new EDAIMMMNBCO(IOJPEFJHEJM);
		eDAIMMMNBCO.DNOKEFJFPGD(new OHMJJOBIMHE(lJMIIGNOPLL, MFEDIPDEJIO, BIHKLBCJIJH), PAPJDGEPNMB, !NGCFMHOJJAH.MPNFMKKAELO, !NGCFMHOJJAH.JGFHDKGGEGJ);
		eDAIMMMNBCO.OFDCHKDHHIF(JADDBLEJOEA);
		eDAIMMMNBCO.BPCMGOPACGG();
		DNOKEFJFPGD(IOJPEFJHEJM.GPNEDNDNELJ, eDAIMMMNBCO, MOOIAKONNFG, NMMILDIJDLE, NGBDPOEPMGK, NGCFMHOJJAH.CDKBOMJHPDC);
		return eDAIMMMNBCO;
	}

	public HCMEGELGGDA LPACIILKJGH(long MGCHOMNCHKJ)
	{
		if (CNLAJKMAGEP == null || CNLAJKMAGEP.Count == 0)
		{
			return null;
		}
		foreach (HCMEGELGGDA item in CNLAJKMAGEP)
		{
			if (item.GPNEDNDNELJ == MGCHOMNCHKJ)
			{
				return item;
			}
		}
		return null;
	}

	private void INKMBEFFHGM(HLBPMHHKNDN MJCKAFAFJCH)
	{
		switch (MJCKAFAFJCH.BMNIEEOHEIA)
		{
		case HLBPMHHKNDN.OKNLBMPGPDJ.Player:
		{
			IMIPKEGHHMP iMIPKEGHHMP2;
			if (LAGCEJFJMCP.TryGetValue(MJCKAFAFJCH.NEPGIDBICHN.EMELMHEJHPF.GPNEDNDNELJ, out var value) && value is IMIPKEGHHMP iMIPKEGHHMP)
			{
				iMIPKEGHHMP2 = iMIPKEGHHMP;
			}
			else
			{
				iMIPKEGHHMP2 = new IMIPKEGHHMP(PEIMNEINELE, MJCKAFAFJCH.NEPGIDBICHN, FEEBKCEFLHH.ePlayer);
				iMIPKEGHHMP2.ACEBDKOGKLG();
			}
			if (MJCKAFAFJCH.NEPGIDBICHN.EMELMHEJHPF.HPMLIOLJFFH == 1)
			{
				CGPBFHFDNOF.Add(iMIPKEGHHMP2);
			}
			CNLAJKMAGEP.Add(iMIPKEGHHMP2);
			break;
		}
		case HLBPMHHKNDN.OKNLBMPGPDJ.Enemy:
		{
			MJDGGFCLNLM mJDGGFCLNLM = new MJDGGFCLNLM(PEIMNEINELE, MJCKAFAFJCH.DMDLFEDPPDD.NCHPJCAHFPK, FEEBKCEFLHH.eEnemy);
			mJDGGFCLNLM.ACEBDKOGKLG();
			CNLAJKMAGEP.Add(mJDGGFCLNLM);
			break;
		}
		case HLBPMHHKNDN.OKNLBMPGPDJ.Summoned:
		{
			BALGKLDJEIK bALGKLDJEIK = new BALGKLDJEIK(PEIMNEINELE, MJCKAFAFJCH.MIPDEAGPMJL, FEEBKCEFLHH.eEnemy);
			bALGKLDJEIK.ACEBDKOGKLG();
			CNLAJKMAGEP.Add(bALGKLDJEIK);
			break;
		}
		}
	}

	public void PGBMGBBJCDC(StageSide JHFANBOIACB, List<GEDOJPFMCMG> PLDNADKNAIA)
	{
		StageSide stageSide = FEIGEFKHBMM.GIDOKNDIBFL(JHFANBOIACB);
		foreach (KeyValuePair<long, BALGKLDJEIK> item in PKNJPFPMGJM)
		{
			if ((stageSide & item.Value.HPMLIOLJFFH) == item.Value.HPMLIOLJFFH)
			{
				PLDNADKNAIA.Add(item.Value);
			}
		}
	}

	private void CIIBAHIJMGI(List<NCNLJOAEJGK> CJGGMGEDAPJ, List<NCNLJOAEJGK> KBEEHDFCNDL)
	{
		PJMCJFAEDFP pJMCJFAEDFP = null;
		foreach (NCNLJOAEJGK item in KBEEHDFCNDL)
		{
			if (pJMCJFAEDFP == null)
			{
				pJMCJFAEDFP = PEIMNEINELE.JINMJKMEGOE.HEKPCLACADD(item);
			}
			if (pJMCJFAEDFP.BJLHJLFKMMM(item) && pJMCJFAEDFP.NDINPIDCIKK(item) && !PEIMNEINELE.NAGCHEHLIDE.IELDPCDONIK(item.GPNEDNDNELJ) && !item.LJENIPPOOHC && !CJGGMGEDAPJ.Contains(item))
			{
				CJGGMGEDAPJ.Add(item);
			}
		}
	}

	private void EFJKBIHCEKD()
	{
		foreach (KeyValuePair<long, BIGJNAILOBD> item in DFAFDNLMAHN)
		{
			item.Value.ACEBDKOGKLG();
		}
		DFAFDNLMAHN.Clear();
		HKHGFEKIIDP.Clear();
	}

	public void BHENDENNKBB()
	{
		StageSide stageSide = Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB;
		List<long> list = global::CBJBMMNFNCJ<List<long>>.BPNNBLKPKGL();
		foreach (KeyValuePair<long, GEDOJPFMCMG> item in LAGCEJFJMCP)
		{
			if (item.Value is HCMEGELGGDA hCMEGELGGDA && hCMEGELGGDA.HPMLIOLJFFH != stageSide && !(item.Value is JLHMKBPLDGB) && !(item.Value is OAPGPFCGHPA))
			{
				list.Add(hCMEGELGGDA.GPNEDNDNELJ);
				hCMEGELGGDA.GCOIBHGFMOC();
			}
		}
		foreach (long item2 in list)
		{
			LAGCEJFJMCP.Remove(item2);
		}
		global::CBJBMMNFNCJ<List<long>>.ReleaseGlobal(list);
	}

	private JEMOHMDKCNI BDNGFNALJDF(OIHCGDHOFOO PCELDKIGMMP, HCMEGELGGDA IIPBFMBCHIO)
	{
		HGDAPNHKOBM hGDAPNHKOBM = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(IIPBFMBCHIO.MPFHIJHNEIP).HBEGGIDJPLC;
		if (hGDAPNHKOBM != null)
		{
			HGDAPNHKOBM hGDAPNHKOBM2 = hGDAPNHKOBM.DJLBNPHAHOE();
			if (PCELDKIGMMP.HAFNBBGCHFJ.NPKFEGFJDGB)
			{
				hGDAPNHKOBM2.HGNEHDNOFMH = 4u;
			}
			hGDAPNHKOBM2.FOBBAJEKPEC = PCELDKIGMMP.HAFNBBGCHFJ.FOBBAJEKPEC;
			DPAAPGDMIKK jADDBLEJOEA = default;
			JEMOHMDKCNI jEMOHMDKCNI = null;
			if (IIPBFMBCHIO is IMIPKEGHHMP iMIPKEGHHMP)
			{
				jEMOHMDKCNI = new EDAIMMMNBCO(PCELDKIGMMP);
				EBIOPCOGKMC eBIOPCOGKMC = iMIPKEGHHMP.EBIOPCOGKMC;
				if (eBIOPCOGKMC != null)
				{
					jADDBLEJOEA = eBIOPCOGKMC.KANONCMHDLH();
				}
			}
			else
			{
				jEMOHMDKCNI = new DNDFNJJACFM(PCELDKIGMMP);
			}
			jEMOHMDKCNI.DNOKEFJFPGD(new OHMJJOBIMHE(hGDAPNHKOBM2, PCELDKIGMMP.GEHDGIPELJC, PCELDKIGMMP.GOOJKACKHMK), KLFLCLAAAAC.eGun);
			if (jEMOHMDKCNI is EDAIMMMNBCO eDAIMMMNBCO)
			{
				eDAIMMMNBCO.OFDCHKDHHIF(jADDBLEJOEA);
				eDAIMMMNBCO.BPCMGOPACGG();
			}
			long num = jEMOHMDKCNI.GPNEDNDNELJ;
			string lOFOELMBDBM = $"{jEMOHMDKCNI.JLJJLHALGAD.name}_{jEMOHMDKCNI.GPNEDNDNELJ}";
			if (HFKJDPCFELG.TryGetValue(num, out var value))
			{
				if (value == null)
				{
					value = HIBMDGKDHCL.NDKNCMHFEBN(lOFOELMBDBM);
					NKPCJIMOOLG.HCACLDKOOCC($"创建model时在获取root缓存对象时，取到了空的trans，当前cache数量：{HFKJDPCFELG.Count}, 对象ID：{num}");
				}
				HIBMDGKDHCL.OPEKOIPIKJL(value.transform, jEMOHMDKCNI);
			}
			else
			{
				GameObject gameObject = HIBMDGKDHCL.NDKNCMHFEBN(lOFOELMBDBM);
				HIBMDGKDHCL.OPEKOIPIKJL(gameObject.transform, jEMOHMDKCNI, MLMFBAEMDBM: true);
				HFKJDPCFELG.Add(num, gameObject);
				jEMOHMDKCNI.FDDBKBEGBNL.SetParent(BOANEGHBOGO);
			}
			int mOOIAKONNFG = ((IIPBFMBCHIO.HPMLIOLJFFH == StageSide.Player1) ? KBEBLHEANKM.HFBHJCMDEBI : KBEBLHEANKM.EKCHDEJJGGA);
			jEMOHMDKCNI.IBHLNCGFODE(mOOIAKONNFG);
			if (!jEMOHMDKCNI.JLJJLHALGAD.name.Contains(PCELDKIGMMP.GPNEDNDNELJ.ToString()))
			{
				jEMOHMDKCNI.JLJJLHALGAD.name += PCELDKIGMMP.GPNEDNDNELJ;
			}
			LODCustomGroup lODCustomGroup = jEMOHMDKCNI.MCJFBKBCHEO;
			if (null != lODCustomGroup)
			{
				bool flag = PCELDKIGMMP.HAFNBBGCHFJ.IEHDNALLFLO;
				lODCustomGroup.FMIGCLBEFLP(1, BOGLNCMNGGG: false, flag);
				lODCustomGroup.MLMEEEDKBPA(DEGIKJNDPNE: true);
				lODCustomGroup.FOILKELLMPC(flag ? 1 : 0);
			}
			return jEMOHMDKCNI;
		}
		return null;
	}

	public void MHKGEBCFAKA(HGMCBKNLAEM OHOBGIGFMNL, CMHOPOPCEID JFAPFGPBLIB)
	{
		CIANMMCMAFI().MHKGEBCFAKA(OHOBGIGFMNL, JFAPFGPBLIB);
	}

	private void HOJCHHAOMME(GEDOJPFMCMG LHNLBNABPBD)
	{
		if (LHNLBNABPBD is HCMEGELGGDA hCMEGELGGDA)
		{
			hCMEGELGGDA?.GENJAPLEAPK();
		}
		if (LHNLBNABPBD is KMCFPLPHIFL aJCECMHHPDG)
		{
			FPKLPEEMKJP.MIAICPAECAA(aJCECMHHPDG);
		}
		if (!(LHNLBNABPBD is JLHMKBPLDGB jLHMKBPLDGB))
		{
			return;
		}
		foreach (OAPGPFCGHPA item in jLHMKBPLDGB.BONNJGHCNBD)
		{
			item.GENJAPLEAPK();
			FPKLPEEMKJP.MIAICPAECAA(item);
		}
	}

	public void AGOCBNJKFCJ()
	{
		foreach (KeyValuePair<uint, bool> item in PEIMNEINELE.NKGFNBPBCGI<FFLOGEICGNF>().FNNBMONBEJP())
		{
			DNJBEJGCEKM message = new DNJBEJGCEKM(101200u, false, item.Key);
			Singleton<MessageSystemEx>.Instance.SendMessage(message);
		}
		FPKLPEEMKJP.GCOIBHGFMOC();
		ILDJPOBDBON();
		OFDOKLFLNKE();
	}

	private void ALFCODKNEDA()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(609u, NBEFJDCLNJB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(25u, LKBLNBOGICP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101218u, HLMPIKBBPFL);
	}

	public HCMEGELGGDA MPDMMGLLOPI(HDMOGEFCEMI MJCKAFAFJCH)
	{
		HCMEGELGGDA hCMEGELGGDA = INMFPNAKENN(MJCKAFAFJCH);
		if (hCMEGELGGDA != null)
		{
			hCMEGELGGDA.FDCHEKJPFDJ(MJCKAFAFJCH);
			return hCMEGELGGDA;
		}
		return hCMEGELGGDA;
	}

	private HCMEGELGGDA HPLFLIMMGJE(GJFCLNLAPOK AELKCIIBIFL, bool BIAMBAMOOMC)
	{
		uint num = AELKCIIBIFL.JEIHABHDHOH.EMELMHEJHPF.JEPIDDBKLIN;
		if (PEIMNEINELE.PHOLBPNDNGM.BEPLNHDONMN(num))
		{
			long num2 = PEIMNEINELE.PHOLBPNDNGM.HIHGMJKGBID(num);
			Debug.LogError("地图点已经有人了" + num + "  ID:" + num2);
			return null;
		}
		MJDGGFCLNLM mJDGGFCLNLM = new MJDGGFCLNLM(PEIMNEINELE, AELKCIIBIFL, FEEBKCEFLHH.eEnemy);
		DBCBNICAPOI.Add(mJDGGFCLNLM.GPNEDNDNELJ, mJDGGFCLNLM);
		LAGCEJFJMCP.Add(mJDGGFCLNLM.GPNEDNDNELJ, mJDGGFCLNLM);
		LNGBBDDIHDE(mJDGGFCLNLM);
		GDNEMFGAHJN(mJDGGFCLNLM);
		if (!mJDGGFCLNLM.CPBHCKIFHKK)
		{
			POGKEMFKGDD(mJDGGFCLNLM);
			if (mJDGGFCLNLM.LHDLJFHBFHA.Type != 11)
			{
				FEMADGNPLAJ(mJDGGFCLNLM);
			}
		}
		else
		{
			mJDGGFCLNLM.NMCKJFPBEBM();
		}
		if (!BIAMBAMOOMC)
		{
			PEIMNEINELE.DBKDFKOEEIF.SendMessage(1u, mJDGGFCLNLM);
		}
		return mJDGGFCLNLM;
	}

	public JGLEJONPJJG KAGCIGNCNAO(NCNLJOAEJGK ADGAEJOCILH)
	{
		return OPBKGIGJJMN(ADGAEJOCILH);
	}

	public CIEPPHHPGIP BMDDJCLDBHA(long IHCHOJFOAAJ, long DEPPLCOKMHC, int JGMDHHKINJM, uint ADGAEJOCILH, KLFLCLAAAAC IHPGBEIMPGG)
	{
		HCMEGELGGDA hCMEGELGGDA = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(DEPPLCOKMHC);
		NJMGPBBOCHA nJMGPBBOCHA = new NJMGPBBOCHA();
		nJMGPBBOCHA.GPNEDNDNELJ = IHCHOJFOAAJ;
		nJMGPBBOCHA.JEPIDDBKLIN = ADGAEJOCILH;
		nJMGPBBOCHA.FDGBMNHFJAL = (int)hCMEGELGGDA.MCGAGLHLLPG;
		nJMGPBBOCHA.HPMLIOLJFFH = (int)hCMEGELGGDA.HPMLIOLJFFH;
		nJMGPBBOCHA.CBLHHMLLKCE = hCMEGELGGDA.CBLHHMLLKCE;
		nJMGPBBOCHA.BGNGHDPGLFL = hCMEGELGGDA.BGNGHDPGLFL;
		nJMGPBBOCHA.ABNKINHJJGO = hCMEGELGGDA.ABNKINHJJGO;
		nJMGPBBOCHA.KGBBPAOIJAE = hCMEGELGGDA.KGBBPAOIJAE;
		CIEPPHHPGIP cIEPPHHPGIP = new CIEPPHHPGIP(PEIMNEINELE, hCMEGELGGDA, nJMGPBBOCHA);
		JEMOHMDKCNI jEMOHMDKCNI;
		if (hCMEGELGGDA is JLHMKBPLDGB)
		{
			jEMOHMDKCNI = IDNJPKGMLHF(cIEPPHHPGIP, cIEPPHHPGIP.MPFHIJHNEIP, KBEBLHEANKM.EKCHDEJJGGA, BOANEGHBOGO);
		}
		else
		{
			DPAAPGDMIKK jADDBLEJOEA = default;
			if (hCMEGELGGDA is IMIPKEGHHMP iMIPKEGHHMP)
			{
				jADDBLEJOEA = iMIPKEGHHMP.EBIOPCOGKMC.KANONCMHDLH();
			}
			jEMOHMDKCNI = ALNNMLLBAKD(cIEPPHHPGIP, cIEPPHHPGIP.MPFHIJHNEIP, cIEPPHHPGIP.GEHDGIPELJC, cIEPPHHPGIP.GOOJKACKHMK, IHPGBEIMPGG, KBEBLHEANKM.HFBHJCMDEBI, BOANEGHBOGO, NGBDPOEPMGK: false, jADDBLEJOEA);
		}
		cIEPPHHPGIP.ALGJLJIOEGO(jEMOHMDKCNI);
		cIEPPHHPGIP.KGOMPKAFNJO();
		NJHIKBONBEH(cIEPPHHPGIP, jEMOHMDKCNI);
		return cIEPPHHPGIP;
	}

	public void DBGMCFJCLMG(List<HCMEGELGGDA> DCAPJGFNDFA, int PFNPEEJGDCC = 0, bool JEBIMNBBMDF = true)
	{
		DCAPJGFNDFA.Clear();
		foreach (KeyValuePair<long, GEDOJPFMCMG> item in DBCBNICAPOI)
		{
			if (item.Value is HCMEGELGGDA { GFBBPOKJGNF: GFBBPOKJGNF.kAlive } hCMEGELGGDA && hCMEGELGGDA.BNFMIPDHKBK == PFNPEEJGDCC)
			{
				DCAPJGFNDFA.Add(hCMEGELGGDA);
			}
		}
		if (!JEBIMNBBMDF)
		{
			return;
		}
		foreach (KeyValuePair<long, BALGKLDJEIK> item2 in PKNJPFPMGJM)
		{
			DCAPJGFNDFA.Add(item2.Value);
		}
	}

	public HCMEGELGGDA LDFIKPKCBHF(StageSide ECPLMNIMDGH)
	{
		foreach (KeyValuePair<long, GEDOJPFMCMG> item in DBCBNICAPOI)
		{
			if (item.Value is HCMEGELGGDA hCMEGELGGDA && hCMEGELGGDA.HPMLIOLJFFH == ECPLMNIMDGH && hCMEGELGGDA.GFBBPOKJGNF == GFBBPOKJGNF.kAlive)
			{
				return hCMEGELGGDA;
			}
		}
		return null;
	}
}
