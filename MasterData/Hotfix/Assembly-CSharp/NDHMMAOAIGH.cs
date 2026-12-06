using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;

public class NDHMMAOAIGH
{
	[CompilerGenerated]
	private sealed class OJLOAIKFDIN
	{
		public Dictionary<ulong, FKLGDKPLALF> allCmdChips;

		public Func<KeyValuePair<ulong, FKLGDKPLALF>, bool> _003C_003E9__0;

		internal bool IDLGKJFMMIF(KeyValuePair<ulong, FKLGDKPLALF> kv)
		{
			return !allCmdChips.ContainsKey(kv.Key);
		}

		public OJLOAIKFDIN()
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

	private static int GABJMAIPIKI;

	public readonly int EHLEJDHIEBE;

	[CompilerGenerated]
	private uint EEHILFMHHOH__BackingField;

	private string MOLMKCBPIAH;

	private List<JABKANNGELA> BDAMNPFAMOM;

	public uint GKFKBKOLDIF;

	private Dictionary<uint, uint> PFPFPANCCML = new Dictionary<uint, uint>();

	private Dictionary<ulong, FKLGDKPLALF> FDNBJKGPMNF = new Dictionary<ulong, FKLGDKPLALF>();

	private List<ulong> OOANHNKBNON = new List<ulong>();

	public int JGHOMMNALCB => (int)(BJHIGAPDGBP - 1);

	public uint BJHIGAPDGBP
	{
		[CompilerGenerated]
		get
		{
			return EEHILFMHHOH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EEHILFMHHOH__BackingField = value;
		}
	}

	public bool EACPLBALIPI()
	{
		foreach (JABKANNGELA item in BDAMNPFAMOM)
		{
			if (item.OMPKIALFHKL != 0 && !JEPFOIAHDOL(item))
			{
				return false;
			}
		}
		return true;
	}

	public string NHPNKOLHADO()
	{
		if (string.IsNullOrWhiteSpace(MOLMKCBPIAH))
		{
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(620052), BJHIGAPDGBP);
		}
		return MOLMKCBPIAH;
	}

	public void NFKCGPDCNOM()
	{
		for (int i = 0; i < BDAMNPFAMOM.Count; i++)
		{
			BDAMNPFAMOM.get_Item(i).ILDOJOJCLAJ(i);
		}
	}

	public void HLOPPEKPAEO(uint GLMHFKJLMDP)
	{
		JABKANNGELA jABKANNGELA = DEHPDKDDMCN(GLMHFKJLMDP);
		if (jABKANNGELA != null)
		{
			JKCDIEHMJCL(jABKANNGELA);
		}
	}

	public DKNLBJLDEBP PDNOCKAFPEF(uint GLMHFKJLMDP, uint GMNBFGOKNLO)
	{
		if (GLMHFKJLMDP == 0)
		{
			return null;
		}
		return DEHPDKDDMCN(GLMHFKJLMDP)?.DKNLBJLDEBP;
	}

	public void KAMFALIBBKJ(uint GLMHFKJLMDP, FFEFCPKIPME PMGFDNOICDB)
	{
		JABKANNGELA jABKANNGELA = DEHPDKDDMCN(GLMHFKJLMDP);
		if (jABKANNGELA != null && PMGFDNOICDB != null)
		{
			jABKANNGELA.CEEJCFHNEHJ(PMGFDNOICDB, this);
			DKNLBJLDEBP dKNLBJLDEBP = jABKANNGELA.DKNLBJLDEBP;
			if (dKNLBJLDEBP != null)
			{
				PFPFPANCCML.set_Item(jABKANNGELA.OMPKIALFHKL, dKNLBJLDEBP.FMKFMEAFALO);
				dKNLBJLDEBP.EIFOJDNOELJ();
			}
		}
	}

	public PGLOEMACIOP LHBNJFDAGAL()
	{
		PGLOEMACIOP pGLOEMACIOP = new PGLOEMACIOP();
		pGLOEMACIOP.BJHIGAPDGBP = BJHIGAPDGBP;
		CIDGKELKDDP cIDGKELKDDP = new CIDGKELKDDP();
		cIDGKELKDDP.MOLMKCBPIAH = MOLMKCBPIAH;
		for (int i = 0; i < BDAMNPFAMOM.Count; i++)
		{
			ONBLJMJKPGA item = BDAMNPFAMOM.get_Item(i).LHBNJFDAGAL();
			cIDGKELKDDP.NNLNCDFHMCM.Add(item);
		}
		cIDGKELKDDP.JKMFNBBIMDC = GKFKBKOLDIF;
		pGLOEMACIOP.JICKNHBFFIB = cIDGKELKDDP;
		return pGLOEMACIOP;
	}

	private void KCIIPINLJBF()
	{
		foreach (KeyValuePair<ulong, FKLGDKPLALF> item in FDNBJKGPMNF)
		{
			if (PFPFPANCCML.TryGetValue(item.Value.AAFADPIBLFO, out var _))
			{
				item.Value.CJNFIBJCGGM(0u);
			}
		}
		foreach (KeyValuePair<uint, uint> item2 in PFPFPANCCML)
		{
			DKNLBJLDEBP dKNLBJLDEBP = PDNOCKAFPEF(item2.Key, item2.Value);
			if (dKNLBJLDEBP == null)
			{
				continue;
			}
			for (int i = 0; i < DKNLBJLDEBP.LNBMLOJGDML; i++)
			{
				ulong key = dKNLBJLDEBP.CGNPHDNDJIN(i);
				if (FDNBJKGPMNF.TryGetValue(key, out var value2))
				{
					value2.CJNFIBJCGGM(item2.Key);
				}
			}
			dKNLBJLDEBP.EIFOJDNOELJ();
		}
	}

