using System.Collections.Generic;
using CommonFrameWork;
using GF2.FixedMath;
using GF2.Message;
using UnityEngine;

public class KPBGHGMJFCA : JGLBEOGJFKB, GBGKODMIKAO, KFINOEEEPJJ, CIIEOGNMMGP, ODNDGNACLCE
{
	private MLGCBFDMNPA PEIMNEINELE;

	private readonly Dictionary<long, IPCDJEOIKLI> LKHGDOGMKCN = new Dictionary<long, IPCDJEOIKLI>();

	private List<IBLBBAPAEJL> HHDLEEPCAIK = new List<IBLBBAPAEJL>();

	private Dictionary<uint, EENNNHMJHJI> CEFCCEIABAG = new Dictionary<uint, EENNNHMJHJI>();

	private global::MJMEAMOOOIG<string> BOHNPEMEPDK;

	public IPCDJEOIKLI GHELNBELNMC(uint JCMPGFFGENB)
	{
		foreach (KeyValuePair<long, IPCDJEOIKLI> item in LKHGDOGMKCN)
		{
			if (item.Value.BHHDFGNPJGE.GPNEDNDNELJ == JCMPGFFGENB)
			{
				return item.Value;
			}
		}
		NKPCJIMOOLG.HCACLDKOOCC($"指定格子{JCMPGFFGENB}上找不到机械！！！");
		return null;
	}

	private void MIPFCCOBPLE(IPCDJEOIKLI KENJFFOBAGF)
	{
		GICFPANANOC gICFPANANOC = new GICFPANANOC(KENJFFOBAGF.DPEHLDFGJAK(), KENJFFOBAGF.GPNEDNDNELJ);
		GameObject gameObject = BOHNPEMEPDK.KIOMHMGBHLJ(gICFPANANOC.KGCABGMIPPL);
		gameObject.transform.SetParent(PEIMNEINELE.DKOAFMOOAJI.BOANEGHBOGO);
		gICFPANANOC.LPGHBBNLIFA(KLFLCLAAAAC.eMachine, gameObject);
		KENJFFOBAGF.DPFICIBAILK(gICFPANANOC);
		KENJFFOBAGF.MLAGAGELGDO();
	}

	public IPCDJEOIKLI BNDHOGCGPEB(long NCBFACLCOGC)
	{
		if (LKHGDOGMKCN.TryGetValue(NCBFACLCOGC, out var value))
		{
			return value;
		}
		return null;
	}

	private void OPMJLMNBMKH(DNJBEJGCEKM IHIJNGMLPPK)
	{
		foreach (KeyValuePair<long, IPCDJEOIKLI> item in LKHGDOGMKCN)
		{
			NCNLJOAEJGK jCMPGFFGENB = item.Value.BHHDFGNPJGE;
			GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI.OPBKGIGJJMN(jCMPGFFGENB);
			item.Value.HJLAILMBGDN(gEDOJPFMCMG != null && gEDOJPFMCMG.HPMLIOLJFFH == Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB && !gEDOJPFMCMG.LADOMFNPHAO && !gEDOJPFMCMG.CMDCHMKIDID);
		}
		foreach (KeyValuePair<long, IPCDJEOIKLI> item2 in LKHGDOGMKCN)
		{
			if (item2.Value is GKDLMCMHCLP gKDLMCMHCLP)
			{
				gKDLMCMHCLP.EIJMGOAIGNJ();
			}
		}
	}

