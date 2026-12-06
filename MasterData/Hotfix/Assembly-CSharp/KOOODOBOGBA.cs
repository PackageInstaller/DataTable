using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using GF2.Audio.Component;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using Lobby.World;
using LogEngine;
using UI.MultiPlatform;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KOOODOBOGBA : global::MMAJNENNFBA<KOOODOBOGBA>
{
	[GFFHCFGPBIM]
	public interface FBONFBFHKLO
	{
		void FJCKNDEFDKB();

		void ENGADFKMDHK();

		void Update();

		void GCOIBHGFMOC();
	}

	[GFFHCFGPBIM]
	public interface POLJBBNDIJO : HFEFGBAGNHL
	{
		void BEDIDFFCCKD(CEPFGOGEGON.MCCHHLJGDBF DOOKDDOEPED);

		void ENGADFKMDHK();

		void OPFLMAJBFPE(Transform IIHMKDNGOAA, string KLPGHIAFNLC, bool CPCNGMIMIAG);

		void LKOLLIOIEBI();
	}

	[GFFHCFGPBIM]
	public interface HFEFGBAGNHL
	{
		void Update();

		void FJCKNDEFDKB();

		LACJHPEEBJD IHKLFBDIPGC(CEPFGOGEGON.MCCHHLJGDBF GOCMAJEGECE);

		void GCOIBHGFMOC();
	}

	public enum PNNCDPFBILP
	{
		ConvertIfTransformed = 1
	}

	public class GMLPMNKCHCO
	{
		public string LMHIGMEGCEM;

		public Type CCPPPGHAEBJ;

		public int NHKPCEKHMKG;

		public OPAIOHOAACK NPFPMHCCFCH;

		private string BKNHJMGIELM;

		public string DBGCAJNPJCA
		{
			get
			{
				if (BKNHJMGIELM == null)
				{
					LODPNJFOIBN nHKPCEKHMKG = (LODPNJFOIBN)NHKPCEKHMKG;
					BKNHJMGIELM = nHKPCEKHMKG.ToString();
				}
				return BKNHJMGIELM;
			}
		}

		public override string ToString()
		{
			return $"UIType: {NHKPCEKHMKG}  UIName: {DBGCAJNPJCA}  UIPath: {LMHIGMEGCEM}  FrameCount: {Time.frameCount}";
		}

		public GMLPMNKCHCO(int NEJIDECLNML, string IPHKEPIABKB, Type NBPIIMOMOIC, OPAIOHOAACK PNLEBMAMMPF = OPAIOHOAACK.None)
		{
			LMHIGMEGCEM = IPHKEPIABKB;
			CCPPPGHAEBJ = NBPIIMOMOIC;
			NHKPCEKHMKG = NEJIDECLNML;
			NPFPMHCCFCH = PNLEBMAMMPF;
		}
	}

	public class CEPFGOGEGON
	{
		[LCKEAHJOPBF(ONHPIAFNBKA.No)]
		public abstract class MCCHHLJGDBF : NBKGMEDHOHH
		{
			public enum DBINMACLOFB
			{
				Panel,
				Dialog
			}

			public enum APPKLJPNHMB
			{
				None,
				LoadResource,
				PreInit,
				Init,
				Show,
				Hide,
				Close
			}

			public enum BJKMCPFBHCH
			{
				None,
				StartShow,
				BackFromShow,
				RecoverShow,
				TopShow
			}

			[CompilerGenerated]
			private sealed class ECIOIMAKNAC
			{
				public MCCHHLJGDBF _003C_003E4__this;

				public JMONJFCHFJH task;

				public ECIOIMAKNAC()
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

				internal void FJCHMHLNNGC(string p, UnityEngine.Object a, object u, bool f)
				{
					_003C_003E4__this.KHFKMDGIENM(p, a, u, f);
					task.HHJFKIFEALP();
				}
			}

			[CompilerGenerated]
			private sealed class EKBGLJPCFHI
			{
				public MCCHHLJGDBF _003C_003E4__this;

				public bool isTop;

				internal void PPLCADAAAEP()
				{
					_003C_003E4__this.IMMBAAMFMKB(isTop);
				}

				public EKBGLJPCFHI()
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

			public static readonly Vector2 FIKDLBNHDPF = new Vector2(0f, 100000f);

			public static readonly uint KJFDAMMCLMK = 100000u;

			private NDLPBGGFIIO.LGLBLNOONJM EFALBOPLNMB;

			[CompilerGenerated]
			private DBINMACLOFB GGIBMDEDJKI__BackingField;

			[CompilerGenerated]
			private APPKLJPNHMB FFOFOBKPMKD__BackingField;

			[CompilerGenerated]
			private BJKMCPFBHCH DJJBOMGCMMH__BackingField;

			[CompilerGenerated]
			private OFPKOLFGBEM NLAFDHCNCFO__BackingField;

			[CompilerGenerated]
			private readonly GMLPMNKCHCO KPHICIEINLG__BackingField;

			[CompilerGenerated]
			private GameObject IBABLGDFIFO__BackingField;

			[CompilerGenerated]
			private RectTransform IGMOOJEBKMB__BackingField;

			[CompilerGenerated]
			private BMHIBLOJGNF PDEMNBCIHOJ__BackingField;

			protected CNHLOBBMOPE KOLLBCBJPCF;

			[CompilerGenerated]
			private readonly Transform DLGLPCHHOLF__BackingField;

			public List<Animator> FLHJBPEPDLF = new List<Animator>();

			public List<AniTime> KONOFHHMBJO = new List<AniTime>();

			public float GPMGPIDNPMK;

			[CompilerGenerated]
			private bool MODCHPEPAGD__BackingField;

			private string MAMBPCCHNNL;

			private UISortingOrderController EHGEKLHBPFM;

			private GrabScreen DAKBCONMIJH;

			private bool MECNJAOHGGH;

			private bool JNMDFEOCMCM;

			public bool CLNLFMDNKOK = true;

			public bool NIJBHLMPMMB = true;

			public bool OIHOGBPKLCN = true;

			public bool HKAMBHHCFPJ;

			public bool JOPIGIHHEAL = true;

			private bool GFPJLNCJDIM = true;

			[CompilerGenerated]
			private readonly CEPFGOGEGON OOLPGBOPIJJ__BackingField;

			private Action<object> AGABKABBFPB;

			public bool IFGEENAEJBN = true;

			private FBMPDBBFMNK CAKPGBGFNNC;

			public bool EIJFLKEIEOB = true;

			public bool JOOIAKEOBAJ;

			public bool JIMBEGHOAAG = true;

			public bool KOGMNNPOCNG = true;

			[CompilerGenerated]
			private bool KIGEKEPLOHO__BackingField = true;

			[CompilerGenerated]
			private bool HMCCDCPLLHM__BackingField = true;

			public bool BCKEDHDEJEE = true;

			public bool NGHOELNANMG;

			public bool IMMLLBMFILL;

			public bool AMJABJPOCMD;

			public bool GEDJJPDIMKK;

			public bool HCGJJMJDFFO = true;

			public string HKDHPAFFEMK = string.Empty;

			public float ABJOGHMAAGF;

			public float FMJOMFFIMOC = float.MaxValue;

			private float HCJIGCKPHLG;

			private bool MLIOBKPNLPJ = true;

			protected LNAPIEODEEL KMFCALOKEKL;

			private float HDAEDPACDOO;

			private float ADKMGNCHAAA;

			private float LPLMKINKCOO;

			private bool JFNDNOGGGBM;

			private bool LLGDNKBLCHB;

			private float DKNAFMFKNAL = 0.6f;

			private JAPAIAIOMDE[] NJJNJLLAAAC;

			private List<UISortingOrderController> LFGDKJKENBH;

			private readonly Dictionary<uint, List<AADMMJGCHJK>> OGJFEBHPELH = new Dictionary<uint, List<AADMMJGCHJK>>();

			private readonly List<AJKNCHEJGEA> ADDIPKADOIF = new List<AJKNCHEJGEA>();

			private readonly List<ELFHGMIKNKC> BOIPBOMNJDE = new List<ELFHGMIKNKC>();

			protected UIKeyboardEventMono FINKHLOPAKI;

			[CompilerGenerated]
			private bool GODGDHEJPEF__BackingField = true;

			[CompilerGenerated]
			private bool AHBCEFJGMMG__BackingField;

			[CompilerGenerated]
			private readonly bool NGBFICMNKMC__BackingField = true;

			public Transform JLEPJNOJLJG;

			private HIDInputBindMainPage FPLHCKBICIP;

			[CompilerGenerated]
			private bool OFGLEKEOPEB__BackingField;

			private float IHLKDDPCANC;

			[CompilerGenerated]
			private bool ONMNAEONLBI__BackingField;

			private readonly Dictionary<string, object> APKAGBMFIDC = new Dictionary<string, object>();

			public NDLPBGGFIIO.LGLBLNOONJM GINPFLDOAEN => EFALBOPLNMB;

			public DBINMACLOFB NLCEOGLCJCH
			{
				[CompilerGenerated]
				get
				{
					return GGIBMDEDJKI__BackingField;
				}
				[CompilerGenerated]
				set
				{
					GGIBMDEDJKI__BackingField = value;
				}
			}

			public APPKLJPNHMB BFNMHCFDELN
			{
				[CompilerGenerated]
				get
				{
					return FFOFOBKPMKD__BackingField;
				}
				[CompilerGenerated]
				protected set
				{
					FFOFOBKPMKD__BackingField = value;
				}
			}

			public BJKMCPFBHCH LHDBHFGNLEJ
			{
				[CompilerGenerated]
				get
				{
					return DJJBOMGCMMH__BackingField;
				}
				[CompilerGenerated]
				protected set
				{
					DJJBOMGCMMH__BackingField = value;
				}
			}

			public OFPKOLFGBEM LNLDGGEBFHI
			{
				[CompilerGenerated]
				get
				{
					return NLAFDHCNCFO__BackingField;
				}
				[CompilerGenerated]
				set
				{
					NLAFDHCNCFO__BackingField = value;
				}
			}

			public GMLPMNKCHCO LLODOHKONNJ
			{
				[CompilerGenerated]
				get
				{
					return KPHICIEINLG__BackingField;
				}
			}

			public GameObject MLLNNPOCEDM
			{
				[CompilerGenerated]
				get
				{
					return IBABLGDFIFO__BackingField;
				}
				[CompilerGenerated]
				private set
				{
					IBABLGDFIFO__BackingField = value;
				}
			}

			public RectTransform MJNHLHOIFMD
			{
				[CompilerGenerated]
				get
				{
					return IGMOOJEBKMB__BackingField;
				}
				[CompilerGenerated]
				private set
				{
					IGMOOJEBKMB__BackingField = value;
				}
			}

			public BMHIBLOJGNF MMCIMBBDCPD
			{
				[CompilerGenerated]
				get
				{
					return PDEMNBCIHOJ__BackingField;
				}
				[CompilerGenerated]
				private set
				{
					PDEMNBCIHOJ__BackingField = value;
				}
			}

			protected Transform EANLGNOHIBE
			{
				[CompilerGenerated]
				get
				{
					return DLGLPCHHOLF__BackingField;
				}
			}

			public bool HHGKCNAGDMH
			{
				[CompilerGenerated]
				get
				{
					return MODCHPEPAGD__BackingField;
				}
				[CompilerGenerated]
				private set
				{
					MODCHPEPAGD__BackingField = value;
				}
			}

			public bool MKCMKDOOEJJ => GFPJLNCJDIM;

			public CEPFGOGEGON LIAFHLEDHLB
			{
				[CompilerGenerated]
				get
				{
					return OOLPGBOPIJJ__BackingField;
				}
			}

			public OFPKOLFGBEM HFAKLOGEFPC => LIAFHLEDHLB.GKKGIDAEMFK;

			public FBMPDBBFMNK IEFJJDIPBFP
			{
				get
				{
					if (CAKPGBGFNNC == null)
					{
						CAKPGBGFNNC = FBMPDBBFMNK.CJKIPEDAGOD(this, KMFCALOKEKL);
					}
					return CAKPGBGFNNC;
				}
			}

			public bool AIFBHMMBMNM
			{
				[CompilerGenerated]
				get
				{
					return KIGEKEPLOHO__BackingField;
				}
				[CompilerGenerated]
				set
				{
					KIGEKEPLOHO__BackingField = value;
				}
			}

			public bool EBJFCANJLLO
			{
				[CompilerGenerated]
				get
				{
					return HMCCDCPLLHM__BackingField;
				}
				[CompilerGenerated]
				set
				{
					HMCCDCPLLHM__BackingField = value;
				}
			}

			public bool PDOHBMDKNGL
			{
				[CompilerGenerated]
				get
				{
					return GODGDHEJPEF__BackingField;
				}
				[CompilerGenerated]
				private set
				{
					GODGDHEJPEF__BackingField = value;
				}
			}

			public bool FDGMEDJLBBA
			{
				[CompilerGenerated]
				get
				{
					return AHBCEFJGMMG__BackingField;
				}
				[CompilerGenerated]
				protected set
				{
					AHBCEFJGMMG__BackingField = value;
				}
			}

			public virtual bool LIDLINKOLDF
			{
				[CompilerGenerated]
				get
				{
					return NGBFICMNKMC__BackingField;
				}
			}

			public HIDInputBindMainPage KFGDDBKEIMF => FPLHCKBICIP;

			public bool HCAHDADMPJC
			{
				[CompilerGenerated]
				get
				{
					return OFGLEKEOPEB__BackingField;
				}
				[CompilerGenerated]
				set
				{
					OFGLEKEOPEB__BackingField = value;
				}
			}

			public bool BDMIKEEGEHP
			{
				[CompilerGenerated]
				get
				{
					return ONMNAEONLBI__BackingField;
				}
				[CompilerGenerated]
				private set
				{
					ONMNAEONLBI__BackingField = value;
				}
			}

			protected virtual void HEKGDJBHLCE()
			{
			}

			public bool PKGJAAIHMPH(string FGLIGEOLJLN)
			{
				if (Singleton<FBMILMFLJFI>.Instance.KDPEOLDOFIM == OPAIOHOAACK.DarKov)
				{
					return false;
				}
				if (!string.IsNullOrEmpty(FGLIGEOLJLN))
				{
					RepeatedField<string> repeatedField = LKPKEOCIFAI.MIMNIEJBLCO.KJPFFIAGAPP;
					if (repeatedField != null)
					{
						foreach (string item in repeatedField)
						{
							if (item == FGLIGEOLJLN)
							{
								return false;
							}
						}
					}
				}
				return true;
			}

			public void GLLEICKCLEP(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB)
			{
				if (IHLKDDPCANC >= GPMGPIDNPMK)
				{
					CALAGKJPPDG.HHJFKIFEALP();
				}
				IHLKDDPCANC += Time.deltaTime;
			}

			public bool LHDDJDPHNAC()
			{
				if (BFNMHCFDELN == APPKLJPNHMB.Show && LHDBHFGNLEJ != BJKMCPFBHCH.None && !BDMIKEEGEHP)
				{
					return !EAAMCFOODFJ();
				}
				return false;
			}

			protected AJKNCHEJGEA JMNKAHAFJKC(float PBJNMIALFIJ, Action<object> PLMHMFLBDJA, object DMLAAAJAFLL = null, int HCCFOHLOPNL = 1)
			{
				AJKNCHEJGEA aJKNCHEJGEA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(PBJNMIALFIJ, PLMHMFLBDJA, DMLAAAJAFLL, HCCFOHLOPNL);
				ADDIPKADOIF.Add(aJKNCHEJGEA);
				return aJKNCHEJGEA;
			}

			private void GNJOFPKKHIK()
			{
				MLLNNPOCEDM.GetComponentsInChildren(includeInactive: true, KONOFHHMBJO);
				FLHJBPEPDLF.Clear();
				foreach (AniTime item in KONOFHHMBJO)
				{
					if (item.HOBEMOAPPDO != null)
					{
						item.HOBEMOAPPDO.enabled = false;
						FLHJBPEPDLF.Add(item.HOBEMOAPPDO);
					}
					if (item.BOCJELACBBO > HDAEDPACDOO)
					{
						HDAEDPACDOO = item.BOCJELACBBO;
					}
					if (item.m_FadeOutTime > ABJOGHMAAGF)
					{
						ABJOGHMAAGF = item.m_FadeOutTime;
					}
				}
			}

			public void IPGNPJKPMJE(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB)
			{
				if (ADKMGNCHAAA >= ABJOGHMAAGF)
				{
					IAADGMJOODK();
					CALAGKJPPDG.HHJFKIFEALP();
				}
				if (JFNDNOGGGBM)
				{
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.FGLGFBEBNIC(1f - (ABJOGHMAAGF - ADKMGNCHAAA) / DKNAFMFKNAL);
				}
				ADKMGNCHAAA += Time.deltaTime;
			}

			protected void FJCKNDEFDKB(JMONJFCHFJH CALAGKJPPDG, Action EKKHGACDHMG, uint EBIKBKEKOHI, bool MLNFLJBMEDG, bool CBDNGHFCGKO = true, bool HFAJALPMFHP = false, bool JCCLEODEMJH = true, bool LKKLGKDGOHD = false)
			{
				LoggerHelper.Info($"[UI - {EKKHGACDHMG?.Method.Name}] {this}");
				BFNMHCFDELN = APPKLJPNHMB.Show;
				if (NGHOELNANMG)
				{
					CFPLPPJHHFG(CBDNGHFCGKO);
				}
				CAKPGBGFNNC?.FJCKNDEFDKB();
				MonoFindChildFadeManager[] componentsInChildren = MLLNNPOCEDM.GetComponentsInChildren<MonoFindChildFadeManager>();
				foreach (MonoFindChildFadeManager obj in componentsInChildren)
				{
					obj.enabled = false;
					obj.enabled = true;
				}
				ScrollFade[] componentsInChildren2 = MLLNNPOCEDM.GetComponentsInChildren<ScrollFade>();
				foreach (ScrollFade obj2 in componentsInChildren2)
				{
					obj2.enabled = false;
					obj2.enabled = true;
				}
				MJNHLHOIFMD.anchoredPosition = Vector2.zero;
				MJNHLHOIFMD.localPosition = MJNHLHOIFMD.localPosition.NPJBGKIHKBB(0f);
				foreach (Animator item in FLHJBPEPDLF)
				{
					if (null != item)
					{
						item.enabled = true;
						item.Rebind();
					}
				}
				if (JCCLEODEMJH)
				{
					NBHMHMBKFDF();
				}
				if (MLNFLJBMEDG)
				{
					NAAGABEDAGC(HCJBCKHMBFB.Show);
				}
				if (EBIKBKEKOHI == 1424)
				{
					APKAGBMFIDC.Clear();
					APKAGBMFIDC.Add("IsByShowUIGroup", LKKLGKDGOHD);
					Singleton<MessageSystemEx>.Instance.SendMessage(1441u, BCKEDHDEJEE, LLODOHKONNJ, APKAGBMFIDC);
					APKAGBMFIDC.Clear();
				}
				try
				{
					EKKHGACDHMG?.Invoke();
					if (EBIKBKEKOHI == 1424)
					{
						APKAGBMFIDC.Clear();
						APKAGBMFIDC.Add("IsByShowUIGroup", LKKLGKDGOHD);
						Singleton<MessageSystemEx>.Instance.SendMessage(1449u, BCKEDHDEJEE, LLODOHKONNJ, APKAGBMFIDC);
						APKAGBMFIDC.Clear();
					}
					if (EBIKBKEKOHI != 0)
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(EBIKBKEKOHI, HCGJJMJDFFO, LLODOHKONNJ);
					}
				}
				catch (Exception message)
				{
					HHGKCNAGDMH = true;
					LoggerHelper.Error(message);
					IDDDFKPGKLI();
				}
				if (KONOFHHMBJO.Count == 0)
				{
					CALAGKJPPDG?.HHJFKIFEALP();
					CFHCDPHLFGL();
					HKEPMBHPAAN();
				}
				HCJIGCKPHLG = 0f;
				try
				{
					Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB?.EGKKOMFFJDB(this);
				}
				catch (Exception ex)
				{
					LoggerHelper.Error("OnUIShow Execute Error:" + ex);
				}
				LLGDNKBLCHB = HFAJALPMFHP;
				MLIOBKPNLPJ = HDAEDPACDOO < 0f;
				if ((!BCKEDHDEJEE & MLNFLJBMEDG) && NJJNJLLAAAC != null)
				{
					JAPAIAIOMDE[] nJJNJLLAAAC = NJJNJLLAAAC;
					for (int i = 0; i < nJJNJLLAAAC.Length; i++)
					{
						nJJNJLLAAAC[i].EMIDGKKCKEG();
					}
				}
			}

			public virtual void JOPPADKJNAB(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB)
			{
				BFNMHCFDELN = APPKLJPNHMB.PreInit;
			}

			public void CEKNHAPFAOK()
			{
				if (FPLHCKBICIP != null)
				{
					FPLHCKBICIP.IBNJIPPNIJI(LIAFHLEDHLB.GKKGIDAEMFK);
					FPLHCKBICIP.BFGEOJCDCFD(LNLDGGEBFHI);
					FPLHCKBICIP.IJHDOHIDJAF();
				}
			}

			public void JDODBAOFDOD(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB)
			{
				if (HDAEDPACDOO >= 0f)
				{
					FMJOMFFIMOC = Time.realtimeSinceStartup;
				}
				LIAFHLEDHLB.BEFLFFJGOFD(this);
				CFHCDPHLFGL();
				CALAGKJPPDG.HHJFKIFEALP();
			}

			public void FCHGPGONDMM(bool KGLHBNLBMMA)
			{
				if (!(MJNHLHOIFMD == null))
				{
					GFPJLNCJDIM = KGLHBNLBMMA;
					MJNHLHOIFMD.anchoredPosition = (KGLHBNLBMMA ? Vector2.zero : FIKDLBNHDPF);
					DGMIHEGPOFM(!KGLHBNLBMMA);
					JFPNILIKICL(!KGLHBNLBMMA);
				}
			}

			public void GCOIBHGFMOC()
			{
				LoggerHelper.Info($"[UI - Release] {this}");
				BFNMHCFDELN = APPKLJPNHMB.Close;
				MHEEICBDOEE();
				OPBHFGMBFMC();
				MLLNNPOCEDM = null;
				HHGKCNAGDMH = false;
				PDOHBMDKNGL = true;
				Singleton<KOOODOBOGBA>.Instance.MBPEOKAABPB.Remove(this);
			}

			public void NLJLMGHHEFG(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB)
			{
				DCKJFOOFMOF(CALAGKJPPDG, LCHDHKPOFMB, HFAJALPMFHP: false, LKKLGKDGOHD: true);
			}

			public void HIKNKDMICKJ()
			{
				if (MLLNNPOCEDM != null && KOLLBCBJPCF is UIKeyboardEventMono uIKeyboardEventMono)
				{
					uIKeyboardEventMono.enabled = false;
				}
				OOCBIHBMDFA();
				BDMIKEEGEHP = true;
			}

			public int GNFDKJFLNKC(int LNEKGKCMAKI)
			{
				if (EHGEKLHBPFM == null)
				{
					return LNEKGKCMAKI;
				}
				EHGEKLHBPFM.PrefabRelativeSortingOrder = LNEKGKCMAKI;
				return EHGEKLHBPFM.GNFDKJFLNKC();
			}

			public void OOBMAFNFHCM()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xB2*/;
			}

			public void EIDPDFOLFJB()
			{
				if (!JOOIAKEOBAJ && FPLHCKBICIP != null)
				{
					FPLHCKBICIP.IBNJIPPNIJI(LIAFHLEDHLB.GKKGIDAEMFK);
					FPLHCKBICIP.BFGEOJCDCFD(LNLDGGEBFHI);
					FPLHCKBICIP.LOBPLAJMABN();
				}
			}

			public void BNMIMODLHDJ(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB)
			{
				BNMIMODLHDJ(CALAGKJPPDG, LCHDHKPOFMB, false);
			}

			protected void MLMKNPCIAIB<T>(T PAPJDGEPNMB, AADMMJGCHJK IAAGNCCAAII) where T : Enum
			{
				uint hashCode = (uint)PAPJDGEPNMB.GetHashCode();
				MLMKNPCIAIB(hashCode, IAAGNCCAAII);
			}

			public void MCJJBEODDJK()
			{
				CCCEDIBMMAM();
				OBKOIINDKHH();
			}

			protected virtual void LNECCNIEEFD(bool NGADOECMJMP)
			{
			}

			public void IEGDNDPFEPM()
			{
				FGIGFEIJEMG();
			}

			public void LPGHBBNLIFA(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB)
			{
				BFNMHCFDELN = APPKLJPNHMB.Init;
				DAKBCONMIJH = MLLNNPOCEDM.GetComponentInChildren<GrabScreen>();
				NJJNJLLAAAC = MLLNNPOCEDM.GetComponentsInChildren<JAPAIAIOMDE>();
				DEAIFKIFHHD();
				OBFKJGEBIBN();
				GNJOFPKKHIK();
				JNMDFEOCMCM = false;
				EHGEKLHBPFM = MLLNNPOCEDM.GetComponent<UISortingOrderController>();
				if (EHGEKLHBPFM == null)
				{
					EHGEKLHBPFM = MLLNNPOCEDM.AddComponent<UISortingOrderController>();
					PBOPFMCBNLN();
				}
				PFAAKHIKAEO();
				EJHFIKILGHD();
				IAEHLPHIMJK();
				FFIGGOKGCLM();
				if (HCGJJMJDFFO)
				{
					INBCAKGPCNG();
				}
				CAKPGBGFNNC?.JPCFHINBFMJ.KEJPNJJNEFB();
				FAGHHFMMNLH();
				if (NLCEOGLCJCH == DBINMACLOFB.Panel)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(1960u, null);
				}
			}

			protected virtual bool DCEEIGCJBFN()
			{
				return true;
			}

			public bool HNHAGKEOPNA()
			{
				if (FPLHCKBICIP != null)
				{
					return FPLHCKBICIP.CNHFFANOGKF();
				}
				return false;
			}

			protected virtual void FGIGFEIJEMG()
			{
			}

			public bool GJJNCJAEFFI()
			{
				GPMGPIDNPMK = JOAAKFCOFED();
				IHLKDDPCANC = 0f;
				return GPMGPIDNPMK > 0f;
			}

			public void CCCEDIBMMAM()
			{
				LoggerHelper.Info($"[UI - PlayFadeIn {this}");
				if (!Singleton<KOOODOBOGBA>.Instance.JLFPOIIBFIG())
				{
					return;
				}
				if (FLHJBPEPDLF != null)
				{
					foreach (Animator item in FLHJBPEPDLF)
					{
						if (!item)
						{
							continue;
						}
						for (int i = 0; i < item.layerCount; i++)
						{
							AnimatorStateInfo currentAnimatorStateInfo = item.GetCurrentAnimatorStateInfo(i);
							if (currentAnimatorStateInfo.IsTag("FadeIn"))
							{
								item.Play(currentAnimatorStateInfo.shortNameHash, i, 0f);
							}
						}
					}
				}
				if (NJJNJLLAAAC != null)
				{
					JAPAIAIOMDE[] nJJNJLLAAAC = NJJNJLLAAAC;
					for (int j = 0; j < nJJNJLLAAAC.Length; j++)
					{
						nJJNJLLAAAC[j]?.EMIDGKKCKEG();
					}
				}
				NAAGABEDAGC(HCJBCKHMBFB.Show);
			}

			private void PBOPFMCBNLN()
			{
				if (LFGDKJKENBH == null)
				{
					LFGDKJKENBH = new List<UISortingOrderController>();
					MLLNNPOCEDM.transform.GetComponentsInChildren(includeInactive: false, LFGDKJKENBH);
				}
				for (int i = 0; i < LFGDKJKENBH.Count; i++)
				{
					UISortingOrderController uISortingOrderController = LFGDKJKENBH.get_Item(i);
					if (uISortingOrderController != null)
					{
						uISortingOrderController.JLIHDMMCKED();
					}
				}
			}

			public void PPEECBMDONI(NDLPBGGFIIO.LGLBLNOONJM PIBBIEDCDKL)
			{
				EFALBOPLNMB |= PIBBIEDCDKL;
			}

			public int ONMBCBPIBGH()
			{
				if (EHGEKLHBPFM == null)
				{
					return 0;
				}
				return EHGEKLHBPFM.ONMBCBPIBGH();
			}

			protected MCCHHLJGDBF(CEPFGOGEGON NLNIODAMACF, GMLPMNKCHCO BCKBCLNABKG, BMHIBLOJGNF BLBAOLKJKLI)
			{
				BFNMHCFDELN = APPKLJPNHMB.None;
				KPHICIEINLG__BackingField = BCKBCLNABKG;
				MMCIMBBDCPD = BLBAOLKJKLI;
				OOLPGBOPIJJ__BackingField = NLNIODAMACF;
				NGHOELNANMG = NLNIODAMACF.GKKGIDAEMFK == OFPKOLFGBEM.BattleUI;
				DLGLPCHHOLF__BackingField = NLNIODAMACF.MDEPMEOHBIF();
				MAMBPCCHNNL = MJIJKFCABAJ.DLCPFMHJONN(LLODOHKONNJ.LMHIGMEGCEM);
				KMFCALOKEKL = HOMJKCMHFCE.AHPLILOIMNG(LLODOHKONNJ.NHKPCEKHMKG);
				GEDJJPDIMKK = BLBAOLKJKLI.GEDJJPDIMKK;
				OOCBIHBMDFA();
			}

			public void PPEECBMDONI(NDLPBGGFIIO.LGLBLNOONJM PIBBIEDCDKL, bool OLNJLCGMCGL)
			{
				if (OLNJLCGMCGL)
				{
					PPEECBMDONI(PIBBIEDCDKL);
				}
				else
				{
					HDGMJJBBEHM(PIBBIEDCDKL);
				}
			}

			public void PIAKAGOBOBF()
			{
				NBHMHMBKFDF();
			}

			protected virtual bool ADOODEMNNML()
			{
				return true;
			}

			private void DEAIFKIFHHD()
			{
				if (!MLLNNPOCEDM.TryGetComponent<CNHLOBBMOPE>(out KOLLBCBJPCF))
				{
					KOLLBCBJPCF = MLLNNPOCEDM.AddComponent<UIKeyboardEventMono>();
					KOLLBCBJPCF.BIKFKNAMNIA(LLODOHKONNJ.NHKPCEKHMKG);
				}
				if (KOLLBCBJPCF is UIKeyboardEventMono uIKeyboardEventMono)
				{
					uIKeyboardEventMono.enabled = true;
				}
				Singleton<BOKKNKBDPAP>.Instance.PDBDLCAKJLP(this, KOLLBCBJPCF);
			}

			public bool INENOKDFMBI()
			{
				if (BDMIKEEGEHP)
				{
					return false;
				}
				if (Singleton<KOOODOBOGBA>.Instance.NHBKFPJPKDB())
				{
					return false;
				}
				bool flag = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(OFPKOLFGBEM.Default).IDLOKGAFPPL;
				bool flag2 = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(OFPKOLFGBEM.BattleUI).IDLOKGAFPPL;
				if (flag | flag2)
				{
					return false;
				}
				return HCDKEKMLENA();
			}

			private void IAEHLPHIMJK()
			{
				Transform transform = MMJCJHGDHGJ.ELKJBCBJPNG(MLLNNPOCEDM.transform, "BtnHome");
				if (!(transform != null))
				{
					return;
				}
				bool flag = KMFCALOKEKL == null || KMFCALOKEKL.LEJKIPMNPJH == 0;
				HNPDKPBBNJF.EJIOKCJNFOL(transform.gameObject, flag);
				if (!flag)
				{
					return;
				}
				UIContainer component = transform.GetComponent<UIContainer>();
				if (component != null)
				{
					MHCKECCEIAH.DCCGIKDBLPO(component.BAELAHFIHKD().gameObject).onClick = (GameObject go) =>
					{
						_ = 3;
						/*Error near IL_0001: Unknown opcode: 0xEC*/;
					};
				}
				Transform transform2 = MMJCJHGDHGJ.ELKJBCBJPNG(transform, "Btn_Content");
				if (transform2 != null)
				{
					Transform[] componentsInChildren = transform2.GetComponentsInChildren<Transform>(includeInactive: true);
					foreach (Transform transform3 in componentsInChildren)
					{
						if (transform3.name == "UIGuideBoxNew_Effect02_B(Clone)")
						{
							Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(transform3.gameObject);
							break;
						}
					}
				}
				bool flag2 = false;
				foreach (uint item in Singleton<AccountNetCmdHandler>.Instance.FGPAALCAOAD)
				{
					if (LKPKEOCIFAI.KLJENOKHPAH.GetDataById(item).NKMJJELIHJL == 1)
					{
						flag2 = true;
					}
				}
				if (flag2 && transform2 != null)
				{
					(Singleton<JIHMNDGPNMF>.Instance.ADJKJMFNNEE("UIGuideBoxNew_Effect02_B") as GameObject).transform.SetParent(transform2);
				}
			}

			protected void AMPEMJFJIOK()
			{
				Transform transform = MMJCJHGDHGJ.ELKJBCBJPNG(MLLNNPOCEDM.transform, "Btn_Close");
				if (!transform)
				{
					return;
				}
				Button component = transform.GetComponent<Button>();
				if (!component)
				{
					return;
				}
				ButtonSoundController[] components = component.GetComponents<ButtonSoundController>();
				foreach (ButtonSoundController buttonSoundController in components)
				{
					if (!buttonSoundController.IsGFButton)
					{
						CGBMGEDJEOK.GIHGGCIHBLK(buttonSoundController.soundID, null, null, null, null, null, 1f, OEHIBBCOGFI: true);
					}
				}
			}

			protected virtual void IAADGMJOODK()
			{
				BFNMHCFDELN = APPKLJPNHMB.Hide;
				Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB?.BBFCNOCJFFF(this);
				if (MJNHLHOIFMD != null)
				{
					MJNHLHOIFMD.anchoredPosition = FIKDLBNHDPF;
					MJNHLHOIFMD.localPosition = MJNHLHOIFMD.localPosition.NPJBGKIHKBB(KJFDAMMCLMK);
				}
				if (JFNDNOGGGBM)
				{
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.FGLGFBEBNIC(1f);
					JFNDNOGGGBM = false;
				}
				foreach (Animator item in FLHJBPEPDLF)
				{
					if (item != null)
					{
						item.enabled = false;
					}
				}
				Singleton<MessageSystemEx>.Instance.SendMessage(1305u, null, LLODOHKONNJ.DBGCAJNPJCA);
				Singleton<MessageSystemEx>.Instance.SendMessage(301108u, null, LLODOHKONNJ);
			}

			protected virtual void INBCAKGPCNG()
			{
			}

			public bool OLMPADPKALC()
			{
				if (BDMIKEEGEHP)
				{
					return false;
				}
				if (Singleton<KOOODOBOGBA>.Instance.NHBKFPJPKDB())
				{
					return false;
				}
				bool flag = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(OFPKOLFGBEM.Default).IDLOKGAFPPL;
				bool flag2 = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(OFPKOLFGBEM.BattleUI).IDLOKGAFPPL;
				if (flag | flag2)
				{
					return false;
				}
				return DCEEIGCJBFN();
			}

			protected virtual void EHGDEJNJBGA()
			{
			}

			public void Update()
			{
				if (!BDMIKEEGEHP)
				{
					LKOLLIOIEBI();
					GPMDHIIDMOC();
					CAKPGBGFNNC?.Update();
				}
			}

			public bool EEENOLIEOEE()
			{
				return ADOODEMNNML();
			}

			protected virtual void LKOLLIOIEBI()
			{
			}

			private void CFPLPPJHHFG(bool NMBFAHLNFFF)
			{
				if (this is GDKGLKCMGFB && !NMBFAHLNFFF)
				{
					LoggerHelper.Info($"[UI - SetMainCamera] 无视Loading界面设置 {this}");
					return;
				}
				if (HFAKLOGEFPC == OFPKOLFGBEM.Tutorial)
				{
					LoggerHelper.Info($"[UI - SetMainCamera] 无视Tutorial层设置 {this}");
					return;
				}
				LoggerHelper.Info($"[UI - SetMainCamera] Enable:{NMBFAHLNFFF}  {this}");
				Singleton<KOOODOBOGBA>.Instance.CFPLPPJHHFG(NMBFAHLNFFF);
			}

			protected void CPABNECANMF(KeyCode CLPIBAHMDDP, Button ILBHDFODPJI, bool JAHJKNABLFO = false, bool ADJFHOJCFBL = false)
			{
				if (FINKHLOPAKI == null)
				{
					FINKHLOPAKI = MLLNNPOCEDM.GetComponent<UIKeyboardEventMono>();
				}
				FINKHLOPAKI.FIEKLPCOAKP(CLPIBAHMDDP, ILBHDFODPJI, JAHJKNABLFO, ADJFHOJCFBL);
			}

			private void LHLCMKDCBDH()
			{
				if (KOLLBCBJPCF == null)
				{
					LoggerHelper.Error(MLLNNPOCEDM.name + " 没有绑定UIKeyboardEvent!");
					return;
				}
				KOLLBCBJPCF.CPABNECANMF(KeyCode.Escape, MAOEINAPANH);
				FPLHCKBICIP.GMNOJACAHDO(MAOEINAPANH);
			}

			private void IDDDFKPGKLI()
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1412u, null, LLODOHKONNJ);
			}

			public void DCBHBOOGEOM(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB, bool HFAJALPMFHP = false)
			{
				LHDBHFGNLEJ = BJKMCPFBHCH.BackFromShow;
				FJCKNDEFDKB(CALAGKJPPDG, CADMIGPKNIM, 1425u, MLNFLJBMEDG: true, CBDNGHFCGKO: true, HFAJALPMFHP);
			}

			public void DLODMMBEMDK(bool NGADOECMJMP)
			{
				if (PDOHBMDKNGL != NGADOECMJMP)
				{
					PDOHBMDKNGL = NGADOECMJMP;
					if (PDOHBMDKNGL)
					{
						NBGDMGDLJHG();
					}
					else
					{
						OOCBIHBMDFA();
					}
					LNECCNIEEFD(NGADOECMJMP);
				}
			}

			public void BNMIMODLHDJ(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB, bool HFAJALPMFHP = false)
			{
				LoggerHelper.Info($"[UI - Hide] {this}");
				if (MLLNNPOCEDM == null)
				{
					CALAGKJPPDG.HHJFKIFEALP();
					return;
				}
				JOMFCMNLFGK();
				DDJMMLJAPHB();
				CEKNHAPFAOK();
				NAAGABEDAGC(HCJBCKHMBFB.Hide);
				CBNHIAGIGNK();
				if (JIMBEGHOAAG && FLHJBPEPDLF.Count > 0 && KONOFHHMBJO.Count > 0)
				{
					KDBMAOMDOID();
				}
				else
				{
					IAADGMJOODK();
					CALAGKJPPDG.HHJFKIFEALP();
				}
				JFNDNOGGGBM = HFAJALPMFHP;
				ADKMGNCHAAA = 0f;
				Singleton<MessageSystemEx>.Instance.SendMessage(1304u, null, LLODOHKONNJ.DBGCAJNPJCA);
			}

			protected void OBBAHOMKLNP()
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			}

			private void NIMBMKCDDMB(Transform NNGKCMFNLIL)
			{
				if (!(NNGKCMFNLIL == null))
				{
					GFPSHintContainer component = NNGKCMFNLIL.GetComponent<GFPSHintContainer>();
					if (!(component == null) && !(component.CBIPLGMGOHJ() == null) && UIElementSwitch.AHAIJHDNMHI(component.CBIPLGMGOHJ().gameObject.gameObject))
					{
						component.JMMBMPEOOIA().onClick?.Invoke();
						Singleton<MessageSystemEx>.Instance.SendMessage(1303u, null);
					}
				}
			}

			private void DDJMMLJAPHB()
			{
				if (!MLIOBKPNLPJ)
				{
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.FGLGFBEBNIC(0f);
				}
			}

			protected virtual void ALOHINJCNFG()
			{
				KOLLBCBJPCF?.NIGLKEKJMIO();
			}

			public void ALMBCFHECFE()
			{
				LoggerHelper.Info($"[UI - BeCovered] {this}");
				if (!MLIOBKPNLPJ && !NGHOELNANMG && NLCEOGLCJCH == DBINMACLOFB.Panel)
				{
					CFPLPPJHHFG(NMBFAHLNFFF: false);
				}
				CEKNHAPFAOK();
				OIEOBHAPMEJ();
			}

			protected void HKEPMBHPAAN()
			{
				if (!NGHOELNANMG && NLCEOGLCJCH == DBINMACLOFB.Panel)
				{
					CFPLPPJHHFG(NMBFAHLNFFF: false);
				}
				else if (NLCEOGLCJCH == DBINMACLOFB.Dialog && !Singleton<KOOODOBOGBA>.Instance.KMKDHDLJMKE() && !MECNJAOHGGH)
				{
					MCCHHLJGDBF mCCHHLJGDBF = LIAFHLEDHLB.FAOKMNEEOFH.MDDEGNPFIDK(this);
					if (mCCHHLJGDBF != null && mCCHHLJGDBF.NGHOELNANMG)
					{
						CFPLPPJHHFG(NMBFAHLNFFF: true);
					}
				}
				LLGDNKBLCHB = false;
				MLIOBKPNLPJ = true;
				LIAFHLEDHLB.BEFLFFJGOFD(this);
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.FGLGFBEBNIC(0f);
				EHGDEJNJBGA();
				Singleton<MessageSystemEx>.Instance.SendMessage(1301u, null, LLODOHKONNJ);
			}

			public void MAOEINAPANH()
			{
				LoggerHelper.Info($"[ESC] Try Execute ESC {this}");
				if (BDMIKEEGEHP)
				{
					LoggerHelper.Info($"[ESC] 不可出发esc, 当前界面正在关闭 {this}");
					return;
				}
				if (Singleton<KOOODOBOGBA>.Instance.NHBKFPJPKDB())
				{
					LoggerHelper.Info($"[ESC] 不可出发esc, 当前存在Loading界面 {this}");
					return;
				}
				bool flag = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(OFPKOLFGBEM.Default).IDLOKGAFPPL;
				bool flag2 = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(OFPKOLFGBEM.BattleUI).IDLOKGAFPPL;
				if (flag | flag2)
				{
					LoggerHelper.Info($"[ESC] 不可出发esc, 当前有正在打开的界面 {this}");
					return;
				}
				if (!PDOHBMDKNGL)
				{
					LoggerHelper.Info($"[ESC] 不可出发esc, UIInteractable: false {this}");
					return;
				}
				if (Singleton<NNHAJKKJGGJ>.Instance.INKFICKDAML())
				{
					LoggerHelper.Info($"[ESC] 打开了通用弹窗界面，拦截esc {this}");
					Singleton<NNHAJKKJGGJ>.Instance.BOGAIOIAONA();
					return;
				}
				foreach (PCKeyboardMask mask in PCKeyboardMask.masks)
				{
					if (mask != null && mask.DisableEsc)
					{
						LoggerHelper.Info($"[ESC] 存在PC esc Mask，拦截esc {this}");
						return;
					}
				}
				if (!GFPJLNCJDIM)
				{
					LoggerHelper.Info($"[ESC] 当前界面在隐藏状态，拦截esc {this}");
				}
				else
				{
					JGJOPCJFIDH();
				}
			}

			protected virtual void EOOJECNCONI(IMHOCDOPHBO MKNJOJLENFF, bool LNNJAJPDCIK)
			{
			}

			public void NDONMJKGPBP(IMHOCDOPHBO MKNJOJLENFF, bool LNNJAJPDCIK)
			{
				EOOJECNCONI(MKNJOJLENFF, LNNJAJPDCIK);
			}

			protected unsafe virtual float GOHGCLHMAKJ()
			{
				//IL_0004: Invalid comparison between Unknown and F8
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
				if ((double)/*Error near IL_0006: Stack underflow*/ > ((double[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0007: Stack underflow*/* /*Error near IL_0007: Stack underflow*/;
				/*Error near IL_0007: Unknown opcode: 0xE3*/;
			}

			protected virtual void CADMIGPKNIM()
			{
				CanvasGroup component = MLLNNPOCEDM.GetComponent<CanvasGroup>();
				if (component != null)
				{
					component.blocksRaycasts = true;
				}
				MECNJAOHGGH = false;
				if (NIJBHLMPMMB && null != DAKBCONMIJH && MLLNNPOCEDM.activeInHierarchy)
				{
					DAKBCONMIJH.MLEKOOECKPD(OPAOOABOCIG, KGKCPPAECAO());
				}
			}

			public void HJGPCDGAALJ(object LCHDHKPOFMB)
			{
				BMHIBLOJGNF iMBDBDFDNLH = MMCIMBBDCPD;
				iMBDBDFDNLH.CEGOMBCLFEM = LCHDHKPOFMB;
				MMCIMBBDCPD = iMBDBDFDNLH;
			}

			public void OOCBIHBMDFA()
			{
				LIAFHLEDHLB.HLBODBOFAFJ(this);
			}

			public void KHMPKLBOKIJ(float LMPKNNDBFFF = 0.1f)
			{
				Singleton<KOOODOBOGBA>.Instance.KHMPKLBOKIJ(GMAAODLDPNI: false, LMPKNNDBFFF);
			}

			public bool EAAMCFOODFJ()
			{
				return EFALBOPLNMB > (NDLPBGGFIIO.LGLBLNOONJM)0;
			}

			[CompilerGenerated]
			private void GFJMBLHGNFP(GameObject PJIBLJBPEAO)
			{
				if (KMFCALOKEKL.DPILHEMFMBE != 0)
				{
					if (Singleton<EAEEOLAIHFF>.Instance.DMKJADKIIBF(OLPOAGEFGMA.All).IndexOf(KMFCALOKEKL.DPILHEMFMBE) != -1)
					{
						OIEOAAKHNDM lCHDHKPOFMB = new OIEOAAKHNDM
						{
							NIGNAOPNOIE = KMFCALOKEKL.DPILHEMFMBE
						};
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuidePPTDialog, lCHDHKPOFMB);
					}
					else
					{
						DLHAOHNLNBL lCHDHKPOFMB2 = new DLHAOHNLNBL
						{
							NIGNAOPNOIE = (int)KMFCALOKEKL.DPILHEMFMBE
						};
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComGuideDialogV2PPT, lCHDHKPOFMB2);
					}
				}
				else
				{
					MessageBox.GDIJNFPJOMH(KMFCALOKEKL.LAIDIEOKCAB, KMFCALOKEKL.NCPFDPNKMNC);
				}
			}

			public void ENGADFKMDHK(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB)
			{
				LoggerHelper.Info($"[UI - Close] {this}");
				BFNMHCFDELN = APPKLJPNHMB.Close;
				LHDBHFGNLEJ = BJKMCPFBHCH.None;
				ABJOGHMAAGF = 0f;
				FALCDMCOLAO();
				HHGKCNAGDMH = false;
				PDOHBMDKNGL = true;
				LIAFHLEDHLB.BACGNJEFFDB(MAMBPCCHNNL, MLLNNPOCEDM, EIJFLKEIEOB);
				FPLHCKBICIP.ExternalShowDelegate = null;
				OPBHFGMBFMC();
				Singleton<MessageSystemEx>.Instance.SendMessage(1146u, this, LLODOHKONNJ.NHKPCEKHMKG);
				LIAFHLEDHLB.BEFLFFJGOFD(this);
			}

			private void MBCIGPCPKGD()
			{
			}

			private void OBFKJGEBIBN()
			{
				if (FPLHCKBICIP == null && MLLNNPOCEDM != null)
				{
					if (MLLNNPOCEDM.TryGetComponent<HIDInputBindMainPage>(out FPLHCKBICIP))
					{
						FPLHCKBICIP.IBNJIPPNIJI(LIAFHLEDHLB.GKKGIDAEMFK);
						FPLHCKBICIP.BFGEOJCDCFD(LNLDGGEBFHI);
						FPLHCKBICIP.LPGHBBNLIFA();
					}
					else
					{
						FPLHCKBICIP = MLLNNPOCEDM.AddComponent<HIDInputBindMainPage>();
						FPLHCKBICIP.IBNJIPPNIJI(LIAFHLEDHLB.GKKGIDAEMFK);
						FPLHCKBICIP.BFGEOJCDCFD(LNLDGGEBFHI);
						FPLHCKBICIP.CommonEscSupport = true;
						FPLHCKBICIP.LPGHBBNLIFA();
						if (NCLIFGJMABN.KMAGMOFBKMM() && !NCLIFGJMABN.LEHIDDCFGEA())
						{
							GFPSNavigableGrid gFPSNavigableGrid = FPLHCKBICIP.gameObject.AddComponent<GFPSNavigableGrid>();
							if (gFPSNavigableGrid != null)
							{
								if (gFPSNavigableGrid.data == null)
								{
									gFPSNavigableGrid.data = new NavGridData();
									gFPSNavigableGrid.data.autoFindFirst = true;
								}
								gFPSNavigableGrid.IIAIDHOLOLB(FDCJJFFPCJJ: true);
							}
						}
					}
				}
				if (FPLHCKBICIP != null)
				{
					FPLHCKBICIP.ExternalShowDelegate = LHDDJDPHNAC;
				}
			}

			public void PCCGJLHFHIN(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB)
			{
				if (LPLMKINKCOO >= 0.01f)
				{
					CALAGKJPPDG.HHJFKIFEALP();
				}
				LPLMKINKCOO += Time.deltaTime;
			}

			private bool KGKCPPAECAO()
			{
				if (NLCEOGLCJCH != DBINMACLOFB.Dialog || !Singleton<KOOODOBOGBA>.Instance.KMKDHDLJMKE())
				{
					return false;
				}
				return LIAFHLEDHLB.FAOKMNEEOFH.MDDEGNPFIDK(this)?.HKAMBHHCFPJ ?? false;
			}

			protected void MLMKNPCIAIB(uint IHCHOJFOAAJ, AADMMJGCHJK IAAGNCCAAII)
			{
				if (!OGJFEBHPELH.ContainsKey(IHCHOJFOAAJ))
				{
					OGJFEBHPELH.Add(IHCHOJFOAAJ, new List<AADMMJGCHJK>());
				}
				foreach (AADMMJGCHJK item in OGJFEBHPELH.get_Item(IHCHOJFOAAJ))
				{
					if (item.Target == IAAGNCCAAII.Target && item.Method == IAAGNCCAAII.Method && !item.Target.GetType().Name.Contains("XLua") && !item.Target.GetType().Name.Contains("DelegateBridge"))
					{
						throw new InvalidOperationException("Add duplicate listener in AddListenerAutoClose()");
					}
				}
				OGJFEBHPELH.get_Item(IHCHOJFOAAJ).Add(IAAGNCCAAII);
				Singleton<MessageSystemEx>.Instance.AddListener(IHCHOJFOAAJ, IAAGNCCAAII);
			}

			protected virtual void CEDLCGPFKEP()
			{
			}

			private void FFIGGOKGCLM()
			{
				Transform transform = MMJCJHGDHGJ.ELKJBCBJPNG(MLLNNPOCEDM.transform, "BtnDescription");
				if (!(transform != null))
				{
					return;
				}
				if (KMFCALOKEKL != null && KMFCALOKEKL.NPABCKBIPFH != 0)
				{
					HNPDKPBBNJF.EJIOKCJNFOL(transform.gameObject, JLDANEKNAAH: true);
					UIContainer component = transform.GetComponent<UIContainer>();
					if (!(component != null))
					{
						return;
					}
					MHCKECCEIAH.DCCGIKDBLPO(component.BAELAHFIHKD().gameObject).onClick = (GameObject PJIBLJBPEAO) =>
					{
						if (KMFCALOKEKL.DPILHEMFMBE != 0)
						{
							if (Singleton<EAEEOLAIHFF>.Instance.DMKJADKIIBF(OLPOAGEFGMA.All).IndexOf(KMFCALOKEKL.DPILHEMFMBE) != -1)
							{
								OIEOAAKHNDM lCHDHKPOFMB = new OIEOAAKHNDM
								{
									NIGNAOPNOIE = KMFCALOKEKL.DPILHEMFMBE
								};
								Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuidePPTDialog, lCHDHKPOFMB);
							}
							else
							{
								DLHAOHNLNBL lCHDHKPOFMB2 = new DLHAOHNLNBL
								{
									NIGNAOPNOIE = (int)KMFCALOKEKL.DPILHEMFMBE
								};
								Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComGuideDialogV2PPT, lCHDHKPOFMB2);
							}
						}
						else
						{
							MessageBox.GDIJNFPJOMH(KMFCALOKEKL.LAIDIEOKCAB, KMFCALOKEKL.NCPFDPNKMNC);
						}
					};
				}
				else
				{
					HNPDKPBBNJF.EJIOKCJNFOL(transform.gameObject, JLDANEKNAAH: false);
				}
			}

			public OFPKOLFGBEM AAMKJNBPDLB()
			{
				OFPKOLFGBEM oFPKOLFGBEM = (OFPKOLFGBEM)0;
				if (HFAKLOGEFPC == 0)
				{
					return (OFPKOLFGBEM)0;
				}
				for (int num = FLKLDEEBJEE.Count - 1; num >= 0; num--)
				{
					if (FLKLDEEBJEE.get_Item(num) != HFAKLOGEFPC)
					{
						oFPKOLFGBEM |= FLKLDEEBJEE.get_Item(num);
					}
				}
				return oFPKOLFGBEM;
			}

			public void LHLODPIPDPE(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB)
			{
				LPLMKINKCOO = 0f;
			}

			protected virtual void MHEEICBDOEE()
			{
			}

			public bool KLBNAEHHOGA()
			{
				GPMGPIDNPMK = GOHGCLHMAKJ();
				IHLKDDPCANC = 0f;
				return GPMGPIDNPMK > 0f;
			}

			public void CCCAGDFBFGD(float LMPKNNDBFFF = 0.1f)
			{
				Singleton<KOOODOBOGBA>.Instance.CCCAGDFBFGD(GMAAODLDPNI: true, LMPKNNDBFFF);
			}

			protected virtual void BLCJCOKPOPD()
			{
			}

			protected virtual void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object KFGMKBJHBGB, bool GGFGOGAMPAF)
			{
				HCGJJMJDFFO = GGFGOGAMPAF;
				MLLNNPOCEDM = PDPDNNHGBML as GameObject;
				OBFKJGEBIBN();
				MJNHLHOIFMD = MLLNNPOCEDM?.transform as RectTransform;
				if (!(MLLNNPOCEDM == null))
				{
					MLLNNPOCEDM.transform.SetParent(EANLGNOHIBE, worldPositionStays: false);
					if (MJNHLHOIFMD != null)
					{
						MJNHLHOIFMD.anchoredPosition = FIKDLBNHDPF;
						MJNHLHOIFMD.localPosition = MJNHLHOIFMD.localPosition.NPJBGKIHKBB(KJFDAMMCLMK);
					}
				}
			}

			protected ELFHGMIKNKC ADCEMEHOMOE(int PMPFKPHJBBP, Action<object> PLMHMFLBDJA, object DMLAAAJAFLL = null)
			{
				ELFHGMIKNKC eLFHGMIKNKC = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(PMPFKPHJBBP, PLMHMFLBDJA, DMLAAAJAFLL);
				BOIPBOMNJDE.Add(eLFHGMIKNKC);
				return eLFHGMIKNKC;
			}

			public void EMIPHNEDBMN()
			{
				BLCJCOKPOPD();
				CAKPGBGFNNC?.ENGADFKMDHK();
			}

			public bool FNFPMFMBHJE()
			{
				if (FPLHCKBICIP != null)
				{
					return FPLHCKBICIP.DKHOEPHHAMP();
				}
				return false;
			}

			protected virtual void CBNHIAGIGNK()
			{
			}

			protected virtual void FALCDMCOLAO()
			{
				foreach (KeyValuePair<uint, List<AADMMJGCHJK>> item in OGJFEBHPELH)
				{
					foreach (AADMMJGCHJK item2 in item.Value)
					{
						Singleton<MessageSystemEx>.Instance.RemoveListener(item.Key, item2);
					}
				}
				OGJFEBHPELH.Clear();
				foreach (AJKNCHEJGEA item3 in ADDIPKADOIF)
				{
					item3?.OFCHJEBIIKP();
				}
				ADDIPKADOIF.Clear();
				foreach (ELFHGMIKNKC item4 in BOIPBOMNJDE)
				{
					item4?.OFCHJEBIIKP();
				}
				BOIPBOMNJDE.Clear();
				Singleton<BOKKNKBDPAP>.Instance.LEAGMODEHJF(this);
				if (EIJFLKEIEOB && !Singleton<KOOODOBOGBA>.Instance.MBPEOKAABPB.Contains(this))
				{
					Singleton<KOOODOBOGBA>.Instance.MBPEOKAABPB.Add(this);
				}
			}

			public virtual void KOEBHNEGABE(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB, bool CEHPAIFMFEJ = false, bool HCBGDFJMKCK = false)
			{
				EKBGLJPCFHI CS_0024_003C_003E8__locals6 = new EKBGLJPCFHI();
				CS_0024_003C_003E8__locals6._003C_003E4__this = this;
				CS_0024_003C_003E8__locals6.isTop = CEHPAIFMFEJ;
				LHDBHFGNLEJ = BJKMCPFBHCH.RecoverShow;
				FJCKNDEFDKB(CALAGKJPPDG, () =>
				{
					CS_0024_003C_003E8__locals6._003C_003E4__this.IMMBAAMFMKB(CS_0024_003C_003E8__locals6.isTop);
				}, 0u, !Singleton<KOOODOBOGBA>.Instance.NHBKFPJPKDB(), CS_0024_003C_003E8__locals6.isTop, HFAJALPMFHP: false, HCBGDFJMKCK);
				Singleton<MessageSystemEx>.Instance.SendMessage(1306u, CS_0024_003C_003E8__locals6.isTop, LLODOHKONNJ);
			}

			public void DEFOMFGDPKE(MCCHHLJGDBF HMNBKNHJLAE)
			{
				LBIIHAIHDCG(HMNBKNHJLAE);
			}

			protected void CFHCDPHLFGL()
			{
				EIDPDFOLFJB();
				ALOHINJCNFG();
				Singleton<MessageSystemEx>.Instance.SendMessage(1302u, this, LLODOHKONNJ);
			}

			public override string ToString()
			{
				return $"{LLODOHKONNJ}    State:{BFNMHCFDELN}    ShowType:{LHDBHFGNLEJ}";
			}

			public void JFPNILIKICL(bool OLNJLCGMCGL)
			{
				if (FPLHCKBICIP != null)
				{
					FPLHCKBICIP.MANDOPDKCMK(OLNJLCGMCGL);
				}
			}

			private void GPMDHIIDMOC()
			{
				if (!MLIOBKPNLPJ && KONOFHHMBJO != null && KONOFHHMBJO.Count > 0)
				{
					float num = Time.realtimeSinceStartup - FMJOMFFIMOC;
					if ((NGHOELNANMG || IMMLLBMFILL) && LLGDNKBLCHB)
					{
						Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.FGLGFBEBNIC(1f - num / DKNAFMFKNAL);
					}
					if (num >= HDAEDPACDOO)
					{
						HKEPMBHPAAN();
					}
				}
			}

			protected void FJMIGGEDOHK(uint IHCHOJFOAAJ, AADMMJGCHJK IAAGNCCAAII)
			{
				Singleton<MessageSystemEx>.Instance.RemoveListener(IHCHOJFOAAJ, IAAGNCCAAII);
				if (!OGJFEBHPELH.ContainsKey(IHCHOJFOAAJ))
				{
					return;
				}
				List<AADMMJGCHJK> list = new List<AADMMJGCHJK>();
				foreach (AADMMJGCHJK item in OGJFEBHPELH.get_Item(IHCHOJFOAAJ))
				{
					if (item.Target == IAAGNCCAAII.Target && item.Method == IAAGNCCAAII.Method)
					{
						list.Add(item);
					}
				}
				foreach (AADMMJGCHJK item2 in list)
				{
					OGJFEBHPELH.get_Item(IHCHOJFOAAJ).Remove(item2);
				}
			}

			protected virtual void HEIOIBOCHLK()
			{
				MBCIGPCPKGD();
				CanvasGroup component = MLLNNPOCEDM.GetComponent<CanvasGroup>();
				if (component != null)
				{
					component.blocksRaycasts = true;
				}
				BCKEDHDEJEE = false;
				MECNJAOHGGH = false;
				if (CLNLFMDNKOK && null != DAKBCONMIJH && MLLNNPOCEDM.activeInHierarchy)
				{
					DAKBCONMIJH.MLEKOOECKPD(OPAOOABOCIG, KGKCPPAECAO());
				}
			}

			protected void DKBEAICPIBB(Transform IIHMKDNGOAA)
			{
				AniTime[] componentsInChildren = IIHMKDNGOAA.GetComponentsInChildren<AniTime>(includeInactive: true);
				foreach (AniTime aniTime in componentsInChildren)
				{
					if (aniTime.HOBEMOAPPDO != null)
					{
						if (BFNMHCFDELN == APPKLJPNHMB.Init)
						{
							aniTime.HOBEMOAPPDO.enabled = false;
						}
						FLHJBPEPDLF.Add(aniTime.HOBEMOAPPDO);
					}
					if (aniTime.BOCJELACBBO > HDAEDPACDOO)
					{
						HDAEDPACDOO = aniTime.BOCJELACBBO;
					}
					if (aniTime.m_FadeOutTime > ABJOGHMAAGF)
					{
						ABJOGHMAAGF = aniTime.m_FadeOutTime;
					}
				}
			}

			public void MOIBNHHLDPO(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB)
			{
				LoggerHelper.Info($"[UI - ShowTop] {this}");
				LHDBHFGNLEJ = BJKMCPFBHCH.TopShow;
				if (LCHDHKPOFMB != null)
				{
					MMCIMBBDCPD = (BMHIBLOJGNF)LCHDHKPOFMB;
				}
				if (NGHOELNANMG)
				{
					CFPLPPJHHFG(NMBFAHLNFFF: true);
				}
				try
				{
					HEKGDJBHLCE();
					Singleton<MessageSystemEx>.Instance.SendMessage(1426u, null, LLODOHKONNJ);
				}
				catch (Exception message)
				{
					HHGKCNAGDMH = true;
					LoggerHelper.Error(message);
					IDDDFKPGKLI();
				}
				if (KONOFHHMBJO.Count == 0)
				{
					CALAGKJPPDG.HHJFKIFEALP();
					CFHCDPHLFGL();
					HKEPMBHPAAN();
				}
			}

			protected virtual void NBHMHMBKFDF()
			{
				string text = LLODOHKONNJ.DBGCAJNPJCA;
				List<string> list = CGBMGEDJEOK.LLLFKIJCKCF(text);
				if (list != null && list.Count > 0)
				{
					string[] array = list.get_Item(0).Split(FOLNGIKNDAM.CKOIMEADDLI);
					if (array.Length == 2)
					{
						string bDIEBJOKKBI = array[0];
						string gAOLLCBEAPP = array[1];
						uint oFEAMDIDEMG = HOMJKCMHFCE.OGMBJHNEOOK.get_Item(text);
						string jKHGACPNEMP = HOMJKCMHFCE.LIBHFKENOAD.get_Item(text);
						string nKBLLIDEIHL = HOMJKCMHFCE.GOAJMAPPBIK.get_Item(text);
						CriWareAudioController.NBHMHMBKFDF(bDIEBJOKKBI, gAOLLCBEAPP, (int)oFEAMDIDEMG, jKHGACPNEMP, nKBLLIDEIHL);
					}
				}
				else if (!CriWareAudioController.MDOICLKBCIC() && !KECMOMBLHJL.DDKKIEHMBEG && PKGJAAIHMPH(text) && (Singleton<AccountNetCmdHandler>.Instance.CMPGHPJCHDL((uint)LKPKEOCIFAI.HJEOEEHIBHG.HFJMMDLHNLI) || PGCDLFJOLEL.OOCOIBFDPPE("WatchedMainScreenAvg") == 1))
				{
					PLOJKOEJAOA dataById = LKPKEOCIFAI.MMHBENPDBGK.GetDataById(Singleton<EBENCENPCAO>.Instance.JPPCOGOEHBP);
					if (LKPKEOCIFAI.KFHLCPMNANK.GetDataById(dataById.IGFMMBDNPIB) != null)
					{
						CGBMGEDJEOK.GIHGGCIHBLK((int)dataById.IGFMMBDNPIB, null, "MainMenu", "Lobby");
					}
				}
			}

			protected void HBOFFMCBFLO(KeyCode CLPIBAHMDDP)
			{
				if (FINKHLOPAKI == null)
				{
					FINKHLOPAKI = MLLNNPOCEDM.GetComponent<UIKeyboardEventMono>();
				}
				if (CLPIBAHMDDP != KeyCode.None)
				{
					FINKHLOPAKI.HBOFFMCBFLO(CLPIBAHMDDP);
				}
				else
				{
					FINKHLOPAKI = null;
				}
			}

			public void HDGMJJBBEHM(NDLPBGGFIIO.LGLBLNOONJM PIBBIEDCDKL)
			{
				EFALBOPLNMB &= ~PIBBIEDCDKL;
			}

			protected virtual void JGJOPCJFIDH()
			{
				AMPEMJFJIOK();
				Transform transform = null;
				UIElementSwitch component = MLLNNPOCEDM.GetComponent<UIElementSwitch>();
				if (null != component)
				{
					Component component2 = component.OEJGNANDMDG("BtnBack_All");
					if (null != component2)
					{
						transform = component2.transform;
					}
				}
				if (null == transform)
				{
					transform = MMJCJHGDHGJ.ELKJBCBJPNG(MLLNNPOCEDM.transform, "BtnBack");
				}
				if (transform != null)
				{
					UIContainer component3 = transform.GetComponent<UIContainer>();
					if (component3 == null)
					{
						NIMBMKCDDMB(transform);
						return;
					}
					GameObject gameObject = component3.BAELAHFIHKD().gameObject;
					if (UIElementSwitch.AHAIJHDNMHI(gameObject))
					{
						MHCKECCEIAH.DCCGIKDBLPO(gameObject).onClick?.Invoke(gameObject);
						Singleton<MessageSystemEx>.Instance.SendMessage(1303u, null);
					}
					return;
				}
				Transform transform2 = MMJCJHGDHGJ.ELKJBCBJPNG(MLLNNPOCEDM.transform, "Btn_Close");
				if (!transform2)
				{
					return;
				}
				Button component4 = transform2.GetComponent<Button>();
				if ((bool)component4)
				{
					if (UIElementSwitch.AHAIJHDNMHI(component4.gameObject))
					{
						MHCKECCEIAH.DCCGIKDBLPO(component4).onClick?.Invoke(component4.gameObject);
						Singleton<MessageSystemEx>.Instance.SendMessage(1303u, null);
					}
					return;
				}
				UIContainer component5 = transform2.GetComponent<UIContainer>();
				if ((bool)component5)
				{
					GameObject gameObject2 = component5.BAELAHFIHKD().gameObject;
					if (UIElementSwitch.AHAIJHDNMHI(gameObject2))
					{
						MHCKECCEIAH.DCCGIKDBLPO(gameObject2).onClick?.Invoke(gameObject2);
						Singleton<MessageSystemEx>.Instance.SendMessage(1303u, null);
					}
				}
				else
				{
					NIMBMKCDDMB(transform);
				}
			}

			protected virtual void LBIIHAIHDCG(MCCHHLJGDBF HMNBKNHJLAE)
			{
			}

			private void KDBMAOMDOID()
			{
				foreach (Animator item in FLHJBPEPDLF)
				{
					if (null == item || item.runtimeAnimatorController == null)
					{
						continue;
					}
					bool flag = false;
					List<string> list = new List<string>();
					AnimatorControllerParameter[] parameters = item.parameters;
					foreach (AnimatorControllerParameter animatorControllerParameter in parameters)
					{
						if (animatorControllerParameter != null)
						{
							if (animatorControllerParameter.name.EndsWith("FadeOut"))
							{
								list.Add(animatorControllerParameter.name);
							}
							if (animatorControllerParameter.name.Equals(HKDHPAFFEMK))
							{
								flag = true;
							}
						}
					}
					if (flag)
					{
						item.ResetTrigger(HKDHPAFFEMK);
						item.SetTrigger(HKDHPAFFEMK);
						continue;
					}
					foreach (string item2 in list)
					{
						item.ResetTrigger(item2);
						item.SetTrigger(item2);
					}
				}
			}

			private void PFAAKHIKAEO()
			{
				if (CAKPGBGFNNC == null && LIDLINKOLDF && KMFCALOKEKL != null && !string.IsNullOrEmpty(KMFCALOKEKL.KLPGHIAFNLC))
				{
					CAKPGBGFNNC = FBMPDBBFMNK.CJKIPEDAGOD(this, KMFCALOKEKL);
				}
			}

			public void OPBHFGMBFMC()
			{
				CAKPGBGFNNC?.GCOIBHGFMOC();
				CAKPGBGFNNC = null;
			}

			protected virtual bool HCDKEKMLENA()
			{
				return true;
			}

			protected void OFDLEJHOCPA(KeyCode CLPIBAHMDDP, Action EKKHGACDHMG)
			{
				if (FINKHLOPAKI == null || FINKHLOPAKI.Equals(null))
				{
					FINKHLOPAKI = EANLGNOHIBE.gameObject.GetComponent<UIKeyboardEventMono>();
				}
				FINKHLOPAKI.CPABNECANMF(CLPIBAHMDDP, EKKHGACDHMG);
			}

			private void OPAOOABOCIG()
			{
				if (BFNMHCFDELN == APPKLJPNHMB.Show)
				{
					MECNJAOHGGH = true;
					if (Singleton<KOOODOBOGBA>.Instance.KMKDHDLJMKE())
					{
						JNMDFEOCMCM = true;
						CFPLPPJHHFG(NMBFAHLNFFF: false);
					}
				}
			}

			protected unsafe virtual float JOAAKFCOFED()
			{
				//IL_0004: Invalid comparison between Unknown and F8
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
				if ((double)/*Error near IL_0006: Stack underflow*/ > ((double[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0007: Stack underflow*/* /*Error near IL_0007: Stack underflow*/;
				/*Error near IL_0007: Unknown opcode: 0xE3*/;
			}

			public void IKKFAHKGCKA(LELEBEKFIDF.JIKOENPJPOK DOFCPADIAGI)
			{
				if (KFGDDBKEIMF != null)
				{
					KFGDDBKEIMF.inputMode = DOFCPADIAGI;
				}
			}

			protected virtual void FAGHHFMMNLH()
			{
			}

			protected AJKNCHEJGEA IBMFJHEBHJN(float PBJNMIALFIJ, Action<object> PLMHMFLBDJA, object DMLAAAJAFLL = null, int HCCFOHLOPNL = 1)
			{
				AJKNCHEJGEA aJKNCHEJGEA = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(PBJNMIALFIJ, PLMHMFLBDJA, DMLAAAJAFLL, HCCFOHLOPNL);
				ADDIPKADOIF.Add(aJKNCHEJGEA);
				return aJKNCHEJGEA;
			}

			public void DCKJFOOFMOF(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB)
			{
				DCKJFOOFMOF(CALAGKJPPDG, LCHDHKPOFMB, false, false);
			}

			public void NAAGABEDAGC(HCJBCKHMBFB AEPEFAEPBBL)
			{
				AudioComponent[] componentsInChildren = MLLNNPOCEDM.GetComponentsInChildren<AudioComponent>();
				if (componentsInChildren == null)
				{
					return;
				}
				AudioComponent[] array = componentsInChildren;
				foreach (AudioComponent audioComponent in array)
				{
					if (audioComponent.enabled)
					{
						if (audioComponent is UIAudioComponent uIAudioComponent)
						{
							uIAudioComponent.NDCNOHEOFCA(AEPEFAEPBBL);
						}
						else if (audioComponent is CommonAudioComponent commonAudioComponent)
						{
							commonAudioComponent.DKHJHPCBNON(AEPEFAEPBBL);
						}
					}
				}
			}

			protected virtual void CGECMKLPJAO()
			{
			}

			protected virtual void IMMBAAMFMKB(bool CEHPAIFMFEJ)
			{
			}

			public void DCKJFOOFMOF(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB, bool HFAJALPMFHP = false, bool LKKLGKDGOHD = false)
			{
				LHDBHFGNLEJ = BJKMCPFBHCH.StartShow;
				FJCKNDEFDKB(CALAGKJPPDG, HEIOIBOCHLK, 1424u, MMCIMBBDCPD.CCCEDIBMMAM && Singleton<KOOODOBOGBA>.Instance.JLFPOIIBFIG(), CBDNGHFCGKO: true, HFAJALPMFHP, JCCLEODEMJH: true, LKKLGKDGOHD);
			}

			public void EJHFIKILGHD()
			{
				if (KBEBLHEANKM.LHPJEEKKJCE())
				{
					LHLCMKDCBDH();
				}
				else
				{
					LHLCMKDCBDH();
				}
			}

			private void JOMFCMNLFGK()
			{
				if (!MLIOBKPNLPJ && !NGHOELNANMG && NLCEOGLCJCH == DBINMACLOFB.Panel)
				{
					CFPLPPJHHFG(NMBFAHLNFFF: false);
				}
				else if (OIHOGBPKLCN && null != DAKBCONMIJH)
				{
					DAKBCONMIJH.EGINPECIHKM(MCHCBNJDIDL: false);
					if (MECNJAOHGGH && JNMDFEOCMCM)
					{
						CFPLPPJHHFG(NMBFAHLNFFF: true);
						JNMDFEOCMCM = false;
					}
				}
			}

			protected virtual void OIEOBHAPMEJ()
			{
			}

			protected virtual void OBKOIINDKHH()
			{
			}

			protected void FJMIGGEDOHK<T>(T PAPJDGEPNMB, AADMMJGCHJK IAAGNCCAAII) where T : Enum
			{
				uint hashCode = (uint)PAPJDGEPNMB.GetHashCode();
				FJMIGGEDOHK(hashCode, IAAGNCCAAII);
			}

			public virtual void CBBBACEDFIK(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB)
			{
				ECIOIMAKNAC CS_0024_003C_003E8__locals4 = new ECIOIMAKNAC();
				CS_0024_003C_003E8__locals4._003C_003E4__this = this;
				CS_0024_003C_003E8__locals4.task = CALAGKJPPDG;
				BFNMHCFDELN = APPKLJPNHMB.LoadResource;
				LIAFHLEDHLB.OMMKMDKDOAH(MAMBPCCHNNL, (string p, UnityEngine.Object a, object u, bool f) =>
				{
					CS_0024_003C_003E8__locals4._003C_003E4__this.KHFKMDGIENM(p, a, u, f);
					CS_0024_003C_003E8__locals4.task.HHJFKIFEALP();
				}, LCHDHKPOFMB);
			}

			public void NBGDMGDLJHG()
			{
				LIAFHLEDHLB.BEFLFFJGOFD(this);
			}

			public void DGMIHEGPOFM(bool OLNJLCGMCGL)
			{
				if (FPLHCKBICIP != null)
				{
					FPLHCKBICIP.FNKMJFNDJKL(OLNJLCGMCGL);
				}
			}
		}

		internal class MINEPCDMNDB : ONAIKGLPCBM
		{
			private static global::CBJBMMNFNCJ<MINEPCDMNDB> GCFFGJGKJLP = new global::CBJBMMNFNCJ<MINEPCDMNDB>(4);

			public override void IGLHALBFJMC()
			{
				GCFFGJGKJLP.GCOIBHGFMOC(this);
			}

			protected override void OMLHKOMHNDO()
			{
				NJAHFIIIBEB.BFPBGKGEHGH bFPBGKGEHGH = NJAHFIIIBEB.BFPBGKGEHGH.NHCPLHNBHBC(PCEGKJEEPBI, null, null);
				NJAHFIIIBEB.BFPBGKGEHGH bFPBGKGEHGH2 = NJAHFIIIBEB.BFPBGKGEHGH.NHCPLHNBHBC(PCEGKJEEPBI, null, null);
				OPAIOHOAACK oIFHJLCBDCL = Singleton<FBMILMFLJFI>.Instance.OIFHJLCBDCL;
				bool flag = false;
				foreach (MCCHHLJGDBF item in NFCHDGKDMBK.PHPCHPBJCNF.LDJHLIEIMHJ())
				{
					item?.HIKNKDMICKJ();
					DKHFEECBAOO(null, item);
					if (item.BFNMHCFDELN == MCCHHLJGDBF.APPKLJPNHMB.Show)
					{
						JMONJFCHFJH cALAGKJPPDG = NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(PCEGKJEEPBI, item.BNMIMODLHDJ, item.IPGNPJKPMJE, null, null);
						bFPBGKGEHGH.PJAPHGONDLO(cALAGKJPPDG);
					}
					JMONJFCHFJH cALAGKJPPDG2 = NJAHFIIIBEB.JMNJKCMBFGC.GEPGPCLFDMP(PCEGKJEEPBI, item.ENGADFKMDHK, null, null);
					bFPBGKGEHGH2.PJAPHGONDLO(cALAGKJPPDG2);
					flag = flag || oIFHJLCBDCL == Singleton<FBMILMFLJFI>.Instance.OCADIBCAEMA(item.LLODOHKONNJ);
				}
				DIFAFJEADCB(bFPBGKGEHGH);
				DIFAFJEADCB(bFPBGKGEHGH2);
				if (!flag || oIFHJLCBDCL == OPAIOHOAACK.None || Singleton<FBMILMFLJFI>.Instance.KDPEOLDOFIM == oIFHJLCBDCL)
				{
					return;
				}
				JMONJFCHFJH cALAGKJPPDG3 = NJAHFIIIBEB.JMNJKCMBFGC.GEPGPCLFDMP(PCEGKJEEPBI, (JMONJFCHFJH t, object u) =>
				{
					//IL_0001: Invalid comparison between Unknown and I4
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					if ((int)/*Error near IL_0006: Stack underflow*/ != 3)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0007: Stack underflow*/ >> (int)/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: ldarg 48 (out-of-bounds)*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error: End of method reached without returning.*/;
				}, null, null);
				DIFAFJEADCB(cALAGKJPPDG3);
			}

			public MINEPCDMNDB()
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ < (int)checked((sbyte)/*Error near IL_0002: ldarg 3 (out-of-bounds)*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}

			private void DKHFEECBAOO(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB)
			{
				NFCHDGKDMBK.PHPCHPBJCNF.OEAKDHDOBMI(LCHDHKPOFMB as MCCHHLJGDBF);
			}

			public static MINEPCDMNDB IKMNEAFHKNE(KOOODOBOGBA HDDMNHHEMBO, CEPFGOGEGON BLFBLAOBDHC)
			{
				MINEPCDMNDB mINEPCDMNDB = GCFFGJGKJLP.KIOMHMGBHLJ();
				mINEPCDMNDB.LPGHBBNLIFA(HDDMNHHEMBO, BLFBLAOBDHC, null, null);
				return mINEPCDMNDB;
			}
		}

		internal class HLICLCBDCCP : ONAIKGLPCBM
		{
			private static global::CBJBMMNFNCJ<HLICLCBDCCP> GCFFGJGKJLP = new global::CBJBMMNFNCJ<HLICLCBDCCP>(4);

			protected override void OMLHKOMHNDO()
			{
				OPAIOHOAACK oIFHJLCBDCL = Singleton<FBMILMFLJFI>.Instance.OIFHJLCBDCL;
				bool flag = false;
				foreach (MCCHHLJGDBF item in NFCHDGKDMBK.PHPCHPBJCNF.LDJHLIEIMHJ())
				{
					if (item.BFNMHCFDELN == MCCHHLJGDBF.APPKLJPNHMB.Show)
					{
						JMONJFCHFJH cALAGKJPPDG = NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(PCEGKJEEPBI, item.BNMIMODLHDJ, item.IPGNPJKPMJE, null, null);
						DIFAFJEADCB(cALAGKJPPDG);
						flag = flag || oIFHJLCBDCL == Singleton<FBMILMFLJFI>.Instance.OCADIBCAEMA(item.LLODOHKONNJ);
					}
				}
				JMONJFCHFJH cALAGKJPPDG2 = NJAHFIIIBEB.JMNJKCMBFGC.GEPGPCLFDMP(PCEGKJEEPBI, (JMONJFCHFJH GIANBBJADPH, object KFGMKBJHBGB) =>
				{
					NFCHDGKDMBK.BNMIMODLHDJ();
				}, null, null);
				DIFAFJEADCB(cALAGKJPPDG2);
				if (!flag || oIFHJLCBDCL == OPAIOHOAACK.None || Singleton<FBMILMFLJFI>.Instance.KDPEOLDOFIM == oIFHJLCBDCL)
				{
					return;
				}
				JMONJFCHFJH cALAGKJPPDG3 = NJAHFIIIBEB.JMNJKCMBFGC.GEPGPCLFDMP(PCEGKJEEPBI, (JMONJFCHFJH t, object u) =>
				{
					//IL_0001: Invalid comparison between Unknown and I4
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					if ((int)/*Error near IL_0006: Stack underflow*/ != 3)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0007: Stack underflow*/ >> (int)/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: ldarg 48 (out-of-bounds)*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error: End of method reached without returning.*/;
				}, null, null);
				DIFAFJEADCB(cALAGKJPPDG3);
			}

			public HLICLCBDCCP()
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ < (int)checked((sbyte)/*Error near IL_0002: ldarg 3 (out-of-bounds)*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}

			public override void IGLHALBFJMC()
			{
				GCFFGJGKJLP.GCOIBHGFMOC(this);
			}

			public static HLICLCBDCCP IKMNEAFHKNE(KOOODOBOGBA HDDMNHHEMBO, CEPFGOGEGON BLFBLAOBDHC)
			{
				HLICLCBDCCP hLICLCBDCCP = GCFFGJGKJLP.KIOMHMGBHLJ();
				hLICLCBDCCP.LPGHBBNLIFA(HDDMNHHEMBO, BLFBLAOBDHC, null, null);
				return hLICLCBDCCP;
			}

			[CompilerGenerated]
			private void GODFAHPAIBG(JMONJFCHFJH GIANBBJADPH, object KFGMKBJHBGB)
			{
				NFCHDGKDMBK.BNMIMODLHDJ();
			}
		}

		internal class GHBKKBLJOGC : ONAIKGLPCBM
		{
			[CompilerGenerated]
			private sealed class FIHOLMICEKC
			{
				public GHBKKBLJOGC _003C_003E4__this;

				public MCCHHLJGDBF topPanel;

				public FIHOLMICEKC()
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

				internal void JEMMEKOODKF(JMONJFCHFJH t, object u)
				{
					_003C_003E4__this.NFCHDGKDMBK.FJCKNDEFDKB();
				}

				internal void HGGJGMNEPBC(JMONJFCHFJH task, object userData)
				{
					topPanel.NLJLMGHHEFG(task, userData);
				}
			}

			private static global::CBJBMMNFNCJ<GHBKKBLJOGC> GCFFGJGKJLP = new global::CBJBMMNFNCJ<GHBKKBLJOGC>(4);

			public override void IGLHALBFJMC()
			{
				GCFFGJGKJLP.GCOIBHGFMOC(this);
			}

			public GHBKKBLJOGC()
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ < (int)checked((sbyte)/*Error near IL_0002: ldarg 3 (out-of-bounds)*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}

			public static GHBKKBLJOGC IKMNEAFHKNE(KOOODOBOGBA HDDMNHHEMBO, CEPFGOGEGON BLFBLAOBDHC)
			{
				GHBKKBLJOGC gHBKKBLJOGC = GCFFGJGKJLP.KIOMHMGBHLJ();
				gHBKKBLJOGC.LPGHBBNLIFA(HDDMNHHEMBO, BLFBLAOBDHC, null, null);
				return gHBKKBLJOGC;
			}

			protected override void OMLHKOMHNDO()
			{
				FIHOLMICEKC CS_0024_003C_003E8__locals11 = new FIHOLMICEKC();
				CS_0024_003C_003E8__locals11._003C_003E4__this = this;
				CS_0024_003C_003E8__locals11.topPanel = null;
				bool flag = false;
				JMONJFCHFJH cALAGKJPPDG = NJAHFIIIBEB.JMNJKCMBFGC.GEPGPCLFDMP(PCEGKJEEPBI, (JMONJFCHFJH t, object u) =>
				{
					CS_0024_003C_003E8__locals11._003C_003E4__this.NFCHDGKDMBK.FJCKNDEFDKB();
				}, null, null);
				DIFAFJEADCB(cALAGKJPPDG);
				foreach (MCCHHLJGDBF item in NFCHDGKDMBK.PHPCHPBJCNF.DBALCHDINCE())
				{
					if (item.BFNMHCFDELN != MCCHHLJGDBF.APPKLJPNHMB.Hide)
					{
						continue;
					}
					if (item.NLCEOGLCJCH == MCCHHLJGDBF.DBINMACLOFB.Panel)
					{
						CS_0024_003C_003E8__locals11.topPanel = item;
					}
					if (item.NLCEOGLCJCH == MCCHHLJGDBF.DBINMACLOFB.Dialog)
					{
						if (!flag && CS_0024_003C_003E8__locals11.topPanel != null)
						{
							JMONJFCHFJH cALAGKJPPDG2 = NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(PCEGKJEEPBI, CS_0024_003C_003E8__locals11.topPanel.DCKJFOOFMOF, CS_0024_003C_003E8__locals11.topPanel.JDODBAOFDOD, null, null);
							DIFAFJEADCB(cALAGKJPPDG2);
							flag = true;
						}
						JMONJFCHFJH cALAGKJPPDG3 = NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(PCEGKJEEPBI, item.DCKJFOOFMOF, item.JDODBAOFDOD, null, null);
						DIFAFJEADCB(cALAGKJPPDG3);
					}
				}
				if (!flag && CS_0024_003C_003E8__locals11.topPanel != null)
				{
					JMONJFCHFJH cALAGKJPPDG4 = NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(PCEGKJEEPBI, (JMONJFCHFJH task, object userData) =>
					{
						CS_0024_003C_003E8__locals11.topPanel.NLJLMGHHEFG(task, userData);
					}, CS_0024_003C_003E8__locals11.topPanel.JDODBAOFDOD, null, null);
					NJDNDLKFDKP cALAGKJPPDG5 = NJDNDLKFDKP.AKDMMADAGGP(PCEGKJEEPBI, CS_0024_003C_003E8__locals11.topPanel);
					DIFAFJEADCB(cALAGKJPPDG5);
					DIFAFJEADCB(cALAGKJPPDG4);
				}
			}
		}

		public class KKFOMIFLPPG : ONAIKGLPCBM
		{
			[CompilerGenerated]
			private sealed class PKLLKFBEELE
			{
				public KKFOMIFLPPG _003C_003E4__this;

				public MCCHHLJGDBF frontUI;

				public Action<JMONJFCHFJH, object> _003C_003E9__4;

				public Action<JMONJFCHFJH, object> _003C_003E9__5;

				public Action<JMONJFCHFJH, object> _003C_003E9__8;

				internal void DBHJCPIHHPJ(JMONJFCHFJH t, object o)
				{
					if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xEB*/;
				}

				internal void BDDFJHFKJMK(JMONJFCHFJH t, object o)
				{
					if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xEB*/;
				}

				internal void BJAGJNBICEP(JMONJFCHFJH t, object o)
				{
					_003C_003E4__this.MLJOJPDFJNF(t, frontUI);
					frontUI.BNMIMODLHDJ(t, o, frontUI.NLCEOGLCJCH == MCCHHLJGDBF.DBINMACLOFB.Panel);
				}

				public PKLLKFBEELE()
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
			private sealed class JNGIBDGPPFJ
			{
				public MCCHHLJGDBF basePanel;

				public PKLLKFBEELE CS_0024_003C_003E8__locals1;

				internal void BIPBGPECBEL(JMONJFCHFJH t, object o)
				{
					CS_0024_003C_003E8__locals1._003C_003E4__this.DKHFEECBAOO(t, basePanel);
					basePanel.BNMIMODLHDJ(t, o);
				}

				internal void JIOHABOHHHH(JMONJFCHFJH t, object o)
				{
					basePanel.DCBHBOOGEOM(t, o, HFAJALPMFHP: true);
					basePanel.DEFOMFGDPKE(CS_0024_003C_003E8__locals1.frontUI);
				}

				internal void ANNPFBAIIAK(JMONJFCHFJH t, object o)
				{
					basePanel.DCBHBOOGEOM(t, o);
					basePanel.DEFOMFGDPKE(CS_0024_003C_003E8__locals1.frontUI);
				}

				internal void JEMMEKOODKF(JMONJFCHFJH t, object o)
				{
					CS_0024_003C_003E8__locals1._003C_003E4__this.MLJOJPDFJNF(t, basePanel);
					basePanel.BNMIMODLHDJ(t, o);
				}

				internal void LLGPABCEACO(JMONJFCHFJH t, object o)
				{
					CS_0024_003C_003E8__locals1._003C_003E4__this.MLJOJPDFJNF(t, CS_0024_003C_003E8__locals1.frontUI);
					CS_0024_003C_003E8__locals1.frontUI.BNMIMODLHDJ(t, o, ACDNINCMGFC.DIKJPEKGNGD(CS_0024_003C_003E8__locals1.frontUI, basePanel));
				}

				public JNGIBDGPPFJ()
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

				internal void JGMPEJDOFOO(JMONJFCHFJH t, object o)
				{
					if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xEF*/;
				}

				internal void HGGJGMNEPBC(JMONJFCHFJH t, object o)
				{
					if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xEF*/;
				}
			}

			private static global::CBJBMMNFNCJ<KKFOMIFLPPG> GCFFGJGKJLP = new global::CBJBMMNFNCJ<KKFOMIFLPPG>(4);

			private bool KOIOGLNOFPH;

			private void MLJOJPDFJNF(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB)
			{
				NFCHDGKDMBK.PHPCHPBJCNF.OEAKDHDOBMI(LCHDHKPOFMB as MCCHHLJGDBF);
			}

			protected override void OMLHKOMHNDO()
			{
				PKLLKFBEELE pKLLKFBEELE = new PKLLKFBEELE();
				pKLLKFBEELE._003C_003E4__this = this;
				bool flag = NFCHDGKDMBK.BFNMHCFDELN == EGAFBFHOHLJ.Show;
				int num = 0;
				NJAHFIIIBEB.BFPBGKGEHGH bFPBGKGEHGH = null;
				NJAHFIIIBEB.BFPBGKGEHGH bFPBGKGEHGH2 = null;
				JMONJFCHFJH jMONJFCHFJH = null;
				NJAHFIIIBEB.BFPBGKGEHGH bFPBGKGEHGH3 = null;
				NJAHFIIIBEB.BFPBGKGEHGH bFPBGKGEHGH4 = null;
				pKLLKFBEELE.frontUI = null;
				MCCHHLJGDBF mCCHHLJGDBF = null;
				using (List<MCCHHLJGDBF>.Enumerator enumerator = NFCHDGKDMBK.PHPCHPBJCNF.LDJHLIEIMHJ().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						JNGIBDGPPFJ CS_0024_003C_003E8__locals67 = new JNGIBDGPPFJ();
						CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals1 = pKLLKFBEELE;
						CS_0024_003C_003E8__locals67.basePanel = enumerator.Current;
						bool flag2 = false;
						switch (num)
						{
						case 0:
							if (CS_0024_003C_003E8__locals67.basePanel == BPGGNHGBIBP)
							{
								if (BPGGNHGBIBP.KOGMNNPOCNG)
								{
									num = 1;
									CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals1.frontUI = CS_0024_003C_003E8__locals67.basePanel;
								}
								else
								{
									flag2 = true;
								}
								if (bFPBGKGEHGH == null)
								{
									bFPBGKGEHGH = NJAHFIIIBEB.BFPBGKGEHGH.NHCPLHNBHBC(PCEGKJEEPBI, null, null);
								}
								bFPBGKGEHGH4 = bFPBGKGEHGH;
							}
							else if (BPGGNHGBIBP.AIFBHMMBMNM)
							{
								if (bFPBGKGEHGH2 == null)
								{
									bFPBGKGEHGH2 = NJAHFIIIBEB.BFPBGKGEHGH.NHCPLHNBHBC(PCEGKJEEPBI, null, null);
								}
								bFPBGKGEHGH4 = bFPBGKGEHGH2;
							}
							if (CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals1.frontUI != null && CS_0024_003C_003E8__locals67.basePanel != NFCHDGKDMBK.LHMCPLJPOEG())
							{
								break;
							}
							if (BPGGNHGBIBP.AIFBHMMBMNM)
							{
								CS_0024_003C_003E8__locals67.basePanel.HIKNKDMICKJ();
								JMONJFCHFJH cALAGKJPPDG4 = NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(PCEGKJEEPBI, (JMONJFCHFJH t, object o) =>
								{
									CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals1._003C_003E4__this.MLJOJPDFJNF(t, CS_0024_003C_003E8__locals67.basePanel);
									CS_0024_003C_003E8__locals67.basePanel.BNMIMODLHDJ(t, o);
								}, CS_0024_003C_003E8__locals67.basePanel.IPGNPJKPMJE, (JMONJFCHFJH t, object o) =>
								{
									if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
									{
										/*Error: Invalid branch target*/;
									}
									/*Error near IL_0002: Unknown opcode: 0xEF*/;
								}, CS_0024_003C_003E8__locals67.basePanel);
								bFPBGKGEHGH4.DIFAFJEADCB(cALAGKJPPDG4);
							}
							else
							{
								if (CS_0024_003C_003E8__locals67.basePanel != BPGGNHGBIBP)
								{
									break;
								}
								CS_0024_003C_003E8__locals67.basePanel.HIKNKDMICKJ();
								JMONJFCHFJH cALAGKJPPDG4 = NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(PCEGKJEEPBI, (JMONJFCHFJH t, object o) =>
								{
									CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals1._003C_003E4__this.DKHFEECBAOO(t, CS_0024_003C_003E8__locals67.basePanel);
									CS_0024_003C_003E8__locals67.basePanel.BNMIMODLHDJ(t, o);
								}, CS_0024_003C_003E8__locals67.basePanel.IPGNPJKPMJE, (JMONJFCHFJH t, object o) =>
								{
									if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
									{
										/*Error: Invalid branch target*/;
									}
									/*Error near IL_0002: Unknown opcode: 0xEF*/;
								}, CS_0024_003C_003E8__locals67.basePanel);
								bFPBGKGEHGH4.DIFAFJEADCB(cALAGKJPPDG4);
							}
							break;
						case 1:
							mCCHHLJGDBF = CS_0024_003C_003E8__locals67.basePanel;
							if (flag || KOIOGLNOFPH)
							{
								if (CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals1.frontUI == null)
								{
									UnityEngine.Debug.LogError("Front UI is null !!");
								}
								if (CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals1.frontUI.BFNMHCFDELN == MCCHHLJGDBF.APPKLJPNHMB.Show && CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals1.frontUI.KLBNAEHHOGA())
								{
									bFPBGKGEHGH3 = NJAHFIIIBEB.BFPBGKGEHGH.NHCPLHNBHBC(PCEGKJEEPBI, null, null);
									JMONJFCHFJH cALAGKJPPDG = NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(PCEGKJEEPBI, (JMONJFCHFJH t, object u) =>
									{
									}, CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals1.frontUI.GLLEICKCLEP, null, null);
									bFPBGKGEHGH3.PJAPHGONDLO(cALAGKJPPDG);
								}
								if (CS_0024_003C_003E8__locals67.basePanel.GJJNCJAEFFI())
								{
									if (bFPBGKGEHGH3 == null)
									{
										bFPBGKGEHGH3 = NJAHFIIIBEB.BFPBGKGEHGH.NHCPLHNBHBC(PCEGKJEEPBI, null, null);
									}
									JMONJFCHFJH cALAGKJPPDG2 = NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(PCEGKJEEPBI, (JMONJFCHFJH t, object u) =>
									{
									}, CS_0024_003C_003E8__locals67.basePanel.GLLEICKCLEP, null, null);
									bFPBGKGEHGH3.PJAPHGONDLO(cALAGKJPPDG2);
								}
								if (bFPBGKGEHGH3 == null && (CS_0024_003C_003E8__locals67.basePanel.NGHOELNANMG || DNBIJIJJCFG(CS_0024_003C_003E8__locals67.basePanel) || (CS_0024_003C_003E8__locals67.basePanel.IMMLLBMFILL && CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals1.frontUI.NGHOELNANMG && CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals1.frontUI.NLCEOGLCJCH == MCCHHLJGDBF.DBINMACLOFB.Panel)))
								{
									bFPBGKGEHGH3 = NJAHFIIIBEB.BFPBGKGEHGH.NHCPLHNBHBC(PCEGKJEEPBI, null, null);
									JMONJFCHFJH cALAGKJPPDG3 = NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(PCEGKJEEPBI, CS_0024_003C_003E8__locals67.basePanel.LHLODPIPDPE, CS_0024_003C_003E8__locals67.basePanel.PCCGJLHFHIN, null, null);
									bFPBGKGEHGH3.PJAPHGONDLO(cALAGKJPPDG3);
									CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals1.frontUI.HIKNKDMICKJ();
									JMONJFCHFJH cALAGKJPPDG4 = NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(PCEGKJEEPBI, (JMONJFCHFJH t, object o) =>
									{
										CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals1._003C_003E4__this.MLJOJPDFJNF(t, CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals1.frontUI);
										CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals1.frontUI.BNMIMODLHDJ(t, o, CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals1.frontUI.NLCEOGLCJCH == MCCHHLJGDBF.DBINMACLOFB.Panel);
									}, CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals1.frontUI.IPGNPJKPMJE, (JMONJFCHFJH t, object o) =>
									{
										if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
										{
											/*Error: Invalid branch target*/;
										}
										/*Error near IL_0002: Unknown opcode: 0xEB*/;
									}, CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals1.frontUI);
									bFPBGKGEHGH4.DIFAFJEADCB(cALAGKJPPDG4);
									if (CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals1.frontUI.NLCEOGLCJCH == MCCHHLJGDBF.DBINMACLOFB.Panel || (CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals1.frontUI.NLCEOGLCJCH == MCCHHLJGDBF.DBINMACLOFB.Dialog && CS_0024_003C_003E8__locals67.basePanel.BFNMHCFDELN == MCCHHLJGDBF.APPKLJPNHMB.Hide))
									{
										jMONJFCHFJH = NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(PCEGKJEEPBI, (JMONJFCHFJH t, object o) =>
										{
											CS_0024_003C_003E8__locals67.basePanel.DCBHBOOGEOM(t, o, HFAJALPMFHP: true);
											CS_0024_003C_003E8__locals67.basePanel.DEFOMFGDPKE(CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals1.frontUI);
										}, CS_0024_003C_003E8__locals67.basePanel.JDODBAOFDOD, null, null);
									}
								}
								else
								{
									CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals1.frontUI.HIKNKDMICKJ();
									JMONJFCHFJH cALAGKJPPDG4 = NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(PCEGKJEEPBI, (JMONJFCHFJH t, object o) =>
									{
										CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals1._003C_003E4__this.MLJOJPDFJNF(t, CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals1.frontUI);
										CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals1.frontUI.BNMIMODLHDJ(t, o, ACDNINCMGFC.DIKJPEKGNGD(CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals1.frontUI, CS_0024_003C_003E8__locals67.basePanel));
									}, CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals1.frontUI.IPGNPJKPMJE, (JMONJFCHFJH t, object o) =>
									{
										if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
										{
											/*Error: Invalid branch target*/;
										}
										/*Error near IL_0002: Unknown opcode: 0xEB*/;
									}, CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals1.frontUI);
									bFPBGKGEHGH4.DIFAFJEADCB(cALAGKJPPDG4);
									if (CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals1.frontUI.NLCEOGLCJCH == MCCHHLJGDBF.DBINMACLOFB.Panel || (CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals1.frontUI.NLCEOGLCJCH == MCCHHLJGDBF.DBINMACLOFB.Dialog && CS_0024_003C_003E8__locals67.basePanel.BFNMHCFDELN == MCCHHLJGDBF.APPKLJPNHMB.Hide))
									{
										jMONJFCHFJH = NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(PCEGKJEEPBI, (JMONJFCHFJH t, object o) =>
										{
											CS_0024_003C_003E8__locals67.basePanel.DCBHBOOGEOM(t, o);
											CS_0024_003C_003E8__locals67.basePanel.DEFOMFGDPKE(CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals1.frontUI);
										}, CS_0024_003C_003E8__locals67.basePanel.JDODBAOFDOD, null, null);
									}
								}
								if (CS_0024_003C_003E8__locals67.CS_0024_003C_003E8__locals1.frontUI.NLCEOGLCJCH != MCCHHLJGDBF.DBINMACLOFB.Panel && CS_0024_003C_003E8__locals67.basePanel.BFNMHCFDELN == MCCHHLJGDBF.APPKLJPNHMB.Show)
								{
									jMONJFCHFJH = NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(PCEGKJEEPBI, CS_0024_003C_003E8__locals67.basePanel.MOIBNHHLDPO, CS_0024_003C_003E8__locals67.basePanel.JDODBAOFDOD, null, null);
								}
							}
							flag2 = true;
							break;
						}
						if (flag2)
						{
							break;
						}
					}
				}
				NJDNDLKFDKP nJDNDLKFDKP = null;
				if (mCCHHLJGDBF != null && BPGGNHGBIBP != null && BPGGNHGBIBP.NLCEOGLCJCH == MCCHHLJGDBF.DBINMACLOFB.Panel)
				{
					nJDNDLKFDKP = NJDNDLKFDKP.AKDMMADAGGP(PCEGKJEEPBI, mCCHHLJGDBF);
				}
				DIFAFJEADCB(bFPBGKGEHGH2);
				bFPBGKGEHGH?.CNBIGEOONOG(bFPBGKGEHGH2);
				jMONJFCHFJH?.CNBIGEOONOG(bFPBGKGEHGH2);
				if (bFPBGKGEHGH3 != null)
				{
					DIFAFJEADCB(bFPBGKGEHGH);
					DIFAFJEADCB(bFPBGKGEHGH3);
					DIFAFJEADCB(nJDNDLKFDKP);
					DIFAFJEADCB(jMONJFCHFJH);
				}
				else
				{
					nJDNDLKFDKP?.CNBIGEOONOG(bFPBGKGEHGH);
					PJAPHGONDLO(bFPBGKGEHGH);
					PJAPHGONDLO(nJDNDLKFDKP);
					PJAPHGONDLO(jMONJFCHFJH);
				}
			}

			public static KKFOMIFLPPG IKMNEAFHKNE(KOOODOBOGBA HDDMNHHEMBO, CEPFGOGEGON BLFBLAOBDHC, MCCHHLJGDBF CHKIGDCEAAL, bool KOIOGLNOFPH = false)
			{
				KKFOMIFLPPG kKFOMIFLPPG = GCFFGJGKJLP.KIOMHMGBHLJ();
				kKFOMIFLPPG.LPGHBBNLIFA(HDDMNHHEMBO, BLFBLAOBDHC, CHKIGDCEAAL, null);
				CHKIGDCEAAL?.HIKNKDMICKJ();
				kKFOMIFLPPG.KOIOGLNOFPH = KOIOGLNOFPH;
				return kKFOMIFLPPG;
			}

			public KKFOMIFLPPG()
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ < (int)checked((sbyte)/*Error near IL_0002: ldarg 3 (out-of-bounds)*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}

			private bool DNBIJIJJCFG(MCCHHLJGDBF CHKIGDCEAAL)
			{
				if (CHKIGDCEAAL == null)
				{
					return false;
				}
				if (CHKIGDCEAAL.NLCEOGLCJCH != MCCHHLJGDBF.DBINMACLOFB.Dialog)
				{
					return false;
				}
				MCCHHLJGDBF mCCHHLJGDBF = NFCHDGKDMBK.PHPCHPBJCNF.MDDEGNPFIDK(CHKIGDCEAAL);
				if (mCCHHLJGDBF == null)
				{
					return false;
				}
				if (mCCHHLJGDBF.NGHOELNANMG)
				{
					return true;
				}
				return false;
			}

			public override void IGLHALBFJMC()
			{
				GCFFGJGKJLP.GCOIBHGFMOC(this);
			}

			private void DKHFEECBAOO(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB)
			{
				NFCHDGKDMBK.PHPCHPBJCNF.BPHECINOEEH(LCHDHKPOFMB as MCCHHLJGDBF);
			}
		}

		public class CHLELNEKKOI : ONAIKGLPCBM
		{
			[CompilerGenerated]
			private sealed class HAMJONKKNFN
			{
				public CHLELNEKKOI _003C_003E4__this;

				public MCCHHLJGDBF topPanel;

				public bool cameraStart;

				public bool newCreatePanel;

				public MCCHHLJGDBF frontUI;

				internal void HGGJGMNEPBC(JMONJFCHFJH u, object o)
				{
					if (_003C_003E4__this.BPGGNHGBIBP.LLODOHKONNJ.NHKPCEKHMKG == 554)
					{
						Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.HallScene);
					}
					if (newCreatePanel)
					{
						_003C_003E4__this.BPGGNHGBIBP.DCKJFOOFMOF(u, o, _003C_003E4__this.BPGGNHGBIBP.NGHOELNANMG && !cameraStart);
					}
					else
					{
						_003C_003E4__this.BPGGNHGBIBP.DCBHBOOGEOM(u, o, _003C_003E4__this.BPGGNHGBIBP.NGHOELNANMG && !cameraStart);
						_003C_003E4__this.BPGGNHGBIBP.DEFOMFGDPKE(frontUI);
					}
					Singleton<KOOODOBOGBA>.Instance.GMLEKBOJEFN(_003C_003E4__this.PLMBFCMOJJK.NHKPCEKHMKG);
				}

				internal void JEMMEKOODKF(JMONJFCHFJH t, object u)
				{
					topPanel.BNMIMODLHDJ(t, u, !cameraStart && _003C_003E4__this.BPGGNHGBIBP.NGHOELNANMG);
				}

				public HAMJONKKNFN()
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

				internal bool BIPBGPECBEL(MCCHHLJGDBF p)
				{
					return p.LLODOHKONNJ.NHKPCEKHMKG == _003C_003E4__this.PLMBFCMOJJK.NHKPCEKHMKG;
				}
			}

			[CompilerGenerated]
			private sealed class JACANDPFELE
			{
				public MCCHHLJGDBF panel;

				public bool curCameraBack;

				public HAMJONKKNFN CS_0024_003C_003E8__locals1;

				internal void BJAGJNBICEP(JMONJFCHFJH t, object o)
				{
					panel.BNMIMODLHDJ(t, o, !curCameraBack && panel.NLCEOGLCJCH == MCCHHLJGDBF.DBINMACLOFB.Panel && CS_0024_003C_003E8__locals1._003C_003E4__this.BPGGNHGBIBP.NGHOELNANMG);
				}

				internal void BDDFJHFKJMK(JMONJFCHFJH t, object u)
				{
					panel.ENGADFKMDHK(t, u);
				}

				public JACANDPFELE()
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
			private sealed class FHLOEOOFADK
			{
				public MCCHHLJGDBF ui;

				public FHLOEOOFADK()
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

				internal void JIOHABOHHHH(JMONJFCHFJH t, object u)
				{
					ui.ENGADFKMDHK(t, u);
				}
			}

			private static readonly global::CBJBMMNFNCJ<CHLELNEKKOI> GCFFGJGKJLP = new global::CBJBMMNFNCJ<CHLELNEKKOI>(4);

			private GMLPMNKCHCO PLMBFCMOJJK;

			private BMHIBLOJGNF IANGLIEFIKJ;

			protected override void OMLHKOMHNDO()
			{
				HAMJONKKNFN CS_0024_003C_003E8__locals55 = new HAMJONKKNFN();
				CS_0024_003C_003E8__locals55._003C_003E4__this = this;
				CS_0024_003C_003E8__locals55.newCreatePanel = true;
				foreach (MCCHHLJGDBF item in NFCHDGKDMBK.PHPCHPBJCNF.LDJHLIEIMHJ())
				{
					if (item.LLODOHKONNJ.NHKPCEKHMKG == PLMBFCMOJJK.NHKPCEKHMKG)
					{
						BPGGNHGBIBP = item;
						CS_0024_003C_003E8__locals55.newCreatePanel = false;
						break;
					}
				}
				JMONJFCHFJH jMONJFCHFJH = null;
				NJAHFIIIBEB.BFPBGKGEHGH bFPBGKGEHGH = NJAHFIIIBEB.BFPBGKGEHGH.NHCPLHNBHBC(PCEGKJEEPBI, null, null);
				if (CS_0024_003C_003E8__locals55.newCreatePanel)
				{
					MCCHHLJGDBF mCCHHLJGDBF = IJJEFFNFHFH.MBPEOKAABPB.FirstOrDefault((MCCHHLJGDBF p) => p.LLODOHKONNJ.NHKPCEKHMKG == CS_0024_003C_003E8__locals55._003C_003E4__this.PLMBFCMOJJK.NHKPCEKHMKG);
					if (mCCHHLJGDBF != null)
					{
						IJJEFFNFHFH.MBPEOKAABPB.Remove(mCCHHLJGDBF);
					}
					BPGGNHGBIBP = (MCCHHLJGDBF)Activator.CreateInstance(PLMBFCMOJJK.CCPPPGHAEBJ, NFCHDGKDMBK, PLMBFCMOJJK, IANGLIEFIKJ);
					jMONJFCHFJH = NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(PCEGKJEEPBI, BPGGNHGBIBP.CBBBACEDFIK, null, null, null);
				}
				CS_0024_003C_003E8__locals55.topPanel = NFCHDGKDMBK.PHPCHPBJCNF.KLPGCPKHNKC;
				CS_0024_003C_003E8__locals55.frontUI = NFCHDGKDMBK.PHPCHPBJCNF.KLPGCPKHNKC;
				bool flag = false;
				if (BPGGNHGBIBP.LLODOHKONNJ.NHKPCEKHMKG == 554)
				{
					MCCHHLJGDBF mCCHHLJGDBF2 = null;
					foreach (MCCHHLJGDBF item2 in NFCHDGKDMBK.PHPCHPBJCNF.LDJHLIEIMHJ())
					{
						if (mCCHHLJGDBF2 != null)
						{
							JACANDPFELE CS_0024_003C_003E8__locals40 = new JACANDPFELE();
							CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals55;
							DKHFEECBAOO(null, mCCHHLJGDBF2);
							CS_0024_003C_003E8__locals40.panel = mCCHHLJGDBF2;
							CS_0024_003C_003E8__locals40.curCameraBack = mCCHHLJGDBF2.BFNMHCFDELN == MCCHHLJGDBF.APPKLJPNHMB.Show && mCCHHLJGDBF2.KLBNAEHHOGA();
							flag |= CS_0024_003C_003E8__locals40.curCameraBack;
							JMONJFCHFJH jMONJFCHFJH2 = null;
							if (CS_0024_003C_003E8__locals40.curCameraBack)
							{
								jMONJFCHFJH2 = NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(PCEGKJEEPBI, (JMONJFCHFJH t, object u) =>
								{
								}, mCCHHLJGDBF2.GLLEICKCLEP, null, null);
								bFPBGKGEHGH.PJAPHGONDLO(jMONJFCHFJH2);
							}
							JMONJFCHFJH jMONJFCHFJH3 = NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(PCEGKJEEPBI, (JMONJFCHFJH t, object o) =>
							{
								CS_0024_003C_003E8__locals40.panel.BNMIMODLHDJ(t, o, !CS_0024_003C_003E8__locals40.curCameraBack && CS_0024_003C_003E8__locals40.panel.NLCEOGLCJCH == MCCHHLJGDBF.DBINMACLOFB.Panel && CS_0024_003C_003E8__locals40.CS_0024_003C_003E8__locals1._003C_003E4__this.BPGGNHGBIBP.NGHOELNANMG);
							}, mCCHHLJGDBF2.IPGNPJKPMJE, (JMONJFCHFJH t, object u) =>
							{
								CS_0024_003C_003E8__locals40.panel.ENGADFKMDHK(t, u);
							}, null);
							if (jMONJFCHFJH2 != null)
							{
								jMONJFCHFJH3.CNBIGEOONOG(jMONJFCHFJH2);
							}
							bFPBGKGEHGH.PJAPHGONDLO(jMONJFCHFJH3);
						}
						if (BPGGNHGBIBP == item2)
						{
							break;
						}
						mCCHHLJGDBF2 = item2;
					}
					CS_0024_003C_003E8__locals55.topPanel = BPGGNHGBIBP;
				}
				else if (BPGGNHGBIBP.NLCEOGLCJCH == MCCHHLJGDBF.DBINMACLOFB.Panel)
				{
					using List<MCCHHLJGDBF>.Enumerator enumerator = NFCHDGKDMBK.PHPCHPBJCNF.LDJHLIEIMHJ().GetEnumerator();
					while (enumerator.MoveNext())
					{
						FHLOEOOFADK CS_0024_003C_003E8__locals41 = new FHLOEOOFADK();
						CS_0024_003C_003E8__locals41.ui = enumerator.Current;
						if (CS_0024_003C_003E8__locals41.ui.NLCEOGLCJCH == MCCHHLJGDBF.DBINMACLOFB.Dialog)
						{
							if (!CS_0024_003C_003E8__locals41.ui.EBJFCANJLLO)
							{
								CS_0024_003C_003E8__locals55.topPanel = CS_0024_003C_003E8__locals41.ui;
								break;
							}
							DKHFEECBAOO(null, CS_0024_003C_003E8__locals41.ui);
							JMONJFCHFJH cALAGKJPPDG = NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(PCEGKJEEPBI, CS_0024_003C_003E8__locals41.ui.BNMIMODLHDJ, CS_0024_003C_003E8__locals41.ui.IPGNPJKPMJE, (JMONJFCHFJH t, object u) =>
							{
								CS_0024_003C_003E8__locals41.ui.ENGADFKMDHK(t, u);
							}, null);
							bFPBGKGEHGH.PJAPHGONDLO(cALAGKJPPDG);
						}
						if (CS_0024_003C_003E8__locals55.topPanel == CS_0024_003C_003E8__locals41.ui)
						{
							break;
						}
					}
				}
				CS_0024_003C_003E8__locals55.cameraStart = BPGGNHGBIBP.GJJNCJAEFFI();
				bFPBGKGEHGH.PJAPHGONDLO(jMONJFCHFJH);
				if (CS_0024_003C_003E8__locals55.cameraStart)
				{
					JMONJFCHFJH cALAGKJPPDG2 = NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(PCEGKJEEPBI, (JMONJFCHFJH t, object u) =>
					{
					}, BPGGNHGBIBP.GLLEICKCLEP, null, null);
					bFPBGKGEHGH.PJAPHGONDLO(cALAGKJPPDG2);
				}
				if (CS_0024_003C_003E8__locals55.newCreatePanel)
				{
					JMONJFCHFJH jMONJFCHFJH4 = NJAHFIIIBEB.JMNJKCMBFGC.GEPGPCLFDMP(PCEGKJEEPBI, DLFDFLKLCJD, null, null);
					jMONJFCHFJH4.CNBIGEOONOG(jMONJFCHFJH);
					bFPBGKGEHGH.DIFAFJEADCB(jMONJFCHFJH4);
					JMONJFCHFJH cALAGKJPPDG3 = NJAHFIIIBEB.JMNJKCMBFGC.GEPGPCLFDMP(PCEGKJEEPBI, BPGGNHGBIBP.JOPPADKJNAB, BPGGNHGBIBP.LPGHBBNLIFA, null);
					bFPBGKGEHGH.DIFAFJEADCB(cALAGKJPPDG3);
				}
				else
				{
					JMONJFCHFJH cALAGKJPPDG4 = NJAHFIIIBEB.JMNJKCMBFGC.GEPGPCLFDMP(PCEGKJEEPBI, FGGPHGHDCPE, null, null);
					bFPBGKGEHGH.DIFAFJEADCB(cALAGKJPPDG4);
				}
				DIFAFJEADCB(bFPBGKGEHGH);
				NJAHFIIIBEB.BFPBGKGEHGH bFPBGKGEHGH2 = NJAHFIIIBEB.BFPBGKGEHGH.NHCPLHNBHBC(PCEGKJEEPBI, null, null);
				JMONJFCHFJH jMONJFCHFJH5 = null;
				if (CS_0024_003C_003E8__locals55.topPanel != null && BPGGNHGBIBP.NLCEOGLCJCH == MCCHHLJGDBF.DBINMACLOFB.Panel && CS_0024_003C_003E8__locals55.topPanel.LLODOHKONNJ.NHKPCEKHMKG != BPGGNHGBIBP.LLODOHKONNJ.NHKPCEKHMKG)
				{
					jMONJFCHFJH5 = NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(PCEGKJEEPBI, (JMONJFCHFJH t, object u) =>
					{
						CS_0024_003C_003E8__locals55.topPanel.BNMIMODLHDJ(t, u, !CS_0024_003C_003E8__locals55.cameraStart && CS_0024_003C_003E8__locals55._003C_003E4__this.BPGGNHGBIBP.NGHOELNANMG);
					}, CS_0024_003C_003E8__locals55.topPanel.IPGNPJKPMJE, null, null);
				}
				if (CS_0024_003C_003E8__locals55.cameraStart || BPGGNHGBIBP.NGHOELNANMG)
				{
					NJAHFIIIBEB.BFPBGKGEHGH bFPBGKGEHGH3 = NJAHFIIIBEB.BFPBGKGEHGH.NHCPLHNBHBC(PCEGKJEEPBI, null, null);
					JMONJFCHFJH cALAGKJPPDG5 = NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(PCEGKJEEPBI, (JMONJFCHFJH t, object u) =>
					{
					}, BPGGNHGBIBP.GLLEICKCLEP, null, null);
					if (jMONJFCHFJH5 != null)
					{
						bFPBGKGEHGH3.PJAPHGONDLO(jMONJFCHFJH5);
					}
					bFPBGKGEHGH3.PJAPHGONDLO(cALAGKJPPDG5);
					DIFAFJEADCB(bFPBGKGEHGH3);
				}
				else
				{
					bFPBGKGEHGH2.PJAPHGONDLO(jMONJFCHFJH5);
				}
				NJDNDLKFDKP cALAGKJPPDG6 = NJDNDLKFDKP.AKDMMADAGGP(PCEGKJEEPBI, BPGGNHGBIBP, CS_0024_003C_003E8__locals55.newCreatePanel);
				DIFAFJEADCB(cALAGKJPPDG6);
				JMONJFCHFJH cALAGKJPPDG7 = NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(PCEGKJEEPBI, (JMONJFCHFJH u, object o) =>
				{
					if (CS_0024_003C_003E8__locals55._003C_003E4__this.BPGGNHGBIBP.LLODOHKONNJ.NHKPCEKHMKG == 554)
					{
						Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.HallScene);
					}
					if (CS_0024_003C_003E8__locals55.newCreatePanel)
					{
						CS_0024_003C_003E8__locals55._003C_003E4__this.BPGGNHGBIBP.DCKJFOOFMOF(u, o, CS_0024_003C_003E8__locals55._003C_003E4__this.BPGGNHGBIBP.NGHOELNANMG && !CS_0024_003C_003E8__locals55.cameraStart);
					}
					else
					{
						CS_0024_003C_003E8__locals55._003C_003E4__this.BPGGNHGBIBP.DCBHBOOGEOM(u, o, CS_0024_003C_003E8__locals55._003C_003E4__this.BPGGNHGBIBP.NGHOELNANMG && !CS_0024_003C_003E8__locals55.cameraStart);
						CS_0024_003C_003E8__locals55._003C_003E4__this.BPGGNHGBIBP.DEFOMFGDPKE(CS_0024_003C_003E8__locals55.frontUI);
					}
					Singleton<KOOODOBOGBA>.Instance.GMLEKBOJEFN(CS_0024_003C_003E8__locals55._003C_003E4__this.PLMBFCMOJJK.NHKPCEKHMKG);
				}, BPGGNHGBIBP.JDODBAOFDOD, null, null);
				if (CS_0024_003C_003E8__locals55.cameraStart || BPGGNHGBIBP.NGHOELNANMG)
				{
					bFPBGKGEHGH2.DIFAFJEADCB(cALAGKJPPDG7);
				}
				else
				{
					bFPBGKGEHGH2.PJAPHGONDLO(cALAGKJPPDG7);
				}
				DIFAFJEADCB(bFPBGKGEHGH2);
			}

			private void DKHFEECBAOO(JMONJFCHFJH AJHOHMNKFJH, object MHKAFCPGLBK)
			{
				NFCHDGKDMBK.PHPCHPBJCNF.OEAKDHDOBMI(MHKAFCPGLBK as MCCHHLJGDBF);
			}

			public CHLELNEKKOI()
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ < (int)checked((sbyte)/*Error near IL_0002: ldarg 3 (out-of-bounds)*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}

			private void DLFDFLKLCJD(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB)
			{
				NFCHDGKDMBK.PHPCHPBJCNF.DKFGGMGIDHM(BPGGNHGBIBP);
				NFCHDGKDMBK.EODPCNAKHKH.Remove(BPGGNHGBIBP.LLODOHKONNJ.NHKPCEKHMKG);
			}

			public override void IGLHALBFJMC()
			{
				GCFFGJGKJLP.GCOIBHGFMOC(this);
			}

			public override void Clear()
			{
				base.Clear();
				IJJEFFNFHFH = null;
				BPGGNHGBIBP = null;
				NFCHDGKDMBK = null;
			}

			public static CHLELNEKKOI IKMNEAFHKNE(KOOODOBOGBA HDDMNHHEMBO, CEPFGOGEGON BLFBLAOBDHC, GMLPMNKCHCO KDNCMCAJFFC, BMHIBLOJGNF JKDLNFGCMHA)
			{
				CHLELNEKKOI cHLELNEKKOI = GCFFGJGKJLP.KIOMHMGBHLJ();
				cHLELNEKKOI.LPGHBBNLIFA(HDDMNHHEMBO, BLFBLAOBDHC, KDNCMCAJFFC, JKDLNFGCMHA);
				return cHLELNEKKOI;
			}

			private void LPGHBBNLIFA(KOOODOBOGBA HDDMNHHEMBO, CEPFGOGEGON BLFBLAOBDHC, GMLPMNKCHCO BCKBCLNABKG, BMHIBLOJGNF JKDLNFGCMHA)
			{
				LPGHBBNLIFA(HDDMNHHEMBO, BLFBLAOBDHC, null, null);
				PLMBFCMOJJK = BCKBCLNABKG;
				IANGLIEFIKJ = JKDLNFGCMHA;
			}

			private void FGGPHGHDCPE(JMONJFCHFJH AJHOHMNKFJH, object MHKAFCPGLBK)
			{
				NFCHDGKDMBK.PHPCHPBJCNF.FKLEABOKHPJ(BPGGNHGBIBP);
				NFCHDGKDMBK.EODPCNAKHKH.Remove(BPGGNHGBIBP.LLODOHKONNJ.NHKPCEKHMKG);
			}
		}

		public class FOLBOJEEELJ : MCCHHLJGDBF
		{
			public struct MBHMHOMOJKJ
			{
				public object CEGOMBCLFEM;

				public string GOLAOIABNFD;

				public string NGKDJOAJPGD;

				public string PPNIOCPKHAJ;

				public Sprite EPBLIDJLAGC;

				public MessageBoxAction PNBKEKBEALL;

				public string GJOAPGIIBCP;

				public Sprite INGEFGIHGLD;

				public MessageBoxAction FLKHFKCODLD;

				public MessageBoxAction APOCDIBOIOH;

				public MessageBox.MNHIMMPCGOE MBGAGEAOCBB;

				public bool ONFDAMPJGNA;

				public bool OHHNONBGEAD;

				public static MBHMHOMOJKJ NMHGHBDPPMJ(string FGEANDDHBBM, string FCMKJABEDAA, object BLBAOLKJKLI, MessageBoxAction GJLMBIAACPN, MessageBoxAction BJCDOJOJFDD)
				{
					return new MBHMHOMOJKJ
					{
						CEGOMBCLFEM = BLBAOLKJKLI,
						GOLAOIABNFD = FGEANDDHBBM,
						NGKDJOAJPGD = FCMKJABEDAA,
						PNBKEKBEALL = GJLMBIAACPN,
						FLKHFKCODLD = BJCDOJOJFDD
					};
				}

				public static MBHMHOMOJKJ NMHGHBDPPMJ(string FGEANDDHBBM, string FCMKJABEDAA, MessageBoxAction GJLMBIAACPN = null, MessageBoxAction BJCDOJOJFDD = null, MessageBoxAction DCMFMMPBBHK = null, string ANDIBPAPCOP = null, string DJPEMAKFHAK = null, Sprite FAJEJFNLIAM = null, Sprite JOAJDJJFJNL = null)
				{
					return new MBHMHOMOJKJ
					{
						CEGOMBCLFEM = null,
						ONFDAMPJGNA = false,
						GOLAOIABNFD = FGEANDDHBBM,
						NGKDJOAJPGD = FCMKJABEDAA,
						PNBKEKBEALL = GJLMBIAACPN,
						PPNIOCPKHAJ = ANDIBPAPCOP,
						EPBLIDJLAGC = FAJEJFNLIAM,
						FLKHFKCODLD = BJCDOJOJFDD,
						GJOAPGIIBCP = DJPEMAKFHAK,
						INGEFGIHGLD = JOAJDJJFJNL,
						APOCDIBOIOH = DCMFMMPBBHK,
						MBGAGEAOCBB = MessageBox.MNHIMMPCGOE.eNone
					};
				}

				public static MBHMHOMOJKJ JIBPFIGNDNM(string FGEANDDHBBM, string FCMKJABEDAA, object BLBAOLKJKLI)
				{
					return new MBHMHOMOJKJ
					{
						CEGOMBCLFEM = BLBAOLKJKLI,
						GOLAOIABNFD = FGEANDDHBBM,
						NGKDJOAJPGD = FCMKJABEDAA,
						MBGAGEAOCBB = MessageBox.MNHIMMPCGOE.eNone,
						OHHNONBGEAD = true
					};
				}

				public static MBHMHOMOJKJ NMHGHBDPPMJ(string FGEANDDHBBM, string FCMKJABEDAA, string IPAJCGCGKEC, string EPNFJDAGIMO, MessageBox.MNHIMMPCGOE LIGNEHLDCCF, object BLBAOLKJKLI = null, MessageBoxAction GJLMBIAACPN = null, MessageBoxAction BJCDOJOJFDD = null)
				{
					return new MBHMHOMOJKJ
					{
						CEGOMBCLFEM = BLBAOLKJKLI,
						GOLAOIABNFD = FGEANDDHBBM,
						NGKDJOAJPGD = FCMKJABEDAA,
						PPNIOCPKHAJ = IPAJCGCGKEC,
						PNBKEKBEALL = GJLMBIAACPN,
						GJOAPGIIBCP = EPNFJDAGIMO,
						FLKHFKCODLD = BJCDOJOJFDD,
						MBGAGEAOCBB = LIGNEHLDCCF
					};
				}

				public static MBHMHOMOJKJ NMHGHBDPPMJ(string FGEANDDHBBM, string FCMKJABEDAA, object BLBAOLKJKLI, MessageBoxAction GJLMBIAACPN, bool ONFDAMPJGNA)
				{
					return new MBHMHOMOJKJ
					{
						CEGOMBCLFEM = BLBAOLKJKLI,
						GOLAOIABNFD = FGEANDDHBBM,
						NGKDJOAJPGD = FCMKJABEDAA,
						PNBKEKBEALL = GJLMBIAACPN,
						MBGAGEAOCBB = MessageBox.MNHIMMPCGOE.eMidBtn,
						ONFDAMPJGNA = ONFDAMPJGNA
					};
				}

				public static MBHMHOMOJKJ NMHGHBDPPMJ(string FGEANDDHBBM, string FCMKJABEDAA, bool NLCODEJNECC, MessageBox.MNHIMMPCGOE LIGNEHLDCCF, object BLBAOLKJKLI = null, MessageBoxAction GJLMBIAACPN = null, MessageBoxAction BJCDOJOJFDD = null)
				{
					return new MBHMHOMOJKJ
					{
						CEGOMBCLFEM = BLBAOLKJKLI,
						GOLAOIABNFD = FGEANDDHBBM,
						NGKDJOAJPGD = FCMKJABEDAA,
						ONFDAMPJGNA = NLCODEJNECC,
						PNBKEKBEALL = GJLMBIAACPN,
						FLKHFKCODLD = BJCDOJOJFDD,
						MBGAGEAOCBB = LIGNEHLDCCF
					};
				}

				public static MBHMHOMOJKJ NMHGHBDPPMJ(string FGEANDDHBBM, string FCMKJABEDAA, object BLBAOLKJKLI, MessageBoxAction GJLMBIAACPN)
				{
					return new MBHMHOMOJKJ
					{
						CEGOMBCLFEM = BLBAOLKJKLI,
						GOLAOIABNFD = FGEANDDHBBM,
						NGKDJOAJPGD = FCMKJABEDAA,
						PNBKEKBEALL = GJLMBIAACPN,
						FLKHFKCODLD = GJLMBIAACPN,
						MBGAGEAOCBB = MessageBox.MNHIMMPCGOE.eMidBtn
					};
				}
			}

			private MBHMHOMOJKJ FKBKMEFPPLH;

			public Transform KNFFJDIGHPM;

			public Button JHMFOGPNHGI;

			public Button BJDPBHMGDGL;

			public Button BOCMNINGBAF;

			public Text JBNALBCLBPP;

			public Transform POHDAALIPAI;

			public Transform DEMAKMFEPDE;

			public Button FFOEDKFLKEG;

			public Text EPBMDBCALEE;

			public Button NFMCFCNNHEJ;

			public Button LAFKKELAGDP;

			public Text CFAPJIEOAIL;

			public Text FABBDANKDNG;

			public Image GNIHGGICHPF;

			public Image AFJPGIGKLAK;

			public Image PMIMGMNDPCG;

			public Text FGEANDDHBBM;

			public Text FCMKJABEDAA;

			public RectTransform EFPEFLMBJKD;

			public Transform JMCLOAHLPJA;

			public Text JDOHMMIMPCK;

			public Transform FDNPGFBAJLL;

			public Text EFKEHKPFKBN;

			public Text DAOBHJFNAGD;

			public RectTransform LNHKMAFGDEK;

			public Image HJNDKHKDJJJ;

			public Image PJEKLOMKNLK;

			private string HKPAOFLPNDA;

			private string LPGFOHMPLNN;

			private Sprite PGNEFOKMHGI;

			private Sprite GGOINEACBIC;

			public RectTransform LNIACOPJJLJ;

			public RectTransform NAEHDGMNKHE;

			public RectTransform IMBLCIBOHFO;

			public RectTransform PCLLENDKKBP;

			public RectTransform JLCCLAPFBKM;

			[CompilerGenerated]
			private void MMDCKDKAGDI()
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Expected I4, but got Unknown
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)checked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/);
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}

			public FOLBOJEEELJ(CEPFGOGEGON NLNIODAMACF, GMLPMNKCHCO BCKBCLNABKG, BMHIBLOJGNF BLBAOLKJKLI)
				: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
			{
				FKBKMEFPPLH = (MBHMHOMOJKJ)BLBAOLKJKLI.CEGOMBCLFEM;
				NLCEOGLCJCH = DBINMACLOFB.Dialog;
				LNLDGGEBFHI = AAMKJNBPDLB();
			}

			[CompilerGenerated]
			private void PMCEKOKNLCA()
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Expected I4, but got Unknown
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)checked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/);
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}

			private void IPNFKGMIGKJ(Transform GLBFMEOGCKC)
			{
				LuaBindingNew component = GLBFMEOGCKC.GetComponent<LuaBindingNew>();
				EFPEFLMBJKD = component.GetComponent<RectTransform>();
				FGEANDDHBBM = component.GMBACJEEACH<Text>("mText_Title");
				FCMKJABEDAA = component.GMBACJEEACH<Text>("mText_Content");
				NFMCFCNNHEJ = component.GMBACJEEACH<Button>("mBtn_Cancel");
				KNFFJDIGHPM = component.GMBACJEEACH<RectTransform>("mTrans_Cancel");
				CFAPJIEOAIL = NFMCFCNNHEJ.transform.Find("Root/GrpText/Text_Name").GetComponent<Text>();
				NFMCFCNNHEJ.onClick.AddListener(JOLABLNNLPK);
				PJEKLOMKNLK = NFMCFCNNHEJ.transform.Find("Root/GrpIconState/Img_Icon").GetComponent<Image>();
				LAFKKELAGDP = component.GMBACJEEACH<Button>("mBtn_Ok");
				POHDAALIPAI = component.GMBACJEEACH<RectTransform>("mTrans_Ok");
				FABBDANKDNG = LAFKKELAGDP.transform.Find("Root/GrpText/Text_Name").GetComponent<Text>();
				LAFKKELAGDP.onClick.AddListener(HOLNGGADBOO);
				HJNDKHKDJJJ = LAFKKELAGDP.transform.Find("Root/GrpIconState/Img_Icon").GetComponent<Image>();
				BOCMNINGBAF = component.GMBACJEEACH<Button>("mBtn_Goto");
				DEMAKMFEPDE = component.GMBACJEEACH<RectTransform>("mTrans_Goto");
				JBNALBCLBPP = BOCMNINGBAF.transform.Find("Root/GrpText/Text_Name").GetComponent<Text>();
				BOCMNINGBAF.onClick.AddListener(HOLNGGADBOO);
				JHMFOGPNHGI = component.GMBACJEEACH<Button>("mBtn_BgClose");
				JHMFOGPNHGI.onClick.AddListener(PMFPKGHKKNI);
				BJDPBHMGDGL = component.GMBACJEEACH<Button>("mBtn_Close");
				BJDPBHMGDGL.onClick.AddListener(PMFPKGHKKNI);
				LNIACOPJJLJ = component.GMBACJEEACH<RectTransform>("mTrans_PsCancel");
				NAEHDGMNKHE = component.GMBACJEEACH<RectTransform>("mTrans_PsConfirm");
				IMBLCIBOHFO = component.GMBACJEEACH<RectTransform>("mTrans_PsGoto");
				PCLLENDKKBP = component.GMBACJEEACH<RectTransform>("mTrans_PsClose");
				JLCCLAPFBKM = component.GMBACJEEACH<RectTransform>("mTrans_PsCancel2");
				component.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Cancel, LNIACOPJJLJ, () =>
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					//IL_0004: Expected I4, but got Unknown
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)checked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/);
					if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				});
				component.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Cancel, JLCCLAPFBKM, () =>
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					//IL_0004: Expected I4, but got Unknown
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)checked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/);
					if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				});
			}

			private void HOLNGGADBOO()
			{
				if (FKBKMEFPPLH.OHHNONBGEAD)
				{
					return;
				}
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
				try
				{
					FKBKMEFPPLH.PNBKEKBEALL?.Invoke(FKBKMEFPPLH.CEGOMBCLFEM);
				}
				catch (Exception ex)
				{
					LoggerHelper.Error(ex.ToString());
				}
			}

			protected override void HEIOIBOCHLK()
			{
				base.HEIOIBOCHLK();
				MessageBox.MNHIMMPCGOE mBGAGEAOCBB = FKBKMEFPPLH.MBGAGEAOCBB;
				FCMKJABEDAA.text = FKBKMEFPPLH.NGKDJOAJPGD;
				FGEANDDHBBM.text = FKBKMEFPPLH.GOLAOIABNFD;
				bool flag = true;
				if ((mBGAGEAOCBB & MessageBox.MNHIMMPCGOE.eMidBtn) != 0)
				{
					if (FKBKMEFPPLH.PPNIOCPKHAJ != null)
					{
						FABBDANKDNG.text = FKBKMEFPPLH.PPNIOCPKHAJ;
					}
					flag = false;
					HNPDKPBBNJF.EJIOKCJNFOL(KNFFJDIGHPM, JLDANEKNAAH: false);
				}
				else
				{
					flag = true;
					HNPDKPBBNJF.EJIOKCJNFOL(KNFFJDIGHPM, JLDANEKNAAH: true);
				}
				if ((mBGAGEAOCBB & MessageBox.MNHIMMPCGOE.eGotoBtn) != 0)
				{
					if (FKBKMEFPPLH.PPNIOCPKHAJ != null)
					{
						EPBMDBCALEE.text = FKBKMEFPPLH.PPNIOCPKHAJ;
						JBNALBCLBPP.text = FKBKMEFPPLH.PPNIOCPKHAJ;
					}
					HNPDKPBBNJF.EJIOKCJNFOL(DEMAKMFEPDE, JLDANEKNAAH: true);
					HNPDKPBBNJF.EJIOKCJNFOL(POHDAALIPAI, JLDANEKNAAH: false);
				}
				else
				{
					if (FKBKMEFPPLH.PPNIOCPKHAJ != null)
					{
						HKPAOFLPNDA = FABBDANKDNG.text;
						FABBDANKDNG.text = FKBKMEFPPLH.PPNIOCPKHAJ;
						JBNALBCLBPP.text = FKBKMEFPPLH.PPNIOCPKHAJ;
					}
					if (FKBKMEFPPLH.GJOAPGIIBCP != null)
					{
						LPGFOHMPLNN = CFAPJIEOAIL.text;
						CFAPJIEOAIL.text = FKBKMEFPPLH.GJOAPGIIBCP;
					}
					HNPDKPBBNJF.EJIOKCJNFOL(DEMAKMFEPDE, JLDANEKNAAH: false);
					HNPDKPBBNJF.EJIOKCJNFOL(POHDAALIPAI, JLDANEKNAAH: true);
				}
				if (NCLIFGJMABN.HMPIAHGAOHN())
				{
					HNPDKPBBNJF.EJIOKCJNFOL(BJDPBHMGDGL, FKBKMEFPPLH.MBGAGEAOCBB != MessageBox.MNHIMMPCGOE.eMidBtn && FKBKMEFPPLH.ONFDAMPJGNA);
					bool flag2 = FKBKMEFPPLH.MBGAGEAOCBB != MessageBox.MNHIMMPCGOE.eMidBtn && FKBKMEFPPLH.ONFDAMPJGNA;
					if (flag)
					{
						if (flag2)
						{
							HNPDKPBBNJF.EJIOKCJNFOL(LNIACOPJJLJ, JLDANEKNAAH: true);
							HNPDKPBBNJF.EJIOKCJNFOL(JLCCLAPFBKM, JLDANEKNAAH: false);
						}
						else
						{
							HNPDKPBBNJF.EJIOKCJNFOL(LNIACOPJJLJ, JLDANEKNAAH: false);
							HNPDKPBBNJF.EJIOKCJNFOL(JLCCLAPFBKM, JLDANEKNAAH: true);
						}
					}
					else if (flag2)
					{
						HNPDKPBBNJF.EJIOKCJNFOL(LNIACOPJJLJ, JLDANEKNAAH: true);
						HNPDKPBBNJF.EJIOKCJNFOL(JLCCLAPFBKM, JLDANEKNAAH: false);
					}
					else
					{
						HNPDKPBBNJF.EJIOKCJNFOL(LNIACOPJJLJ, JLDANEKNAAH: false);
						HNPDKPBBNJF.EJIOKCJNFOL(JLCCLAPFBKM, JLDANEKNAAH: false);
					}
				}
				else
				{
					HNPDKPBBNJF.EJIOKCJNFOL(LNIACOPJJLJ, JLDANEKNAAH: false);
					HNPDKPBBNJF.EJIOKCJNFOL(JLCCLAPFBKM, JLDANEKNAAH: false);
					HNPDKPBBNJF.EJIOKCJNFOL(BJDPBHMGDGL, FKBKMEFPPLH.MBGAGEAOCBB != MessageBox.MNHIMMPCGOE.eMidBtn);
				}
				JHMFOGPNHGI.interactable = FKBKMEFPPLH.MBGAGEAOCBB != MessageBox.MNHIMMPCGOE.eMidBtn;
				if ((bool)FKBKMEFPPLH.EPBLIDJLAGC && (bool)HJNDKHKDJJJ)
				{
					PGNEFOKMHGI = HJNDKHKDJJJ.sprite;
					HJNDKHKDJJJ.sprite = FKBKMEFPPLH.EPBLIDJLAGC;
				}
				if ((bool)FKBKMEFPPLH.INGEFGIHGLD && (bool)PJEKLOMKNLK)
				{
					GGOINEACBIC = PJEKLOMKNLK.sprite;
					PJEKLOMKNLK.sprite = FKBKMEFPPLH.INGEFGIHGLD;
				}
				if (FKBKMEFPPLH.OHHNONBGEAD)
				{
					DEMAKMFEPDE.gameObject.SetActive(value: false);
					POHDAALIPAI.gameObject.SetActive(value: false);
					KNFFJDIGHPM.gameObject.SetActive(value: false);
				}
			}

			private void CCBKNLOIBKB()
			{
				if (!string.IsNullOrEmpty(HKPAOFLPNDA))
				{
					FABBDANKDNG.text = HKPAOFLPNDA;
					HKPAOFLPNDA = null;
				}
				if (!string.IsNullOrEmpty(LPGFOHMPLNN))
				{
					CFAPJIEOAIL.text = LPGFOHMPLNN;
					LPGFOHMPLNN = null;
				}
				if (PGNEFOKMHGI != null)
				{
					HJNDKHKDJJJ.sprite = PGNEFOKMHGI;
					PGNEFOKMHGI = null;
				}
				if (GGOINEACBIC != null)
				{
					PJEKLOMKNLK.sprite = GGOINEACBIC;
					GGOINEACBIC = null;
				}
				FKBKMEFPPLH = default;
				JHMFOGPNHGI.onClick.RemoveListener(PMFPKGHKKNI);
				BJDPBHMGDGL.onClick.RemoveListener(PMFPKGHKKNI);
				BOCMNINGBAF.onClick.RemoveListener(HOLNGGADBOO);
				LAFKKELAGDP.onClick.RemoveListener(HOLNGGADBOO);
				NFMCFCNNHEJ.onClick.RemoveListener(JOLABLNNLPK);
			}

			protected override void FAGHHFMMNLH()
			{
				base.FAGHHFMMNLH();
				IPNFKGMIGKJ(MLLNNPOCEDM.transform);
				KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, BJDPBHMGDGL);
			}

			protected override void FALCDMCOLAO()
			{
				base.FALCDMCOLAO();
				CCBKNLOIBKB();
			}

			private void JOLABLNNLPK()
			{
				if (FKBKMEFPPLH.OHHNONBGEAD)
				{
					return;
				}
				if (!FKBKMEFPPLH.ONFDAMPJGNA)
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
				}
				try
				{
					FKBKMEFPPLH.FLKHFKCODLD?.Invoke(FKBKMEFPPLH.CEGOMBCLFEM);
				}
				catch (Exception ex)
				{
					LoggerHelper.Error(ex.ToString());
				}
			}

			private void PMFPKGHKKNI()
			{
				if (FKBKMEFPPLH.OHHNONBGEAD)
				{
					return;
				}
				if (FKBKMEFPPLH.APOCDIBOIOH != null)
				{
					if (!FKBKMEFPPLH.ONFDAMPJGNA)
					{
						Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
					}
					try
					{
						FKBKMEFPPLH.APOCDIBOIOH?.Invoke(FKBKMEFPPLH.CEGOMBCLFEM);
						return;
					}
					catch (Exception ex)
					{
						LoggerHelper.Error(ex.ToString());
						return;
					}
				}
				JOLABLNNLPK();
			}
		}

		public class AMMMICDLGBJ : MCCHHLJGDBF
		{
			protected Transform KMJIHGABOMM
			{
				get
				{
					if (!(MLLNNPOCEDM != null))
					{
						return null;
					}
					return MLLNNPOCEDM.transform;
				}
			}

			protected GameObject EMFFPAFKCJI => MLLNNPOCEDM;

			protected object MDOEPDEILIN => MMCIMBBDCPD.CEGOMBCLFEM;

			protected virtual void LKOLLIOIEBI(float PHLIBECGKMO)
			{
			}

			public AMMMICDLGBJ(CEPFGOGEGON NLNIODAMACF, GMLPMNKCHCO BCKBCLNABKG, BMHIBLOJGNF BLBAOLKJKLI)
			{
				//IL_0007: Invalid comparison between Unknown and F8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((double)/*Error near IL_0008: Stack underflow*/ == ((double[])/*Error near IL_0007: Stack underflow*/)[/*Error near IL_0004: ldloc 45 (out-of-bounds)*/])
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}

			protected override void LKOLLIOIEBI()
			{
				base.LKOLLIOIEBI();
				LKOLLIOIEBI(Time.deltaTime);
			}
		}

		public class EMKDEAHEJOG : ONAIKGLPCBM
		{
			[CompilerGenerated]
			private sealed class BGNNNDBGJLA
			{
				public EMKDEAHEJOG _003C_003E4__this;

				public bool cameraStart;

				public MCCHHLJGDBF topPanel;

				internal void JGMPEJDOFOO(JMONJFCHFJH t, object u)
				{
					_003C_003E4__this.NFCHDGKDMBK.EODPCNAKHKH.Remove(_003C_003E4__this.BPGGNHGBIBP.LLODOHKONNJ.NHKPCEKHMKG);
					_003C_003E4__this.BPGGNHGBIBP.DCKJFOOFMOF(t, u, _003C_003E4__this.BPGGNHGBIBP.NGHOELNANMG && !cameraStart);
					_003C_003E4__this.GKDLJJKFENB?.Invoke();
				}

				internal void BDDFJHFKJMK(JMONJFCHFJH t, object u)
				{
					topPanel.ALMBCFHECFE();
					t.HHJFKIFEALP();
				}

				public BGNNNDBGJLA()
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

				internal void JEMMEKOODKF(JMONJFCHFJH task, object o)
				{
					_003C_003E4__this.OAMAANHCCLD?.Invoke();
				}

				internal void BJAGJNBICEP(JMONJFCHFJH t, object u)
				{
					topPanel.BNMIMODLHDJ(t, u, !cameraStart && _003C_003E4__this.BPGGNHGBIBP.NGHOELNANMG);
				}

				internal void HGGJGMNEPBC(JMONJFCHFJH t, object o)
				{
					_003C_003E4__this.BPGGNHGBIBP.JOPPADKJNAB(t, o);
					_003C_003E4__this.BPGGNHGBIBP.LPGHBBNLIFA(t, o);
				}

				internal void BIPBGPECBEL(JMONJFCHFJH t, object u)
				{
					_003C_003E4__this.NFCHDGKDMBK.EODPCNAKHKH.Remove(_003C_003E4__this.BPGGNHGBIBP.LLODOHKONNJ.NHKPCEKHMKG);
					_003C_003E4__this.BPGGNHGBIBP.KOEBHNEGABE(t, u, _003C_003E4__this.NNMBCCCAEFG, _003C_003E4__this.CAIBNCPBKJM);
				}
			}

			[CompilerGenerated]
			private sealed class APLLKGNCICL
			{
				public MCCHHLJGDBF ui;

				public BGNNNDBGJLA CS_0024_003C_003E8__locals1;

				public APLLKGNCICL()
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

				internal void JIOHABOHHHH(JMONJFCHFJH t, object d)
				{
					CS_0024_003C_003E8__locals1._003C_003E4__this.NFCHDGKDMBK.PHPCHPBJCNF.BPHECINOEEH(ui);
					ui.ENGADFKMDHK(null, null);
					t.HHJFKIFEALP();
				}
			}

			[CompilerGenerated]
			private sealed class BLIFNNDOHKD
			{
				public MCCHHLJGDBF ui;

				public BLIFNNDOHKD()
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

				internal void LLGPABCEACO(JMONJFCHFJH t, object u)
				{
					ui.ENGADFKMDHK(t, u);
				}
			}

			protected bool LNELKBFKODL;

			protected bool NNMBCCCAEFG;

			protected Action OAMAANHCCLD;

			protected Action GKDLJJKFENB;

			protected bool CAIBNCPBKJM;

			private static readonly global::CBJBMMNFNCJ<EMKDEAHEJOG> GCFFGJGKJLP = new global::CBJBMMNFNCJ<EMKDEAHEJOG>(4);

			public MCCHHLJGDBF GDFBCGBFABO => BPGGNHGBIBP;

			public static EMKDEAHEJOG IKMNEAFHKNE(KOOODOBOGBA HDDMNHHEMBO, CEPFGOGEGON BLFBLAOBDHC, MCCHHLJGDBF CHKIGDCEAAL, bool FFLOBPPFHPI = false, bool CEHPAIFMFEJ = false, Action LBMGENDDBAI = null, bool HFLPFONPDAJ = true, Action MLKMDFKFHGE = null)
			{
				EMKDEAHEJOG eMKDEAHEJOG = GCFFGJGKJLP.KIOMHMGBHLJ();
				eMKDEAHEJOG.LPGHBBNLIFA(HDDMNHHEMBO, BLFBLAOBDHC, CHKIGDCEAAL, null, FFLOBPPFHPI, CEHPAIFMFEJ, LBMGENDDBAI, HFLPFONPDAJ, MLKMDFKFHGE);
				return eMKDEAHEJOG;
			}

			public override void Clear()
			{
				base.Clear();
			}

			protected override void OMLHKOMHNDO()
			{
				BGNNNDBGJLA CS_0024_003C_003E8__locals41 = new BGNNNDBGJLA();
				CS_0024_003C_003E8__locals41._003C_003E4__this = this;
				if (BPGGNHGBIBP.MMCIMBBDCPD.NKBDEGOMBHO)
				{
					using List<MCCHHLJGDBF>.Enumerator enumerator = NFCHDGKDMBK.PHPCHPBJCNF.LDJHLIEIMHJ().GetEnumerator();
					while (enumerator.MoveNext())
					{
						APLLKGNCICL CS_0024_003C_003E8__locals22 = new APLLKGNCICL();
						CS_0024_003C_003E8__locals22.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals41;
						CS_0024_003C_003E8__locals22.ui = enumerator.Current;
						if (CS_0024_003C_003E8__locals22.ui.LLODOHKONNJ.NHKPCEKHMKG == BPGGNHGBIBP.LLODOHKONNJ.NHKPCEKHMKG)
						{
							JMONJFCHFJH cALAGKJPPDG = NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(PCEGKJEEPBI, (JMONJFCHFJH t, object d) =>
							{
								CS_0024_003C_003E8__locals22.CS_0024_003C_003E8__locals1._003C_003E4__this.NFCHDGKDMBK.PHPCHPBJCNF.BPHECINOEEH(CS_0024_003C_003E8__locals22.ui);
								CS_0024_003C_003E8__locals22.ui.ENGADFKMDHK(null, null);
								t.HHJFKIFEALP();
							}, null, null, null);
							DIFAFJEADCB(cALAGKJPPDG);
							break;
						}
					}
				}
				CS_0024_003C_003E8__locals41.topPanel = NFCHDGKDMBK.PHPCHPBJCNF.KLPGCPKHNKC;
				ONAIKGLPCBM oNAIKGLPCBM = ONAIKGLPCBM.PKFEOKBFLCD(IJJEFFNFHFH);
				JMONJFCHFJH jMONJFCHFJH = NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(PCEGKJEEPBI, BPGGNHGBIBP.CBBBACEDFIK, null, (JMONJFCHFJH task, object o) =>
				{
					CS_0024_003C_003E8__locals41._003C_003E4__this.OAMAANHCCLD?.Invoke();
				}, null);
				if (BPGGNHGBIBP.NLCEOGLCJCH == MCCHHLJGDBF.DBINMACLOFB.Panel)
				{
					using List<MCCHHLJGDBF>.Enumerator enumerator = NFCHDGKDMBK.PHPCHPBJCNF.LDJHLIEIMHJ().GetEnumerator();
					while (enumerator.MoveNext())
					{
						BLIFNNDOHKD CS_0024_003C_003E8__locals24 = new BLIFNNDOHKD();
						CS_0024_003C_003E8__locals24.ui = enumerator.Current;
						if (CS_0024_003C_003E8__locals24.ui.NLCEOGLCJCH == MCCHHLJGDBF.DBINMACLOFB.Dialog)
						{
							NFCHDGKDMBK.PHPCHPBJCNF.OEAKDHDOBMI(CS_0024_003C_003E8__locals24.ui);
							JMONJFCHFJH cALAGKJPPDG2 = NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(PCEGKJEEPBI, CS_0024_003C_003E8__locals24.ui.BNMIMODLHDJ, CS_0024_003C_003E8__locals24.ui.IPGNPJKPMJE, (JMONJFCHFJH t, object u) =>
							{
								CS_0024_003C_003E8__locals24.ui.ENGADFKMDHK(t, u);
							}, null);
							oNAIKGLPCBM.PJAPHGONDLO(cALAGKJPPDG2);
						}
						if (CS_0024_003C_003E8__locals41.topPanel == CS_0024_003C_003E8__locals24.ui)
						{
							break;
						}
					}
				}
				oNAIKGLPCBM.PJAPHGONDLO(jMONJFCHFJH);
				JMONJFCHFJH jMONJFCHFJH2 = NJAHFIIIBEB.JMNJKCMBFGC.GEPGPCLFDMP(PCEGKJEEPBI, DLFDFLKLCJD, (JMONJFCHFJH t, object o) =>
				{
					CS_0024_003C_003E8__locals41._003C_003E4__this.BPGGNHGBIBP.JOPPADKJNAB(t, o);
					CS_0024_003C_003E8__locals41._003C_003E4__this.BPGGNHGBIBP.LPGHBBNLIFA(t, o);
				}, null);
				jMONJFCHFJH2.CNBIGEOONOG(jMONJFCHFJH);
				oNAIKGLPCBM.PJAPHGONDLO(jMONJFCHFJH2);
				DIFAFJEADCB(oNAIKGLPCBM);
				ONAIKGLPCBM oNAIKGLPCBM2 = ONAIKGLPCBM.PKFEOKBFLCD(IJJEFFNFHFH);
				JMONJFCHFJH jMONJFCHFJH3 = null;
				JMONJFCHFJH cALAGKJPPDG3 = null;
				CS_0024_003C_003E8__locals41.cameraStart = BPGGNHGBIBP.GJJNCJAEFFI();
				JMONJFCHFJH cALAGKJPPDG4 = ((!LNELKBFKODL) ? NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(PCEGKJEEPBI, (JMONJFCHFJH t, object u) =>
				{
					CS_0024_003C_003E8__locals41._003C_003E4__this.NFCHDGKDMBK.EODPCNAKHKH.Remove(CS_0024_003C_003E8__locals41._003C_003E4__this.BPGGNHGBIBP.LLODOHKONNJ.NHKPCEKHMKG);
					CS_0024_003C_003E8__locals41._003C_003E4__this.BPGGNHGBIBP.DCKJFOOFMOF(t, u, CS_0024_003C_003E8__locals41._003C_003E4__this.BPGGNHGBIBP.NGHOELNANMG && !CS_0024_003C_003E8__locals41.cameraStart);
					CS_0024_003C_003E8__locals41._003C_003E4__this.GKDLJJKFENB?.Invoke();
				}, BPGGNHGBIBP.JDODBAOFDOD, null, null) : NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(PCEGKJEEPBI, (JMONJFCHFJH t, object u) =>
				{
					CS_0024_003C_003E8__locals41._003C_003E4__this.NFCHDGKDMBK.EODPCNAKHKH.Remove(CS_0024_003C_003E8__locals41._003C_003E4__this.BPGGNHGBIBP.LLODOHKONNJ.NHKPCEKHMKG);
					CS_0024_003C_003E8__locals41._003C_003E4__this.BPGGNHGBIBP.KOEBHNEGABE(t, u, CS_0024_003C_003E8__locals41._003C_003E4__this.NNMBCCCAEFG, CS_0024_003C_003E8__locals41._003C_003E4__this.CAIBNCPBKJM);
				}, BPGGNHGBIBP.JDODBAOFDOD, null, null));
				if (CS_0024_003C_003E8__locals41.topPanel != null)
				{
					if (BPGGNHGBIBP.NLCEOGLCJCH == MCCHHLJGDBF.DBINMACLOFB.Panel)
					{
						jMONJFCHFJH3 = NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(PCEGKJEEPBI, (JMONJFCHFJH t, object u) =>
						{
							CS_0024_003C_003E8__locals41.topPanel.BNMIMODLHDJ(t, u, !CS_0024_003C_003E8__locals41.cameraStart && CS_0024_003C_003E8__locals41._003C_003E4__this.BPGGNHGBIBP.NGHOELNANMG);
						}, CS_0024_003C_003E8__locals41.topPanel.IPGNPJKPMJE, null, null);
					}
					cALAGKJPPDG3 = NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(PCEGKJEEPBI, (JMONJFCHFJH t, object u) =>
					{
						CS_0024_003C_003E8__locals41.topPanel.ALMBCFHECFE();
						t.HHJFKIFEALP();
					}, null, null, null);
				}
				if (CS_0024_003C_003E8__locals41.cameraStart || BPGGNHGBIBP.NGHOELNANMG)
				{
					NJAHFIIIBEB.BFPBGKGEHGH bFPBGKGEHGH = NJAHFIIIBEB.BFPBGKGEHGH.NHCPLHNBHBC(PCEGKJEEPBI, null, null);
					JMONJFCHFJH cALAGKJPPDG5 = NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(PCEGKJEEPBI, (JMONJFCHFJH t, object u) =>
					{
					}, BPGGNHGBIBP.GLLEICKCLEP, null, null);
					if (jMONJFCHFJH3 != null && !BPGGNHGBIBP.GEDJJPDIMKK)
					{
						bFPBGKGEHGH.PJAPHGONDLO(jMONJFCHFJH3);
					}
					bFPBGKGEHGH.PJAPHGONDLO(cALAGKJPPDG5);
					DIFAFJEADCB(bFPBGKGEHGH);
				}
				else if (jMONJFCHFJH3 != null && !BPGGNHGBIBP.GEDJJPDIMKK)
				{
					oNAIKGLPCBM2.PJAPHGONDLO(jMONJFCHFJH3);
				}
				NJDNDLKFDKP cALAGKJPPDG6 = NJDNDLKFDKP.AKDMMADAGGP(PCEGKJEEPBI, BPGGNHGBIBP, LNNJAJPDCIK: true);
				DIFAFJEADCB(cALAGKJPPDG6);
				oNAIKGLPCBM2.PJAPHGONDLO(cALAGKJPPDG3);
				oNAIKGLPCBM2.PJAPHGONDLO(cALAGKJPPDG4);
				DIFAFJEADCB(oNAIKGLPCBM2);
				if (BPGGNHGBIBP.GEDJJPDIMKK && jMONJFCHFJH3 != null)
				{
					PJAPHGONDLO(jMONJFCHFJH3);
				}
			}

			public override void IGLHALBFJMC()
			{
				GCFFGJGKJLP.GCOIBHGFMOC(this);
			}

			public EMKDEAHEJOG()
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ < (int)checked((sbyte)/*Error near IL_0002: ldarg 3 (out-of-bounds)*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}

			protected void LPGHBBNLIFA(KOOODOBOGBA HDDMNHHEMBO, CEPFGOGEGON BLFBLAOBDHC, MCCHHLJGDBF CHKIGDCEAAL, object LCHDHKPOFMB, bool FFLOBPPFHPI = false, bool CEHPAIFMFEJ = false, Action LBMGENDDBAI = null, bool HFLPFONPDAJ = true, Action MLKMDFKFHGE = null)
			{
				LPGHBBNLIFA(HDDMNHHEMBO.PCEGKJEEPBI, null, LCHDHKPOFMB);
				IJJEFFNFHFH = HDDMNHHEMBO;
				BPGGNHGBIBP = CHKIGDCEAAL;
				NFCHDGKDMBK = BLFBLAOBDHC;
				LNELKBFKODL = FFLOBPPFHPI;
				NNMBCCCAEFG = CEHPAIFMFEJ;
				OAMAANHCCLD = LBMGENDDBAI;
				GKDLJJKFENB = MLKMDFKFHGE;
				CAIBNCPBKJM = HFLPFONPDAJ;
			}

			private void DLFDFLKLCJD(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB)
			{
				NFCHDGKDMBK.PHPCHPBJCNF.DKFGGMGIDHM(BPGGNHGBIBP);
			}
		}

		public class FBMPDBBFMNK : FBONFBFHKLO
		{
			private GameObject AAFLPOEJELP;

			private const string IBPBCEGOCMO = "UICommonFramework/TopResourceBarRoot.prefab";

			private MCCHHLJGDBF JMCIPLKBBGP;

			private float DJMJOOALIHE;

			private const float JHJCIMADBKA = 30f;

			private LNAPIEODEEL IKLHEGCDPGB;

			private Transform EANLGNOHIBE;

			private JPCFHINBFMJ CPEBBACEICA;

			[CompilerGenerated]
			private MCCHHLJGDBF.APPKLJPNHMB FFOFOBKPMKD__BackingField;

			public MCCHHLJGDBF.APPKLJPNHMB BFNMHCFDELN
			{
				[CompilerGenerated]
				get
				{
					return FFOFOBKPMKD__BackingField;
				}
				[CompilerGenerated]
				protected set
				{
					FFOFOBKPMKD__BackingField = value;
				}
			}

			public JPCFHINBFMJ JPCFHINBFMJ => CPEBBACEICA;

			private void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object LCHDHKPOFMB)
			{
				AAFLPOEJELP = (GameObject)PDPDNNHGBML;
				AAFLPOEJELP.transform.SetParent(EANLGNOHIBE, worldPositionStays: false);
				AAFLPOEJELP.SetActive(value: true);
				CPEBBACEICA.KAHBGNFFKAL(AAFLPOEJELP.transform);
				if (IKLHEGCDPGB == null || string.IsNullOrEmpty(IKLHEGCDPGB.KLPGHIAFNLC))
				{
					return;
				}
				CPEBBACEICA.LPGHBBNLIFA(IKLHEGCDPGB.DEMILDDLMBN == 1);
				if (IKLHEGCDPGB.BGJPLOADJFO == 0)
				{
					CPEBBACEICA.AEPHPDAIKNC(IKLHEGCDPGB.KLPGHIAFNLC);
					if (BFNMHCFDELN == MCCHHLJGDBF.APPKLJPNHMB.Show)
					{
						CPEBBACEICA.FJCKNDEFDKB();
					}
				}
			}

			public void ENGADFKMDHK()
			{
				BFNMHCFDELN = MCCHHLJGDBF.APPKLJPNHMB.Close;
				CPEBBACEICA.ENGADFKMDHK();
			}

			private void CBBBACEDFIK()
			{
				if (AAFLPOEJELP == null)
				{
					Singleton<KOOODOBOGBA>.Instance.OMMKMDKDOAH("UICommonFramework/TopResourceBarRoot.prefab", (string PDHMIFOADMN, UnityEngine.Object ACCGGGPIHAM, object KFGMKBJHBGB, bool PPOHPBNCOJC) =>
					{
						KHFKMDGIENM(PDHMIFOADMN, ACCGGGPIHAM, KFGMKBJHBGB);
					}, null, IEKENHGJGHD: true);
				}
				else
				{
					KHFKMDGIENM("", AAFLPOEJELP, null);
				}
			}

			private FBMPDBBFMNK(MCCHHLJGDBF CHKIGDCEAAL, LNAPIEODEEL DMLAAAJAFLL)
			{
				if (!(CHKIGDCEAAL.JLEPJNOJLJG == null))
				{
					JMCIPLKBBGP = CHKIGDCEAAL;
					EANLGNOHIBE = JMCIPLKBBGP.JLEPJNOJLJG;
					IKLHEGCDPGB = DMLAAAJAFLL;
					CPEBBACEICA = new JPCFHINBFMJ();
					CPEBBACEICA.HKDDEMNHEKJ(JMCIPLKBBGP);
					CPEBBACEICA.POFLFHEPCIE(IKLHEGCDPGB);
					CBBBACEDFIK();
				}
			}

			public static FBMPDBBFMNK CJKIPEDAGOD(MCCHHLJGDBF CHKIGDCEAAL, LNAPIEODEEL DMLAAAJAFLL)
			{
				if (CHKIGDCEAAL == null || CHKIGDCEAAL.MLLNNPOCEDM == null)
				{
					return null;
				}
				Transform transform = MMJCJHGDHGJ.ELKJBCBJPNG(CHKIGDCEAAL.MLLNNPOCEDM.transform, "GrpCurrency");
				if (transform != null)
				{
					CHKIGDCEAAL.JLEPJNOJLJG = transform;
					return new FBMPDBBFMNK(CHKIGDCEAAL, DMLAAAJAFLL);
				}
				return null;
			}

			public void FJCKNDEFDKB()
			{
				if (IKLHEGCDPGB != null && IKLHEGCDPGB.BGJPLOADJFO != 0)
				{
					CPEBBACEICA.KGPFLKPKLDM(IKLHEGCDPGB.BGJPLOADJFO);
				}
				BFNMHCFDELN = MCCHHLJGDBF.APPKLJPNHMB.Show;
				CPEBBACEICA.FJCKNDEFDKB();
			}

			public void Update()
			{
				if (DJMJOOALIHE <= 0f)
				{
					CPEBBACEICA.LKOLLIOIEBI();
					DJMJOOALIHE = 30f;
				}
				else
				{
					DJMJOOALIHE -= Time.deltaTime;
				}
			}

			public void GCOIBHGFMOC()
			{
				CPEBBACEICA.GCOIBHGFMOC();
				if (null != AAFLPOEJELP)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(AAFLPOEJELP);
				}
				CPEBBACEICA = null;
			}

			[CompilerGenerated]
			private void EGDDODKDEMP(string PDHMIFOADMN, UnityEngine.Object ACCGGGPIHAM, object KFGMKBJHBGB, bool PPOHPBNCOJC)
			{
				KHFKMDGIENM(PDHMIFOADMN, ACCGGGPIHAM, KFGMKBJHBGB);
			}
		}

		public class EILIOENDOPB
		{
			public enum EKHEBFIGJJA
			{
				Top,
				Bottom
			}

			private LinkedList<MCCHHLJGDBF> HBLECPJJGKA = new LinkedList<MCCHHLJGDBF>();

			private List<MCCHHLJGDBF> KPPGNPILBIG = new List<MCCHHLJGDBF>();

			private Dictionary<MCCHHLJGDBF.DBINMACLOFB, Dictionary<EKHEBFIGJJA, MCCHHLJGDBF>> IEABOKKMMGC = new Dictionary<MCCHHLJGDBF.DBINMACLOFB, Dictionary<EKHEBFIGJJA, MCCHHLJGDBF>>();

			public MCCHHLJGDBF NPPIGHJMPDA => IEABOKKMMGC.get_Item(MCCHHLJGDBF.DBINMACLOFB.Dialog).get_Item(EKHEBFIGJJA.Top);

			public MCCHHLJGDBF KLPGCPKHNKC => IEABOKKMMGC.get_Item(MCCHHLJGDBF.DBINMACLOFB.Panel).get_Item(EKHEBFIGJJA.Top);

			public MCCHHLJGDBF LHMCPLJPOEG()
			{
				return HBLECPJJGKA.First?.Value;
			}

			public MCCHHLJGDBF ONBAKICHNFM(MCCHHLJGDBF.DBINMACLOFB NEJIDECLNML, EKHEBFIGJJA CPFHMCDGMEK)
			{
				if (IEABOKKMMGC.TryGetValue(NEJIDECLNML, out var value) && value.TryGetValue(CPFHMCDGMEK, out var value2))
				{
					return value2;
				}
				return null;
			}

			public MCCHHLJGDBF MDDEGNPFIDK(MCCHHLJGDBF BKMIBLCAJDA)
			{
				LinkedListNode<MCCHHLJGDBF> linkedListNode = HBLECPJJGKA.Last;
				MCCHHLJGDBF result = null;
				while (linkedListNode != null)
				{
					if (linkedListNode.Value.LLODOHKONNJ.NHKPCEKHMKG == BKMIBLCAJDA.LLODOHKONNJ.NHKPCEKHMKG)
					{
						result = linkedListNode.Previous?.Value;
						break;
					}
					linkedListNode = linkedListNode.Previous;
				}
				return result;
			}

			public MCCHHLJGDBF MGCENNJICGN()
			{
				LinkedListNode<MCCHHLJGDBF> linkedListNode = HBLECPJJGKA.Last;
				while (linkedListNode != null)
				{
					MCCHHLJGDBF value = linkedListNode.Value;
					if (value.BDMIKEEGEHP)
					{
						linkedListNode = linkedListNode.Previous;
						continue;
					}
					return value;
				}
				return null;
			}

			public MCCHHLJGDBF MCDHKDMGENO()
			{
				for (LinkedListNode<MCCHHLJGDBF> linkedListNode = HBLECPJJGKA.Last; linkedListNode != null; linkedListNode = linkedListNode.Previous)
				{
					if (linkedListNode.Value != null && linkedListNode.Value.MLLNNPOCEDM != null && linkedListNode.Value.MLLNNPOCEDM.activeSelf)
					{
						return linkedListNode.Value;
					}
				}
				return null;
			}

			public void DKFGGMGIDHM(MCCHHLJGDBF CHKIGDCEAAL)
			{
				MCCHHLJGDBF mCCHHLJGDBF = KLPGCPKHNKC;
				if (CHKIGDCEAAL.NLCEOGLCJCH == MCCHHLJGDBF.DBINMACLOFB.Panel && !(CHKIGDCEAAL is DBAKBFIAOEF) && (mCCHHLJGDBF is DBAKBFIAOEF || mCCHHLJGDBF is MCNJLOMGIPL) && CHKIGDCEAAL.LLODOHKONNJ.NHKPCEKHMKG != mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG)
				{
					JPNOPJHMLHB.NIGDOHHFOJD();
				}
				HBLECPJJGKA.AddLast(CHKIGDCEAAL);
				IEABOKKMMGC.get_Item(CHKIGDCEAAL.NLCEOGLCJCH).set_Item(EKHEBFIGJJA.Top, CHKIGDCEAAL);
			}

			public List<MCCHHLJGDBF> DBALCHDINCE()
			{
				LinkedListNode<MCCHHLJGDBF> linkedListNode = HBLECPJJGKA.First;
				KPPGNPILBIG.Clear();
				while (linkedListNode != null)
				{
					KPPGNPILBIG.Add(linkedListNode.Value);
					linkedListNode = linkedListNode.Next;
				}
				return KPPGNPILBIG;
			}

			public LinkedList<MCCHHLJGDBF> NBHMNMMBONM()
			{
				return HBLECPJJGKA;
			}

			public List<MCCHHLJGDBF> LDJHLIEIMHJ()
			{
				LinkedListNode<MCCHHLJGDBF> linkedListNode = HBLECPJJGKA.Last;
				KPPGNPILBIG.Clear();
				while (linkedListNode != null)
				{
					KPPGNPILBIG.Add(linkedListNode.Value);
					linkedListNode = linkedListNode.Previous;
				}
				return KPPGNPILBIG;
			}

			public void BPHECINOEEH(MCCHHLJGDBF CHKIGDCEAAL)
			{
				HBLECPJJGKA.Remove(CHKIGDCEAAL);
				FMELPEBHGPM();
			}

			private void FMELPEBHGPM()
			{
				foreach (KeyValuePair<MCCHHLJGDBF.DBINMACLOFB, Dictionary<EKHEBFIGJJA, MCCHHLJGDBF>> item in IEABOKKMMGC)
				{
					item.Value.Clear();
					item.Value.Add(EKHEBFIGJJA.Top, null);
					item.Value.Add(EKHEBFIGJJA.Bottom, null);
				}
				LinkedListNode<MCCHHLJGDBF> linkedListNode = HBLECPJJGKA.Last;
				while (linkedListNode != null && (IEABOKKMMGC.get_Item(MCCHHLJGDBF.DBINMACLOFB.Panel).get_Item(EKHEBFIGJJA.Top) == null || IEABOKKMMGC.get_Item(MCCHHLJGDBF.DBINMACLOFB.Dialog).get_Item(EKHEBFIGJJA.Top) == null))
				{
					if (IEABOKKMMGC.get_Item(linkedListNode.Value.NLCEOGLCJCH).get_Item(EKHEBFIGJJA.Top) == null)
					{
						IEABOKKMMGC.get_Item(linkedListNode.Value.NLCEOGLCJCH).set_Item(EKHEBFIGJJA.Top, linkedListNode.Value);
					}
					linkedListNode = linkedListNode.Previous;
				}
			}

			public MCCHHLJGDBF DKCPHICJHPE()
			{
				LinkedListNode<MCCHHLJGDBF> linkedListNode = HBLECPJJGKA.Last;
				while (linkedListNode != null)
				{
					MCCHHLJGDBF value = linkedListNode.Value;
					if (value.BDMIKEEGEHP || value.AMJABJPOCMD)
					{
						linkedListNode = linkedListNode.Previous;
						continue;
					}
					return value;
				}
				return null;
			}

			public void FKLEABOKHPJ(MCCHHLJGDBF CHKIGDCEAAL)
			{
				HBLECPJJGKA.Remove(CHKIGDCEAAL);
				DKFGGMGIDHM(CHKIGDCEAAL);
			}

			public EILIOENDOPB()
			{
				Dictionary<EKHEBFIGJJA, MCCHHLJGDBF> dictionary = new Dictionary<EKHEBFIGJJA, MCCHHLJGDBF>
				{
					{
						EKHEBFIGJJA.Top,
						null
					},
					{
						EKHEBFIGJJA.Bottom,
						null
					}
				};
				IEABOKKMMGC.Add(MCCHHLJGDBF.DBINMACLOFB.Panel, dictionary);
				IEABOKKMMGC.Add(MCCHHLJGDBF.DBINMACLOFB.Dialog, new Dictionary<EKHEBFIGJJA, MCCHHLJGDBF>(dictionary));
			}

			public void OEAKDHDOBMI(MCCHHLJGDBF CHKIGDCEAAL = null)
			{
				if (CHKIGDCEAAL == null)
				{
					CHKIGDCEAAL = HBLECPJJGKA.Last?.Value;
				}
				while (HBLECPJJGKA.Count != 0 && HBLECPJJGKA.Last?.Value != CHKIGDCEAAL)
				{
					HBLECPJJGKA.RemoveLast();
				}
				if (HBLECPJJGKA.Last?.Value == CHKIGDCEAAL)
				{
					HBLECPJJGKA.RemoveLast();
				}
				FMELPEBHGPM();
			}

			public MCCHHLJGDBF LLBFHOCCPKL()
			{
				return HBLECPJJGKA.Last?.Value;
			}
		}

		public class ONAIKGLPCBM : NJAHFIIIBEB.BFPBGKGEHGH
		{
			private static global::CBJBMMNFNCJ<ONAIKGLPCBM> GCFFGJGKJLP = new global::CBJBMMNFNCJ<ONAIKGLPCBM>(16);

			protected KOOODOBOGBA IJJEFFNFHFH;

			protected MCCHHLJGDBF BPGGNHGBIBP;

			protected CEPFGOGEGON NFCHDGKDMBK;

			public override void IGLHALBFJMC()
			{
				GCFFGJGKJLP.GCOIBHGFMOC(this);
			}

			public override void Clear()
			{
				base.Clear();
				BPGGNHGBIBP = null;
				IJJEFFNFHFH = null;
				NFCHDGKDMBK = null;
			}

			protected override void FNJIJOGODDE()
			{
				foreach (long item in KHAPPDADDPB)
				{
					PCEGKJEEPBI.POHGBLCGMIH(item);
				}
				KBCKCEDELLF = KHAPPDADDPB.Count;
			}

			public sealed override void DGFCIHCNDKP()
			{
				base.DGFCIHCNDKP();
			}

			public static ONAIKGLPCBM PKFEOKBFLCD(KOOODOBOGBA HDDMNHHEMBO)
			{
				ONAIKGLPCBM oNAIKGLPCBM = GCFFGJGKJLP.KIOMHMGBHLJ();
				oNAIKGLPCBM.LPGHBBNLIFA(HDDMNHHEMBO, null, null, null);
				return oNAIKGLPCBM;
			}

			protected virtual void LPGHBBNLIFA(KOOODOBOGBA HDDMNHHEMBO, CEPFGOGEGON BLFBLAOBDHC, MCCHHLJGDBF CHKIGDCEAAL, object LCHDHKPOFMB)
			{
				LPGHBBNLIFA(HDDMNHHEMBO.PCEGKJEEPBI, null, LCHDHKPOFMB);
				IJJEFFNFHFH = HDDMNHHEMBO;
				BPGGNHGBIBP = CHKIGDCEAAL;
				NFCHDGKDMBK = BLFBLAOBDHC;
			}
		}

		public enum EGAFBFHOHLJ
		{
			Hide,
			Show
		}

		public struct BMHIBLOJGNF
		{
			public uint NOLAIMNLFKF;

			public object CEGOMBCLFEM;

			public bool CCCEDIBMMAM;

			public bool NKBDEGOMBHO;

			public bool GEDJJPDIMKK;

			public BMHIBLOJGNF(uint LLJIFEFPMKN, object LCHDHKPOFMB)
			{
				NOLAIMNLFKF = LLJIFEFPMKN;
				CEGOMBCLFEM = LCHDHKPOFMB;
				CCCEDIBMMAM = true;
				NKBDEGOMBHO = false;
				GEDJJPDIMKK = false;
			}

			public BMHIBLOJGNF(uint LLJIFEFPMKN, object LCHDHKPOFMB, bool DJENJBHGKFH)
			{
				NOLAIMNLFKF = LLJIFEFPMKN;
				CEGOMBCLFEM = LCHDHKPOFMB;
				CCCEDIBMMAM = DJENJBHGKFH;
				NKBDEGOMBHO = false;
				GEDJJPDIMKK = false;
			}
		}

		public interface NBKGMEDHOHH
		{
		}

		[CompilerGenerated]
		private sealed class IIMGECNKECC
		{
			public GMLPMNKCHCO define;

			internal bool IEBHNDKBGIH(MCCHHLJGDBF p)
			{
				return p.LLODOHKONNJ.NHKPCEKHMKG == define.NHKPCEKHMKG;
			}

			public IIMGECNKECC()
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

		protected EILIOENDOPB PHPCHPBJCNF = new EILIOENDOPB();

		protected KOOODOBOGBA IJJEFFNFHFH;

		[CompilerGenerated]
		private readonly OFPKOLFGBEM LEBCIELEEKI__BackingField;

		private Transform OHFCAEPNGJN;

		[CompilerGenerated]
		private EGAFBFHOHLJ FFOFOBKPMKD__BackingField;

		protected bool GPFPNMEGCJK = true;

		private GraphicRaycaster CCINCHGPNBO;

		private Canvas KDBDKIHJJMK;

		private int JGGEPIPKGEG;

		private HashSet<int> EODPCNAKHKH = new HashSet<int>();

		public MCCHHLJGDBF APHEAMNKNCL;

		private int NIPGHCAPIFB;

		public string MOLMKCBPIAH;

		private OFPKOLFGBEM GKKGIDAEMFK
		{
			[CompilerGenerated]
			get
			{
				return LEBCIELEEKI__BackingField;
			}
		}

		public EILIOENDOPB FAOKMNEEOFH => PHPCHPBJCNF;

		public EGAFBFHOHLJ BFNMHCFDELN
		{
			[CompilerGenerated]
			get
			{
				return FFOFOBKPMKD__BackingField;
			}
			[CompilerGenerated]
			set
			{
				FFOFOBKPMKD__BackingField = value;
			}
		}

		public Canvas FCAFBHNFJAB => KDBDKIHJJMK;

		public bool IDLOKGAFPPL => EODPCNAKHKH.Count > 0;

		private static GameObject ELNGEMFOCNE(Transform IIHMKDNGOAA, OFPKOLFGBEM EPCAPMFKLCA, out Canvas JAOOCHFJHGJ, out GraphicRaycaster INBGOLOJEBC)
		{
			GameObject gameObject = new GameObject(EPCAPMFKLCA.ToString(), typeof(Canvas), typeof(GraphicRaycaster));
			JAOOCHFJHGJ = gameObject.GetComponent<Canvas>();
			INBGOLOJEBC = gameObject.GetComponent<GraphicRaycaster>();
			gameObject.transform.SetParent(IIHMKDNGOAA, worldPositionStays: false);
			gameObject.layer = IIHMKDNGOAA.gameObject.layer;
			JAOOCHFJHGJ.overrideSorting = true;
			JAOOCHFJHGJ.sortingOrder = 1;
			RectTransform component = gameObject.transform.GetComponent<RectTransform>();
			component.anchoredPosition = Vector2.zero;
			component.anchorMax = Vector2.one;
			component.anchorMin = Vector2.zero;
			component.sizeDelta = Vector2.zero;
			return gameObject;
		}

		public MCCHHLJGDBF LHMCPLJPOEG()
		{
			return PHPCHPBJCNF.LHMCPLJPOEG();
		}

		public JMONJFCHFJH NLDOADIGHNG(int NEJIDECLNML, bool KOIOGLNOFPH)
		{
			MCCHHLJGDBF mCCHHLJGDBF = null;
			foreach (MCCHHLJGDBF item in PHPCHPBJCNF.LDJHLIEIMHJ())
			{
				if (item.LLODOHKONNJ.NHKPCEKHMKG == NEJIDECLNML)
				{
					mCCHHLJGDBF = item;
					break;
				}
			}
			if (mCCHHLJGDBF == null)
			{
				return null;
			}
			return NLDOADIGHNG(mCCHHLJGDBF, KOIOGLNOFPH);
		}

		public void HGLFFFAPHJJ()
		{
			foreach (MCCHHLJGDBF item in Singleton<KOOODOBOGBA>.Instance.MBPEOKAABPB.Where((MCCHHLJGDBF ILNNHDBMNMF) => Singleton<KOOODOBOGBA>.Instance.MIEHFOGGFJC.Values.Contains(ILNNHDBMNMF.MLLNNPOCEDM) && ILNNHDBMNMF.LIAFHLEDHLB == this).ToList())
			{
				item.GCOIBHGFMOC();
			}
		}

		private void BEFLFFJGOFD(MCCHHLJGDBF CHKIGDCEAAL)
		{
			if (GKKGIDAEMFK != OFPKOLFGBEM.Tutorial)
			{
				if (CHKIGDCEAAL == null)
				{
					APHEAMNKNCL = null;
				}
				else if (CHKIGDCEAAL == APHEAMNKNCL)
				{
					APHEAMNKNCL = null;
				}
			}
		}

		private void BACGNJEFFDB(string IPHKEPIABKB, GameObject JOKHGFMKLHL, bool PAKBKIHMBND)
		{
			if ((GPFPNMEGCJK & PAKBKIHMBND) && !HNPDKPBBNJF.HKAJBNMPFNJ(IJJEFFNFHFH.PKOABFKOMGC))
			{
				IJJEFFNFHFH.BACGNJEFFDB(IPHKEPIABKB, JOKHGFMKLHL);
			}
			else if (!(JOKHGFMKLHL == null))
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(JOKHGFMKLHL);
			}
		}

		protected virtual void BNMIMODLHDJ()
		{
			BFNMHCFDELN = EGAFBFHOHLJ.Hide;
			if (OHFCAEPNGJN != null)
			{
				OHFCAEPNGJN.gameObject.SetActive(value: false);
			}
			if (APHEAMNKNCL != null)
			{
				BEFLFFJGOFD(APHEAMNKNCL);
			}
		}

		public IEnumerable<MCCHHLJGDBF> DBALCHDINCE()
		{
			return PHPCHPBJCNF.DBALCHDINCE();
		}

		public virtual void Update()
		{
			if (BFNMHCFDELN != EGAFBFHOHLJ.Show)
			{
				return;
			}
			foreach (MCCHHLJGDBF item in PHPCHPBJCNF.LDJHLIEIMHJ())
			{
				item.Update();
				if (item.NLCEOGLCJCH == MCCHHLJGDBF.DBINMACLOFB.Panel)
				{
					break;
				}
			}
		}

		public int GNFDKJFLNKC(int OEPCFEOEDFL)
		{
			if (KDBDKIHJJMK == null)
			{
				return OEPCFEOEDFL;
			}
			if (OEPCFEOEDFL > NIPGHCAPIFB)
			{
				KDBDKIHJJMK.sortingOrder = OEPCFEOEDFL;
				NIPGHCAPIFB = OEPCFEOEDFL;
			}
			int num = NIPGHCAPIFB;
			if (BFNMHCFDELN == EGAFBFHOHLJ.Show)
			{
				foreach (MCCHHLJGDBF item in PHPCHPBJCNF.DBALCHDINCE())
				{
					if (item != null && item.BFNMHCFDELN == MCCHHLJGDBF.APPKLJPNHMB.Show)
					{
						num = Math.Max(num, item.GNFDKJFLNKC(num));
						num++;
					}
				}
			}
			return num;
		}

		protected internal virtual void FJCKNDEFDKB()
		{
			BFNMHCFDELN = EGAFBFHOHLJ.Show;
			if (OHFCAEPNGJN != null)
			{
				OHFCAEPNGJN.gameObject.SetActive(value: true);
			}
		}

		public T AHNACJKKOOC<T>(int NEJIDECLNML) where T : class
		{
			foreach (MCCHHLJGDBF item in PHPCHPBJCNF.LDJHLIEIMHJ())
			{
				if (item.LLODOHKONNJ.NHKPCEKHMKG == NEJIDECLNML)
				{
					return item as T;
				}
			}
			return null;
		}

		public MCCHHLJGDBF LLBFHOCCPKL()
		{
			return PHPCHPBJCNF.LLBFHOCCPKL();
		}

		public virtual JMONJFCHFJH MOEEIJKEIHH(GMLPMNKCHCO OHEOCFNELMO, BMHIBLOJGNF BLBAOLKJKLI, bool FFLOBPPFHPI = false, bool CEHPAIFMFEJ = false, bool KOIOGLNOFPH = false, Action LBMGENDDBAI = null, bool GDMPOHLKMKH = false, bool HFLPFONPDAJ = true, Action MLKMDFKFHGE = null)
		{
			IIMGECNKECC CS_0024_003C_003E8__locals8 = new IIMGECNKECC();
			CS_0024_003C_003E8__locals8.define = OHEOCFNELMO;
			if ((!KOIOGLNOFPH && EODPCNAKHKH.Contains(CS_0024_003C_003E8__locals8.define.NHKPCEKHMKG)) || (PHPCHPBJCNF.KLPGCPKHNKC != null && PHPCHPBJCNF.KLPGCPKHNKC.LLODOHKONNJ.NHKPCEKHMKG == CS_0024_003C_003E8__locals8.define.NHKPCEKHMKG))
			{
				return null;
			}
			MCCHHLJGDBF mCCHHLJGDBF = IJJEFFNFHFH.MBPEOKAABPB.FirstOrDefault((MCCHHLJGDBF p) => p.LLODOHKONNJ.NHKPCEKHMKG == CS_0024_003C_003E8__locals8.define.NHKPCEKHMKG);
			if (mCCHHLJGDBF != null)
			{
				IJJEFFNFHFH.MBPEOKAABPB.Remove(mCCHHLJGDBF);
			}
			if (!(Activator.CreateInstance(CS_0024_003C_003E8__locals8.define.CCPPPGHAEBJ, this, CS_0024_003C_003E8__locals8.define, BLBAOLKJKLI) is MCCHHLJGDBF cHKIGDCEAAL))
			{
				NKPCJIMOOLG.NHADPLDNKPF("UI 不存在");
				return null;
			}
			JMONJFCHFJH jMONJFCHFJH = EMKDEAHEJOG.IKMNEAFHKNE(IJJEFFNFHFH, this, cHKIGDCEAAL, FFLOBPPFHPI, CEHPAIFMFEJ, LBMGENDDBAI, HFLPFONPDAJ, MLKMDFKFHGE);
			EODPCNAKHKH.Add(CS_0024_003C_003E8__locals8.define.NHKPCEKHMKG);
			if (GDMPOHLKMKH)
			{
				IJJEFFNFHFH.MEKIAKGBEHF(jMONJFCHFJH);
			}
			else
			{
				IJJEFFNFHFH.OPCBIMHIANI(jMONJFCHFJH);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(301081u, CS_0024_003C_003E8__locals8.define, GKKGIDAEMFK);
			return jMONJFCHFJH;
		}

		public MCCHHLJGDBF DKCPHICJHPE()
		{
			return PHPCHPBJCNF.DKCPHICJHPE();
		}

		public virtual JMONJFCHFJH PALIDJMBLNP()
		{
			MINEPCDMNDB mINEPCDMNDB = MINEPCDMNDB.IKMNEAFHKNE(IJJEFFNFHFH, this);
			IJJEFFNFHFH.MEKIAKGBEHF(mINEPCDMNDB);
			return mINEPCDMNDB;
		}

		public bool IPKNLKNMNGD(int NEJIDECLNML)
		{
			if (BFNMHCFDELN != EGAFBFHOHLJ.Show)
			{
				return false;
			}
			foreach (MCCHHLJGDBF item in PHPCHPBJCNF.LDJHLIEIMHJ())
			{
				if (item.LLODOHKONNJ.NHKPCEKHMKG == NEJIDECLNML)
				{
					return true;
				}
			}
			return false;
		}

		public virtual JMONJFCHFJH JBDMIPAMLKH(GMLPMNKCHCO OHEOCFNELMO, BMHIBLOJGNF BLBAOLKJKLI)
		{
			JMONJFCHFJH jMONJFCHFJH = CHLELNEKKOI.IKMNEAFHKNE(IJJEFFNFHFH, this, OHEOCFNELMO, BLBAOLKJKLI);
			if (OHEOCFNELMO.NHKPCEKHMKG != 554)
			{
				KDLPEJGIOJG(OHEOCFNELMO.NHKPCEKHMKG);
			}
			IJJEFFNFHFH.MEKIAKGBEHF(jMONJFCHFJH);
			EODPCNAKHKH.Add(OHEOCFNELMO.NHKPCEKHMKG);
			return jMONJFCHFJH;
		}

		public Canvas NJGOAIEBIIC()
		{
			MDEPMEOHBIF();
			return KDBDKIHJJMK;
		}

		private void OMMKMDKDOAH(string LJOKKHADJFE, Action<string, UnityEngine.Object, object, bool> JJKNCOLEFOO, object LCHDHKPOFMB)
		{
			IJJEFFNFHFH.OMMKMDKDOAH(LJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
		}

		public MCCHHLJGDBF MGCENNJICGN()
		{
			return PHPCHPBJCNF.MGCENNJICGN();
		}

		public virtual JMONJFCHFJH NLDOADIGHNG(MCCHHLJGDBF IAFADOLKHFN, bool KOIOGLNOFPH = false)
		{
			if (IAFADOLKHFN == null || IAFADOLKHFN.BDMIKEEGEHP || (!KOIOGLNOFPH && EODPCNAKHKH.Count > 0))
			{
				return null;
			}
			bool flag = false;
			foreach (MCCHHLJGDBF item in PHPCHPBJCNF.LDJHLIEIMHJ())
			{
				if (item == IAFADOLKHFN)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				foreach (int item2 in EODPCNAKHKH)
				{
					if (IAFADOLKHFN.LLODOHKONNJ.NHKPCEKHMKG == item2)
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				return null;
			}
			JMONJFCHFJH jMONJFCHFJH = KKFOMIFLPPG.IKMNEAFHKNE(IJJEFFNFHFH, this, IAFADOLKHFN, KOIOGLNOFPH);
			IJJEFFNFHFH.MEKIAKGBEHF(jMONJFCHFJH);
			Singleton<KOOODOBOGBA>.Instance.MDKJBPPHMLM(jMONJFCHFJH, IAFADOLKHFN);
			return jMONJFCHFJH;
		}

		public void KDLPEJGIOJG(int NEJIDECLNML)
		{
			MCCHHLJGDBF mCCHHLJGDBF = AHNACJKKOOC<MCCHHLJGDBF>(NEJIDECLNML);
			if (mCCHHLJGDBF != null)
			{
				PHPCHPBJCNF.BPHECINOEEH(mCCHHLJGDBF);
				mCCHHLJGDBF.ENGADFKMDHK(null, null);
			}
		}

		protected Transform MDEPMEOHBIF()
		{
			if (OHFCAEPNGJN == null)
			{
				OHFCAEPNGJN = ELNGEMFOCNE(IJJEFFNFHFH.PKOABFKOMGC.transform, GKKGIDAEMFK, out KDBDKIHJJMK, out CCINCHGPNBO).transform;
				KDBDKIHJJMK.overrideSorting = true;
				NIPGHCAPIFB = HOLMGFLLHDP(GKKGIDAEMFK);
				KDBDKIHJJMK.sortingOrder = NIPGHCAPIFB;
			}
			return OHFCAEPNGJN;
		}

		public JMONJFCHFJH NLDOADIGHNG(int NEJIDECLNML, bool OJMOIPJBCCA, bool CIMKLHIOGBO)
		{
			MCCHHLJGDBF mCCHHLJGDBF = AHNACJKKOOC<MCCHHLJGDBF>(NEJIDECLNML);
			if (mCCHHLJGDBF == null)
			{
				return null;
			}
			mCCHHLJGDBF.JIMBEGHOAAG = OJMOIPJBCCA;
			mCCHHLJGDBF.KOGMNNPOCNG = CIMKLHIOGBO;
			return NLDOADIGHNG(mCCHHLJGDBF);
		}

		private int HOLMGFLLHDP(OFPKOLFGBEM EPCAPMFKLCA)
		{
			int num = 0;
			IEnumerator enumerator = Enum.GetValues(typeof(OFPKOLFGBEM)).GetEnumerator();
			try
			{
				while (enumerator.MoveNext() && (OFPKOLFGBEM)enumerator.Current != EPCAPMFKLCA)
				{
					num++;
				}
			}
			finally
			{
				IDisposable disposable = enumerator as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
			return 100 + 20 * num;
		}

		[CompilerGenerated]
		private bool AAJIFMJDNHC(MCCHHLJGDBF ILNNHDBMNMF)
		{
			if (Singleton<KOOODOBOGBA>.Instance.MIEHFOGGFJC.Values.Contains(ILNNHDBMNMF.MLLNNPOCEDM))
			{
				return ILNNHDBMNMF.LIAFHLEDHLB == this;
			}
			return false;
		}

		public CEPFGOGEGON(KOOODOBOGBA HDDMNHHEMBO, OFPKOLFGBEM EPCAPMFKLCA)
		{
			IJJEFFNFHFH = HDDMNHHEMBO;
			LEBCIELEEKI__BackingField = EPCAPMFKLCA;
			MOLMKCBPIAH = EPCAPMFKLCA.ToString();
			MDEPMEOHBIF().SetParent(IJJEFFNFHFH.PKOABFKOMGC.transform, worldPositionStays: false);
		}

		protected virtual void ENGADFKMDHK()
		{
		}

		public void FGIGFEIJEMG()
		{
			if (BFNMHCFDELN != EGAFBFHOHLJ.Show)
			{
				return;
			}
			foreach (MCCHHLJGDBF item in PHPCHPBJCNF.LDJHLIEIMHJ())
			{
				item.IEGDNDPFEPM();
			}
		}

		public JMONJFCHFJH OPHLBDJCJNL()
		{
			GHBKKBLJOGC gHBKKBLJOGC = GHBKKBLJOGC.IKMNEAFHKNE(IJJEFFNFHFH, this);
			IJJEFFNFHFH.MEKIAKGBEHF(gHBKKBLJOGC);
			return gHBKKBLJOGC;
		}

		public MCCHHLJGDBF MCDHKDMGENO()
		{
			return PHPCHPBJCNF.MCDHKDMGENO();
		}

		public MCCHHLJGDBF AHNACJKKOOC(int NEJIDECLNML)
		{
			foreach (MCCHHLJGDBF item in PHPCHPBJCNF.LDJHLIEIMHJ())
			{
				if (item.LLODOHKONNJ.NHKPCEKHMKG == NEJIDECLNML)
				{
					return item;
				}
			}
			return null;
		}

		public void PIFBLBIIPLC(int NEJIDECLNML)
		{
			MCCHHLJGDBF mCCHHLJGDBF = AHNACJKKOOC<MCCHHLJGDBF>(NEJIDECLNML);
			if (mCCHHLJGDBF == null)
			{
				LoggerHelper.Error($"[UI - CheckRemoveUI] UiType:{NEJIDECLNML} 当前没有开启，无需移除");
			}
			else
			{
				NLDOADIGHNG(mCCHHLJGDBF);
			}
		}

		public MCCHHLJGDBF ONBAKICHNFM(MCCHHLJGDBF.DBINMACLOFB NEJIDECLNML, EILIOENDOPB.EKHEBFIGJJA CPFHMCDGMEK)
		{
			return PHPCHPBJCNF.ONBAKICHNFM(NEJIDECLNML, CPFHMCDGMEK);
		}

		private void HLBODBOFAFJ(MCCHHLJGDBF CHKIGDCEAAL)
		{
			if (GKKGIDAEMFK != OFPKOLFGBEM.Tutorial && BFNMHCFDELN != EGAFBFHOHLJ.Hide)
			{
				APHEAMNKNCL = CHKIGDCEAAL;
			}
		}

		public void MBGOMCFGBGF(float NCAKKBGLALN)
		{
			if (!(OHFCAEPNGJN == null))
			{
				OHFCAEPNGJN.gameObject.GGIKAPJFCNL<CanvasGroup>().alpha = NCAKKBGLALN;
			}
		}

		public JMONJFCHFJH CLPBJIOPGGC()
		{
			HLICLCBDCCP hLICLCBDCCP = HLICLCBDCCP.IKMNEAFHKNE(IJJEFFNFHFH, this);
			IJJEFFNFHFH.MEKIAKGBEHF(hLICLCBDCCP);
			return hLICLCBDCCP;
		}
	}

	public class ACDNINCMGFC
	{
		[CompilerGenerated]
		private sealed class LOMNGDHFFIG
		{
			public Action fadeEndCallback;

			internal void PPBIEJBOFIM()
			{
				fadeEndCallback?.Invoke();
			}

			public LOMNGDHFFIG()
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
		private sealed class PAKCOFDEFGH
		{
			public Action fadeEndCallback;

			public PAKCOFDEFGH()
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

			internal void BKFKBCKNKFM()
			{
				fadeEndCallback?.Invoke();
			}
		}

		[CompilerGenerated]
		private sealed class PFAMIKDHMIG
		{
			public ACDNINCMGFC _003C_003E4__this;

			public Action fadeEndCallback;

			internal float OIJFKAPJEPC()
			{
				return _003C_003E4__this.PICFFGHIMEL.BPCBNKJCJPE.alpha;
			}

			public PFAMIKDHMIG()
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

			internal void KEGBOCHCCJM()
			{
				fadeEndCallback?.Invoke();
			}

			internal void KJBCIJAGJLG(float value)
			{
				_003C_003E4__this.PICFFGHIMEL.BPCBNKJCJPE.alpha = value;
			}
		}

		[CompilerGenerated]
		private sealed class MAOBNFAKGBF
		{
			public ACDNINCMGFC _003C_003E4__this;

			public Action fadeEndCallback;

			public MAOBNFAKGBF()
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

			internal float JAILHOHOONI()
			{
				return _003C_003E4__this.PICFFGHIMEL.BPCBNKJCJPE.alpha;
			}

			internal void EPGBCNACLBN(float value)
			{
				_003C_003E4__this.PICFFGHIMEL.BPCBNKJCJPE.alpha = value;
			}

			internal void ELDFCGGILII()
			{
				fadeEndCallback?.Invoke();
			}
		}

		private PLMPAMKHBFG PICFFGHIMEL;

		private KOOODOBOGBA IJJEFFNFHFH;

		internal float HGLGCNGMJHM => PICFFGHIMEL?.LNGNJFFNFCM?.alpha ?? 0f;

		public ACDNINCMGFC(Canvas JAOOCHFJHGJ, bool JHAFBKHIPOD)
		{
			PICFFGHIMEL = NKAPFKHIPFE(JAOOCHFJHGJ, JHAFBKHIPOD);
			IJJEFFNFHFH = Singleton<KOOODOBOGBA>.Instance;
		}

		private PLMPAMKHBFG NKAPFKHIPFE(Canvas JAOOCHFJHGJ, bool JHAFBKHIPOD)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("UI/CanvasMask"), JAOOCHFJHGJ.transform, worldPositionStays: false);
			gameObject.GGIKAPJFCNL<UIEventListener>();
			gameObject.GGIKAPJFCNL<GFGamepadGuideMask>();
			GameObject dPIANJJDGGG = null;
			GameObject bPCBNKJCJPE = null;
			if (JHAFBKHIPOD)
			{
				dPIANJJDGGG = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("UI/BlackMask"), JAOOCHFJHGJ.transform, worldPositionStays: false);
				bPCBNKJCJPE = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("UI/BlackMask"), JAOOCHFJHGJ.transform, worldPositionStays: false);
			}
			PLMPAMKHBFG result = new PLMPAMKHBFG(gameObject, dPIANJJDGGG, bPCBNKJCJPE);
			gameObject.transform.Find("DebugInfo").gameObject.SetActive(value: false);
			return result;
		}

		internal void KMHJKMNJIEH(float NCAKKBGLALN)
		{
			if (!(NCAKKBGLALN >= 1f))
			{
				_ = 0f;
			}
			PLMPAMKHBFG pLMPAMKHBFG = PICFFGHIMEL;
			Canvas canvas = Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC;
			if (pLMPAMKHBFG == null && canvas != null)
			{
				pLMPAMKHBFG = (PICFFGHIMEL = NKAPFKHIPFE(canvas, JHAFBKHIPOD: true));
			}
			if (pLMPAMKHBFG?.LNGNJFFNFCM == null)
			{
				if (canvas != null)
				{
					GameObject dPIANJJDGGG = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("UI/BlackMask"), canvas.transform, worldPositionStays: false);
					GameObject eMJOKOBEKCO = UnityEngine.Object.Instantiate(Resources.Load<GameObject>("UI/BlackMask"), canvas.transform, worldPositionStays: false);
					pLMPAMKHBFG?.HHJGCIHPNNN(dPIANJJDGGG, eMJOKOBEKCO);
				}
			}
			else if (!(pLMPAMKHBFG?.HIGLIEHAPOC == null) && (!IJJEFFNFHFH.OEHACFNGMKK || !IJJEFFNFHFH.MLIOBKPNLPJ || !IJJEFFNFHFH.AAEINPJCBHF))
			{
				pLMPAMKHBFG.LNGNJFFNFCM.alpha = Mathf.Clamp(NCAKKBGLALN, 0f, 1f);
			}
		}

		public void ENBAFMLACDM(float MKLGCENPBKL, Action LAPFADPILGC = null, Ease NOCBEINBDDK = Ease.Linear, bool EECHJBEKAJE = true)
		{
			PFAMIKDHMIG CS_0024_003C_003E8__locals5 = new PFAMIKDHMIG();
			CS_0024_003C_003E8__locals5._003C_003E4__this = this;
			CS_0024_003C_003E8__locals5.fadeEndCallback = LAPFADPILGC;
			DOTween.Kill(PICFFGHIMEL.BPCBNKJCJPE);
			if (EECHJBEKAJE)
			{
				PICFFGHIMEL.BPCBNKJCJPE.alpha = 1f;
			}
			DOTween.To(() => CS_0024_003C_003E8__locals5._003C_003E4__this.PICFFGHIMEL.BPCBNKJCJPE.alpha, (float value) =>
			{
				CS_0024_003C_003E8__locals5._003C_003E4__this.PICFFGHIMEL.BPCBNKJCJPE.alpha = value;
			}, 0f, MKLGCENPBKL).SetEase(NOCBEINBDDK).OnStepComplete(() =>
			{
				CS_0024_003C_003E8__locals5.fadeEndCallback?.Invoke();
			});
		}

		public static bool DIKJPEKGNGD(CEPFGOGEGON.MCCHHLJGDBF APJDEGNKAML, CEPFGOGEGON.MCCHHLJGDBF AAMPCFOOIBM)
		{
			if (APJDEGNKAML.LLODOHKONNJ.NHKPCEKHMKG == 927 && AAMPCFOOIBM.LLODOHKONNJ.NHKPCEKHMKG == 532)
			{
				return true;
			}
			if (APJDEGNKAML.LLODOHKONNJ.NHKPCEKHMKG == 2312 && AAMPCFOOIBM.LLODOHKONNJ.NHKPCEKHMKG == 2310)
			{
				return true;
			}
			return false;
		}

		public void AKPGFBCHOBE(float MKLGCENPBKL, Action LAPFADPILGC = null, bool BFGGLOHJBIB = false)
		{
			PAKCOFDEFGH CS_0024_003C_003E8__locals2 = new PAKCOFDEFGH();
			CS_0024_003C_003E8__locals2.fadeEndCallback = LAPFADPILGC;
			IJJEFFNFHFH.FAKLLNOLDDO();
			DOTween.Kill(PICFFGHIMEL.LNGNJFFNFCM);
			Singleton<KOOODOBOGBA>.Instance.OEHACFNGMKK = BFGGLOHJBIB;
			PICFFGHIMEL.LNGNJFFNFCM.alpha = 0f;
			PICFFGHIMEL.LNGNJFFNFCM.DOFade(1f, MKLGCENPBKL).SetEase(Ease.Linear).OnStepComplete(() =>
			{
				CS_0024_003C_003E8__locals2.fadeEndCallback?.Invoke();
			});
		}

		public void FGLGFBEBNIC(float NCAKKBGLALN)
		{
			IJJEFFNFHFH.FAKLLNOLDDO();
			KMHJKMNJIEH(NCAKKBGLALN);
		}

		public void BCENAHOEHJJ(bool BFGGLOHJBIB)
		{
			PICFFGHIMEL.CLAPEIJOKBD.KJKHOEOBEPE(BFGGLOHJBIB);
		}

		public Canvas JAHMGKHEKCJ(Canvas JAOOCHFJHGJ)
		{
			return PICFFGHIMEL?.HIGLIEHAPOC;
		}

		public void MBBOJKDDNPL(float NCAKKBGLALN)
		{
			IJJEFFNFHFH.FAKLLNOLDDO();
			DOTween.Kill(PICFFGHIMEL.LNGNJFFNFCM);
			PICFFGHIMEL.LNGNJFFNFCM.alpha = NCAKKBGLALN;
			LoggerHelper.Info($" UITransitionBlackBg.alpha   {NCAKKBGLALN} ");
		}

		public void ANKIKPLJDEB(float NCAKKBGLALN)
		{
			PICFFGHIMEL.BPCBNKJCJPE.alpha = NCAKKBGLALN;
		}

		public void EOIGNIEGADH(bool BCDLGENOHEG, int CJNEODFGAGP)
		{
			PLMPAMKHBFG pICFFGHIMEL = PICFFGHIMEL;
			if (pICFFGHIMEL == null || pICFFGHIMEL.HIGLIEHAPOC == null)
			{
				return;
			}
			pICFFGHIMEL.HIGLIEHAPOC.gameObject.SetActive(BCDLGENOHEG);
			pICFFGHIMEL.HIGLIEHAPOC.overrideSorting = true;
			pICFFGHIMEL.HIGLIEHAPOC.sortingOrder = CJNEODFGAGP;
			if (pICFFGHIMEL.EDINKGFILPO != null)
			{
				pICFFGHIMEL.EDINKGFILPO.overrideSorting = true;
				pICFFGHIMEL.EDINKGFILPO.sortingOrder = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(OFPKOLFGBEM.SystemLoadScene).NJGOAIEBIIC().sortingOrder - 2;
				pICFFGHIMEL.DMIFKAKOGJJ.overrideSorting = true;
				pICFFGHIMEL.DMIFKAKOGJJ.sortingOrder = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(OFPKOLFGBEM.SystemLoadScene).NJGOAIEBIIC().sortingOrder - 1;
				if (pICFFGHIMEL.BPCBNKJCJPE.alpha == 0f && pICFFGHIMEL.CLAPEIJOKBD != null && pICFFGHIMEL.CLAPEIJOKBD.activeSelf)
				{
					PICFFGHIMEL.CLAPEIJOKBD.KJKHOEOBEPE(JLDANEKNAAH: false);
				}
			}
		}

		internal void LHFEBFMEKBN(float NCAKKBGLALN)
		{
			CanvasGroup canvasGroup = PICFFGHIMEL?.LNGNJFFNFCM;
			if (!(canvasGroup == null))
			{
				DOTween.Kill(canvasGroup);
				canvasGroup.alpha = Mathf.Clamp01(NCAKKBGLALN);
			}
		}

		internal bool FNNLAFBFEKI()
		{
			if (PICFFGHIMEL?.LNGNJFFNFCM == null)
			{
				KMHJKMNJIEH(0f);
			}
			CanvasGroup canvasGroup = PICFFGHIMEL?.LNGNJFFNFCM;
			if (canvasGroup != null)
			{
				return !DOTween.IsTweening(canvasGroup);
			}
			return false;
		}

		public void NEDHMMFFCGB(float MKLGCENPBKL, Action LAPFADPILGC = null, Ease NOCBEINBDDK = Ease.Linear, bool EECHJBEKAJE = true, bool BFGGLOHJBIB = true)
		{
			MAOBNFAKGBF CS_0024_003C_003E8__locals5 = new MAOBNFAKGBF();
			CS_0024_003C_003E8__locals5._003C_003E4__this = this;
			CS_0024_003C_003E8__locals5.fadeEndCallback = LAPFADPILGC;
			DOTween.Kill(PICFFGHIMEL.BPCBNKJCJPE);
			if (EECHJBEKAJE)
			{
				PICFFGHIMEL.BPCBNKJCJPE.alpha = 0f;
			}
			if (BFGGLOHJBIB)
			{
				PICFFGHIMEL.CLAPEIJOKBD.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			DOTween.To(() => CS_0024_003C_003E8__locals5._003C_003E4__this.PICFFGHIMEL.BPCBNKJCJPE.alpha, (float value) =>
			{
				CS_0024_003C_003E8__locals5._003C_003E4__this.PICFFGHIMEL.BPCBNKJCJPE.alpha = value;
			}, 1f, MKLGCENPBKL).SetEase(NOCBEINBDDK).OnStepComplete(() =>
			{
				CS_0024_003C_003E8__locals5.fadeEndCallback?.Invoke();
			});
		}

		public void CCCEDIBMMAM(float MKLGCENPBKL, Action LAPFADPILGC = null, bool BFGGLOHJBIB = false)
		{
			LOMNGDHFFIG CS_0024_003C_003E8__locals2 = new LOMNGDHFFIG();
			CS_0024_003C_003E8__locals2.fadeEndCallback = LAPFADPILGC;
			IJJEFFNFHFH.FAKLLNOLDDO();
			DOTween.Kill(PICFFGHIMEL.LNGNJFFNFCM);
			Singleton<KOOODOBOGBA>.Instance.OEHACFNGMKK = BFGGLOHJBIB;
			PICFFGHIMEL.LNGNJFFNFCM.alpha = 1f;
			PICFFGHIMEL.LNGNJFFNFCM.DOFade(0f, MKLGCENPBKL).SetEase(Ease.Linear).OnStepComplete(() =>
			{
				CS_0024_003C_003E8__locals2.fadeEndCallback?.Invoke();
			});
		}

		public void EFMIHFBCBBP()
		{
			IJJEFFNFHFH.FAKLLNOLDDO();
			if (PICFFGHIMEL != null && PICFFGHIMEL.LNGNJFFNFCM != null)
			{
				PICFFGHIMEL.LNGNJFFNFCM.alpha = 0f;
			}
			if (PICFFGHIMEL != null && PICFFGHIMEL.BPCBNKJCJPE != null)
			{
				PICFFGHIMEL.BPCBNKJCJPE.alpha = 0f;
				PICFFGHIMEL.CLAPEIJOKBD.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
	}

	[Flags]
	public enum OFPKOLFGBEM
	{
		Default = 1,
		BattleUI = 2,
		Tutorial = 4,
		CutScene = 8,
		SystemPopMessage = 0x10,
		ALL_NORMAL_UI = Default | BattleUI | SystemPopMessage,
		SystemLoadScene = 0x20,
		SystemInfo = 0x40,
		Watermark = 0x80,
		TouchEffect = 0x100,
		PrefabPoolRoot = 0x200,
		HyperTextRoot = 0x400
	}

	private struct LPEPIBCICBE
	{
		public PBAGCMJFFDJ DDFILLABJKL;

		public OFPKOLFGBEM GKKGIDAEMFK;
	}

	[CompilerGenerated]
	private sealed class JOIAHJBNNNJ
	{
		public bool isCurBarrackBg;

		public JOIAHJBNNNJ()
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

		internal void DMHOCJHDMPH(JMONJFCHFJH task2, object data)
		{
			if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is CLGELBDAINI cLGELBDAINI)
			{
				isCurBarrackBg = cLGELBDAINI.BOPPNPAFCKB == CLGELBDAINI.KKLFNDKLLJP.Barrack;
			}
			if (!isCurBarrackBg)
			{
				Singleton<KPAPOJAFCEN>.Instance.IFCMBCDCDEO();
			}
		}
	}

	[CompilerGenerated]
	private sealed class DMNHEHMFINI
	{
		public List<int> paramsList;

		public Action action;

		public KOOODOBOGBA _003C_003E4__this;

		public Action cancelCallback;

		internal void HBJOFAHPHHP()
		{
			cancelCallback?.Invoke();
		}

		internal void JNHOAENOAAN(JMONJFCHFJH taskCb, object objCb)
		{
			_003C_003E4__this.AENCBLGOAAM = false;
		}

		public DMNHEHMFINI()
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
	private sealed class BKBCLBFHGND
	{
		public FAFCPDMBAPK tmpJumpBehaviorData;

		public DMNHEHMFINI CS_0024_003C_003E8__locals1;

		public Action _003C_003E9__3;

		public BKBCLBFHGND()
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

		internal void CJMINGDAHOF()
		{
			object lCHDHKPOFMB = null;
			if (CS_0024_003C_003E8__locals1.paramsList.Count > 0)
			{
				lCHDHKPOFMB = CS_0024_003C_003E8__locals1.paramsList.ToArray();
			}
			if (CS_0024_003C_003E8__locals1.action != null)
			{
				int num = Singleton<KOOODOBOGBA>.Instance.JFDOBPEEBFL(tmpJumpBehaviorData.OBHOMLEBHMD);
				if (num != -1)
				{
					CS_0024_003C_003E8__locals1._003C_003E4__this.PJMHKPJNNBG.TryGetValue(num, out var value);
					CS_0024_003C_003E8__locals1._003C_003E4__this.PJMHKPJNNBG.set_Item(num, (Action)Delegate.Combine(value, CS_0024_003C_003E8__locals1.action));
				}
			}
			Singleton<KOOODOBOGBA>.Instance.JBDMIPAMLKH(tmpJumpBehaviorData.OBHOMLEBHMD, lCHDHKPOFMB);
		}

		internal void JGGGEDGIGND()
		{
			Singleton<CBKFICBBIIB>.Instance.FFFEOHGFKFF(NNGPNIPJDPC: true);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.BKEIGEDHOGF(() =>
			{
				object lCHDHKPOFMB = null;
				if (CS_0024_003C_003E8__locals1.paramsList.Count > 0)
				{
					lCHDHKPOFMB = CS_0024_003C_003E8__locals1.paramsList.ToArray();
				}
				if (CS_0024_003C_003E8__locals1.action != null)
				{
					int num = Singleton<KOOODOBOGBA>.Instance.JFDOBPEEBFL(tmpJumpBehaviorData.OBHOMLEBHMD);
					if (num != -1)
					{
						CS_0024_003C_003E8__locals1._003C_003E4__this.PJMHKPJNNBG.TryGetValue(num, out var value);
						CS_0024_003C_003E8__locals1._003C_003E4__this.PJMHKPJNNBG.set_Item(num, (Action)Delegate.Combine(value, CS_0024_003C_003E8__locals1.action));
					}
				}
				Singleton<KOOODOBOGBA>.Instance.JBDMIPAMLKH(tmpJumpBehaviorData.OBHOMLEBHMD, lCHDHKPOFMB);
			});
			Singleton<FBMILMFLJFI>.Instance.CPJMIPAOJBJ();
		}
	}

	[CompilerGenerated]
	private sealed class HGOJNOIPBOH
	{
		public KOOODOBOGBA _003C_003E4__this;

		public int id;

		public bool cleanUIStack;

		public object addParams;

		public Action action;

		public Action failCallback;

		public HGOJNOIPBOH()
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

		internal void EGEJMCLIINC(int errorCode)
		{
			if (errorCode == -1000001)
			{
				_003C_003E4__this.NJFOFENMJHP(id, cleanUIStack, addParams, action, null, failCallback);
			}
			else
			{
				failCallback?.Invoke();
			}
		}
	}

	[CompilerGenerated]
	private sealed class GGGAFHPABML
	{
		public string[] argsArray;

		public int[] paramsList;

		public Action _003C_003E9__3;

		internal void FBJNGHJNIKM()
		{
			LGDFEOCODBA(argsArray, paramsList);
		}

		internal void JCAOOGPGAOH()
		{
			Singleton<CBKFICBBIIB>.Instance.FFFEOHGFKFF(NNGPNIPJDPC: true);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.BKEIGEDHOGF(() =>
			{
				LGDFEOCODBA(argsArray, paramsList);
			});
			Singleton<FBMILMFLJFI>.Instance.CPJMIPAOJBJ();
		}

		public GGGAFHPABML()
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
	private sealed class JIDANECMDCA
	{
		public string[] argsArray;

		public JIDANECMDCA()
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

		internal void AIILIIAIHOC()
		{
			MMOPEINCAAO.INAEELMAPPM iNAEELMAPPM = default;
			List<uint> list = Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP(uint.Parse(argsArray[0]));
			iNAEELMAPPM.GLMHFKJLMDP = list.get_Item(1);
			iNAEELMAPPM.NKDDOIAODFF = PJOKPBJCEIJ.IBHEFAGGOHF.UIChrOverview;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrRenovationPanel, iNAEELMAPPM, 0u, OFPKOLFGBEM.Default, null, () =>
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.2f, null, Ease.Linear, EECHJBEKAJE: false);
			});
		}
	}

	[CompilerGenerated]
	private sealed class LBBGHCNIIFN
	{
		public Action<string, UnityEngine.Object, object, bool> callback;

		internal void AJHLPONEHKH(string s, UnityEngine.Object o, object u)
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0003: Not a type handle*/;
		}

		internal void CDKLDIMBGOO(string s, UnityEngine.Object o, object u)
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0003: Not a type handle*/;
		}

		public LBBGHCNIIFN()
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
	private sealed class BBECCFAGMNF
	{
		public KOOODOBOGBA _003C_003E4__this;

		public string path;

		public BBECCFAGMNF()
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

		internal void ICGJPKPJJPM(string p, UnityEngine.Object o, object u)
		{
			_003C_003E4__this.BACGNJEFFDB(path, (GameObject)o);
		}
	}

	[CompilerGenerated]
	private sealed class NGDFDCCANAM
	{
		public GameObject firstPrefab;

		public NGDFDCCANAM()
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

		internal bool IPFOOJFLBPM(CEPFGOGEGON.MCCHHLJGDBF p)
		{
			return p.MLLNNPOCEDM == firstPrefab;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct AFKEMJPPNMH : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public KOOODOBOGBA _003C_003E4__this;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			KOOODOBOGBA kOOODOBOGBA = _003C_003E4__this;
			try
			{
				UniTask.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0082;
				}
				if (!kOOODOBOGBA.EEAKAODGJNC)
				{
					kOOODOBOGBA.EEAKAODGJNC = true;
					awaiter = UniTask.DelayFrame(1).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0082;
				}
				goto end_IL_000e;
				IL_0082:
				awaiter.GetResult();
				try
				{
					kOOODOBOGBA.BCANDBBGAKC();
				}
				catch (Exception ex)
				{
					LoggerHelper.Error("SetRefreshTopUIDirty " + ex);
				}
				finally
				{
					if (num < 0)
					{
						kOOODOBOGBA.EEAKAODGJNC = false;
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[CompilerGenerated]
	private sealed class MEHCFLPHAHK
	{
		public PBAGCMJFFDJ param;

		public int chainVersion;

		public KOOODOBOGBA _003C_003E4__this;

		public OFPKOLFGBEM uiGroupType;

		internal void AMNJBOGEKGJ()
		{
			LOCILLLBHAO(param);
		}

		internal void DCBPNCACAPK()
		{
			if (chainVersion == _003C_003E4__this.MHFHEPBPKMD)
			{
				_003C_003E4__this.MNCFMFBBKCD();
			}
		}

		public MEHCFLPHAHK()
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
	private sealed class KBFCFMPNLPO
	{
		public PBAGCMJFFDJ remainingParam;

		public MEHCFLPHAHK CS_0024_003C_003E8__locals1;

		public KBFCFMPNLPO()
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

		internal void NMONKNEIIOE()
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.KNNMOELOCHN(remainingParam, CS_0024_003C_003E8__locals1.uiGroupType);
		}
	}

	[CompilerGenerated]
	private sealed class PLIHBAKEGLK
	{
		public PBAGCMJFFDJ param;

		public List<PGCEMCDNEJI> list;

		public KOOODOBOGBA _003C_003E4__this;

		public OFPKOLFGBEM uiGroupType;

		public List<PGCEMCDNEJI> list2;

		internal void PGNNEGBLLGI()
		{
			param.FLENMJFHPKK?.Invoke();
		}

		internal void DGNPKIHCKKJ()
		{
			if (param.NBGJBKAKGMN.Count > list.Count)
			{
				_003C_003E4__this.DKLBMAKGMMJ(param, uiGroupType);
			}
			else if (param != null)
			{
				param.FLENMJFHPKK?.Invoke();
			}
		}

		internal void HHDGLOMOABN()
		{
			if (param.NBGJBKAKGMN.Count > list2.Count)
			{
				_003C_003E4__this.DKLBMAKGMMJ(param, uiGroupType);
			}
			else if (param != null)
			{
				param.FLENMJFHPKK?.Invoke();
			}
		}

		public PLIHBAKEGLK()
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
	private sealed class OAGOJOLKFHG
	{
		public List<PGCEMCDNEJI> costumeDropList;

		public Action onFinish;

		public Action onAborted;

		public OAGOJOLKFHG()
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
	private sealed class GLEFENNLIIK
	{
		public int index;

		public OAGOJOLKFHG CS_0024_003C_003E8__locals1;

		public GLEFENNLIIK()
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

		internal void KELOJHKEOHC()
		{
			// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
			if (index >= CS_0024_003C_003E8__locals1.costumeDropList.Count)
			{
				CS_0024_003C_003E8__locals1.onFinish?.Invoke();
				return;
			}
			uint num = CS_0024_003C_003E8__locals1.costumeDropList.get_Item(index++).HFECNFHCGGM;
			int iAILEOGEMGE = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num).FJOHFBDLKDH[0];
			if (IJEJOMCEIAJ.DOBIOMLKJKE((uint)iAILEOGEMGE))
			{
				CS_0024_003C_003E8__locals1.onAborted?.Invoke();
			}
			else
			{
				IJEJOMCEIAJ.CKJIKODGJLJ((uint)iAILEOGEMGE, MBHBBBGOJGC: false, KELOJHKEOHC);
			}
		}
	}

	[CompilerGenerated]
	private sealed class KGHLJGIMPBI
	{
		public List<PGCEMCDNEJI> costumeDropList;

		public Action onFinish;

		public KGHLJGIMPBI()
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
	private sealed class OCMCKGGGPKM
	{
		public int index;

		public KGHLJGIMPBI CS_0024_003C_003E8__locals1;

		internal void JBBJJHPIOHP()
		{
			// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
			if (index >= CS_0024_003C_003E8__locals1.costumeDropList.Count)
			{
				CS_0024_003C_003E8__locals1.onFinish?.Invoke();
				return;
			}
			uint num = CS_0024_003C_003E8__locals1.costumeDropList.get_Item(index++).HFECNFHCGGM;
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
			if (dataById == null)
			{
				CS_0024_003C_003E8__locals1.onFinish?.Invoke();
			}
			else
			{
				IJEJOMCEIAJ.GBIJOANOOKI((uint)dataById.FJOHFBDLKDH[0], JBBJJHPIOHP);
			}
		}

		public OCMCKGGGPKM()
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

	private object PMKPNDELFBD;

	private bool PPMCGHCHDOA;

	private bool FBAFFEAKGIJ;

	private float DMLGKMPANIH;

	private NJAHFIIIBEB.BFPBGKGEHGH OJDCLBINMGA;

	private List<NJAHFIIIBEB.BFPBGKGEHGH> EDNJOMNCJMM = new List<NJAHFIIIBEB.BFPBGKGEHGH>();

	private Dictionary<int, Action> PJMHKPJNNBG = new Dictionary<int, Action>();

	private Dictionary<int, List<int>> KMJLCPFJLEL = new Dictionary<int, List<int>>();

	private bool FAHHAPJHFBI;

	private const int FLKLBMAFIFM = 2;

	private Dictionary<int, GMLPMNKCHCO> HDINIGDEILP = new Dictionary<int, GMLPMNKCHCO>(2000);

	private readonly AJEEMIAPBIE PCEGKJEEPBI = Singleton<NJAHFIIIBEB>.Instance;

	private readonly Dictionary<string, GameObject> MIEHFOGGFJC = new Dictionary<string, GameObject>();

	private readonly Dictionary<string, object> CCEKCPFPAPC = new Dictionary<string, object>();

	private List<CEPFGOGEGON.MCCHHLJGDBF> MBPEOKAABPB = new List<CEPFGOGEGON.MCCHHLJGDBF>(2);

	private readonly List<string> JPHMHEPKPMG = new List<string>();

	private Transform LJKNCIPIIAD;

	private const int NJAEFGKCAPH = 100;

	private long GGKJLGCDDNK = -1L;

	private ACDNINCMGFC KEJALOAGAKE;

	private float EMKAHBGLMBE = float.MaxValue;

	private float DKNAFMFKNAL = 0.6f;

	private float AGMGLEDOLGE = 0.1f;

	private bool MLIOBKPNLPJ = true;

	private bool AAEINPJCBHF = true;

	private bool OEHACFNGMKK;

	public static List<OFPKOLFGBEM> FLKLDEEBJEE = new List<OFPKOLFGBEM>
	{
		OFPKOLFGBEM.HyperTextRoot,
		OFPKOLFGBEM.Watermark,
		OFPKOLFGBEM.SystemInfo,
		OFPKOLFGBEM.SystemLoadScene,
		OFPKOLFGBEM.SystemPopMessage,
		OFPKOLFGBEM.CutScene,
		OFPKOLFGBEM.Tutorial,
		OFPKOLFGBEM.BattleUI,
		OFPKOLFGBEM.Default
	};

	private SortedDictionary<OFPKOLFGBEM, CEPFGOGEGON> PPKLHEAMALN = new SortedDictionary<OFPKOLFGBEM, CEPFGOGEGON>(Comparer<OFPKOLFGBEM>.Create((OFPKOLFGBEM l, OFPKOLFGBEM r) =>
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (ulong)/*Error near IL_0003: Stack underflow*/;
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}));

	[CompilerGenerated]
	private Transform MMFHCFMDGCE__BackingField;

	private GameObject BOLJNANAMIJ;

	private GameObject BGCLMFGBFGM;

	private Camera DAFEGDODBNM;

	private Canvas IKAOILMOEFM;

	private CanvasScaler OPDOMEGCFAI;

	private TouchPad HEIOOKIDKGC;

	[CompilerGenerated]
	private Camera LEJHAHOILDB__BackingField;

	private Camera ONNNJLAIGJN;

	private EventSystem MMDCKKAPOMM;

	private long ONIIHCMLNDL;

	public const float MAHGBPOIDKB = 31.5f;

	private Transform HDAMOMPIODB;

	private bool EEAKAODGJNC;

	private readonly Queue<LPEPIBCICBE> LNGDOJPEGIP = new Queue<LPEPIBCICBE>();

	private bool HPHICDCBLDA;

	private int MHFHEPBPKMD;

	public bool AENCBLGOAAM
	{
		get
		{
			return FAHHAPJHFBI;
		}
		set
		{
			FAHHAPJHFBI = value;
		}
	}

	public ACDNINCMGFC JJDPNBIFBPH => KEJALOAGAKE;

	public Transform LCLMCDEGNKG
	{
		[CompilerGenerated]
		get
		{
			return MMFHCFMDGCE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			MMFHCFMDGCE__BackingField = value;
		}
	}

	public GameObject CMPJKPJFDBN => BOLJNANAMIJ;

	public GameObject HADJOKPGPEL => BGCLMFGBFGM;

	public Camera HCLHKANHJGB => DAFEGDODBNM;

	public Canvas PKOABFKOMGC => IKAOILMOEFM;

	public CanvasScaler DAJGMGOEDPL => OPDOMEGCFAI;

	public TouchPad BANBOOHPDGP => HEIOOKIDKGC;

	public Camera MGMHNNGBGMA
	{
		[CompilerGenerated]
		get
		{
			return LEJHAHOILDB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LEJHAHOILDB__BackingField = value;
		}
	}

	public Camera IDIFDAKBCOE
	{
		get
		{
			if (ONNNJLAIGJN == null)
			{
				GameObject gameObject = GameObject.FindWithTag("MainCamera");
				if (gameObject != null)
				{
					ONNNJLAIGJN = gameObject.transform.GetComponent<Camera>();
				}
			}
			return ONNNJLAIGJN;
		}
	}

	public EventSystem BAEBDOKBFOI => MMDCKKAPOMM;

	public BarrackCharacterCameraCtrl OFGMEIJKOIF
	{
		get
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEB*/;
		}
	}

	public bool ECPGODOFKHP => HPHICDCBLDA;

	public void EAIOFCOIOHC(bool FMDHHEJLPML)
	{
		if (PKOABFKOMGC != null && PKOABFKOMGC.worldCamera != null)
		{
			PKOABFKOMGC.worldCamera.enabled = FMDHHEJLPML;
		}
		EventSystem eventSystem = UnityEngine.Object.FindObjectOfType<EventSystem>();
		if (eventSystem != null)
		{
			eventSystem.enabled = FMDHHEJLPML;
		}
		if ((bool)EventSystem.current && EventSystem.current.enabled != FMDHHEJLPML)
		{
			EventSystem.current.enabled = FMDHHEJLPML;
		}
	}

	private static void LOCILLLBHAO(PBAGCMJFFDJ BLBAOLKJKLI)
	{
		if (!Singleton<KIENJEIHOOM>.Instance.EKCOHAHMHBJ)
		{
			FKCEBIAEDAC(BLBAOLKJKLI?.NBGJBKAKGMN);
		}
	}

	private void OPCBIMHIANI(JMONJFCHFJH CALAGKJPPDG)
	{
		if (PCEGKJEEPBI.MCNDFEIFPPL(GGKJLGCDDNK, out var CALAGKJPPDG2))
		{
			CALAGKJPPDG.CNBIGEOONOG(CALAGKJPPDG2);
			PCEGKJEEPBI.KDOJKMKHMGB(CALAGKJPPDG.IKGLCCPIDLH());
		}
		else
		{
			PCEGKJEEPBI.POHGBLCGMIH(CALAGKJPPDG.IKGLCCPIDLH());
		}
		GGKJLGCDDNK = CALAGKJPPDG.IKGLCCPIDLH();
	}

	public void NLDOADIGHNG(CEPFGOGEGON.MCCHHLJGDBF CHKIGDCEAAL, bool CIMKLHIOGBO)
	{
		NLDOADIGHNG(CHKIGDCEAAL.LLODOHKONNJ.NHKPCEKHMKG, OJMOIPJBCCA: true, CIMKLHIOGBO, CHKIGDCEAAL.HFAKLOGEFPC);
	}

	private bool HAMNMMJFPPC(PBAGCMJFFDJ BLBAOLKJKLI, out List<PGCEMCDNEJI> EDDGJOJDLPA)
	{
		EDDGJOJDLPA = null;
		if (BLBAOLKJKLI == null || BLBAOLKJKLI.NBGJBKAKGMN == null)
		{
			return false;
		}
		EDDGJOJDLPA = new List<PGCEMCDNEJI>();
		for (int i = 0; i < BLBAOLKJKLI.NBGJBKAKGMN.Count; i++)
		{
			PGCEMCDNEJI fFHELMIJJNE = BLBAOLKJKLI.NBGJBKAKGMN.get_Item(i).FFHELMIJJNE;
			if (HOMJKCMHFCE.OMFPOKKFHHO(fFHELMIJJNE.HFECNFHCGGM).PAPJDGEPNMB == 201)
			{
				EDDGJOJDLPA.Add(fFHELMIJJNE);
			}
		}
		return EDDGJOJDLPA.Count > 0;
	}

	public void CCCAGDFBFGD(bool GMAAODLDPNI = true, float LMPKNNDBFFF = 0.1f)
	{
		FAKLLNOLDDO();
		EMKAHBGLMBE = LMPKNNDBFFF;
		MLIOBKPNLPJ = false;
		DKNAFMFKNAL = LMPKNNDBFFF;
		KEJALOAGAKE.KMHJKMNJIEH(1f);
		if (!GMAAODLDPNI && OEHACFNGMKK)
		{
			OEHACFNGMKK = GMAAODLDPNI;
		}
	}

	public void KDLPEJGIOJG(LODPNJFOIBN NEJIDECLNML, OFPKOLFGBEM EPCAPMFKLCA = OFPKOLFGBEM.Default)
	{
		KDLPEJGIOJG((int)NEJIDECLNML, EPCAPMFKLCA);
	}

	private void OMMKMDKDOAH(string LJOKKHADJFE, Action<string, UnityEngine.Object, object, bool> JJKNCOLEFOO, object LCHDHKPOFMB, bool IEKENHGJGHD = false)
	{
		LBBGHCNIIFN CS_0024_003C_003E8__locals2 = new LBBGHCNIIFN();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		if (MIEHFOGGFJC.TryGetValue(LJOKKHADJFE, out var value) && value != null)
		{
			MIEHFOGGFJC.Remove(LJOKKHADJFE);
			JPHMHEPKPMG.Remove(LJOKKHADJFE);
			CS_0024_003C_003E8__locals2.callback(LJOKKHADJFE, value, LCHDHKPOFMB, arg4: false);
			return;
		}
		if (IEKENHGJGHD)
		{
			Singleton<JIHMNDGPNMF>.Instance.FAFMDKNLKKH(LJOKKHADJFE, (string s, UnityEngine.Object o, object u) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0003: Not a type handle*/;
			}, LCHDHKPOFMB);
			return;
		}
		Singleton<JIHMNDGPNMF>.Instance.ICIKGCOPEJC(LJOKKHADJFE, (string s, UnityEngine.Object o, object u) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0003: Not a type handle*/;
		}, LCHDHKPOFMB);
	}

	public JMONJFCHFJH FFDLOOPMLEG(object HEOHPEAKKPJ = null, bool OICEGJEPLNB = false)
	{
		PBAGCMJFFDJ pBAGCMJFFDJ = ECAMLKLEOHL.JGKADBFGEHF(HEOHPEAKKPJ);
		foreach (uint item in pBAGCMJFFDJ.POHJOGGAIMF)
		{
			PDOCNHDPILG.DPKEEBEJHHK(item);
		}
		if (OFGIOKGGLHC(pBAGCMJFFDJ))
		{
			Singleton<EEDEOLNDCFF>.Instance.ALOPDGAHIGG();
			pBAGCMJFFDJ.OICEGJEPLNB = OICEGJEPLNB;
			return Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyCommonReceivePanel, pBAGCMJFFDJ);
		}
		pBAGCMJFFDJ.APMIGDHILLE?.Invoke();
		pBAGCMJFFDJ.FLENMJFHPKK?.Invoke();
		return null;
	}

	public void HGPODHCFINM(OFPKOLFGBEM EPCAPMFKLCA, bool NMBFAHLNFFF)
	{
		if (NKLIIDBBFEL(OFPKOLFGBEM.Tutorial) is MBDBIPHJHII mBDBIPHJHII)
		{
			mBDBIPHJHII.EPIKFPJMJHB(NMBFAHLNFFF);
		}
	}

	public override void HDEEKGGDAHK()
	{
		base.HDEEKGGDAHK();
		int num = 100;
		bool flag = false;
		CEPFGOGEGON.MCCHHLJGDBF cHKIGDCEAAL = null;
		foreach (KeyValuePair<OFPKOLFGBEM, CEPFGOGEGON> item in PPKLHEAMALN)
		{
			num = item.Value.GNFDKJFLNKC(num);
			num++;
			flag |= item.Value.APHEAMNKNCL != null;
			if (!flag && item.Value.BFNMHCFDELN == CEPFGOGEGON.EGAFBFHOHLJ.Show)
			{
				CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = item.Value.MCDHKDMGENO();
				if (mCCHHLJGDBF != null && mCCHHLJGDBF.BFNMHCFDELN == CEPFGOGEGON.MCCHHLJGDBF.APPKLJPNHMB.Show && !mCCHHLJGDBF.HCAHDADMPJC && !mCCHHLJGDBF.FDGMEDJLBBA)
				{
					cHKIGDCEAAL = mCCHHLJGDBF;
				}
			}
		}
		bool flag2 = ODJAGHILMIJ(flag);
		num++;
		KEJALOAGAKE.EOIGNIEGADH(flag2, num);
		Singleton<BOKKNKBDPAP>.Instance.AIMFCPFBJJO(cHKIGDCEAAL);
		Singleton<BOKKNKBDPAP>.Instance.HPNLOOLLNGL = !flag2;
	}

	private JMONJFCHFJH KNNMOELOCHN(PBAGCMJFFDJ BLBAOLKJKLI, OFPKOLFGBEM NCIOMIIICEK)
	{
		PLIHBAKEGLK CS_0024_003C_003E8__locals26 = new PLIHBAKEGLK();
		CS_0024_003C_003E8__locals26.param = BLBAOLKJKLI;
		CS_0024_003C_003E8__locals26._003C_003E4__this = this;
		CS_0024_003C_003E8__locals26.uiGroupType = NCIOMIIICEK;
		if (NDIFFMLGGGN(CS_0024_003C_003E8__locals26.param, out CS_0024_003C_003E8__locals26.list))
		{
			FPGLJFNHEDP(CS_0024_003C_003E8__locals26.list, () =>
			{
				if (CS_0024_003C_003E8__locals26.param.NBGJBKAKGMN.Count > CS_0024_003C_003E8__locals26.list.Count)
				{
					CS_0024_003C_003E8__locals26._003C_003E4__this.DKLBMAKGMMJ(CS_0024_003C_003E8__locals26.param, CS_0024_003C_003E8__locals26.uiGroupType);
				}
				else if (CS_0024_003C_003E8__locals26.param != null)
				{
					CS_0024_003C_003E8__locals26.param.FLENMJFHPKK?.Invoke();
				}
			}, () =>
			{
				CS_0024_003C_003E8__locals26.param.FLENMJFHPKK?.Invoke();
			});
			return null;
		}
		if (HAMNMMJFPPC(CS_0024_003C_003E8__locals26.param, out CS_0024_003C_003E8__locals26.list2))
		{
			DDKLKIFLBFJ(CS_0024_003C_003E8__locals26.list2, () =>
			{
				if (CS_0024_003C_003E8__locals26.param.NBGJBKAKGMN.Count > CS_0024_003C_003E8__locals26.list2.Count)
				{
					CS_0024_003C_003E8__locals26._003C_003E4__this.DKLBMAKGMMJ(CS_0024_003C_003E8__locals26.param, CS_0024_003C_003E8__locals26.uiGroupType);
				}
				else if (CS_0024_003C_003E8__locals26.param != null)
				{
					CS_0024_003C_003E8__locals26.param.FLENMJFHPKK?.Invoke();
				}
			});
			return null;
		}
		return DKLBMAKGMMJ(CS_0024_003C_003E8__locals26.param, CS_0024_003C_003E8__locals26.uiGroupType);
	}

	private static void LGDFEOCODBA(string[] JAABPKCJEDE, int[] HHJNJJGLKAN)
	{
		JIDANECMDCA CS_0024_003C_003E8__locals2 = new JIDANECMDCA();
		CS_0024_003C_003E8__locals2.argsArray = JAABPKCJEDE;
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.2f, null, Ease.Linear, EECHJBEKAJE: false);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(1304, HHJNJJGLKAN, 0u, OFPKOLFGBEM.Default, KOIOGLNOFPH: false, CEHPAIFMFEJ: false, null, DJENJBHGKFH: true, () =>
		{
			MMOPEINCAAO.INAEELMAPPM iNAEELMAPPM = default;
			List<uint> list = Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP(uint.Parse(CS_0024_003C_003E8__locals2.argsArray[0]));
			iNAEELMAPPM.GLMHFKJLMDP = list.get_Item(1);
			iNAEELMAPPM.NKDDOIAODFF = PJOKPBJCEIJ.IBHEFAGGOHF.UIChrOverview;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrRenovationPanel, iNAEELMAPPM, 0u, OFPKOLFGBEM.Default, null, () =>
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.2f, null, Ease.Linear, EECHJBEKAJE: false);
			});
		});
	}

	public void ADODIJECHID(bool FMDHHEJLPML)
	{
		PKOABFKOMGC.gameObject.SetActive(FMDHHEJLPML);
	}

	private void AIPEOCLLGBP(string LJOKKHADJFE)
	{
		BBECCFAGMNF CS_0024_003C_003E8__locals6 = new BBECCFAGMNF();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.path = LJOKKHADJFE;
		if (!MIEHFOGGFJC.TryGetValue(CS_0024_003C_003E8__locals6.path, out var value) || value == null)
		{
			Singleton<JIHMNDGPNMF>.Instance.ICIKGCOPEJC(CS_0024_003C_003E8__locals6.path, (string p, UnityEngine.Object o, object u) =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.BACGNJEFFDB(CS_0024_003C_003E8__locals6.path, (GameObject)o);
			}, DBIOPDOLOMI());
		}
	}

	public JMONJFCHFJH CHMDPJHCIGF(object HEOHPEAKKPJ = null, uint NPFIMMGKEMM = 1u)
	{
		PBAGCMJFFDJ pBAGCMJFFDJ = ECAMLKLEOHL.JGKADBFGEHF(HEOHPEAKKPJ);
		foreach (uint item in pBAGCMJFFDJ.POHJOGGAIMF)
		{
			PDOCNHDPILG.DPKEEBEJHHK(item);
		}
		if (OFGIOKGGLHC(pBAGCMJFFDJ))
		{
			pBAGCMJFFDJ.JIPCCPADALL = NPFIMMGKEMM;
			return Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRegressV2RewardDialog, pBAGCMJFFDJ);
		}
		pBAGCMJFFDJ.APMIGDHILLE?.Invoke();
		pBAGCMJFFDJ.FLENMJFHPKK?.Invoke();
		return null;
	}

	public void NLDOADIGHNG(CEPFGOGEGON.MCCHHLJGDBF CHKIGDCEAAL)
	{
		CHKIGDCEAAL.LIAFHLEDHLB.NLDOADIGHNG(CHKIGDCEAAL);
	}

	public int JFDOBPEEBFL(string JCIKJEDBFDM)
	{
		foreach (KeyValuePair<int, GMLPMNKCHCO> item in HDINIGDEILP)
		{
			if (item.Value.DBGCAJNPJCA == JCIKJEDBFDM)
			{
				return item.Value.NHKPCEKHMKG;
			}
		}
		return -1;
	}

	private Transform DBIOPDOLOMI()
	{
		if (DebugCenter.BGCHEGAFLBB(EBCNKEFEGNE.PrefabPoolRoot))
		{
			if (HDAMOMPIODB == null)
			{
				HDAMOMPIODB = NKLIIDBBFEL(OFPKOLFGBEM.PrefabPoolRoot).FCAFBHNFJAB.transform;
				HDAMOMPIODB.localPosition = Vector3.up * 1000000f;
			}
			return HDAMOMPIODB;
		}
		if (LJKNCIPIIAD == null)
		{
			LJKNCIPIIAD = new GameObject("UIPrefabPoolRoot").transform;
			LJKNCIPIIAD.SetParent(PKOABFKOMGC.transform.parent, worldPositionStays: false);
			LJKNCIPIIAD.localPosition = Vector3.up * 1000000f;
			LJKNCIPIIAD.localScale = Vector3.one;
			LJKNCIPIIAD.gameObject.SetActive(value: false);
		}
		return LJKNCIPIIAD;
	}

	private bool NDIFFMLGGGN(PBAGCMJFFDJ BLBAOLKJKLI, out List<PGCEMCDNEJI> EDDGJOJDLPA)
	{
		EDDGJOJDLPA = null;
		if (BLBAOLKJKLI == null || BLBAOLKJKLI.NBGJBKAKGMN == null)
		{
			return false;
		}
		EDDGJOJDLPA = new List<PGCEMCDNEJI>();
		for (int i = 0; i < BLBAOLKJKLI.NBGJBKAKGMN.Count; i++)
		{
			PGCEMCDNEJI fFHELMIJJNE = BLBAOLKJKLI.NBGJBKAKGMN.get_Item(i).FFHELMIJJNE;
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(fFHELMIJJNE.HFECNFHCGGM);
			if (oIJFLKHENML.PAPJDGEPNMB == 13 || oIJFLKHENML.PAPJDGEPNMB == 171)
			{
				EDDGJOJDLPA.Add(fFHELMIJJNE);
			}
		}
		return EDDGJOJDLPA.Count > 0;
	}

	private void GMLEKBOJEFN(int MBEGEDAGIBH)
	{
		if (PJMHKPJNNBG.TryGetValue(MBEGEDAGIBH, out var value))
		{
			value?.Invoke();
			PJMHKPJNNBG.Remove(MBEGEDAGIBH);
		}
	}

	public void BPGCBALMHED(uint OEFOFOENJAE, uint OGFICFLOGKJ = 0u, uint OMKJEJJLHBD = 0u, string HOCDKFEEAFC = null)
	{
		IOIHDIPKIPK lCHDHKPOFMB = new IOIHDIPKIPK
		{
			MMABGJHKGAM = OEFOFOENJAE,
			JJDLDLICLJK = OGFICFLOGKJ,
			MPHHMBBAMOB = OMKJEJJLHBD,
			LMGHFGLMMOA = ((HOCDKFEEAFC == null) ? string.Empty : HOCDKFEEAFC)
		};
		MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarItemInfoDialog, lCHDHKPOFMB);
	}

	public bool LDJCJHEACEO(object AGFOOEIJDHF)
	{
		if (AGFOOEIJDHF != null)
		{
			return PMKPNDELFBD == AGFOOEIJDHF;
		}
		return false;
	}

	public bool PHOONKFGMOA()
	{
		if (!(NKLIIDBBFEL(OFPKOLFGBEM.Tutorial) is MBDBIPHJHII mBDBIPHJHII))
		{
			return false;
		}
		return mBDBIPHJHII.PHOONKFGMOA();
	}

	public JMONJFCHFJH MOEEIJKEIHH(LODPNJFOIBN GLNJNOOOMHP, object LCHDHKPOFMB = null, uint LLJIFEFPMKN = 0u, OFPKOLFGBEM EPCAPMFKLCA = OFPKOLFGBEM.Default, Action LBMGENDDBAI = null, Action MLKMDFKFHGE = null, bool HNIPIOMFCEA = false)
	{
		return MOEEIJKEIHH((int)GLNJNOOOMHP, LCHDHKPOFMB, LLJIFEFPMKN, EPCAPMFKLCA, KOIOGLNOFPH: false, CEHPAIFMFEJ: false, LBMGENDDBAI, DJENJBHGKFH: true, MLKMDFKFHGE, HNIPIOMFCEA);
	}

	private void MDKJBPPHMLM(JMONJFCHFJH CALAGKJPPDG, CEPFGOGEGON.MCCHHLJGDBF IAFADOLKHFN)
	{
		List<int> list = EAFFIMGCMEC(IAFADOLKHFN.LLODOHKONNJ.NHKPCEKHMKG);
		if (list == null)
		{
			return;
		}
		int count = list.Count;
		if (count <= 0)
		{
			return;
		}
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.FGLGFBEBNIC(1f);
		Singleton<KOOODOBOGBA>.Instance.KHMPKLBOKIJ(GMAAODLDPNI: true);
		JMONJFCHFJH jMONJFCHFJH = null;
		for (int i = 0; i < count; i++)
		{
			int nEJIDECLNML = list.get_Item(i);
			CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<CEPFGOGEGON.MCCHHLJGDBF>(nEJIDECLNML);
			if (mCCHHLJGDBF != null)
			{
				mCCHHLJGDBF.JIMBEGHOAAG = IAFADOLKHFN.JIMBEGHOAAG;
				mCCHHLJGDBF.KOGMNNPOCNG = IAFADOLKHFN.KOGMNNPOCNG;
				JMONJFCHFJH jMONJFCHFJH2 = Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(nEJIDECLNML);
				if (jMONJFCHFJH2 != null)
				{
					jMONJFCHFJH = jMONJFCHFJH2;
				}
			}
		}
		JMONJFCHFJH jMONJFCHFJH3 = CALAGKJPPDG;
		if (jMONJFCHFJH != null)
		{
			jMONJFCHFJH3 = jMONJFCHFJH;
		}
		(jMONJFCHFJH3 as NJAHFIIIBEB.CEEEABDKJKP)?.LANABCFKEAD((JMONJFCHFJH jMONJFCHFJH4, object o) =>
		{
			_ = 8;
			/*Error near IL_0001: Unknown opcode: 0xE7*/;
		});
		KMOBDNDICAF();
	}

	public CEPFGOGEGON.MCCHHLJGDBF LIMOMLFDKAH(OFPKOLFGBEM EPCAPMFKLCA = OFPKOLFGBEM.Default)
	{
		CEPFGOGEGON.MCCHHLJGDBF result = null;
		if (PPKLHEAMALN.TryGetValue(EPCAPMFKLCA, out var value))
		{
			result = value.ONBAKICHNFM(CEPFGOGEGON.MCCHHLJGDBF.DBINMACLOFB.Panel, CEPFGOGEGON.EILIOENDOPB.EKHEBFIGJJA.Top);
		}
		return result;
	}

	private bool MDEMDFINAHI(int IHCHOJFOAAJ)
	{
		uint num = LKPKEOCIFAI.DNAILGKOLMK.GetDataById(IHCHOJFOAAJ).IDFIBFNELBG;
		if (num != 0 && !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(num))
		{
			MLKDHFOFLBM dataById = LKPKEOCIFAI.KLJENOKHPAH.GetDataById(num);
			if (dataById != null)
			{
				PDOCNHDPILG.DLPJCGHFIBL(MHCKECCEIAH.HIGIFJNJEGD(dataById));
				return false;
			}
		}
		return true;
	}

	[CompilerGenerated]
	private void GKIMLJJJGMP(object BPHHALPPCME)
	{
		JJDPNBIFBPH.ENBAFMLACDM(0.2f, null, Ease.Linear, EECHJBEKAJE: false);
	}

	public bool IPKNLKNMNGD(LODPNJFOIBN NEJIDECLNML, OFPKOLFGBEM EPCAPMFKLCA = OFPKOLFGBEM.Default)
	{
		return IPKNLKNMNGD((int)NEJIDECLNML, EPCAPMFKLCA);
	}

	public JMONJFCHFJH NLDOADIGHNG(int NEJIDECLNML, bool OJMOIPJBCCA, bool CIMKLHIOGBO, OFPKOLFGBEM EPCAPMFKLCA = OFPKOLFGBEM.Default)
	{
		if (!PPKLHEAMALN.TryGetValue(EPCAPMFKLCA, out var value))
		{
			return null;
		}
		return value.NLDOADIGHNG(NEJIDECLNML, OJMOIPJBCCA, CIMKLHIOGBO);
	}

	private bool JJKOFNAOBLE(PBAGCMJFFDJ BLBAOLKJKLI, bool MNBCGNIDJGE)
	{
		if (!MNBCGNIDJGE)
		{
			return false;
		}
		if (NDIFFMLGGGN(BLBAOLKJKLI, out var EDDGJOJDLPA))
		{
			return BLBAOLKJKLI.NBGJBKAKGMN.Count > EDDGJOJDLPA.Count;
		}
		return true;
	}

	private void BKEGENDHEOB(int IHCHOJFOAAJ, GMLPMNKCHCO OHEOCFNELMO)
	{
		HDINIGDEILP.Add(IHCHOJFOAAJ, OHEOCFNELMO);
	}

	public void NKPOAKJPGEI()
	{
		NLDOADIGHNG(LODPNJFOIBN.UISystemTutorialDialog, OFPKOLFGBEM.Tutorial);
		NLDOADIGHNG(LODPNJFOIBN.UIBattleTutorialDialog, OFPKOLFGBEM.Tutorial);
		NLDOADIGHNG(LODPNJFOIBN.UIDarkZoneTutorialDialog, OFPKOLFGBEM.Tutorial);
		NLDOADIGHNG(LODPNJFOIBN.UIWatermarkPanel, OFPKOLFGBEM.Watermark);
		NLDOADIGHNG(LODPNJFOIBN.UIGameCommandDialog, OFPKOLFGBEM.Watermark);
		NLDOADIGHNG(LODPNJFOIBN.UIConnectingMaskPanel, OFPKOLFGBEM.SystemInfo);
		NLDOADIGHNG(LODPNJFOIBN.ChangeDarkSceneLoadingPanel, OFPKOLFGBEM.SystemLoadScene);
		NLDOADIGHNG(LODPNJFOIBN.UILobbyLoadingPanel, OFPKOLFGBEM.SystemLoadScene);
	}

	private bool OFGIOKGGLHC(PBAGCMJFFDJ BLBAOLKJKLI)
	{
		if (BLBAOLKJKLI.LHDBHFGNLEJ == HOFJDJDNLAN.SkinGacha)
		{
			return true;
		}
		if (BLBAOLKJKLI.IAAOJEJAHFN != 0)
		{
			return true;
		}
		foreach (CPCHHGOFGPK.DFADGOHHMJC item in BLBAOLKJKLI.NBGJBKAKGMN)
		{
			if (item.FFHELMIJJNE.MBDABOECGJH != 0)
			{
				return true;
			}
		}
		return false;
	}

	private void POIPEGMELCB()
	{
		GameObject gameObject = GameObject.Find("UICanvasRoot");
		if (gameObject == null)
		{
			LoggerHelper.Error("找不到UnCanvasRoot资源！");
			return;
		}
		HEIOOKIDKGC = gameObject.transform.Find("Canvas/TouchPad")?.GetComponent<TouchPad>();
		IKAOILMOEFM = gameObject.transform.Find("Canvas")?.GetComponent<Canvas>();
		if (IKAOILMOEFM != null)
		{
			OPDOMEGCFAI = PKOABFKOMGC.GetComponent<CanvasScaler>();
		}
		MGMHNNGBGMA = gameObject.transform.Find("UICanvasCamera")?.GetComponent<Camera>();
		MGMHNNGBGMA.fieldOfView = 31.5f;
		MMDCKKAPOMM = gameObject.transform.Find("EventSystem")?.GetComponent<EventSystem>();
		UniversalAdditionalCameraData universalAdditionalCameraData = MGMHNNGBGMA.GetUniversalAdditionalCameraData();
		universalAdditionalCameraData.renderType = CameraRenderType.CustomUILinear;
		universalAdditionalCameraData.SetRenderer(1);
	}

	public JMONJFCHFJH JIKANDCEKAM(int NEJIDECLNML, object LCHDHKPOFMB = null, uint LLJIFEFPMKN = 0u, OFPKOLFGBEM EPCAPMFKLCA = OFPKOLFGBEM.Default)
	{
		if (PPKLHEAMALN.TryGetValue(EPCAPMFKLCA, out var value))
		{
			GMLPMNKCHCO gMLPMNKCHCO = GIOHFGPNNHN(NEJIDECLNML);
			if (gMLPMNKCHCO == null)
			{
				return null;
			}
			return value.JBDMIPAMLKH(gMLPMNKCHCO, new CEPFGOGEGON.BMHIBLOJGNF(LLJIFEFPMKN, LCHDHKPOFMB));
		}
		return null;
	}

	private List<int> EAFFIMGCMEC(int MBEGEDAGIBH)
	{
		KMJLCPFJLEL.TryGetValue(MBEGEDAGIBH, out var value);
		return value;
	}

	public bool JLFPOIIBFIG()
	{
		bool flag = !NHBKFPJPKDB();
		if (KECMOMBLHJL.DDKKIEHMBEG)
		{
			return false;
		}
		if (!flag)
		{
			return LEGGIBKLGOE();
		}
		return true;
	}

	public void FEICKKOMCGA(object AGFOOEIJDHF, bool KBDCMMNGLFB, float MKLGCENPBKL)
	{
		if (LDJCJHEACEO(AGFOOEIJDHF) && !PPMCGHCHDOA)
		{
			OEHACFNGMKK = true;
			EMKAHBGLMBE = Mathf.Max(0f, MKLGCENPBKL);
			AAEINPJCBHF = !KBDCMMNGLFB || MKLGCENPBKL <= 0f;
			MLIOBKPNLPJ = KBDCMMNGLFB || MKLGCENPBKL <= 0f;
			AGMGLEDOLGE = EMKAHBGLMBE;
			DKNAFMFKNAL = EMKAHBGLMBE;
			ACDNINCMGFC kEJALOAGAKE = KEJALOAGAKE;
			float nCAKKBGLALN;
			if (MKLGCENPBKL <= 0f)
			{
				nCAKKBGLALN = (KBDCMMNGLFB ? 1f : 0f);
			}
			else
			{
				nCAKKBGLALN = (KBDCMMNGLFB ? 0f : 1f);
			}
			kEJALOAGAKE.LHFEBFMEKBN(nCAKKBGLALN);
		}
	}

	public override void ClearSysData()
	{
		NDAENNBGIOH(NMBFAHLNFFF: false);
		HGPODHCFINM(OFPKOLFGBEM.Tutorial, NMBFAHLNFFF: false);
		JNCAIEFNEGJ(NMBFAHLNFFF: false);
		KEJALOAGAKE.EFMIHFBCBBP();
		base.ClearSysData();
	}

	public void KNEJBIJJEOM(uint EFGNEKBGPIA)
	{
		if (DAFEGDODBNM != null)
		{
			CharacterCameraScaleController component = DAFEGDODBNM.GetComponent<CharacterCameraScaleController>();
			if (component != null)
			{
				component.KNEJBIJJEOM(EFGNEKBGPIA);
			}
		}
	}

	private void BACGNJEFFDB(string LJOKKHADJFE, GameObject JOKHGFMKLHL)
	{
		if (JOKHGFMKLHL == null)
		{
			return;
		}
		if (JOKHGFMKLHL.transform.parent != DBIOPDOLOMI())
		{
			JOKHGFMKLHL.transform.SetParent(DBIOPDOLOMI(), worldPositionStays: false);
		}
		if (!MIEHFOGGFJC.TryGetValue(LJOKKHADJFE, out var value))
		{
			while (JPHMHEPKPMG.Contains(LJOKKHADJFE))
			{
				JPHMHEPKPMG.Remove(LJOKKHADJFE);
			}
			JPHMHEPKPMG.Add(LJOKKHADJFE);
			MIEHFOGGFJC.Add(LJOKKHADJFE, JOKHGFMKLHL);
		}
		else if (value == null)
		{
			MIEHFOGGFJC.set_Item(LJOKKHADJFE, JOKHGFMKLHL);
			while (JPHMHEPKPMG.Contains(LJOKKHADJFE))
			{
				JPHMHEPKPMG.Remove(LJOKKHADJFE);
			}
			JPHMHEPKPMG.Add(LJOKKHADJFE);
		}
		else
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(JOKHGFMKLHL);
		}
		while (MIEHFOGGFJC.Count > 2)
		{
			string text = JPHMHEPKPMG.get_Item(0);
			JPHMHEPKPMG.Remove(text);
			if (MIEHFOGGFJC.ContainsKey(text))
			{
				NGDFDCCANAM CS_0024_003C_003E8__locals3 = new NGDFDCCANAM();
				CS_0024_003C_003E8__locals3.firstPrefab = MIEHFOGGFJC.get_Item(text);
				foreach (CEPFGOGEGON.MCCHHLJGDBF item in MBPEOKAABPB.Where((CEPFGOGEGON.MCCHHLJGDBF p) => p.MLLNNPOCEDM == CS_0024_003C_003E8__locals3.firstPrefab).ToList())
				{
					item.GCOIBHGFMOC();
				}
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CS_0024_003C_003E8__locals3.firstPrefab);
			}
			MIEHFOGGFJC.Remove(text);
		}
	}

	public JMONJFCHFJH AJEOCGKFJEL(object HEOHPEAKKPJ = null, OFPKOLFGBEM NCIOMIIICEK = OFPKOLFGBEM.Default)
	{
		PBAGCMJFFDJ dDFILLABJKL = ECAMLKLEOHL.JGKADBFGEHF(HEOHPEAKKPJ);
		Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
		LNGDOJPEGIP.Enqueue(new LPEPIBCICBE
		{
			DDFILLABJKL = dDFILLABJKL,
			GKKGIDAEMFK = NCIOMIIICEK
		});
		return DBIKFEAGJKA();
	}

	private JMONJFCHFJH DKLBMAKGMMJ(PBAGCMJFFDJ BLBAOLKJKLI, OFPKOLFGBEM NCIOMIIICEK)
	{
		JMONJFCHFJH jMONJFCHFJH = MOEEIJKEIHH(LODPNJFOIBN.UICommonReceivePanel, BLBAOLKJKLI, 0u, NCIOMIIICEK);
		if (jMONJFCHFJH == null)
		{
			MNCFMFBBKCD();
		}
		return jMONJFCHFJH;
	}

	public void EFKBALBLACF()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(42302u);
		if (!(Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is BHCPPIICEPK))
		{
			Singleton<FBMILMFLJFI>.Instance.GEIOABBAJIF(KLPOLAPCBLG: false, CBNCMFIAABF: true);
			Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL().OOCBIHBMDFA();
			return;
		}
		CEPFGOGEGON cEPFGOGEGON = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(OFPKOLFGBEM.Default);
		List<CEPFGOGEGON.MCCHHLJGDBF> list = cEPFGOGEGON.FAOKMNEEOFH.DBALCHDINCE();
		if (cEPFGOGEGON.AHNACJKKOOC(40000) == null || list.Count <= 1)
		{
			return;
		}
		CEPFGOGEGON.MCCHHLJGDBF cHKIGDCEAAL = cEPFGOGEGON.FAOKMNEEOFH.LLBFHOCCPKL();
		if (list.Count > 2)
		{
			for (int num = list.Count - 2; num > 0; num--)
			{
				KDLPEJGIOJG(list.get_Item(num).LLODOHKONNJ.NHKPCEKHMKG);
			}
		}
		NLDOADIGHNG(cHKIGDCEAAL);
		if (Singleton<FBMILMFLJFI>.Instance.OIFHJLCBDCL != OPAIOHOAACK.Lobby)
		{
			JJDPNBIFBPH.ANKIKPLJDEB(1f);
			Singleton<FBMILMFLJFI>.Instance.NOONPAHGPPP(OPAIOHOAACK.Lobby);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
			{
				JJDPNBIFBPH.ENBAFMLACDM(0.2f, null, Ease.Linear, EECHJBEKAJE: false);
			});
		}
		EFBEJOEMLPE eFBEJOEMLPE = Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<EFBEJOEMLPE>();
		if (eFBEJOEMLPE != null)
		{
			Singleton<FBMILMFLJFI>.Instance.FANDBEMGLCM(eFBEJOEMLPE);
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.LNDPINBLLDM();
	}

	public bool OPNPKKBKBJG(object HEOHPEAKKPJ = null)
	{
		PBAGCMJFFDJ bLBAOLKJKLI = ECAMLKLEOHL.JGKADBFGEHF(HEOHPEAKKPJ);
		return OFGIOKGGLHC(bLBAOLKJKLI);
	}

	private void FPGLJFNHEDP(List<PGCEMCDNEJI> EDDGJOJDLPA, Action LBAIOLLNDDK, Action PIHFIOEMKOD)
	{
		OAGOJOLKFHG oAGOJOLKFHG = new OAGOJOLKFHG();
		oAGOJOLKFHG.costumeDropList = EDDGJOJDLPA;
		oAGOJOLKFHG.onFinish = LBAIOLLNDDK;
		oAGOJOLKFHG.onAborted = PIHFIOEMKOD;
		if (oAGOJOLKFHG.costumeDropList.Count > 0)
		{
			GLEFENNLIIK gLEFENNLIIK = new GLEFENNLIIK();
			gLEFENNLIIK.CS_0024_003C_003E8__locals1 = oAGOJOLKFHG;
			gLEFENNLIIK.index = 0;
			gLEFENNLIIK.KELOJHKEOHC();
		}
		else
		{
			oAGOJOLKFHG.onFinish?.Invoke();
		}
	}

	public bool MKLGPNLMJHP(object AGFOOEIJDHF)
	{
		if (AGFOOEIJDHF == null || KEJALOAGAKE == null)
		{
			return false;
		}
		if (LDJCJHEACEO(AGFOOEIJDHF))
		{
			return true;
		}
		if (PMKPNDELFBD != null || OEHACFNGMKK || !MLIOBKPNLPJ || !AAEINPJCBHF || !KEJALOAGAKE.FNNLAFBFEKI() || KEJALOAGAKE.HGLGCNGMJHM > 0f)
		{
			return false;
		}
		PMKPNDELFBD = AGFOOEIJDHF;
		return true;
	}

	public void KGMHJINBNED()
	{
		NBPFIJFCLBB();
		CEPFGOGEGON.MCCHHLJGDBF[] array = MBPEOKAABPB.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].GCOIBHGFMOC();
		}
		MBPEOKAABPB.Clear();
	}

	private void KMOBDNDICAF()
	{
		KMJLCPFJLEL.Clear();
	}

	private void JFDGDBJLMHI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		try
		{
			(LLBFHOCCPKL(OFPKOLFGBEM.BattleUI) ?? LLBFHOCCPKL())?.MCJJBEODDJK();
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"{arg}");
		}
	}

	private bool ODJAGHILMIJ(bool JNFGMNOHGPP)
	{
		bool flag = PCEGKJEEPBI.MCNDFEIFPPL(GGKJLGCDDNK, out var CALAGKJPPDG);
		if (flag && CALAGKJPPDG != null && CALAGKJPPDG.CHBHOPHEGHL())
		{
			flag = false;
		}
		return JNFGMNOHGPP | flag;
	}

	public void EBBLDIHOAAK(int NJLCHLGHLJM)
	{
		GMLPMNKCHCO gMLPMNKCHCO = GIOHFGPNNHN(NJLCHLGHLJM);
		if (gMLPMNKCHCO != null)
		{
			string lJOKKHADJFE = MJIJKFCABAJ.DLCPFMHJONN(gMLPMNKCHCO.LMHIGMEGCEM);
			AIPEOCLLGBP(lJOKKHADJFE);
		}
	}

	private static PBAGCMJFFDJ GPGLBFGJCCA(PBAGCMJFFDJ IMJEPJKHLDA, List<CPCHHGOFGPK.DFADGOHHMJC> NMADCNHILHG, bool JKBPHDIOHCB, bool NHHIGMAIBCE, Action GABHIJJKEOE)
	{
		return new PBAGCMJFFDJ(GABHIJJKEOE, JKBPHDIOHCB ? null : IMJEPJKHLDA.APMIGDHILLE, IMJEPJKHLDA.JCCBMHOONKC, IMJEPJKHLDA.HDOBFDBCADK, null, new List<PGCEMCDNEJI>(), IMJEPJKHLDA.EMJFPDEDCPB, JKBPHDIOHCB ? null : IMJEPJKHLDA.GJNCJNCJIGG)
		{
			NBGJBKAKGMN = NMADCNHILHG,
			AGNDHMKHCAB = IMJEPJKHLDA.AGNDHMKHCAB,
			BCANGKEJOAA = NHHIGMAIBCE,
			HDELJFCBLNC = IMJEPJKHLDA.HDELJFCBLNC,
			FEMADMMMNOC = IMJEPJKHLDA.FEMADMMMNOC,
			DMOKPDBFEEI = IMJEPJKHLDA.DMOKPDBFEEI
		};
	}

	private GMLPMNKCHCO GIOHFGPNNHN(int NEJIDECLNML)
	{
		if (HDINIGDEILP.TryGetValue(NEJIDECLNML, out var value))
		{
			return value;
		}
		Enum.IsDefined(typeof(LODPNJFOIBN), NEJIDECLNML);
		return null;
	}

	public void EHFNLIDPIFM(string FGLIGEOLJLN, object BPNAMLNEDMJ)
	{
		CCEKCPFPAPC.set_Item(FGLIGEOLJLN, BPNAMLNEDMJ);
	}

	public bool LEGGIBKLGOE()
	{
		if (PPKLHEAMALN.TryGetValue(OFPKOLFGBEM.SystemLoadScene, out var value))
		{
			if (value.LLBFHOCCPKL() != null)
			{
				return value.LLBFHOCCPKL().LLODOHKONNJ.DBGCAJNPJCA.Equals("UIHigherPVPLoadingPanel");
			}
			return false;
		}
		return false;
	}

	private static void LDAFDKFKDJE(List<CPCHHGOFGPK.DFADGOHHMJC> NMADCNHILHG, out List<CPCHHGOFGPK.DFADGOHHMJC> OGMJNPKOIKF, out List<CPCHHGOFGPK.DFADGOHHMJC> HKFMDFNAKAJ)
	{
		OGMJNPKOIKF = new List<CPCHHGOFGPK.DFADGOHHMJC>();
		HKFMDFNAKAJ = new List<CPCHHGOFGPK.DFADGOHHMJC>();
		if (NMADCNHILHG == null)
		{
			return;
		}
		foreach (CPCHHGOFGPK.DFADGOHHMJC item in NMADCNHILHG)
		{
			PGCEMCDNEJI pGCEMCDNEJI = item?.FFHELMIJJNE;
			OIJFLKHENML oIJFLKHENML = ((pGCEMCDNEJI == null) ? null : HOMJKCMHFCE.OMFPOKKFHHO(pGCEMCDNEJI.HFECNFHCGGM));
			if (oIJFLKHENML != null && MHJIIPMGNOD.OGKMKHOOCNA((LGKMAACCKOO)oIJFLKHENML.PAPJDGEPNMB))
			{
				OGMJNPKOIKF.Add(item);
			}
			else
			{
				HKFMDFNAKAJ.Add(item);
			}
		}
	}

	private void MEKIAKGBEHF(JMONJFCHFJH CALAGKJPPDG)
	{
		if (PCEGKJEEPBI.MCNDFEIFPPL(GGKJLGCDDNK, out var CALAGKJPPDG2))
		{
			CALAGKJPPDG.CNBIGEOONOG(CALAGKJPPDG2);
		}
		PCEGKJEEPBI.KDOJKMKHMGB(CALAGKJPPDG.IKGLCCPIDLH());
		GGKJLGCDDNK = CALAGKJPPDG.IKGLCCPIDLH();
	}

	public GameObject DNANLJBEOIJ()
	{
		if (BOLJNANAMIJ != null)
		{
			return BOLJNANAMIJ.transform.Find("WeaponEffect").gameObject;
		}
		return null;
	}

	public void KDLPEJGIOJG(int NEJIDECLNML, OFPKOLFGBEM EPCAPMFKLCA = OFPKOLFGBEM.Default)
	{
		if (PPKLHEAMALN.TryGetValue(EPCAPMFKLCA, out var value))
		{
			value.KDLPEJGIOJG(NEJIDECLNML);
		}
	}

	public JMONJFCHFJH NFACCGKJABF(LODPNJFOIBN GLNJNOOOMHP, object LCHDHKPOFMB = null, uint LLJIFEFPMKN = 0u, OFPKOLFGBEM EPCAPMFKLCA = OFPKOLFGBEM.Default)
	{
		return MOEEIJKEIHH((int)GLNJNOOOMHP, LCHDHKPOFMB, LLJIFEFPMKN, EPCAPMFKLCA, KOIOGLNOFPH: true);
	}

	public void LNOMMMCBCOC(object AGFOOEIJDHF)
	{
		if (LDJCJHEACEO(AGFOOEIJDHF))
		{
			FAKLLNOLDDO();
			KEJALOAGAKE?.LHFEBFMEKBN(0f);
		}
	}

	public void EFKBALBLACF(uint FGGOFDJBDKM)
	{
		if (!(Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is BHCPPIICEPK))
		{
			Singleton<FBMILMFLJFI>.Instance.GEIOABBAJIF(FGGOFDJBDKM);
			Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL().OOCBIHBMDFA();
		}
		else
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.NGNMKJHNLLJ(FGGOFDJBDKM, FHLHNHNONFG: true);
		}
	}

	private void KEPCFEKAHOD()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1135u, JFDGDBJLMHI);
		Singleton<MessageSystemEx>.Instance.AddListener(1152u, FGIGFEIJEMG);
	}

	public void OALFCOELJJL()
	{
		Singleton<CBKFICBBIIB>.Instance.FFFEOHGFKFF(NNGPNIPJDPC: true);
		Singleton<CBKFICBBIIB>.Instance.GGMBBFPLMHH();
		if (!(Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is CLGELBDAINI))
		{
			Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP();
			Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL()?.OOCBIHBMDFA();
			return;
		}
		JOIAHJBNNNJ CS_0024_003C_003E8__locals5 = new JOIAHJBNNNJ();
		CS_0024_003C_003E8__locals5.isCurBarrackBg = false;
		if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is CLGELBDAINI cLGELBDAINI)
		{
			CS_0024_003C_003E8__locals5.isCurBarrackBg = cLGELBDAINI.BOPPNPAFCKB == CLGELBDAINI.KKLFNDKLLJP.Barrack;
		}
		if (!CS_0024_003C_003E8__locals5.isCurBarrackBg)
		{
			Singleton<KPAPOJAFCEN>.Instance.IFCMBCDCDEO();
		}
		if (!(JIKANDCEKAM(554) is NJAHFIIIBEB.CEEEABDKJKP cEEEABDKJKP))
		{
			return;
		}
		cEEEABDKJKP.LANABCFKEAD((JMONJFCHFJH task2, object data) =>
		{
			if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is CLGELBDAINI cLGELBDAINI2)
			{
				CS_0024_003C_003E8__locals5.isCurBarrackBg = cLGELBDAINI2.BOPPNPAFCKB == CLGELBDAINI.KKLFNDKLLJP.Barrack;
			}
			if (!CS_0024_003C_003E8__locals5.isCurBarrackBg)
			{
				Singleton<KPAPOJAFCEN>.Instance.IFCMBCDCDEO();
			}
		});
	}

	public void GCMPDPMGDHN(CEPFGOGEGON.MCCHHLJGDBF CHKIGDCEAAL)
	{
		CHKIGDCEAAL.LIAFHLEDHLB.NLDOADIGHNG(CHKIGDCEAAL, KOIOGLNOFPH: true);
	}

	public void GHGKDHJCBGK(bool NMBFAHLNFFF)
	{
		IKAOILMOEFM?.gameObject.SetActive(NMBFAHLNFFF);
		MGMHNNGBGMA?.gameObject.SetActive(NMBFAHLNFFF);
		if (NMBFAHLNFFF)
		{
			BCANDBBGAKC();
		}
	}

	public JMONJFCHFJH CLPBJIOPGGC(OFPKOLFGBEM EPCAPMFKLCA = OFPKOLFGBEM.ALL_NORMAL_UI)
	{
		NJAHFIIIBEB.BFPBGKGEHGH bFPBGKGEHGH = NJAHFIIIBEB.BFPBGKGEHGH.NHCPLHNBHBC(PCEGKJEEPBI, null, null);
		foreach (KeyValuePair<OFPKOLFGBEM, CEPFGOGEGON> item in PPKLHEAMALN)
		{
			if ((EPCAPMFKLCA & item.Key) != 0)
			{
				bFPBGKGEHGH.CNBIGEOONOG(item.Value.CLPBJIOPGGC());
			}
		}
		MEKIAKGBEHF(bFPBGKGEHGH);
		return bFPBGKGEHGH;
	}

	private static PBAGCMJFFDJ JOLIGGDNECL(PBAGCMJFFDJ IMJEPJKHLDA, List<CPCHHGOFGPK.DFADGOHHMJC> NMADCNHILHG)
	{
		PBAGCMJFFDJ pBAGCMJFFDJ = new PBAGCMJFFDJ(IMJEPJKHLDA.FLENMJFHPKK, IMJEPJKHLDA.APMIGDHILLE, IMJEPJKHLDA.JCCBMHOONKC, IMJEPJKHLDA.HDOBFDBCADK, null, IMJEPJKHLDA.AIHNOHMJAKL, IMJEPJKHLDA.EMJFPDEDCPB, IMJEPJKHLDA.GJNCJNCJIGG);
		pBAGCMJFFDJ.NBGJBKAKGMN = NMADCNHILHG;
		pBAGCMJFFDJ.IAAOJEJAHFN = IMJEPJKHLDA.IAAOJEJAHFN;
		pBAGCMJFFDJ.JCHAGNCBHFJ = IMJEPJKHLDA.JCHAGNCBHFJ;
		pBAGCMJFFDJ.KGFHFMONKJF = IMJEPJKHLDA.KGFHFMONKJF;
		pBAGCMJFFDJ.HAJGHKCJBOO = IMJEPJKHLDA.HAJGHKCJBOO;
		pBAGCMJFFDJ.HNCAAGMAKBM = IMJEPJKHLDA.HNCAAGMAKBM;
		pBAGCMJFFDJ.HDELJFCBLNC = IMJEPJKHLDA.HDELJFCBLNC;
		pBAGCMJFFDJ.LHDBHFGNLEJ = IMJEPJKHLDA.LHDBHFGNLEJ;
		pBAGCMJFFDJ.AGNDHMKHCAB = IMJEPJKHLDA.AGNDHMKHCAB;
		pBAGCMJFFDJ.BCANGKEJOAA = IMJEPJKHLDA.BCANGKEJOAA;
		pBAGCMJFFDJ.FEMADMMMNOC = IMJEPJKHLDA.FEMADMMMNOC;
		pBAGCMJFFDJ.DMOKPDBFEEI = IMJEPJKHLDA.DMOKPDBFEEI;
		pBAGCMJFFDJ.OICEGJEPLNB = IMJEPJKHLDA.OICEGJEPLNB;
		pBAGCMJFFDJ.POHJOGGAIMF.AddRange(IMJEPJKHLDA.POHJOGGAIMF);
		return pBAGCMJFFDJ;
	}

	public void OLDLEGJCIOM(bool NMBFAHLNFFF)
	{
		if (!(BOLJNANAMIJ == null) && BOLJNANAMIJ.activeSelf != NMBFAHLNFFF)
		{
			BOLJNANAMIJ.gameObject.SetActive(NMBFAHLNFFF);
		}
	}

	public void NBPFIJFCLBB()
	{
		foreach (CEPFGOGEGON.MCCHHLJGDBF item in MBPEOKAABPB)
		{
			item.OPBHFGMBFMC();
		}
		foreach (GameObject value in MIEHFOGGFJC.Values)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(value);
		}
		MIEHFOGGFJC.Clear();
		JPHMHEPKPMG.Clear();
		CCEKCPFPAPC.Clear();
		ONNNJLAIGJN = null;
	}

	public JMONJFCHFJH PALIDJMBLNP(OFPKOLFGBEM EPCAPMFKLCA = OFPKOLFGBEM.ALL_NORMAL_UI)
	{
		NJAHFIIIBEB.BFPBGKGEHGH bFPBGKGEHGH = NJAHFIIIBEB.BFPBGKGEHGH.NHCPLHNBHBC(PCEGKJEEPBI, null, null);
		foreach (KeyValuePair<OFPKOLFGBEM, CEPFGOGEGON> item in PPKLHEAMALN)
		{
			if ((EPCAPMFKLCA & item.Key) != 0)
			{
				bFPBGKGEHGH.CNBIGEOONOG(item.Value.PALIDJMBLNP());
			}
		}
		MEKIAKGBEHF(bFPBGKGEHGH);
		return bFPBGKGEHGH;
	}

	private void DDKLKIFLBFJ(List<PGCEMCDNEJI> EDDGJOJDLPA, Action LBAIOLLNDDK)
	{
		KGHLJGIMPBI kGHLJGIMPBI = new KGHLJGIMPBI();
		kGHLJGIMPBI.costumeDropList = EDDGJOJDLPA;
		kGHLJGIMPBI.onFinish = LBAIOLLNDDK;
		if (kGHLJGIMPBI.costumeDropList.Count > 0)
		{
			OCMCKGGGPKM oCMCKGGGPKM = new OCMCKGGGPKM();
			oCMCKGGGPKM.CS_0024_003C_003E8__locals1 = kGHLJGIMPBI;
			oCMCKGGGPKM.index = 0;
			oCMCKGGGPKM.JBBJJHPIOHP();
		}
		else
		{
			kGHLJGIMPBI.onFinish?.Invoke();
		}
	}

	public CEPFGOGEGON.MCCHHLJGDBF LLBFHOCCPKL(OFPKOLFGBEM EPCAPMFKLCA = OFPKOLFGBEM.Default)
	{
		CEPFGOGEGON.MCCHHLJGDBF result = null;
		if (PPKLHEAMALN.TryGetValue(EPCAPMFKLCA, out var value))
		{
			result = value.LLBFHOCCPKL();
		}
		return result;
	}

	public JMONJFCHFJH DHNPNKKOGKK(LODPNJFOIBN GLNJNOOOMHP, object LCHDHKPOFMB = null, uint LLJIFEFPMKN = 0u, OFPKOLFGBEM EPCAPMFKLCA = OFPKOLFGBEM.Default, Action LBMGENDDBAI = null, bool HNIPIOMFCEA = false)
	{
		return MOEEIJKEIHH((int)GLNJNOOOMHP, LCHDHKPOFMB, LLJIFEFPMKN, EPCAPMFKLCA, KOIOGLNOFPH: false, CEHPAIFMFEJ: false, LBMGENDDBAI, DJENJBHGKFH: true, null, HNIPIOMFCEA);
	}

	private void KHJLPKEOFDI()
	{
		PNMHKIMAJAC(LODPNJFOIBN.MessageBox1, "UICommonFramework/ComDialogV2", typeof(CEPFGOGEGON.FOLBOJEEELJ));
		PNMHKIMAJAC(LODPNJFOIBN.ChangeSceneLoadingPanel, "Loading/LoadingCanvas", typeof(HCNBODGFOBE));
		PNMHKIMAJAC(LODPNJFOIBN.UIConnectingMaskPanel, "UICommonFramework/UIConnectingMaskPanel", typeof(LJDBOMJPCIM));
		PNMHKIMAJAC(LODPNJFOIBN.UIComNetworkWaitDialog, "UICommonFramework/ComNetworkWaitDialog", typeof(PPLNOMKDPPC));
		PNMHKIMAJAC(LODPNJFOIBN.UIComWaitDialog, "UICommonFramework/ComNetworkWaitDialog", typeof(KPMJGHFJEJD));
		PNMHKIMAJAC(LODPNJFOIBN.ChangeDarkSceneLoadingPanel, "Darkzone/DarkzoneLoadingPanel", typeof(JOLMPEGBKNN));
		PNMHKIMAJAC(LODPNJFOIBN.UIUpdatePanel, "UICommonFramework/UIUpdatePanelV2", typeof(LBCCEJJHPBL));
		PNMHKIMAJAC(LODPNJFOIBN.VoiceDownloadDialog, "UICommonFramework/VoiceDownloadDialog", typeof(OHEBCOCDCAG));
		PNMHKIMAJAC(LODPNJFOIBN.UIGameCommandDialog, "GameCommand/GameCommandDialog", typeof(AGGIKDFMEOO));
		PNMHKIMAJAC(LODPNJFOIBN.UIBattleEvacuateDialog, "Guide/GuideBaseDialog", typeof(GMCKDBIAKFP));
		PNMHKIMAJAC(LODPNJFOIBN.UISystemTutorialDialog, "Guide/GuideBaseDialog", typeof(ECKABBNBPNG));
		PNMHKIMAJAC(LODPNJFOIBN.UIBattleTutorialDialog, "Guide/GuideBaseDialog", typeof(GCIAFBBNHAA));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkZoneTutorialDialog, "Guide/GuideBaseDialog", typeof(DLKPJOLEHHC));
		PNMHKIMAJAC(LODPNJFOIBN.UIMonopolyGMSelectMapPanel, "GameCommand/ActivityTourGMSelectMapPanel", typeof(JNMMALADLIH));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneGameTurntableDialog, "DarkzoneGame/DarkzoneGameTurntableDialog", typeof(ONBOHMLBPHH));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneGameCircuitDialog, "DarkzoneGame/DarkzoneGameCircuitDialog", typeof(JDHHCELDMPG));
		PNMHKIMAJAC(LODPNJFOIBN.UIShootChrEnterPanel, "ActivityMiniGame/Shoot/ShootChrEnterPanel", typeof(JOOBMNDLHCF));
		PNMHKIMAJAC(LODPNJFOIBN.UIShootPauseDialog, "ActivityMiniGame/Shoot/ShootPauseDialog", typeof(OMAMFLNNOIC));
		PNMHKIMAJAC(LODPNJFOIBN.UIStspShootPauseDialog, "ActivityMiniGame/Shoot/ShootPauseDialog", typeof(MPCPKPIKNEN));
		PNMHKIMAJAC(LODPNJFOIBN.UIShootSettingmentDialog, "ActivityMiniGame/Shoot/ShootSettingmentDialog", typeof(NAKAOEMNFJE));
		PNMHKIMAJAC(LODPNJFOIBN.UIStspShootSettingmentDialog, "ActivityMiniGame/Shoot/ShootSettingmentDialog", typeof(HDPCJJLFPPJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIStspShootSettingmentWinDialog, "ActivityMiniGame/Shoot/ShootWinDialog", typeof(HDPCJJLFPPJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIShootBuffSelDialog, "ActivityMiniGame/Shoot/ShootBuffSelDialog", typeof(JCOAOKNLNEM));
		PNMHKIMAJAC(LODPNJFOIBN.UIStspShootBuffSelDialog, "ActivityMiniGame/Shoot/ShootBuffSelDialog", typeof(JDOOJIOFLMO));
		PNMHKIMAJAC(LODPNJFOIBN.UIShootMainPanel, "ActivityMiniGame/Shoot/ShootMainPanel", typeof(EHBHELEBFKF));
		PNMHKIMAJAC(LODPNJFOIBN.UILevelSelectPanel, "LevelSelect/UILevelSelectPanel", typeof(FINCFONKAEP));
		PNMHKIMAJAC(LODPNJFOIBN.BattleSettingPanel, "Combat/BattleSettingPanelV2", typeof(FBNCONGEAON));
		PNMHKIMAJAC(LODPNJFOIBN.UICombatMainPanel, "Combat/CombatMainPanelV2", typeof(IMACBEIAMOK));
		PNMHKIMAJAC(LODPNJFOIBN.UIOrderSLGSelectPanel, "Combat/other/UIOrderSLGSelectPanel", typeof(IHFAKGOKKJE));
		PNMHKIMAJAC(LODPNJFOIBN.CustomSimCombatPanel, "Combat/other/BattleSimPanel", typeof(GMNLKILCLCG));
		PNMHKIMAJAC(LODPNJFOIBN.UIBattleWinShowPanel, "Combat/Settlement/ComBatWinShowDialogV2", typeof(DNNCMMFKHNC));
		PNMHKIMAJAC(LODPNJFOIBN.UIBattleDefeatPanel, "Combat/Settlement/CombatDefeatSettlementPanel", typeof(AEGHHLFOEFN));
		PNMHKIMAJAC(LODPNJFOIBN.UIBattleDarkZoneSettlementPanel, "Darkzone/DarkzoneCombatResultDialog", typeof(MALOPBMFCNF));
		PNMHKIMAJAC(LODPNJFOIBN.UICombatMythicInformationPanel, "SimCombat/SimCombatMythicDialogV2", typeof(FKCBDPELPPO));
		PNMHKIMAJAC(LODPNJFOIBN.UIEmbattlePanel, "Combat/EmbattlePanel", typeof(KCNALCBOMGF));
		PNMHKIMAJAC(LODPNJFOIBN.UIOfflineEmbattlePanelNew, "Combat/OfflineEmbattlePanel", typeof(BABLHINEDMD));
		PNMHKIMAJAC(LODPNJFOIBN.UIEnemyCampInfoPanel, "Combat/CombatEnemyCampInfoDialogV2", typeof(BMILEENNJDD));
		PNMHKIMAJAC(LODPNJFOIBN.UINewEnemyShowPanel, "Combat/NewEnemyShowPanelV2", typeof(CEALONIEDHP));
		PNMHKIMAJAC(LODPNJFOIBN.UINewBossShowPanel, "Combat/NewBossShowPanel", typeof(OLPADJELEKN));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkZoneEmbattlePanel, "Darkzone/DarkzoneEmbattlePanel", typeof(NIJIEGFJAKH));
		PNMHKIMAJAC(LODPNJFOIBN.SupplyConfigPanel, "Supply/SupplyBoxDialog", typeof(COGGGBLEAJK));
		PNMHKIMAJAC(LODPNJFOIBN.SupplyDialogPanel, "Supply/SupplyBoxBuyDialog", typeof(NDONIDAKCBO));
		PNMHKIMAJAC(LODPNJFOIBN.UIPVPCombatDefeat, "Combat/Settlement/SettlementPVPDefeatDialog", typeof(ACJGKCJNEKJ));
		PNMHKIMAJAC(LODPNJFOIBN.RoleInfoCtrl, "UICommonFramework/ComChrEnemyInfoDialog", typeof(OEDHFKOHAFO));
		PNMHKIMAJAC(LODPNJFOIBN.UIEmbattleChrDialog, "UICommonFramework/ComChrChangeDialog", typeof(HIPCNHAJGAI));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneTeamPanel, "Darkzone/DarkzoneFleetPanelV2", typeof(FMDHGIFKBBP), OPAIOHOAACK.DarkZoneTeam);
		PNMHKIMAJAC(LODPNJFOIBN.UIOfflineEmbattleChrDialog, "Combat/OfflineChrChangeDialog", typeof(JKIDGHKNCMH));
		PNMHKIMAJAC(LODPNJFOIBN.UIWatermarkPanel, "Watermark/UIWatermarkPanel", typeof(FOIKPMGIBBM));
		PNMHKIMAJAC(LODPNJFOIBN.UIDZBuffCtrlPanel, "Combat/CombatEventBuffDialog", typeof(NGDKGHIMMEN));
		PNMHKIMAJAC(LODPNJFOIBN.UIAutoLevelTestPanel, "LevelSelect/UIAutoLevelTestPanel", typeof(IAOCHJDBKLN));
		PNMHKIMAJAC(LODPNJFOIBN.UITestDebugLogPanel, "LevelSelect/UITestDebugLogPanel", typeof(OKJAEEFKANL));
		PNMHKIMAJAC(LODPNJFOIBN.UISkillEdit, "LevelSelect/UISkillEdit", typeof(LFHMJIMFMLG));
		PNMHKIMAJAC(LODPNJFOIBN.UIAddBuff, "LevelSelect/UIAddBuff", typeof(BCMKGLHLGKM));
		PNMHKIMAJAC(LODPNJFOIBN.UICutScenePanel, "CutSceneShow/UICutScenePanel", typeof(PKDJLAAFEDP));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneAirPanel, "Combat/CombatDarkzoneAirValueDialog", typeof(AEJMPMJOIMH));
		PNMHKIMAJAC(LODPNJFOIBN.ComBatPVPAutoDialog, "Combat/ComBatPVPAutoDialog", typeof(KHGMBJADFOE));
		PNMHKIMAJAC(LODPNJFOIBN.UIVideoTestPanel, "Video/VideoTestPanel", typeof(OPNBIJLJGEH));
		PNMHKIMAJAC(LODPNJFOIBN.UIGetClientVersionPanel, "GM/GetClientVersionPanel", typeof(KAACEHOBENE));
		PNMHKIMAJAC(LODPNJFOIBN.BossSkillInfoShowPanel, "Combat/CombatBossDialog", typeof(LOBBGMMAPGM));
		PNMHKIMAJAC(LODPNJFOIBN.MultiBossSkillInfoShowPanel, "Combat/CombatBossDialog", typeof(IHIJDPJMKLL));
		PNMHKIMAJAC(LODPNJFOIBN.UIFormationSupportPanel, "Formation/FormationSupportPanel", typeof(ACBKJEPCNPF));
		PNMHKIMAJAC(LODPNJFOIBN.UIFormationSupportTeamPanel, "Formation/FormationSupportPanel", typeof(BKHLHNIKJFN));
		PNMHKIMAJAC(LODPNJFOIBN.UIFormationSupportAdjustDialog, "Formation/FormationSupportAdjustDialog", typeof(PMNIEFFBKBI));
		PNMHKIMAJAC(LODPNJFOIBN.UICombatSupportSkillDetailDialog, "Combat/CombatSupportSkillDetailDialog", typeof(BFFHKLOFMKK));
		PNMHKIMAJAC(LODPNJFOIBN.UISettlementSupportAmmoDialog, "Combat/Settlement/SettlementSupportAmmoDialog", typeof(MIKMBBAMGJK));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueEntrancePanel, "Rogue/RogueEntrancePanel", typeof(AHODAOKKNIB));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueMainPanel, "Rogue/RoguePanel", typeof(HMFDAGDGMDB));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueTalentPanel, "Rogue/RogueTalentPanel", typeof(AGHJGDPHOJK));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueTalentDialog, "Rogue/RogueTalentDialog", typeof(DBFJFNONJNM));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueChapterPanel, "Rogue/RogueChapterPanel", typeof(FPJNGMHIONI));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueMissionDialog, "Rogue/RogueMissionDialog", typeof(FJPOLKAFHJP));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueExploreRewardDialog, "Rogue/RogueExploreRewardDialog", typeof(OAEPMLMOOOP));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueArchivesPanel, "Rogue/RogueArchivesPanel", typeof(BKBCPHOFBOC));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueArchivesInfoDialog, "Rogue/RogueArchivesInfoDialog", typeof(BJGFBMAOEJM));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueDifficultySelDialog, "Rogue/RogueDifficultySelDialog", typeof(NHBFPJODFKN));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueFleetDialog, "Rogue/RogueFleetDialog", typeof(AJBHHOJLHEN));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueSelectChipDialog, "Rogue/RogueSelectChipItem", typeof(NLGJMDHPDNC));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueGainGunDialog, "Rogue/RogueSelectAvaterItem", typeof(NNPLDPNPILP));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueMainPanelSelectChipDialog, "Rogue/RogueChipSelectDialog", typeof(NLGJMDHPDNC));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueLoadingDialog, "Rogue/RogueLoadingDialog", typeof(MKFHEECIGCB));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueOpeningConfirmDialog, "Rogue/RogueOpeningComfirmDialog", typeof(NEFMCPOBMPG));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueExploreGainDialog, "Rogue/RogueExploreBuffDialog", typeof(PAAGLMJHEPO));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueBattleGainDialog, "Rogue/CombatRogueBuffDialog", typeof(PAAGLMJHEPO));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueStoreDialog, "Rogue/RogueStoreItem", typeof(BGCAEFOEOLA));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueSupplyDialog, "Rogue/RogueStageUpItem", typeof(DEPBDILMHEC));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueOptionNodesDialog, "Rogue/RogueOptionNodesItem", typeof(JPBADHCHLPE));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueDescDialog, "BattleIndex/BattleDetailDialog", typeof(GGAJILOBEHF));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueSuitActivatedDialog, "Rogue/RogueSuitActivatedDialog", typeof(FAHNMJOFKAG));
		PNMHKIMAJAC(LODPNJFOIBN.UIArchivesCenterSkipPanel, "ArchivesCenter/ArchivesCenterSkipPanel", typeof(NMNKPDEDGCA));
		PNMHKIMAJAC(LODPNJFOIBN.UIBattleExpandBuffDialog, "Combat/CombatUniteDialog", typeof(IOBJNCDONOF));
		PNMHKIMAJAC(LODPNJFOIBN.UIBattleHardMythicBuffDialog, "SimCombatMythic/CombatMythicDialog", typeof(JDKKPKNEHOA));
		PNMHKIMAJAC(LODPNJFOIBN.UICombatMainBossTips, "Combat/CombatMainBossTips", typeof(GKIDBEMMFON));
		PNMHKIMAJAC(LODPNJFOIBN.UINewRoleShowPanel, "Combat/NewChrTryInfoDialog", typeof(BMELAKPONIL));
		PNMHKIMAJAC(LODPNJFOIBN.UIUniteChapterPanel, "Unite/UniteChapterPanel", typeof(MOMCFLFJNOP));
		PNMHKIMAJAC(LODPNJFOIBN.UIUniteBattleDetailDialog, "Unite/UniteBattleDialog", typeof(LEEFEPOKGKL));
		PNMHKIMAJAC(LODPNJFOIBN.UIUniteSkillDetailDialog, "UICommonFramework/ComUniteSkiiDialog", typeof(LKEBIBCHICJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIUniteNewSeasonDialog, "Unite/UniteNewSeasonDialog", typeof(JEAHLAHGIGK));
		PNMHKIMAJAC(LODPNJFOIBN.UIUniteDetailsDialog, "Unite/UniteDetailsDialog", typeof(CGMFPPMJIDD));
		PNMHKIMAJAC(LODPNJFOIBN.UIUniteChrDialog, "UICommonFramework/ComUniteChrDialog", typeof(FNCMCDIJKGB));
		PNMHKIMAJAC(LODPNJFOIBN.UIUniteRewardDialog, "Unite/UniteRewardDialog", typeof(IAKBGFIONNH));
		PNMHKIMAJAC(LODPNJFOIBN.UIStageProgressRewardDialog, "story/StoryChapterRewardlDialogV2", typeof(PJILJEEGLJP));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneRogueBagDialog, "DarkzoneRogue/DarkzoneRogueBagDialog", typeof(COAGEAOJPOG));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrWeaponSkinConditionCheckDialog, "Character/ChrWeaponSkinConditionCheckDialog", typeof(CCCHMHFGHGM));
		PNMHKIMAJAC(LODPNJFOIBN.UIGravityJumpEnterPanel, "ActivityMiniGame/GravityJump/GravityJumpEnterPanel", typeof(OLIENGHAMHE));
		PNMHKIMAJAC(LODPNJFOIBN.UIGravityJumpMainPanel, "ActivityMiniGame/GravityJump/GravityJumpMainPanel", typeof(KCOBGBCGLMG));
		PNMHKIMAJAC(LODPNJFOIBN.UIGravityJumpSucceedDialog, "ActivityMiniGame/GravityJump/GravityJumpSucceedDialog", typeof(NOMJOKLFMFC));
		PNMHKIMAJAC(LODPNJFOIBN.UIGravityJumpFailedDialog, "ActivityMiniGame/GravityJump/GravityJumpFailedDialog", typeof(EKIJDELBIKN));
		PNMHKIMAJAC(LODPNJFOIBN.UIGravityJumpMessageBox, "ActivityMiniGame/GravityJump/GravityJumpDoubleCheckDialog", typeof(HDOEEPHPKLJ));
		PNMHKIMAJAC(LODPNJFOIBN.UICommonReceivePanel, "UICommonFramework/ComReceiveDialogV2", typeof(ECAMLKLEOHL));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneGamePanel, "Darkzone/DarkzonePanel", typeof(DEFGEGBHMKM));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarKovGamePanel, "DarKov/DarKovPanel", typeof(GPLBBMDPNIP));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarKovEntrancePanel, "DarKov/DarKovEntranceMainPanel", typeof(NIKMKOBNCJD), OPAIOHOAACK.DarkZoneTeam);
		PNMHKIMAJAC(LODPNJFOIBN.UIDarKovSysQuestDialog, "DarKov/DarKovSysQuestDialog", typeof(NLDPBPNAPLN), OPAIOHOAACK.DarkZoneTeam);
		PNMHKIMAJAC(LODPNJFOIBN.UIDarKovTaskPanelInGame, "DarKov/DarKovTaskPanelInGame", typeof(HJFCKMPGHID));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneTalentPanel, "DarkzoneExplore/DarkzoneExploreTalentPanel", typeof(CJHOPDDFDJC));
		PNMHKIMAJAC(LODPNJFOIBN.UIControlFightChapterPanel, "ControlFight/ControlFightChapterPanel", typeof(IFDJJJADOGC));
		PNMHKIMAJAC(LODPNJFOIBN.UIControlFightScoresQuestDialog, "ControlFight/ControlFightScoresQuestDialog", typeof(LEJDCIKKILE));
		PNMHKIMAJAC(LODPNJFOIBN.UIControlFightScoresRewardlDialog, "ControlFight/ControlFightScoresRewardDialog", typeof(BGPOAOKIGIJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityThemePreheatPanel, "ActivityTheme_B/ActivityThemeBQuestPanel", typeof(AEDMANNPPBB));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityThemePreheatRewardDialog, "ActivityTheme_B/ActivityThemeBRewardDialog", typeof(MOKEBIKPENB));
		PNMHKIMAJAC(LODPNJFOIBN.DarkzoneMainOpenDoorDialog, "Darkzone/DarkzoneMainOpenDoorDialogV3", typeof(LLCGPBPNCEI));
		PNMHKIMAJAC(LODPNJFOIBN.UIControlFightEnemyInfoDialog, "ControlFight/ControlFightEnemyInfoDialog", typeof(MAINPDEKOLA));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneRogueFleetDialog, "DarkzoneRogue/DarkzoneRogueFleetDialog", typeof(PPHPAHIINHO));
		PNMHKIMAJAC(LODPNJFOIBN.UIControlFightBattleDialog, "ControlFight/ControlFightBattleDialog", typeof(IPLIKBCAFEP));
		PNMHKIMAJAC(LODPNJFOIBN.UISettlementControlFightDialog, "Combat/Settlement/SettlementControlFightDialog", typeof(IJCIMMCGKHA));
		PNMHKIMAJAC(LODPNJFOIBN.UIControlFightRaidDialog, "ControlFight/ControlFightRaidDialog", typeof(MNELBJIPADM));
		PNMHKIMAJAC(LODPNJFOIBN.UIWeeklyEnterPanel, "SimCombatWeekly/WeeklyEnterPanel", typeof(JEMHFACFAOO));
		PNMHKIMAJAC(LODPNJFOIBN.UIWeeklyStageDetailsDialog, "SimCombatWeekly/WeeklyStageDetailsDialog", typeof(MEBNPEJKMBE));
		PNMHKIMAJAC(LODPNJFOIBN.UIWeeklyUnLockDialog, "SimCombatWeekly/WeeklyUnLockDialog", typeof(MODMBFEJBCK));
		PNMHKIMAJAC(LODPNJFOIBN.UIWeeklyModeBSettlementPanel, "SimCombatWeekly/WeeklyModeBSettlementPanel", typeof(HFJKKOIMEHH));
		PNMHKIMAJAC(LODPNJFOIBN.UIWeeklyRankPromotionDialog, "SimCombatWeekly/WeeklyRankPromotionDialog", typeof(GMLOGMBCBGP));
		PNMHKIMAJAC(LODPNJFOIBN.UIWeeklyChallengeProgressDialog, "SimCombatWeekly/WeeklyChallengeProgressDialog", typeof(HIMOBAGFBCF));
		PNMHKIMAJAC(LODPNJFOIBN.UIWeeklyTeamDetailsDialog, "SimCombatWeekly/WeeklyTeamDetailsDialog", typeof(DKKFNKMCDGH));
		PNMHKIMAJAC(LODPNJFOIBN.UIWeeklyFleetPanel, "SimCombatWeekly/WeeklyFleetPanel", typeof(NBKJCGBNLKP));
		PNMHKIMAJAC(LODPNJFOIBN.UIControlFightInfiniteBattleDialog, "ControlFight/ControlFightInfiniteBattleDialog", typeof(BOMIGOGECAB));
		PNMHKIMAJAC(LODPNJFOIBN.UIStorePanelV2, "StoreExchange/StorePanelV2", typeof(PMFKKOLKOEO));
		PNMHKIMAJAC(LODPNJFOIBN.UIStorePanelV2_Clone, "StoreExchange/StorePanelV2", typeof(PMFKKOLKOEO));
		PNMHKIMAJAC(LODPNJFOIBN.UIStorePanelV2_WishList, "StoreExchange/StorePanelV2", typeof(PMFKKOLKOEO));
		PNMHKIMAJAC(LODPNJFOIBN.UIStoreConfirmPanel, "UICommonFramework/ComStoreItemBuyDialog", typeof(OEBDBPJGGLC));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityThemeBMainPanel, "ActivityTheme_B/ActivityThemeBMainPanel", typeof(JJCFFMGBEKM));
		PNMHKIMAJAC(LODPNJFOIBN.UIMailPanel, "Mail/MailPanelV2", typeof(LBGFNKDMGKE));
		PNMHKIMAJAC(LODPNJFOIBN.UIRecentActivitiePanelV2, "RecentActivitie/RecentActivitiePanelV2", typeof(IKODHEACFNJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityThemeBAchievementPanel, "ActivityTheme_B/ActivityThemeBAchievementPanel", typeof(KJENFMDMCBJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityThemeBChallengePanel, "story/ActivityTheme_B/ActivityThemeBChallengePanel", typeof(PMNLBNJDBDB));
		PNMHKIMAJAC(LODPNJFOIBN.UIComGuideDialogV2PPT, "UICommonFramework/ComGuideDialogV2", typeof(FKICILOIMDJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityStoreExchangePanel, "StoreExchange/StorePanel", typeof(DNOFCDJCLLM));
		PNMHKIMAJAC(LODPNJFOIBN.UIShootEnterPanel, "ActivityMiniGame/Shoot/ShootEnterPanel", typeof(LDDOMEKGAPC));
		PNMHKIMAJAC(LODPNJFOIBN.UIShootMainPanelV2, "ActivityMiniGame/Shoot/ShootMainPanelV2", typeof(NIPAGNIGFJF));
		PNMHKIMAJAC(LODPNJFOIBN.UIShootChrSelPanel, "ActivityMiniGame/Shoot/ShootChrSelPanel", typeof(KCAOJANCOEK));
		PNMHKIMAJAC(LODPNJFOIBN.UIShootRewardDialog, "ActivityMiniGame/Shoot/ShootRewardDialog", typeof(EMIIFABAHKL));
		PNMHKIMAJAC(LODPNJFOIBN.UIShootSkillDialog, "ActivityMiniGame/Shoot/ShootSkillDialog", typeof(POHFLGOEMJD));
		PNMHKIMAJAC(LODPNJFOIBN.UIDispatchMainPanel, "Activity/Dispatch/DispatchMainPanel", typeof(NFAEJBCIONF));
		PNMHKIMAJAC(LODPNJFOIBN.UIDispatchRewardDialog, "Activity/Dispatch/DispatchRewardDialog", typeof(CAIALJDKJNB));
		PNMHKIMAJAC(LODPNJFOIBN.UIDispatchDetailDialog, "Activity/Dispatch/DispatchDetailDialog", typeof(AJDICLBNJGB));
		PNMHKIMAJAC(LODPNJFOIBN.UIDispatchTipsDialog, "Activity/Dispatch/DispatchTipsDialog", typeof(BLCCHAGGBPD));
		PNMHKIMAJAC(LODPNJFOIBN.UIDispatchNewMissionDialog, "Activity/Dispatch/DispatchNewMissionDialog", typeof(KMADMCJKFPL));
		PNMHKIMAJAC(LODPNJFOIBN.UICombatControlFightScoreDialog, "Combat/CombatControlFightScoreDialog", typeof(NACHILFDIHE));
		PNMHKIMAJAC(LODPNJFOIBN.UIControlFightSettlementCompleteDialog, "ControlFight/ControlFightSettlementCompleteDialog", typeof(NHMMPKJIAGE));
		PNMHKIMAJAC(LODPNJFOIBN.UIWeeklyRatingDescriptionDialog, "SimCombatWeekly/WeeklyRatingDescriptionDialog", typeof(OIJOOIKLHON));
		PNMHKIMAJAC(LODPNJFOIBN.UIRepositoryPanelV3, "Repository/RepositoryPanelV4", typeof(ECKPDENBBGO));
		PNMHKIMAJAC(LODPNJFOIBN.UIRepositoryDecomposePanel, "Repository/RepositoryDecomposePanel", typeof(BBALBCGLJED));
		PNMHKIMAJAC(LODPNJFOIBN.UIComDiamondExchangeDialog, "UICommonFramework/ComDiamondExchangeDialog", typeof(LEBELIBHEEA));
		PNMHKIMAJAC(LODPNJFOIBN.UIJapanCreditConsumeDialog, "UICommonFramework/JapanCreditConsumeDialog", typeof(PILPKCJKOIJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIStoreExchangePanel, "StoreExchange/StoreExchangePanelV2", typeof(LHKFJKCFKMB));
		PNMHKIMAJAC(LODPNJFOIBN.UICommandCenterBgChangePanel, "CommandCenter/CommandCenterBgChangePanel", typeof(MCNJLOMGIPL));
		PNMHKIMAJAC(LODPNJFOIBN.UIRubyStorePanel, "Activity/RubyStore/RubyStorePanel", typeof(AJNKEGJEDCL));
		PNMHKIMAJAC(LODPNJFOIBN.UIRubyStoreRewardPreviewDialog, "Activity/RubyStore/RubyStoreRewardPreviewDialog", typeof(BLHONFCJKMJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIRubyStoreMissionDialog, "Activity/RubyStore/RubyStoreMissionDialog", typeof(PHNIJOCMAOO));
		PNMHKIMAJAC(LODPNJFOIBN.UIRubyStoreItemBuyDialog, "UICommonFramework/ComStoreItemBuyDialog", typeof(MOIMEDHDCPI));
		PNMHKIMAJAC(LODPNJFOIBN.UIRubyStoreLvUpDialog, "Activity/RubyStore/RubyStoreLvUpDialog", typeof(NDPGFBFIOND));
		PNMHKIMAJAC(LODPNJFOIBN.UIDoodleJumpEnterPanel, "ActivityMiniGame/DoodleJump/DoodleJumpEnterPanel", typeof(GEEEDMMOOMP));
		PNMHKIMAJAC(LODPNJFOIBN.UIDoodleJumpMainPanel, "ActivityMiniGame/DoodleJump/DoodleJumpMainPanel", typeof(ELMPPNNPDCE));
		PNMHKIMAJAC(LODPNJFOIBN.UIDoodleJumpDoubleCheckDialog, "ActivityMiniGame/DoodleJump/DoodleJumpDoubleCheckDialog", typeof(PEFHCJJHCEI));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrDutyDetailsDialog, "Character/ChrDutyDetailsDialog", typeof(GNAMGLNOHLH));
		PNMHKIMAJAC(LODPNJFOIBN.UIDoodleJumpSucceedDialog, "ActivityMiniGame/DoodleJump/DoodleJumpSucceedDialog", typeof(GIFILCAMAOK));
		PNMHKIMAJAC(LODPNJFOIBN.UIBattlePassPanelV3, "BattlePass/BattlePassPanelV3", typeof(LFGKGHAHCGH));
		PNMHKIMAJAC(LODPNJFOIBN.UIBattlePassLevelUpDialogV3, "BattlePass/BattlePassLevelUpDialogV3", typeof(GOKJNFDALAD));
		PNMHKIMAJAC(LODPNJFOIBN.UIBattlePassUnlockPanelV3, "BattlePass/BattlePassUnlockPanelV3", typeof(NDNENMHKGNI));
		PNMHKIMAJAC(LODPNJFOIBN.UIBattlePassBoughtDialogV3, "BattlePass/BattlePassBoughtDialogV3", typeof(HFAPCBJHDCI));
		PNMHKIMAJAC(LODPNJFOIBN.UIBattlePassReceiveDialogV3, "BattlePass/BattlePassReceiveDialogV3", typeof(AJKHDIAHLAB));
		PNMHKIMAJAC(LODPNJFOIBN.UIBattlePassRewardBoxDialog, "BattlePass/BattlePassRewardBoxDialog", typeof(EOOLFGDDDLO));
		PNMHKIMAJAC(LODPNJFOIBN.UIDormCommandCenterBgSetDialog, "Dorm/DormCommandCenterBgSetDialog", typeof(GPAFMOJAGAI));
		PNMHKIMAJAC(LODPNJFOIBN.UIMultiDefensePanel, "ActivityTheme_A/Anniversary/MultiDefense/MultiDefensePanel", typeof(PLFFEGALNMH));
		PNMHKIMAJAC(LODPNJFOIBN.UIBattleDetailDialog, "BattleIndex/BattleDetailDialog", typeof(FKBLBPKCFMH));
		PNMHKIMAJAC(LODPNJFOIBN.UISimcombatGoldUpDialog, "SimCombat/SimcombatGoldUpDialog", typeof(IHCIFLEELDB));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneModePointInfoDialog, "DarkzoneMode/DarkzoneModePointInfoDialog", typeof(OCEIINDBFIJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkZoneTaskPanelInGame, "Darkzone/DarkzoneMapQuestDialog", typeof(EBMNGICPMCH));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneQuestChapterPanel, "DarkzoneQuest/DarkzoneQuestChapterPanel", typeof(OBAOPKEAMPE));
		PNMHKIMAJAC(LODPNJFOIBN.UIAnniversaryMainPanel, "ActivityTheme_A/Anniversary/AnniversaryMainPanel", typeof(JKGBGJEHOAE));
		PNMHKIMAJAC(LODPNJFOIBN.UIRaidDialog, "Raid/RaidDialog", typeof(HDPFNLOBAJL));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildBattleRankPanel, "Guild/GuildBattleRankPanel", typeof(ECNLILNNNNO));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildBattleRankRewardDialog, "Guild/GuildBattleRankRewardDialog", typeof(LHNHONLPCGC));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildBattleReportPanel, "Guild/GuildBattleReportPanel", typeof(APLHKNNLGNE));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildBattleScorelRewardDialog, "Guild/GuildBattleScorelRewardDialog", typeof(BPFMJDGHJBG));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildFleetPanel, "Guild/GuildFleetPanel", typeof(MIKDLBJGEEO));
		PNMHKIMAJAC(LODPNJFOIBN.UIFriendAssistChrDialog, "Friend/FriendAssistChrDialog", typeof(HCICDJBBHHP));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildBattlePanel, "Guild/GuildBattlePanel", typeof(LOAINJPGJNI));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildQuestDialog, "Guild/GuildQuestDialog", typeof(KHMICCFIMCG));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuilSupplyPanel, "Guild/GuilSupplyPanel", typeof(IMNGIHEHLEE));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildBattleBuffDialog, "Guild/GuildBattleBuffDialog", typeof(LHEHPKCPEDB));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildEnemyDetailsDialog, "Guild/GuildEnemyDetailsDialog", typeof(EJABDAMFEDD));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuilSupplyInfoDialog, "Guild/GuilSupplyInfoDialog", typeof(CNIGFMCBOPE));
		PNMHKIMAJAC(LODPNJFOIBN.UIComRaidDialog, "UICommonFramework/ComRaidDialog", typeof(JEIEFDMFKCE));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityThemeBChapterPanel, "story/ActivityTheme_B/ActivityThemeBChapterPanel", typeof(FHDOAHMDBEJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrTalentExtraRewardDialog, "Character/ChrTalentExtraRewardDialog", typeof(KCFMHFHPMHO));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrTalentExtraRewardLevelUpDialog, "Character/ChrTalentExtraRewardLevelUpDialog", typeof(JGOMFDGNDGB));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrChallengeMainPanel, "Activity/ChrChallenge/ChrChallengeMainPanel", typeof(HPBAIAFOHFD));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrChallengeRewardDialog, "Activity/ChrChallenge/ChrChallengeRewardDialog", typeof(KPBACEGLIKD));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityThemeBPuzzleChallengePanel, "ActivityTheme_A/Anniversary/Puzzle/PuzzleChallengePanel", typeof(FEBHFDNKIDM));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityJigsawChapterPanel, "ActivityTheme_A/Anniversary/Jigsaw/JigsawChapterPanel", typeof(BNDOEBANIFF));
		PNMHKIMAJAC(LODPNJFOIBN.UIJigsawMainPanel, "ActivityTheme_A/Anniversary/Jigsaw/JigsawMainPanel", typeof(ANBMBOKMOLA));
		PNMHKIMAJAC(LODPNJFOIBN.UICommandCenterHudPanel, "CommandCenter/CommandCenterHudPanel", typeof(KJHGPPAMNBC));
		PNMHKIMAJAC(LODPNJFOIBN.UIRegressActivityMainPanel, "Activity/Regress/RegressMainPanel", typeof(KLHCBCLCFKN));
		PNMHKIMAJAC(LODPNJFOIBN.UIRegressActivityRewardDialog, "Activity/Regress/RegressActivityRewardDialog", typeof(LPLOEIMEGLI));
		PNMHKIMAJAC(LODPNJFOIBN.UIRegressQuestDialog, "Activity/Regress/RegressQuestDialog", typeof(EBHLEAMECCI));
		PNMHKIMAJAC(LODPNJFOIBN.UIRegressBpPanel, "Activity/Regress/RegressBpPanel", typeof(PKBHHGBHEAG));
		PNMHKIMAJAC(LODPNJFOIBN.UIRegressBpUnlockDialog, "Activity/Regress/RegressBpUnlockDialog", typeof(IDEEDIDOHAP));
		PNMHKIMAJAC(LODPNJFOIBN.UIRegressBpBoughtDialog, "Activity/Regress/RegressBpBoughtDialog", typeof(AJKKNKCLBMC));
		PNMHKIMAJAC(LODPNJFOIBN.UICommonRewardBoxDialog, "BattlePass/BattlePassRewardBoxDialog", typeof(LPNFGIFOKLH));
		PNMHKIMAJAC(LODPNJFOIBN.UIRegressBpLevelUpDialog, "BattlePass/BattlePassLevelUpDialogV3", typeof(LLKDNHDLCCL));
		PNMHKIMAJAC(LODPNJFOIBN.UIRegressBpReceiveDialog, "BattlePass/BattlePassReceiveDialogV3", typeof(HKIGLBNDGFE));
		PNMHKIMAJAC(LODPNJFOIBN.UISimCombatGoldPanel, "SimCombat/SimCombatComPanel", typeof(JFMGKNCEJMO));
		PNMHKIMAJAC(LODPNJFOIBN.UISimCombatGunExpPanel, "SimCombat/SimCombatComPanel", typeof(KAHOFDHEOHB));
		PNMHKIMAJAC(LODPNJFOIBN.UISimCombatWeaponExpPanel, "SimCombat/SimCombatComPanel", typeof(JIEIFOKPMFI));
		PNMHKIMAJAC(LODPNJFOIBN.UISimCombatDailyPanel, "SimCombat/SimCombatComPanel", typeof(GACPCPKJLJD));
		PNMHKIMAJAC(LODPNJFOIBN.UISimCombatWeaponModPanel, "SimCombat/SimCombatComPanel", typeof(CLCMDPANLNB));
		PNMHKIMAJAC(LODPNJFOIBN.UISimCombatTutorialEntrancePanelV2, "SimCombatTutoria/SimCombatTutorialEntrancePanelV2", typeof(NPFEJCIHPOF));
		PNMHKIMAJAC(LODPNJFOIBN.UISimCombatTeachingChapterPanel, "SimCombatTutoria/SimCombatTeachingChapterPanel", typeof(AJMGKKDEIEK));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuidePPTDialog, "Guide/GuidePPTDialog", typeof(MAPECGHPGPA));
		PNMHKIMAJAC(LODPNJFOIBN.UIJigsawSettlementDialog, "ActivityTheme_A/Anniversary/Jigsaw/JigsawSettlementDialog", typeof(GCDJNDKDGIP));
		PNMHKIMAJAC(LODPNJFOIBN.UIRepositoryWeaponPartsSearchDialog, "Repository/RepositoryWeaponPartsSearchDialog", typeof(GGEAMKCJDEH));
		PNMHKIMAJAC(LODPNJFOIBN.UIRepositoryWeaponPartsLockingPanel, "Repository/RepositoryWeaponPartsLockingPanel", typeof(MCNGGOMMDLO));
		PNMHKIMAJAC(LODPNJFOIBN.UIRepositoryUnlockWeaponPartsDialog, "Repository/RepositoryUnlockWeaponPartsDialog", typeof(KNAGGAJEDNP));
		PNMHKIMAJAC(LODPNJFOIBN.UISimCombatTutorialRewardDialog, "SimCombatTutoria/SimCombatTutorialRewardDialog", typeof(EOCAMAHCPEE));
		PNMHKIMAJAC(LODPNJFOIBN.UISimCombatTeachingChapterRewardDialog, "SimCombatTutoria/SimCombatTeachingChapterRewardDialog", typeof(ODLFNIFIHBI));
		PNMHKIMAJAC(LODPNJFOIBN.UIRepositoryWeaponPartsNameDialog, "Repository/RepositoryWeaponPartsNameDialog", typeof(IGGAAMLIHPE));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuidingActivityExplainDialog, "Activity/Guiding/GuidingActivityExplainDialog", typeof(APLJHNPOLOP));
		PNMHKIMAJAC(LODPNJFOIBN.UICommanderInfoPanel, "CommanderInfo/CommanderInfoPanelV4", typeof(OOKFJGMHLJB));
		PNMHKIMAJAC(LODPNJFOIBN.UICommanderInfoDialog, "CommanderInfo/CommanderInfoCardDialogV2", typeof(BEOOOJEHFDD));
		PNMHKIMAJAC(LODPNJFOIBN.UICommonSelfModifyPanel, "CommanderInfo/CommanderNameSelfModifyDialogV2", typeof(PIHFLPPAFDM));
		PNMHKIMAJAC(LODPNJFOIBN.UICommonSignModifyPanel, "CommanderInfo/CommanderSignModifyDialogV2", typeof(JKKBMDDFBFH));
		PNMHKIMAJAC(LODPNJFOIBN.UICommanderExchangeDialog, "CommanderInfo/CommanderExchangeDialog", typeof(AJNNPIACJOM));
		PNMHKIMAJAC(LODPNJFOIBN.UICommonMedalModifyPanel, "CommanderInfo/CommanderBadgeDialogV2", typeof(FPHIBFOFFFH));
		PNMHKIMAJAC(LODPNJFOIBN.UICommonAvatarModifyPanel, "CommanderInfo/CommanderAvatarModifyDialogV2", typeof(FMOJNKEKDHD));
		PNMHKIMAJAC(LODPNJFOIBN.UICommonReputationModifyPanel, "CommanderInfo/CommanderReputationTitleDialogV2", typeof(BOMJICLFGNB));
		PNMHKIMAJAC(LODPNJFOIBN.UIGunTalentAssemblyPanel, "Character/ChrTalentSetPanelV3", typeof(KEDDNGKIAEA));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrRecommendDialog, "Character/ChrRecommendDialog", typeof(AMDEFBFAKCJ));
		PNMHKIMAJAC(LODPNJFOIBN.UINewTaskPanel, "DailyQuest/NewTaskPanel", typeof(GIFJOMLDKML));
		PNMHKIMAJAC(LODPNJFOIBN.UINewTaskSeeDialog, "DailyQuest/NewTaskDialog", typeof(DEACMMPCGKG));
		PNMHKIMAJAC(LODPNJFOIBN.UINewTaskNewStageDialog, "DailyQuest/NewTaskNewStageDialog", typeof(OOHJODODJKO));
		PNMHKIMAJAC(LODPNJFOIBN.UINewTaskRewardDialog, "DailyQuest/NewTaskRewardDialog", typeof(PEIBMFNFEPJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIComHyperlinkDialog, "UICommonFramework/ComHyperlinkDialog", typeof(MNNIEEPKAOI));
		PNMHKIMAJAC(LODPNJFOIBN.UICheckInDialog, "CheckIn/CheckInDialog", typeof(MHALDDKLGCN));
		PNMHKIMAJAC(LODPNJFOIBN.UIGachaProbabilityDetailsDialog, "Gashapon/GashaponProbabilityDetailsDialogV2", typeof(IFFGDGAAJAD));
		PNMHKIMAJAC(LODPNJFOIBN.UIGachaMainPanel, "Gashapon/GashaponMainPanelV2", typeof(MGIHJPLMNAG));
		PNMHKIMAJAC(LODPNJFOIBN.UIGachaOptionalDialog, "Gashapon/GashaponChrSelDialog", typeof(AJDELMEKJPK));
		PNMHKIMAJAC(LODPNJFOIBN.UIGachaSkipPanel, "Gashapon/GashaponSkipPanelV2", typeof(GMGBEMGBALK));
		PNMHKIMAJAC(LODPNJFOIBN.UIGachaResultPanel, "Gashapon/GashaponResultPanel", typeof(MMLBDFBPCML));
		PNMHKIMAJAC(LODPNJFOIBN.UICommonGetGunPanel, "Gashapon/GashaponChrWeaponDisplayPanel", typeof(AFLGNMIKNBO));
		PNMHKIMAJAC(LODPNJFOIBN.UIGachaDialogPanel, "Gashapon/GashaponDialoguePanel", typeof(OFEGJINKBAE));
		PNMHKIMAJAC(LODPNJFOIBN.UISimCombatWeaponModWishDialog, "SimCombat/SimCombatWeaponPartDropDialog", typeof(ELJFJDNHIBO));
		PNMHKIMAJAC(LODPNJFOIBN.UISimCombatWeaponModWishRaidDialog, "SimCombat/SimCombatWeaponPartRaidDialog", typeof(JOBONANLNCL));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzonePlayerInfoDialog, "DarkzoneAchievement/DarkzonePlayerInfoDialog", typeof(LNEGCDEMMDF));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneRecordInfoDialog, "DarkzoneAchievement/DarkzoneRecordInfoDialog", typeof(KOCNPCCLDCH));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneAchievementInfoDialog, "DarkzoneAchievement/DarkzoneAchievementInfoDialog", typeof(OLNOBAOGIJO));
		PNMHKIMAJAC(LODPNJFOIBN.UIComItemDetailsPanelV2, "UICommonFramework/ComItemDetailsPanelV2", typeof(GJIKMILPNOH));
		PNMHKIMAJAC(LODPNJFOIBN.UIAmoWishPanel, "Activity/AmoWish/AmoWishPanel", typeof(OGLLKLOAFMN));
		PNMHKIMAJAC(LODPNJFOIBN.UIAmoWishClukayPanel, "Activity/AmoWish/Clukay/AmoWishClukayPanel", typeof(OGLLKLOAFMN));
		PNMHKIMAJAC(LODPNJFOIBN.UIArchivesCenterEnterPanelV2, "ArchivesCenter/ArchivesCenterEnterPanelV2", typeof(HDIBBKJCIEN));
		PNMHKIMAJAC(LODPNJFOIBN.UIArchivesCenterChrEnterPanelV2, "ArchivesCenter/ArchivesCenterChrEnterPanelV2", typeof(KCNDLHJAPDN));
		PNMHKIMAJAC(LODPNJFOIBN.UIArchivesCenterChrPanelV2, "ArchivesCenter/ArchivesCenterChrPanelV2", typeof(CIAABPGHFNA));
		PNMHKIMAJAC(LODPNJFOIBN.UIArchivesCenterChrPlotPanelV2, "ArchivesCenter/ArchivesCenterChrPlotPanelV2", typeof(AHKLPKIOPBG));
		PNMHKIMAJAC(LODPNJFOIBN.UIArchivesCenterChrRecordSelectDialog, "ArchivesCenter/ArchivesCenterChrRecordSelectDialog", typeof(CCNMGAGPGFL));
		PNMHKIMAJAC(LODPNJFOIBN.UIArchivesCenterChrRecordDialog, "ArchivesCenter/ArchivesCenterChrRecordDialog", typeof(LHGIBIHABJE));
		PNMHKIMAJAC(LODPNJFOIBN.UIArchivesCenterAtlasPanelV2, "ArchivesCenter/ArchivesCenterAtlasPanelV2", typeof(DKNEIEAHIOC));
		PNMHKIMAJAC(LODPNJFOIBN.UIArchivesCenterRecordEnterPanelV2, "ArchivesCenter/ArchivesCenterRecordEnterPanelV2", typeof(BHKIANKFBAJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIArchivesCenterRecordPanelV2, "ArchivesCenter/ArchivesCenterRecordPanelV2", typeof(COHLCIMIGOK));
		PNMHKIMAJAC(LODPNJFOIBN.UIArchivesCenterRecordAudioDialog, "ArchivesCenter/ArchivesCenterRecordAudioDialog", typeof(KDEGMHIDKDH));
		PNMHKIMAJAC(LODPNJFOIBN.UIArchivesCenterRecordPaperDialog, "ArchivesCenter/ArchivesCenterRecordPaperDialog", typeof(EAGFNNILEJA));
		PNMHKIMAJAC(LODPNJFOIBN.UIArchivesCenterRecordVideoDialog, "ArchivesCenter/ArchivesCenterRecordVideoDialog", typeof(GEBFFDPOOFG));
		PNMHKIMAJAC(LODPNJFOIBN.UIArchivesCenterRecordElectronDialog, "ArchivesCenter/ArchivesCenterRecordElectronDialog", typeof(ABMPGJFFEIL));
		PNMHKIMAJAC(LODPNJFOIBN.UIArchivesCenterPanelV2, "ArchivesCenter/ArchivesCenterPanelV2", typeof(IBDDBJJEIIN));
		PNMHKIMAJAC(LODPNJFOIBN.UIArchivesCenterCGPanelV2, "ArchivesCenter/ArchivesCenterCGPanelV2", typeof(JFCMJBCMPNJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIArchivesCenterCGDialog, "ArchivesCenter/ArchivesCenterCGDialog", typeof(LDAMLCINFBG));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivitySevenQuestPanel, "Activity/SevenQuest/SevenQuestPanel", typeof(IHLOHLNFGJO));
		PNMHKIMAJAC(LODPNJFOIBN.UIDormMainPanelV2, "Dorm/DormMainPanelV2", typeof(POKADJOEFBK), OPAIOHOAACK.Lounge);
		PNMHKIMAJAC(LODPNJFOIBN.UIDormVisualHPanel, "Dorm/DormVisualHPanel", typeof(OIDJNIDKJKN));
		PNMHKIMAJAC(LODPNJFOIBN.UIDormVisualVPanel, "Dorm/DormVisualVPanel", typeof(MHFEEMOGEKE));
		PNMHKIMAJAC(LODPNJFOIBN.UIDormChrChangePanel, "Dorm/DormChrChangePanel", typeof(LJOIDANIIJI));
		PNMHKIMAJAC(LODPNJFOIBN.UIDormChrBehaviourPanel, "Dorm/DormChrBehaviourPanel", typeof(KGMGKFMCMHC));
		PNMHKIMAJAC(LODPNJFOIBN.UIDormChrBehaviourBuyDialog, "Dorm/DormChrBehaviourBuyDialog", typeof(FNFACGEOEOH));
		PNMHKIMAJAC(LODPNJFOIBN.UIDormSkinChangePanel, "Dorm/DormSkinChangePanel", typeof(GEKNBHNLPFP), OPAIOHOAACK.Lounge);
		PNMHKIMAJAC(LODPNJFOIBN.UIDormArchivesCenterSelectPanel, "Dorm/DormArchivesCenterSelectPanel", typeof(DGIFGBBOIAA));
		PNMHKIMAJAC(LODPNJFOIBN.UISettlementStatisticsDialog, "Combat/Settlement/SettlementStatisticsDialog", typeof(CHCOKJOHHDB));
		PNMHKIMAJAC(LODPNJFOIBN.UITreasureFlopPanel, "Activity/Treasure/TreasureFlopPanel", typeof(DKJMJIOECON));
		PNMHKIMAJAC(LODPNJFOIBN.UITreasureFlopRewardPreviewDialog, "Activity/Treasure/TreasureFlopRewardPreviewDialog", typeof(IGLEJFNFCJF));
		PNMHKIMAJAC(LODPNJFOIBN.UITreasureMissionDialog, "Activity/Treasure/TreasureMissionDialog", typeof(INMAHJLADAD));
		PNMHKIMAJAC(LODPNJFOIBN.UITreasureBpPanel, "Activity/Treasure/TreasureBpPanel", typeof(LCOOMCLBHIH));
		PNMHKIMAJAC(LODPNJFOIBN.UIDzCommandGMDIalog, "GameCommand/DzCommandDIalog", typeof(MJFODHOIJII));
		PNMHKIMAJAC(LODPNJFOIBN.UIStoryChapterPanel, "story/StoryChapterPanel", typeof(JEFIKHAHELD));
		PNMHKIMAJAC(LODPNJFOIBN.UIStoryChapterRewardlDialogV2, "story/StoryChapterRewardlDialogV2", typeof(EKEONNFCJEC));
		PNMHKIMAJAC(LODPNJFOIBN.UIBattleIndexPanel, "BattleIndex/BattleIndexPanelV2", typeof(FNIENPFMBKI));
		PNMHKIMAJAC(LODPNJFOIBN.UINewChapterShowDialog, "BattleIndex/NewChapterShowDialog", typeof(PCCMLONPOEH));
		PNMHKIMAJAC(LODPNJFOIBN.UIWeeklySettlementPanel, "SimCombatWeekly/WeeklySettlementPanel", typeof(EKBLAAFDJOC));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityStorePanel, "Activity/Store/ActivityStorePanel", typeof(LIMGFPGJJEF));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityStoreOptionalGiftDialog, "Activity/Store/ActivityStoreOptionalGiftDialog", typeof(JDCPIKIOHNO));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityStoreRecordDialog, "Activity/Store/ActivityStoreOpenDialog", typeof(PLEAIIIFJCI));
		PNMHKIMAJAC(LODPNJFOIBN.UIDormEnterPanel, "Dorm/DormEnterPanel", typeof(GCGEBEBOFBJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIDormVowRewardDialog, "Dorm/DormVowRewardDialog", typeof(HLLAFPEEGNJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIDormVowFinishDialog, "Dorm/DormVowFinishDialog", typeof(IBKHLINPKHA));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrWeaponBreakWindowDialog, "Character/ChrWeaponBreakWindowDialog", typeof(BMBFDHLALDN));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrWeaponPowerUpDialogV3, "Character/ChrWeaponPowerUpDialogV3", typeof(MKDELEJNJJP));
		PNMHKIMAJAC(LODPNJFOIBN.UISimCombatMythicMainPanel, "SimCombatMythic/SimCombatMythicMainPanel", typeof(PBDEMMILBID));
		PNMHKIMAJAC(LODPNJFOIBN.UISimCombatMythicUnLockDialog, "SimCombatMythic/SimCombatMythicUnLockDialog", typeof(AHPLHBKGACK));
		PNMHKIMAJAC(LODPNJFOIBN.UISimCombatMythicDifficultySelectionPanel, "SimCombatMythic/SimCombatMythicDifficultySelectionPanel", typeof(HDNMAOHGAJP));
		PNMHKIMAJAC(LODPNJFOIBN.UIDormGiftPanel, "Dorm/DormGiftPanel", typeof(GEPAPMGJOHF), OPAIOHOAACK.Lounge);
		PNMHKIMAJAC(LODPNJFOIBN.UIDormGiftGetDialog, "Dorm/DormGiftGetDialog", typeof(ODELPNBHJDD));
		PNMHKIMAJAC(LODPNJFOIBN.UIDormChrLoveDemandDialog, "Dorm/DormChrLoveDemandDialog", typeof(EDJOICLLEPB));
		PNMHKIMAJAC(LODPNJFOIBN.UIDormChrRecordDialog, "Dorm/DormChrRecordDialog", typeof(OGKGHCNMOMC));
		PNMHKIMAJAC(LODPNJFOIBN.UIDormLoveRewardDialog, "Dorm/DormLoveRewardDialog", typeof(LKCLBDFEJFH));
		PNMHKIMAJAC(LODPNJFOIBN.UIDormLoveUpDialog, "Dorm/DormLoveUpDialog", typeof(OHCHOLMLOEG));
		PNMHKIMAJAC(LODPNJFOIBN.UICommandCenterPanelV4, "CommandCenter/CommandCenterPanelV4", typeof(DBAKBFIAOEF));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrWeaponLevelUpWindowDialog, "Character/ChrWeaponLevelUpWindowDialog", typeof(OKJOIMFABKP));
		PNMHKIMAJAC(LODPNJFOIBN.UITpsShootMainPanel, "ActivityMiniGame/TpsShoot/TpsShootMainPanel", typeof(JADFKFJJPEG));
		PNMHKIMAJAC(LODPNJFOIBN.UIHardChapterSelectPanel, "SimComBatHard/SimComBatHardPanel", typeof(GOOLPHGCHEM));
		PNMHKIMAJAC(LODPNJFOIBN.UIHardChapterDetailPanel, "SimComBatHard/SimComBatHardBattlePanel", typeof(CPJMPOBKCPC));
		PNMHKIMAJAC(LODPNJFOIBN.UIBatHardAnalysisDialog, "SimComBatHard/SimComBatHardAnalysisDialog", typeof(MCDCJFPOFPB));
		PNMHKIMAJAC(LODPNJFOIBN.UIChatDialog, "Chat/ChatDialog", typeof(GMNIGKNHNEF));
		PNMHKIMAJAC(LODPNJFOIBN.UIChatShareDialog, "Chat/ChatShareSelectDialog", typeof(DFLOMKNPCPD));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityDialog, "Activity/ActivityDialog", typeof(IHIFABENNDK));
		PNMHKIMAJAC(LODPNJFOIBN.UISimCombatMythicRewardDialog, "SimCombatMythic/SimCombatMythicRewardDialog", typeof(ELHJHMNFONO));
		PNMHKIMAJAC(LODPNJFOIBN.UIControlRoomMainPanel, "ControlRoom/ControlRoomMainPanel", typeof(CPGOKGFHECE));
		PNMHKIMAJAC(LODPNJFOIBN.UIControlRoomDispatchDialog, "ControlRoom/ControlRoomDispatchDialog", typeof(JECAOIAKGOH));
		PNMHKIMAJAC(LODPNJFOIBN.UIFriendPanel, "Friend/FriendPanel", typeof(IILNGKLNLFD));
		PNMHKIMAJAC(LODPNJFOIBN.UIControlRoomLvIncomeDialog, "ControlRoom/ControlRoomLvIncomeDialog", typeof(FFMKAIDCCEB));
		PNMHKIMAJAC(LODPNJFOIBN.UIUniteChallengeDialog, "Unite/UniteChallengeDialog", typeof(KGGMHPJCFFP));
		PNMHKIMAJAC(LODPNJFOIBN.UIControlRoomChrEnterPanel, "ControlRoom/ControlRoomChrEnterPanel", typeof(DKLBKDNLHCJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIControlRoomLvInfoDialog, "ControlRoom/ControlRoomLvInfoDialog", typeof(GFGIMJECEHA));
		PNMHKIMAJAC(LODPNJFOIBN.NickNamePanelV3, "NickName/NickNamePanelV3", typeof(BAOFEJCHNHM));
		PNMHKIMAJAC(LODPNJFOIBN.UICommonBirthModifyPanel, "NickName/BirthdayModifyDialogV2", typeof(MEPKHAPINJC));
		PNMHKIMAJAC(LODPNJFOIBN.UIControlRoomChrExpDialog, "ControlRoom/ControlRoomChrExpDialog", typeof(EEFCBINIDCE));
		PNMHKIMAJAC(LODPNJFOIBN.UIControlRoomLvSettlementPanel, "ControlRoom/ControlRoomLvSettlementPanel", typeof(MIHHCKEJOIN));
		PNMHKIMAJAC(LODPNJFOIBN.UIControlRoomAssessTaskDialog, "ControlRoom/ControlRoomAssessTaskDialog", typeof(MCBOFECBMHN));
		PNMHKIMAJAC(LODPNJFOIBN.UIControlRoomAssessPanel, "ControlRoom/ControlRoomAssessPanel", typeof(FBMAHOJBHKD));
		PNMHKIMAJAC(LODPNJFOIBN.UIArchivesCenterReviewDialog, "ArchivesCenter/ArchivesCenterReviewDialog", typeof(EECEJMMPAKP));
		PNMHKIMAJAC(LODPNJFOIBN.UICommandCenterMusicChangeDialog, "CommandCenter/CommandCenterMusicChangeDialog", typeof(BMEMHFFEJCG));
		PNMHKIMAJAC(LODPNJFOIBN.UIControlRoomAssessTipsDialog, "ControlRoom/ControlRoomAssessTipsDialog", typeof(KHKGLKPGKBJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIControlRoomDispatchSelectChrDialog, "ControlRoom/ControlRoomDispatchSelectChrDialog", typeof(BOMLECMDMML));
		PNMHKIMAJAC(LODPNJFOIBN.UIControlRoomDispatchSettlementPanel, "ControlRoom/ControlRoomDispatchSettlementPanel", typeof(BOFNDGHBIFK));
		PNMHKIMAJAC(LODPNJFOIBN.UIControlRoomRewardDialog, "ControlRoom/ControlRoomRewardDialog", typeof(CJBJEEDMDIE));
		PNMHKIMAJAC(LODPNJFOIBN.UIMultiAssistChrDialog, "Friend/FriendAssistChrDialog", typeof(AMENCPODOPH));
		PNMHKIMAJAC(LODPNJFOIBN.UIChooseChrDialog, "Friend/FriendAssistChrDialog", typeof(EFEAFMAHAIN));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildEditPanel, "Guild/GuildEditPanel", typeof(MPBPBEKKPII));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildJoinRecordDialog, "Guild/GuildJoinRecordDialog", typeof(BBGNBIOLJED));
		PNMHKIMAJAC(LODPNJFOIBN.UICommanderNameModifyDialogV2, "CommanderInfo/CommanderNameModifyDialogV2", typeof(JDFPMKBGFHM));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildJoinLabelChooseDialog, "Guild/GuildJoinLabelChooseDialog", typeof(OKKPDNJMLIG));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildMainPanel, "Guild/GuildMainPanel", typeof(EEFDKCKAONG));
		PNMHKIMAJAC(LODPNJFOIBN.UIDormVowLoadingDialog, "Dorm/DormVowLoadingDialog", typeof(HKLNNFFHBEK));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildLvInfoPanel, "Guild/GuildLvInfoPanel", typeof(DEDEHBKLGJM));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildMemberPanel, "Guild/GuildMemberPanel", typeof(HADBIHCNLOO));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildMemberMangeDialog, "Guild/GuildMemberMangeDialog", typeof(GFJDEFGGLKI));
		PNMHKIMAJAC(LODPNJFOIBN.UIDormAttributeDetailsDialog, "Dorm/DormAttributeDetailsDialog", typeof(KGNIPMCBBIC));
		PNMHKIMAJAC(LODPNJFOIBN.UIControlRoomResPanel, "ControlRoom/ControlRoomResPanel", typeof(PPOFDLCHHBM));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildMemberUpDialog, "Guild/GuildMemberUpDialog", typeof(EKCPCBJJFGB));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildPalyerInfoUpdatesDialog, "Guild/GuildPalyerInfoUpdatesDialog", typeof(JNHFAIHFMHM));
		PNMHKIMAJAC(LODPNJFOIBN.UIControlRoomGashaponPanel, "ControlRoom/ControlRoomGashaponPanel", typeof(GBHMDALEJDD));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildDetailEditPanel, "Guild/GuildDetailEditPanel", typeof(MJGLPENKGHA));
		PNMHKIMAJAC(LODPNJFOIBN.UIControlRoomNewPlaceTipsDialog, "ControlRoom/ControlRoomNewPlaceTipsDialog", typeof(HOJBEICOCLD));
		PNMHKIMAJAC(LODPNJFOIBN.UIControlRoomGashaponProbabilityDetailsDialog, "ControlRoom/ControlRoomGashaponProbabilityDetailsDialog", typeof(LKCCBPIDNEN));
		PNMHKIMAJAC(LODPNJFOIBN.UIWeaponShowPanel, "WeaponShow/WeaponShowPanel", typeof(HLGAMALNMCM), OPAIOHOAACK.WeaponShowRoom);
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneBuffDialog, "Darkzone/DarkzoneBuffDialog", typeof(EJFGKDFGIKP));
		PNMHKIMAJAC(LODPNJFOIBN.UICombatGuildBattleBuffDialog, "Guild/CombatGuildBattleBuffDialog", typeof(PHJGFOBFKLF));
		PNMHKIMAJAC(LODPNJFOIBN.UIWeaponShowDetailPanel, "WeaponShow/WeaponShowDetailPanel", typeof(MAJOAGHHCEK));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneAttackDialog, "Darkzone/DarkzoneAttackDialog", typeof(AHHKFKIPACM));
		PNMHKIMAJAC(LODPNJFOIBN.UITpsShootLevelListPanel, "ActivityMiniGame/TpsShoot/TpsShootLevelListPanel", typeof(FANDOJJEJKF));
		PNMHKIMAJAC(LODPNJFOIBN.UITpsShootChallengeRewardsDialog, "ActivityMiniGame/TpsShoot/TpsShootChallengeRewardsDialog", typeof(LOKCDEJAJCN));
		PNMHKIMAJAC(LODPNJFOIBN.UITpsShootSelectionPanel, "ActivityMiniGame/TpsShoot/TpsShootSelectionPanel", typeof(PFEFJLCHLEB));
		PNMHKIMAJAC(LODPNJFOIBN.UITpsShootPauseDialog, "ActivityMiniGame/TpsShoot/TpsShootPauseDialog", typeof(DOFIBALGNGI));
		PNMHKIMAJAC(LODPNJFOIBN.UITpsShootWinDialog, "ActivityMiniGame/TpsShoot/TpsShootWinDialog", typeof(KBAKMFGKHDB));
		PNMHKIMAJAC(LODPNJFOIBN.UITpsShootFailDialog, "ActivityMiniGame/TpsShoot/TpsShootFailDialog", typeof(GELIOPBHAOG));
		PNMHKIMAJAC(LODPNJFOIBN.UITpsShootTips, "ActivityMiniGame/TpsShoot/TpsShootTips", typeof(JCDCFMOLHGL));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneCarrierInteractivePanel, "Darkzone/DarkzoneCarrierInteractivePanel", typeof(KDGMGBHJMIA));
		PNMHKIMAJAC(LODPNJFOIBN.UIArchivesCenterAvgPanel, "ArchivesCenter/ArchivesCenterAvgPanel", typeof(MBJACCODOBC));
		PNMHKIMAJAC(LODPNJFOIBN.UIArchivesCenterDiaryRecordDialog, "ArchivesCenter/ArchivesCenterDiaryRecordDialog", typeof(LGLIIBOJFKO));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneMakeItemDialog, "Darkzone/DarkzoneMakeItemDialogV3", typeof(OCJHMJPHGAL));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneAgainTipsDialog, "Darkzone/DarkzoneAgainTipsDialog", typeof(DLDILAOLPAJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneEndEscortDialog, "Darkzone/DarkzoneEndEscortDialog", typeof(HEEEBOHCDPF));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneStartCollectionDialog, "Darkzone/DarkzoneStartCollectionDialog", typeof(CPBGDKEINAL));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneStartEscortDialog, "Darkzone/DarkzoneStartEscortDialog", typeof(LHLONNBDHNI));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneStartEvacuateDialog, "Darkzone/DarkzoneStartEvacuateDialog", typeof(GHGBKDHFPFG));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneRepairHealDialog, "DarkzoneRepairHeal/DarkzoneRepairHealDialog", typeof(PDKADAFHJJK));
		PNMHKIMAJAC(LODPNJFOIBN.UILoveVowSkipPanel, "Gashapon/GashaponSkipPanelV2", typeof(BKDNGODFNPK));
		PNMHKIMAJAC(LODPNJFOIBN.UIComStaminaGetDialogV2, "UICommonFramework/ComStaminaGetDialogV2", typeof(AOPBACNDFBG));
		PNMHKIMAJAC(LODPNJFOIBN.UIGashaponChrSelUpDialog, "Gashapon/GashaponChrSelUpDialog", typeof(HJOAJIFEAKM));
		PNMHKIMAJAC(LODPNJFOIBN.UIGashaponWeaponSelUpDialog, "Gashapon/GashaponWeaponSelUpDialog", typeof(JOCEBALPAIE));
		PNMHKIMAJAC(LODPNJFOIBN.UIStoreWeaponSkinSuiteBuyDialog, "StoreExchange/StoreWeaponSkinSuiteBuyDialog", typeof(CBLKCEHEMLA));
		PNMHKIMAJAC(LODPNJFOIBN.UIStoreBoughtBuyDialog, "StoreExchange/StoreBoughtBuyDialog", typeof(MNFAIDGAPKG));
		PNMHKIMAJAC(LODPNJFOIBN.UIStoreAppearanceFeaturesDialog, "StoreExchange/StoreAppearanceFeaturesDialog", typeof(CPEANGDIOIJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIStoreCreditPointBuyDialog, "StoreExchange/StoreCreditPointBuyDialog", typeof(PMJEBOGJCPO));
		PNMHKIMAJAC(LODPNJFOIBN.UIDormLoveIncreaseTipsDialog, "Dorm/DormLoveIncreaseTipsDialog", typeof(GAIGOJDJFMM));
		PNMHKIMAJAC(LODPNJFOIBN.UISummerActivityMainPanel, "ActivityTheme_A/SummerActivity/SummerActivityMainPanel", typeof(AGEJJEAHINA));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityFreeSkinPanel, "Activity/ClukaySkinQuest/ClukaySkinQuestPanel", typeof(FCOEJOLLIHD));
		PNMHKIMAJAC(LODPNJFOIBN.UIClukaySkinQuestRewardDialog, "Activity/ClukaySkinQuest/ClukaySkinQuestRewardDialog", typeof(DMMKPADHOEL));
		PNMHKIMAJAC(LODPNJFOIBN.UIGashaponOrderUpDialog, "Gashapon/GashaponSelUpDialog", typeof(FCPFJMCFCGM));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrWeaponSkinViewPanel, "Character/ChrWeaponSkinViewPanel", typeof(HJGCGGAPJOO));
		PNMHKIMAJAC(LODPNJFOIBN.UIRepositoryWeaponRandomBoxDialog, "Repository/RepositoryWeaponRandomBoxDialog", typeof(FIAHFJHOPOL));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrWeaponPanelV4, "Character/ChrWeaponPanelV4", typeof(KCDMAMEOMKH));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrWeaponChangeEquipedChrDialog, "Character/ChrWeaponChangeEquipedChrDialog", typeof(IEKPCMJLEBL));
		PNMHKIMAJAC(LODPNJFOIBN.RemouldCoreChangeGunDialog, "Character/ChrWeaponChangeEquipedChrDialog", typeof(MGEMLLJNFCM));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrSpecialEffectDialog, "Character/ChrSpecialEffectDialog", typeof(JBPLBNNOLPL));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrBlessingPanel, "ChrBlessing/Main/ChrBlessingPanel", typeof(FOLJPFNDEHN));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrBlessingEnterDialog, "ChrBlessing/Enter/ChrBlessingEnterDialog", typeof(BHFOPGECPOG));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityTourMainPanel, "ActivityTour/ActivityTourMainPanel", typeof(MJLGMIOGLNA));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityTourDifficultySelectPanel, "ActivityTour/ActivityTourDifficultySelectPanel", typeof(NPHDIEGLAEP));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityThemeTransitionPanel, "ActivityTour/ActivityThemeTransitionPanel", typeof(BIKPGNMHKIO));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityTourChrStartDialog, "ActivityTour/ActivityTourChrStartDialog", typeof(DLNDOFCAGIJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityTourRewardDialog, "ActivityTour/ActivityTourRewardDialog", typeof(HJEIKEKHIJJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityTourEventSelectDialog, "ActivityTour/ActivityTourEventSelectDialog", typeof(BMACEODELEE));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityTourWinDialog, "ActivityTour/ActivityTourWinDialog", typeof(JONAHAGGDOJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityTourUpgradationDialog, "ActivityTour/ActivityTourUpgradationDialog", typeof(CFAPOAAJIGN));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityTourStartDialog, "ActivityTour/ActivityTourStartDialog", typeof(MIFGBIOOCPD));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityTourPauseDialog, "ActivityTour/ActivityTourPauseDialog", typeof(FKJAFOHGMMO));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityTourCompareDialog, "ActivityTour/ActivityTourCompareDialog", typeof(JELACDPAJMB));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityTourSlotsDialog, "ActivityTour/ActivityTourSlotsDialog", typeof(DINLJECOCKE));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityTourFlipDialog, "ActivityTour/ActivityTourFlipDialog", typeof(GBIAHCHBMPJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityTourDispatchDialog, "ActivityTour/ActivityTourDispatchDialog", typeof(AKFJFMJMCKI));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityTourDiceDialog, "ActivityTour/ActivityTourDiceDialog", typeof(OFJIMPJPMDM));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityTourBuffDialog, "ActivityTour/ActivityTourBuffDialog", typeof(HMOCHLMHCLI));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityTourIndexDialog, "ActivityTour/ActivityTourIndexDialog", typeof(OILNACOKFFH));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityTourStoreDialog, "ActivityTour/ActivityTourStoreDialog", typeof(EFBEKJKKMOO));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityTourMissionDialog, "ActivityTour/ActivityTourMissionDialog", typeof(GEDJAGIPEID));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityTourRankDialog, "ActivityTour/ActivityTourRankDialog", typeof(NHDJDOOPPFP));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityTourLuckyRandomDialog, "ActivityTour/ActivityTourLuckyRandomDialog", typeof(KAEGFPAGOKO));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityTourMapInfoDialog, "ActivityTour/ActivityTourMapInfoDialog", typeof(KPGEPPKDMLJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityTourEndWarnTipDialog, "ActivityTour/ActivityTourEndWarnTipDialog", typeof(MKLBPMEFECH));
		PNMHKIMAJAC(LODPNJFOIBN.UIRichManCommandDialog, "GameCommand/RichManCommandDialog", typeof(AGCGBACLKOD));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneSystemPanel, "Darkzone/DarkzoneSystem", typeof(MODBHHOGHGL));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneBagPanel, "Darkzone/DarkzonePackageDialogV2", typeof(GELJBFCHAJM));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneExplorePutPanel, "DarkzoneExplore/DarkzoneExplorePutPanel", typeof(LLLCPKEEDBP));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneExploreQuestRewardDialog, "DarkzoneExplore/DarkzoneExploreQuestRewardDialog", typeof(BEBAPBKHDNM));
		PNMHKIMAJAC(LODPNJFOIBN.UIUniteExOpenDialog, "Unite/UniteExOpenDialog", typeof(IBBJMMPBFJO));
		PNMHKIMAJAC(LODPNJFOIBN.UIUniteRecordDialog, "Unite/UniteRecordDialog", typeof(KLHPEMOJBBC));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneExploreSettlementPanel, "DarkzoneExplore/DarkzoneExploreSettlementPanel", typeof(JFOJBINEEHF));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneExplorePutRewardPanel, "DarkzoneExplore/DarkzoneExplorePutRewardPanel", typeof(BFOHGCILEOI));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneExploreQuestDialog, "DarkzoneExplore/DarkzoneExploreQuestDialog", typeof(BEJPJANCHEP));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneExploreSelDifficultyDialog, "DarkzoneExplore/DarkzoneExploreSelDifficultyDialogV2", typeof(BJEBBGNLDJK));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneExploreMainPanel, "DarkzoneExplore/DarkzoneExploreMainPanel", typeof(JFIAGDEEAHJ), OPAIOHOAACK.DarkZoneTeam);
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneEthnicRewardDialog, "DarkzoneExplore/DarkzoneExploreQuestRewardDialog", typeof(KPOHNLLGKMI), OPAIOHOAACK.DarkZoneTeam);
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneEthnicScoreDialog, "DarkzoneExplore/DarkzoneExploreScoreRewardDialog", typeof(NEGABPIAAJL), OPAIOHOAACK.DarkZoneTeam);
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneEthnicQuestDialog, "DarkzoneExplore/DarkzoneExploreSpecialQuestDialog", typeof(NPANBDLKFPL), OPAIOHOAACK.DarkZoneTeam);
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneEthnicHiddenStagePanel, "DarkzoneExplore/DarkzoneExploreEggHuntMainPanel", typeof(PPJOBHMDJFL));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityThemeBMentalPanel, "ActivityTheme_B/ActivityThemeBMentalPanel", typeof(PDNAOIDPLOO));
		PNMHKIMAJAC(LODPNJFOIBN.UIPushPackageDialog, "PushPackage/PushPackageDialog", typeof(HGLDOIHLKIO));
		PNMHKIMAJAC(LODPNJFOIBN.UIStoreChrSkinDisplayPanel, "StoreExchange/StoreChrSkinDisplayPanel", typeof(CNCEALCBMHN));
		PNMHKIMAJAC(LODPNJFOIBN.UIStoreChrSkinBuyDialog, "StoreExchange/StoreChrSkinBuyDialog", typeof(DPAHFGLAJGK));
		PNMHKIMAJAC(LODPNJFOIBN.UIStoreChrSkinInfoDialog, "StoreExchange/StoreChrSkinInfoDialog", typeof(INHJMLLAADA));
		PNMHKIMAJAC(LODPNJFOIBN.UIDormChrSkinViewPanel, "Dorm/DormChrSkinViewPanel", typeof(FIMEPMDKDEH), OPAIOHOAACK.Lounge);
		PNMHKIMAJAC(LODPNJFOIBN.UICommandCenterMusicChangePanel, "CommandCenter/CommandCenterMusicChangePanel", typeof(HNMNDOCGAKI));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueMapNodeDetail, "Rogue/RogueChapterInfoItem", typeof(GGAJILOBEHF));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueSettlementPanel, "Rogue/RogueSettlementDialog", typeof(BCICAIJBOLN));
		PNMHKIMAJAC(LODPNJFOIBN.UIAnniversary1stMainPanel, "ActivityTheme_A/Anniversary1st/Anniversary1stMainPanel", typeof(NKDIOCJLJPG));
		PNMHKIMAJAC(LODPNJFOIBN.UISkinGashaponMainPanel, "SkinGashapon/SkinGashaponMainPanel", typeof(HAAAHGPJLLE));
		PNMHKIMAJAC(LODPNJFOIBN.UISkinGashaponProbabilityDetailsDialog, "SkinGashapon/SkinGashaponProbabilityDetailsDialog", typeof(DMKDKFAIFAA));
		PNMHKIMAJAC(LODPNJFOIBN.UIUserImportLetterDialog, "Activity/UserImport/UserImportLetterDialog", typeof(MIDEOLBKOKC));
		PNMHKIMAJAC(LODPNJFOIBN.UIGiftFayeQuestPanel, "Activity/GiftFaye/GiftFayeQuestPanel", typeof(PKPAMKKBCEK));
		PNMHKIMAJAC(LODPNJFOIBN.UISkinGashaponCumulativeRewardsDialog, "SkinGashapon/SkinGashaponCumulativeRewardsDialog", typeof(CLMJBACPFDB));
		PNMHKIMAJAC(LODPNJFOIBN.UISkinGashaponLoadingDialog_Springfield, "SkinGashapon/Loading/SkinGashaponLoadingDialog_Springfield", typeof(DBFFOJHDMNH));
		PNMHKIMAJAC(LODPNJFOIBN.UISkinGashaponWeaponDisplayPanel, "SkinGashapon/SkinGashaponWeaponDisplayPanel", typeof(AHDFPMDOOPN));
		PNMHKIMAJAC(LODPNJFOIBN.UIUserImportMainPanel, "Activity/UserImport/UserImportMainPanel", typeof(LAKBNJOKOPJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIUserImportRewardViewDialog, "Activity/UserImport/UserImportRewardViewDialog", typeof(JJKHAIFKHDP));
		PNMHKIMAJAC(LODPNJFOIBN.UIAnniversary1stSignInAddressDialog, "Activity/SignIn/Anniversary1st/Anniversary1stSignInAddressDialog", typeof(EJKMBGMGPAM));
		PNMHKIMAJAC(LODPNJFOIBN.UIAnniversary1stSignInAddressConfirmDialog, "Activity/SignIn/Anniversary1st/Anniversary1stSignInAddressConfirmDialog", typeof(OPONKAEHFFN));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityTourInfoReportDialog, "ActivityTour/ActivityTourInfoReportDialog", typeof(DPBKJENLJKC));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityTourBuildingPanel, "ActivityTour/ActivityTourBuildingPanel", typeof(DOGBFDPJMCF));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityTourSettlementDialog, "ActivityTour/ActivityTourSettlementDialog", typeof(LLEINJMBKBN));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityTourPlunderDialog, "ActivityTour/ActivityTourPlunderDialog", typeof(MFNPBNEKLHF));
		PNMHKIMAJAC(LODPNJFOIBN.UICandyCatchEnterPanel, "ActivityMiniGame/CandyCatch/CandyCatchEnterPanel", typeof(CBEHCCDOFCO));
		PNMHKIMAJAC(LODPNJFOIBN.UICandyCatchMainPanel, "ActivityMiniGame/CandyCatch/CandyCatchMainPanel", typeof(MJCKDKEPFML));
		PNMHKIMAJAC(LODPNJFOIBN.UICandyCatchBeginDialog, "ActivityMiniGame/CandyCatch/CandyCatchBeginDialog", typeof(HCBOENGIKCA));
		PNMHKIMAJAC(LODPNJFOIBN.UICandyCatchPauseDialog, "ActivityMiniGame/CandyCatch/CandyCatchPauseDialog", typeof(JKHDLGIFKOC));
		PNMHKIMAJAC(LODPNJFOIBN.UICandyCatchSettingmentDialog, "ActivityMiniGame/CandyCatch/CandyCatchSettingmentDialog", typeof(DEPFPHEKMCM));
		PNMHKIMAJAC(LODPNJFOIBN.UIKittyCafeMainPanel, "KittyCafe/KittyCafeMainPanel", typeof(OIKPPNALIEK), OPAIOHOAACK.ActivityKittyCafe);
		PNMHKIMAJAC(LODPNJFOIBN.UIKittyCafeHandbookDialog, "KittyCafe/KittyCafeHandbookDialog", typeof(PBGBNKHABKB));
		PNMHKIMAJAC(LODPNJFOIBN.UIKittyCafeCollectPanel, "KittyCafe/KittyCafeCollectPanel", typeof(EGOMOPIGNMJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIKittyCafePutPanel, "KittyCafe/KittyCafePutPanel", typeof(FFFBNGOPFHE));
		PNMHKIMAJAC(LODPNJFOIBN.UIKittyCafeMarketDialog, "KittyCafe/KittyCafeMarketDialog", typeof(EJLOEEOKPLN));
		PNMHKIMAJAC(LODPNJFOIBN.UIKittyCafeProsperRewardDialog, "KittyCafe/KittyCafeProsperRewardDialog", typeof(FGDCJDOBCLC));
		PNMHKIMAJAC(LODPNJFOIBN.UIKittyCafeCatGetDialog, "KittyCafe/KittyCafeCatGetDialog", typeof(NJIAKKDOEAB));
		PNMHKIMAJAC(LODPNJFOIBN.UIKittyCafe2CatGetDialog, "KittyCafe/KittyCafeCatGetDialog", typeof(CFPLOJPBFCC));
		PNMHKIMAJAC(LODPNJFOIBN.UIKittyCafeProsperUpDialog, "KittyCafe/KittyCafeProsperUpDialog", typeof(OJKBODMEJON));
		PNMHKIMAJAC(LODPNJFOIBN.UIKittyCafeMakePanel, "KittyCafe/KittyCafeMakePanel", typeof(KAMLBAFOHGG));
		PNMHKIMAJAC(LODPNJFOIBN.UIKittyCafeSelloutDialog, "KittyCafe/KittyCafeSelloutDialog", typeof(COGGCDOPKCC));
		PNMHKIMAJAC(LODPNJFOIBN.UIKittyCafeLoadingDialog, "KittyCafe/KittyCafeLoadingDialog", typeof(HIJAOODNHGA));
		PNMHKIMAJAC(LODPNJFOIBN.UIAnniversary1stWelfarePanel, "ActivityTheme_A/Anniversary1st/Anniversary1stWelfarePanel", typeof(LMJGNPFOAGK));
		PNMHKIMAJAC(LODPNJFOIBN.UIAVGPuzzleSolvingPanel, "AVG/AVGPuzzleSolvingPanel", typeof(MOBANADFIHE));
		PNMHKIMAJAC(LODPNJFOIBN.UITpsShootChallengeRankingDialog, "ActivityMiniGame/TpsShoot/TpsShootChallengeRankingDialog", typeof(JKCABFFDGJK));
		PNMHKIMAJAC(LODPNJFOIBN.UISummerActivityWelfarePanel, "ActivityTheme_A/SummerActivity/SummerActivityWelfarePanel", typeof(LNDFCONBBBG));
		PNMHKIMAJAC(LODPNJFOIBN.UIFireOutGMDialog, "GameCommand/FireOutGMDialog", typeof(EINIKPHOEPA));
		PNMHKIMAJAC(LODPNJFOIBN.UIFormationEditPanel, "Formation/FormationEditPanel", typeof(OCPEMBLAOKM));
		PNMHKIMAJAC(LODPNJFOIBN.UIFormationOverviewPanel, "Formation/FormationOverviewPanel", typeof(OIMNGHAJKLK));
		PNMHKIMAJAC(LODPNJFOIBN.UIFormationBarrackDialog, "Formation/FormationBarrackDialog", typeof(CNHKAIGGCEJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIFormationMultiSelectChrDialog, "Friend/FriendAssistChrDialog", typeof(CLNNHBLHCBD));
		PNMHKIMAJAC(LODPNJFOIBN.UIAiPresetPanel, "AI/AISettingPanel", typeof(HCDKBDPHELP));
		PNMHKIMAJAC(LODPNJFOIBN.UIAiPresetSaveDialog, "AI/AIDetailsDialog", typeof(ICIIDFLNPJO));
		PNMHKIMAJAC(LODPNJFOIBN.UIAuditionGamePanel, "ActivityMiniGame/Audition/AuditionGamePanel", typeof(EDKGAAOPDMA));
		PNMHKIMAJAC(LODPNJFOIBN.UIAuditionSettlementFCDialog, "ActivityMiniGame/Audition/AuditionSettlementFCDialog", typeof(KLMPBFPHEBK));
		PNMHKIMAJAC(LODPNJFOIBN.UIAuditionSettlementDialog, "ActivityMiniGame/Audition/AuditionSettlementDialog", typeof(LCJKBBFDBMK));
		PNMHKIMAJAC(LODPNJFOIBN.UICardFlipEnterPanel, "ActivityMiniGame/CardFlip/CardFlipEnterPanel", typeof(OJACCODMDHC));
		PNMHKIMAJAC(LODPNJFOIBN.UICardFlipMainPanel, "ActivityMiniGame/CardFlip/CardFlipMainPanel", typeof(LKJMDEKOFHD));
		PNMHKIMAJAC(LODPNJFOIBN.UICardFlipSettlementDialog, "ActivityMiniGame/CardFlip/CardFlipSettlementDialog", typeof(AAFPGDHIJEB));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrGivePanel, "Activity/ChrGive/ChrGivePanel", typeof(MIFBFDLPLFP));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrGiveRewardDialog, "Activity/ChrGive/ChrGiveRewardDialog", typeof(IGEMDDAJCOD));
		PNMHKIMAJAC(LODPNJFOIBN.UIAutumnChrGivePanel, "Activity/ChrGive/ChrGivePanel", typeof(FEHJNMGAJGE));
		PNMHKIMAJAC(LODPNJFOIBN.UIAutumnChrGiveRewardDialog, "Activity/ChrGive/ChrGiveRewardDialog", typeof(HHCMEIJLIEG));
		PNMHKIMAJAC(LODPNJFOIBN.UIAuditionMainPanel, "ActivityMiniGame/Audition/AuditionMainPanel", typeof(ONLBGCCAGPE));
		PNMHKIMAJAC(LODPNJFOIBN.UIAuditionEnterDialog, "ActivityMiniGame/Audition/AuditionEnterDialog", typeof(KNFHCLEPIGM));
		PNMHKIMAJAC(LODPNJFOIBN.UIQiuhuaMainPanel, "ActivityTheme_A/Qiuhua/QiuhuaMainPanel", typeof(CCKKINBLHBI));
		PNMHKIMAJAC(LODPNJFOIBN.UIAmoWishNYPanel, "Activity/AmoWish/NewYear/AmoWishNYPanel", typeof(CFMOEACCDGP));
		PNMHKIMAJAC(LODPNJFOIBN.UIQiuhuaPopularityDialog, "ActivityTheme_A/Qiuhua/QiuhuaPopularityDialog", typeof(FMPEKAKFPEH));
		PNMHKIMAJAC(LODPNJFOIBN.UIStoreAppearancePartChangePanel, "StoreExchange/StoreAppearancePartChangePanel", typeof(ANPJKHEHOBH));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrSkinDescriptionDialog, "Character/ChrSkinDescriptionDialog", typeof(GNHHLMOFCEC));
		PNMHKIMAJAC(LODPNJFOIBN.UIStoreAppearancePartBuyDialog, "StoreExchange/StoreAppearancePartBuyDialog", typeof(EJIIAHGEFFA));
		PNMHKIMAJAC(LODPNJFOIBN.UIHandmadeShowPanel, "Handmade/HandmadeShowPanel", typeof(KJFPIPDILKP), OPAIOHOAACK.Handmade);
		PNMHKIMAJAC(LODPNJFOIBN.UIStoreDiscountInfoDialog, "StoreExchange/StoreDiscountInfoDialog", typeof(NLPLDOMEEGK));
		PNMHKIMAJAC(LODPNJFOIBN.UIHandmadeScoreRewardDialog, "Handmade/HandmadeScoreRewardDialog", typeof(OPHHMINJGDH));
		PNMHKIMAJAC(LODPNJFOIBN.UIHandmadeHandbookPanel, "Handmade/HandmadeHandbookPanel", typeof(NKINECPCMLK), OPAIOHOAACK.Handmade);
		PNMHKIMAJAC(LODPNJFOIBN.UITargetPracticeMainPanel, "TargetPractice/TargetPracticeMainPanel", typeof(PFJFKJLKEDP));
		PNMHKIMAJAC(LODPNJFOIBN.UITargetPracticeTargetDialog, "TargetPractice/TargetPracticeTargetDialog", typeof(KBGDEBIPMNP));
		PNMHKIMAJAC(LODPNJFOIBN.UITargetPracticeRankPanel, "TargetPractice/TargetPracticeRankPanel", typeof(BDJCNPDMCME));
		PNMHKIMAJAC(LODPNJFOIBN.UICombatEXMainPanel, "CombatEX/CombatEXMainPanel", typeof(GCKHDACAGPF));
		PNMHKIMAJAC(LODPNJFOIBN.UICombatEXLevelPanel, "CombatEX/CombatEXLevelPanel", typeof(HDGINECGBFN));
		PNMHKIMAJAC(LODPNJFOIBN.UIShootRankDialog, "ActivityMiniGame/Shoot/ShootRankDialog", typeof(NFJGKHJIHGB));
		PNMHKIMAJAC(LODPNJFOIBN.UIQuestAchievementInfoDialog, "DailyQuest/QuestAchievementInfoDialog", typeof(GDCHIDDDNNN));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneTeamTipsDialog, "DarkzoneExplore/DarkzoneTeamTipsDialog", typeof(MGCAKNANADC));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrWeaponPartsPolarityPlusPanel, "Character/ChrWeaponPartsPolarityPlusPanel", typeof(BBKOAABPNCL));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrWeaponPartsPolarityPlusLimitedDialog, "Character/ChrWeaponPartsPolarityPlusLimitedDialog", typeof(CKMPNLMJNMG));
		PNMHKIMAJAC(LODPNJFOIBN.UIUniteGMDialog, "GameCommand/UniteGMDialog", typeof(DKNCFCHACPG));
		PNMHKIMAJAC(LODPNJFOIBN.UIUniteGMChooseBuffDialog, "GameCommand/UniteGMChooseBuffDialog", typeof(JADJMDBHNKC));
		PNMHKIMAJAC(LODPNJFOIBN.UICombatEXTipsDialogPlayer, "CombatEX/CombatEXTipsDialog", typeof(PKDKKIMJKCJ));
		PNMHKIMAJAC(LODPNJFOIBN.UICombatEXTipsDialogEnemy, "CombatEX/CombatEXTipsDialog", typeof(PKDKKIMJKCJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIPatternPowerUpDialog, "Pattern/PatternPowerUpDialog", typeof(LDAHJFLLHDL));
		PNMHKIMAJAC(LODPNJFOIBN.RemouldCoreMainPanel, "Pattern/PatternPanel", typeof(PDALJIJKOCI), OPAIOHOAACK.RemouldPattern);
		PNMHKIMAJAC(LODPNJFOIBN.ChangeRemouldCorePanel, "Pattern/PatternChangeDialog", typeof(NAAKOMEFBDA), OPAIOHOAACK.RemouldPattern);
		PNMHKIMAJAC(LODPNJFOIBN.RemouldCoreStrongPanel, "Pattern/PatternPowerUpPanel", typeof(HHAIAOKFMAL), OPAIOHOAACK.RemouldPattern);
		PNMHKIMAJAC(LODPNJFOIBN.UIPatternReplaceRemouldChipPanel, "Pattern/PatternReplacePanel", typeof(ANGBEEHODEE), OPAIOHOAACK.RemouldPattern);
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneItemDetailsDialog, "Darkzone/DarkzoneItemDetailsDialog", typeof(CDCPFBBPNCD));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneSpecialItemDetailsDialog, "Darkzone/DarkzoneSpecialItemDetailsDialog", typeof(CDCPFBBPNCD));
		PNMHKIMAJAC(LODPNJFOIBN.UICommanderInfoSkinChangeDialog, "CommanderInfo/CommanderInfoSkinChangeDialog", typeof(KHNDJEIKMBL));
		PNMHKIMAJAC(LODPNJFOIBN.UIWinterActivityMainPanel, "ActivityTheme_A/WinterActivity/WinterActivityMainPanel", typeof(LAMCJNCCMCH));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneExploreSpecialSettlementPanel, "DarkzoneExplore/DarkzoneExploreSpecialSettlementPanel", typeof(OIJGDINJGNE));
		PNMHKIMAJAC(LODPNJFOIBN.UIMotorcycleGameMainPanel, "ActivityMiniGame/Motorcycle/MotorcycleGameMainPanel", typeof(FMEEDCGJOEF));
		PNMHKIMAJAC(LODPNJFOIBN.UIMotorcycleGameCountdownPanel, "ActivityMiniGame/Motorcycle/MotorcycleGameCountdownPanel", typeof(IFLMODFKBGG));
		PNMHKIMAJAC(LODPNJFOIBN.UIMotorcycleLevelInfoDialog, "ActivityMiniGame/Motorcycle/MotorcycleLevelInfoDialog", typeof(KIBKCPAOLHM));
		PNMHKIMAJAC(LODPNJFOIBN.UIMotorcyclePauseDialog, "ActivityMiniGame/Motorcycle/MotorcyclePauseDialog", typeof(DHKJKNJJDAA));
		PNMHKIMAJAC(LODPNJFOIBN.UIMotorcycleSettlementDialog, "ActivityMiniGame/Motorcycle/MotorcycleSettlementDialog", typeof(GHAPNGJGHHN));
		PNMHKIMAJAC(LODPNJFOIBN.UIMotorcycleMainPanel, "ActivityMiniGame/Motorcycle/MotorcycleMainPanel", typeof(LOJAADGAMAF));
		PNMHKIMAJAC(LODPNJFOIBN.UIMotorcycleSelectionPanel, "ActivityMiniGame/Motorcycle/MotorcycleSelectionPanel", typeof(FBAILBEDNCD));
		PNMHKIMAJAC(LODPNJFOIBN.RemouldCoreMainBattlePanel, "Pattern/PatternPanel", typeof(PDALJIJKOCI));
		PNMHKIMAJAC(LODPNJFOIBN.ChangeRemouldCoreBattlePanel, "Pattern/PatternChangeDialog", typeof(NAAKOMEFBDA));
		PNMHKIMAJAC(LODPNJFOIBN.UIPatternReplaceRemouldChipBattlePanel, "Pattern/PatternReplacePanel", typeof(ANGBEEHODEE));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityPatternQuestPanel, "Activity/Pattern/ActivityPatternQuestPanel", typeof(IILCJBFLKPG));
		PNMHKIMAJAC(LODPNJFOIBN.UIArchivesCenterCGLoadingPanel, "ArchivesCenter/ArchivesCenterCGLoadingPanel", typeof(MBECKLJNLHG));
		PNMHKIMAJAC(LODPNJFOIBN.UILoadingCGDialog, "ArchivesCenter/ArchivesCenterCGDialog", typeof(DCJPJPJMPCH));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueTrendSelDialog, "Rogue/RogueTrendSelDialog", typeof(HKPECHLAJPP));
		PNMHKIMAJAC(LODPNJFOIBN.UIAuditionSettlementAPDialog, "ActivityMiniGame/Audition/AuditionSettlementAPDialog", typeof(KAHOFGEMPCC));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrDutyElementDetailsDialog, "Character/ChrDutyElementDetailsDialog", typeof(FFLPNDHANPA));
		PNMHKIMAJAC(LODPNJFOIBN.UICombatEXBuffDialog, "CombatEX/CombatEXBuffDialog", typeof(APIGJBLHGHA));
		PNMHKIMAJAC(LODPNJFOIBN.UIStoryChapterHeroDialog, "story/StoryChapterHeroDialog", typeof(DBGBILEOFDF));
		PNMHKIMAJAC(LODPNJFOIBN.UIChatPanelNew, "Chat/ChatPanel", typeof(HNMBELNODAJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIMythicGMDialog, "GameCommand/UniteGMDialog", typeof(KMGOKENJFAP));
		PNMHKIMAJAC(LODPNJFOIBN.UIMythicGMChooseBuffDialog, "GameCommand/UniteGMChooseBuffDialog", typeof(CGBEBFMGHPA));
		PNMHKIMAJAC(LODPNJFOIBN.UIWorldBossGMDialog, "GameCommand/UniteGMDialog", typeof(DMFMIAIBEPE));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildBattleGMDialog, "GameCommand/GuildBattleGMDialog", typeof(FNHLNMFDIGO));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildBattleGMChooseBuffDialog, "GameCommand/GuildBattleGMChooseBuffDialog", typeof(KABJGADAJJA));
		PNMHKIMAJAC(LODPNJFOIBN.UIBattleFoodGMPanel, "Combat/other/BattleFoodGMPanel", typeof(BBLNJOCIDED));
		PNMHKIMAJAC(LODPNJFOIBN.UIComChrInfoDialog, "ComChrInfo/ComChrInfoDialog", typeof(HDFPBJPOIEO));
		PNMHKIMAJAC(LODPNJFOIBN.UIArchivesCenterFestivalCarePanel, "ArchivesCenter/ArchivesCenterFestivalCarePanel", typeof(JKBMCJEPHLM));
		PNMHKIMAJAC(LODPNJFOIBN.UIRepositoryRemouldChipSearchDialog, "Repository/RepositoryWeaponPartsSearchDialog", typeof(OFPBGCCGJFO));
		PNMHKIMAJAC(LODPNJFOIBN.UIRepositoryRemouldChipLockingPanel, "Repository/RepositoryWeaponPartsLockingPanel", typeof(JFPDBOHKABA));
		PNMHKIMAJAC(LODPNJFOIBN.UIRepositoryUnlockRemouldChipDialog, "Repository/RepositoryUnlockWeaponPartsDialog", typeof(IJKOKPEGAGH));
		PNMHKIMAJAC(LODPNJFOIBN.UIRepositoryRemouldChipNameDialog, "Repository/RepositoryWeaponPartsNameDialog", typeof(JLHDCOALGCL));
		PNMHKIMAJAC(LODPNJFOIBN.UISimCombatMythicNewSeasonDialog, "SimCombatMythic/SimCombatMythicNewSeasonDialog", typeof(JIIFCOJOGCI));
		PNMHKIMAJAC(LODPNJFOIBN.UISimCombatMythicSeasonInfoPanel, "SimCombatMythic/SimCombatMythicSeasonInfoPanel", typeof(FKMGMJANPHK));
		PNMHKIMAJAC(LODPNJFOIBN.UISimCombatMythicRecordDialog, "SimCombatMythic/SimCombatMythicRecordDialog", typeof(GMICIGIIFDO));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrChallengeMainBPanel, "Activity/ChrChallenge/ChrChallengeMainBPanel", typeof(EJKODMLLKEP));
		PNMHKIMAJAC(LODPNJFOIBN.UIPastActivityAchievementPanel, "ActivityTheme_B/ActivityThemeBAchievementPanel", typeof(NGCHAJCANOD));
		PNMHKIMAJAC(LODPNJFOIBN.PatternSetDialog, "Pattern/PatternSetDialog", typeof(FKCGOAAFNPE));
		PNMHKIMAJAC(LODPNJFOIBN.UISkinBargainBuyDialog, "Activity/SkinBargain/SkinBargainBuyDialog", typeof(LMJHFHGMNOA));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrTalentSetDialog, "Character/ChrTalentSetDialog", typeof(EHCECGKDILH));
		PNMHKIMAJAC(LODPNJFOIBN.UISummerMainPanel, "ActivityTheme_A/Summer/SummerMainPanel", typeof(HJLNDMDBCBG));
		PNMHKIMAJAC(LODPNJFOIBN.UIAlvaMainPanel, "ActivityTheme_A/Alva/AlvaMainPanel", typeof(KODOHPNBELP));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyMainPanel, "Lobby/LobbyMainPanel", typeof(MLICAFOJDLO));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyLoadingPanel, "Lobby/LobbyLoadingPanel", typeof(HEMNFIMJION));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyCleanPanel, "Lobby/LobbyCleanPanel", typeof(CJEECKCOALA));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyPlotSelectPanel, "Lobby/LobbyPlotSelectPanel", typeof(NGNCPDILFCJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIStoreFurniturePanel, "StoreExchange/StoreFurniturePanel", typeof(GLFABKDGPCN));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyVisualHPanel, "Lobby/LobbyVisualHPanel", typeof(BPDMIBFGHPA));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbySpecialPlaceDialog, "Lobby/LobbySpecialPlaceDialog", typeof(BAJFGGFAODL));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbySkinPartChangeDialog, "Lobby/LobbySkinPartChangeDialog", typeof(KKKAJKKJJLN));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyFurnitureBuyPanel, "Lobby/LobbyFurnitureBuyPanel", typeof(JECDPFOCMEO), OPAIOHOAACK.FurnitureShow);
		PNMHKIMAJAC(LODPNJFOIBN.UIStoreFurnitureSuiteDisplayPanel, "StoreExchange/StoreFurnitureSuiteDisplayPanel", typeof(FAIBLPHNHIM));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyDualBuyDialog, "StoreExchange/StoreAppearancePartBuyDialog", typeof(KJLPDDJKENH));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyShootEnterPanel, "LobbyMiniGame/Shoot/ShootEnterPanel", typeof(HFCBOHICOCA));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyShootMainPanelV2, "LobbyMiniGame/Shoot/ShootMainPanelV2", typeof(GCPKONMPCMM));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyShootChrSelPanel, "LobbyMiniGame/Shoot/ShootChrSelPanel", typeof(HJNBEIAGBBP));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyMiniGameRewardDialog, "LobbyMiniGame/LobbyMiniGameRewardDialog", typeof(KFAMNLMJDAD));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyShootSkillDialog, "LobbyMiniGame/Shoot/ShootSkillDialog", typeof(JEIONNEJCMM));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyStspShootPauseDialog, "LobbyMiniGame/Shoot/ShootPauseDialog", typeof(BDOICJMCELA));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyStspShootBuffSelDialog, "LobbyMiniGame/Shoot/ShootBuffSelDialog", typeof(ANGLGDCALJA));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyMiniGameRankDialog, "LobbyMiniGame/LobbyMiniGameRankDialog", typeof(OJJFNMIMDBP));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyStspShootSettingmentDialog, "LobbyMiniGame/Shoot/ShootSettingmentDialog", typeof(KFADMLELLGJ));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyStspShootSettingmentWinDialog, "LobbyMiniGame/Shoot/ShootWinDialog", typeof(KFADMLELLGJ));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyLvRewardDialog, "Lobby/LobbyLvRewardDialog", typeof(CJCNOJOHFLJ));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyASMRPanel, "Lobby/LobbyASMRPanel", typeof(DPIJCOHGMNH));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyASMREndDialog, "Lobby/LobbyASMREndDialog", typeof(OOCIMPLAPDM));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyChrReplaceDialog, "Lobby/LobbyChrReplaceDialog", typeof(AKDCIPNGKGI));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyCleanCompleteDialog, "Lobby/LobbyCleanCompleteDialog", typeof(EIFCBGOJBJA));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyLvUpDialog, "Lobby/LobbyLvUpDialog", typeof(DKGFBKGAMBF));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyShootBuyDialog, "LobbyMiniGame/Shoot/ShootBuyDialog", typeof(DGDBOKJJANI));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyRosterPanel, "Lobby/LobbyRosterPanel", typeof(NANLJEHECOF));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyMiniGameEnterPanel, "LobbyMiniGame/LobbyMiniGameEnterPanel", typeof(MGMPJBGLNGL));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyCookBuffPanel, "Lobby/LobbyCookStepPanelV2", typeof(MMINMKOMMIA));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyCookLvUpPanel, "Lobby/LobbyCookLvUpPanel", typeof(ELDNCKHFKHD), OPAIOHOAACK.LobbyCookLevelUp);
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyCookLvUpDialog, "Lobby/LobbyCookLvUpDialog", typeof(IAKJMKECNFJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIComDoubleCheckDialog, "UICommonFramework/ComDoubleCheckDialog", typeof(GNNJPGNLDAG));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyDailyQuestDialog, "Lobby/LobbyDailyQuestDialog", typeof(EDODHNGHJBN));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyMiniGameBuyDialog, "LobbyMiniGame/LobbyMiniGameBuyDialog", typeof(ADDPLIPICED));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyCookCompleteDialog, "Lobby/LobbyCookCompleteDialog", typeof(MPDLFPGFOAD));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyCaffeBuffPanel, "Lobby/LobbyCafeChoosePanel", typeof(GKKOCPAFCKM));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyCafeBuffInfoDialog, "Lobby/LobbyCafeBuffInfoDialog", typeof(MCMNDPNFANL));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyCafeCompleteDialog, "Lobby/LobbyCafeCompleteDialog", typeof(KILLACJDFLF));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyCafeLvUpPanel, "Lobby/LobbyCafeLvUpPanel", typeof(GJDHBBLMBMP), OPAIOHOAACK.LobbyCafeLevelUp);
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyVowDetailDialog, "Lobby/LobbyVowDetailDialog", typeof(OFKAKBLGDFM));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyVowGainPanel, "Lobby/LobbyVowGainPanel", typeof(LPFJDGEEENO));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyEventHintDialog, "Lobby/LobbyEventHintDialog", typeof(OCKHODLCMHB));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyEventCompletedDialog, "Lobby/LobbyEventCompletedDialog", typeof(OCKDJMPAIGN));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyEventTalkDialog, "Lobby/LobbyEventTalkDialog", typeof(EHGBDMIIFFB));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyCafeLvUpDialog, "Lobby/LobbyCafeLvUpDialog", typeof(EEFPAGKGKFB));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyDoodleJumpEnterPanel, "LobbyMiniGame/DoodleJump/DoodleJumpEnterPanel", typeof(GLHFFCCMCDH));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyDoodleJumpMainPanel, "LobbyMiniGame/DoodleJump/DoodleJumpMainPanel", typeof(DGAPPOKDKFG));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyDoodleJumpDoubleCheckDialog, "LobbyMiniGame/DoodleJump/DoodleJumpDoubleCheckDialog", typeof(IDIFNFGFNNL));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyDoodleJumpSucceedDialog, "LobbyMiniGame/DoodleJump/DoodleJumpSucceedDialog", typeof(NOMPOBIPHEE));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyASMRDoubleCheckDialog, "Lobby/LobbyASMRDoubleCheckDialogV2", typeof(GEHCGJHFGJE));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyOrnamentChangeDialog, "Lobby/LobbyOrnamentChangeDialog", typeof(KGHFDNJDFGA));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyCafeBarLvUpDialog, "Lobby/LobbyCafeBarLvUpDialog", typeof(MCECKNLKMEK));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyBuffDialog, "CombatBuff/CombatBuffDialog", typeof(MOAGBBNGJNP));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyLoadingSPanel, "Lobby/LobbyLoadingSPanel", typeof(GJKELFNADJN));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyCommonReceivePanel, "Lobby/LobbyComReceiveDialog", typeof(PHGNCAAGKLK));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyMapPanel, "Lobby/Map/LobbyMapPanel", typeof(ENFOKJHHGFG));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyMusicChangePanel, "Lobby/LobbyMusicChangePanel", typeof(JBIDIDPENFF));
		PNMHKIMAJAC(LODPNJFOIBN.LobbyPhotoEditor, "Lobby/LobbyPictureCGDialog", typeof(ILJEKCDGKIH));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyPictureSelPanel, "Lobby/LobbyPictureSelPanel", typeof(EKAKAICFOGF));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyPictureEditPanel, "Lobby/LobbyPictureEditPanel", typeof(GBNGNGKDJFD));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyEditPanelV2, "Lobby/LobbyEditPanelV2", typeof(CEEHLFGIPHO));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyEditProjectManagementDialog, "Lobby/LobbyEditProjectManagementDialog", typeof(HCNHCLENAKF));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyCookSideDishDialog, "Lobby/LobbyCookSideDishDialog", typeof(KCDIOBMNOEB));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyChrEditPanelV2, "Lobby/LobbyChrEditPanelV2", typeof(POOIPNJGHHB));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyChrSelDialog, "Lobby/LobbyChrSelDialog", typeof(MIHKLAHHBPI));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyChrSelDialog_Welcome, "Lobby/LobbyChrSelDialog", typeof(BJNKMGMKGLB));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyChrDetailsDialog, "Lobby/LobbyChrDetailsDialog", typeof(MEJBOALOEGE));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyDailyQuestTip, "Lobby/LobbyDailyQuestTip", typeof(HEJLMJFNDKO));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyChrUnlockActionDialog, "Lobby/LobbyChrUnlockActionDialog", typeof(HGLEPJLHBAI));
		PNMHKIMAJAC(LODPNJFOIBN.UIAVG3DPanel_Voice, "AVG3D/AVG3DPanel_Voice", typeof(CFMGNEPEIPC));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyLookPanel, "Lobby/LobbyLookPanel", typeof(IGJNCKPALDA));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyASMRPanelV2, "Lobby/LobbyASMRPanelV2", typeof(ODNHFJHPMKD));
		PNMHKIMAJAC(LODPNJFOIBN.UIWorldBossRankPanel, "WorldBoss/WorldBossRankPanel", typeof(KBABBFHPAIF));
		PNMHKIMAJAC(LODPNJFOIBN.UIWorldBossRankRewardDialog, "WorldBoss/WorldBossRankRewardDialog", typeof(LJEHBDHFAIL));
		PNMHKIMAJAC(LODPNJFOIBN.UIWorldBossBuffDialog, "WorldBoss/WorldBossBuffDialog", typeof(PAKFFAJGOAG));
		PNMHKIMAJAC(LODPNJFOIBN.UIFormationDetailsDialog, "Formation/FormationDetailsDialog", typeof(FNCDBEGICKL));
		PNMHKIMAJAC(LODPNJFOIBN.UIAVG3DLogDialog_Voice, "AVG3D/AVG3DLogDialog_Voice", typeof(IHKEKIMEOOJ));
		PNMHKIMAJAC(LODPNJFOIBN.UISkinGashaponSelUpDialog, "SkinGashapon/SkinGashaponSelUpDialog", typeof(HCEMJPGIKFB));
		PNMHKIMAJAC(LODPNJFOIBN.UIStoreDiscountBuyDialog, "StoreExchange/StoreDiscountBuyDialog", typeof(OJGDMLOLNAN));
		PNMHKIMAJAC(LODPNJFOIBN.UIAlvaLotteryQuestDialog, "Activity/Lottery/AlvaLotteryQuestDialog", typeof(DOIHFIPGDHK));
		PNMHKIMAJAC(LODPNJFOIBN.UIAlvaLotteryTicketDialog, "Activity/Lottery/AlvaLotteryTicketDialog", typeof(CENHMHONPLK));
		PNMHKIMAJAC(LODPNJFOIBN.UIAlvaWelfarePanel, "ActivityTheme_A/Alva/AlvaWelfarePanel", typeof(GKDBHGODLOK));
		PNMHKIMAJAC(LODPNJFOIBN.UICombatBuffDialog, "CombatBuff/CombatBuffDialog", typeof(OCMHIFBHOMD));
		PNMHKIMAJAC(LODPNJFOIBN.UIDiscountCouponDialog, "DiscountCoupon/DiscountCouponDialog", typeof(HGHMECHBDHE));
		PNMHKIMAJAC(LODPNJFOIBN.UIWorldBossMainPanel, "WorldBoss/WorldBossMainPanel", typeof(AICHMEGKDNG));
		PNMHKIMAJAC(LODPNJFOIBN.UIWorldBossScoreRewardDialog, "WorldBoss/WorldBossScoreRewardDialog", typeof(NILEONDBPDO));
		PNMHKIMAJAC(LODPNJFOIBN.UIWorldBossInfoDialog, "WorldBoss/WorldBossInfoDialog", typeof(OAPDKMBDAJH));
		PNMHKIMAJAC(LODPNJFOIBN.UIWorldBossGradeRewardDialog, "WorldBoss/WorldBossGradeRewardDialog", typeof(APDCPECLNOM));
		PNMHKIMAJAC(LODPNJFOIBN.UIWorldBossRaidDialog, "WorldBoss/WorldBossRaidDialog", typeof(NLCMGMJFHNF));
		PNMHKIMAJAC(LODPNJFOIBN.UIWorldBossSupportSelectPanel, "WorldBoss/WorldBossSupportSelectPanel", typeof(HNBCPKBBJPE));
		PNMHKIMAJAC(LODPNJFOIBN.UIWorldBossSupportTipsDialog, "WorldBoss/WorldBossSupportTipsDialog", typeof(LKNAECKHDAL));
		PNMHKIMAJAC(LODPNJFOIBN.UIWorldBossSupportQuestPanel, "WorldBoss/WorldBossSupportQuestPanel", typeof(AFLBOHCJHJH));
		PNMHKIMAJAC(LODPNJFOIBN.UIWorldBossSupportRankDialog, "WorldBoss/WorldBossSupportRankDialog", typeof(KANIHMIBMMB));
		PNMHKIMAJAC(LODPNJFOIBN.UIWorldBossVoteDialog, "WorldBoss/WorldBossVoteDialog", typeof(OHDAEFOCFGE));
		PNMHKIMAJAC(LODPNJFOIBN.UIWorldBossEndPanel, "WorldBoss/WorldBossEndPanel", typeof(KKLNCCCJJBF));
		PNMHKIMAJAC(LODPNJFOIBN.UIWorldBossSupportDialog, "WorldBoss/WorldBossSupportDialog", typeof(KNNNFPJAOJI));
		PNMHKIMAJAC(LODPNJFOIBN.UIWorldBossAvgDialog, "WorldBoss/WorldBossAvgDialog", typeof(HCJOGCDMOBE));
		PNMHKIMAJAC(LODPNJFOIBN.UIWorldBossEndDialog, "WorldBoss/WorldBossEndDialog", typeof(HPMFDKIDKED));
		PNMHKIMAJAC(LODPNJFOIBN.UIWorldBossSupportShareDialog, "WorldBoss/WorldBossSupportShareDialog", typeof(FDOMMNJMGBL));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyPlotSelectDetailsDialog, "Lobby/LobbyPlotSelectDetailsDialog", typeof(CFJHFAAHOLE));
		PNMHKIMAJAC(LODPNJFOIBN.UIKittyCafeBuffDialog, "KittyCafe/KittyCafeBuffDialog", typeof(JGLCCFGCLDL));
		PNMHKIMAJAC(LODPNJFOIBN.UIKittyCafeTargetDialog, "KittyCafe/KittyCafeTargetDialog", typeof(MIJLJOLFOMF));
		PNMHKIMAJAC(LODPNJFOIBN.UIKittyCafeOperationsGuideDialog, "KittyCafe/KittyCafeOperationsGuideDialog", typeof(HBGNCNGPGDO));
		PNMHKIMAJAC(LODPNJFOIBN.UIRepositorySkinRandomBoxDialog, "Repository/RepositorySkinRandomBoxDialog", typeof(MMABOKFJLMB));
		PNMHKIMAJAC(LODPNJFOIBN.UIKittyCafeDailyTargetDialog, "KittyCafe/KittyCafeDailyTargetDialog", typeof(PBIBLNAEKPJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIKittyCafeDailySelloutDialog, "KittyCafe/KittyCafeDailySelloutDialog", typeof(NAEBHMKPHOO));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrSkillSummoningDialog, "Character/ChrSkillSummoningDialog", typeof(HLFACBKMFOO));
		PNMHKIMAJAC(LODPNJFOIBN.UIHandbookPanel, "Handbook/HandbookPanel", typeof(BCOFDNEEGBA));
		PNMHKIMAJAC(LODPNJFOIBN.UIChessMainPanel, "Chess/ChessMainPanel", typeof(PALGHHCMDEM));
		PNMHKIMAJAC(LODPNJFOIBN.UIChessCombatMainPanel, "Chess/ChessCombatMainPanel", typeof(ADOBOCBBBHF));
		PNMHKIMAJAC(LODPNJFOIBN.UIChessBlessGuideDialog, "Chess/ChessBlessGuideDialog", typeof(FNIJIECDFFO));
		PNMHKIMAJAC(LODPNJFOIBN.UIChessModeSelectDialog, "Chess/ChessModeSelectDialog", typeof(OAGKKKLLDPM));
		PNMHKIMAJAC(LODPNJFOIBN.UIChessPauseDialog, "Chess/ChessPauseDialog", typeof(FMLKLHNDNDG));
		PNMHKIMAJAC(LODPNJFOIBN.UIChessFunctionSelectPanel, "Chess/ChessFunctionSelectPanel", typeof(GJALKPEPKKA));
		PNMHKIMAJAC(LODPNJFOIBN.UIChessSettlementDialog, "Chess/ChessSettlementDialog", typeof(CLDLIPLLOMB));
		PNMHKIMAJAC(LODPNJFOIBN.UIChessAchievementPanel, "Chess/ChessAchievementPanel", typeof(HKJKMLNDGMF));
		PNMHKIMAJAC(LODPNJFOIBN.UIChessTipsDialog, "Chess/ChessTipsDialog", typeof(AOAACLEGLML));
		PNMHKIMAJAC(LODPNJFOIBN.UIHandBookWeaponSkinViewPanel, "Handbook/HandBookWeaponSkinViewPanel", typeof(KNEJPAAENOH));
		PNMHKIMAJAC(LODPNJFOIBN.UIChessPreWarPanel, "Chess/ChessPreWarPanel", typeof(BAFAHBBFIKC));
		PNMHKIMAJAC(LODPNJFOIBN.UIChessChrDetailsDialog, "Chess/ChessChrDetailsDialog", typeof(DPEEEEFHOHI));
		PNMHKIMAJAC(LODPNJFOIBN.UIHandBookPartChangePanel, "Handbook/HandBookPartChangePanel", typeof(EJKBKINIIFJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIChessBlessSelectPanel, "Chess/ChessBlessSelectPanel", typeof(BBLMBLJIMHL));
		PNMHKIMAJAC(LODPNJFOIBN.UIChessTimeEndDialog, "Chess/ChessTimeEndDialog", typeof(EJIENHCLKOJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIChessFailDialog, "Chess/ChessFailDialog", typeof(HIGFCFNFGCG));
		PNMHKIMAJAC(LODPNJFOIBN.UIChessHintDialog, "Chess/ChessHintDialog", typeof(IAMIGALHEMK));
		PNMHKIMAJAC(LODPNJFOIBN.UIChessFunctionInfoDialog, "Chess/ChessFunctionInfoDialog", typeof(OOGJAIHBLPG));
		PNMHKIMAJAC(LODPNJFOIBN.UIHandbookMainPanel, "Handbook/HandbookMainPanel", typeof(IKPLFCEEIBI));
		PNMHKIMAJAC(LODPNJFOIBN.UIHandbookLevelViewPanel, "Handbook/HandbookLevelViewPanel", typeof(IAKIJFFMPLI));
		PNMHKIMAJAC(LODPNJFOIBN.UIHandbookLevelUpDialog, "Handbook/HandbookLevelUpDialog", typeof(FLNPPHADKMI));
		PNMHKIMAJAC(LODPNJFOIBN.UIHandbookRankRewardDialog, "Handbook/HandbookRankRewardDialog", typeof(OCKKABDDHOA));
		PNMHKIMAJAC(LODPNJFOIBN.UIChessGmPanel, "Chess/ChessGmPanel", typeof(AEIIOPLHILH));
		PNMHKIMAJAC(LODPNJFOIBN.UIQuestPanel, "DailyQuest/QuestPanel", typeof(JBLDELIMJME));
		PNMHKIMAJAC(LODPNJFOIBN.UIQuestRewardlDialog, "DailyQuest/QuestRewardlDialog", typeof(LAAEENAMMGA));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyMeilingSettingDialog, "Lobby/LobbyMeilingSettingDialog", typeof(IEIJDIIHCPB));
		PNMHKIMAJAC(LODPNJFOIBN.UIChessSettlementStatisticsDialog, "Chess/ChessSettlementStatisticsDialog", typeof(KCDFEALGNNH));
		PNMHKIMAJAC(LODPNJFOIBN.UIChessBlessInfoDialog, "Chess/ChessBlessInfoDialog", typeof(MPLDAJIJLJG));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyEditAppearancePanel, "Lobby/LobbyEditAppearancePanel", typeof(KMFKCCJAFAP));
		PNMHKIMAJAC(LODPNJFOIBN.UIDormCommandCenterBgSetDialogV2, "Dorm/DormCommandCenterBgSetDialogV2", typeof(JMOJPEFJKIE));
		PNMHKIMAJAC(LODPNJFOIBN.UILennaMainPanel, "ActivityTheme_A/Lenna/LennaMainPanel", typeof(DMDKDJLHOOD));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueV2MainPanel, "Rogue2/Rogue2MainPanel", typeof(ECDOEDOOFHF));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueV2TalentPanel, "Rogue2/Rogue2TalentPanel", typeof(ADFHAMGMKEN));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueV2ExploreGradeDialog, "Rogue2/Rogue2ExploreRewardDialog", typeof(APAMDLNICKL));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueV2DifficultyPanel, "Rogue2/Rogue2DifficultySelDialog", typeof(FKPGNLIAKNP));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueV2DifficultySupportDialog, "Rogue2/Rogue2SupportDeploymentDialog", typeof(GCKAGDIEEPK));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueV2DifficultyHardDialog, "Rogue2/Rogue2DifficultyLevelDialog", typeof(IFJGDNMINEN));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueV2HandbookPanel, "Rogue2/Rogue2GuidePanel", typeof(DEBIIOMNFNP));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueV2HandbookEndingsPanel, "Rogue2/Rogue2EndingGuidePanel", typeof(MEBPHCONCPB));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueV2HandbookEndingDetailPanel, "Rogue2/Rogue2EndReviewPanel", typeof(GJNNCEOHOLN));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueV2HandbookEndingRecordDialog, "Rogue2/Rogue2EndingRecordDialog", typeof(NLLAEIHLEAL));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueV2HandbookChipsPanel, "Rogue2/Rogue2ArchivesHandbookPanel", typeof(AJLPICCCMFJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueV2HandbookPreciousPanel, "Rogue2/Rogue2ArchivesHandbookPanel", typeof(DFMDPJDKAFP));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueV2HandbookEventsPanel, "Rogue2/Rogue2EventHandBookPanel", typeof(AIDJPGAILAH));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueV2HandbookEventDetailPanel, "Rogue2/Rogue2EventReviewPanel", typeof(FIOLBNCDMNA));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueV2NodeTypeDialog, "Rogue2/Rogue2LevelTypeDialog", typeof(GJKKAGCEPDH));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueV2BuildNextGradeDialog, "Rogue2/Rogue2GenrePointsDialog", typeof(KNEHALIANMH));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogue2SelectPanel, "Rogue2/Rogue2SelectPanel", typeof(GGKFAGPOCLO));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogue2SelectSectPanel, "Rogue2/Rogue2SelectSectPanel", typeof(FFEGCKEKAEK));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogue2LoadingDialog, "Rogue2/Rogue2LoadingDialog", typeof(MFDCEFCMOEI));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogue2BuffPanel, "Rogue2/Rogue2BuffPanel", typeof(DHEHOHIJDCC));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogue2ChapterPanel, "Rogue2/Rogue2ChapterPanel", typeof(IPKAGPABCDJ));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyTransitionLoadingPanel, "Lobby/LobbyTransitionLoadingPanel", typeof(KPKFCIEJDNC));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyPartyPlotEntrancePanel, "Lobby/Party/LobbyPartyPlotEntrancePanel", typeof(GLJLMPLKPEK));
		PNMHKIMAJAC(LODPNJFOIBN.UIStoreWishListDialog, "StoreExchange/StoreWishListDialog", typeof(FHLEEJCLMBL));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyPartyStartItemParty1, "Lobby/Party/Party1/LobbyParty1StartItem", typeof(HELGAMFDMPP));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyPartyPlotPanel, "Lobby/Party/LobbyPartyPlotPanel", typeof(DNHBOFKLGFI));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyPartyPlotDetailsDialog, "Lobby/Party/LobbyPartyPlotDetailsDialog", typeof(NEKAKMKHKKP));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyPartyCompletedDialogParty1, "Lobby/Party/Party1/LobbyParty1CompletedDialog", typeof(APBAKJMJOIC));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyComReceiveSDialog, "Lobby/LobbyComReceiveSDialog", typeof(LEPGKKFNMGO));
		PNMHKIMAJAC(LODPNJFOIBN.UISimCombatComPartDialog, "SimCombat/SimCombatComPartDialog", typeof(MEPFOFNKFPN));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyPartyTargetDialog, "Lobby/Party/LobbyPartyTargetDialog", typeof(FJFGGKLCLMM));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyPartyHintDialogParty1, "Lobby/Party/Party1/LobbyParty1HintDialog", typeof(HBKKLEGEBAP));
		PNMHKIMAJAC(LODPNJFOIBN.UIFormationCopyHintDialog, "Formation/FormationCopyHintDialog", typeof(BOIEDEKHAPJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildRecommendRankPanel, "Guild/GuildRecommendRankPanel", typeof(PCDAIJMOEPM));
		PNMHKIMAJAC(LODPNJFOIBN.UIHelenMainPanel, "ActivityTheme_A/Helen/HelenMainPanel", typeof(ENOLMDLIKKM));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyPartyRecordPanel, "Lobby/Party/LobbyPartyRecordPanel", typeof(FPDHLLPDCIB));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyPartySelRewardDialog, "Lobby/Party/LobbyPartySelRewardDialog", typeof(GFPJPCOMKPA));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrTalentDevelopPanel, "Character/ChrTalentDevelopPanel", typeof(BBOMGOMKJHF));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrTalentExtendDialog, "Character/ChrTalentExtendDialog", typeof(HPPGNMNLFHA));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityTourHiddenRouteDialog, "ActivityTour/ActivityTourHiddenRouteDialog", typeof(INPDOFOOBKM));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyMessageBoardPanel, "Lobby/MessageBoard/LobbyMessageBoardPanel", typeof(GBANKONDPEH));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyMessageBoardPlotPanel, "Lobby/MessageBoard/LobbyMessageBoardPlotPanel", typeof(HJCKEGALABC));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyMessageBoardDetailsDialog, "Lobby/MessageBoard/LobbyMessageBoardDetailsDialog", typeof(AIEKFGCCPFN));
		PNMHKIMAJAC(LODPNJFOIBN.UIBattlePassPromotionPanel, "BattlePass/BattlePassPromotionPanel", typeof(GGDBBDKFLNG));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyProjectImportDialog, "Lobby/LobbyProjectImportDialog", typeof(GIDAIDHJBFI));
		PNMHKIMAJAC(LODPNJFOIBN.UIBattlePassPanelV4, "BattlePass/BattlePassPanelV4", typeof(OHIOJGDIDFF));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyMessageBoardPlotDetailsPanel, "Lobby/MessageBoard/LobbyMessageBoardPlotDetailsPanel", typeof(PGOGDMGAIGF));
		PNMHKIMAJAC(LODPNJFOIBN.UIBattlePassUnlockPanelV4, "BattlePass/BattlePassUnlockPanelV4", typeof(IOFLNIBLODN));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyWelfarePanel, "ActivityTheme_A/Lobby/LobbyWelfarePanel", typeof(PLMLPBJKINB));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyEditProjectAgreementDialog, "UICommonFramework/ComDesDialog", typeof(FDOGFMELLHI));
		PNMHKIMAJAC(LODPNJFOIBN.UIDownLoadDialog, "UICommonFramework/DownLoadDialog", typeof(HONMAONNIHA));
		PNMHKIMAJAC(LODPNJFOIBN.UIPVPMainPanel, "PVP/PVPMainPanel", typeof(CFBKOPEJEIJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIPVPChallengeDialog, "PVP/PVPChallengeDialog", typeof(GFKKLFGDHKJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIPVPEmbattleDetailDialog, "PVP/PVPEmbattleDetailDialog", typeof(MFEGJPAGNDK));
		PNMHKIMAJAC(LODPNJFOIBN.UIPVPDefenseTeamDialog, "PVP/PVPDefenseTeamDialog", typeof(OFJAGFMDOGN));
		PNMHKIMAJAC(LODPNJFOIBN.UIPVPNewSeasonOpenDialog, "PVP/PVPNewSeasonOpenDialog", typeof(KEBCOEGMLOP));
		PNMHKIMAJAC(LODPNJFOIBN.UIPVPSeasonSettlementDialog, "PVP/PVPSeasonSettlementDialog", typeof(GNHHLGJHJPI));
		PNMHKIMAJAC(LODPNJFOIBN.UIPVPRankChangeDialog, "PVP/PVPRankChangeDialog", typeof(NJKAFPBOAAC));
		PNMHKIMAJAC(LODPNJFOIBN.UIPVPChallengeRecordDialog, "PVP/PVPChallengeRecordDialog", typeof(DCCKFPEEINH));
		PNMHKIMAJAC(LODPNJFOIBN.UIPVPRankRewardDialog, "PVP/PVPRankRewardDialog", typeof(CEHCCMMHFFB));
		PNMHKIMAJAC(LODPNJFOIBN.UIPVPRewardDialog, "PVP/PVPRewardDialog", typeof(AGEJLJJFPNJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrWeaponPartsProbabilityDetailDialog, "Character/ChrWeaponPartsProbabilityDetailDialog", typeof(OLLFDLBBGBN));
		PNMHKIMAJAC(LODPNJFOIBN.UIPVPCycleRewardDialog, "PVP/HigherPVPRankRewardDialogV2", typeof(EDLGFCACPMH));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbySetSoundDialog, "Lobby/LobbySetSoundDialog", typeof(NJFKDEONIIF));
		PNMHKIMAJAC(LODPNJFOIBN.UIRepositoryBoxDialog, "Repository/RepositoryBoxDialog", typeof(HLEOJJPLBAC));
		PNMHKIMAJAC(LODPNJFOIBN.UIBattlePassAcPanel, "BattlePass/BattlePassAcPanel", typeof(OJMNBGBFBMC));
		PNMHKIMAJAC(LODPNJFOIBN.UIBattlePassAcPromotionPanel, "BattlePass/BattlePassAcPromotionPanel", typeof(IKKMOMGNOKH));
		PNMHKIMAJAC(LODPNJFOIBN.UIBattlePassAcUnlockPanel, "BattlePass/BattlePassAcUnlockPanel", typeof(DNNAJBAFCFD));
		PNMHKIMAJAC(LODPNJFOIBN.UIBattlePassAcLevelUpDialogV3, "BattlePass/BattlePassLevelUpDialogV3", typeof(PEGMCEDIIAJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIBattlePassAcBoughtDialogV3, "BattlePass/BattlePassBoughtDialogV3", typeof(AMEPKDPNBND));
		PNMHKIMAJAC(LODPNJFOIBN.UIBattlePassAcReceiveDialogV3, "BattlePass/BattlePassReceiveDialogV3", typeof(BDBLPKCPOPG));
		PNMHKIMAJAC(LODPNJFOIBN.UIBattlePassAcRewardBoxDialog, "BattlePass/BattlePassRewardBoxDialog", typeof(KLCGOBIIPIC));
		PNMHKIMAJAC(LODPNJFOIBN.UIAFKAssistantTipsDialog, "AFKAssistant/AFKAssistantTipsDialog", typeof(CJCJFCCIDPP));
		PNMHKIMAJAC(LODPNJFOIBN.UIAFKAssistantPanel, "AFKAssistant/AFKAssistantPanel", typeof(EPGDJIIPJEK));
		PNMHKIMAJAC(LODPNJFOIBN.UIComDesDialog, "UICommonFramework/ComDesDialog", typeof(BJMPNDLOEEC));
		PNMHKIMAJAC(LODPNJFOIBN.UIRaidDuringPanelV2, "Raid/RaidDuringPanelV2", typeof(JOGNJECFDHD));
		PNMHKIMAJAC(LODPNJFOIBN.UISakuraLotteryMainPanel, "Activity/Lottery/Sakura/SakuraLotteryMainPanel", typeof(GFGPCGCIAND));
		PNMHKIMAJAC(LODPNJFOIBN.UIAFKAssistantSummaryDialog, "AFKAssistant/AFKAssistantSummaryDialog", typeof(OJLBGALIPII));
		PNMHKIMAJAC(LODPNJFOIBN.UISakuraLotteryVoteDialog, "Activity/Lottery/Sakura/SakuraLotteryVoteDialog", typeof(KKHJIBKEAMF));
		PNMHKIMAJAC(LODPNJFOIBN.UISakuraLotteryMessageBox, "UICommonFramework/ComDialogV2", typeof(LLPLALMBLGD));
		PNMHKIMAJAC(LODPNJFOIBN.UIComCommanderLvUpPanelV2, "UICommonFramework/ComCommanderLvUpPanelV2", typeof(BKOCEAKNIHO));
		PNMHKIMAJAC(LODPNJFOIBN.UIAnniversaryGlobal1stWelfarePanel, "ActivityTheme_A/AnniversaryGlobal1st/AnniversaryGlobal1stWelfarePanel", typeof(PPBAAJPEOOI));
		PNMHKIMAJAC(LODPNJFOIBN.UIAnniversaryGlobal1stWelfareDialog, "ActivityTheme_A/AnniversaryGlobal1st/AnniversaryGlobal1stWelfareDialog", typeof(GCIEDIMNECM));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueV2SettlementPanel, "Rogue2/Rogue2SettlementDialog", typeof(BMDCBNCGKEG));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogue2BuffUpDialog, "Rogue2/Rogue2BuffUpDialog", typeof(LHBCNOEABNB));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogue2BuffEffectDialog, "Rogue2/Rogue2BuffEffectDialog", typeof(AJHCJDKFOEH));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogueV2TalentOverviewDialog, "Rogue2/Rogue2TalentDialog", typeof(MEOBOCMJAKH));
		PNMHKIMAJAC(LODPNJFOIBN.UIRogue2EventShowDialog, "Rogue2/Rogue2EventShowDialog", typeof(FBGDHIALPLG));
		PNMHKIMAJAC(LODPNJFOIBN.UIWorldBossDetailsDialog, "WorldBoss/WorldBossDetailsDialog", typeof(HGDICKICMJB));
		PNMHKIMAJAC(LODPNJFOIBN.UIWorldBossAutomaticVotingDialog, "WorldBoss/WorldBossAutomaticVotingDialog", typeof(COPPLAFCIPG));
		PNMHKIMAJAC(LODPNJFOIBN.UIComDescriptionDialog, "UICommonFramework/ComDescriptionDialogV2", typeof(GLOLBHGDAFF));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyButtGamePanel, "Lobby/ButtGame/LobbyButtGamePanel", typeof(PFMFPLKABEM));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyButtGameMainPanel, "Lobby/ButtGame/LobbyButtGameMainPanel", typeof(HOOEGGAHCCJ));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyButtGamePauseDialog, "Lobby/ButtGame/LobbyButtGamePauseDialog", typeof(HFBLAAFLAGO));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyButtGameSettlementDialog, "Lobby/ButtGame/LobbyButtGameSettlementDialog", typeof(AOAEHHCELJJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIWorldBossChrDialog, "WorldBoss/WorldBossChrDialog", typeof(LCILDAIFJME));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyButtGameRewardDialog, "Lobby/ButtGame/LobbyButtGameRewardDialog", typeof(EBCBNFOOKIN));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityResetInfoDialog, "Activity/Reset/ActivityResetInfoDialog", typeof(LCMBDIAFGOI));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyASMRPowerSavingDialog, "Lobby/LobbyASMRPowerSavingDialog", typeof(HHCFMHOJEKC));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyASMRPanelV3, "Lobby/LobbyASMRPanelV3", typeof(AIBAAPGJFJA));
		PNMHKIMAJAC(LODPNJFOIBN.UIAnniversary2ndWelfarePanel, "ActivityTheme_A/Anniversary2st/Anniversary2stWelfarePanel", typeof(IHEBBMBIAEA));
		PNMHKIMAJAC(LODPNJFOIBN.UIAnniversary2ndWelfareDialog, "ActivityTheme_A/Anniversary2st/Anniversary2stWelfareDialog", typeof(HEHGFIJBCDL));
		PNMHKIMAJAC(LODPNJFOIBN.UIAnniversaryGlobal1stRewardDialog, "ActivityTheme_A/AnniversaryGlobal1st/AnniversaryGlobal1stRewardDialog", typeof(EALKINBFCBH));
		PNMHKIMAJAC(LODPNJFOIBN.UIAnniversary2ndRewardDialog, "ActivityTheme_A/Anniversary2st/Anniversary2stRewardDialog", typeof(DCPLLHPINOA));
		PNMHKIMAJAC(LODPNJFOIBN.UIStoreAppearancePartBuyHintDialog, "StoreExchange/StoreAppearancePartBuyHintDialog", typeof(JKDHDBEMMLE));
		PNMHKIMAJAC(LODPNJFOIBN.UIAnniversary2stMainPanel, "ActivityTheme_A/Anniversary2st/Anniversary2stMainPanel", typeof(CGNPBBIDNMF));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyPhotoPanel, "Lobby/LobbyPhotoPanel", typeof(BNKEEHLFDMK));
		PNMHKIMAJAC(LODPNJFOIBN.UITpsShootEnemyInfoDialog, "ActivityMiniGame/TpsShoot/TpsShootEnemyInfoDialog", typeof(DMJPFJGPGKH));
		PNMHKIMAJAC(LODPNJFOIBN.UITpsShootWeaponLvupDialog, "ActivityMiniGame/TpsShoot/TpsShootWeaponLvupDialog", typeof(LOHMGEOGBOF));
		PNMHKIMAJAC(LODPNJFOIBN.UIAnniversary2ndGachaWelfarePanel, "ActivityTheme_A/Lobby/LobbyWelfare2Panel", typeof(BFLFJFBBNLK));
		PNMHKIMAJAC(LODPNJFOIBN.UIChessChrInfoPanel, "Chess/ChessChrInfoPanel", typeof(CIPPLHMJMOC));
		PNMHKIMAJAC(LODPNJFOIBN.UIChessEnemyInfoDialog, "Chess/ChessEnemyInfoDialog", typeof(CKNPJPOIICJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIChessGuideDetailsPanel, "Chess/ChessGuideDetailsPanel", typeof(HGFJAEADHAM));
		PNMHKIMAJAC(LODPNJFOIBN.UIChessGuideInsideDialog, "Chess/ChessGuideInsideDialog", typeof(DIIAMODGPHD));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyPhotoShowPanel, "Lobby/LobbyPhotoShowPanel", typeof(EODAHAMPHHK));
		PNMHKIMAJAC(LODPNJFOIBN.UIChessStorePanel, "Chess/ChessStorePanel", typeof(NJKFIBFLHHE));
		PNMHKIMAJAC(LODPNJFOIBN.UIChessWinDialog, "Chess/ChessWinDialog", typeof(PKCPGJNINGC));
		PNMHKIMAJAC(LODPNJFOIBN.UIAFKAssistantConsumptionDialog, "AFKAssistant/AFKAssistantConsumptionDialog", typeof(OEJIJHICDMB));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrStageUpPanel, "Character/ChrPowerUp_StageUpItem", typeof(OHCONDIFHON));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrStageUpDialog, "Character/ChrStageUpDialog", typeof(PDHKGEFIBCL));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrSkinChangePanel, "Character/ChrSkinChangePanel", typeof(IBJCENFDKEK));
		PNMHKIMAJAC(LODPNJFOIBN.UIChessChrSelectPanel, "Chess/ChessChrSelectPanel", typeof(EMABKICELEI));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyPartyPlotChatDialog, "Lobby/Party/LobbyPartyPlotChatDialog", typeof(FBKEEBDDOFB));
		PNMHKIMAJAC(LODPNJFOIBN.UIComNewFunctionUnlockPanelV2, "UICommonFramework/ComNewFunctionUnlockPanelV2", typeof(HFMBLAGLEHC));
		PNMHKIMAJAC(LODPNJFOIBN.UIComDropUpDialog, "UICommonFramework/ComDropUpDialog", typeof(NMNIKEIBLKJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIComTodayTipsDialog, "UICommonFramework/ComTodayTipsDialog", typeof(JBJDAHEKFPF));
		PNMHKIMAJAC(LODPNJFOIBN.UIPostBrowser, "Post/PostBrowser", typeof(HPIEBJKIIAF));
		PNMHKIMAJAC(LODPNJFOIBN.UIComTVBannerDialog, "UICommonFramework/ComTVBannerDialog", typeof(HOBFGEJFADL));
		PNMHKIMAJAC(LODPNJFOIBN.UIComMobileRatingDialog, "UICommonFramework/ComMobileRatingDialog", typeof(PLFGNNNFPCN));
		PNMHKIMAJAC(LODPNJFOIBN.UIComExpirationPopDialog, "UICommonFramework/ComExpirationPopDialog", typeof(OBIBEPNIECF));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrPowerUpPanelV3, "Character/ChrPowerUpPanelV3", typeof(LAHMFOBEOJH));
		PNMHKIMAJAC(LODPNJFOIBN.UIRepositoryUnitePartBoxDialog, "Repository/RepositoryUnitePartBoxDialog", typeof(FCJMBMKIAAM));
		PNMHKIMAJAC(LODPNJFOIBN.UIRepositoryDecomposingDialog, "Repository/RepositoryDecomposingDialog", typeof(GKFKJPMAPCL));
		PNMHKIMAJAC(LODPNJFOIBN.UIRecentActivitieDialog, "RecentActivitie/RecentActivitieDialog", typeof(GKMFGCDEAEG));
		PNMHKIMAJAC(LODPNJFOIBN.UIRepositoryComposeDialog, "Repository/RepositoryComposeDialog", typeof(EEPOHEFFCFI));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrRangePanelV3, "Character/ChrRangePanelV3", typeof(JJDGINJBNHK));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrLevelUpDialogV3, "Character/ChrLevelUpDialogV3", typeof(DGJADFKHMCK));
		PNMHKIMAJAC(LODPNJFOIBN.UITrainingSkipPanel, "Gashapon/GashaponSkipPanelV2", typeof(OGEBCOFCCGH));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrBreakDialogV3, "Character/ChrBreakDialogV3", typeof(LBDPGPOAGFC));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyPartyStartItemParty2, "Lobby/Party/Party2/LobbyParty2StartItem", typeof(HELGAMFDMPP));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyPartyCompletedDialogParty2, "Lobby/Party/Party2/LobbyParty2CompletedDialog", typeof(APBAKJMJOIC));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyPartyHintDialogParty2, "Lobby/Party/Party2/LobbyParty2HintDialog", typeof(HBKKLEGEBAP));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrAttributeDetailsDialogV3, "Character/ChrAttributeDetailsDialogV3", typeof(MLAEHODLCPA));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrWeaponPartsPowerUpPanelV4, "Character/ChrWeaponPartsPowerUpPanelV4", typeof(HPPOANECGOK), OPAIOHOAACK.Barrack);
		PNMHKIMAJAC(LODPNJFOIBN.UIChrWeaponPartsPolaritySuccessDialog, "Character/ChrWeaponPartsPolaritySuccessDialog", typeof(ECKGLKHHKNG));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrWeaponLevelUpDialog, "Character/ChrWeaponLevelUpDialog", typeof(GEHJBJCCLGJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrWeaponPartsIncreaseDoubleCheckDialog, "Character/ChrWeaponPartsIncreaseDoubleCheckDialog", typeof(POCHDHDPOAN));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrWeaponPartsIncreaseDetailDialog, "Character/ChrWeaponPartsIncreaseDetailDialog", typeof(BNAIOKLGNLA));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrSkillInfoDialog, "Character/ChrSkillInfoDialog", typeof(CFAIHGELHLH));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrWeaponPartsReplacePanel, "Character/ChrWeaponPartsReplacePanel", typeof(CNLBPJHNPNK));
		PNMHKIMAJAC(LODPNJFOIBN.UIComItemExchangeDialog, "UICommonFramework/ComItemExchangeDialog", typeof(CBFJAJDGNMN));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarMainPanel, "Guild/Main/GuildWarMainPanel", typeof(LLLAEFENGBB));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarHistoryPanel, "Guild/Outside/GuildWarHistoryPanel", typeof(LBFHNBFHOPC));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarFactionSupportPanel, "Guild/Outside/GuildWarFactionSupportPanel", typeof(BFLBKBDDOCE));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarFameLvDialog, "Guild/Outside/GuildWarFameLvDialog", typeof(GANBLJADODJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarBuffDetailsDialog, "Guild/Outside/GuildWarBuffDetailsDialog", typeof(OLHAJGINKGM));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarSettlementSurveyDialog, "Guild/Main/GuildWarSettlementSurveyDialog", typeof(PDDANNKHMJP));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarCollectionDetailsDialog, "Guild/Outside/GuildWarCollectionDetailsDialog", typeof(LBBNPIFIJHJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarFastBattleDialog, "Guild/Main/GuildWarFastBattleDialog", typeof(ACMFMDJGDPE));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarFactionJoinRemindDialog, "Guild/Outside/GuildWarFactionJoinRemindDialog", typeof(HBMLAOHOCFO));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarFactionEnterPanel, "Guild/Outside/GuildWarFactionEnterPanel", typeof(BNPLGBAAAPJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarFleetPanel, "Guild/Main/GuildWarFleetPanel", typeof(CCCLAPKGJFN));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarFactionDetailsPanel, "Guild/Outside/GuildWarFactionDetailsPanel", typeof(FPFNFMPMKPD));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarHuntChapterPanel, "Guild/Outside/GuildWarHuntChapterPanel", typeof(EOCDKLMNLKK));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarHuntRewardPanel, "Guild/Outside/GuildWarHuntRewardPanel", typeof(IJACLIIIHOP));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarHuntReportPanel, "Guild/Outside/GuildWarHuntReportPanel", typeof(BFHCCGNGHIP));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarStepPanel, "Guild/Outside/GuildWarStepPanel", typeof(IFPJIEHONLA));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarStepDialog, "Guild/Outside/GuildWarStepDialog", typeof(KDPEOCOMLKP));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarOutsideMainPanel, "Guild/Outside/GuildWarOutsideMainPanel", typeof(BPLKLHGGDIP));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarCollectSettlementDialog, "Guild/Main/GuildWarCollectSettlementDialog", typeof(AENCBHNGMKP));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarOutsideMapPanel, "Guild/Outside/GuildWarOutsideMapPanel", typeof(LLCIKEPJEJC));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarComSupportDetailsDialog, "Guild/Outside/GuildWarComSupportDetailsDialog", typeof(JEBKCPIHGCH));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarSurveyPanel, "Guild/Outside/GuildWarSurveyPanel", typeof(CFEHMNNEDNE));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarReportPanel, "Guild/Outside/GuildWarReportPanel", typeof(GGFHOFBCKCD));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarBattleSettlementDialog, "Guild/Main/GuildWarBattleSettlementDialog", typeof(KFKLNMNCMOO));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarItemInfoDialog, "Guild/Outside/GuildWarItemInfoDialog", typeof(FFMEGIEAMEN));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarComJoinConfirmDialog, "Guild/Outside/GuildWarComJoinConfirmDialog", typeof(PGFPJEOAJCC));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrSupportMainPanel, "Character/Support/ChrSupportMainPanel", typeof(FCBGDDIAMML));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarBatSupportTeamDialog, "Guild/Main/GuildWarBatSupportTeamDialog", typeof(DOILFAKEKIO));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarBatConfirmDialog, "Guild/Main/GuildWarBatConfirmDialog", typeof(AHLFBCFAOFJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarPauseDialog, "Guild/Main/GuildWarPauseDialog", typeof(AJFECFOEKGI));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarSpecialItemDetailsDialog, "Guild/Main/GuildWarSpecialItemDetailsDialog", typeof(CFLDFBFEKPP));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrRenovationPanel, "Character/ChrRenovationPanel", typeof(MMOPEINCAAO));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarIntelligencePanel, "Guild/Outside/GuildWarIntelligencePanel", typeof(OMAFAAFFECO));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrRenovationLoadingDialog, "Character/ChrRenovationLoadingDialog", typeof(FMGMLMPAECP));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrSupportAmmunitionAssemblyDialog, "Character/Support/ChrSupportAmmunitionAssemblyDialog", typeof(KCFIPHHEONJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrSupportLevelDialog, "Character/Support/ChrSupportLevelDialog", typeof(DBFDNKEAKNB));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrSupportLvUpDialog, "Character/Support/ChrSupportLvUpDialog", typeof(AJBLJAGLODD));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarCombatLoadingPanel, "Guild/Main/GuildWarCombatLoadingPanel", typeof(AONMHGAGDID));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarEventDetailsDialog, "Guild/Outside/GuildWarEventDetailsDialog", typeof(AFNHDHGBDFO));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrSupportLvUpSuccessfulDialog, "Character/Support/ChrSupportLvUpSuccessfulDialog", typeof(MNIHEFKBGAL));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrSupportUnitAssemblyPanel, "Character/Support/ChrSupportUnitAssemblyPanel", typeof(KLDEJLAJDDI));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrSupportChipDetailsPanel, "Character/Support/ChrSupportChipDetailsPanel", typeof(JAINEELFHOE));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrSupportChipPartsReplacePanel, "Character/Support/ChrSupportChipPartsReplacePanel", typeof(PLMLENLHCCD));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrSupportChipPartsStrengthenDialog, "Character/Support/ChrSupportChipPartsStrengthenDialog", typeof(EMKODEPGAJF));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrSupportChipStrengthenSuccessDialog, "Character/Support/ChrSupportChipStrengthenSuccessDialog", typeof(GOCBCCGGLMO));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrSupportModuleEffectDialog, "Character/Support/ChrSupportModuleEffectDialog", typeof(DJLEIPHCHGC));
		PNMHKIMAJAC(LODPNJFOIBN.UIRepositorySupportBaseChipLockingPanel, "Repository/RepositoryWeaponPartsLockingPanel", typeof(MOALONHAJMJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIRepositorySupportCoreChipLockingPanel, "Repository/RepositoryWeaponPartsLockingPanel", typeof(IHFDDPHACAO));
		PNMHKIMAJAC(LODPNJFOIBN.UIRepositorySupportChipNameDialog, "Repository/RepositoryWeaponPartsNameDialog", typeof(FKCDHEEBGLC));
		PNMHKIMAJAC(LODPNJFOIBN.UIRepositoryUnlockSupportChipDialog, "Repository/RepositoryUnlockWeaponPartsDialog", typeof(MCNCGGEEOPN));
		PNMHKIMAJAC(LODPNJFOIBN.UIRepositorySupportChipSearchDialog, "Repository/RepositoryWeaponPartsSearchDialog", typeof(MEAMHHKGMDA));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarMainSuppressionRateInfoDialog, "Guild/Main/GuildWarMainSuppressionRateInfoDialog", typeof(AHDPOFFIJMA));
		PNMHKIMAJAC(LODPNJFOIBN.UIAmoWishLiushihPanel, "Activity/AmoWish/Liushih/AmoWishLiushihPanel", typeof(MJAHMICACII));
		PNMHKIMAJAC(LODPNJFOIBN.UIAmoWishSpecialPlotCompletedDialog, "Lobby/LobbyEventCompletedDialog", typeof(KHBCHEGANGO));
		PNMHKIMAJAC(LODPNJFOIBN.UISouvenirAmo3DItemDetailDialog, "ArchivesCenter/ArchivesCenterRecordPaperDialog", typeof(NPNMCGAIJAM));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyAmoWishTipsDialog, "Lobby/LobbyAmoWishTipsDialog", typeof(IHLEPMICPFF));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbySkinChangePanel, "Lobby/LobbySkinChangePanel", typeof(GADFOBOIEHB));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyPictureManagementPanel, "Lobby/LobbyPictureManagementPanel", typeof(MNLKKIEGMFE));
		PNMHKIMAJAC(LODPNJFOIBN.UIWeeklyChallengeTargetDialog, "SimCombatWeekly/WeeklyChallengeTargetDialog", typeof(COHDOLBACIH));
		PNMHKIMAJAC(LODPNJFOIBN.UICameraPermissionDialog, "UICommonFramework/CameraPermissionDialog", typeof(KHMFEDOECAJ));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyWelcomeEventSetDialog, "Lobby/LobbyWelcomeEventSetDialog", typeof(JLMHMKNKKOL));
		PNMHKIMAJAC(LODPNJFOIBN.UILetterDialog, "Letter/LetterDialog", typeof(PBJIOMMEIAL));
		PNMHKIMAJAC(LODPNJFOIBN.LoadingLobbyMNGameBicycleLoadingPanel, "Lobby/MNGameBicycle/LobbyMNGameBicycleLoadingPanel", typeof(OHNNDHLNDBF));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyMNGameBicycleMainPanel, "Lobby/MNGameBicycle/LobbyMNGameBicycleMainPanel", typeof(MONILFKMADE));
		PNMHKIMAJAC(LODPNJFOIBN.UITeamDisplayPanel, "StoreExchange/TeamDisplayPanel", typeof(ILNNNFPNALP));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyMNGameBicycleLoadingPanel, "Lobby/MNGameBicycle/LobbyMNGameBicycleLoadingPanel", typeof(BIMLEEHBMCM));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyFlowerPlantingPanel, "Lobby/FlowerPlanting/LobbyFlowerPlantingPanel", typeof(NMHEDAFDHGL));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyFlowerPlantingManagePanel, "Lobby/FlowerPlanting/LobbyFlowerPlantingManagePanel", typeof(NCIPGMBMLGM));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyCookSendDialog, "Lobby/LobbyCookSendDialog", typeof(LJCLNCFCLFE));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyCookSendCompleteDialog, "Lobby/LobbyCookSendCompleteDialog", typeof(CKJGNFJDPPB));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrSupportAmmoComposeDialog, "Character/Support/ChrSupportAmmoComposeDialog", typeof(EBIDLJHCBNB));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyCookMasteryDialog, "Lobby/LobbyCookMasteryDialog", typeof(ANONDCGFFJO));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyFlowerPlantingLoadingPanel, "Lobby/FlowerPlanting/LobbyFlowerPlantingLoadingPanel", typeof(JCNOBHHKEGM));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyFlowerPlantingInviteChrPanel, "Lobby/FlowerPlanting/LobbyFlowerPlantingInviteChrPanel", typeof(LMDKAJNJEBO));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyFlowerPlantingRewardDialog, "Lobby/FlowerPlanting/LobbyFlowerPlantingRewardDialog", typeof(CABGANDCNGG));
		PNMHKIMAJAC(LODPNJFOIBN.UIRepositoryDecomposeSupportChipDialog, "Repository/RepositoryDecomposeSupportChipDialog", typeof(LOEFELBCDJL));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuideBaseDialog, "Guide/GuideBaseDialog", typeof(KNOLIGIMGAG));
		PNMHKIMAJAC(LODPNJFOIBN.UIOTs14MainPanel, "ActivityTheme_A/OTs14/OTs14MainPanel", typeof(KBOHONCGCOG));
		PNMHKIMAJAC(LODPNJFOIBN.UIOTs14WelfarePanel, "ActivityTheme_A/OTs14/OTs14WelfarePanel", typeof(BCNDEFNFDOG));
		PNMHKIMAJAC(LODPNJFOIBN.UIEndlessTowerMainPanel, "EndlessTower/EndlessTowerMainPanel", typeof(EHELHDECBCM));
		PNMHKIMAJAC(LODPNJFOIBN.UIEndlessTowerProgressDialog, "EndlessTower/EndlessTowerProgressDialog", typeof(DJGGFANMNEP));
		PNMHKIMAJAC(LODPNJFOIBN.UIEndlessTowerProgressGiftDialog, "EndlessTower/EndlessTowerProgressGiftDialog", typeof(GOLCJGGLDCM));
		PNMHKIMAJAC(LODPNJFOIBN.UIEndlessTowerAppearanceTimesPanel, "EndlessTower/EndlessTowerAppearanceTimesPanel", typeof(FPHMAGCDMHF));
		PNMHKIMAJAC(LODPNJFOIBN.UIEndlessTowerAppearanceCheckDialog, "EndlessTower/EndlessTowerAppearanceCheckDialog", typeof(DEFACLCAPJA));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarSupportDetailsDialog, "Guild/Outside/GuildWarSupportDetailsDialog", typeof(FLGJOPMJKNO));
		PNMHKIMAJAC(LODPNJFOIBN.UIEndlessTowerChallengeRecordDialog, "EndlessTower/EndlessTowerChallengeRecordDialog", typeof(LAAHBGEODCN));
		PNMHKIMAJAC(LODPNJFOIBN.UIEndlessTowerSkillDialog, "UICommonFramework/ComUniteSkiiDialog", typeof(CPEDEODOFMI));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyFlowerPlantingDecoratePanel, "Lobby/FlowerPlanting/LobbyFlowerPlantingDecoratePanel", typeof(DAJNHCKPGBN));
		PNMHKIMAJAC(LODPNJFOIBN.UIEndlessTowerRankPanel, "EndlessTower/EndlessTowerRankPanel", typeof(BOMFONFCEKG));
		PNMHKIMAJAC(LODPNJFOIBN.UIEndlessTowerRankRewardDialog, "EndlessTower/EndlessTowerRankRewardDialog", typeof(EDGEMPHMCKG));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarkzoneExploreRaidDialog, "DarkzoneExplore/DarkzoneExploreRaidDialog", typeof(NBGNHIAFLJM));
		PNMHKIMAJAC(LODPNJFOIBN.UIEndlessTowerSettlementDialog, "EndlessTower/EndlessTowerSettlementDialog", typeof(CHBKHAOAPLC));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyPartyNetMaskDialog, "UICommonFramework/UIConnectingMaskPanel", typeof(NIPJEOCCHGH));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyButtGameWatchBattlePanel, "Lobby/ButtGame/LobbyButtGameWatchBattlePanel", typeof(OENMFCEBBFJ));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyButtGameItemDialog, "Lobby/ButtGame/LobbyButtGameItemDialog", typeof(FMLMAJHMLHJ));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyButtGameAbstractDialog, "Lobby/ButtGame/LobbyButtGameAbstractDialog", typeof(ILOPJGDILEI));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyButtGameSelectChrDialog, "Lobby/ButtGame/LobbyButtGameSelectChrDialog", typeof(NGHEKMJEHMK));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbySkinWeddingDressPanel, "Lobby/Skin/LobbySkinWeddingDressPanel", typeof(KFBLPHNKEGB));
		PNMHKIMAJAC(LODPNJFOIBN.UIActivityChrSupportQuestPanel, "Activity/ChrSupport/ActivityChrSupportQuestPanel", typeof(DFGDMIDDLJN));
		PNMHKIMAJAC(LODPNJFOIBN.UIHelenWelfarePanel, "ActivityTheme_A/Helen/HelenWelfarePanel", typeof(KCHGOCKHJAE));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyBuyDialog, "Lobby/LobbyBuyDialog", typeof(KJNPAFPFNPA));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyPartyStartItemParty3, "Lobby/Party/Party3/LobbyParty3StartItem", typeof(HELGAMFDMPP));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyPartyCompletedDialogParty3, "Lobby/Party/Party3/LobbyParty3CompletedDialog", typeof(APBAKJMJOIC));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyPartyHintDialogParty3, "Lobby/Party/Party3/LobbyParty3HintDialog", typeof(HBKKLEGEBAP));
		PNMHKIMAJAC(LODPNJFOIBN.UIKittyCafeDialog, "KittyCafe/KittyCafeDialog", typeof(ALIAIBMNBDD));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbySkinWeddingUnlockDialog, "Lobby/Skin/LobbySkinWeddingUnlockDialog", typeof(AGLOLOBBKMN));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbySkinWeddingDressFinishDialog, "Lobby/Skin/LobbySkinWeddingDressFinishDialog", typeof(CBJJINHOECO));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyCookFailDialog, "Lobby/LobbyCookFailDialog", typeof(EGJCDDGBKEI));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyCookUseDialog, "Lobby/LobbyCookUseDialog", typeof(DCMEGDKEDOJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIPlatformEnterPanel, "ActivityMiniGame/Platform/PlatformEnterPanel", typeof(BFMCBLAPIAL));
		PNMHKIMAJAC(LODPNJFOIBN.UIPlatformMainPanel, "ActivityMiniGame/Platform/PlatformMainPanel", typeof(LOOEEEJHEOG));
		PNMHKIMAJAC(LODPNJFOIBN.UIPlatformPauseDialog, "ActivityMiniGame/Platform/PlatformPauseDialog", typeof(IAAKLOKNEEN));
		PNMHKIMAJAC(LODPNJFOIBN.UIPlatformRewardDialog, "ActivityMiniGame/Platform/PlatformRewardDialog", typeof(LHJILMFNMAK));
		PNMHKIMAJAC(LODPNJFOIBN.UIPlatformRollbackDialog, "ActivityMiniGame/Platform/PlatformRollbackDialog", typeof(ADCGMHLECOC));
		PNMHKIMAJAC(LODPNJFOIBN.UIPlatformRefreshPanel, "ActivityMiniGame/Platform/PlatformRefreshPanel", typeof(OELFDGBDCIN));
		PNMHKIMAJAC(LODPNJFOIBN.UIPlatformLoadingPanel, "ActivityMiniGame/Platform/PlatformLoadingPanel", typeof(FPJCJILFPEO));
		PNMHKIMAJAC(LODPNJFOIBN.UIPlatformSettlementDialog, "ActivityMiniGame/Platform/PlatformSettlementDialog", typeof(JKNLBCLKPKF));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyEditInfoPanel, "Lobby/LobbyEditInfoPanel", typeof(JDJOLMHEJGO));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyPartyPlotChatSwitchDialog, "Lobby/Party/LobbyPartyPlotChatSwitchDialog", typeof(DBKHEEPIIEB));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyAmoTescoMainPanel, "Lobby/AmoTesco/LobbyAmoTescoMainPanel", typeof(FEJOJDNCMEC));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyAmoTescoSupplierPanel, "Lobby/AmoTesco/LobbyAmoTescoSupplierPanel", typeof(JFGHMHGKCKD));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyAmoTescoSupplierDetailsPanel, "Lobby/AmoTesco/LobbyAmoTescoSupplierDetailsPanel", typeof(OHBELBHPPPJ));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyAmoTescoSupplierProductDialog, "Lobby/AmoTesco/LobbyAmoTescoSupplierProductDialog", typeof(ANHFEBJCJIG));
		PNMHKIMAJAC(LODPNJFOIBN.UILetter520Dialog, "Letter/Letter520Dialog", typeof(CJDIKDKHAOC));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyAmoTescoProductDetailsDialog, "Lobby/AmoTesco/LobbyAmoTescoProductDetailsDialog", typeof(FHKNLCALJCN));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyAmoTescoLvRewardPanel, "Lobby/AmoTesco/LobbyAmoTescoLvRewardPanel", typeof(ANHDMKIFCJG));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyAmoTescoLvDescribeDialog, "Lobby/AmoTesco/LobbyAmoTescoLvDescribeDialog", typeof(CHPFGNOKCCE));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyAmoTescoRenewalPanel, "Lobby/AmoTesco/LobbyAmoTescoRenewalPanel", typeof(AELNNIJBOCB));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyAmoTescoOrderCopletePanel, "Lobby/AmoTesco/LobbyAmoTescoOrderCopletePanel", typeof(GMDOANHPHKE));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyAmoTescoStorePanel, "Lobby/AmoTesco/LobbyAmoTescoStorePanel", typeof(NCEACJPPGPM));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyAmoTescEventDialog, "Lobby/AmoTesco/LobbyAmoTescEventDialog", typeof(EIJAAFBMLDJ));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyAmoTescoLevelUpPanel, "Lobby/AmoTesco/LobbyAmoTescoLevelUpPanel", typeof(NFCMGIHICME));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyAmoTescoBoughtBuyDialog, "Lobby/AmoTesco/LobbyAmoTescoBoughtBuyDialog", typeof(LGDADHCLKIF));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrWeaponPartsManyPolarityDialog, "Character/ChrWeaponPartsManyPolarityDialog", typeof(NAIFLDFAKIN));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrWeaponPartsManyPolarityLoadingPanel, "Character/ChrWeaponPartsManyPolarityLoadingPanel", typeof(KEJNKGFIEMJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrWeaponPartsManyPolaritySuccessDialog, "Character/ChrWeaponPartsManyPolaritySuccessDialog", typeof(JGBDPAFHCOJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIGashaponRewardDialog, "Gashapon/GashaponRewardDialog", typeof(NLBENJIJOIH));
		PNMHKIMAJAC(LODPNJFOIBN.UIGashaponRewardTipsDialog, "Gashapon/GashaponRewardTipsDialog", typeof(PEODCEEAPHH));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyAmoTescoTaskDialog, "Lobby/AmoTesco/LobbyAmoTescoTaskDialog", typeof(AGOLCFKLOLP));
		PNMHKIMAJAC(LODPNJFOIBN.UIGashaponExchangeDialog, "Gashapon/GashaponExchangeDialog", typeof(KGPFIFEDMAG));
		PNMHKIMAJAC(LODPNJFOIBN.UIEndlessTowerClearDetailsDialog, "EndlessTower/EndlessTowerClearDetailsDialog", typeof(DLOOBAJHIOJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarSurveyPointPanel, "Guild/Outside/GuildWarSurveyPointPanel", typeof(EMFHGJGOMLM));
		PNMHKIMAJAC(LODPNJFOIBN.UIEndlessTowerHonorPanel, "EndlessTower/EndlessTowerHonorPanel", typeof(OCFEDOLMPEH));
		PNMHKIMAJAC(LODPNJFOIBN.UITpsShootSettingDialog, "ActivityMiniGame/TpsShoot/TpsShootSettingDialog", typeof(CDPFMFGKHMO));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarWorldQuestPanelV2, "Guild/Outside/GuildWarWorldQuestPanelV2", typeof(IHNEHIMOPEC));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarRankRewardDialog, "Guild/Outside/GuildWarRankRewardDialog", typeof(GANDKEBHJIH));
		PNMHKIMAJAC(LODPNJFOIBN.UILoreleyWelfarePanel, "ActivityTheme_A/Loreley/LoreleyWelfarePanel", typeof(EJEAOBDOEAL));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarBossReportPanel, "Guild/Outside/GuildWarBossReportPanel", typeof(PEMOPPOLDJD));
		PNMHKIMAJAC(LODPNJFOIBN.UIGuildWarChapterPanelV2, "Guild/Outside/GuildWarChapterPanelV2", typeof(ECAJEDEBNIP));
		PNMHKIMAJAC(LODPNJFOIBN.UIKoledaMainPanel, "ActivityTheme_A/Koleda/KoledaMainPanel", typeof(CHCGDCOHDCJ));
		PNMHKIMAJAC(LODPNJFOIBN.UILetterQixi1Dialog, "Letter/LetterQixi1Dialog", typeof(GJKAMOMDEOL));
		PNMHKIMAJAC(LODPNJFOIBN.UIKoledaWelfarePanel, "ActivityTheme_A/Koleda/KoledaWelfarePanel", typeof(KLKNMBIGBJA));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyCleanlinessMainDialog, "Lobby/Cleanliness/LobbyCleanlinessMainDialog", typeof(LIPBHMNBJMD));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyCleanlinessReportDialog, "Lobby/Cleanliness/LobbyCleanlinessReportDialog", typeof(ICLPCMFJFGL));
		PNMHKIMAJAC(LODPNJFOIBN.UICheyanneH5Item, "Activity/CheyanneH5/CheyanneH5Item", typeof(NCOIMLPKBEH));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyRebuildQuestDialog, "Lobby/LobbyRebuildQuestDialog", typeof(BMADCDEAJNN));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyPartyStartItemParty4, "Lobby/Party/Party4/LobbyParty4StartItem", typeof(HELGAMFDMPP));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyPartyCompletedDialogParty4, "Lobby/Party/Party4/LobbyParty4CompletedDialog", typeof(APBAKJMJOIC));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyPartyHintDialogParty4, "Lobby/Party/Party4/LobbyParty4HintDialog", typeof(HBKKLEGEBAP));
		PNMHKIMAJAC(LODPNJFOIBN.UICommanderAchievementDisplayDialog, "CommanderInfo/CommanderAchievementDisplayDialog", typeof(LNFKCJEOKJP));
		PNMHKIMAJAC(LODPNJFOIBN.UICommanderShowAvatarDialog, "CommanderInfo/CommanderShowAvatarDialog", typeof(OJGKJOALFHG));
		PNMHKIMAJAC(LODPNJFOIBN.UICommanderHandbookDialog, "CommanderInfo/CommanderHandbookDialog", typeof(JBJDEGNKNAB));
		PNMHKIMAJAC(LODPNJFOIBN.UICommanderInfoCardDialogV2, "CommanderInfo/CommanderInfoCardDialogV2", typeof(BEOOOJEHFDD));
		PNMHKIMAJAC(LODPNJFOIBN.UICommanderPrivacyDialog, "CommanderInfo/CommanderPrivacyDialog", typeof(CBLHHLNOIPO));
		PNMHKIMAJAC(LODPNJFOIBN.UIOTs14GlobalWelfarePanel, "ActivityTheme_A/OTs14Global/OTs14GlobalWelfarePanel", typeof(FIAKIIFLAJI));
		PNMHKIMAJAC(LODPNJFOIBN.UIRegressV2Panel, "Regress/RegressV2Panel", typeof(JJGEEOKNOPH));
		PNMHKIMAJAC(LODPNJFOIBN.UIRegressV2RewardDialog, "Regress/RegressV2RewardDialog", typeof(FIFFOEFKDCG));
		PNMHKIMAJAC(LODPNJFOIBN.UIRegressV2ActivityRewardDialog, "Regress/RegressV2ActivityRewardDialog", typeof(JHMINKEEBHP));
		PNMHKIMAJAC(LODPNJFOIBN.UISkinGiftPackBuyDialog, "Activity/SkinGiftPack/SkinGiftPackBuyDialog", typeof(KANEFAGNFOO));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrTalentCopyPanel, "Character/ChrTalentCopyPanel", typeof(AEKILEBJLHL));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyPicViewDialog, "Lobby/LobbyPicViewDialog", typeof(FKHFNGEKIIB));
		PNMHKIMAJAC(LODPNJFOIBN.UIUniteSeasonInfoDialog, "Unite/UniteSeasonInfoDialog", typeof(OIBJNKCJBLA));
		PNMHKIMAJAC(LODPNJFOIBN.UIUniteFleetPanel, "Unite/UniteFleetPanel", typeof(OAPHGOBMKJJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIUniteTeamDetailsDialog, "Unite/UniteTeamDetailsDialog", typeof(JBFMFCOBPDH));
		PNMHKIMAJAC(LODPNJFOIBN.UIUniteGMChooseGunDialog, "GameCommand/UniteGMChooseGunDialog", typeof(MJAPMIEPKHJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIAgentGlobalWelfarePanel, "ActivityTheme_A/Agent/AgentGlobalWelfarePanel", typeof(BEMADPLHONN));
		PNMHKIMAJAC(LODPNJFOIBN.UIGymMainPanel, "Lobby/Gym/GymMainPanel", typeof(JLCPHBLGJAH));
		PNMHKIMAJAC(LODPNJFOIBN.UIGymLevelSelectPanel, "Lobby/Gym/GymLevelSelectPanel", typeof(AMJLHMENFAI));
		PNMHKIMAJAC(LODPNJFOIBN.UIGymAvgDialog, "Lobby/Gym/GymAvgDialog", typeof(OHAHGMBJEOG));
		PNMHKIMAJAC(LODPNJFOIBN.UIGymGameItemDialog, "Lobby/Gym/GymGameItemDialog", typeof(DALNMNILJPK));
		PNMHKIMAJAC(LODPNJFOIBN.UIGymSelectChrDialog, "Lobby/Gym/GymSelectChrDialog", typeof(MDCBDLNMMKO));
		PNMHKIMAJAC(LODPNJFOIBN.UIGymRewardDialog, "Lobby/Gym/GymRewardDialog", typeof(ANELFMBLCMK));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarKovSettlementPanel, "DarKov/DarKovSettlementPanel", typeof(HBEJOPNGIBG));
		PNMHKIMAJAC(LODPNJFOIBN.UIESPlayerDetailsPanel, "ES/PlayerDetails/ESPlayerDetailsPanel", typeof(JDOEBBAABDG));
		PNMHKIMAJAC(LODPNJFOIBN.UIESPlayerRepositoryPanel, "ES/PlayerDetails/ESPlayerRepositoryPanel", typeof(BMPCFFFHKGM));
		PNMHKIMAJAC(LODPNJFOIBN.UIESExploreLoadingPanel, "ES/Loading/ESExploreLoadingPanel", typeof(FPAIJGFCNEP));
		PNMHKIMAJAC(LODPNJFOIBN.UIESMapLoadingPanel, "ES/Loading/ESMapLoadingPanel", typeof(LNLIFLMCFAH));
		PNMHKIMAJAC(LODPNJFOIBN.UIESSettlementPanel, "ES/Settlement/ESSettlementPanel", typeof(POFNLCEHAMH));
		PNMHKIMAJAC(LODPNJFOIBN.UIESOutsideQuestDialog, "ES/Outside/ESOutsideQuestDialog", typeof(HCHOJALMNCF));
		PNMHKIMAJAC(LODPNJFOIBN.UIESOutsideRepairComposePanel, "ES/Outside/ESOutsideRepairComposePanel", typeof(HMHPKGBJFGP));
		PNMHKIMAJAC(LODPNJFOIBN.UIESOutsideRepairDetailsDialog, "ES/Outside/ESOutsideRepairDetailsDialog", typeof(JPBNMLAOJGJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIESOutsideMainPanel, "ES/Outside/ESOutsideMainPanel", typeof(NPEKFPFJCGP), OPAIOHOAACK.DarKovMainShow);
		PNMHKIMAJAC(LODPNJFOIBN.UIESOutsideRepairCompleteDialog, "ES/Props/ESPropsComReceiveDialog", typeof(NPPFJGDDPHG));
		PNMHKIMAJAC(LODPNJFOIBN.UIESEncryptedCaseDialog, "ES/Main/ESEncryptedCaseDialog", typeof(FKCBLOEAIAC));
		PNMHKIMAJAC(LODPNJFOIBN.UIESMainPuzzleTipDialog, "ES/Main/ESMainPuzzleTipDialog", typeof(CHPABCKFBGA));
		PNMHKIMAJAC(LODPNJFOIBN.UIESOutsideExploreLvDialog, "ES/Outside/ESOutsideExploreLvDialog", typeof(PHHFLDFCGNB));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarKovOutGameAVGPanel, "ES/AVG/DarKovAVGPanel", typeof(IADNPNEBHAG));
		PNMHKIMAJAC(LODPNJFOIBN.UIESMainQuestDialog, "ES/Main/ESMainQuestDialog", typeof(HAGGHLOIKAA));
		PNMHKIMAJAC(LODPNJFOIBN.UIESOutsideTalentPanel, "ES/Talent/ESOutsideTalentPanel", typeof(NMHDNKPNEFD));
		PNMHKIMAJAC(LODPNJFOIBN.UIESOutsideTimeDialog, "ES/Outside/ESOutsideTimeDialog", typeof(JBMIBOGDJJN));
		PNMHKIMAJAC(LODPNJFOIBN.UIESOutsideStorePanel, "ES/Outside/ESOutsideStorePanel", typeof(EEDOPBBPJBL));
		PNMHKIMAJAC(LODPNJFOIBN.UIESOutsideAtlasMainPanel, "ES/Handbook/ESHandbookQuestMainPanel", typeof(OLLLIMCLPDL));
		PNMHKIMAJAC(LODPNJFOIBN.UIESOutsideAtlasSidePanel, "ES/Handbook/ESHandbookQuestSidePanel", typeof(BBENPJIKEGD));
		PNMHKIMAJAC(LODPNJFOIBN.UIESOutsideTalentResetDialog, "ES/Talent/ESOutsideTalentResetDialog", typeof(HMOFIOGIBOH));
		PNMHKIMAJAC(LODPNJFOIBN.UIESPropsComReceiveDialog, "ES/Props/ESPropsComReceiveDialog", typeof(BDEGKNEIBPP));
		PNMHKIMAJAC(LODPNJFOIBN.UIESComComparisonDialog, "ES/Props/ESComComparisonDialog", typeof(GAFHCJHIEBM));
		PNMHKIMAJAC(LODPNJFOIBN.UIESHandbookEntrancePanel, "ES/Handbook/ESHandbookEntrancePanel", typeof(MGFJIGDGPFI));
		PNMHKIMAJAC(LODPNJFOIBN.UIESHandbookPanel, "ES/Handbook/ESHandbookPanel", typeof(KGEAMPCGOGO), OPAIOHOAACK.DarKovTeamShow);
		PNMHKIMAJAC(LODPNJFOIBN.UIESHandbookProgressDialog, "ES/Handbook/ESHandbookProgressDialog", typeof(EILHFMLOAIH));
		PNMHKIMAJAC(LODPNJFOIBN.UIESMainMobilePanel, "ES/Main/ESMainMobilePanel", typeof(CONFDBJKKGK));
		PNMHKIMAJAC(LODPNJFOIBN.UIESChrAttributeDetailsDialog, "ES/PlayerDetails/ESChrAttributeDetailsDialog", typeof(OHGEOGIJLDN));
		PNMHKIMAJAC(LODPNJFOIBN.UIESChrDutyElementDetailsDialog, "ES/PlayerDetails/ESChrDutyElementDetailsDialog", typeof(OGBJOCJANPN));
		PNMHKIMAJAC(LODPNJFOIBN.UIESFormationMainPanel, "ES/Formation/ESFormationMainPanel", typeof(PEONBEDFBCO), OPAIOHOAACK.DarKovTeamShow);
		PNMHKIMAJAC(LODPNJFOIBN.UIESOutsideDecomposeDetailsDialog, "ES/Outside/ESOutsideDecomposeDetailsDialog", typeof(HLOPMCBJHGI));
		PNMHKIMAJAC(LODPNJFOIBN.UIESOutsideChrStateDialog, "ES/Outside/ESOutsideChrStateDialog", typeof(EBMACACKMGJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIESOutsideChrAttributeDetailsDialog, "ES/PlayerDetails/ESChrAttributeDetailsDialog", typeof(NDNLLENIPOA));
		PNMHKIMAJAC(LODPNJFOIBN.UIESOutsideTalentPanelV2, "ES/Talent/ESOutsideTalentPanelV2", typeof(GCMBFNJBAPD));
		PNMHKIMAJAC(LODPNJFOIBN.UIESScienceMainPanel, "ES/Science/ESScienceMainPanel", typeof(KNCAJILCDDN));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarKovCommandGMDialog, "GameCommand/DarKovCommandDialog", typeof(AIKHJJMHBFB));
		PNMHKIMAJAC(LODPNJFOIBN.UIESSeasonQuestPanel, "ES/Season/ESSeasonQuestPanel", typeof(MFFMJGLGHIJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIESScienceInfoPanel, "ES/Science/ESScienceInfoPanel", typeof(LNAKGHOPKDK));
		PNMHKIMAJAC(LODPNJFOIBN.UIESScienceLvUpDialog, "ES/Science/ESScienceLvUpDialog", typeof(HDHIJCPJHFA));
		PNMHKIMAJAC(LODPNJFOIBN.UIESScienceLvViewDialog, "ES/Science/ESScienceLvViewDialog", typeof(OOCNKGDIKOC));
		PNMHKIMAJAC(LODPNJFOIBN.UIESSeasonBattlePassPanel, "ES/Season/ESSeasonBattlePassPanel", typeof(BPMCONHAPPO));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarKovPackageDialogV2, "ES/Season/ESSeasonBattlePassPanelV2", typeof(GIMPLKCMMGO));
		PNMHKIMAJAC(LODPNJFOIBN.UIESSeasonBpUnlockDialog, "ES/Season/ESSeasonBpUnlockDialog", typeof(JLCHKJHMOFH));
		PNMHKIMAJAC(LODPNJFOIBN.UIESSeasonQuestRewardDialog, "ES/Season/ESSeasonQuestRewardDialog", typeof(IOGLFGOFJBN));
		PNMHKIMAJAC(LODPNJFOIBN.UIESScienceComposeItemDialog, "ES/Science/ESScienceComposeItemDialog", typeof(ENGJHDPDGKC));
		PNMHKIMAJAC(LODPNJFOIBN.UIESComHintItemDialog, "ES/ESComHintItemDialog", typeof(LGADMJBCICO));
		PNMHKIMAJAC(LODPNJFOIBN.UIESFormationChrSelectPanel, "ES/Formation/ESFormationChrSelectPanel", typeof(ADENGNHDFDJ), OPAIOHOAACK.DarKovTeamShow);
		PNMHKIMAJAC(LODPNJFOIBN.UIESFormationStageUpPanel, "ES/Formation/ESFormationStageUpPanel", typeof(KOEHMJHGNAO), OPAIOHOAACK.DarKovTeamShow);
		PNMHKIMAJAC(LODPNJFOIBN.UIESWeaponMainPanel, "ES/ESWeapon/ESWeaponMainPanel", typeof(EFPIIIOKCKL), OPAIOHOAACK.DarKovTeamShow);
		PNMHKIMAJAC(LODPNJFOIBN.UIESOutsideMapSelPanel, "ES/MapSel/ESOutsideMapSelPanelV2", typeof(JMLGMDABKFC));
		PNMHKIMAJAC(LODPNJFOIBN.UIESOutsideMapPanel, "ES/PlayerDetails/ESPlayerDetailsPanel", typeof(GFFFJFAAPML));
		PNMHKIMAJAC(LODPNJFOIBN.UIESMapSelProtocolSelectionPanel, "ES/MapSel/ESMapSelProtocolSelectionPanel", typeof(PNKHHBGONNB));
		PNMHKIMAJAC(LODPNJFOIBN.UIESMapSelTargetDialog, "ES/MapSel/ESMapSelTargetDialog", typeof(LLPBKHMEALP));
		PNMHKIMAJAC(LODPNJFOIBN.UIESMapSelLvRewardDialog, "ES/MapSel/ESMapSelLvRewardDialog", typeof(OCNDBJPFHJJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIESMapSelProtocolOverviewDialog, "ES/MapSel/ESMapSelProtocolOverviewDialog", typeof(PFMOFKJMHIE));
		PNMHKIMAJAC(LODPNJFOIBN.UIESMapSelTaskDialog, "ES/MapSel/ESMapSelTaskDialog", typeof(HHGHACNEFLC));
		PNMHKIMAJAC(LODPNJFOIBN.UIESMapSelActionStatementDialog, "ES/MapSel/ESMapSelActionStatementDialog", typeof(OBGFFANMBEL));
		PNMHKIMAJAC(LODPNJFOIBN.UIESOutsideMainPanelV2, "ES/Outside/ESOutsideMainPanelV2", typeof(NJKEDFPFDIH), OPAIOHOAACK.DarKovMainShow);
		PNMHKIMAJAC(LODPNJFOIBN.UIESComHintDialog, "ES/ESComHintDialog", typeof(IDJMHIDDJEE));
		PNMHKIMAJAC(LODPNJFOIBN.UIESOutsideMapSelRemindDialog, "ES/Outside/ESOutsideMapSelRemindDialog", typeof(ENJDLKFBKHJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIESSeasonOpenDialog, "ES/Season/ESSeasonOpenDialogV2", typeof(KGIJNGNDNDE));
		PNMHKIMAJAC(LODPNJFOIBN.UIESSeasonQuestGunTaskDialog, "ES/Season/ESSeasonQuestGunTaskDialog", typeof(IGDPGDJMFNG));
		PNMHKIMAJAC(LODPNJFOIBN.UIESWeaponReceiveDialog, "ES/ESWeapon/ESWeaponReceiveDialog", typeof(FDAFJEAFFIK));
		PNMHKIMAJAC(LODPNJFOIBN.UIESWeaponPluginPanel, "ES/ESWeapon/ESWeaponPluginPanel", typeof(GHKDIHOMDOO));
		PNMHKIMAJAC(LODPNJFOIBN.UIESOutsideTutorialEntrancePanel, "ES/Outside/ESOutsideTutorialEntrancePanel", typeof(ADNMNIDDNDO));
		PNMHKIMAJAC(LODPNJFOIBN.UIESSettingPanel, "ES/Setting/ESSettingPanel", typeof(BAJELJENAFD));
		PNMHKIMAJAC(LODPNJFOIBN.UIESComEnemyInfoDialog, "ES/ESComEnemyInfoDialog", typeof(BHDILCOGMIB));
		PNMHKIMAJAC(LODPNJFOIBN.UIESMainWeaponReceiveDialog, "ES/Main/ESMainWeaponReceiveDialog", typeof(JKKMFKEACJD));
		PNMHKIMAJAC(LODPNJFOIBN.UIChrEsSkillInfoDialog, "ES/PlayerDetails/ESSkillInfoDialog", typeof(LNKECKJMGMA));
		PNMHKIMAJAC(LODPNJFOIBN.UIESSettingTipDialog, "ES/Setting/ESSettingTipDialog", typeof(IEOCDNKBDHL));
		PNMHKIMAJAC(LODPNJFOIBN.UIESSeasonBattlePassBoughtDialog, "ES/Season/ESSeasonBattlePassBoughtDialog", typeof(OGHAAFBLCII));
		PNMHKIMAJAC(LODPNJFOIBN.UIESSeasonBpLevelUpDialog, "BattlePass/BattlePassLevelUpDialogV3", typeof(EPJLILAJCBE));
		PNMHKIMAJAC(LODPNJFOIBN.UIESSeasonBpRewardBoxDialog, "BattlePass/BattlePassRewardBoxDialog", typeof(COCLKFHNABG));
		PNMHKIMAJAC(LODPNJFOIBN.UIESSeasonBpReceiveDialog, "ES/Season/ESSeasonBattlePassReceiveDialog", typeof(GKCNOGAMLCC));
		PNMHKIMAJAC(LODPNJFOIBN.UIESSettlementPauseDialog, "ES/Settlement/ESSettlementPauseDialog", typeof(MLCLNMMNHBG));
		PNMHKIMAJAC(LODPNJFOIBN.UIDarKovAVGBacklogDialog, "ES/AVG/ESAVG3DLogDialog", typeof(HDMHEILJDCE));
		PNMHKIMAJAC(LODPNJFOIBN.UIESMainSumitPropsDialog, "ES/Main/ESMainSumitPropsPanel", typeof(EHJOPOGIELD));
		PNMHKIMAJAC(LODPNJFOIBN.UIESHandbookGunStoryDialog, "ES/Handbook/ESHandbookGunStoryDialog", typeof(HINDPHPEKON));
		PNMHKIMAJAC(LODPNJFOIBN.UIESMapExploreDialog, "ES/PlayerDetails/ESMapExploreDialog", typeof(FHGELBGJNHJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIESFormationWeaponPanelV2, "ES/ESWeapon/ESFormationWeaponPanelV2", typeof(MNDNNNEEHMK), OPAIOHOAACK.DarKovTeamShow);
		PNMHKIMAJAC(LODPNJFOIBN.UIESWeaponLvExplainDialog, "ES/ESWeapon/ESWeaponLvExplainDialog", typeof(PPPFPMJPBJI));
		PNMHKIMAJAC(LODPNJFOIBN.UIESWeaponLvUpWindowDialog, "ES/ESWeapon/ESWeaponLvUpWindowDialog", typeof(IMEOODLKAGA));
		PNMHKIMAJAC(LODPNJFOIBN.UIESWorldLevelDetailsDialog, "ES/WorldLevel/ESWorldLevelDetailsDialog", typeof(IMEIKCBBMKF));
		PNMHKIMAJAC(LODPNJFOIBN.UIESWorldLevelUpgradeDialog, "ES/WorldLevel/ESWorldLevelUpgradeDialog", typeof(DPOBNIFADII));
		PNMHKIMAJAC(LODPNJFOIBN.UIESWeaponStarUpWindowDialog, "ES/ESWeapon/ESWeaponStarUpWindowDialog", typeof(BOFKJJNDEHK));
		PNMHKIMAJAC(LODPNJFOIBN.UIESWeaponStarUpSuccessDialog, "ES/ESWeapon/ESWeaponStarUpSuccessDialog", typeof(PBDDOMNMCPB));
		PNMHKIMAJAC(LODPNJFOIBN.UIESWeaponSkillInfoDialog, "ES/ESWeapon/ESWeaponSkillInfoDialog", typeof(EGDPJDFOHPK));
		PNMHKIMAJAC(LODPNJFOIBN.UIESSettlementEndPanel, "ES/Settlement/ESSettlementEndPanel", typeof(HDCOOGJKKBO));
		PNMHKIMAJAC(LODPNJFOIBN.UIESSettlementEndSharePanel, "ES/Settlement/ESSettlementEndShareDialog", typeof(APDLGFBNGBI));
		PNMHKIMAJAC(LODPNJFOIBN.UIESComRefreshHintDialog, "ES/ESComRefreshHintDialog", typeof(INFOLCMCCHM));
		PNMHKIMAJAC(LODPNJFOIBN.UIESComRefreshHint2Dialog, "ES/ESComRefreshHintDialog", typeof(INFOLCMCCHM));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyEditESTrophiePanel, "Lobby/LobbyEditESTrophiePanel", typeof(FKFHEBLJJDJ));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyESBPBuyDialog, "Lobby/ES/LobbyESBPBuyDialog", typeof(CLHFGGBMMKA));
		PNMHKIMAJAC(LODPNJFOIBN.UILobbyESMedalShowPanel, "Lobby/ES/LobbyESMedalShowPanel", typeof(EBNHDJPMEDP));
		PNMHKIMAJAC(LODPNJFOIBN.UIAgentMainPanel, "ActivityTheme_A/Agent/AgentMainPanel", typeof(MCPACPJMHNI));
		PNMHKIMAJAC(LODPNJFOIBN.UIESWeaponSkinMainPanel, "ES/ESWeapon/ESWeaponSkinMainPanel", typeof(HBDBKHIDHKK), OPAIOHOAACK.DarKovTeamShow);
		PNMHKIMAJAC(LODPNJFOIBN.UIESWeaponSkinChrChangeDialog, "ES/ESWeapon/ESWeaponSkinChrChangeDialog", typeof(NBDOLFOBKKP));
		PNMHKIMAJAC(LODPNJFOIBN.UIESHandbookKillEffectVideoDialog, "ES/Handbook/ESHandbookKillEffectVideoDialog", typeof(CAMJOBJEOLF));
		PNMHKIMAJAC(LODPNJFOIBN.UIGymPauseDialog, "Lobby/Gym/GymPauseDialog", typeof(NOEOIMHGDBK));
		PNMHKIMAJAC(LODPNJFOIBN.UIGymSettlementDialog, "Lobby/Gym/GymSettlementDialog", typeof(ADIKKCHCGNJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIESLotteryProbabilityDialog, "ES/Lottery/ESLotteryProbabilityDialog", typeof(NMKKINMABNA));
		PNMHKIMAJAC(LODPNJFOIBN.UIESLotteryDialog, "ES/Lottery/ESLotteryDialog", typeof(OLIIKHPCCCM));
		PNMHKIMAJAC(LODPNJFOIBN.UIESComDialog, "ES/ESComDialog", typeof(CEPFGOGEGON.FOLBOJEEELJ));
		PNMHKIMAJAC(LODPNJFOIBN.UIESComReplenishDiamondDialog, "ES/ESComDialog", typeof(HPFBHCMJPFD));
		PNMHKIMAJAC(LODPNJFOIBN.UIESComDescriptionDialog, "ES/ESComDescriptionDialog", typeof(GLOLBHGDAFF));
		PNMHKIMAJAC(LODPNJFOIBN.UIESComTodayTipsDialog, "ES/ESComTodayTipsDialog", typeof(JBJDAHEKFPF));
		PNMHKIMAJAC(LODPNJFOIBN.UIESLotteryReceiveDialog, "ES/Props/ESPropsComReceiveDialog", typeof(LDMENBGKIJH));
		PNMHKIMAJAC(LODPNJFOIBN.UIESPushDialog, "ES/Push/ESPushDialog", typeof(FHBGEBDOHNC));
		PNMHKIMAJAC(LODPNJFOIBN.UIESWeaponShowPanel, "ES/ESWeapon/ESWeaponShowPanel", typeof(PIGPPHFINBI), OPAIOHOAACK.DarKovTeamShow);
		PNMHKIMAJAC(LODPNJFOIBN.UIStoreDetachableFurnitureBuyHintDialog, "StoreExchange/StoreAppearancePartBuyHintDialog", typeof(GJGFLHPKHMM));
		PNMHKIMAJAC(LODPNJFOIBN.UIRepositoryBoxOpenDialog, "Repository/RepositoryBoxOpenDialog", typeof(JFMGGOPPDHO));
		PNMHKIMAJAC(LODPNJFOIBN.UIESComHintItemTodayTipsDialog, "ES/ESComTodayItemTipsDialog", typeof(OJFIFGCJIJE));
		PNMHKIMAJAC(LODPNJFOIBN.UIESScienceComposeEquipChooseDialog, "ES/Science/ESScienceComposeEquipChooseDialog", typeof(DDMKOEDEEMA));
	}

	public bool NHBKFPJPKDB()
	{
		if (PPKLHEAMALN.TryGetValue(OFPKOLFGBEM.SystemLoadScene, out var value))
		{
			return value.LLBFHOCCPKL() != null;
		}
		return false;
	}

	private bool FKIFEMAOPOK(int IHCHOJFOAAJ, bool NKMHJCKPONM = false, object AAKOKEIHKDG = null, Action EKKHGACDHMG = null, Action DAHPFBAFNNB = null)
	{
		HGOJNOIPBOH CS_0024_003C_003E8__locals48 = new HGOJNOIPBOH();
		CS_0024_003C_003E8__locals48._003C_003E4__this = this;
		CS_0024_003C_003E8__locals48.id = IHCHOJFOAAJ;
		CS_0024_003C_003E8__locals48.cleanUIStack = NKMHJCKPONM;
		CS_0024_003C_003E8__locals48.addParams = AAKOKEIHKDG;
		CS_0024_003C_003E8__locals48.action = EKKHGACDHMG;
		CS_0024_003C_003E8__locals48.failCallback = DAHPFBAFNNB;
		if (CS_0024_003C_003E8__locals48.id == 1)
		{
			Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
			CS_0024_003C_003E8__locals48.failCallback?.Invoke();
			return true;
		}
		if (CS_0024_003C_003E8__locals48.id == 32007)
		{
			Singleton<FBMILMFLJFI>.Instance.GEIOABBAJIF();
			CS_0024_003C_003E8__locals48.failCallback?.Invoke();
			return true;
		}
		if (CS_0024_003C_003E8__locals48.id == 18001 && !Singleton<KILGDGPEMBF>.Instance.EPFDPEIEDBM())
		{
			Singleton<KILGDGPEMBF>.Instance.HKGFONIOFDM((int errorCode) =>
			{
				if (errorCode == -1000001)
				{
					CS_0024_003C_003E8__locals48._003C_003E4__this.NJFOFENMJHP(CS_0024_003C_003E8__locals48.id, CS_0024_003C_003E8__locals48.cleanUIStack, CS_0024_003C_003E8__locals48.addParams, CS_0024_003C_003E8__locals48.action, null, CS_0024_003C_003E8__locals48.failCallback);
				}
				else
				{
					CS_0024_003C_003E8__locals48.failCallback?.Invoke();
				}
			});
			return true;
		}
		if (CS_0024_003C_003E8__locals48.id == 21001)
		{
			if (MDEMDFINAHI(CS_0024_003C_003E8__locals48.id))
			{
				Singleton<BGOLELMCJCK>.Instance.ELEDMLNOOIE();
			}
			CS_0024_003C_003E8__locals48.failCallback?.Invoke();
			return true;
		}
		JIPGEIIMFKB dataById = LKPKEOCIFAI.DNAILGKOLMK.GetDataById(CS_0024_003C_003E8__locals48.id);
		if (dataById.DPDJOFEMJFE == 1302)
		{
			if (MDEMDFINAHI(CS_0024_003C_003E8__locals48.id))
			{
				if (uint.TryParse(dataById.JJJJFNFNCAI, out var result))
				{
					Singleton<DFPIPJGBAHF>.Instance.MOEEIJKEIHH(result);
				}
				else
				{
					Singleton<DFPIPJGBAHF>.Instance.MOEEIJKEIHH();
				}
			}
			CS_0024_003C_003E8__locals48.failCallback?.Invoke();
			return true;
		}
		if (dataById.DPDJOFEMJFE == 32000)
		{
			string[] array = dataById.FJOHFBDLKDH.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			bool flag = false;
			string[] array2 = array;
			for (int num = 0; num < array2.Length; num++)
			{
				if (int.TryParse(array2[num], out var result2) && result2 != CS_0024_003C_003E8__locals48.id)
				{
					JIPGEIIMFKB dataById2 = LKPKEOCIFAI.DNAILGKOLMK.GetDataById(result2);
					if (dataById2 != null && uint.TryParse(dataById2.FJOHFBDLKDH, out var result3) && result3 != 0 && Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(result3))
					{
						NJFOFENMJHP(result2, CS_0024_003C_003E8__locals48.cleanUIStack, CS_0024_003C_003E8__locals48.addParams, CS_0024_003C_003E8__locals48.action, null, CS_0024_003C_003E8__locals48.failCallback);
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				CS_0024_003C_003E8__locals48.failCallback?.Invoke();
			}
			return true;
		}
		if (CS_0024_003C_003E8__locals48.id == 13001)
		{
			if (Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE(29101))
			{
				return true;
			}
			if (Singleton<AFAFONNFOPA>.Instance.LKGHDPDFPGJ())
			{
				Singleton<AFAFONNFOPA>.Instance.JHNLMAPOJPH((int ret) =>
				{
					if (ret == -1000001)
					{
						Singleton<AFAFONNFOPA>.Instance.HAIOFEPBHKH();
					}
				});
			}
			else
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(113047));
			}
			CS_0024_003C_003E8__locals48.failCallback?.Invoke();
			return true;
		}
		if (CS_0024_003C_003E8__locals48.id == 32017)
		{
			Singleton<FBMILMFLJFI>.Instance.LPIJPIACNIL();
			CS_0024_003C_003E8__locals48.failCallback?.Invoke();
			return true;
		}
		if (dataById.DPDJOFEMJFE == 32012)
		{
			GGGAFHPABML CS_0024_003C_003E8__locals50 = new GGGAFHPABML();
			CS_0024_003C_003E8__locals50.argsArray = dataById.FJOHFBDLKDH.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
			if (CS_0024_003C_003E8__locals50.argsArray.Length != 1)
			{
				LoggerHelper.Error($"id = {CS_0024_003C_003E8__locals48.id}的跳转强制需要一个参数，检查");
				CS_0024_003C_003E8__locals48.failCallback?.Invoke();
				return true;
			}
			if (!MDEMDFINAHI(CS_0024_003C_003E8__locals48.id))
			{
				CS_0024_003C_003E8__locals48.failCallback?.Invoke();
				return true;
			}
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(int.Parse(CS_0024_003C_003E8__locals50.argsArray[0]));
			if (eOICOPLMKAL == null)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(160211, eOICOPLMKAL.KHPNDKKKENF.LOFOELMBDBM));
				CS_0024_003C_003E8__locals48.failCallback?.Invoke();
				return true;
			}
			CS_0024_003C_003E8__locals50.paramsList = new int[2]
			{
				int.Parse(CS_0024_003C_003E8__locals50.argsArray[0]),
				1
			};
			if (LobbyHelper.OKCKBGDBJJG())
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CEIHKPENCBM(() =>
				{
					Singleton<CBKFICBBIIB>.Instance.FFFEOHGFKFF(NNGPNIPJDPC: true);
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.BKEIGEDHOGF(() =>
					{
						LGDFEOCODBA(CS_0024_003C_003E8__locals50.argsArray, CS_0024_003C_003E8__locals50.paramsList);
					});
					Singleton<FBMILMFLJFI>.Instance.CPJMIPAOJBJ();
				});
			}
			else
			{
				LGDFEOCODBA(CS_0024_003C_003E8__locals50.argsArray, CS_0024_003C_003E8__locals50.paramsList);
			}
			CS_0024_003C_003E8__locals48.failCallback?.Invoke();
			return true;
		}
		return false;
	}

	public bool KMKDHDLJMKE()
	{
		return Singleton<MBHDLHCPHHN>.Instance.KMKDHDLJMKE();
	}

	public void KHMPKLBOKIJ(bool GMAAODLDPNI = false, float LMPKNNDBFFF = 0.1f)
	{
		FAKLLNOLDDO();
		EMKAHBGLMBE = LMPKNNDBFFF;
		AAEINPJCBHF = false;
		AGMGLEDOLGE = LMPKNNDBFFF;
		if (!OEHACFNGMKK)
		{
			KEJALOAGAKE.KMHJKMNJIEH(0f);
			OEHACFNGMKK = GMAAODLDPNI;
		}
	}

	public void JNCAIEFNEGJ(bool NMBFAHLNFFF)
	{
		if (NKLIIDBBFEL(OFPKOLFGBEM.Tutorial) is MBDBIPHJHII mBDBIPHJHII)
		{
			mBDBIPHJHII.JNCAIEFNEGJ(NMBFAHLNFFF);
		}
	}

	public void NDAENNBGIOH(bool NMBFAHLNFFF)
	{
		if (HEIOOKIDKGC != null)
		{
			HEIOOKIDKGC?.gameObject.SetActive(NMBFAHLNFFF);
		}
	}

	public static void FKCEBIAEDAC(List<CPCHHGOFGPK.DFADGOHHMJC> NMADCNHILHG)
	{
		if (NMADCNHILHG == null || NMADCNHILHG.Count <= 0)
		{
			return;
		}
		Dictionary<uint, uint> dictionary = null;
		foreach (CPCHHGOFGPK.DFADGOHHMJC item in NMADCNHILHG)
		{
			PGCEMCDNEJI pGCEMCDNEJI = item?.FFHELMIJJNE;
			if (pGCEMCDNEJI == null)
			{
				continue;
			}
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(pGCEMCDNEJI.HFECNFHCGGM);
			if (oIJFLKHENML != null && AEPAJHMCKDM.MBPEOOPJKMP(oIJFLKHENML.PAPJDGEPNMB))
			{
				if (dictionary == null)
				{
					dictionary = new Dictionary<uint, uint>();
				}
				if (dictionary.ContainsKey(pGCEMCDNEJI.HFECNFHCGGM))
				{
					dictionary.get_Item(pGCEMCDNEJI.HFECNFHCGGM) += pGCEMCDNEJI.MBDABOECGJH;
				}
				else
				{
					dictionary.set_Item(pGCEMCDNEJI.HFECNFHCGGM, pGCEMCDNEJI.MBDABOECGJH);
				}
			}
		}
		if (dictionary != null && dictionary.Count > 0)
		{
			PDOCNHDPILG.BNJHKHKPCJD(dictionary);
		}
	}

	public List<CEPFGOGEGON.MCCHHLJGDBF> NPCADFMPBII(OFPKOLFGBEM EPCAPMFKLCA = OFPKOLFGBEM.Default)
	{
		if (PPKLHEAMALN.TryGetValue(EPCAPMFKLCA, out var value))
		{
			return value.FAOKMNEEOFH.LDJHLIEIMHJ().ToList();
		}
		return null;
	}

	public bool NGCAGEAEIFE(JIPGEIIMFKB HJDGGGCNJIA, object FLHOCFEHHOH = null)
	{
		if ((HJDGGGCNJIA.MEEEPLDGHBJ == 3001 || HJDGGGCNJIA.MEEEPLDGHBJ == 3002) && !Singleton<AFAFONNFOPA>.Instance.LKGHDPDFPGJ())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(113047));
			return true;
		}
		if (HJDGGGCNJIA.MEEEPLDGHBJ == 5002 && !Singleton<AGGGDPHMFMI>.Instance.MPFMAJLCFGE())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260044));
			return true;
		}
		if (HJDGGGCNJIA.MEEEPLDGHBJ == 1309)
		{
			if (string.IsNullOrEmpty(HJDGGGCNJIA.FJOHFBDLKDH))
			{
				Singleton<CBKFICBBIIB>.Instance.OAOIOBPIPME = true;
				Singleton<CBKFICBBIIB>.Instance.FFFEOHGFKFF(NNGPNIPJDPC: false);
				Singleton<CBKFICBBIIB>.Instance.KMGOFAIELJB = true;
				if (Singleton<CBKFICBBIIB>.Instance.EBDAJHPEPAB != 0)
				{
					Singleton<CBKFICBBIIB>.Instance.HKJGFPBNLAN(Singleton<CBKFICBBIIB>.Instance.EBDAJHPEPAB);
				}
				else
				{
					Singleton<CBKFICBBIIB>.Instance.HKJGFPBNLAN(1017u);
				}
			}
			else
			{
				bool flag = false;
				uint num = Convert.ToUInt32(HJDGGGCNJIA.FJOHFBDLKDH);
				List<EOICOPLMKAL> list = Singleton<JPNCPBHPNLA>.Instance.LAEOEPCIFMP();
				for (int i = 0; i < list.Count; i++)
				{
					if (list.get_Item(i).OMPKIALFHKL == num)
					{
						Singleton<CBKFICBBIIB>.Instance.OAOIOBPIPME = true;
						Singleton<CBKFICBBIIB>.Instance.FFFEOHGFKFF(NNGPNIPJDPC: false);
						Singleton<CBKFICBBIIB>.Instance.KMGOFAIELJB = true;
						Singleton<CBKFICBBIIB>.Instance.HKJGFPBNLAN(num);
						if (Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM != null && Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM.EOICOPLMKAL.OMPKIALFHKL != num)
						{
							Singleton<CBKFICBBIIB>.Instance.CEIIPPLLHKO = true;
							Singleton<CBKFICBBIIB>.Instance.MGNJLPBGFIN = Singleton<CBKFICBBIIB>.Instance.MHEAOAACHEJ();
							LoungeHelper.JPDJAOLLJPE.KIIFJBIDENC("");
							Singleton<IMKEPHDNLPG>.Instance.CDODJDILIDJ(num);
							Singleton<CBKFICBBIIB>.Instance.EIIDELNOANF();
							LoungeHelper.OKCIGDAPKMO.CameraObj.BKJOMOAMDFM();
							LoungeHelper.OKCIGDAPKMO.CameraObj.ELCFALOJNOP();
						}
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					Singleton<CBKFICBBIIB>.Instance.OAOIOBPIPME = false;
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(300062));
					return true;
				}
			}
		}
		if (HJDGGGCNJIA.MEEEPLDGHBJ == 1310)
		{
			uint num2 = Convert.ToUInt32(HJDGGGCNJIA.FJOHFBDLKDH);
			if (FLHOCFEHHOH is Dictionary<uint, uint> dictionary)
			{
				uint value = 0u;
				dictionary?.TryGetValue(1u, out value);
				if (value == 1)
				{
					num2 = Singleton<JPNCPBHPNLA>.Instance.DNGCDPOAHFN(num2);
				}
			}
			bool flag2 = false;
			List<EOICOPLMKAL> list2 = Singleton<JPNCPBHPNLA>.Instance.LAEOEPCIFMP();
			for (int j = 0; j < list2.Count; j++)
			{
				if (list2.get_Item(j).OMPKIALFHKL == num2)
				{
					Singleton<CBKFICBBIIB>.Instance.OAOIOBPIPME = true;
					Singleton<CBKFICBBIIB>.Instance.FFFEOHGFKFF(NNGPNIPJDPC: false);
					Singleton<CBKFICBBIIB>.Instance.KMGOFAIELJB = true;
					Singleton<CBKFICBBIIB>.Instance.HKJGFPBNLAN(num2);
					if (Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM != null && Singleton<IMKEPHDNLPG>.Instance.JGEMOIFMFNM.EOICOPLMKAL.OMPKIALFHKL != num2)
					{
						Singleton<CBKFICBBIIB>.Instance.CEIIPPLLHKO = true;
						Singleton<CBKFICBBIIB>.Instance.MGNJLPBGFIN = Singleton<CBKFICBBIIB>.Instance.MHEAOAACHEJ();
						LoungeHelper.JPDJAOLLJPE.KIIFJBIDENC("");
						Singleton<IMKEPHDNLPG>.Instance.CDODJDILIDJ(num2);
						Singleton<CBKFICBBIIB>.Instance.EIIDELNOANF();
						LoungeHelper.OKCIGDAPKMO.CameraObj.BKJOMOAMDFM();
						LoungeHelper.OKCIGDAPKMO.CameraObj.ELCFALOJNOP();
					}
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				Singleton<CBKFICBBIIB>.Instance.OAOIOBPIPME = false;
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(300062));
				return true;
			}
		}
		if (HJDGGGCNJIA.MEEEPLDGHBJ == 2001 && !Singleton<IPEDFCLPJCD>.Instance.PFMNDNAEFAH)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(226));
			Singleton<KILGDGPEMBF>.Instance.HFFDIMCMJFJ(3u, (int ret) =>
			{
				if (ret == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
				{
					Singleton<IPEDFCLPJCD>.Instance.GHGILLEHCGO();
				}
			});
			return true;
		}
		if (HJDGGGCNJIA.MEEEPLDGHBJ == 1202)
		{
			List<int> list3 = new List<int>();
			string text = HJDGGGCNJIA.FJOHFBDLKDH;
			if (!string.IsNullOrEmpty(text))
			{
				string[] array = text.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
				foreach (string s in array)
				{
					list3.Add(int.Parse(s));
				}
			}
			if (list3.Count >= 1 && (list3.get_Item(0) == 79 || list3.get_Item(0) == 80) && Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() == 0)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(60017));
				return true;
			}
		}
		if (HJDGGGCNJIA.MEEEPLDGHBJ == 2804)
		{
			string text2 = HJDGGGCNJIA.FJOHFBDLKDH;
			string[] array2 = text2.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
			if (array2.Length < 6)
			{
				LoggerHelper.Error(text2 + "这个跳转需要6个参数" + HJDGGGCNJIA.IHCHOJFOAAJ);
			}
			uint jBNLGMDCFFI = uint.Parse(array2[0]);
			uint bBADBPKMNDA = uint.Parse(array2[1]);
			uint kDABBICNPDJ = uint.Parse(array2[2]);
			uint bOCEKKAKHEI = uint.Parse(array2[3]);
			bool aDGCCLLCBMP = uint.Parse(array2[5]) == 1;
			JJCFFMGBEKM.KCBFGEINABP(jBNLGMDCFFI, kDABBICNPDJ, bBADBPKMNDA, bOCEKKAKHEI, aDGCCLLCBMP);
			return true;
		}
		if (HJDGGGCNJIA.MEEEPLDGHBJ == 32001 || HJDGGGCNJIA.MEEEPLDGHBJ == 32002 || HJDGGGCNJIA.MEEEPLDGHBJ == 32003)
		{
			if (uint.TryParse(HJDGGGCNJIA.FJOHFBDLKDH, out var result))
			{
				HFKAEGCLGKO.GGIGDNCIECH(result);
				return true;
			}
			LoggerHelper.Error($"无法跳转，请检查配置: Id[{HJDGGGCNJIA.IHCHOJFOAAJ}] Args[{HJDGGGCNJIA.FJOHFBDLKDH}]");
			return true;
		}
		if (HJDGGGCNJIA.MEEEPLDGHBJ == 3201)
		{
			CBLHNAADKHA.ONABOELMJHO();
			return true;
		}
		return false;
	}

	public JMONJFCHFJH PCHNMCFJEOA(int NEJIDECLNML, object LCHDHKPOFMB = null, uint LLJIFEFPMKN = 0u, OFPKOLFGBEM EPCAPMFKLCA = OFPKOLFGBEM.Default, bool KOIOGLNOFPH = false, bool CEHPAIFMFEJ = false, Action LBMGENDDBAI = null, bool DJENJBHGKFH = true)
	{
		if (PPKLHEAMALN.TryGetValue(EPCAPMFKLCA, out var value))
		{
			GMLPMNKCHCO gMLPMNKCHCO = GIOHFGPNNHN(NEJIDECLNML);
			if (gMLPMNKCHCO != null)
			{
				return value.MOEEIJKEIHH(gMLPMNKCHCO, new CEPFGOGEGON.BMHIBLOJGNF(LLJIFEFPMKN, LCHDHKPOFMB, DJENJBHGKFH), FFLOBPPFHPI: false, CEHPAIFMFEJ: false, KOIOGLNOFPH, LBMGENDDBAI, GDMPOHLKMKH: true);
			}
		}
		return null;
	}

	public CEPFGOGEGON NKLIIDBBFEL(OFPKOLFGBEM EPCAPMFKLCA)
	{
		if (PPKLHEAMALN.TryGetValue(EPCAPMFKLCA, out var value))
		{
			return value;
		}
		return null;
	}

	private void PNMHKIMAJAC(LODPNJFOIBN CAKBDGLDCDB, string LJOKKHADJFE, Type PAPJDGEPNMB, OPAIOHOAACK PNLEBMAMMPF = OPAIOHOAACK.None)
	{
		PNMHKIMAJAC((int)CAKBDGLDCDB, LJOKKHADJFE, PAPJDGEPNMB, PNLEBMAMMPF);
	}

	public void KBAGILGNMEG(bool NMBFAHLNFFF)
	{
		if (NMBFAHLNFFF)
		{
			if (BOLJNANAMIJ == null)
			{
				BOLJNANAMIJ = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Darkzone/DarkZoneTeamCharacterCanvas.prefab");
				BOLJNANAMIJ.name = "DarkZoneTeamCharacterCanvas";
				DAFEGDODBNM = BOLJNANAMIJ.transform.Find("UICharacterCamera").GetComponent<Camera>();
				Singleton<MBHDLHCPHHN>.Instance.EAFKOLJEMLL(Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB.OCBKAFDGGAJ());
				DAFEGDODBNM.GetUniversalAdditionalCameraData().renderPostProcessing = true;
				DAFEGDODBNM.GetUniversalAdditionalCameraData().requiresDepthTexture = true;
				DAFEGDODBNM.GetUniversalAdditionalCameraData().needAlpha = false;
			}
		}
		else if (BOLJNANAMIJ != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BOLJNANAMIJ);
			BOLJNANAMIJ = null;
		}
	}

	private void FGIGFEIJEMG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		foreach (KeyValuePair<OFPKOLFGBEM, CEPFGOGEGON> item in PPKLHEAMALN)
		{
			item.Value.FGIGFEIJEMG();
		}
	}

	public override void HIMGLOBHPPI()
	{
		base.HIMGLOBHPPI();
		foreach (KeyValuePair<OFPKOLFGBEM, CEPFGOGEGON> item in PPKLHEAMALN)
		{
			item.Value.Update();
		}
		if (!PPMCGHCHDOA && !AAEINPJCBHF)
		{
			EMKAHBGLMBE -= Time.deltaTime;
			KEJALOAGAKE.KMHJKMNJIEH(1f - EMKAHBGLMBE / AGMGLEDOLGE);
			if (EMKAHBGLMBE <= 0f)
			{
				AAEINPJCBHF = true;
			}
		}
		if (!PPMCGHCHDOA && !MLIOBKPNLPJ)
		{
			EMKAHBGLMBE -= Time.deltaTime;
			KEJALOAGAKE.KMHJKMNJIEH(EMKAHBGLMBE / DKNAFMFKNAL);
			if (EMKAHBGLMBE <= 0f)
			{
				MLIOBKPNLPJ = true;
			}
		}
	}

	public void CFPLPPJHHFG(bool NMBFAHLNFFF)
	{
		Singleton<MBHDLHCPHHN>.Instance.GNMKNEAOFMB(NMBFAHLNFFF);
	}

	public CEPFGOGEGON.MCCHHLJGDBF MGCENNJICGN(OFPKOLFGBEM EPCAPMFKLCA = OFPKOLFGBEM.Default)
	{
		CEPFGOGEGON.MCCHHLJGDBF result = null;
		if (PPKLHEAMALN.TryGetValue(EPCAPMFKLCA, out var value))
		{
			result = value.MGCENNJICGN();
		}
		return result;
	}

	public void GCMPDPMGDHN(int NEJIDECLNML, OFPKOLFGBEM EPCAPMFKLCA = OFPKOLFGBEM.Default)
	{
		NLDOADIGHNG(NEJIDECLNML, EPCAPMFKLCA, KOIOGLNOFPH: true);
	}

	public void EBBLDIHOAAK(LODPNJFOIBN GLNJNOOOMHP)
	{
		EBBLDIHOAAK((int)GLNJNOOOMHP);
	}

	public void BOOABMPEHEN(object AGFOOEIJDHF, bool BKLEAJMEDPM, bool GGLHMFPIOKG)
	{
		if (!LDJCJHEACEO(AGFOOEIJDHF))
		{
			return;
		}
		bool flag = BKLEAJMEDPM & GGLHMFPIOKG;
		if (PPMCGHCHDOA != BKLEAJMEDPM || FBAFFEAKGIJ != flag)
		{
			if (!PPMCGHCHDOA & BKLEAJMEDPM)
			{
				DMLGKMPANIH = KEJALOAGAKE.HGLGCNGMJHM;
			}
			PPMCGHCHDOA = BKLEAJMEDPM;
			FBAFFEAKGIJ = flag;
			KEJALOAGAKE.LHFEBFMEKBN(flag ? 0f : DMLGKMPANIH);
		}
	}

	public JMONJFCHFJH NLDOADIGHNG(int NEJIDECLNML, OFPKOLFGBEM EPCAPMFKLCA = OFPKOLFGBEM.Default, bool KOIOGLNOFPH = false)
	{
		if (PPKLHEAMALN.TryGetValue(EPCAPMFKLCA, out var value))
		{
			return value.NLDOADIGHNG(NEJIDECLNML, KOIOGLNOFPH);
		}
		return null;
	}

	[AsyncStateMachine(typeof(AFKEMJPPNMH))]
	public UniTaskVoid CMEKMJCLAOD()
	{
		AFKEMJPPNMH stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003Et__builder = AsyncUniTaskVoidMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void CDKNLJENFCO()
	{
		if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is BHCPPIICEPK)
		{
			EFKBALBLACF();
		}
		else
		{
			OALFCOELJJL();
		}
	}

	public T AHNACJKKOOC<T>(LODPNJFOIBN NEJIDECLNML, OFPKOLFGBEM EPCAPMFKLCA = OFPKOLFGBEM.Default) where T : class
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid field token*/;
	}

	public override void AOLIBMFIGEL()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1135u, JFDGDBJLMHI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1152u, FGIGFEIJEMG);
		base.AOLIBMFIGEL();
	}

	public Camera HJHBDOIFGHJ(OFPKOLFGBEM EPCAPMFKLCA)
	{
		return NKLIIDBBFEL(EPCAPMFKLCA)?.NJGOAIEBIIC().rootCanvas.worldCamera;
	}

	public JMONJFCHFJH COEDIAPMHBB(LODPNJFOIBN GLNJNOOOMHP, object LCHDHKPOFMB = null, uint LLJIFEFPMKN = 0u, OFPKOLFGBEM EPCAPMFKLCA = OFPKOLFGBEM.Default, Action LBMGENDDBAI = null, Action MLKMDFKFHGE = null)
	{
		return COEDIAPMHBB((int)GLNJNOOOMHP, LCHDHKPOFMB, LLJIFEFPMKN, EPCAPMFKLCA, KOIOGLNOFPH: false, CEHPAIFMFEJ: false, LBMGENDDBAI, DJENJBHGKFH: true, MLKMDFKFHGE);
	}

	public override void CLOLOIGJNFF()
	{
		base.CLOLOIGJNFF();
		HDINIGDEILP.Clear();
		POIPEGMELCB();
		GDBMNJKDJKD();
		KHJLPKEOFDI();
		KEPCFEKAHOD();
		KEJALOAGAKE = new ACDNINCMGFC(PKOABFKOMGC, JHAFBKHIPOD: true);
	}

	private void GDBMNJKDJKD()
	{
		PPKLHEAMALN.Clear();
		PPKLHEAMALN.Add(OFPKOLFGBEM.PrefabPoolRoot, new CEPFGOGEGON(this, OFPKOLFGBEM.PrefabPoolRoot));
		PPKLHEAMALN.Add(OFPKOLFGBEM.Default, new CEPFGOGEGON(this, OFPKOLFGBEM.Default));
		PPKLHEAMALN.Add(OFPKOLFGBEM.BattleUI, new CEPFGOGEGON(this, OFPKOLFGBEM.BattleUI));
		PPKLHEAMALN.Add(OFPKOLFGBEM.Tutorial, new MBDBIPHJHII(this, OFPKOLFGBEM.Tutorial));
		PPKLHEAMALN.Add(OFPKOLFGBEM.CutScene, new CEPFGOGEGON(this, OFPKOLFGBEM.CutScene));
		PPKLHEAMALN.Add(OFPKOLFGBEM.SystemPopMessage, new PDOCNHDPILG.GJGAGEHGFFM(this, OFPKOLFGBEM.SystemPopMessage));
		PPKLHEAMALN.Add(OFPKOLFGBEM.SystemInfo, new CEPFGOGEGON(this, OFPKOLFGBEM.SystemInfo));
		PPKLHEAMALN.Add(OFPKOLFGBEM.SystemLoadScene, new CEPFGOGEGON(this, OFPKOLFGBEM.SystemLoadScene));
		PPKLHEAMALN.Add(OFPKOLFGBEM.TouchEffect, new HEJKFDEPOPK.JENLFOCPKCF(this, OFPKOLFGBEM.TouchEffect));
		PPKLHEAMALN.Add(OFPKOLFGBEM.Watermark, new CEPFGOGEGON(this, OFPKOLFGBEM.Watermark));
		PPKLHEAMALN.Add(OFPKOLFGBEM.HyperTextRoot, new CEPFGOGEGON(this, OFPKOLFGBEM.HyperTextRoot));
		foreach (KeyValuePair<OFPKOLFGBEM, CEPFGOGEGON> item in PPKLHEAMALN)
		{
			item.Value.FJCKNDEFDKB();
		}
	}

	public void BMEAGOPEENK()
	{
		Singleton<JIHMNDGPNMF>.Instance.DOMDDFINCHM();
	}

	public JMONJFCHFJH JBDMIPAMLKH(string IMHPIKPLCKK, object LCHDHKPOFMB)
	{
		if (string.IsNullOrEmpty(IMHPIKPLCKK))
		{
			LoggerHelper.Error("Jump Scene Error: jumpPrefab is null");
			return null;
		}
		int num = Singleton<KOOODOBOGBA>.Instance.JFDOBPEEBFL(IMHPIKPLCKK);
		if (num == -1)
		{
			LoggerHelper.Error("Jump Scene Error JumpPrefab is not exist:" + IMHPIKPLCKK);
			return null;
		}
		return Singleton<KOOODOBOGBA>.Instance.JIKANDCEKAM(num, LCHDHKPOFMB, 1u);
	}

	public CEPFGOGEGON.MCCHHLJGDBF DKCPHICJHPE(OFPKOLFGBEM EPCAPMFKLCA = OFPKOLFGBEM.Default)
	{
		CEPFGOGEGON.MCCHHLJGDBF result = null;
		if (PPKLHEAMALN.TryGetValue(EPCAPMFKLCA, out var value))
		{
			result = value.DKCPHICJHPE();
		}
		return result;
	}

	public GMLPMNKCHCO PINECCAMBFG(int NJLCHLGHLJM)
	{
		return GIOHFGPNNHN(NJLCHLGHLJM);
	}

	public void BCANDBBGAKC()
	{
		CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.MGCENNJICGN();
		try
		{
			mCCHHLJGDBF?.OOBMAFNFHCM();
		}
		catch (Exception ex)
		{
			LoggerHelper.Error("RefreshTopUI " + ex);
			Singleton<MessageSystemEx>.Instance.SendMessage(1412u, null);
		}
	}

	public object KEEGEAMBALG(string FGLIGEOLJLN)
	{
		if (CCEKCPFPAPC.TryGetValue(FGLIGEOLJLN, out var value))
		{
			return value;
		}
		return null;
	}

	public JMONJFCHFJH OPHLBDJCJNL(OFPKOLFGBEM EPCAPMFKLCA = OFPKOLFGBEM.ALL_NORMAL_UI)
	{
		NJAHFIIIBEB.BFPBGKGEHGH bFPBGKGEHGH = NJAHFIIIBEB.BFPBGKGEHGH.NHCPLHNBHBC(PCEGKJEEPBI, null, null);
		foreach (KeyValuePair<OFPKOLFGBEM, CEPFGOGEGON> item in PPKLHEAMALN)
		{
			if ((EPCAPMFKLCA & item.Key) != 0)
			{
				bFPBGKGEHGH.CNBIGEOONOG(item.Value.OPHLBDJCJNL());
			}
		}
		MEKIAKGBEHF(bFPBGKGEHGH);
		return bFPBGKGEHGH;
	}

	public T AHNACJKKOOC<T>(int NEJIDECLNML, OFPKOLFGBEM EPCAPMFKLCA = OFPKOLFGBEM.Default) where T : class
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid field token*/;
	}

	internal void FAKLLNOLDDO()
	{
		if (PMKPNDELFBD != null)
		{
			MLIOBKPNLPJ = true;
			AAEINPJCBHF = true;
			OEHACFNGMKK = false;
			EMKAHBGLMBE = 0f;
		}
		PMKPNDELFBD = null;
		PPMCGHCHDOA = false;
		FBAFFEAKGIJ = false;
	}

	public bool IPKNLKNMNGD(int NEJIDECLNML, OFPKOLFGBEM EPCAPMFKLCA = OFPKOLFGBEM.Default)
	{
		if (PPKLHEAMALN.TryGetValue(EPCAPMFKLCA, out var value))
		{
			return value.IPKNLKNMNGD(NEJIDECLNML);
		}
		return false;
	}

	public bool EPANJDPGPJI()
	{
		if (!PCEGKJEEPBI.OGEGNMPPAFJ(GGKJLGCDDNK))
		{
			return true;
		}
		if (PCEGKJEEPBI.MCNDFEIFPPL(GGKJLGCDDNK, out var CALAGKJPPDG))
		{
			return CALAGKJPPDG.CHBHOPHEGHL();
		}
		return true;
	}

	private JMONJFCHFJH DBIKFEAGJKA()
	{
		MEHCFLPHAHK CS_0024_003C_003E8__locals27 = new MEHCFLPHAHK();
		CS_0024_003C_003E8__locals27._003C_003E4__this = this;
		if (HPHICDCBLDA)
		{
			return null;
		}
		if (LNGDOJPEGIP.Count <= 0)
		{
			return null;
		}
		LPEPIBCICBE lPEPIBCICBE = LNGDOJPEGIP.Dequeue();
		CS_0024_003C_003E8__locals27.param = lPEPIBCICBE.DDFILLABJKL;
		CS_0024_003C_003E8__locals27.uiGroupType = lPEPIBCICBE.GKKGIDAEMFK;
		HPHICDCBLDA = true;
		MHFHEPBPKMD++;
		PBAGCMJFFDJ pBAGCMJFFDJ = CS_0024_003C_003E8__locals27.param;
		pBAGCMJFFDJ.FLENMJFHPKK = (Action)Delegate.Combine(pBAGCMJFFDJ.FLENMJFHPKK, (Action)(() =>
		{
			LOCILLLBHAO(CS_0024_003C_003E8__locals27.param);
		}));
		CS_0024_003C_003E8__locals27.chainVersion = MHFHEPBPKMD;
		PBAGCMJFFDJ pBAGCMJFFDJ2 = CS_0024_003C_003E8__locals27.param;
		pBAGCMJFFDJ2.FLENMJFHPKK = (Action)Delegate.Combine(pBAGCMJFFDJ2.FLENMJFHPKK, (Action)(() =>
		{
			if (CS_0024_003C_003E8__locals27.chainVersion == CS_0024_003C_003E8__locals27._003C_003E4__this.MHFHEPBPKMD)
			{
				CS_0024_003C_003E8__locals27._003C_003E4__this.MNCFMFBBKCD();
			}
		}));
		foreach (uint item in CS_0024_003C_003E8__locals27.param.POHJOGGAIMF)
		{
			PDOCNHDPILG.DPKEEBEJHHK(item);
		}
		LDAFDKFKDJE(CS_0024_003C_003E8__locals27.param.NBGJBKAKGMN, out var OGMJNPKOIKF, out var HKFMDFNAKAJ);
		if (OGMJNPKOIKF.Count > 0)
		{
			KBFCFMPNLPO CS_0024_003C_003E8__locals30 = new KBFCFMPNLPO();
			CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals27;
			Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
			CS_0024_003C_003E8__locals30.remainingParam = JOLIGGDNECL(CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1.param, HKFMDFNAKAJ);
			bool flag = OFGIOKGGLHC(CS_0024_003C_003E8__locals30.remainingParam);
			bool nHHIGMAIBCE = JJKOFNAOBLE(CS_0024_003C_003E8__locals30.remainingParam, flag);
			Action gABHIJJKEOE = CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1.param.FLENMJFHPKK;
			if (flag)
			{
				gABHIJJKEOE = () =>
				{
					CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1._003C_003E4__this.KNNMOELOCHN(CS_0024_003C_003E8__locals30.remainingParam, CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1.uiGroupType);
				};
			}
			PBAGCMJFFDJ lCHDHKPOFMB = GPGLBFGJCCA(CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1.param, OGMJNPKOIKF, flag, nHHIGMAIBCE, gABHIJJKEOE);
			return Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESPropsComReceiveDialog, lCHDHKPOFMB, 0u, CS_0024_003C_003E8__locals30.CS_0024_003C_003E8__locals1.uiGroupType);
		}
		if (OFGIOKGGLHC(CS_0024_003C_003E8__locals27.param))
		{
			return KNNMOELOCHN(CS_0024_003C_003E8__locals27.param, CS_0024_003C_003E8__locals27.uiGroupType);
		}
		CS_0024_003C_003E8__locals27.param.APMIGDHILLE?.Invoke();
		CS_0024_003C_003E8__locals27.param.FLENMJFHPKK?.Invoke();
		return null;
	}

	public JMONJFCHFJH MOEEIJKEIHH(int NEJIDECLNML, object LCHDHKPOFMB = null, uint LLJIFEFPMKN = 0u, OFPKOLFGBEM EPCAPMFKLCA = OFPKOLFGBEM.Default, bool KOIOGLNOFPH = false, bool CEHPAIFMFEJ = false, Action LBMGENDDBAI = null, bool DJENJBHGKFH = true, Action MLKMDFKFHGE = null, bool HNIPIOMFCEA = false)
	{
		if (PPKLHEAMALN.TryGetValue(EPCAPMFKLCA, out var value))
		{
			GMLPMNKCHCO gMLPMNKCHCO = GIOHFGPNNHN(NEJIDECLNML);
			if (gMLPMNKCHCO != null)
			{
				CEPFGOGEGON.BMHIBLOJGNF bLBAOLKJKLI = new CEPFGOGEGON.BMHIBLOJGNF(LLJIFEFPMKN, LCHDHKPOFMB, DJENJBHGKFH);
				bLBAOLKJKLI.GEDJJPDIMKK = HNIPIOMFCEA;
				return value.MOEEIJKEIHH(gMLPMNKCHCO, bLBAOLKJKLI, FFLOBPPFHPI: false, CEHPAIFMFEJ: false, KOIOGLNOFPH, LBMGENDDBAI, GDMPOHLKMKH: false, HFLPFONPDAJ: true, MLKMDFKFHGE);
			}
		}
		return null;
	}

	public JMONJFCHFJH HHDAFFOEAPG(int NEJIDECLNML, object LCHDHKPOFMB = null, uint LLJIFEFPMKN = 0u, OFPKOLFGBEM EPCAPMFKLCA = OFPKOLFGBEM.Default, bool CEHPAIFMFEJ = false, bool HFLPFONPDAJ = true)
	{
		if (PPKLHEAMALN.TryGetValue(EPCAPMFKLCA, out var value))
		{
			GMLPMNKCHCO gMLPMNKCHCO = GIOHFGPNNHN(NEJIDECLNML);
			if (gMLPMNKCHCO != null)
			{
				return value.MOEEIJKEIHH(gMLPMNKCHCO, new CEPFGOGEGON.BMHIBLOJGNF(LLJIFEFPMKN, LCHDHKPOFMB), FFLOBPPFHPI: true, CEHPAIFMFEJ, KOIOGLNOFPH: false, null, GDMPOHLKMKH: true, HFLPFONPDAJ);
			}
		}
		return null;
	}

	public int ACIMBEDLFMH(string OEGJLBAHNMI)
	{
		foreach (KeyValuePair<int, GMLPMNKCHCO> item in HDINIGDEILP)
		{
			string[] array = item.Value.LMHIGMEGCEM.Split(FOLNGIKNDAM.CKOIMEADDLI);
			if (array[array.Length - 1] == OEGJLBAHNMI)
			{
				return item.Value.NHKPCEKHMKG;
			}
		}
		return -1;
	}

	public CEPFGOGEGON.MCCHHLJGDBF JIIIBLICHJO(OFPKOLFGBEM EPCAPMFKLCA = OFPKOLFGBEM.Default)
	{
		CEPFGOGEGON.MCCHHLJGDBF result = null;
		if (PPKLHEAMALN.TryGetValue(EPCAPMFKLCA, out var value))
		{
			result = value.ONBAKICHNFM(CEPFGOGEGON.MCCHHLJGDBF.DBINMACLOFB.Dialog, CEPFGOGEGON.EILIOENDOPB.EKHEBFIGJJA.Top);
		}
		return result;
	}

	public bool HGDDMEFBAHK()
	{
		if (NHBKFPJPKDB())
		{
			return false;
		}
		bool flag = NKLIIDBBFEL(OFPKOLFGBEM.Default).IDLOKGAFPPL;
		bool flag2 = NKLIIDBBFEL(OFPKOLFGBEM.BattleUI).IDLOKGAFPPL;
		if (flag | flag2)
		{
			return false;
		}
		CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = MGCENNJICGN(OFPKOLFGBEM.BattleUI) ?? MGCENNJICGN();
		if (JJDPNBIFBPH.JAHMGKHEKCJ(mCCHHLJGDBF.LIAFHLEDHLB.FCAFBHNFJAB.rootCanvas).gameObject.activeInHierarchy)
		{
			return false;
		}
		return true;
	}

	public JMONJFCHFJH COEDIAPMHBB(int NEJIDECLNML, object LCHDHKPOFMB = null, uint LLJIFEFPMKN = 0u, OFPKOLFGBEM EPCAPMFKLCA = OFPKOLFGBEM.Default, bool KOIOGLNOFPH = false, bool CEHPAIFMFEJ = false, Action LBMGENDDBAI = null, bool DJENJBHGKFH = true, Action MLKMDFKFHGE = null)
	{
		if (PPKLHEAMALN.TryGetValue(EPCAPMFKLCA, out var value))
		{
			GMLPMNKCHCO gMLPMNKCHCO = GIOHFGPNNHN(NEJIDECLNML);
			if (gMLPMNKCHCO != null)
			{
				CEPFGOGEGON.BMHIBLOJGNF bLBAOLKJKLI = new CEPFGOGEGON.BMHIBLOJGNF(LLJIFEFPMKN, LCHDHKPOFMB, DJENJBHGKFH);
				bLBAOLKJKLI.NKBDEGOMBHO = true;
				return value.MOEEIJKEIHH(gMLPMNKCHCO, bLBAOLKJKLI, FFLOBPPFHPI: false, CEHPAIFMFEJ: false, KOIOGLNOFPH, LBMGENDDBAI, GDMPOHLKMKH: false, HFLPFONPDAJ: true, MLKMDFKFHGE);
			}
		}
		return null;
	}

	public JMONJFCHFJH NLDOADIGHNG(LODPNJFOIBN MCHDOJACNKA, OFPKOLFGBEM EPCAPMFKLCA = OFPKOLFGBEM.Default, bool KOIOGLNOFPH = false)
	{
		return NLDOADIGHNG((int)MCHDOJACNKA, EPCAPMFKLCA, KOIOGLNOFPH);
	}

	private void MNCFMFBBKCD()
	{
		if (HPHICDCBLDA)
		{
			HPHICDCBLDA = false;
			DBIKFEAGJKA();
		}
	}

	public NJAHFIIIBEB.BFPBGKGEHGH NJFOFENMJHP(int IHCHOJFOAAJ, bool NKMHJCKPONM = false, object AAKOKEIHKDG = null, Action EKKHGACDHMG = null, Action OEJGMACPIOE = null, Action DAHPFBAFNNB = null, object FLHOCFEHHOH = null)
	{
		DMNHEHMFINI CS_0024_003C_003E8__locals19 = new DMNHEHMFINI();
		CS_0024_003C_003E8__locals19.action = EKKHGACDHMG;
		CS_0024_003C_003E8__locals19._003C_003E4__this = this;
		CS_0024_003C_003E8__locals19.cancelCallback = OEJGMACPIOE;
		if (FKIFEMAOPOK(IHCHOJFOAAJ, NKMHJCKPONM, AAKOKEIHKDG, CS_0024_003C_003E8__locals19.action, DAHPFBAFNNB))
		{
			return null;
		}
		if (!MDEMDFINAHI(IHCHOJFOAAJ))
		{
			DAHPFBAFNNB?.Invoke();
			return null;
		}
		JIPGEIIMFKB dataById = LKPKEOCIFAI.DNAILGKOLMK.GetDataById(IHCHOJFOAAJ);
		CS_0024_003C_003E8__locals19.paramsList = new List<int>();
		string text = dataById.FJOHFBDLKDH;
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
			foreach (string s in array)
			{
				CS_0024_003C_003E8__locals19.paramsList.Add(int.Parse(s));
			}
		}
		if (LobbyHelper.OKCKBGDBJJG())
		{
			BKBCLBFHGND CS_0024_003C_003E8__locals27 = new BKBCLBFHGND();
			CS_0024_003C_003E8__locals27.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals19;
			bool flag = false;
			CS_0024_003C_003E8__locals27.tmpJumpBehaviorData = LKPKEOCIFAI.FMAENDIFGLI.GetDataById(dataById.MEEEPLDGHBJ);
			if (Enum.TryParse<OPAIOHOAACK>(CS_0024_003C_003E8__locals27.tmpJumpBehaviorData.FKBEOPNHDPD, ignoreCase: true, out var result) && result == OPAIOHOAACK.HallScene)
			{
				flag = true;
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CEIHKPENCBM(() =>
				{
					Singleton<CBKFICBBIIB>.Instance.FFFEOHGFKFF(NNGPNIPJDPC: true);
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.BKEIGEDHOGF(() =>
					{
						object lCHDHKPOFMB = null;
						if (CS_0024_003C_003E8__locals27.CS_0024_003C_003E8__locals1.paramsList.Count > 0)
						{
							lCHDHKPOFMB = CS_0024_003C_003E8__locals27.CS_0024_003C_003E8__locals1.paramsList.ToArray();
						}
						if (CS_0024_003C_003E8__locals27.CS_0024_003C_003E8__locals1.action != null)
						{
							int num4 = Singleton<KOOODOBOGBA>.Instance.JFDOBPEEBFL(CS_0024_003C_003E8__locals27.tmpJumpBehaviorData.OBHOMLEBHMD);
							if (num4 != -1)
							{
								CS_0024_003C_003E8__locals27.CS_0024_003C_003E8__locals1._003C_003E4__this.PJMHKPJNNBG.TryGetValue(num4, out var value2);
								CS_0024_003C_003E8__locals27.CS_0024_003C_003E8__locals1._003C_003E4__this.PJMHKPJNNBG.set_Item(num4, (Action)Delegate.Combine(value2, CS_0024_003C_003E8__locals27.CS_0024_003C_003E8__locals1.action));
							}
						}
						Singleton<KOOODOBOGBA>.Instance.JBDMIPAMLKH(CS_0024_003C_003E8__locals27.tmpJumpBehaviorData.OBHOMLEBHMD, lCHDHKPOFMB);
					});
					Singleton<FBMILMFLJFI>.Instance.CPJMIPAOJBJ();
				}, () =>
				{
					CS_0024_003C_003E8__locals27.CS_0024_003C_003E8__locals1.cancelCallback?.Invoke();
				});
			}
			if (flag)
			{
				return null;
			}
		}
		LoadSceneMode aFEGDGALILF = (dataById.IHPKHPDNOAI ? LoadSceneMode.Additive : LoadSceneMode.Single);
		FAFCPDMBAPK dataById2 = LKPKEOCIFAI.FMAENDIFGLI.GetDataById(dataById.MEEEPLDGHBJ);
		uint num = dataById2.IDFIBFNELBG;
		if (num != 0 && !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(num))
		{
			MLKDHFOFLBM dataById3 = LKPKEOCIFAI.KLJENOKHPAH.GetDataById(num);
			if (dataById3 != null)
			{
				PDOCNHDPILG.DLPJCGHFIBL(MHCKECCEIAH.HIGIFJNJEGD(dataById3));
				DAHPFBAFNNB?.Invoke();
				return null;
			}
		}
		if (NGCAGEAEIFE(dataById, FLHOCFEHHOH))
		{
			DAHPFBAFNNB?.Invoke();
			return null;
		}
		if (AAKOKEIHKDG != null)
		{
			CS_0024_003C_003E8__locals19.paramsList.AddRange((List<int>)AAKOKEIHKDG);
		}
		object jDFPLHBOOLC = null;
		if (CS_0024_003C_003E8__locals19.paramsList.Count > 0)
		{
			jDFPLHBOOLC = CS_0024_003C_003E8__locals19.paramsList.ToArray();
		}
		int num2 = Singleton<KOOODOBOGBA>.Instance.JFDOBPEEBFL(dataById2.OBHOMLEBHMD);
		if (CS_0024_003C_003E8__locals19.action != null && num2 != -1)
		{
			PJMHKPJNNBG.TryGetValue(num2, out var value);
			PJMHKPJNNBG.set_Item(num2, (Action)Delegate.Combine(value, CS_0024_003C_003E8__locals19.action));
		}
		AENCBLGOAAM = true;
		NJAHFIIIBEB.BFPBGKGEHGH bFPBGKGEHGH = Singleton<FBMILMFLJFI>.Instance.GHAHPKLCJBD(dataById2, jDFPLHBOOLC, NKMHJCKPONM, JBHNDMEFFFM: false, aFEGDGALILF);
		if (bFPBGKGEHGH != null)
		{
			EDNJOMNCJMM.Add(bFPBGKGEHGH);
		}
		if (KMJLCPFJLEL.Count > 0)
		{
			int key = KMJLCPFJLEL.Keys.First();
			KMJLCPFJLEL.get_Item(key).Add(num2);
		}
		if (dataById.KFFBMPKMLCL != 0)
		{
			if (PJMHKPJNNBG.Count == 0)
			{
				PJMHKPJNNBG.set_Item(num2, (Action)(() =>
				{
					_ = 8;
					/*Error near IL_0001: Unknown opcode: 0xE7*/;
				}));
			}
			if (KMJLCPFJLEL.Count == 0 && !KMJLCPFJLEL.ContainsKey(num2))
			{
				KMJLCPFJLEL.set_Item(num2, new List<int>());
			}
			NJFOFENMJHP((int)dataById.KFFBMPKMLCL, NKMHJCKPONM, AAKOKEIHKDG, CS_0024_003C_003E8__locals19.action);
		}
		else
		{
			OJDCLBINMGA = NJAHFIIIBEB.BFPBGKGEHGH.NHCPLHNBHBC(Singleton<NJAHFIIIBEB>.Instance, (JMONJFCHFJH taskCb, object objCb) =>
			{
				CS_0024_003C_003E8__locals19._003C_003E4__this.AENCBLGOAAM = false;
			}, null);
			for (int num3 = EDNJOMNCJMM.Count - 1; num3 >= 0; num3--)
			{
				OJDCLBINMGA.DIFAFJEADCB(EDNJOMNCJMM.get_Item(num3));
			}
			if (EDNJOMNCJMM.Count > 1)
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.FGLGFBEBNIC(1f);
				Singleton<KOOODOBOGBA>.Instance.KHMPKLBOKIJ(GMAAODLDPNI: true);
			}
			Singleton<NJAHFIIIBEB>.Instance.KDOJKMKHMGB(OJDCLBINMGA);
		}
		EDNJOMNCJMM.Clear();
		return bFPBGKGEHGH;
	}

	public void PGHNPOPDIHK(bool NMBFAHLNFFF)
	{
		if (IDIFDAKBCOE == null)
		{
			LoggerHelper.Error("MainCamera is null");
		}
		else
		{
			IDIFDAKBCOE.enabled = NMBFAHLNFFF;
		}
	}

	private void PNMHKIMAJAC(int CAKBDGLDCDB, string LJOKKHADJFE, Type PAPJDGEPNMB, OPAIOHOAACK PNLEBMAMMPF = OPAIOHOAACK.None)
	{
		BKEGENDHEOB(CAKBDGLDCDB, new GMLPMNKCHCO(CAKBDGLDCDB, LJOKKHADJFE, PAPJDGEPNMB, PNLEBMAMMPF));
	}

	public CEPFGOGEGON.MCCHHLJGDBF NLHBNKALNLI(int NEJIDECLNML, OFPKOLFGBEM EPCAPMFKLCA = OFPKOLFGBEM.Default)
	{
		if (PPKLHEAMALN.TryGetValue(EPCAPMFKLCA, out var value))
		{
			return value.AHNACJKKOOC(NEJIDECLNML);
		}
		return null;
	}
}