	private NDHMMAOAIGH()
	{
		BDAMNPFAMOM = new List<JABKANNGELA>();
		EHLEJDHIEBE = GABJMAIPIKI++;
	}

	public FKLGDKPLALF NNCKKPJHFAB(ulong IHCHOJFOAAJ)
	{
		FDNBJKGPMNF.TryGetValue(IHCHOJFOAAJ, out var value);
		return value;
	}

	public bool NAFHLCKEDAB(ulong ILELHFFFAEP, out uint GLMHFKJLMDP)
	{
		for (int i = 0; i < BDAMNPFAMOM.Count; i++)
		{
			if (BDAMNPFAMOM.get_Item(i).NAFHLCKEDAB(ILELHFFFAEP, out GLMHFKJLMDP))
			{
				return true;
			}
		}
		GLMHFKJLMDP = 0u;
		return false;
	}

	public string MELDKAGPOJJ()
	{
		return MOLMKCBPIAH;
	}

	public void KNKAAMEHOJG()
	{
		List<uint> list = new List<uint>();
		for (int i = 0; i < BDAMNPFAMOM.Count; i++)
		{
			JABKANNGELA jABKANNGELA = BDAMNPFAMOM.get_Item(i);
			uint num = jABKANNGELA.OMPKIALFHKL;
			if (num != 0)
			{
				list.Add(num);
				jABKANNGELA.NIJCKENBIHJ();
				jABKANNGELA.ILDOJOJCLAJ(i);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			uint gLMHFKJLMDP = list.get_Item(j);
			JABKANNGELA HPAIIEKCBNN = BDAMNPFAMOM.get_Item(j);
			CHPHBNAOAPN(gLMHFKJLMDP, ref HPAIIEKCBNN);
		}
	}

	public NDHMMAOAIGH(int KIBOJCNCDMJ, int IHCHOJFOAAJ)
	{
		BJHIGAPDGBP = (uint)IHCHOJFOAAJ;
		BDAMNPFAMOM = new List<JABKANNGELA>(KIBOJCNCDMJ);
		for (int i = 0; i < KIBOJCNCDMJ; i++)
		{
			JABKANNGELA item = new JABKANNGELA();
			BDAMNPFAMOM.Add(item);
		}
		EHLEJDHIEBE = GABJMAIPIKI++;
	}

	private List<ulong> FHPFIHLKACF(uint GLMHFKJLMDP, bool PBNAHOENELC, ref CCLIEPEBJPB LPAMKMICPCL)
	{
		List<ulong> list = new List<ulong>();
		LPAMKMICPCL.LNFLJEKNLOI.OEEAOPBCIIO();
		uint GLMHFKJLMDP2 = 0u;
		foreach (PBFKEBDAPEC.MEEAHAPGCOC.AEONHCKOBJB item in LPAMKMICPCL.LNFLJEKNLOI.PPBLDKLONID)
		{
			uint num = item.BJHIGAPDGBP;
			if (!PBNAHOENELC)
			{
				list.Add(0uL);
			}
			else if (num == 0)
			{
				list.Add(num);
			}
			else if (NAFHLCKEDAB(num, out GLMHFKJLMDP2))
			{
				list.Add(0uL);
			}
			else
			{
				list.Add(num);
			}
		}
		return list;
	}

	public bool LDANMBHJFMP()
	{
		foreach (JABKANNGELA item in BDAMNPFAMOM)
		{
			if (item.OMPKIALFHKL != 0)
			{
				return false;
			}
		}
		return true;
	}

	public bool FLBIBMBOBPK(ulong DKNCLPFNBIN, out uint GLMHFKJLMDP)
	{
		for (int i = 0; i < BDAMNPFAMOM.Count; i++)
		{
			if (BDAMNPFAMOM.get_Item(i).FLBIBMBOBPK(DKNCLPFNBIN, out GLMHFKJLMDP))
			{
				return true;
			}
		}
		GLMHFKJLMDP = 0u;
		return false;
	}

	public void PMDNALODJLM(string LOFOELMBDBM)
	{
		MOLMKCBPIAH = LOFOELMBDBM;
	}

	public void HPPAFMDLCNE(JABKANNGELA IOGBKJJPFDD)
	{
		uint num = IOGBKJJPFDD.OMPKIALFHKL;
		foreach (ulong item in IOGBKJJPFDD.FNHBKLEJJNA)
		{
			if (item != 0L && PMMEIIOEJNC(item, out var GLMHFKJLMDP) && GLMHFKJLMDP != num)
			{
				DEHPDKDDMCN(GLMHFKJLMDP).KALCOEDPCFN(item);
			}
		}
		ulong num2 = IOGBKJJPFDD.PPPBHNNFAHA;
		List<ulong> list = IOGBKJJPFDD.MGKEDNOCNOO;
		List<ulong> list2 = IOGBKJJPFDD.CPODEKNMDLN;
		List<ulong> list3 = IOGBKJJPFDD.FNHBKLEJJNA;
		List<KFGOOGHEJPJ> list4 = new List<KFGOOGHEJPJ>();
		KFGOOGHEJPJ kFGOOGHEJPJ = null;
		for (int i = 0; i < BDAMNPFAMOM.Count; i++)
		{
			JABKANNGELA jABKANNGELA = BDAMNPFAMOM.get_Item(i);
			if (jABKANNGELA.OMPKIALFHKL == num || jABKANNGELA.OMPKIALFHKL == 0)
			{
				continue;
			}
			uint GLMHFKJLMDP2 = jABKANNGELA.OMPKIALFHKL;
			foreach (ulong item2 in list2)
			{
				if (jABKANNGELA.PMMEIIOEJNC(item2, out GLMHFKJLMDP2))
				{
					KFGOOGHEJPJ kFGOOGHEJPJ2 = new KFGOOGHEJPJ();
					kFGOOGHEJPJ2.NLCEOGLCJCH = AJCHKNJEDDO.PublicTalent;
					kFGOOGHEJPJ2.OMPKIALFHKL = GLMHFKJLMDP2;
					kFGOOGHEJPJ2.DNKINNAGKKE = item2;
					list4.Add(kFGOOGHEJPJ2);
				}
			}
			foreach (ulong item3 in list3)
			{
				if (jABKANNGELA.NALLPABDDOL(item3, out GLMHFKJLMDP2))
				{
					KFGOOGHEJPJ kFGOOGHEJPJ3 = new KFGOOGHEJPJ();
					kFGOOGHEJPJ3.NLCEOGLCJCH = AJCHKNJEDDO.LoveTalent;
					kFGOOGHEJPJ3.OMPKIALFHKL = GLMHFKJLMDP2;
					kFGOOGHEJPJ3.DNKINNAGKKE = item3;
					list4.Add(kFGOOGHEJPJ3);
				}
			}
			if (jABKANNGELA.FLBIBMBOBPK(num2, out GLMHFKJLMDP2))
			{
				KFGOOGHEJPJ kFGOOGHEJPJ4 = new KFGOOGHEJPJ();
				kFGOOGHEJPJ4.NLCEOGLCJCH = AJCHKNJEDDO.Weapon;
				kFGOOGHEJPJ4.OMPKIALFHKL = GLMHFKJLMDP2;
				kFGOOGHEJPJ4.DNKINNAGKKE = num2;
				list4.Add(kFGOOGHEJPJ4);
				kFGOOGHEJPJ = kFGOOGHEJPJ4;
				continue;
			}
			foreach (ulong item4 in list)
			{
				if (jABKANNGELA.NAFHLCKEDAB(item4, out GLMHFKJLMDP2))
				{
					KFGOOGHEJPJ kFGOOGHEJPJ5 = new KFGOOGHEJPJ();
					kFGOOGHEJPJ5.NLCEOGLCJCH = AJCHKNJEDDO.Mod;
					kFGOOGHEJPJ5.OMPKIALFHKL = GLMHFKJLMDP2;
					kFGOOGHEJPJ5.DNKINNAGKKE = item4;
					list4.Add(kFGOOGHEJPJ5);
				}
			}
		}
		foreach (KFGOOGHEJPJ item5 in list4)
		{
			uint oMPKIALFHKL = item5.OMPKIALFHKL;
			DEHPDKDDMCN(oMPKIALFHKL).JLMICOGNMBA(item5);
		}
		POAEDOKBCBL(IOGBKJJPFDD.JGHOMMNALCB).HPPAFMDLCNE(IOGBKJJPFDD);
		if (kFGOOGHEJPJ != null)
		{
			uint oMPKIALFHKL2 = kFGOOGHEJPJ.OMPKIALFHKL;
			JABKANNGELA HPAIIEKCBNN = DEHPDKDDMCN(oMPKIALFHKL2);
			CMGAGFOPCJP(PBNAHOENELC: true, ref HPAIIEKCBNN);
		}
	}

	public void FEPIFGODLBC(List<HACMPHIEALO.JCKFOPOPHJN> GBHGCBDFLID)
	{
		for (int i = 0; i < BDAMNPFAMOM.Count; i++)
		{
			JABKANNGELA HPAIIEKCBNN = BDAMNPFAMOM.get_Item(i);
			HPAIIEKCBNN.NIJCKENBIHJ();
			if (i < GBHGCBDFLID.Count)
			{
				HACMPHIEALO.JCKFOPOPHJN jCKFOPOPHJN = GBHGCBDFLID.get_Item(i);
				uint gLMHFKJLMDP = jCKFOPOPHJN.OMPKIALFHKL;
				CHPHBNAOAPN(gLMHFKJLMDP, ref HPAIIEKCBNN);
				HPAIIEKCBNN.HAJGKHAEIEF(jCKFOPOPHJN.OOEILBDMNNK, jCKFOPOPHJN.PCFJHEDCCAJ);
				HPAIIEKCBNN.NCCLKIHCLEC(jCKFOPOPHJN.FEKJBCPAJJK);
			}
		}
		NFKCGPDCNOM();
	}

	private CCLIEPEBJPB FPHDLBDBJBK(uint LKJJDDCIOML, ref List<CCLIEPEBJPB> MEDKOIDPIIE)
	{
		uint GLMHFKJLMDP = 0u;
		foreach (CCLIEPEBJPB item in MEDKOIDPIIE)
		{
			if (item.NLCEOGLCJCH == LKJJDDCIOML && !FLBIBMBOBPK(item.IHCHOJFOAAJ, out GLMHFKJLMDP))
			{
				return item;
			}
		}
		return null;
	}

	public void LDIAICKGAKC(uint JONOLPJOCKG)
	{
		GKFKBKOLDIF = JONOLPJOCKG;
		foreach (JABKANNGELA item in BDAMNPFAMOM)
		{
			item.LDIAICKGAKC(JONOLPJOCKG);
		}
	}

	private void JKCDIEHMJCL(JABKANNGELA HPAIIEKCBNN)
	{
		BDAMNPFAMOM.RemoveAt(HPAIIEKCBNN.JGHOMMNALCB);
		HPAIIEKCBNN.NIJCKENBIHJ();
		BDAMNPFAMOM.Add(HPAIIEKCBNN);
		NFKCGPDCNOM();
	}

	private void CHPHBNAOAPN(uint GLMHFKJLMDP, ref JABKANNGELA HPAIIEKCBNN)
	{
		if (GLMHFKJLMDP == 0)
		{
			ICGIBJMKKJL.HCACLDKOOCC("设置的人形id为0, Index:{0}", HPAIIEKCBNN.JGHOMMNALCB);
			return;
		}
		uint GLMHFKJLMDP2 = 0u;
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		List<uint> cDPBPDHCNGH = eOICOPLMKAL.DHANAGEHHOM.IPBAKPFEIOL.ToList();
		List<uint> list = eOICOPLMKAL.DHANAGEHHOM.FMJKKLNJBLA.ToList();
		List<ulong> list2 = eOICOPLMKAL.DHANAGEHHOM.MICIAEFKDCO.ToList();
		List<ulong> list3 = new List<ulong>();
		List<ulong> list4 = eOICOPLMKAL.DHANAGEHHOM.LMKMLHHMKJL.ToList();
		List<ulong> list5 = new List<ulong>();
		uint num = IJNGNNBCAON.FHLGKOHFGIG(GLMHFKJLMDP);
		for (int i = 0; i < num; i++)
		{
			ulong item = 0uL;
			if (i >= list2.Count)
			{
				list3.Add(item);
				continue;
			}
			item = list2.get_Item(i);
			if (item == 0L)
			{
				list3.Add(item);
			}
			else if (PMMEIIOEJNC(item, out GLMHFKJLMDP2))
			{
				list3.Add(0uL);
			}
			else
			{
				list3.Add(item);
			}
		}
		uint num2 = IJNGNNBCAON.DBNMCIINBBO(GLMHFKJLMDP);
		for (int j = 0; j < num2; j++)
		{
			ulong item2 = 0uL;
			if (j >= list4.Count)
			{
				list5.Add(item2);
				continue;
			}
			item2 = list4.get_Item(j);
			if (item2 == 0L)
			{
				list5.Add(item2);
			}
			else if (NALLPABDDOL(item2, out GLMHFKJLMDP2))
			{
				list5.Add(0uL);
			}
			else
			{
				list5.Add(item2);
			}
		}
		if (list.Count == 0)
		{
			uint num3 = IJNGNNBCAON.CJIPPFFLPJI(GLMHFKJLMDP);
			if (list.Count < num3)
			{
				while (list.Count < num3)
				{
					list.Add(0u);
				}
			}
		}
		HPAIIEKCBNN.HPPAFMDLCNE(GLMHFKJLMDP, cDPBPDHCNGH, list, list5, list3);
		CCLIEPEBJPB cCLIEPEBJPB = eOICOPLMKAL.GOOJKACKHMK;
		ulong dKNCLPFNBIN = cCLIEPEBJPB.IHCHOJFOAAJ;
		CCLIEPEBJPB cCLIEPEBJPB2 = null;
		if (FLBIBMBOBPK(dKNCLPFNBIN, out GLMHFKJLMDP2))
		{
			List<CCLIEPEBJPB> MEDKOIDPIIE = Singleton<KOBBPNOHLFJ>.Instance.EMGAKHHAMOA().Where((CCLIEPEBJPB weapon) =>
			{
				if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}).ToList();
			MEDKOIDPIIE.Sort(FBCHGKCBAHE);
			cCLIEPEBJPB2 = FPHDLBDBJBK(cCLIEPEBJPB.NLCEOGLCJCH, ref MEDKOIDPIIE);
		}
		else
		{
			cCLIEPEBJPB2 = cCLIEPEBJPB;
		}
		if (cCLIEPEBJPB2 == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("人形{0},位置:{1}没有找到可以使用的武器,不应该找不到能用的武器!!!!!!", GLMHFKJLMDP, HPAIIEKCBNN.JGHOMMNALCB);
		}
		else
		{
			ulong dKNCLPFNBIN2 = cCLIEPEBJPB2.IHCHOJFOAAJ;
			List<ulong> eNAOLAOLJEG = FHPFIHLKACF(GLMHFKJLMDP, PBNAHOENELC: true, ref cCLIEPEBJPB2);
			HPAIIEKCBNN.PFLFKMFFHJP(dKNCLPFNBIN2, eNAOLAOLJEG);
		}
		HPAIIEKCBNN.PEKALFFGBDG(this);
		HPAIIEKCBNN.NCCLKIHCLEC(eOICOPLMKAL.DHANAGEHHOM?.HEBPKOOKFJM?.Clone());
	}

	public List<uint> MBHGENPJLFD()
	{
		List<uint> list = new List<uint>();
		foreach (JABKANNGELA item in BDAMNPFAMOM)
		{
			if (item.OMPKIALFHKL != 0)
			{
				list.Add(item.OMPKIALFHKL);
			}
		}
		return list;
	}

	public void GCAJCAIMMKM(NDHMMAOAIGH GFOOANEDOBH, NDHMMAOAIGH BNNIEEGCDEF, uint GLMHFKJLMDP)
	{
		DKNLBJLDEBP dKNLBJLDEBP = BNNIEEGCDEF.HGCNENCPLCE(GLMHFKJLMDP);
		DKNLBJLDEBP dKNLBJLDEBP2 = GFOOANEDOBH.HGCNENCPLCE(GLMHFKJLMDP);
		if (dKNLBJLDEBP == null || dKNLBJLDEBP2 == null)
		{
			return;
		}
		for (int i = 0; i < DKNLBJLDEBP.LNBMLOJGDML; i++)
		{
			ulong num = dKNLBJLDEBP.CGNPHDNDJIN(i);
			ulong num2 = dKNLBJLDEBP2.CGNPHDNDJIN(i);
			if (num != num2)
			{
				FKLGDKPLALF fKLGDKPLALF = GFOOANEDOBH.NNCKKPJHFAB(num);
				if (fKLGDKPLALF != null && fKLGDKPLALF.AAFADPIBLFO != 0)
				{
					DKNLBJLDEBP dKNLBJLDEBP3 = GFOOANEDOBH.HGCNENCPLCE(fKLGDKPLALF.AAFADPIBLFO);
					dKNLBJLDEBP3.MFIMIJGAMGD(fKLGDKPLALF.EJNJEKKMDMC);
					dKNLBJLDEBP3.COPECCIGOLL();
				}
				if (num2 != 0)
				{
					dKNLBJLDEBP2.MFIMIJGAMGD(num2);
				}
				if (num != 0)
				{
					dKNLBJLDEBP2.NFKGNICIGFP(i, num);
				}
				dKNLBJLDEBP2.COPECCIGOLL();
			}
		}
	}

	private int FBCHGKCBAHE(CCLIEPEBJPB MDANKFBCFDK, CCLIEPEBJPB KOKKONFAHHP)
	{
		if (MDANKFBCFDK.IILPPJKCLIO > KOKKONFAHHP.IILPPJKCLIO)
		{
			return -1;
		}
		if (MDANKFBCFDK.IILPPJKCLIO < KOKKONFAHHP.IILPPJKCLIO)
		{
			return 1;
		}
		if (MDANKFBCFDK.ABNCCEFKMDP > KOKKONFAHHP.ABNCCEFKMDP)
		{
			return -1;
		}
		if (MDANKFBCFDK.ABNCCEFKMDP < KOKKONFAHHP.ABNCCEFKMDP)
		{
			return 1;
		}
		if (MDANKFBCFDK.CBLHHMLLKCE > KOKKONFAHHP.CBLHHMLLKCE)
		{
			return -1;
		}
		if (MDANKFBCFDK.CBLHHMLLKCE < KOKKONFAHHP.CBLHHMLLKCE)
		{
			return 1;
		}
		if (MDANKFBCFDK.IHCHOJFOAAJ <= KOKKONFAHHP.IHCHOJFOAAJ)
		{
			return 1;
		}
		return -1;
	}

	public bool LKLGLKDECGB()
	{
		foreach (JABKANNGELA item in BDAMNPFAMOM)
		{
			if (item.OMPKIALFHKL == 0)
			{
				return false;
			}
		}
		return true;
	}

	public static bool FBDFGMAKAOK(NDHMMAOAIGH MDANKFBCFDK, NDHMMAOAIGH KOKKONFAHHP)
	{
		if (MDANKFBCFDK.BJHIGAPDGBP != KOKKONFAHHP.BJHIGAPDGBP)
		{
			return true;
		}
		if (!MDANKFBCFDK.MOLMKCBPIAH.Equals(KOKKONFAHHP.MOLMKCBPIAH))
		{
			return true;
		}
		if (MDANKFBCFDK.GKFKBKOLDIF != KOKKONFAHHP.GKFKBKOLDIF)
		{
			return true;
		}
		if (MDANKFBCFDK.BDAMNPFAMOM.Count != KOKKONFAHHP.BDAMNPFAMOM.Count)
		{
			return true;
		}
		for (int i = 0; i < MDANKFBCFDK.BDAMNPFAMOM.Count; i++)
		{
			JABKANNGELA mDANKFBCFDK = MDANKFBCFDK.BDAMNPFAMOM.get_Item(i);
			JABKANNGELA kOKKONFAHHP = KOKKONFAHHP.BDAMNPFAMOM.get_Item(i);
			if (JABKANNGELA.FBDFGMAKAOK(mDANKFBCFDK, kOKKONFAHHP))
			{
				return true;
			}
		}
		return false;
	}

	public void JFJGCMKCGPK(List<uint> PGFAGGIKDLG, MJEADNPFONA PNNOCHJACDB)
	{
		PGFAGGIKDLG.RemoveAll((uint item) => item == 0);
		HashSet<uint> hashSet = new HashSet<uint>();
		Dictionary<int, uint> dictionary = new Dictionary<int, uint>();
		Dictionary<int, uint> dictionary2 = new Dictionary<int, uint>();
		List<uint> list = MBHGENPJLFD();
		foreach (uint item in list)
		{
			if (!PGFAGGIKDLG.Contains(item))
			{
				hashSet.Add(item);
			}
		}
		for (int num = 0; num < PGFAGGIKDLG.Count; num++)
		{
			uint num2 = PGFAGGIKDLG.get_Item(num);
			if (list.Contains(num2))
			{
				dictionary.Add(num, num2);
			}
			else
			{
				dictionary2.Add(num, num2);
			}
		}
		foreach (uint item2 in hashSet)
		{
			HLOPPEKPAEO(item2);
		}
		foreach (KeyValuePair<int, uint> item3 in dictionary)
		{
			int key = item3.Key;
			uint value = item3.Value;
			JABKANNGELA hPAIIEKCBNN = DEHPDKDDMCN(value);
			MDNGFPPKIMA(hPAIIEKCBNN, key);
		}
		foreach (KeyValuePair<int, uint> item4 in dictionary2)
		{
			int key2 = item4.Key;
			uint value2 = item4.Value;
			IDOALJHFHOF(value2, key2, PNNOCHJACDB);
		}
		DDEFMBFMHMP(BDAMNPFAMOM);
	}

	private void CBNDELHODME(NDHMMAOAIGH FAGMGGJEEDO)
	{
		foreach (KeyValuePair<ulong, FKLGDKPLALF> item in FAGMGGJEEDO.FDNBJKGPMNF)
		{
			FDNBJKGPMNF.Add(item.Key, FKLGDKPLALF.BBJBNKEIBMN(item.Value));
		}
		foreach (KeyValuePair<uint, uint> item2 in FAGMGGJEEDO.PFPFPANCCML)
		{
			PFPFPANCCML.set_Item(item2.Key, item2.Value);
		}
		foreach (JABKANNGELA item3 in FAGMGGJEEDO.BDAMNPFAMOM)
		{
			DKNLBJLDEBP dKNLBJLDEBP = item3.DKNLBJLDEBP;
			if (dKNLBJLDEBP?.CHENDFHAIIL != null)
			{
				JABKANNGELA jABKANNGELA = DEHPDKDDMCN(item3.OMPKIALFHKL);
				jABKANNGELA.CEEJCFHNEHJ(dKNLBJLDEBP.CHENDFHAIIL, this);
				jABKANNGELA.DKNLBJLDEBP?.EIFOJDNOELJ();
			}
		}
	}

	public static int GLELHBBIKMD(uint IHCHOJFOAAJ)
	{
		return (int)(IHCHOJFOAAJ - 1);
	}

	public JABKANNGELA DEHPDKDDMCN(uint GLMHFKJLMDP)
	{
		if (GLMHFKJLMDP == 0)
		{
			ICGIBJMKKJL.HCACLDKOOCC("获取GunInfo的gunId = 0");
			return null;
		}
		JABKANNGELA jABKANNGELA = null;
		for (int i = 0; i < BDAMNPFAMOM.Count; i++)
		{
			jABKANNGELA = BDAMNPFAMOM.get_Item(i);
			if (jABKANNGELA.OMPKIALFHKL == GLMHFKJLMDP)
			{
				return jABKANNGELA;
			}
		}
		return null;
	}

	public DKNLBJLDEBP HGCNENCPLCE(uint GLMHFKJLMDP)
	{
		PFPFPANCCML.TryGetValue(GLMHFKJLMDP, out var value);
		return PDNOCKAFPEF(GLMHFKJLMDP, value);
	}

	private bool JEPFOIAHDOL(JABKANNGELA HPAIIEKCBNN)
	{
		if (!HPAIIEKCBNN.ICEOKLECKJD())
		{
			return false;
		}
		if (!HPAIIEKCBNN.JOGAFABCFMN())
		{
			return false;
		}
		if (!HPAIIEKCBNN.GPCNMEFBLNH())
		{
			return false;
		}
		if (!HPAIIEKCBNN.EDDFJBMJIIP())
		{
			return false;
		}
		return true;
	}

	public bool NALLPABDDOL(ulong EGKGCKCLHHJ, out uint GLMHFKJLMDP)
	{
		for (int i = 0; i < BDAMNPFAMOM.Count; i++)
		{
			if (BDAMNPFAMOM.get_Item(i).NALLPABDDOL(EGKGCKCLHHJ, out GLMHFKJLMDP))
			{
				return true;
			}
		}
		GLMHFKJLMDP = 0u;
		return false;
	}

	public int HKBCLHLLPBK()
	{
		return BDAMNPFAMOM.Count;
	}

	private void DBMAPOFGPDG(uint GLMHFKJLMDP, ref JABKANNGELA HPAIIEKCBNN)
	{
		if (GLMHFKJLMDP == 0)
		{
			ICGIBJMKKJL.HCACLDKOOCC("设置的人形id为0, Index:{0}", HPAIIEKCBNN.JGHOMMNALCB);
			return;
		}
		List<uint> list = new List<uint>();
		List<uint> list2 = new List<uint>();
		List<ulong> list3 = new List<ulong>();
		List<ulong> list4 = new List<ulong>();
		uint num = IJNGNNBCAON.DNALLICIIMN(GLMHFKJLMDP);
		for (int i = 0; i < num; i++)
		{
			uint item = 0u;
			list.Add(item);
		}
		uint num2 = IJNGNNBCAON.CJIPPFFLPJI(GLMHFKJLMDP);
		for (int j = 0; j < num2; j++)
		{
			uint item2 = 0u;
			list2.Add(item2);
		}
		uint num3 = IJNGNNBCAON.FHLGKOHFGIG(GLMHFKJLMDP);
		for (int k = 0; k < num3; k++)
		{
			ulong item3 = 0uL;
			list3.Add(item3);
		}
		uint num4 = IJNGNNBCAON.DBNMCIINBBO(GLMHFKJLMDP);
		for (int l = 0; l < num4; l++)
		{
			ulong item4 = 0uL;
			list4.Add(item4);
		}
		HPAIIEKCBNN.HPPAFMDLCNE(GLMHFKJLMDP, list, list2, list4, list3);
		HPAIIEKCBNN.PFLFKMFFHJP(0uL, null);
		HPAIIEKCBNN.NCCLKIHCLEC(MGBILBPFPJF.JGPMMKLIEBK());
	}

	private void EFCKPLFCDJL(uint GLMHFKJLMDP, ref JABKANNGELA HPAIIEKCBNN)
	{
		if (GLMHFKJLMDP == 0)
		{
			ICGIBJMKKJL.HCACLDKOOCC("设置的人形id为0, Index:{0}", HPAIIEKCBNN.JGHOMMNALCB);
			return;
		}
		List<uint> list = new List<uint>();
		List<uint> list2 = new List<uint>();
		List<ulong> list3 = new List<ulong>();
		List<ulong> list4 = new List<ulong>();
		uint num = IJNGNNBCAON.DNALLICIIMN(GLMHFKJLMDP);
		for (int i = 0; i < num; i++)
		{
			uint item = 0u;
			list.Add(item);
		}
		uint num2 = IJNGNNBCAON.CJIPPFFLPJI(GLMHFKJLMDP);
		for (int j = 0; j < num2; j++)
		{
			uint item2 = 0u;
			list2.Add(item2);
		}
		uint num3 = IJNGNNBCAON.FHLGKOHFGIG(GLMHFKJLMDP);
		for (int k = 0; k < num3; k++)
		{
			ulong item3 = 0uL;
			list3.Add(item3);
		}
		uint num4 = IJNGNNBCAON.DBNMCIINBBO(GLMHFKJLMDP);
		for (int l = 0; l < num4; l++)
		{
			ulong item4 = 0uL;
			list4.Add(item4);
		}
		HPAIIEKCBNN.HPPAFMDLCNE(GLMHFKJLMDP, list, list2, list4, list3);
		CMGAGFOPCJP(PBNAHOENELC: false, ref HPAIIEKCBNN);
		HPAIIEKCBNN.NCCLKIHCLEC(MGBILBPFPJF.JGPMMKLIEBK());
	}

	public bool PMMEIIOEJNC(ulong EGKGCKCLHHJ, out uint GLMHFKJLMDP)
	{
		for (int i = 0; i < BDAMNPFAMOM.Count; i++)
		{
			if (BDAMNPFAMOM.get_Item(i).PMMEIIOEJNC(EGKGCKCLHHJ, out GLMHFKJLMDP))
			{
				return true;
			}
		}
		GLMHFKJLMDP = 0u;
		return false;
	}

	public NDHMMAOAIGH(List<GGABKPMIJAH> CCIHMFCHFHP, int IHCHOJFOAAJ)
	{
		BJHIGAPDGBP = (uint)IHCHOJFOAAJ;
		BDAMNPFAMOM = new List<JABKANNGELA>(CCIHMFCHFHP.Count);
		for (int i = 0; i < CCIHMFCHFHP.Count; i++)
		{
			GGABKPMIJAH hPAIIEKCBNN = CCIHMFCHFHP.get_Item(i);
			JABKANNGELA JDMPKDNBMFA = null;
			GGABKPMIJAH.IJNJIEJBJAP(hPAIIEKCBNN, ref JDMPKDNBMFA, this);
			BDAMNPFAMOM.Add(JDMPKDNBMFA);
		}
		DDEFMBFMHMP(BDAMNPFAMOM);
		EHLEJDHIEBE = GABJMAIPIKI++;
	}

	public List<FKLGDKPLALF> AFJCHNKHCBP(MFIBNDNAIKP HJBMADMLDLD)
	{
		List<FKLGDKPLALF> list = new List<FKLGDKPLALF>();
		if (FDNBJKGPMNF != null)
		{
			foreach (FKLGDKPLALF value in FDNBJKGPMNF.Values)
			{
				if (value.NLCEOGLCJCH == (uint)HJBMADMLDLD)
				{
					list.Add(value);
				}
			}
		}
		return list;
	}

	public void HBMKLNMCMBP(EDFGJMGKDOL IHIJNGMLPPK)
	{
		PDNOCKAFPEF(IHIJNGMLPPK.OMPKIALFHKL, IHIJNGMLPPK.FMKFMEAFALO)?.HBMKLNMCMBP(IHIJNGMLPPK.CMPPNBJHLLP, IJIAEMMHKLE: false);
	}

	public void IMEBBMDGFAK(OCNOMOMHIJC IHIJNGMLPPK)
	{
		foreach (ulong item in IHIJNGMLPPK.AILLJFKNAEJ)
		{
			if (FDNBJKGPMNF.ContainsKey(item))
			{
				FDNBJKGPMNF.Remove(item);
			}
		}
	}

	private void IDOALJHFHOF(uint GLMHFKJLMDP, int JFDBEBMJNEE, MJEADNPFONA PNNOCHJACDB)
	{
		JABKANNGELA HPAIIEKCBNN = POAEDOKBCBL(JFDBEBMJNEE);
		HPAIIEKCBNN.NIJCKENBIHJ();
		HPAIIEKCBNN.ILDOJOJCLAJ(JFDBEBMJNEE);
		switch (PNNOCHJACDB)
		{
		case MJEADNPFONA.UsePreparationRoomConfig:
			CHPHBNAOAPN(GLMHFKJLMDP, ref HPAIIEKCBNN);
			break;
		case MJEADNPFONA.Default:
			EFCKPLFCDJL(GLMHFKJLMDP, ref HPAIIEKCBNN);
			break;
		case MJEADNPFONA.Dont:
			DBMAPOFGPDG(GLMHFKJLMDP, ref HPAIIEKCBNN);
			break;
		default:
			ICGIBJMKKJL.HCACLDKOOCC($"预期外的填充方式，注意增加对应处理case, type:{PNNOCHJACDB}.");
			break;
		}
		HPAIIEKCBNN.NELOGJNDMBC(GLMHFKJLMDP, this, PNNOCHJACDB);
	}

	public uint BIPDOCBNPNF(ulong GNJBJFIDANB)
	{
		if (FDNBJKGPMNF.TryGetValue(GNJBJFIDANB, out var value))
		{
			return value.AAFADPIBLFO;
		}
		return 0u;
	}

	public static NDHMMAOAIGH CFNAOEAFCEB(NDHMMAOAIGH FAGMGGJEEDO)
	{
		NDHMMAOAIGH nDHMMAOAIGH = new NDHMMAOAIGH();
		nDHMMAOAIGH.BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		nDHMMAOAIGH.MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
		nDHMMAOAIGH.GKFKBKOLDIF = FAGMGGJEEDO.GKFKBKOLDIF;
		foreach (JABKANNGELA item2 in FAGMGGJEEDO.BDAMNPFAMOM)
		{
			JABKANNGELA item = JABKANNGELA.CFNAOEAFCEB(item2, nDHMMAOAIGH);
			nDHMMAOAIGH.BDAMNPFAMOM.Add(item);
		}
		nDHMMAOAIGH.CBNDELHODME(FAGMGGJEEDO);
		return nDHMMAOAIGH;
	}

	public void FFOHFEOBDNL(RepeatedField<DLPPKGMLIID> KCPAKKCAGGE)
	{
		foreach (DLPPKGMLIID item in KCPAKKCAGGE)
		{
			if (!FDNBJKGPMNF.ContainsKey(item.BJHIGAPDGBP))
			{
				FKLGDKPLALF fKLGDKPLALF = new FKLGDKPLALF(item);
				FDNBJKGPMNF.Add(fKLGDKPLALF.EJNJEKKMDMC, fKLGDKPLALF);
			}
		}
		KCIIPINLJBF();
	}

	private void DDEFMBFMHMP(List<JABKANNGELA> EFDDABOPHAN)
	{
		OJLOAIKFDIN CS_0024_003C_003E8__locals3 = new OJLOAIKFDIN();
		CS_0024_003C_003E8__locals3.allCmdChips = Singleton<LIKELBFEHGG>.Instance.BONABDCIAHD();
		OOANHNKBNON.Clear();
		foreach (KeyValuePair<ulong, FKLGDKPLALF> item in FDNBJKGPMNF.Where((KeyValuePair<ulong, FKLGDKPLALF> kv) => !CS_0024_003C_003E8__locals3.allCmdChips.ContainsKey(kv.Key)))
		{
			OOANHNKBNON.Add(item.Key);
		}
		foreach (ulong item2 in OOANHNKBNON)
		{
			FDNBJKGPMNF.Remove(item2);
		}
		foreach (KeyValuePair<ulong, FKLGDKPLALF> item3 in CS_0024_003C_003E8__locals3.allCmdChips)
		{
			if (!FDNBJKGPMNF.TryGetValue(item3.Key, out var value))
			{
				value = FKLGDKPLALF.BBJBNKEIBMN(item3.Value);
			}
			value.OEDJGFMNFME();
			FDNBJKGPMNF.set_Item(item3.Key, value);
		}
		foreach (JABKANNGELA item4 in EFDDABOPHAN)
		{
			if (item4.DKNLBJLDEBP != null)
			{
				PFPFPANCCML.set_Item(item4.OMPKIALFHKL, item4.DKNLBJLDEBP.FMKFMEAFALO);
			}
		}
		KCIIPINLJBF();
	}

	public void KNGJGKOHOAJ(uint IHCHOJFOAAJ, CIDGKELKDDP PLDJKAJNLNA)
	{
		BJHIGAPDGBP = IHCHOJFOAAJ;
		MOLMKCBPIAH = PLDJKAJNLNA.MOLMKCBPIAH;
		GKFKBKOLDIF = PLDJKAJNLNA.JKMFNBBIMDC;
		RepeatedField<ONBLJMJKPGA> repeatedField = PLDJKAJNLNA.NNLNCDFHMCM;
		int count = repeatedField.Count;
		int count2 = BDAMNPFAMOM.Count;
		if (count > count2)
		{
			ICGIBJMKKJL.HCACLDKOOCC("服务器编队中人形长度{0}大于本地编队中人形最大长度{1}，可能会有某些人形信息不显示", count, count2);
		}
		for (int i = 0; i < count; i++)
		{
			ONBLJMJKPGA oNBLJMJKPGA = repeatedField[i];
			JABKANNGELA jABKANNGELA = BDAMNPFAMOM.get_Item(i);
			if (oNBLJMJKPGA.OMPKIALFHKL == 0)
			{
				jABKANNGELA.NIJCKENBIHJ();
			}
			else
			{
				jABKANNGELA.KNGJGKOHOAJ(i, oNBLJMJKPGA, this);
			}
		}
		for (int j = count; j < count2; j++)
		{
			BDAMNPFAMOM.get_Item(j).NIJCKENBIHJ();
		}
		DDEFMBFMHMP(BDAMNPFAMOM);
	}

	private void MDNGFPPKIMA(JABKANNGELA HPAIIEKCBNN, int JFDBEBMJNEE)
	{
		if (HPAIIEKCBNN.JGHOMMNALCB != JFDBEBMJNEE)
		{
			int num = HPAIIEKCBNN.JGHOMMNALCB;
			JABKANNGELA value = POAEDOKBCBL(num);
			JABKANNGELA value2 = POAEDOKBCBL(JFDBEBMJNEE);
			BDAMNPFAMOM.set_Item(num, value2);
			BDAMNPFAMOM.set_Item(JFDBEBMJNEE, value);
			NFKCGPDCNOM();
		}
	}

	public JABKANNGELA POAEDOKBCBL(int IMGDAMBHIND)
	{
		if (IMGDAMBHIND >= BDAMNPFAMOM.Count)
		{
			ICGIBJMKKJL.HCACLDKOOCC("获取人形信息失败, getIndex:{0}, gunMax:{1}", IMGDAMBHIND, BDAMNPFAMOM.Count);
			return null;
		}
		return BDAMNPFAMOM.get_Item(IMGDAMBHIND);
	}

	public void CMGAGFOPCJP(bool PBNAHOENELC, ref JABKANNGELA HPAIIEKCBNN)
	{
		List<CCLIEPEBJPB> MEDKOIDPIIE = Singleton<KOBBPNOHLFJ>.Instance.EMGAKHHAMOA().Where((CCLIEPEBJPB weapon) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}).ToList();
		MEDKOIDPIIE.Sort(FBCHGKCBAHE);
		uint num = HPAIIEKCBNN.OMPKIALFHKL;
		uint lKJJDDCIOML = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(num).CFMHCDOJPNJ;
		CCLIEPEBJPB LPAMKMICPCL = FPHDLBDBJBK(lKJJDDCIOML, ref MEDKOIDPIIE);
		if (LPAMKMICPCL == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("人形{0},位置:{1}没有找到可以使用的武器,不应该找不到能用的武器!!!!!!", num, HPAIIEKCBNN.JGHOMMNALCB);
			return;
		}
		ulong dKNCLPFNBIN = LPAMKMICPCL.IHCHOJFOAAJ;
		List<ulong> eNAOLAOLJEG = FHPFIHLKACF(num, PBNAHOENELC, ref LPAMKMICPCL);
		HPAIIEKCBNN.PFLFKMFFHJP(dKNCLPFNBIN, eNAOLAOLJEG);
	}
}
