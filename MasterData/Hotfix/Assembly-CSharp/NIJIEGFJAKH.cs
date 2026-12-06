using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NIJIEGFJAKH : KOOODOBOGBA.CEPFGOGEGON.AMMMICDLGBJ
{
	[CompilerGenerated]
	private sealed class LJIEOEHAEOD
	{
		public KeyValuePair<uint, JFDMGCFOLLO> curGun;

		public NIJIEGFJAKH _003C_003E4__this;

		public LJIEOEHAEOD()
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
	private sealed class KIBJPCGOGKM
	{
		public EOICOPLMKAL cmdData;

		public LJIEOEHAEOD CS_0024_003C_003E8__locals1;

		internal void IPMNBONOCFJ()
		{
			int dFEOLOMNKLF = CS_0024_003C_003E8__locals1.curGun.Value.NDLCNIDOGAJ;
			CS_0024_003C_003E8__locals1._003C_003E4__this.ELJAAJIPCKH.MPCNKJNKGOL(cmdData, cmdData.JJDBINEHHEK, dFEOLOMNKLF, 0uL);
		}

		public KIBJPCGOGKM()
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

	private MICJOAPKCJA HEDHNILIIEE;

	public NMBOIIEBLIK AJFFIPEEMKH;

	protected KCNALCBOMGF.PCOFMNHPPAN MPCFEAHNHGK;

	protected KCNALCBOMGF.DIBGEDDONGB FCFOFBFAFKK;

	private float EOKJKIBGLGN;

	private float LBDOJJPIFFA;

	private float ADKOHCCFACD;

	private float FBOCLCADGAE;

	private BAOMMGKLFOI CMHFEODMGJP;

	private bool IPNOLKCOMLE;

	private Queue<KCNALCBOMGF.ACABMPJGECD> EFAOOAJHONF = new Queue<KCNALCBOMGF.ACABMPJGECD>();

	public Dictionary<Collider, KCNALCBOMGF.HCNKHJLGEFJ> PCBOCHMCEMI = new Dictionary<Collider, KCNALCBOMGF.HCNKHJLGEFJ>();

	public Dictionary<uint, KCNALCBOMGF.HCNKHJLGEFJ> FCJNLCAOIJD = new Dictionary<uint, KCNALCBOMGF.HCNKHJLGEFJ>();

	private List<KCNALCBOMGF.LNLPANGIKFA> LBLIBFDCMJO = new List<KCNALCBOMGF.LNLPANGIKFA>(15);

	private KCNALCBOMGF.HCNKHJLGEFJ HNJOMOOJMFK;

	private KCNALCBOMGF.LBDBDECIKBL JMHEEDOFAEM;

	private AJKNCHEJGEA OFOJGNMNODN;

	public BAOMMGKLFOI ELJAAJIPCKH
	{
		get
		{
			if (CMHFEODMGJP == null)
			{
				CMHFEODMGJP = Singleton<BAOMMGKLFOI>.Instance;
			}
			if (OFOJGNMNODN != null && !OFOJGNMNODN.LLLONELJNAG)
			{
				OFOJGNMNODN.OFCHJEBIIKP();
			}
			return CMHFEODMGJP;
		}
	}

	public KCNALCBOMGF.LNLPANGIKFA MKHLOGLFHHO(int ADGAEJOCILH)
	{
		foreach (KCNALCBOMGF.LNLPANGIKFA item in LBLIBFDCMJO)
		{
			if (item.HBHJPAJAFIH == ADGAEJOCILH)
			{
				return item;
			}
		}
		return null;
	}

	private void FFBIIDJJBHB()
	{
		EFPAFAJKLJK();
	}

	private void EHBAIMMONHA()
	{
		if (FPBFKNMHPJF.HJDOGMMOIGF.NJPHIOHJBJJ == 0)
		{
			LoggerHelper.Error(" darkPlayerData is null ");
			return;
		}
		AJFFIPEEMKH.FNLFMPNGCNA.text = Singleton<AccountNetCmdHandler>.Instance.GetName();
		PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(FPBFKNMHPJF.HJDOGMMOIGF.NJPHIOHJBJJ);
		AJFFIPEEMKH.ODPIFFOKEJB.sprite = APCFNMEIDEM.BFPDFLJOIIE("Avatar", pCODPEIDJAH.CLPIBAHMDDP);
		if (!IPNOLKCOMLE)
		{
			uint monsterId = HEDHNILIIEE.HLPFBCFMBNI.Monster.MonsterId;
			KIGIFPPMDJM kIGIFPPMDJM = NLOKAAFENBE.BCAMEMFLENF(monsterId);
			if (kIGIFPPMDJM != null)
			{
				AJFFIPEEMKH.FPGCKLKHHLP.sprite = APCFNMEIDEM.EGJBNPIIMNB(kIGIFPPMDJM.NBAJHIOHHID, kIGIFPPMDJM.OMBMBNHHFID());
			}
			AJFFIPEEMKH.JOCGKDFDFIG.text = NLOKAAFENBE.HIONMAJCEAA(monsterId);
			AJFFIPEEMKH.GPEIOKAKBEO.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), Singleton<AccountNetCmdHandler>.Instance.GetLevel().ToString());
			AJFFIPEEMKH.GPEIOKAKBEO.transform.parent.gameObject.SetActive(value: true);
			AJFFIPEEMKH.NIFJCKKLDEH.transform.parent.gameObject.SetActive(value: false);
		}
	}

	private void ACJFOKNEFEM()
	{
		if (BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL != null && !IPNOLKCOMLE)
		{
			uint monsterId = HEDHNILIIEE.HLPFBCFMBNI.Monster.MonsterId;
			BDMBBEEBBJP bDMBBEEBBJP = DMAIBPDOCDD.CNEGNMJOJDI.KDJIPLJHKBK(monsterId);
			EOKJKIBGLGN = bDMBBEEBBJP.BEFNDFPBKPC.EHOCJDMHENJ.LNGIKLPPFIJ;
			LBDOJJPIFFA = EOKJKIBGLGN;
			if (EOKJKIBGLGN > 0f)
			{
				FBOCLCADGAE = Time.realtimeSinceStartup;
				AJFFIPEEMKH.NPEOMKOAPBN.text = NJLJGIPKOMP.APGLGPIHFEF(EOKJKIBGLGN);
			}
			AJFFIPEEMKH.OILNBJOFAML.text = DMAIBPDOCDD.CNEGNMJOJDI.MCFBHKJLPJF();
		}
	}

	private void GFHCMBFFLPE()
	{
		LBLIBFDCMJO.Clear();
		if (FPBFKNMHPJF.HJDOGMMOIGF.NJPHIOHJBJJ == 0)
		{
			LoggerHelper.Error(" darkPlayerData is null ");
			return;
		}
		int num = 0;
		PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.CPOBJFOOOEL;
		foreach (LMCGCNEBIEH item in pJMCJFAEDFP.EHHKJHOGEEC)
		{
			LoggerHelper.Info($"[暗区] spawnPoint.grid_id {item.OGCDMPENHOI}  ");
			LBLIBFDCMJO.Add(new KCNALCBOMGF.LNLPANGIKFA
			{
				HBHJPAJAFIH = item.OGCDMPENHOI,
				IHCHOJFOAAJ = 0,
				NDNPCHBCIEB = 0u,
				LLKOLAIIBDB = item.MAFGBGEHLBJ
			});
		}
		foreach (KeyValuePair<uint, JFDMGCFOLLO> item2 in ((IEnumerable<KeyValuePair<uint, JFDMGCFOLLO>>)FPBFKNMHPJF.HJDOGMMOIGF.BGHMKINCFNF).OrderBy((Func<KeyValuePair<uint, JFDMGCFOLLO>, int>)((KeyValuePair<uint, JFDMGCFOLLO> x) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: ldloc 138 (out-of-bounds)*/;
			/*Error near IL_0009: Not a type handle*/;
		})))
		{
			if (item2.Value.NDLCNIDOGAJ > 0)
			{
				LMCGCNEBIEH lMCGCNEBIEH = pJMCJFAEDFP.EHHKJHOGEEC.get_Item(num);
				KCNALCBOMGF.LNLPANGIKFA lNLPANGIKFA = LBLIBFDCMJO.get_Item(num);
				KCNALCBOMGF.ACABMPJGECD aCABMPJGECD = CLJLOGMOKPO();
				EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(item2.Key);
				if (eOICOPLMKAL != null)
				{
					lNLPANGIKFA.GEHDGIPELJC = eOICOPLMKAL.GEHDGIPELJC;
					float kLPCJKLOMPL = 1f * (float)item2.Value.NDLCNIDOGAJ / (1f * (float)item2.Value.BOLNHJPCGLC);
					aCABMPJGECD.MPCNKJNKGOL((int)item2.Key, (int)item2.Key, eOICOPLMKAL.GEHDGIPELJC, item2.Value.HGMCBKNLAEM, lMCGCNEBIEH.OGCDMPENHOI, lMCGCNEBIEH.MAFGBGEHLBJ, 0uL, kLPCJKLOMPL);
				}
				lNLPANGIKFA.IHCHOJFOAAJ = (int)item2.Key;
				lNLPANGIKFA.GLMHFKJLMDP = (int)item2.Key;
				LoggerHelper.Info($"[暗区] birthGrid.gunId  {lNLPANGIKFA.GLMHFKJLMDP}    birthGrid.gridID   {lNLPANGIKFA.HBHJPAJAFIH}      ");
				lNLPANGIKFA.FPGEFLMBLHH = aCABMPJGECD;
				lNLPANGIKFA.EGPCDADEGAM = item2.Value.HGMCBKNLAEM;
				num++;
			}
		}
	}

	public void HOCNMPINABH(uint GLMHFKJLMDP, ulong FJLPDJOIEAI)
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL != null)
		{
			int dFEOLOMNKLF = FPBFKNMHPJF.HJDOGMMOIGF.BGHMKINCFNF.get_Item(GLMHFKJLMDP).NDLCNIDOGAJ;
			ELJAAJIPCKH.MPCNKJNKGOL(eOICOPLMKAL, eOICOPLMKAL.JJDBINEHHEK, dFEOLOMNKLF, FJLPDJOIEAI);
		}
	}

	private void HANOLEKNMAJ()
	{
		if (EOKJKIBGLGN > 0f)
		{
			float num = EOKJKIBGLGN - (Time.realtimeSinceStartup - FBOCLCADGAE);
			if (num <= 0f)
			{
				AJFFIPEEMKH.NPEOMKOAPBN.text = NJLJGIPKOMP.APGLGPIHFEF(0f);
				EOKJKIBGLGN = 0f;
				EFPAFAJKLJK();
				num = 0f;
			}
			else
			{
				AJFFIPEEMKH.NPEOMKOAPBN.text = NJLJGIPKOMP.APGLGPIHFEF(num);
			}
			AJFFIPEEMKH.GKBBJKFGEFN.FillAmount = 1f * num / LBDOJJPIFFA;
			AJFFIPEEMKH.OILNBJOFAML.text = DMAIBPDOCDD.CNEGNMJOJDI.MCFBHKJLPJF();
		}
	}

	private void DBLOMONACMA()
	{
		foreach (KCNALCBOMGF.ACABMPJGECD item in EFAOOAJHONF)
		{
			item.MHEEICBDOEE();
		}
		EFAOOAJHONF.Clear();
		foreach (KCNALCBOMGF.LNLPANGIKFA item2 in LBLIBFDCMJO)
		{
			if (item2.FPGEFLMBLHH != null)
			{
				item2.FPGEFLMBLHH.MHEEICBDOEE();
			}
		}
		LBLIBFDCMJO.Clear();
		foreach (KCNALCBOMGF.HCNKHJLGEFJ value in FCJNLCAOIJD.Values)
		{
			value.MHEEICBDOEE();
		}
		FCJNLCAOIJD.Clear();
		JMHEEDOFAEM.GCOIBHGFMOC();
	}

	protected void FJMOBFEHKIA(float PHLIBECGKMO)
	{
		foreach (KCNALCBOMGF.HCNKHJLGEFJ value in FCJNLCAOIJD.Values)
		{
			value.FJMOBFEHKIA();
		}
		foreach (KCNALCBOMGF.LNLPANGIKFA item in LBLIBFDCMJO)
		{
			if (item.FPGEFLMBLHH != null)
			{
				item.FPGEFLMBLHH.Update();
			}
		}
		FCFOFBFAFKK.Update();
	}

	private void CDJIFCNLJON()
	{
		FCJNLCAOIJD.Clear();
		PCBOCHMCEMI.Clear();
		if (HEDHNILIIEE == null)
		{
			return;
		}
		List<GEDOJPFMCMG> list = global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.BPNNBLKPKGL();
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.BNAPEFONOMC(Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB, list);
		PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.CPOBJFOOOEL;
		foreach (GEDOJPFMCMG item in list)
		{
			if (item is MJDGGFCLNLM { LCJGEJKPIFD: { } kIGIFPPMDJM } mJDGGFCLNLM)
			{
				int pMPAMOCPNCK = (int)kIGIFPPMDJM.PMPAMOCPNCK;
				BDMBBEEBBJP bDMBBEEBBJP = DMAIBPDOCDD.CNEGNMJOJDI.KDJIPLJHKBK(HEDHNILIIEE.HLPFBCFMBNI.Monster.MonsterId);
				int cBLHHMLLKCE = (int)bDMBBEEBBJP.BEFNDFPBKPC.CBLHHMLLKCE;
				Vector3 vector = BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL.COAJIAIFHLN.NNIKPDKALCI - bDMBBEEBBJP.COAJIAIFHLN.NNIKPDKALCI;
				float dHGMFPJDFNG = NGALDNICCBJ(new Vector2(vector.x, vector.z));
				LKPKEOCIFAI.DMEFAEJNMPN(kIGIFPPMDJM.EOOJNLOIJMP, cBLHHMLLKCE);
				KCNALCBOMGF.HCNKHJLGEFJ.BGKLNCJJJPA mIOMIMFHMJI = new KCNALCBOMGF.HCNKHJLGEFJ.BGKLNCJJJPA
				{
					ADGAEJOCILH = mJDGGFCLNLM.BHHDFGNPJGE.GPNEDNDNELJ,
					DHGMFPJDFNG = dHGMFPJDFNG,
					BGNGHDPGLFL = kIGIFPPMDJM.BGNGHDPGLFL,
					LLHOLOLDGHL = kIGIFPPMDJM.LLHOLOLDGHL,
					PMPAMOCPNCK = pMPAMOCPNCK,
					DMLAAAJAFLL = kIGIFPPMDJM,
					LCHFINGILBK = 0,
					LBBLICNGNMG = 0,
					PEMCNNOPBDF = false,
					NJCNJDNDIDM = false,
					HIOKPOJAHFK = true
				};
				KCNALCBOMGF.HCNKHJLGEFJ value = new KCNALCBOMGF.HCNKHJLGEFJ(PCBOCHMCEMI, AJFFIPEEMKH.CKGGLKHLEJL, mIOMIMFHMJI);
				pJMCJFAEDFP.EFNOKNLJFLE(mJDGGFCLNLM.BHHDFGNPJGE.GPNEDNDNELJ);
				FCJNLCAOIJD.set_Item(mJDGGFCLNLM.BHHDFGNPJGE.GPNEDNDNELJ, value);
			}
		}
	}

	public void OBAPLCGPDEO(int ADGAEJOCILH)
	{
		KCNALCBOMGF.LNLPANGIKFA lNLPANGIKFA = MKHLOGLFHHO(ADGAEJOCILH);
		if (lNLPANGIKFA != null)
		{
			lNLPANGIKFA.IHCHOJFOAAJ = 0;
			lNLPANGIKFA.FJLPDJOIEAI = 0uL;
			lNLPANGIKFA.GEHDGIPELJC = 0u;
			BANAOAKBHNH(lNLPANGIKFA.FPGEFLMBLHH);
			lNLPANGIKFA.FPGEFLMBLHH = null;
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		HANOLEKNMAJ();
	}

	public void HMMLGNGIBMB(KCNALCBOMGF.HCNKHJLGEFJ IOJPEFJHEJM)
	{
		foreach (KCNALCBOMGF.HCNKHJLGEFJ value in FCJNLCAOIJD.Values)
		{
			value.OCJHPGDFPFE(IMBDBDFDNLH: false);
		}
		if (IOJPEFJHEJM != null)
		{
			HNJOMOOJMFK = IOJPEFJHEJM;
			HNJOMOOJMFK.OCJHPGDFPFE(IMBDBDFDNLH: true);
			if (HNJOMOOJMFK.MDOEPDEILIN is HHKDFLPHHAJ mHOMGIADNBB)
			{
				int cBLHHMLLKCE = (int)DMAIBPDOCDD.CNEGNMJOJDI.KDJIPLJHKBK(HEDHNILIIEE.HLPFBCFMBNI.Monster.MonsterId).BEFNDFPBKPC.CBLHHMLLKCE;
				ELJAAJIPCKH.MPCNKJNKGOL(mHOMGIADNBB, cBLHHMLLKCE, IOJPEFJHEJM.DEGIHLKPONG, IOJPEFJHEJM.IOJPEFJHEJM);
			}
		}
		else
		{
			HNJOMOOJMFK = null;
		}
	}

	public void CINABJCHLJG()
	{
		CMHFEODMGJP?.ENGADFKMDHK();
	}

	private void LMJMHNHGCOC()
	{
		if (FPBFKNMHPJF.HJDOGMMOIGF == null)
		{
			return;
		}
		Dictionary<uint, JFDMGCFOLLO> bGHMKINCFNF = FPBFKNMHPJF.HJDOGMMOIGF.BGHMKINCFNF;
		MMJCJHGDHGJ.CFNPGNKOOJG(AJFFIPEEMKH.DDOIDNGALOF);
		using Dictionary<uint, JFDMGCFOLLO>.Enumerator enumerator = bGHMKINCFNF.GetEnumerator();
		while (enumerator.MoveNext())
		{
			LJIEOEHAEOD lJIEOEHAEOD = new LJIEOEHAEOD();
			lJIEOEHAEOD._003C_003E4__this = this;
			lJIEOEHAEOD.curGun = enumerator.Current;
			KIBJPCGOGKM CS_0024_003C_003E8__locals13 = new KIBJPCGOGKM();
			CS_0024_003C_003E8__locals13.CS_0024_003C_003E8__locals1 = lJIEOEHAEOD;
			PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(CS_0024_003C_003E8__locals13.CS_0024_003C_003E8__locals1.curGun.Key);
			if (pCODPEIDJAH == null)
			{
				continue;
			}
			LuaBindingNew component = UnityEngine.Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Combat/DarkzoneEmbattleChrListItem.prefab", MOAEJIFDJCF: false), AJFFIPEEMKH.DDOIDNGALOF, worldPositionStays: false).GetComponent<LuaBindingNew>();
			Image image = component.GMBACJEEACH<Image>("mImg_Avatar");
			RectTransform rectTransform = component.GMBACJEEACH<RectTransform>("mTran_Leader");
			Image image2 = component.GMBACJEEACH<Image>("mImg_HP");
			Animator animator = component.GMBACJEEACH<Animator>("mAnim_Switch");
			Button button = component.GMBACJEEACH<Button>("mBtn_Change");
			component.GMBACJEEACH<RectTransform>("mHint_Id").GetComponent<PCKeyComponent>().enabled = false;
			Sprite sprite = APCFNMEIDEM.MGDHICNJGFG("Avatar", pCODPEIDJAH.CLPIBAHMDDP);
			image.sprite = sprite;
			CS_0024_003C_003E8__locals13.cmdData = CS_0024_003C_003E8__locals13.CS_0024_003C_003E8__locals1.curGun.Value.GOIGHHDIENL;
			rectTransform.gameObject.SetActive(FPBFKNMHPJF.HJDOGMMOIGF.NJPHIOHJBJJ == CS_0024_003C_003E8__locals13.CS_0024_003C_003E8__locals1.curGun.Key);
			image2.fillAmount = 1f * (float)CS_0024_003C_003E8__locals13.CS_0024_003C_003E8__locals1.curGun.Value.NDLCNIDOGAJ / (float)CS_0024_003C_003E8__locals13.CS_0024_003C_003E8__locals1.curGun.Value.BOLNHJPCGLC;
			if (CS_0024_003C_003E8__locals13.CS_0024_003C_003E8__locals1.curGun.Value.NDLCNIDOGAJ <= 0)
			{
				animator.SetInteger("Switch", 1);
			}
			if (CS_0024_003C_003E8__locals13.cmdData != null)
			{
				button.onClick.AddListener(() =>
				{
					int dFEOLOMNKLF = CS_0024_003C_003E8__locals13.CS_0024_003C_003E8__locals1.curGun.Value.NDLCNIDOGAJ;
					CS_0024_003C_003E8__locals13.CS_0024_003C_003E8__locals1._003C_003E4__this.ELJAAJIPCKH.MPCNKJNKGOL(CS_0024_003C_003E8__locals13.cmdData, CS_0024_003C_003E8__locals13.cmdData.JJDBINEHHEK, dFEOLOMNKLF, 0uL);
				});
			}
		}
	}

	public NIJIEGFJAKH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	protected void PBOECNAODCJ()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.BattleSettingPanel, new object[2]
		{
			FBNCONGEAON.KMBGOFAPDND.DarkBattle,
			true
		}, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	public KCNALCBOMGF.ACABMPJGECD CLJLOGMOKPO()
	{
		KCNALCBOMGF.ACABMPJGECD aCABMPJGECD;
		if (EFAOOAJHONF.Count > 0)
		{
			aCABMPJGECD = EFAOOAJHONF.Dequeue();
			aCABMPJGECD.FCHGPGONDMM(IMBDBDFDNLH: true);
		}
		else
		{
			aCABMPJGECD = new KCNALCBOMGF.ACABMPJGECD(JMHEEDOFAEM, AJFFIPEEMKH.CKGGLKHLEJL, MNFFBNLMJNO: true);
		}
		return aCABMPJGECD;
	}

	private void LHONBKLMPGA()
	{
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, AJFFIPEEMKH.PHINPJBEJAI);
	}

	private float NGALDNICCBJ(Vector2 FEJNILNCPEL)
	{
		float num = Vector2.SignedAngle(FEJNILNCPEL, Vector2.up);
		if (num < 0f)
		{
			num = 360f + num;
		}
		return num;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		MPCFEAHNHGK.MHEEICBDOEE();
		FCFOFBFAFKK.MHEEICBDOEE();
		DBLOMONACMA();
		AJFFIPEEMKH.PHINPJBEJAI.onClick.RemoveListener(PBOECNAODCJ);
		AJFFIPEEMKH.IAKFJAGDLNL.onClick.RemoveListener(FFBIIDJJBHB);
	}

	public void DHDOCBCHOHP()
	{
		for (int i = 0; i < LBLIBFDCMJO.Count; i++)
		{
			KCNALCBOMGF.LNLPANGIKFA lNLPANGIKFA = LBLIBFDCMJO.get_Item(i);
			if (LBLIBFDCMJO.get_Item(i).IHCHOJFOAAJ > 0)
			{
				JFDMGCFOLLO jFDMGCFOLLO = FPBFKNMHPJF.HJDOGMMOIGF.BGHMKINCFNF.get_Item((uint)lNLPANGIKFA.IHCHOJFOAAJ);
				float kLPCJKLOMPL = 1f * (float)jFDMGCFOLLO.NDLCNIDOGAJ / (1f * (float)jFDMGCFOLLO.BOLNHJPCGLC);
				lNLPANGIKFA.FPGEFLMBLHH.MPCNKJNKGOL(lNLPANGIKFA.IHCHOJFOAAJ, lNLPANGIKFA.GLMHFKJLMDP, lNLPANGIKFA.GEHDGIPELJC, jFDMGCFOLLO.HGMCBKNLAEM, lNLPANGIKFA.HBHJPAJAFIH, lNLPANGIKFA.LLKOLAIIBDB, lNLPANGIKFA.FJLPDJOIEAI, kLPCJKLOMPL);
				lNLPANGIKFA.FPGEFLMBLHH.FCHGPGONDMM(IMBDBDFDNLH: true);
				lNLPANGIKFA.FPGEFLMBLHH.OCJHPGDFPFE(IMBDBDFDNLH: false);
			}
		}
	}

	private void BANAOAKBHNH(KCNALCBOMGF.ACABMPJGECD IOJPEFJHEJM)
	{
		IOJPEFJHEJM.FCHGPGONDMM(IMBDBDFDNLH: false);
		EFAOOAJHONF.Enqueue(IOJPEFJHEJM);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		JMHEEDOFAEM = new KCNALCBOMGF.LBDBDECIKBL();
		IPNOLKCOMLE = DMAIBPDOCDD.CNEGNMJOJDI.MCDPOOHIEMG;
		KMJIHGABOMM.gameObject.AddComponent<NamePlateUpdateHelper>().lateUpdate = FJMOBFEHKIA;
		HEDHNILIIEE = MMCIMBBDCPD.CEGOMBCLFEM as MICJOAPKCJA;
		AJFFIPEEMKH = new NMBOIIEBLIK(KMJIHGABOMM);
		AJFFIPEEMKH.PHINPJBEJAI.onClick.AddListener(PBOECNAODCJ);
		AJFFIPEEMKH.IAKFJAGDLNL.onClick.AddListener(FFBIIDJJBHB);
		MPCFEAHNHGK = new KCNALCBOMGF.PCOFMNHPPAN();
		MPCFEAHNHGK.FOFMLOPKMBK(this);
		FCFOFBFAFKK = new KCNALCBOMGF.DIBGEDDONGB();
		FCFOFBFAFKK.CLLKFOLJLCI(this);
		EHBAIMMONHA();
		GFHCMBFFLPE();
		LMJMHNHGCOC();
		ACJFOKNEFEM();
		CDJIFCNLJON();
		LHONBKLMPGA();
	}

	private void EFPAFAJKLJK()
	{
		List<PHKICOOEBGF> list = new List<PHKICOOEBGF>();
		foreach (KCNALCBOMGF.LNLPANGIKFA item in LBLIBFDCMJO)
		{
			if (item.IHCHOJFOAAJ > 0)
			{
				PHKICOOEBGF pHKICOOEBGF = new PHKICOOEBGF();
				pHKICOOEBGF.KOPEKKOAHAD = item.IHCHOJFOAAJ;
				pHKICOOEBGF.ALHBKKJKIEO = (uint)item.HBHJPAJAFIH;
				pHKICOOEBGF.FJLPDJOIEAI = item.FJLPDJOIEAI;
				pHKICOOEBGF.DIPNODLMGND = item.DFBDAFHJJGF;
				list.Add(pHKICOOEBGF);
			}
		}
		DBLOMONACMA();
		(Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB as IIOGOAAHIJH).GFBJDEKKDBF.DJIOFOCGBIM(list, null);
	}
}