	private void AOGADHEBNHF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		uint num = (uint)IHIJNGMLPPK.PGLIFEADPLM;
		foreach (KeyValuePair<long, IPCDJEOIKLI> item in LKHGDOGMKCN)
		{
			item.Value.KDDHOFEFDAE(item.Value.BHHDFGNPJGE != null && item.Value.BHHDFGNPJGE.GPNEDNDNELJ == num);
		}
		foreach (KeyValuePair<long, IPCDJEOIKLI> item2 in LKHGDOGMKCN)
		{
			if (item2.Value is GKDLMCMHCLP gKDLMCMHCLP)
			{
				gKDLMCMHCLP.EIJMGOAIGNJ();
			}
		}
	}

	private void NIJCKENBIHJ(bool EFELMGFCBOC)
	{
		foreach (KeyValuePair<long, IPCDJEOIKLI> item in LKHGDOGMKCN)
		{
			IPCDJEOIKLI value = item.Value;
			GICFPANANOC gICFPANANOC = value.AEMIODFJKKJ as GICFPANANOC;
			BOHNPEMEPDK.PAGFAABHEIO(gICFPANANOC.KGCABGMIPPL, value.AEMIODFJKKJ.JLJJLHALGAD as GameObject, EFELMGFCBOC);
			value.DPFICIBAILK(null);
			value.GCOIBHGFMOC();
		}
		LKHGDOGMKCN.Clear();
		foreach (IBLBBAPAEJL item2 in HHDLEEPCAIK)
		{
			item2.GCOIBHGFMOC();
		}
		HHDLEEPCAIK.Clear();
		foreach (KeyValuePair<uint, EENNNHMJHJI> item3 in CEFCCEIABAG)
		{
			item3.Value.NIJCKENBIHJ();
		}
		CEFCCEIABAG.Clear();
	}

	public void AGOCBNJKFCJ()
	{
		NIJCKENBIHJ(EFELMGFCBOC: false);
	}

	private bool BMELPHBEAKC(uint FPFGDLHHJLN, out EENNNHMJHJI NLNIODAMACF)
	{
		if (CEFCCEIABAG.TryGetValue(FPFGDLHHJLN, out NLNIODAMACF))
		{
			return true;
		}
		NLNIODAMACF = null;
		return false;
	}

	public void FDCHEKJPFDJ(IBNIPDLJNJP MJCKAFAFJCH)
	{
		PJMCJFAEDFP pJMCJFAEDFP = null;
		foreach (OHPFFHIILLB item in MJCKAFAFJCH.MHBKGNCBDFG)
		{
			GJIINNKMKIG dataById = LKPKEOCIFAI.HBIFALNHNIJ.GetDataById(item.FDGBMNHFJAL);
			IPCDJEOIKLI iPCDJEOIKLI = OFGIJFPPCOJ(item.GPNEDNDNELJ, dataById.BHHDFGNPJGE, dataById);
			switch (item.BMNIEEOHEIA)
			{
			case OHPFFHIILLB.BNFIIHEMLPE.VerticalLift:
			{
				if (!(iPCDJEOIKLI is DAPDIDEPEGI dAPDIDEPEGI))
				{
					break;
				}
				KBAKBGAAHML kBAKBGAAHML = (KBAKBGAAHML)item.DAPDIDEPEGI.AKDAELLJHIL;
				dAPDIDEPEGI.LPPAJJGAGKC(kBAKBGAAHML);
				NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(dataById.BHHDFGNPJGE);
				if (nCNLJOAEJGK == null)
				{
					break;
				}
				fix64 kLCPEBDGJAM = fix64.MEKONCAOKFG(0f);
				switch (kBAKBGAAHML)
				{
				case KBAKBGAAHML.Floor:
					kLCPEBDGJAM = fix64.MEKONCAOKFG(0.01f);
					break;
				case KBAKBGAAHML.High:
					kLCPEBDGJAM = OEOECJDKKGM.FHONLPNJDHA;
					break;
				}
				if (nCNLJOAEJGK.LPJBPPPGLLP(kLCPEBDGJAM))
				{
					if (pJMCJFAEDFP == null)
					{
						pJMCJFAEDFP = PEIMNEINELE.JINMJKMEGOE.HEKPCLACADD(nCNLJOAEJGK);
					}
					PEIMNEINELE.NAGCHEHLIDE.FLHKIEGHIBA(nCNLJOAEJGK, pJMCJFAEDFP);
					GEOBAEMHBHB iODBNOAGLBD = PEIMNEINELE.NAGCHEHLIDE;
					for (int i = 0; i < 8; i++)
					{
						pJMCJFAEDFP.CHDGEDMLMOP(pJMCJFAEDFP.BOGCIJHBKPK(nCNLJOAEJGK, (BCMOLLNFFII)i).GPNEDNDNELJ, iODBNOAGLBD);
					}
					pJMCJFAEDFP.CHDGEDMLMOP(nCNLJOAEJGK.GPNEDNDNELJ, iODBNOAGLBD);
				}
				if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI.OPBKGIGJJMN(nCNLJOAEJGK) is HCMEGELGGDA hCMEGELGGDA)
				{
					dAPDIDEPEGI?.KGCGOMHGGGG(hCMEGELGGDA);
					Singleton<MessageSystemEx>.Instance.SendMessage(693u, hCMEGELGGDA);
					hCMEGELGGDA.BHHDFGNPJGE.LPJBPPPGLLP(kLCPEBDGJAM);
				}
				for (int j = 0; j < 4; j++)
				{
					if (!OEOECJDKKGM.AJEHBFBLHJI(dataById.BHHDFGNPJGE, (PHIKKEPADGA)j, out var IKAAJHFHNOF))
					{
						continue;
					}
					long num = PEIMNEINELE.PHOLBPNDNGM.HIHGMJKGBID(IKAAJHFHNOF);
					if (num <= 0)
					{
						continue;
					}
					HCMEGELGGDA hCMEGELGGDA2 = PEIMNEINELE.DKOAFMOOAJI.EPNMLFLMPJF(num);
					if (hCMEGELGGDA2 == null)
					{
						continue;
					}
					if (kBAKBGAAHML == KBAKBGAAHML.High)
					{
						if (hCMEGELGGDA2.GLIINMBDFHA == null)
						{
							Singleton<MessageSystemEx>.Instance.SendMessage(693u, hCMEGELGGDA2);
						}
					}
					else if (hCMEGELGGDA2.GLIINMBDFHA != null && hCMEGELGGDA2.GLIINMBDFHA.IOFMEMLHHPC.GPNEDNDNELJ == dataById.BHHDFGNPJGE)
					{
						hCMEGELGGDA2.NHPOFICHDFB(null);
						Singleton<MessageSystemEx>.Instance.SendMessage(693u, hCMEGELGGDA2);
					}
				}
				break;
			}
			case OHPFFHIILLB.BNFIIHEMLPE.FragileCover:
				if (iPCDJEOIKLI is ONMBEBEAMOO oNMBEBEAMOO)
				{
					oNMBEBEAMOO.DPGDCIIPBJD(item.BENMJEMGGGM.FMPJKDLGEFN);
					oNMBEBEAMOO.LPDNDMJNNMJ = item.BENMJEMGGGM.EHIAEIJPLGN;
				}
				break;
			case OHPFFHIILLB.BNFIIHEMLPE.VariableConveyer:
				if (iPCDJEOIKLI is BOFOBHMNACH bOFOBHMNACH)
				{
					bOFOBHMNACH.AAANCMEBDNI(item.OAGPDHAKNNM.JBAADMBMJJE);
					bOFOBHMNACH.FDCHEKJPFDJ();
				}
				break;
			}
		}
		ELIFKLAMLJN();
	}

	public void Init(INNEPKDCCGK LBAGFFMFJLC)
	{
		PEIMNEINELE = LBAGFFMFJLC as MLGCBFDMNPA;
		BOHNPEMEPDK = new global::MJMEAMOOOIG<string>(Singleton<AHLDGDCHIPA>.Instance);
		HJOMJBKODMC();
	}

	public void CAMKBEFAGKH(int PFNPEEJGDCC)
	{
		foreach (KeyValuePair<long, IPCDJEOIKLI> item in LKHGDOGMKCN)
		{
			item.Value.CPBHCKIFHKK = item.Value.BNFMIPDHKBK != PFNPEEJGDCC;
		}
	}

	public void Release()
	{
		NIJCKENBIHJ(EFELMGFCBOC: false);
		BOHNPEMEPDK?.BGEOHDGJPOC();
		ALFCODKNEDA();
	}

	public IPCDJEOIKLI GJFDLIMHNGA(long MHEGKJCIAEF)
	{
		foreach (KeyValuePair<long, IPCDJEOIKLI> item in LKHGDOGMKCN)
		{
			if (item.Value is ONMBEBEAMOO oNMBEBEAMOO && oNMBEBEAMOO.KOKIMEJPDIG(MHEGKJCIAEF))
			{
				return oNMBEBEAMOO;
			}
		}
		return null;
	}

	private void HJOMJBKODMC()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(696u, EPEFIDHGJEJ);
		Singleton<MessageSystemEx>.Instance.AddListener(91u, OPMJLMNBMKH);
		Singleton<MessageSystemEx>.Instance.AddListener(101216u, AOGADHEBNHF);
	}

	public void IFKNBBDNGDC(long DFPDKBMDPAK, bool LIGNEHLDCCF, Color DEMILDDLMBN)
	{
		foreach (KeyValuePair<long, IPCDJEOIKLI> item in LKHGDOGMKCN)
		{
			if (item.Value is ONMBEBEAMOO oNMBEBEAMOO)
			{
				oNMBEBEAMOO.PIKBCNEKAFN(DFPDKBMDPAK, LIGNEHLDCCF, DEMILDDLMBN);
			}
		}
	}

	public EENNNHMJHJI DEJKAKDEDIO(long IHCHOJFOAAJ)
	{
		if (!BMELPHBEAKC((uint)IHCHOJFOAAJ, out var NLNIODAMACF))
		{
			Debug.LogError($"The ConveyorBeltGroup with the specified ID {IHCHOJFOAAJ} cannot be found.");
		}
		return NLNIODAMACF;
	}

	public bool EFMKHBECDKD(long IHCHOJFOAAJ, out IPCDJEOIKLI KENJFFOBAGF)
	{
		return LKHGDOGMKCN.TryGetValue(IHCHOJFOAAJ, out KENJFFOBAGF);
	}

	public void LNHNCBMFOPA()
	{
	}

	public void EPEFIDHGJEJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		bool iDJOLHPECMD = (bool)IHIJNGMLPPK.PGLIFEADPLM;
		FBAJMPEPKFM(iDJOLHPECMD);
	}

	public IBLBBAPAEJL JCLCIAMECDJ(long IHCHOJFOAAJ)
	{
		if (!DAMKMDHPADI((uint)IHCHOJFOAAJ, out var NLNIODAMACF))
		{
			Debug.LogError($"The ConveyorBeltGroup with the specified ID {IHCHOJFOAAJ} cannot be found.");
		}
		return NLNIODAMACF;
	}

	private IPCDJEOIKLI OFGIJFPPCOJ(long IHCHOJFOAAJ, uint ADGAEJOCILH, GJIINNKMKIG DMLAAAJAFLL)
	{
		IPCDJEOIKLI iPCDJEOIKLI = null;
		switch ((DNJICBAHEJM)DMLAAAJAFLL.NLCEOGLCJCH)
		{
		case DNJICBAHEJM.PushRod:
			iPCDJEOIKLI = new GKNFKODCNAH(PEIMNEINELE, IHCHOJFOAAJ, ADGAEJOCILH, FEEBKCEFLHH.ePushRod, DMLAAAJAFLL);
			break;
		case DNJICBAHEJM.ConveyerBelt:
			iPCDJEOIKLI = new GNAAAIAHIPG(PEIMNEINELE, IHCHOJFOAAJ, ADGAEJOCILH, FEEBKCEFLHH.eConveyerBelt, DMLAAAJAFLL);
			break;
		case DNJICBAHEJM.VerticalLift:
			iPCDJEOIKLI = new DAPDIDEPEGI(PEIMNEINELE, IHCHOJFOAAJ, ADGAEJOCILH, FEEBKCEFLHH.eVerticalLift, DMLAAAJAFLL);
			break;
		case DNJICBAHEJM.VariableCoveyerBelt:
			iPCDJEOIKLI = new BOFOBHMNACH(PEIMNEINELE, IHCHOJFOAAJ, ADGAEJOCILH, FEEBKCEFLHH.eVariableConveyer, DMLAAAJAFLL);
			break;
		case DNJICBAHEJM.FragileCover:
			iPCDJEOIKLI = new ONMBEBEAMOO(PEIMNEINELE, IHCHOJFOAAJ, ADGAEJOCILH, FEEBKCEFLHH.eFragileCover, DMLAAAJAFLL);
			break;
		case DNJICBAHEJM.Portal:
			iPCDJEOIKLI = new GKDLMCMHCLP(PEIMNEINELE, IHCHOJFOAAJ, ADGAEJOCILH, FEEBKCEFLHH.ePortal, DMLAAAJAFLL);
			break;
		}
		if (iPCDJEOIKLI != null)
		{
			MIPFCCOBPLE(iPCDJEOIKLI);
			LKHGDOGMKCN.Add(iPCDJEOIKLI.GPNEDNDNELJ, iPCDJEOIKLI);
			PEIMNEINELE.PHOLBPNDNGM.BJNNKKBFGAD(iPCDJEOIKLI.MDOEPDEILIN.BHHDFGNPJGE, iPCDJEOIKLI);
			iPCDJEOIKLI.CPBHCKIFHKK = iPCDJEOIKLI.BNFMIPDHKBK != PEIMNEINELE.EDFGGBOLIEP.OEOKGIFEJKG;
		}
		return iPCDJEOIKLI;
	}

	private bool DAMKMDHPADI(uint FPFGDLHHJLN, out IBLBBAPAEJL NLNIODAMACF)
	{
		for (int i = 0; i < HHDLEEPCAIK.Count; i++)
		{
			if (HHDLEEPCAIK.get_Item(i).NIGNAOPNOIE == FPFGDLHHJLN)
			{
				NLNIODAMACF = HHDLEEPCAIK.get_Item(i);
				return true;
			}
		}
		NLNIODAMACF = null;
		return false;
	}

	public void FBAJMPEPKFM(bool IDJOLHPECMD)
	{
		foreach (KeyValuePair<long, IPCDJEOIKLI> item in LKHGDOGMKCN)
		{
			item.Value.FCHGPGONDMM(IDJOLHPECMD);
		}
	}

	public void Update()
	{
		foreach (IBLBBAPAEJL item in HHDLEEPCAIK)
		{
			item.Update();
		}
		foreach (KeyValuePair<uint, EENNNHMJHJI> item2 in CEFCCEIABAG)
		{
			item2.Value.Update();
		}
	}

	public void ELIFKLAMLJN()
	{
		foreach (KeyValuePair<long, IPCDJEOIKLI> item in LKHGDOGMKCN)
		{
			if (item.Value is GNAAAIAHIPG gNAAAIAHIPG)
			{
				uint num = gNAAAIAHIPG.BLPOIEEMNDJ();
				if (!DAMKMDHPADI(num, out var NLNIODAMACF))
				{
					NLNIODAMACF = new IBLBBAPAEJL(num, PEIMNEINELE);
					HHDLEEPCAIK.Add(NLNIODAMACF);
				}
				NLNIODAMACF.FHBAKIIFOHH(gNAAAIAHIPG);
			}
			else if (item.Value is BOFOBHMNACH bOFOBHMNACH)
			{
				uint num2 = bOFOBHMNACH.BLPOIEEMNDJ();
				if (!CEFCCEIABAG.ContainsKey(num2))
				{
					EENNNHMJHJI value = new EENNNHMJHJI(num2);
					CEFCCEIABAG.Add(num2, value);
				}
				CEFCCEIABAG.get_Item(num2).DLOBFFLFBOI(bOFOBHMNACH);
			}
		}
		foreach (IBLBBAPAEJL item2 in HHDLEEPCAIK)
		{
			item2.LPGHBBNLIFA();
		}
		foreach (KeyValuePair<uint, EENNNHMJHJI> item3 in CEFCCEIABAG)
		{
			item3.Value.FDPFHDKIPNO();
		}
	}

	private void ALFCODKNEDA()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(696u, EPEFIDHGJEJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(91u, OPMJLMNBMKH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101216u, AOGADHEBNHF);
	}

	public IPCDJEOIKLI NPMHOHGBCIM(long IHCHOJFOAAJ, GJIINNKMKIG DMLAAAJAFLL)
	{
		if (LKHGDOGMKCN.ContainsKey(IHCHOJFOAAJ))
		{
			return null;
		}
		IPCDJEOIKLI iPCDJEOIKLI = OFGIJFPPCOJ(IHCHOJFOAAJ, DMLAAAJAFLL.BHHDFGNPJGE, DMLAAAJAFLL);
		PEIMNEINELE.DBKDFKOEEIF.SendMessage(1u, iPCDJEOIKLI);
		return iPCDJEOIKLI;
	}

	public void ADOOBKHPGAH(uint DONIJOKCEHD, List<IPCDJEOIKLI> PLDNADKNAIA)
	{
		foreach (KeyValuePair<long, IPCDJEOIKLI> item in LKHGDOGMKCN)
		{
			if (item.Value.BLPOIEEMNDJ() == DONIJOKCEHD)
			{
				PLDNADKNAIA.Add(item.Value);
			}
		}
	}
}
