using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using GF2.FixedMath;
using GF2.Message;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GHJINGEHKHC
{
	private struct OJAOCNKNMHG
	{
		public int BKDIINNOIKF;

		public int NCIFCGOIGNN;
	}

	public class EHKDJJCHFFI
	{
		private class HAJCPJIEOGH
		{
			public uint HPBIDFGBDID;

			public StageSide HPMLIOLJFFH;

			public HAJCPJIEOGH()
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

		private class PMKNLABCDDK
		{
			private Text HEKKHOILICA;

			private UIRichText BMIICNENEBG;

			private GameObject EANLGNOHIBE;

			public PMKNLABCDDK(GameObject IIHMKDNGOAA)
			{
				EANLGNOHIBE = IIHMKDNGOAA;
				LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
				HEKKHOILICA = component.GMBACJEEACH<Text>("mTextName");
				BMIICNENEBG = component.GMBACJEEACH<UIRichText>("mTextDetail");
			}

			public void FPNPPHIPMGF(bool ECACABAAFDJ)
			{
				EANLGNOHIBE.KJKHOEOBEPE(ECACABAAFDJ);
			}

			public void EHHDIGMOFAA(HAJCPJIEOGH CBJNHMPKKCN)
			{
				EANLGNOHIBE.KJKHOEOBEPE(JLDANEKNAAH: true);
				LJDMKEIMDCM dataById = LKPKEOCIFAI.KKOOMGPLPPI.GetDataById(CBJNHMPKKCN.HPBIDFGBDID);
				if (dataById != null)
				{
					HEKKHOILICA.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.NBAIOLMDMDJ);
					string empty = string.Empty;
					if (CBJNHMPKKCN.HPMLIOLJFFH == StageSide.Player3)
					{
						empty = dataById.GGHKACKJIHA.EFBNCCHMFCE;
					}
					else
					{
						StageSide stageSide = FEIGEFKHBMM.GIDOKNDIBFL(CBJNHMPKKCN.HPMLIOLJFFH);
						StageSide stageSide2 = Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB;
						empty = (((stageSide & stageSide2) == stageSide2) ? dataById.MFGLAMKGPCN.EFBNCCHMFCE : dataById.MFMDFJBNLAE.EFBNCCHMFCE);
					}
					BMIICNENEBG.text = FKMFKJHEBJL.HILLBIENGDC(dataById.IHCHOJFOAAJ, empty, dataById.EKLCJLPPFLD);
					BMIICNENEBG.EDGMLECEGOB(null, LMIFAPIKJAL: true, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
				}
			}

			public void GCOIBHGFMOC()
			{
				if (EANLGNOHIBE != null)
				{
					UnityEngine.Object.Destroy(EANLGNOHIBE);
				}
			}
		}

		private GameObject EANLGNOHIBE;

		private GFButton GAAOFDEJJLM;

		private Transform MLIFBEOECFL;

		private Transform FLECPLHPCDM;

		private Transform ILBKNINIEEM;

		private Transform DIEOKPLIAPI;

		private Transform LLDKEJCAHIF;

		private List<PMKNLABCDDK> FKOLEPHDBKA = new List<PMKNLABCDDK>();

		private bool BBMBIFFGHAO;

		private Animator EOBHELMIIEL;

		private const string OMKHAMJCABJ = "Bool";

		public void BNMIMODLHDJ()
		{
			EANLGNOHIBE.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		}

		public EHKDJJCHFFI(GameObject IIHMKDNGOAA)
		{
			EANLGNOHIBE = IIHMKDNGOAA;
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			GAAOFDEJJLM = component.GMBACJEEACH<GFButton>("mBtnDetail");
			MLIFBEOECFL = component.GMBACJEEACH<Transform>("mGrpUp");
			FLECPLHPCDM = component.GMBACJEEACH<Transform>("mGrpFuse");
			ILBKNINIEEM = component.GMBACJEEACH<Transform>("mTransUp");
			DIEOKPLIAPI = component.GMBACJEEACH<Transform>("mTransFuse");
			LLDKEJCAHIF = component.GMBACJEEACH<Transform>("mImgArrow");
			ILBKNINIEEM.KJKHOEOBEPE(JLDANEKNAAH: false);
			DIEOKPLIAPI.KJKHOEOBEPE(JLDANEKNAAH: false);
			EOBHELMIIEL = IIHMKDNGOAA.GetComponent<Animator>();
			EOBHELMIIEL.keepAnimatorControllerStateOnDisable = true;
			GAAOFDEJJLM.OFGHPEHAJFA(IIOACHELAHA);
		}

		public void GCOIBHGFMOC()
		{
			foreach (PMKNLABCDDK item in FKOLEPHDBKA)
			{
				item.GCOIBHGFMOC();
			}
			FKOLEPHDBKA.Clear();
			BBMBIFFGHAO = false;
			EOBHELMIIEL?.Rebind();
		}

		public void PGMNPGBICOG(IReadOnlyDictionary<uint, OJKOJNAMLGC> PINNGLJFMOL)
		{
			EANLGNOHIBE.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			Dictionary<int, List<HAJCPJIEOGH>> dictionary = new Dictionary<int, List<HAJCPJIEOGH>>();
			foreach (KeyValuePair<uint, OJKOJNAMLGC> item in PINNGLJFMOL)
			{
				int cEHDCBAJBNI = item.Value.CEHDCBAJBNI;
				uint hPBIDFGBDID = item.Value.HPBIDFGBDID;
				if (!dictionary.TryGetValue(cEHDCBAJBNI, out var value))
				{
					value = new List<HAJCPJIEOGH>();
					dictionary.set_Item(cEHDCBAJBNI, value);
				}
				bool flag = false;
				foreach (HAJCPJIEOGH item2 in value)
				{
					if (item2.HPBIDFGBDID == hPBIDFGBDID)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					value.Add(new HAJCPJIEOGH
					{
						HPBIDFGBDID = hPBIDFGBDID,
						HPMLIOLJFFH = item.Value.HPMLIOLJFFH
					});
				}
			}
			if (dictionary.Count == 0)
			{
				return;
			}
			foreach (PMKNLABCDDK item3 in FKOLEPHDBKA)
			{
				item3.FPNPPHIPMGF(ECACABAAFDJ: false);
			}
			MLIFBEOECFL.KJKHOEOBEPE(dictionary.ContainsKey(1));
			FLECPLHPCDM.KJKHOEOBEPE(dictionary.ContainsKey(2));
			EANLGNOHIBE.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			BBMBIFFGHAO = false;
			EOBHELMIIEL.SetBool("Bool", BBMBIFFGHAO);
			int num = 0;
			foreach (KeyValuePair<int, List<HAJCPJIEOGH>> item4 in dictionary)
			{
				Transform transform = null;
				if (item4.Key == 1)
				{
					transform = ILBKNINIEEM;
				}
				else
				{
					if (item4.Key != 2)
					{
						continue;
					}
					transform = DIEOKPLIAPI;
				}
				foreach (HAJCPJIEOGH item5 in item4.Value)
				{
					if (num >= FKOLEPHDBKA.Count)
					{
						Transform transform2 = UnityEngine.Object.Instantiate(transform, transform.parent);
						transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
						PMKNLABCDDK pMKNLABCDDK = new PMKNLABCDDK(transform2.gameObject);
						pMKNLABCDDK.EHHDIGMOFAA(item5);
						FKOLEPHDBKA.Add(pMKNLABCDDK);
					}
					else
					{
						FKOLEPHDBKA.get_Item(num).EHHDIGMOFAA(item5);
						FKOLEPHDBKA.get_Item(num).FPNPPHIPMGF(ECACABAAFDJ: true);
					}
					num++;
				}
			}
		}

		private void IIOACHELAHA()
		{
			BBMBIFFGHAO = !BBMBIFFGHAO;
			EOBHELMIIEL.SetBool("Bool", BBMBIFFGHAO);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct KPDJOLAJGOE
	{
		public GEDOJPFMCMG maker;

		public MADPBOMAJEK skillRangeShapeParams;
	}

	[CompilerGenerated]
	private sealed class FIGAGHEOPLK : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GHJINGEHKHC _003C_003E4__this;

		public bool isLock;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				checked
				{
					_ = (short)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Unknown opcode: 0xB1*/;
				}
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				checked
				{
					_ = (short)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Unknown opcode: 0xB1*/;
				}
			}
		}

		[DebuggerHidden]
		public FIGAGHEOPLK(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			GHJINGEHKHC gHJINGEHKHC = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (!gHJINGEHKHC.EOLLEPEMFJJ.isInitialized)
			{
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 1;
				return true;
			}
			gHJINGEHKHC.EOLLEPEMFJJ.SetBool("Lock", isLock);
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private static int KEDLOAAONFB = 5;

	private Transform NIELCFICOEB;

	private GameObject LLJMDMEOLKJ;

	private Transform PPJGFEAOAKE;

	private Transform NCBAANCPLLJ;

	private Transform EBDDJBKFGBB;

	private Text DIGGMNKLJGG;

	private Text PDBNBHOFJHG;

	private Transform EHHOLNOGFPM;

	private Text EPHLKKHPBDG;

	private UIRichText FPPIJKNDNJI;

	private UIRichText NPHJOIFMKHO;

	private Text DFIGEGHCPPO;

	private Transform AJCGPGKLDDH;

	private Text FPCDOPDIOCB;

	private Transform JJLKDLAPHLE;

	private Button HBNGPGALIOB;

	private Button OFAKCKHPAGK;

	private Animator EOLLEPEMFJJ;

	private Button IGAHDDNANIJ;

	private Button DFDAMKMKCKA;

	private Button HANJGIKDFHF;

	private Button BEPFJDJCCKB;

	private Button EAABONLIILJ;

	private Button BKKONIHPMHB;

	private Transform KNIOLLEICMO;

	private Transform MEDCABIJEEO;

	private Transform HOPOEGOJHII;

	private Transform HCDGEMDPOEI;

	private Text COCOPHJHONE;

	private Text AKILHCHGLED;

	private Transform PBDHEFCDOPM;

	private Transform EDEFPBJEFDK;

	private Transform NNFHMLLEFKK;

	private Transform ENHHAPMJDAI;

	private Transform DGKIDHEDGAI;

	private Text NAEOEEALELC;

	private Text DICGIJGCIBN;

	private Image ILFOAOGIJBP;

	private ScrollRect PEHGLPENOCI;

	private HIDInputBindPage AIKEMIPNOGC;

	private GFPSScrollInput BPFDNKFLLAB;

	private Transform NGIHHBNCFLP;

	public Button CKGPAECNDCK;

	public Transform MAFAAIBEKAO;

	public ScrollListChild IBJMBBMPMEE;

	private IMACBEIAMOK OGAHJJLDFAI;

	private Animator OMBLHLBDDFN;

	private Animator OKHLBEBAOHJ;

	private Transform DGJHNJOBMLF;

	private Transform IGKHLPCPKFL;

	private CMNMBFLLOEL EACLGLLJGAC;

	private CMNMBFLLOEL LGAEHABLIHL;

	private Vector3 KPMLOMPKFNH;

	private Vector3 MDNLNCAMBIL = new Vector3(0f, 10000f, 0f);

	private int EJHGJIMIFEE;

	private int FCBFMHONFPM;

	public Transform FKKBGDIMCEA;

	public int KIAJDMANFKG;

	public bool DBACILDAJOG;

	private bool FPPPIOHACKE;

	private bool DBOFAINCONF;

	private bool DGJCBBDIDCP;

	private HOOKCBGHHLC LLAJGHDNDDK;

	private AAADGGJANGO MGEJIDFPAHG;

	private Transform LMJANGMNAJJ;

	private Text ELFAJDHMPFE;

	private Animation JOOCCNKKLNJ;

	private Transform AKHCIHALKCB;

	private Text FDDOFONFKBI;

	private Animation DPHLDGKBKMM;

	private Animation GDAGAPKAOEO;

	private Animation EEJONGLFHFP;

	private Coroutine MCOHLGEJPLJ;

	private Button MGBHAMFLHLG;

	private ScrollListChild LDKODJMJJBM;

	private DCLHKGBAGPK OOOAGONIOJI;

	private EBKFKAJNIIE MICDCODFAJM;

	private Transform NKPFFEKHIKO;

	private Button ICLGNFFFHNI;

	public int JGAHEDOMLJL;

	private List<int> KIKEGJPAHMN;

	private Func<int> PAIAAIBNHNF;

	private Transform DNJKCOCOPJC;

	private Text JJNCALLJDNF;

	[CompilerGenerated]
	private int ANFNAEHIEDN__BackingField;

	private EHKDJJCHFFI PJNPCNICBAD;

	private ScrollListChild MDCIBAPAHBI;

	private uint AALLGADILBI;

	private long OOLANDMBFIK;

	private bool FJMFBBIBHMB;

	private int BNMJPEMILPL;

	private int LLCKGHGAJFP;

	private int EIGKHJLLEOB;

	private List<IMKOMMAAPJP> GFOMHCNOJFK = new List<IMKOMMAAPJP>();

	public readonly List<OBLGJKLAMBI> BPPJLEBFIEG = new List<OBLGJKLAMBI>(KEDLOAAONFB);

	private readonly List<OBLGJKLAMBI> PEDDNAPIKKO = new List<OBLGJKLAMBI>(4);

	private readonly List<HKGPJAKNMDP> KPGAMDGOFDE = new List<HKGPJAKNMDP>(KEDLOAAONFB);

	private readonly List<HKGPJAKNMDP> NGFAIDBNHOH = new List<HKGPJAKNMDP>(KEDLOAAONFB);

	private GEDOJPFMCMG CFGDFPBKCLH;

	public Button LOHCPNIDDDA => HBNGPGALIOB;

	public Button EANKDCDFJAI => IGAHDDNANIJ;

	public Button OCPCNKCCLEC => OFAKCKHPAGK;

	public Button KLAIJALFFHB => DFDAMKMKCKA;

	public GFPSScrollInput PADDHPGLNKC => BPFDNKFLLAB;

	public Button KAMKDDEILMG => ICLGNFFFHNI;

	public int MMABMKNFHBL
	{
		[CompilerGenerated]
		get
		{
			return ANFNAEHIEDN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			ANFNAEHIEDN__BackingField = value;
		}
	}

	private OBLGJKLAMBI ECFEPLOMAMI(Transform IIHMKDNGOAA, int JFDBEBMJNEE)
	{
		return new OBLGJKLAMBI(IIHMKDNGOAA, JFDBEBMJNEE)
		{
			APHEPKINBHH = PAIAAIBNHNF
		};
	}

	private bool OHEBPHLJODA(GEDOJPFMCMG PLKKMOJMPPO, HOOKCBGHHLC LKALAAJENMF)
	{
		List<GEDOJPFMCMG> list = global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.BPNNBLKPKGL();
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.BNAPEFONOMC(PLKKMOJMPPO.HPMLIOLJFFH, list);
		HKGPJAKNMDP hKGPJAKNMDP = null;
		PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(PLKKMOJMPPO);
		foreach (HKGPJAKNMDP item in PLKKMOJMPPO.OCJLCBGAEFH())
		{
			if (item?.OHJJNCNJCCN?.BJHIGAPDGBP == LKALAAJENMF.BJHIGAPDGBP)
			{
				hKGPJAKNMDP = item;
				break;
			}
		}
		if (hKGPJAKNMDP == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"找不到技能ID:{LKALAAJENMF.BJHIGAPDGBP}");
			return false;
		}
		bool flag = false;
		foreach (GEDOJPFMCMG item2 in list)
		{
			if (flag)
			{
				break;
			}
			if (!item2.GGHOMCKIIKB && CNCNIMPHOAM.JJGBCNDCMFJ(PLKKMOJMPPO.BHHDFGNPJGE, item2, hKGPJAKNMDP.HIMNGKNIIBB(), fix64.MEKONCAOKFG(0), pJMCJFAEDFP) && !item2.KHJNDMJFLDB && !item2.IIKLIGKJFEH && !item2.LADOMFNPHAO)
			{
				PFCALOHBMDJ oNPBCOBKFAG = new PFCALOHBMDJ(PLKKMOJMPPO.BHHDFGNPJGE, PLKKMOJMPPO.JJFJOECBHPM);
				PFCALOHBMDJ cGPKBOLDIDH = new PFCALOHBMDJ(item2.BHHDFGNPJGE, item2.JJFJOECBHPM);
				MLGCBFDMNPA mLGCBFDMNPA = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM;
				flag = CNCNIMPHOAM.MLNHPLEMJGN(pJMCJFAEDFP, mLGCBFDMNPA.NAGCHEHLIDE, mLGCBFDMNPA.PHOLBPNDNGM, oNPBCOBKFAG, cGPKBOLDIDH, hKGPJAKNMDP, PLKKMOJMPPO.HCPKAHOHHNO, JHEMHIPNCMC: false);
			}
		}
		global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.ReleaseGlobal(list);
		List<GEDOJPFMCMG> list2 = global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.BPNNBLKPKGL();
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.PGBMGBBJCDC(PLKKMOJMPPO.HPMLIOLJFFH, list2);
		foreach (GEDOJPFMCMG item3 in list2)
		{
			if (flag)
			{
				break;
			}
			if (CNCNIMPHOAM.JJGBCNDCMFJ(PLKKMOJMPPO.BHHDFGNPJGE, item3, hKGPJAKNMDP.HIMNGKNIIBB(), fix64.MEKONCAOKFG(0), pJMCJFAEDFP) && !item3.IIKLIGKJFEH && !item3.KHJNDMJFLDB && !item3.LADOMFNPHAO && item3.BOJNNPENBGF.DNNMGNFMNJB)
			{
				PFCALOHBMDJ oNPBCOBKFAG2 = new PFCALOHBMDJ(PLKKMOJMPPO.BHHDFGNPJGE, PLKKMOJMPPO.JJFJOECBHPM);
				PFCALOHBMDJ cGPKBOLDIDH2 = new PFCALOHBMDJ(item3.BHHDFGNPJGE, item3.JJFJOECBHPM);
				MLGCBFDMNPA mLGCBFDMNPA2 = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM;
				flag = CNCNIMPHOAM.MLNHPLEMJGN(pJMCJFAEDFP, mLGCBFDMNPA2.NAGCHEHLIDE, mLGCBFDMNPA2.PHOLBPNDNGM, oNPBCOBKFAG2, cGPKBOLDIDH2, hKGPJAKNMDP, PLKKMOJMPPO.HCPKAHOHHNO, JHEMHIPNCMC: false);
			}
		}
		global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.ReleaseGlobal(list2);
		return flag;
	}

	private void IAFAALPALCE(GEDOJPFMCMG IOJPEFJHEJM)
	{
		KPGAMDGOFDE.Clear();
		if (Singleton<OGNDAJIEOHA>.Instance.KPMHNELMAEK != null && Singleton<OGNDAJIEOHA>.Instance.KPMHNELMAEK.FKMENEFHHNM)
		{
			foreach (KeyValuePair<MEMLGCCABGF, List<HKGPJAKNMDP>> item in IOJPEFJHEJM.FKNECFABDCI)
			{
				if (item.Value == null)
				{
					continue;
				}
				foreach (HKGPJAKNMDP item2 in item.Value)
				{
					if (item2.OHJJNCNJCCN.FKMENEFHHNM)
					{
						KPGAMDGOFDE.Add(item2);
					}
				}
			}
		}
		else if (IOJPEFJHEJM.ECMOHAMMPLH)
		{
			foreach (int item3 in IOJPEFJHEJM.MDJBHGPEGOD)
			{
				HKGPJAKNMDP hKGPJAKNMDP = IOJPEFJHEJM.KOOOJJNOIMJ((uint)item3);
				if (hKGPJAKNMDP != null)
				{
					KPGAMDGOFDE.Add(hKGPJAKNMDP);
				}
			}
		}
		else if (IOJPEFJHEJM is FEAOJHGABFL fEAOJHGABFL && fEAOJHGABFL.LEDPODFLKAM.Count > 0)
		{
			foreach (uint item4 in fEAOJHGABFL.LEDPODFLKAM)
			{
				HKGPJAKNMDP hKGPJAKNMDP2 = IOJPEFJHEJM.KOOOJJNOIMJ(item4);
				if (hKGPJAKNMDP2 != null)
				{
					KPGAMDGOFDE.Add(hKGPJAKNMDP2);
				}
			}
			foreach (HKGPJAKNMDP item5 in IOJPEFJHEJM.OCJLCBGAEFH())
			{
				if (item5.OHJJNCNJCCN.GEGFPOOFMCO.PLDKDAPGIKL == 1 && !KPGAMDGOFDE.Contains(item5))
				{
					KPGAMDGOFDE.Add(item5);
				}
			}
		}
		else if (!(IOJPEFJHEJM is IMIPKEGHHMP) || IOJPEFJHEJM.HPMLIOLJFFH != Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB)
		{
			KPGAMDGOFDE.AddRange(IOJPEFJHEJM.OCJLCBGAEFH());
		}
		else
		{
			if (IOJPEFJHEJM.PMLGOPCMMLM(JBIKOJNGKIP.NormalSkill) != null)
			{
				KPGAMDGOFDE.Add(IOJPEFJHEJM.PMLGOPCMMLM(JBIKOJNGKIP.NormalSkill));
			}
			if (IOJPEFJHEJM.PMLGOPCMMLM(JBIKOJNGKIP.SuperSkill) != null)
			{
				KPGAMDGOFDE.Add(IOJPEFJHEJM.PMLGOPCMMLM(JBIKOJNGKIP.SuperSkill));
			}
			if (IOJPEFJHEJM.PMLGOPCMMLM(JBIKOJNGKIP.ActiveSkill) != null)
			{
				KPGAMDGOFDE.Add(IOJPEFJHEJM.PMLGOPCMMLM(JBIKOJNGKIP.ActiveSkill));
			}
			if (IOJPEFJHEJM.PMLGOPCMMLM(JBIKOJNGKIP.ActiveSkill2) != null)
			{
				KPGAMDGOFDE.Add(IOJPEFJHEJM.PMLGOPCMMLM(JBIKOJNGKIP.ActiveSkill2));
			}
			if (IOJPEFJHEJM.PMLGOPCMMLM(JBIKOJNGKIP.Passive) != null)
			{
				KPGAMDGOFDE.Add(IOJPEFJHEJM.PMLGOPCMMLM(JBIKOJNGKIP.Passive));
			}
			if (Singleton<OGNDAJIEOHA>.Instance.KPMHNELMAEK == null)
			{
				foreach (KeyValuePair<MEMLGCCABGF, List<HKGPJAKNMDP>> item6 in IOJPEFJHEJM.FKNECFABDCI)
				{
					if (item6.Value == null)
					{
						continue;
					}
					foreach (HKGPJAKNMDP item7 in item6.Value)
					{
						if (item7.OHJJNCNJCCN.FKMENEFHHNM)
						{
							KPGAMDGOFDE.Add(item7);
						}
					}
				}
			}
			if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.QuickLogInButton) || CABDKIHGEDP.NKFPKIKGMLE)
			{
				foreach (HKGPJAKNMDP item8 in from a in IOJPEFJHEJM.OCJLCBGAEFH()
					where a.OHJJNCNJCCN.GAMDLJPOOFN
					select a)
				{
					if (!KPGAMDGOFDE.Contains(item8))
					{
						KPGAMDGOFDE.Add(item8);
					}
				}
			}
		}
		KPGAMDGOFDE.Sort((HKGPJAKNMDP a, HKGPJAKNMDP b) =>
		{
			if (a.OHJJNCNJCCN.MIPELPHMBBM && !b.OHJJNCNJCCN.MIPELPHMBBM)
			{
				return 1;
			}
			if (!a.OHJJNCNJCCN.MIPELPHMBBM && b.OHJJNCNJCCN.MIPELPHMBBM)
			{
				return -1;
			}
			if (a.OHJJNCNJCCN.FKMENEFHHNM && !b.OHJJNCNJCCN.FKMENEFHHNM)
			{
				return -1;
			}
			if (!a.OHJJNCNJCCN.FKMENEFHHNM && b.OHJJNCNJCCN.FKMENEFHHNM)
			{
				return 1;
			}
			int num = a.OHJJNCNJCCN.GEGFPOOFMCO.OMFMEJFDJAP - b.OHJJNCNJCCN.GEGFPOOFMCO.OMFMEJFDJAP;
			return (num != 0) ? num : ((int)(a.OHJJNCNJCCN.BJHIGAPDGBP - b.OHJJNCNJCCN.BJHIGAPDGBP));
		});
	}

	public void HLJCMGFDGNB()
	{
		BHJKFCLIGPC bHJKFCLIGPC = Singleton<OGNDAJIEOHA>.Instance.KGDOBEAFEIE;
		if (bHJKFCLIGPC == null || bHJKFCLIGPC.ABOCNJALBBP() <= 0)
		{
			return;
		}
		bool flag = false;
		if (bHJKFCLIGPC.CLMJHBAMGGP)
		{
			flag = true;
			FDDOFONFKBI.text = HOMJKCMHFCE.OEFJKLGKDEC(80394);
		}
		else
		{
			flag = FKMFKJHEBJL.DPIKGEHKBHB(bHJKFCLIGPC, Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE);
			FDDOFONFKBI.text = HOMJKCMHFCE.OEFJKLGKDEC(80393);
		}
		AKHCIHALKCB.gameObject.SetActive(flag);
		if (flag)
		{
			DPHLDGKBKMM.Play();
			if (!PBDHEFCDOPM.gameObject.activeSelf)
			{
				PBDHEFCDOPM.gameObject.SetActive(flag);
			}
		}
	}

	private void DGHLLJGJCEN()
	{
		if (Singleton<OGNDAJIEOHA>.Instance.LMJKKCCJNNG)
		{
			UnityEngine.Debug.LogWarning("预算未返回结果，不可切换角色");
			return;
		}
		IMKOMMAAPJP iMKOMMAAPJP = null;
		int num = 0;
		using (List<IMKOMMAAPJP>.Enumerator enumerator = GFOMHCNOJFK.GetEnumerator())
		{
			while (enumerator.MoveNext() && !enumerator.Current.IGCFMDGKKEH())
			{
				num++;
			}
		}
		if (GFOMHCNOJFK.Count <= 0)
		{
			return;
		}
		if (num == 0)
		{
			iMKOMMAAPJP = GFOMHCNOJFK.Last();
		}
		else
		{
			int num2 = num - 1;
			if (num2 >= 0 && num2 < GFOMHCNOJFK.Count - 1)
			{
				iMKOMMAAPJP = GFOMHCNOJFK.get_Item(num2);
			}
		}
		if (NIELCFICOEB.gameObject.activeSelf)
		{
			JGJDDDAEMFP(GNNMPHMIFFF: false);
		}
		iMKOMMAAPJP?.LFOBCGNGCPB();
	}

	public void JLDHMIIGFPD()
	{
		if (LLAJGHDNDDK == null)
		{
			return;
		}
		bool flag = false;
		LMJANGMNAJJ.gameObject.SetActive(value: false);
		GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI;
		GEDOJPFMCMG gEDOJPFMCMG2 = Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE;
		int num = 0;
		int num2 = 0;
		bool flag2 = false;
		BHJKFCLIGPC bHJKFCLIGPC = Singleton<OGNDAJIEOHA>.Instance.KGDOBEAFEIE;
		Dictionary<long, LGKCHFJHBCM> dictionary = global::CBJBMMNFNCJ<Dictionary<long, LGKCHFJHBCM>>.BPNNBLKPKGL();
		bHJKFCLIGPC.FMBIAADNHFC(dictionary);
		if (bHJKFCLIGPC != null && dictionary != null)
		{
			GEDOJPFMCMG gEDOJPFMCMG3 = null;
			if (bHJKFCLIGPC.KKGEHCPMFDC.PMNBAHFIOLA())
			{
				gEDOJPFMCMG3 = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(bHJKFCLIGPC.KKGEHCPMFDC.GPNEDNDNELJ);
			}
			else
			{
				NCNLJOAEJGK nCNLJOAEJGK = bHJKFCLIGPC.KKGEHCPMFDC.MIBCJKCDMDG();
				if (nCNLJOAEJGK != null)
				{
					gEDOJPFMCMG3 = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.OPBKGIGJJMN(nCNLJOAEJGK);
				}
			}
			if (gEDOJPFMCMG3 != null && gEDOJPFMCMG3.HPMLIOLJFFH != Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB)
			{
				gEDOJPFMCMG = gEDOJPFMCMG3;
				OJAOCNKNMHG oJAOCNKNMHG = PGPDNLBLIHO(gEDOJPFMCMG, gEDOJPFMCMG2, bHJKFCLIGPC);
				num = oJAOCNKNMHG.BKDIINNOIKF;
				num2 = oJAOCNKNMHG.NCIFCGOIGNN;
			}
			else
			{
				flag2 = bHJKFCLIGPC.ABOCNJALBBP() > 1;
				foreach (long key in dictionary.Keys)
				{
					if (key > 0)
					{
						GEDOJPFMCMG hPENAOIANLF = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(key);
						OJAOCNKNMHG oJAOCNKNMHG2 = PGPDNLBLIHO(hPENAOIANLF, gEDOJPFMCMG2, bHJKFCLIGPC);
						num = Math.Max(oJAOCNKNMHG2.BKDIINNOIKF, num);
						num2 = Math.Max(oJAOCNKNMHG2.NCIFCGOIGNN, num2);
					}
				}
			}
			flag = num + num2 > 0;
		}
		else
		{
			UnityEngine.Debug.LogError("预算获取失败");
		}
		global::CBJBMMNFNCJ<Dictionary<long, LGKCHFJHBCM>>.ReleaseGlobal(dictionary);
		uint num3 = 0u;
		if (gEDOJPFMCMG2 is HDNNIADDKFP hDNNIADDKFP)
		{
			HDNNIADDKFP.BJNMEKJOMEP bJNMEKJOMEP = hDNNIADDKFP.OFLCHOIHGKC();
			if (bJNMEKJOMEP == null || bJNMEKJOMEP.BBMCDCFNJII != 0)
			{
				uint bBMCDCFNJII = hDNNIADDKFP.OFLCHOIHGKC().BBMCDCFNJII;
				GNJINIOPIKE dataById = LKPKEOCIFAI.LGMCFAFKJFM.GetDataById(bBMCDCFNJII);
				if (dataById != null && dataById.GMHAPAIODCD != 0)
				{
					num3 = bBMCDCFNJII;
				}
			}
		}
		flag = (flag || num3 != 0) && DGJCBBDIDCP;
		if (num3 != 0)
		{
			GNJINIOPIKE dataById2 = LKPKEOCIFAI.LGMCFAFKJFM.GetDataById(num3);
			ELFAJDHMPFE.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6084L).EIMFKKINHMG.EFBNCCHMFCE + " " + dataById2.LFGKLDPELDJ.EFBNCCHMFCE;
		}
		else if (flag2)
		{
			ELFAJDHMPFE.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(80376L).EIMFKKINHMG.EFBNCCHMFCE;
		}
		else
		{
			ELFAJDHMPFE.text = string.Format(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(80357L).EIMFKKINHMG.EFBNCCHMFCE, num.ToString(), num2.ToString());
		}
		if (flag != LMJANGMNAJJ.gameObject.activeSelf)
		{
			LMJANGMNAJJ.gameObject.SetActive(flag);
			if (flag)
			{
				JOOCCNKKLNJ.Play();
			}
		}
		if (flag && !PBDHEFCDOPM.gameObject.activeSelf)
		{
			PBDHEFCDOPM.gameObject.SetActive(value: true);
		}
	}

	private void EBELADCAMAJ()
	{
		foreach (OBLGJKLAMBI item in PEDDNAPIKKO)
		{
			item.LLJMDMEOLKJ.SetActive(value: false);
		}
	}

	public void BPBPDAIOLFH(HCMEGELGGDA IOJPEFJHEJM, HKGPJAKNMDP PAICNDDONKG)
	{
		JGAHEDOMLJL = 0;
	}

	public void IPEDCMCEPAF(GEDOJPFMCMG IOJPEFJHEJM, bool IDJOLHPECMD)
	{
		CFGDFPBKCLH = IOJPEFJHEJM;
		if ((IOJPEFJHEJM != null) & IDJOLHPECMD)
		{
			GJLCMHDBNDC(IOJPEFJHEJM);
			if (!FPPPIOHACKE)
			{
				EACLGLLJGAC.FJCKNDEFDKB();
				OMBLHLBDDFN.ResetTrigger("FadeOut");
				OMBLHLBDDFN.ResetTrigger("FadeIn");
				OMBLHLBDDFN.SetTrigger("FadeIn");
			}
			MAFAAIBEKAO.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
			MAFAAIBEKAO.gameObject.EKMFDKMFNCO(NMBFAHLNFFF: true);
			IGKHLPCPKFL.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
			IGKHLPCPKFL.gameObject.EKMFDKMFNCO(NMBFAHLNFFF: true);
			FKKBGDIMCEA.gameObject.SetActive(!IOJPEFJHEJM.OHAAPMNAEPF);
			FPPPIOHACKE = true;
		}
		else
		{
			if (FPPPIOHACKE)
			{
				OMBLHLBDDFN.ResetTrigger("FadeOut");
				OMBLHLBDDFN.ResetTrigger("FadeIn");
				OMBLHLBDDFN.SetTrigger("FadeOut");
				EACLGLLJGAC.AKPGFBCHOBE();
			}
			FPPPIOHACKE = false;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(101224u, !FPPPIOHACKE);
	}

	public void CKMIKMJJFOG(int JFDBEBMJNEE)
	{
		if (BPPJLEBFIEG.Count > JFDBEBMJNEE)
		{
			MMABMKNFHBL = JFDBEBMJNEE;
			OBLGJKLAMBI oBLGJKLAMBI = BPPJLEBFIEG.get_Item(JFDBEBMJNEE);
			if (!oBLGJKLAMBI.AAHLILILMKP && !oBLGJKLAMBI.ACJDJIODMMN)
			{
				oBLGJKLAMBI.DEHGFGAHFOJ(LHAKAMMMCHM: true);
				KKLFNLOPMHB kKLFNLOPMHB = new KKLFNLOPMHB(oBLGJKLAMBI.PAICNDDONKG);
				kKLFNLOPMHB.GJICFGOCPED(Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE);
				OGAHJJLDFAI.FFFGAJGEOLP.OBOONDNMPED<LDAJBMHIDJF>(kKLFNLOPMHB);
			}
			oBLGJKLAMBI.FAPMMFAGJFE?.Invoke(oBLGJKLAMBI.PAICNDDONKG);
		}
	}

	private void KNJKLHECCJM()
	{
		EFECFNMMLAK(0, 0);
	}

	private bool NAIHPDLLNOH(int NIBPJNFAFLJ)
	{
		return NIBPJNFAFLJ == BNMJPEMILPL;
	}

	public void AIDGEMGAEKD(IReadOnlyDictionary<uint, OJKOJNAMLGC> PINNGLJFMOL)
	{
		if (PJNPCNICBAD == null)
		{
			Transform transform = MDCIBAPAHBI.GHHMGPGKEBD(MDCIBAPAHBI.transform);
			transform.KJKHOEOBEPE(JLDANEKNAAH: true);
			PJNPCNICBAD = new EHKDJJCHFFI(transform.gameObject);
		}
		PJNPCNICBAD.GCOIBHGFMOC();
		PJNPCNICBAD.PGMNPGBICOG(PINNGLJFMOL);
	}

	public void COOMBOOCBBN()
	{
		if (PJNPCNICBAD != null)
		{
			PJNPCNICBAD.BNMIMODLHDJ();
		}
	}

	public void KMFHCCIIOGN(bool AKBCDLMJIIH)
	{
		if (AKBCDLMJIIH)
		{
			KNJKLHECCJM();
		}
		OFAKCKHPAGK.interactable = AKBCDLMJIIH;
		if (!EOLLEPEMFJJ.isInitialized)
		{
			if (MCOHLGEJPLJ != null)
			{
				Singleton<EAFCGEBEOOI>.Instance.OMLLIAFNJAH(MCOHLGEJPLJ);
			}
			MCOHLGEJPLJ = Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(KKKOPOPNBHM(!AKBCDLMJIIH));
		}
		else
		{
			EOLLEPEMFJJ.SetBool("Lock", !AKBCDLMJIIH);
		}
		PBDHEFCDOPM.gameObject.SetActive(!AKBCDLMJIIH);
		DGJCBBDIDCP = AKBCDLMJIIH;
	}

	private void LKNKHLDLHHO()
	{
		GDAGAPKAOEO.enabled = true;
		GDAGAPKAOEO.Play();
	}

	private OJAOCNKNMHG PGPDNLBLIHO(GEDOJPFMCMG HPENAOIANLF, GEDOJPFMCMG PNBBAAOFGAC, BHJKFCLIGPC PPGAIENCJIM)
	{
		OJAOCNKNMHG result = default;
		if (HPENAOIANLF != null && !HPENAOIANLF.OCHJKPFNNCA && HPENAOIANLF.HPMLIOLJFFH == StageSide.Player2 && !HPENAOIANLF.KHJNDMJFLDB && PNBBAAOFGAC != null && !FEIGEFKHBMM.KNHLHBEEDKK(PNBBAAOFGAC.HPMLIOLJFFH, HPENAOIANLF.HPMLIOLJFFH))
		{
			if (MGEJIDFPAHG == null)
			{
				MGEJIDFPAHG = new AAADGGJANGO(HPENAOIANLF);
			}
			else
			{
				MGEJIDFPAHG.GGMBBFPLMHH(HPENAOIANLF);
			}
			int lJBBKECGECO = FKMFKJHEBJL.LHLJLJLLGLG(LLAJGHDNDDK.BJHIGAPDGBP, PNBBAAOFGAC);
			int num = FKMFKJHEBJL.CBKEMCLAKBG(LLAJGHDNDDK.BJHIGAPDGBP, PNBBAAOFGAC);
			if (PPGAIENCJIM != null)
			{
				Dictionary<long, LGKCHFJHBCM> dictionary = global::CBJBMMNFNCJ<Dictionary<long, LGKCHFJHBCM>>.BPNNBLKPKGL();
				PPGAIENCJIM.FMBIAADNHFC(dictionary);
				foreach (long key in dictionary.Keys)
				{
					if (key == HPENAOIANLF.GPNEDNDNELJ)
					{
						LGKCHFJHBCM lGKCHFJHBCM = dictionary.get_Item(key);
						lJBBKECGECO = lGKCHFJHBCM.BGNGHDPGLFL;
						num = lGKCHFJHBCM.HHCCPINIOMA;
					}
				}
				global::CBJBMMNFNCJ<Dictionary<long, LGKCHFJHBCM>>.ReleaseGlobal(dictionary);
			}
			int num2 = 0;
			for (int i = 0; i < MGEJIDFPAHG.BGFHJCLALAG.Count; i++)
			{
				OFGOLGMIBEG oFGOLGMIBEG = MGEJIDFPAHG.BGFHJCLALAG.get_Item(i);
				if ((num2 & 1) == 0 && oFGOLGMIBEG.DLGPCKOHPFI == AMEELOFALDJ.Element && EOICOPLMKAL.OMGACANCKJM((uint)lJBBKECGECO, (uint)oFGOLGMIBEG.BJHIGAPDGBP))
				{
					result.BKDIINNOIKF += LKPKEOCIFAI.CJBBBNEDPJE.JNCOFACEAPK / 10;
					result.NCIFCGOIGNN += (int)LKPKEOCIFAI.CJBBBNEDPJE.PIBGIOBKIEP;
					num2 |= 1;
				}
				if ((num2 & 2) == 0 && oFGOLGMIBEG.DLGPCKOHPFI == AMEELOFALDJ.Weapon && oFGOLGMIBEG.BJHIGAPDGBP == num)
				{
					result.BKDIINNOIKF += LKPKEOCIFAI.CJBBBNEDPJE.BOJPADKEIBF / 10;
					result.NCIFCGOIGNN += (int)LKPKEOCIFAI.CJBBBNEDPJE.GPNMEBCOJGM;
					num2 |= 2;
				}
			}
		}
		return result;
	}

	public void JDEFIEMGJBP()
	{
		foreach (IMKOMMAAPJP item in GFOMHCNOJFK)
		{
			item.MHEEICBDOEE();
		}
		GFOMHCNOJFK.Clear();
	}

	private void INCMGLNIFCN()
	{
		foreach (OBLGJKLAMBI item in PEDDNAPIKKO)
		{
			if (item.LLJMDMEOLKJ != null)
			{
				UnityEngine.Object.Destroy(item.LLJMDMEOLKJ);
			}
		}
		PEDDNAPIKKO.Clear();
	}

	public void MFFIHDBMBLK(bool ECACABAAFDJ)
	{
		Transform parent = CKGPAECNDCK.gameObject.transform.parent;
		if (parent.gameObject.activeSelf != ECACABAAFDJ)
		{
			parent.gameObject.SetActive(ECACABAAFDJ);
		}
	}

	public void EJGOMLMNFOH(KMCFPLPHIFL AJCECMHHPDG)
	{
		if (AJCECMHHPDG == null)
		{
			return;
		}
		if (!(AJCECMHHPDG is BIGJNAILOBD bIGJNAILOBD))
		{
			if (AJCECMHHPDG is IPCDJEOIKLI)
			{
				KIAJDMANFKG = 2;
			}
		}
		else
		{
			BIGJNAILOBD bIGJNAILOBD2 = bIGJNAILOBD;
			KIAJDMANFKG = bIGJNAILOBD2.FOHGDAFDCAA.HNBJHJDPKNJ;
		}
	}

	private void NCGFBCFPPLJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		IPEDCMCEPAF(CFGDFPBKCLH, FPPPIOHACKE);
	}

	[CompilerGenerated]
	internal static bool KHHCKDPKFKB(List<GEDOJPFMCMG> KJAAKCILBEH, PJMCJFAEDFP MCFCFONAKIL, ref KPDJOLAJGOE P_2)
	{
		foreach (GEDOJPFMCMG item in KJAAKCILBEH)
		{
			if (item.GPNEDNDNELJ != P_2.maker.GPNEDNDNELJ && !item.IIKLIGKJFEH && CNCNIMPHOAM.JJGBCNDCMFJ(P_2.maker.BHHDFGNPJGE, item, P_2.skillRangeShapeParams, fix64.MEKONCAOKFG(0), MCFCFONAKIL))
			{
				return true;
			}
		}
		return false;
	}

	private void OJFPKBCMNAL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		foreach (OBLGJKLAMBI item in BPPJLEBFIEG)
		{
			item?.MKIBMFGPFHB();
		}
	}

	public void CANADHBCBKI(bool ECACABAAFDJ)
	{
		OMBLHLBDDFN.SetBool("ON", ECACABAAFDJ);
		DBOFAINCONF = ECACABAAFDJ;
		if (ECACABAAFDJ)
		{
			foreach (OBLGJKLAMBI item in BPPJLEBFIEG)
			{
				if (item.LLJMDMEOLKJ.activeSelf)
				{
					item.Update();
				}
			}
			DGJHNJOBMLF.gameObject.SetActive(value: true);
		}
		else
		{
			HOPOEGOJHII.gameObject.SetActive(value: false);
		}
		OGAHJJLDFAI?.HFFOFCMHGFD?.PHPHFANJMAM.KJKHOEOBEPE(!ECACABAAFDJ);
	}

	public void HKEANKPBAED()
	{
		if (Singleton<OGNDAJIEOHA>.Instance.CMJMHIBLKGH && !EIDNMJOFNFF.APBLNLHFMCG(Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE))
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(5001232u, this);
			return;
		}
		GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE;
		if (gEDOJPFMCMG != null)
		{
			if (Singleton<OGNDAJIEOHA>.Instance.LJPIBCIJCKJ() != OGNDAJIEOHA.NNBHOMELDPG.Nothing)
			{
				return;
			}
			if (gEDOJPFMCMG.OHAAPMNAEPF && gEDOJPFMCMG.NFOLIDFJLEO)
			{
				PDOCNHDPILG.CBBIHBMBHCF(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(80350L).EIMFKKINHMG));
				return;
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(5001205u, this);
	}

	public void LFHCPLPFOIO()
	{
		int count = BPPJLEBFIEG.Count;
		for (int i = 0; i < count; i++)
		{
			if (BPPJLEBFIEG.get_Item(i).LLJMDMEOLKJ.activeSelf)
			{
				CKMIKMJJFOG(i);
				break;
			}
		}
	}

	private void HGOICEANOEP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		MAFAAIBEKAO.gameObject.SetActive(value: false);
		IGKHLPCPKFL.gameObject.SetActive(value: false);
	}

	[IteratorStateMachine(typeof(FIGAGHEOPLK))]
	public IEnumerator KKKOPOPNBHM(bool OLNJLCGMCGL)
	{
		//yield-return decompiler failed: Could not find currentField
		return new FIGAGHEOPLK(0)
		{
			_003C_003E4__this = this,
			isLock = OLNJLCGMCGL
		};
	}

	public void PCOPAGIGOFD(bool LHAKAMMMCHM)
	{
		NGIHHBNCFLP.KJKHOEOBEPE(LHAKAMMMCHM);
		if (LHAKAMMMCHM)
		{
			AIKEMIPNOGC?.EKGIFIOJFDL();
		}
		else
		{
			AIKEMIPNOGC?.IJHDOHIDJAF();
		}
	}

	public void CGFHJECHAFC()
	{
		if (BPPJLEBFIEG == null || !FPPPIOHACKE)
		{
			return;
		}
		foreach (OBLGJKLAMBI item in BPPJLEBFIEG)
		{
			if (item.LLJMDMEOLKJ.activeSelf)
			{
				item.Update();
			}
		}
	}

	public bool DOGDLFMJEIG(int PLNDEKDFFBJ, out int LIIAEDJDEMG)
	{
		LIIAEDJDEMG = 0;
		if (KIKEGJPAHMN == null || PLNDEKDFFBJ < 0 || PLNDEKDFFBJ >= KIKEGJPAHMN.Count)
		{
			return false;
		}
		LIIAEDJDEMG = KIKEGJPAHMN.get_Item(PLNDEKDFFBJ);
		return true;
	}

	private void GJLCMHDBNDC(GEDOJPFMCMG IOJPEFJHEJM)
	{
		if (IOJPEFJHEJM == null)
		{
			return;
		}
		if (IEGEKBMFDBE(IOJPEFJHEJM))
		{
			EMACKMFKHLD();
			return;
		}
		OJHBGCCDHPA(IOJPEFJHEJM);
		if (EIIHMJLEONJ(IOJPEFJHEJM))
		{
			LPMMJJIGAKD(MNDIHAJHBFM: true);
			return;
		}
		IAFAALPALCE(IOJPEFJHEJM);
		LPMMJJIGAKD(MNDIHAJHBFM: false);
	}

	private void GJNNKDOAKCE()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(5001205u, this);
	}

	private void GIPIENGALPF()
	{
		if (!(CFGDFPBKCLH is HCMEGELGGDA { ADOPBBLOAFE: var aDOPBBLOAFE }))
		{
			return;
		}
		List<(int, int)> list = global::CBJBMMNFNCJ<List<(int, int)>>.BPNNBLKPKGL();
		list.Clear();
		int i = 0;
		for (int num = aDOPBBLOAFE.Length; i < num; i++)
		{
			int num2 = aDOPBBLOAFE[i];
			if (num2 > 0)
			{
				list.Add((i, num2));
			}
		}
		if (list.Count > 1)
		{
			list.Sort(((int index, int dmg) a, (int index, int dmg) b) => a.dmg.CompareTo(b.dmg));
		}
		if (KIKEGJPAHMN == null)
		{
			KIKEGJPAHMN = new List<int>();
		}
		KIKEGJPAHMN.Clear();
		foreach (var item in list)
		{
			KIKEGJPAHMN.Add(item.Item1);
		}
		global::CBJBMMNFNCJ<List<(int, int)>>.ReleaseGlobal(list);
	}

	private void OELIBMIGBHM()
	{
		NGFAIDBNHOH.Clear();
		GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE;
		if (gEDOJPFMCMG == null)
		{
			return;
		}
		foreach (HKGPJAKNMDP item in KPGAMDGOFDE)
		{
			HKGPJAKNMDP hKGPJAKNMDP = item;
			if ((item.OHJJNCNJCCN.LFPJDEMLLCC || gEDOJPFMCMG.MDJBHGPEGOD.Contains((int)item.IMMLAELBCLA) || (CABDKIHGEDP.NKFPKIKGMLE && (gEDOJPFMCMG is JLHMKBPLDGB || gEDOJPFMCMG is OAPGPFCGHPA) && FKMFKJHEBJL.IKGMDJIAFJO(item.IMMLAELBCLA))) && Singleton<COMGBHKHDOF>.Instance.EDBLDCFNGPP((uint)gEDOJPFMCMG.MCGAGLHLLPG, hKGPJAKNMDP.IMMLAELBCLA))
			{
				NGFAIDBNHOH.Add(item);
			}
		}
	}

	private void EDOOMNNGEKG()
	{
		KNJKLHECCJM();
		Singleton<MessageSystemEx>.Instance.SendMessage(5001210u, this);
		Singleton<MessageSystemEx>.Instance.SendMessage(617u, null, this);
	}

	private void JGJDDDAEMFP(bool GNNMPHMIFFF)
	{
		if (!(null == OKHLBEBAOHJ))
		{
			if (GNNMPHMIFFF)
			{
				OKHLBEBAOHJ.ResetTrigger("Next");
				OKHLBEBAOHJ.ResetTrigger("Previous");
				OKHLBEBAOHJ.SetTrigger("Next");
			}
			else
			{
				OKHLBEBAOHJ.ResetTrigger("Next");
				OKHLBEBAOHJ.ResetTrigger("Previous");
				OKHLBEBAOHJ.SetTrigger("Previous");
			}
		}
	}

	private void LPMMJJIGAKD(bool MNDIHAJHBFM)
	{
		Transform mAFAAIBEKAO = MAFAAIBEKAO;
		MKADFMJNHOI();
		OELIBMIGBHM();
		int count = NGFAIDBNHOH.Count;
		int count2 = KPGAMDGOFDE.Count;
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.QuickLogInButton))
		{
			count2 = KPGAMDGOFDE.Count;
		}
		int num = Mathf.Min(count, count2);
		int i = 0;
		for (int j = 0; j < num; j++)
		{
			if (count < count2)
			{
				if (num - j > count)
				{
					BPPJLEBFIEG.get_Item(i).LLJMDMEOLKJ.SetActive(value: true);
					BPPJLEBFIEG.get_Item(i).PIHNOMNGOOD(JCKLKPMBLED: true);
				}
				else
				{
					int num2 = j - (num - count);
					OBLGJKLAMBI oBLGJKLAMBI = BPPJLEBFIEG.get_Item(i);
					if (NGFAIDBNHOH.get_Item(num2) == null)
					{
						oBLGJKLAMBI.LLJMDMEOLKJ.SetActive(value: false);
						oBLGJKLAMBI.LLJMDMEOLKJ.transform.SetParent(mAFAAIBEKAO);
					}
					else
					{
						GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE;
						HKGPJAKNMDP pAICNDDONKG = NGFAIDBNHOH.get_Item(num2);
						HCHDKCEELDI(MNDIHAJHBFM, pAICNDDONKG, oBLGJKLAMBI, num2, (HCMEGELGGDA)gEDOJPFMCMG);
						oBLGJKLAMBI.MKFILCAHEFO(gEDOJPFMCMG, pAICNDDONKG, num2, mAFAAIBEKAO);
						oBLGJKLAMBI.FPNPPHIPMGF(ECACABAAFDJ: true);
						oBLGJKLAMBI.LLJMDMEOLKJ.SetActive(oBLGJKLAMBI.LLJMDMEOLKJ.activeSelf);
					}
				}
			}
			else if (i < count)
			{
				if (i >= BPPJLEBFIEG.Count)
				{
					OBLGJKLAMBI item = ECFEPLOMAMI(mAFAAIBEKAO, i);
					BPPJLEBFIEG.Add(item);
				}
				OBLGJKLAMBI oBLGJKLAMBI2 = BPPJLEBFIEG.get_Item(i);
				if (NGFAIDBNHOH.get_Item(i) == null)
				{
					oBLGJKLAMBI2.LLJMDMEOLKJ.SetActive(value: false);
					oBLGJKLAMBI2.LLJMDMEOLKJ.transform.SetParent(mAFAAIBEKAO);
				}
				else
				{
					GEDOJPFMCMG gEDOJPFMCMG2 = Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE;
					HKGPJAKNMDP hKGPJAKNMDP = NGFAIDBNHOH.get_Item(i);
					if (gEDOJPFMCMG2 != null && !Singleton<COMGBHKHDOF>.Instance.EDBLDCFNGPP((uint)gEDOJPFMCMG2.MCGAGLHLLPG, hKGPJAKNMDP.IMMLAELBCLA))
					{
						BPPJLEBFIEG.get_Item(i).PIHNOMNGOOD(JCKLKPMBLED: true);
						oBLGJKLAMBI2.FPNPPHIPMGF(ECACABAAFDJ: true);
					}
					else
					{
						HCHDKCEELDI(MNDIHAJHBFM, hKGPJAKNMDP, oBLGJKLAMBI2, i, (HCMEGELGGDA)gEDOJPFMCMG2);
						oBLGJKLAMBI2.MKFILCAHEFO(gEDOJPFMCMG2, hKGPJAKNMDP, i, mAFAAIBEKAO);
						oBLGJKLAMBI2.FPNPPHIPMGF(ECACABAAFDJ: true);
						oBLGJKLAMBI2.LLJMDMEOLKJ.SetActive(oBLGJKLAMBI2.LLJMDMEOLKJ.activeSelf);
					}
				}
			}
			else if (i < BPPJLEBFIEG.Count)
			{
				BPPJLEBFIEG.get_Item(i).LLJMDMEOLKJ.SetActive(value: false);
				BPPJLEBFIEG.get_Item(i).LLJMDMEOLKJ.transform.SetParent(mAFAAIBEKAO);
			}
			i++;
		}
		for (; i < BPPJLEBFIEG.Count; i++)
		{
			BPPJLEBFIEG.get_Item(i).LLJMDMEOLKJ.SetActive(value: false);
			BPPJLEBFIEG.get_Item(i).LLJMDMEOLKJ.transform.SetParent(mAFAAIBEKAO);
		}
		EACLGLLJGAC?.LDNBEOPGFEJ();
	}

	public void MHEEICBDOEE()
	{
		JDEFIEMGJBP();
		for (int i = 0; i < BPPJLEBFIEG.Count; i++)
		{
			BPPJLEBFIEG.get_Item(i).MHEEICBDOEE();
		}
		BPPJLEBFIEG.Clear();
		KPGAMDGOFDE.Clear();
		MGBHAMFLHLG.onClick.RemoveListener(ODACIGAAJPG);
		HBNGPGALIOB.onClick.RemoveListener(EDOOMNNGEKG);
		OFAKCKHPAGK.onClick.RemoveListener(GBNMEDNDDCO);
		IGAHDDNANIJ.onClick.RemoveListener(EDOOMNNGEKG);
		DFDAMKMKCKA.onClick.RemoveListener(GBNMEDNDDCO);
		HANJGIKDFHF.onClick.RemoveListener(DGHLLJGJCEN);
		BEPFJDJCCKB.onClick.RemoveListener(DLOJKKHOOIO);
		EAABONLIILJ.onClick.RemoveListener(DGHLLJGJCEN);
		BKKONIHPMHB.onClick.RemoveListener(DLOJKKHOOIO);
		CKGPAECNDCK.onClick.RemoveListener(HKEANKPBAED);
		ICLGNFFFHNI.onClick.RemoveListener(GJNNKDOAKCE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1147u, HGOICEANOEP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(649u, CLEHLBOEKDK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(4009u, GCJMMKHLHPN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(661u, OJFPKBCMNAL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(720u, NCGFBCFPPLJ);
		if (MCOHLGEJPLJ != null)
		{
			Singleton<EAFCGEBEOOI>.Instance.OMLLIAFNJAH(MCOHLGEJPLJ);
			MCOHLGEJPLJ = null;
		}
		if (PJNPCNICBAD != null)
		{
			PJNPCNICBAD.GCOIBHGFMOC();
			PJNPCNICBAD = null;
		}
		INCMGLNIFCN();
		CFGDFPBKCLH = null;
	}

	private void EFECFNMMLAK(int EDHMIDGBDEE, int HOJBPIFDGDC)
	{
		LLCKGHGAJFP = EDHMIDGBDEE;
		BNMJPEMILPL = HOJBPIFDGDC;
	}

	[CompilerGenerated]
	private int NHKFFGHIOHN()
	{
		return JGAHEDOMLJL;
	}

	private void OJHBGCCDHPA(GEDOJPFMCMG IOJPEFJHEJM)
	{
		if (IOJPEFJHEJM == null)
		{
			EMACKMFKHLD();
			return;
		}
		List<HKGPJAKNMDP> list = IOJPEFJHEJM.PGKOIBGBNNC(MEMLGCCABGF.SpecialSkill);
		List<HKGPJAKNMDP> list2 = global::CBJBMMNFNCJ<List<HKGPJAKNMDP>>.BPNNBLKPKGL();
		list2.Clear();
		if (list != null)
		{
			foreach (HKGPJAKNMDP item in list)
			{
				if (item.OHJJNCNJCCN.GEGFPOOFMCO != null && item.OHJJNCNJCCN.GEGFPOOFMCO.FNBMEADLJEF)
				{
					list2.Add(item);
				}
			}
		}
		int count = list2.Count;
		bool flag = count > 0;
		IBJMBBMPMEE.gameObject.SetActive(flag);
		if (!flag)
		{
			EBELADCAMAJ();
			global::CBJBMMNFNCJ<List<HKGPJAKNMDP>>.ReleaseGlobal(list2);
			return;
		}
		Transform transform = IBJMBBMPMEE.transform;
		int num = 5;
		for (int i = 0; i < count; i++)
		{
			OBLGJKLAMBI oBLGJKLAMBI;
			if (i < PEDDNAPIKKO.Count)
			{
				oBLGJKLAMBI = PEDDNAPIKKO.get_Item(i);
			}
			else
			{
				oBLGJKLAMBI = new OBLGJKLAMBI(transform, i);
				PEDDNAPIKKO.Add(oBLGJKLAMBI);
			}
			oBLGJKLAMBI.MKFILCAHEFO(CFGDFPBKCLH, list2.get_Item(i), i + num, transform);
			oBLGJKLAMBI.LLJMDMEOLKJ.SetActive(value: true);
		}
		for (int j = count; j < PEDDNAPIKKO.Count; j++)
		{
			PEDDNAPIKKO.get_Item(j).LLJMDMEOLKJ.SetActive(value: false);
		}
		global::CBJBMMNFNCJ<List<HKGPJAKNMDP>>.ReleaseGlobal(list2);
	}

	private void MKADFMJNHOI()
	{
		_ = KEDLOAAONFB;
		DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.QuickLogInButton);
		if (BPPJLEBFIEG.Count >= KPGAMDGOFDE.Count)
		{
			return;
		}
		for (int i = 0; i < KPGAMDGOFDE.Count; i++)
		{
			GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE;
			HKGPJAKNMDP hKGPJAKNMDP = KPGAMDGOFDE.get_Item(i);
			if (gEDOJPFMCMG != null && Singleton<COMGBHKHDOF>.Instance.EDBLDCFNGPP((uint)gEDOJPFMCMG.MCGAGLHLLPG, hKGPJAKNMDP.IMMLAELBCLA))
			{
				OBLGJKLAMBI item = ECFEPLOMAMI(MAFAAIBEKAO, i);
				BPPJLEBFIEG.Add(item);
			}
		}
	}

	public bool JNPAPENGLLM(out int JFDBEBMJNEE)
	{
		JFDBEBMJNEE = 0;
		if (!(CFGDFPBKCLH is HCMEGELGGDA hCMEGELGGDA))
		{
			return false;
		}
		int jGAHEDOMLJL = JGAHEDOMLJL;
		if (!DOGDLFMJEIG(jGAHEDOMLJL, out var LIIAEDJDEMG))
		{
			return false;
		}
		if (!hCMEGELGGDA.OPBBPIPDIIJ(LIIAEDJDEMG, out var _))
		{
			return false;
		}
		JFDBEBMJNEE = LIIAEDJDEMG;
		return true;
	}

	public bool MMPKBDFLHJO()
	{
		return OMBLHLBDDFN.IsInTransition(0) | (OMBLHLBDDFN.GetCurrentAnimatorStateInfo(0).normalizedTime < 0.99f && OMBLHLBDDFN.GetCurrentAnimatorStateInfo(0).normalizedTime != 0f);
	}

	public void ONKHFLMAMGE(bool OIFIACEEPBO)
	{
		int count = BPPJLEBFIEG.Count;
		foreach (OBLGJKLAMBI item in BPPJLEBFIEG)
		{
			item.DEHGFGAHFOJ(LHAKAMMMCHM: false);
		}
		int num = MMABMKNFHBL;
		for (int i = 1; i <= count; i++)
		{
			num = (OIFIACEEPBO ? ((count + num - 1) % count) : ((num + 1) % count));
			OBLGJKLAMBI oBLGJKLAMBI = BPPJLEBFIEG.get_Item(num);
			if (oBLGJKLAMBI.LLJMDMEOLKJ.activeSelf)
			{
				oBLGJKLAMBI.DEHGFGAHFOJ(LHAKAMMMCHM: true);
				MMABMKNFHBL = num;
				OGAHJJLDFAI.BNOBGDLBPPM.DGBFMLNLDBK(oBLGJKLAMBI.PAICNDDONKG);
				break;
			}
		}
	}

	public void HANOLEKNMAJ()
	{
		if (KNIOLLEICMO.gameObject.activeSelf)
		{
			COCOPHJHONE.text = NJLJGIPKOMP.BKEDMONPHHN();
		}
	}

	private bool NIGJHLDBCDK(GEDOJPFMCMG PLKKMOJMPPO, HOOKCBGHHLC LKALAAJENMF)
	{
		if (PLKKMOJMPPO.BHHDFGNPJGE == null || PLKKMOJMPPO.MDOEPDEILIN == null)
		{
			return false;
		}
		PJMCJFAEDFP mCFCFONAKIL = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(PLKKMOJMPPO);
		HCEJBJJELAC iODBNOAGLBD = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NAGCHEHLIDE;
		(KAJPBNMHECA, KAJPBNMHECA, KAJPBNMHECA, KAJPBNMHECA) tuple = CNCNIMPHOAM.OCCIDCPCFOK(mCFCFONAKIL, iODBNOAGLBD, PLKKMOJMPPO.BHHDFGNPJGE, (int)LKALAAJENMF.LIPANHMCNAN, (int)PLKKMOJMPPO.AENAHKGIEBP);
		if (tuple.Item1.KMJFHKHIHJC || tuple.Item2.KMJFHKHIHJC || tuple.Item3.KMJFHKHIHJC || tuple.Item4.KMJFHKHIHJC)
		{
			return true;
		}
		return false;
	}

	private bool HNKEOLLEJOG(KKLFNLOPMHB LJBGJCEBIFN)
	{
		List<GLKMFDJKPKJ> list = global::CBJBMMNFNCJ<List<GLKMFDJKPKJ>>.BPNNBLKPKGL();
		List<uint> list2 = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		List<NCNLJOAEJGK> list3 = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		list.Clear();
		list2.Clear();
		list3.Clear();
		DKEGFJLECIO.LFFCOACJFEC(LJBGJCEBIFN.FCEENHGHECC).HKKOALHFELP(list, list2, list3);
		if (list.Count > 0)
		{
			global::CBJBMMNFNCJ<List<GLKMFDJKPKJ>>.ReleaseGlobal(list);
			global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list2);
			global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(list3);
			return true;
		}
		list.Clear();
		list2.Clear();
		list3.Clear();
		DKEGFJLECIO.MMBIELECOEG(LJBGJCEBIFN.FCEENHGHECC).HKKOALHFELP(list, list2, list3);
		if (list.Count > 0)
		{
			global::CBJBMMNFNCJ<List<GLKMFDJKPKJ>>.ReleaseGlobal(list);
			global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list2);
			global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(list3);
			return true;
		}
		return false;
	}

	private void HCHDKCEELDI(bool IDJOLHPECMD, HKGPJAKNMDP PAICNDDONKG, OBLGJKLAMBI OIAPNLFMIFI, int HFJDIJMJKPO, HCMEGELGGDA IOJPEFJHEJM)
	{
		if (!IDJOLHPECMD)
		{
			OIAPNLFMIFI.FEMPONFPHLM();
		}
		else if (KIKEGJPAHMN != null && PAICNDDONKG.OHJJNCNJCCN.IJIKJPIEEGG == BNHJPKNHGOC.OTS14NormalCharge)
		{
			bool num = HFJDIJMJKPO >= 0 && HFJDIJMJKPO < KIKEGJPAHMN.Count;
			int LOKMLJIFKIO = 0;
			bool oMPANABKGMA = false;
			bool iFALHHAAHON = false;
			if (num)
			{
				int lIIAEDJDEMG = KIKEGJPAHMN.get_Item(HFJDIJMJKPO);
				IOJPEFJHEJM.OPBBPIPDIIJ(lIIAEDJDEMG, out LOKMLJIFKIO);
				int count = KIKEGJPAHMN.Count;
				bool flag = count >= 2;
				oMPANABKGMA = flag && HFJDIJMJKPO == 0;
				iFALHHAAHON = flag && HFJDIJMJKPO == count - 1;
			}
			OIAPNLFMIFI.GMDGMPDOMJM(1, LOKMLJIFKIO, oMPANABKGMA, iFALHHAAHON, IOJPEFJHEJM.FBMJKFNDLHH);
		}
	}

	public void DKEFPEHGBPL()
	{
		AKHCIHALKCB.gameObject.SetActive(value: false);
	}

	public void APKGNOEACAI()
	{
		OOLANDMBFIK = 0L;
	}

	public void JBJPIHECIAB()
	{
		int count = BPPJLEBFIEG.Count;
		_ = MMABMKNFHBL;
		for (int i = 0; i < count; i++)
		{
			OBLGJKLAMBI oBLGJKLAMBI = BPPJLEBFIEG.get_Item(i);
			if (oBLGJKLAMBI.LLJMDMEOLKJ.activeSelf)
			{
				oBLGJKLAMBI.DEHGFGAHFOJ(LHAKAMMMCHM: true);
				OGAHJJLDFAI.BNOBGDLBPPM.DGBFMLNLDBK(oBLGJKLAMBI.PAICNDDONKG);
				OGAHJJLDFAI.BNOBGDLBPPM.FPNPPHIPMGF(ECACABAAFDJ: true);
				break;
			}
		}
	}

	private void OEHEAAEPNHH(KKLFNLOPMHB PAICNDDONKG)
	{
		HOOKCBGHHLC hOOKCBGHHLC = PAICNDDONKG.MPBKGMFCOOE?.OHJJNCNJCCN;
		if (hOOKCBGHHLC == null)
		{
			return;
		}
		LLAJGHDNDDK = hOOKCBGHHLC;
		DJNKOKAJJMF dJNKOKAJJMF = PAICNDDONKG.CKOPNEMDMHG();
		EDEFPBJEFDK.gameObject.SetActive(value: false);
		NNFHMLLEFKK.gameObject.SetActive(value: false);
		EEJONGLFHFP.enabled = false;
		GDAGAPKAOEO.enabled = false;
		AALLGADILBI = hOOKCBGHHLC.IHCHOJFOAAJ;
		GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE;
		uint gHOANJEJADK = 0u;
		int eIGDNKPHKAF = 0;
		if (gEDOJPFMCMG is IMIPKEGHHMP iMIPKEGHHMP)
		{
			gHOANJEJADK = (uint)iMIPKEGHHMP.MCGAGLHLLPG;
			eIGDNKPHKAF = 1;
		}
		else if (gEDOJPFMCMG is MJDGGFCLNLM)
		{
			gHOANJEJADK = (gEDOJPFMCMG as MJDGGFCLNLM).LCJGEJKPIFD.BJHIGAPDGBP;
			eIGDNKPHKAF = 2;
		}
		else if (gEDOJPFMCMG is BALGKLDJEIK)
		{
			gHOANJEJADK = (gEDOJPFMCMG as BALGKLDJEIK).HNOBDDMAMNP.BJHIGAPDGBP;
			eIGDNKPHKAF = 3;
		}
		else if (gEDOJPFMCMG is HPHKNEEAIHA)
		{
			gHOANJEJADK = (gEDOJPFMCMG as HPHKNEEAIHA).HHKDFLPHHAJ.BJHIGAPDGBP;
			eIGDNKPHKAF = 2;
		}
		string text = FKMFKJHEBJL.KBGHPMDONAK(hOOKCBGHHLC, gHOANJEJADK, eIGDNKPHKAF);
		bool flag = !string.IsNullOrEmpty(text);
		if (flag)
		{
			FPCDOPDIOCB.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80354), text);
		}
		AJCGPGKLDDH.gameObject.SetActive(flag);
		uint lNEABCGEHLO = 0u;
		List<uint> list = null;
		if (gEDOJPFMCMG is IMIPKEGHHMP iMIPKEGHHMP2)
		{
			lNEABCGEHLO = iMIPKEGHHMP2.OIPFDKCAJGA;
			list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
			iMIPKEGHHMP2.MFNGMIFBKOF(list);
		}
		EEEDIEHKNPC eEEDIEHKNPC = new EEEDIEHKNPC(lNEABCGEHLO, list, gEDOJPFMCMG.HPMLIOLJFFH, gEDOJPFMCMG.GPNEDNDNELJ);
		eEEDIEHKNPC.HFJKIOJDCEP(hOOKCBGHHLC.BJHIGAPDGBP);
		FKMFKJHEBJL.LJFFMCFOPHK(gEDOJPFMCMG, out var EJPEBFLLLEB);
		string aHNGDJFGGCL = FKMFKJHEBJL.EFNLGEADBIC(hOOKCBGHHLC.BJHIGAPDGBP, PIICEPJKBHJ: false, lNEABCGEHLO, list, gEDOJPFMCMG.HPMLIOLJFFH, HDOJJLEPBFK: false, 0, EJPEBFLLLEB);
		FPPIJKNDNJI.text = EOICOPLMKAL.JGDNDCLHBNO(hOOKCBGHHLC.BJHIGAPDGBP, aHNGDJFGGCL, eEEDIEHKNPC);
		HDNNIADDKFP hDNNIADDKFP = gEDOJPFMCMG as HDNNIADDKFP;
		bool flag2 = hDNNIADDKFP != null && hDNNIADDKFP.OFLCHOIHGKC().LGKKLODMJAM != null;
		NPHJOIFMKHO.KJKHOEOBEPE(flag2);
		if (flag2)
		{
			NPHJOIFMKHO.text = hDNNIADDKFP.OFLCHOIHGKC().LGKKLODMJAM.CNNHHFENDHO.EFBNCCHMFCE;
		}
		if (list != null)
		{
			global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list);
		}
		PDBNBHOFJHG.text = JPKBLHJDOAI.MEKONCAOKFG(hOOKCBGHHLC.LOFOELMBDBM);
		PEHGLPENOCI.verticalNormalizedPosition = 1f;
		GEDOJPFMCMG pLKKMOJMPPO = Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE;
		if (hOOKCBGHHLC.FNCNCBJOBGL != 0)
		{
			DIGGMNKLJGG.text = hOOKCBGHHLC.FNCNCBJOBGL.ToString();
			EBDDJBKFGBB.gameObject.SetActive(value: true);
		}
		else
		{
			EBDDJBKFGBB.gameObject.SetActive(value: false);
		}
		if (hDNNIADDKFP != null)
		{
			HDNNIADDKFP.BJNMEKJOMEP bJNMEKJOMEP = hDNNIADDKFP.OFLCHOIHGKC();
			if (bJNMEKJOMEP != null && bJNMEKJOMEP.KJPJCLPDAMB != 0)
			{
				EPHLKKHPBDG.text = hDNNIADDKFP.OFLCHOIHGKC()?.KJPJCLPDAMB.ToString();
				EHHOLNOGFPM.KJKHOEOBEPE(JLDANEKNAAH: true);
				goto IL_02f8;
			}
		}
		EHHOLNOGFPM.KJKHOEOBEPE(JLDANEKNAAH: false);
		goto IL_02f8;
		IL_02f8:
		bool flag3 = DNHBKLFKAJE(PAICNDDONKG);
		bool flag4 = true;
		bool flag5 = gEDOJPFMCMG is HDNNIADDKFP;
		ENHHAPMJDAI.KJKHOEOBEPE(flag5);
		NKPFFEKHIKO.KJKHOEOBEPE(flag5);
		DGKIDHEDGAI.KJKHOEOBEPE(!flag5);
		if (!DGJCBBDIDCP)
		{
			PBDHEFCDOPM.gameObject.SetActive(value: true);
			if (dJNKOKAJJMF.LEIBJPICGCB)
			{
				if (DBACILDAJOG)
				{
					NAEOEEALELC.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6012L).EIMFKKINHMG.EFBNCCHMFCE;
					EDEFPBJEFDK.gameObject.SetActive(value: true);
					if (!NAIHPDLLNOH(16))
					{
						LKNKHLDLHHO();
					}
					EFECFNMMLAK(0, 16);
				}
				else
				{
					NAEOEEALELC.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6012L).EIMFKKINHMG.EFBNCCHMFCE;
					DICGIJGCIBN.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6048L).EIMFKKINHMG.EFBNCCHMFCE;
					NNFHMLLEFKK.gameObject.SetActive(value: true);
					if (EEJONGLFHFP != null && !NAIHPDLLNOH(16))
					{
						LKNKHLDLHHO();
					}
					EFECFNMMLAK(16, 0);
				}
			}
			else if (dJNKOKAJJMF.GEGBBEHOGAB)
			{
				if (OHEBPHLJODA(pLKKMOJMPPO, hOOKCBGHHLC))
				{
					NAEOEEALELC.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6010L).EIMFKKINHMG.EFBNCCHMFCE;
					EDEFPBJEFDK.gameObject.SetActive(value: true);
					if (!NAIHPDLLNOH(1))
					{
						LKNKHLDLHHO();
					}
					EFECFNMMLAK(0, 1);
				}
				else
				{
					DICGIJGCIBN.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6003L).EIMFKKINHMG.EFBNCCHMFCE;
					NAEOEEALELC.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6010L).EIMFKKINHMG.EFBNCCHMFCE;
					NNFHMLLEFKK.gameObject.SetActive(value: true);
					if (EEJONGLFHFP != null && !CIBGMPJEBEF(1))
					{
						LDIJFFFOOPD();
					}
					EFECFNMMLAK(1, 0);
				}
			}
			else if (dJNKOKAJJMF.LIIKCLJGIPC)
			{
				if (NNIEKBCKAAC(pLKKMOJMPPO, dJNKOKAJJMF.HALKACEDFEP))
				{
					NAEOEEALELC.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6011L).EIMFKKINHMG.EFBNCCHMFCE;
					EDEFPBJEFDK.gameObject.SetActive(value: true);
					if (!NAIHPDLLNOH(2))
					{
						LKNKHLDLHHO();
					}
					EFECFNMMLAK(0, 2);
				}
				else
				{
					NAEOEEALELC.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6011L).EIMFKKINHMG.EFBNCCHMFCE;
					DICGIJGCIBN.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6003L).EIMFKKINHMG.EFBNCCHMFCE;
					NNFHMLLEFKK.gameObject.SetActive(value: true);
					if (EEJONGLFHFP != null && !CIBGMPJEBEF(2))
					{
						LDIJFFFOOPD();
					}
					EFECFNMMLAK(2, 0);
				}
			}
			else if (dJNKOKAJJMF.AHMOMJHBDLN)
			{
				bool flag6 = NIGJHLDBCDK(pLKKMOJMPPO, hOOKCBGHHLC);
				if (hOOKCBGHHLC.AHMOMJHBDLN && !flag6)
				{
					NAEOEEALELC.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6009L).EIMFKKINHMG.EFBNCCHMFCE;
					DICGIJGCIBN.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6003L).EIMFKKINHMG.EFBNCCHMFCE;
					NNFHMLLEFKK.gameObject.SetActive(value: true);
					if (EEJONGLFHFP != null && !CIBGMPJEBEF(64))
					{
						LDIJFFFOOPD();
					}
					EFECFNMMLAK(64, 0);
				}
				else
				{
					NAEOEEALELC.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6009L).EIMFKKINHMG.EFBNCCHMFCE;
					EDEFPBJEFDK.gameObject.SetActive(value: true);
					if (!NAIHPDLLNOH(64))
					{
						LKNKHLDLHHO();
					}
					EFECFNMMLAK(0, 64);
				}
			}
			else if (dJNKOKAJJMF.EPICLGCBHEC && dJNKOKAJJMF.JHPFJALHPFC)
			{
				bool flag7 = HNKEOLLEJOG(PAICNDDONKG);
				int iGPFKLFJLLB = (int)dJNKOKAJJMF.IGPFKLFJLLB;
				if (flag7)
				{
					NAEOEEALELC.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6093L).EIMFKKINHMG.EFBNCCHMFCE;
					EDEFPBJEFDK.gameObject.SetActive(value: true);
					if (!NAIHPDLLNOH(iGPFKLFJLLB))
					{
						LKNKHLDLHHO();
					}
					EFECFNMMLAK(0, iGPFKLFJLLB);
				}
				else
				{
					DICGIJGCIBN.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6003L).EIMFKKINHMG.EFBNCCHMFCE;
					NAEOEEALELC.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6010L).EIMFKKINHMG.EFBNCCHMFCE;
					NNFHMLLEFKK.gameObject.SetActive(value: true);
					if (EEJONGLFHFP != null && !CIBGMPJEBEF(iGPFKLFJLLB))
					{
						LDIJFFFOOPD();
					}
					EFECFNMMLAK(iGPFKLFJLLB, 0);
				}
			}
			else
			{
				flag4 = false;
			}
		}
		else
		{
			flag4 = false;
		}
		flag4 |= flag3;
		PBDHEFCDOPM.gameObject.SetActive(flag4);
		NJJNOPDBJHA();
		DKEFPEHGBPL();
		DKENLDGDNMI(hOOKCBGHHLC);
	}

	private void DLOJKKHOOIO()
	{
		if (Singleton<OGNDAJIEOHA>.Instance.LMJKKCCJNNG)
		{
			UnityEngine.Debug.LogWarning("预算未返回结果，不可切换角色");
			return;
		}
		IMKOMMAAPJP iMKOMMAAPJP = null;
		int num = 0;
		using (List<IMKOMMAAPJP>.Enumerator enumerator = GFOMHCNOJFK.GetEnumerator())
		{
			while (enumerator.MoveNext() && !enumerator.Current.IGCFMDGKKEH())
			{
				num++;
			}
		}
		if (GFOMHCNOJFK.Count <= 0)
		{
			return;
		}
		if (num == GFOMHCNOJFK.Count - 1)
		{
			iMKOMMAAPJP = GFOMHCNOJFK.First();
		}
		else
		{
			int num2 = num + 1;
			if (num2 > 0 && num2 < GFOMHCNOJFK.Count)
			{
				iMKOMMAAPJP = GFOMHCNOJFK.get_Item(num2);
			}
		}
		if (NIELCFICOEB.gameObject.activeSelf)
		{
			JGJDDDAEMFP(GNNMPHMIFFF: true);
		}
		iMKOMMAAPJP?.LFOBCGNGCPB();
	}

	private void CLEHLBOEKDK(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (FPPPIOHACKE)
		{
			GJLCMHDBNDC(CFGDFPBKCLH);
		}
	}

	public string GLIBMOFFOLI()
	{
		return NAEOEEALELC.text;
	}

	private void EMACKMFKHLD()
	{
		EBELADCAMAJ();
		IBJMBBMPMEE.gameObject.SetActive(value: false);
	}

	public void ALBOIAMPCFF()
	{
		LGAEHABLIHL.AKPGFBCHOBE();
	}

	public void DOCCIIEPPIP(int JFDBEBMJNEE)
	{
		if (PEDDNAPIKKO.Count > JFDBEBMJNEE)
		{
			OBLGJKLAMBI oBLGJKLAMBI = PEDDNAPIKKO.get_Item(JFDBEBMJNEE);
			if (oBLGJKLAMBI.LLJMDMEOLKJ.activeInHierarchy && oBLGJKLAMBI.AGGKCFOLOFB.enabled && oBLGJKLAMBI.AGGKCFOLOFB.interactable)
			{
				oBLGJKLAMBI.FAPMMFAGJFE?.Invoke(oBLGJKLAMBI.PAICNDDONKG);
				CGBMGEDJEOK.GIHGGCIHBLK(1020006);
			}
		}
	}

	public void NIMMFFKABHD()
	{
		if (BPPJLEBFIEG == null)
		{
			return;
		}
		foreach (OBLGJKLAMBI item in BPPJLEBFIEG)
		{
			item?.DEHGFGAHFOJ(LHAKAMMMCHM: false);
		}
		OGAHJJLDFAI?.BNOBGDLBPPM?.FPNPPHIPMGF(ECACABAAFDJ: false);
	}

	private void GCJMMKHLHPN(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if ((bool)IHIJNGMLPPK.PGLIFEADPLM)
		{
			return;
		}
		foreach (OBLGJKLAMBI item in BPPJLEBFIEG)
		{
			item?.MKIBMFGPFHB();
		}
	}

	private bool CIBGMPJEBEF(int NIBPJNFAFLJ)
	{
		return NIBPJNFAFLJ == LLCKGHGAJFP;
	}

	public void KACDFFFCEEB(KKLFNLOPMHB PAICNDDONKG, GEDOJPFMCMG IOJPEFJHEJM, bool PKMOINEKCNC = false)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 93;
		/*Error near IL_0004: Unknown opcode: 0xCC*/;
	}

	private bool NNIEKBCKAAC(GEDOJPFMCMG PLKKMOJMPPO, MADPBOMAJEK ELBHPAHKHIL)
	{
		KPDJOLAJGOE kPDJOLAJGOE = default;
		kPDJOLAJGOE.maker = PLKKMOJMPPO;
		kPDJOLAJGOE.skillRangeShapeParams = ELBHPAHKHIL;
		List<GEDOJPFMCMG> list = global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.BPNNBLKPKGL();
		PJMCJFAEDFP mCFCFONAKIL = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(kPDJOLAJGOE.maker);
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.GNHCPMOBOMB(kPDJOLAJGOE.maker.HPMLIOLJFFH, list);
		bool flag = KHHCKDPKFKB(list, mCFCFONAKIL, ref kPDJOLAJGOE);
		if (!flag)
		{
			list.Clear();
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.KFODEJOPCIC(kPDJOLAJGOE.maker.HPMLIOLJFFH, list);
			flag = KHHCKDPKFKB(list, mCFCFONAKIL, ref kPDJOLAJGOE);
		}
		global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.ReleaseGlobal(list);
		return flag;
	}

	public GHJINGEHKHC(IMACBEIAMOK DOOKDDOEPED, Transform KMJIHGABOMM)
	{
		LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		PPJGFEAOAKE = component.GMBACJEEACH<Transform>("mGrpChrSkill");
		NIELCFICOEB = component.GMBACJEEACH<Transform>("mTransformSkillInfo");
		MEDCABIJEEO = component.GMBACJEEACH<Transform>("mTransOTSSwitch");
		MDCIBAPAHBI = component.GMBACJEEACH<ScrollListChild>("mGrpGridTrigger");
		OGAHJJLDFAI = DOOKDDOEPED;
		LLJMDMEOLKJ = PPJGFEAOAKE.gameObject;
		EACLGLLJGAC = new CMNMBFLLOEL(LLJMDMEOLKJ, BNNFHJFCMOF: true);
		OMBLHLBDDFN = PPJGFEAOAKE.GetComponent<Animator>();
		OMBLHLBDDFN.keepAnimatorControllerStateOnDisable = true;
		OKHLBEBAOHJ = NIELCFICOEB.GetComponent<Animator>();
		FKKBGDIMCEA = component.GMBACJEEACH<Transform>("mTrans_RoundEnd");
		DGJHNJOBMLF = component.GMBACJEEACH<Transform>("mTransSkillReleaseInfo");
		DGJHNJOBMLF.gameObject.SetActive(value: false);
		MAFAAIBEKAO = component.GMBACJEEACH<Transform>("mSkillListRoot");
		IBJMBBMPMEE = component.GMBACJEEACH<ScrollListChild>("mTransSwordSkill");
		IGKHLPCPKFL = component.GMBACJEEACH<Transform>("mTransSkillBg");
		NCBAANCPLLJ = component.GMBACJEEACH<Transform>("mTransSkillNumInfo");
		EBDDJBKFGBB = component.GMBACJEEACH<Transform>("mTransCD");
		DIGGMNKLJGG = component.GMBACJEEACH<Text>("mCDTime");
		EHHOLNOGFPM = component.GMBACJEEACH<Transform>("mTransRange");
		EPHLKKHPBDG = component.GMBACJEEACH<Text>("mTextRange");
		PEHGLPENOCI = component.GMBACJEEACH<ScrollRect>("mSRSkillDes");
		AIKEMIPNOGC = PEHGLPENOCI?.GetComponent<HIDInputBindPage>();
		NGIHHBNCFLP = component.GMBACJEEACH<Transform>("GrpSkillSel");
		BPFDNKFLLAB = PEHGLPENOCI?.GetComponent<GFPSScrollInput>();
		DFIGEGHCPPO = component.GMBACJEEACH<Text>("mSkillInformationSteady");
		if (DFIGEGHCPPO != null)
		{
			DFIGEGHCPPO.gameObject.SetActive(value: false);
		}
		FPPIJKNDNJI = component.GMBACJEEACH<UIRichText>("mSkillInformation");
		FPPIJKNDNJI.EDGMLECEGOB(null, LMIFAPIKJAL: true, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		NPHJOIFMKHO = component.GMBACJEEACH<UIRichText>("mTextTips");
		AJCGPGKLDDH = component.GMBACJEEACH<Transform>("mTransSteadyTips");
		FPCDOPDIOCB = component.GMBACJEEACH<Text>("mTxtSteadyTips");
		PDBNBHOFJHG = component.GMBACJEEACH<Text>("mSkillName");
		HBNGPGALIOB = component.GMBACJEEACH<Button>("mCancelBtn");
		OFAKCKHPAGK = component.GMBACJEEACH<Button>("mConfirmBtn");
		EOLLEPEMFJJ = OFAKCKHPAGK.GetComponent<Animator>();
		EOLLEPEMFJJ.keepAnimatorControllerStateOnDisable = true;
		IGAHDDNANIJ = BJELBPNBMGF.HFDJAMHIMAA<UIContainer>(NIELCFICOEB, "Trans_GrpOTS/GrpBottom/GtpAction/BtnCancel").BAELAHFIHKD();
		DFDAMKMKCKA = BJELBPNBMGF.HFDJAMHIMAA<UIContainer>(NIELCFICOEB, "Trans_GrpOTS/GrpBottom/GtpAction/BtnConfirm").BAELAHFIHKD();
		HANJGIKDFHF = BJELBPNBMGF.HFDJAMHIMAA<UIContainer>(NIELCFICOEB, "Trans_GrpOTS/GrpTargetSwitch/Root/BtnLeft").BAELAHFIHKD();
		BEPFJDJCCKB = BJELBPNBMGF.HFDJAMHIMAA<UIContainer>(NIELCFICOEB, "Trans_GrpOTS/GrpTargetSwitch/Root/BtnRight").BAELAHFIHKD();
		HOPOEGOJHII = component.GMBACJEEACH<Transform>("mTransNormalSwitch");
		HOPOEGOJHII.gameObject.SetActive(value: false);
		EAABONLIILJ = BJELBPNBMGF.HFDJAMHIMAA<UIContainer>(PPJGFEAOAKE, "GrpTargetSwitch/Root/BtnLeft").BAELAHFIHKD();
		BKKONIHPMHB = BJELBPNBMGF.HFDJAMHIMAA<UIContainer>(PPJGFEAOAKE, "GrpTargetSwitch/Root/BtnRight").BAELAHFIHKD();
		HCDGEMDPOEI = component.GMBACJEEACH<Transform>("mTransOTSTargetContent");
		HCDGEMDPOEI.gameObject.SetActive(value: false);
		KNIOLLEICMO = component.GMBACJEEACH<Transform>("mTransOTS");
		COCOPHJHONE = component.GMBACJEEACH<Text>("mTxtCurTime");
		AKILHCHGLED = component.GMBACJEEACH<Text>("mTxtTargetName");
		PBDHEFCDOPM = component.GMBACJEEACH<Transform>("mTransGrid");
		NAEOEEALELC = component.GMBACJEEACH<Text>("mTxtGridTips");
		DICGIJGCIBN = component.GMBACJEEACH<Text>("mTxtSkillTips");
		EDEFPBJEFDK = component.GMBACJEEACH<Transform>("mGrpGrid");
		NNFHMLLEFKK = component.GMBACJEEACH<Transform>("mGrpSkill");
		ENHHAPMJDAI = component.GMBACJEEACH<Transform>("mGrpSupportSkill");
		DGKIDHEDGAI = component.GMBACJEEACH<Transform>("mGrpNormalSkill");
		GDAGAPKAOEO = component.GMBACJEEACH<Animation>("mAniGrpGrid");
		EEJONGLFHFP = component.GMBACJEEACH<Animation>("mAniGrpSkill");
		LMJANGMNAJJ = component.GMBACJEEACH<Transform>("mGrpSuppress");
		ELFAJDHMPFE = component.GMBACJEEACH<Text>("mTxtSuppress");
		JOOCCNKKLNJ = component.GMBACJEEACH<Animation>("mAniSuppress");
		AKHCIHALKCB = component.GMBACJEEACH<Transform>("mTransAttack");
		FDDOFONFKBI = component.GMBACJEEACH<Text>("mTextAttack");
		DPHLDGKBKMM = component.GMBACJEEACH<Animation>("mAnimAttack");
		ILFOAOGIJBP = component.GMBACJEEACH<Image>("mTransSkillInfoImgElement");
		JJLKDLAPHLE = component.GMBACJEEACH<Transform>("mMultiTargetBackGo");
		MGBHAMFLHLG = component.GMBACJEEACH<Button>("mMultiTargetBackBtn");
		LDKODJMJJBM = component.GMBACJEEACH<ScrollListChild>("m_MultiTargetChild");
		JJLKDLAPHLE.gameObject.SetActive(value: false);
		LDKODJMJJBM.gameObject.SetActive(value: false);
		MGBHAMFLHLG.onClick.AddListener(ODACIGAAJPG);
		NKPFFEKHIKO = component.GMBACJEEACH<Transform>("mTrans_BtnSupportQuit");
		ICLGNFFFHNI = component.GMBACJEEACH<Button>("mBtn_BtnSupportQuit");
		ICLGNFFFHNI.onClick.AddListener(GJNNKDOAKCE);
		NKPFFEKHIKO.KJKHOEOBEPE(JLDANEKNAAH: false);
		PAIAAIBNHNF = () => JGAHEDOMLJL;
		DNJKCOCOPJC = component.GMBACJEEACH<Transform>("mTrans_Recharge");
		JJNCALLJDNF = component.GMBACJEEACH<Text>("mText_Recharge");
		HBNGPGALIOB.onClick.AddListener(EDOOMNNGEKG);
		OFAKCKHPAGK.onClick.AddListener(GBNMEDNDDCO);
		IGAHDDNANIJ.onClick.AddListener(EDOOMNNGEKG);
		DFDAMKMKCKA.onClick.AddListener(GBNMEDNDDCO);
		HANJGIKDFHF.onClick.AddListener(DGHLLJGJCEN);
		BEPFJDJCCKB.onClick.AddListener(DLOJKKHOOIO);
		EAABONLIILJ.onClick.AddListener(DGHLLJGJCEN);
		BKKONIHPMHB.onClick.AddListener(DLOJKKHOOIO);
		CKGPAECNDCK = component.GMBACJEEACH<Button>("mBtnStandby");
		Transform iIHMKDNGOAA = component.GMBACJEEACH<Transform>("mKeyRootStandy");
		Text text = MHCKECCEIAH.HHLHDJKKDAG(iIHMKDNGOAA);
		if (text != null)
		{
			text.text = "Z";
		}
		Transform iIHMKDNGOAA2 = component.GMBACJEEACH<Transform>("mKeyRootSupportQuit");
		Text text2 = MHCKECCEIAH.HHLHDJKKDAG(iIHMKDNGOAA2);
		if (text2 != null)
		{
			text2.text = "Z";
		}
		GameObject gameObject = MHCKECCEIAH.KKMIBJHIEFN(iIHMKDNGOAA);
		GameObject pJIBLJBPEAO = MHCKECCEIAH.KKMIBJHIEFN(iIHMKDNGOAA2);
		bool? flag = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB?.IBNFNEBOHML;
		bool flag2 = false;
		HNOIJIAPLAD hNOIJIAPLAD = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB;
		if (hNOIJIAPLAD != null)
		{
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(hNOIJIAPLAD.BJHIGAPDGBP, NOFFPLPFIDD: false);
			flag2 = oJKLJBHFLLF == null || oJKLJBHFLLF.IGAHIEELFOG <= 0;
		}
		bool flag3 = !flag.HasValue || !flag.Value;
		bool flag4 = (flag3 || (!flag3 && !flag2)) && GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC;
		gameObject.gameObject.SetActive(flag4);
		pJIBLJBPEAO.KJKHOEOBEPE(flag4);
		CKGPAECNDCK.onClick.AddListener(HKEANKPBAED);
		Transform parent = CKGPAECNDCK.gameObject.transform.parent;
		MAFAAIBEKAO.gameObject.SetActive(value: false);
		IGKHLPCPKFL.gameObject.SetActive(value: false);
		KPMLOMPKFNH = parent.transform.localPosition;
		MFFIHDBMBLK(ECACABAAFDJ: false);
		NAEOEEALELC.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6012L).EIMFKKINHMG.EFBNCCHMFCE;
		Singleton<MessageSystemEx>.Instance.AddListener(1147u, HGOICEANOEP);
		Singleton<MessageSystemEx>.Instance.AddListener(649u, CLEHLBOEKDK);
		Singleton<MessageSystemEx>.Instance.AddListener(4009u, GCJMMKHLHPN);
		Singleton<MessageSystemEx>.Instance.AddListener(661u, OJFPKBCMNAL);
		Singleton<MessageSystemEx>.Instance.AddListener(720u, NCGFBCFPPLJ);
	}

	private void GBNMEDNDDCO()
	{
		if (!Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.EDFGGBOLIEP.CEGLHPJPGDC)
		{
			KNJKLHECCJM();
			Singleton<MessageSystemEx>.Instance.SendMessage(5001211u, this, KIAJDMANFKG);
		}
	}

	private void DKENLDGDNMI(HOOKCBGHHLC AIKBJPMLPEI)
	{
		if (AIKBJPMLPEI.IJIKJPIEEGG != BNHJPKNHGOC.OTS14NormalCharge)
		{
			DNJKCOCOPJC.gameObject.SetActive(value: false);
			return;
		}
		if (!DOGDLFMJEIG(JGAHEDOMLJL, out var LIIAEDJDEMG))
		{
			DNJKCOCOPJC.gameObject.SetActive(value: false);
			return;
		}
		if (!(CFGDFPBKCLH is HCMEGELGGDA hCMEGELGGDA) || !hCMEGELGGDA.OPBBPIPDIIJ(LIIAEDJDEMG, out var LOKMLJIFKIO))
		{
			DNJKCOCOPJC.gameObject.SetActive(value: false);
			return;
		}
		DNJKCOCOPJC.gameObject.SetActive(value: true);
		JJNCALLJDNF.text = PNHDIBOPBEL.JIAKDABOCMA(LOKMLJIFKIO);
	}

	private bool EIIHMJLEONJ(GEDOJPFMCMG IOJPEFJHEJM)
	{
		if (!(IOJPEFJHEJM is HCMEGELGGDA { ADOPBBLOAFE: not null } hCMEGELGGDA))
		{
			return false;
		}
		if (!hCMEGELGGDA.KIMAEBLBCFD(out var PLDNADKNAIA))
		{
			return false;
		}
		GIPIENGALPF();
		KPGAMDGOFDE.Clear();
		if (KIKEGJPAHMN.Count == 0)
		{
			KPGAMDGOFDE.Add(PLDNADKNAIA);
		}
		else
		{
			int count = KIKEGJPAHMN.Count;
			for (int i = 0; i < count; i++)
			{
				KPGAMDGOFDE.Add(PLDNADKNAIA);
			}
		}
		return true;
	}

	private void LDIJFFFOOPD()
	{
		EEJONGLFHFP.enabled = true;
		EEJONGLFHFP.Play();
	}

	public bool DNHBKLFKAJE(KKLFNLOPMHB LJBGJCEBIFN)
	{
		if (!DCLHKGBAGPK.JJNICLMDILM(LJBGJCEBIFN))
		{
			LDKODJMJJBM.gameObject.SetActive(value: false);
			JJLKDLAPHLE.gameObject.SetActive(value: false);
			return false;
		}
		LDKODJMJJBM.gameObject.SetActive(value: true);
		if (MICDCODFAJM == null)
		{
			OOOAGONIOJI = new DCLHKGBAGPK();
			Transform oFMMBJAKPIN = LDKODJMJJBM.GHHMGPGKEBD();
			MICDCODFAJM = new EBKFKAJNIIE(this, oFMMBJAKPIN);
		}
		OOOAGONIOJI.BFGDLCJNHGK(LJBGJCEBIFN);
		MICDCODFAJM.OOBMAFNFHCM(OOOAGONIOJI);
		bool active = LJBGJCEBIFN.CCAGLCECIOB.GPNEDNDNELJ != 0;
		JJLKDLAPHLE.gameObject.SetActive(active);
		return true;
	}

	public void NJJNOPDBJHA()
	{
		LMJANGMNAJJ.gameObject.SetActive(value: false);
	}

	private void ODACIGAAJPG()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(5001234u, this);
	}

	public void KOLMICAJKDD(int JFDBEBMJNEE)
	{
		if (BPPJLEBFIEG.Count > JFDBEBMJNEE)
		{
			MMABMKNFHBL = JFDBEBMJNEE;
			OBLGJKLAMBI oBLGJKLAMBI = BPPJLEBFIEG.get_Item(JFDBEBMJNEE);
			if (oBLGJKLAMBI.LLJMDMEOLKJ.activeInHierarchy && oBLGJKLAMBI.AGGKCFOLOFB.enabled && oBLGJKLAMBI.AGGKCFOLOFB.interactable)
			{
				oBLGJKLAMBI.FAPMMFAGJFE?.Invoke(oBLGJKLAMBI.PAICNDDONKG);
				CGBMGEDJEOK.GIHGGCIHBLK(1020006);
			}
		}
	}

	private bool IEGEKBMFDBE(GEDOJPFMCMG IOJPEFJHEJM)
	{
		bool flag = IOJPEFJHEJM is HDNNIADDKFP;
		ENHHAPMJDAI.KJKHOEOBEPE(flag);
		NKPFFEKHIKO.KJKHOEOBEPE(flag);
		DGKIDHEDGAI.KJKHOEOBEPE(!flag);
		if (!flag)
		{
			return false;
		}
		HDNNIADDKFP.BJNMEKJOMEP bJNMEKJOMEP = ((HDNNIADDKFP)IOJPEFJHEJM).OFLCHOIHGKC();
		if (bJNMEKJOMEP != null)
		{
			LuaBindingNew component = ENHHAPMJDAI.GetComponent<LuaBindingNew>();
			Image image = component.GMBACJEEACH<Image>("mImgIcon");
			Text text = component.GMBACJEEACH<Text>("mTextName");
			Text text2 = component.GMBACJEEACH<Text>("mTextSkillNum");
			Image image2 = component.GMBACJEEACH<Image>("mImgSkillIcon");
			Image image3 = component.GMBACJEEACH<Image>("mImgProgress");
			Image image4 = component.GMBACJEEACH<Image>("mImgProgressAdd");
			text.text = bJNMEKJOMEP.JJAHBJMFAGF.DJALINLLLHN.EFBNCCHMFCE;
			int num = bJNMEKJOMEP.CPLGEEAIPKL();
			text2.text = "-" + num;
			image2.sprite = APCFNMEIDEM.FJJMIHIFIEA(bJNMEKJOMEP.NPPAMLKFKNA.OHJJNCNJCCN.GPCAEFFCAME);
			int num2 = bJNMEKJOMEP.MAHLCDNNBGM - num;
			image3.fillAmount = Mathf.Max(0f, (float)num2 / (float)bJNMEKJOMEP.OGCCPIJNOAM);
			image4.fillAmount = Mathf.Max(0f, (float)bJNMEKJOMEP.MAHLCDNNBGM / (float)bJNMEKJOMEP.OGCCPIJNOAM);
			image.sprite = APCFNMEIDEM.JAPCCMLLBPK(bJNMEKJOMEP.JJAHBJMFAGF.BJHIGAPDGBP);
		}
		return true;
	}

	public void HCBMGOFIGLH()
	{
		if (FPPPIOHACKE)
		{
			if (DBOFAINCONF)
			{
				DGJHNJOBMLF.gameObject.SetActive(value: true);
				OMBLHLBDDFN.SetBool("ON", value: true);
			}
			GJLCMHDBNDC(CFGDFPBKCLH);
		}
	}

	private void BIIJKPGANBC(GEDOJPFMCMG IOJPEFJHEJM)
	{
		if (OOLANDMBFIK != 0L)
		{
			FJMFBBIBHMB = false;
			foreach (IMKOMMAAPJP item in GFOMHCNOJFK)
			{
				if (item.IOGFBKLIEBA.GPNEDNDNELJ == OOLANDMBFIK)
				{
					FJMFBBIBHMB = true;
				}
				if (item.IGCFMDGKKEH())
				{
					break;
				}
			}
		}
		if (IOJPEFJHEJM != null)
		{
			OOLANDMBFIK = IOJPEFJHEJM.GPNEDNDNELJ;
		}
	}

	public void DGHGPCIELHH(bool OIFIACEEPBO)
	{
		int count = BPPJLEBFIEG.Count;
		int num = MMABMKNFHBL;
		if (NCLIFGJMABN.HMPIAHGAOHN() && count <= 1)
		{
			return;
		}
		for (int i = 1; i <= count; i++)
		{
			num = (OIFIACEEPBO ? ((count + num - 1) % count) : ((num + 1) % count));
			if (BPPJLEBFIEG.get_Item(num).LLJMDMEOLKJ.activeSelf)
			{
				CKMIKMJJFOG(num);
				break;
			}
		}
	}

	public void FKFINAJFBPH(KKLFNLOPMHB PAICNDDONKG)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 93;
		/*Error near IL_0004: Unknown opcode: 0xCC*/;
	}
}
