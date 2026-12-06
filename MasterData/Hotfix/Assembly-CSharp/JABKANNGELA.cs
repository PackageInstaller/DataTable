using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;

public class JABKANNGELA
{
	[CompilerGenerated]
	private int KIDODLABFEO__BackingField = -1;

	[CompilerGenerated]
	private uint KBJKMABMGCE__BackingField;

	[CompilerGenerated]
	private List<uint> JMPHELDNAKI__BackingField = new List<uint>();

	[CompilerGenerated]
	private List<uint> ECCPHHHMCJF__BackingField = new List<uint>();

	[CompilerGenerated]
	private List<ulong> EINGDOOJEBF__BackingField = new List<ulong>();

	[CompilerGenerated]
	private List<ulong> LNDDKBBLPAP__BackingField = new List<ulong>();

	[CompilerGenerated]
	private ulong AHMOOECKHLD__BackingField;

	[CompilerGenerated]
	private List<ulong> JPOACJKGNNH__BackingField = new List<ulong>();

	public IICHMKNFKGC GCIOIBPMONH;

	public uint GKFKBKOLDIF;

	[CompilerGenerated]
	private bool HKIAMCKEKIO__BackingField;

	[CompilerGenerated]
	private DKNLBJLDEBP NBANJMIBIOE__BackingField;

	private List<ulong> AFICHHMMDCI = new List<ulong>();

	public int JGHOMMNALCB
	{
		[CompilerGenerated]
		get
		{
			return KIDODLABFEO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KIDODLABFEO__BackingField = value;
		}
	}

	public uint OMPKIALFHKL
	{
		[CompilerGenerated]
		get
		{
			return KBJKMABMGCE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KBJKMABMGCE__BackingField = value;
		}
	}

	public List<uint> FEMLALMNGBI
	{
		[CompilerGenerated]
		get
		{
			return JMPHELDNAKI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JMPHELDNAKI__BackingField = value;
		}
	}

	public List<uint> KJBPEPEKGFL
	{
		[CompilerGenerated]
		get
		{
			return ECCPHHHMCJF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ECCPHHHMCJF__BackingField = value;
		}
	}

	public List<ulong> CPODEKNMDLN
	{
		[CompilerGenerated]
		get
		{
			return EINGDOOJEBF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EINGDOOJEBF__BackingField = value;
		}
	}

	public List<ulong> FNHBKLEJJNA
	{
		[CompilerGenerated]
		get
		{
			return LNDDKBBLPAP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LNDDKBBLPAP__BackingField = value;
		}
	}

	public ulong PPPBHNNFAHA
	{
		[CompilerGenerated]
		get
		{
			return AHMOOECKHLD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AHMOOECKHLD__BackingField = value;
		}
	}

	public List<ulong> MGKEDNOCNOO
	{
		[CompilerGenerated]
		get
		{
			return JPOACJKGNNH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JPOACJKGNNH__BackingField = value;
		}
	}

	public bool MKBACBHADCP
	{
		[CompilerGenerated]
		get
		{
			return HKIAMCKEKIO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HKIAMCKEKIO__BackingField = value;
		}
	}

	public DKNLBJLDEBP DKNLBJLDEBP
	{
		[CompilerGenerated]
		get
		{
			return NBANJMIBIOE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NBANJMIBIOE__BackingField = value;
		}
	}

	public static bool FBDFGMAKAOK(JABKANNGELA MDANKFBCFDK, JABKANNGELA KOKKONFAHHP)
	{
		if (MDANKFBCFDK.OMPKIALFHKL != KOKKONFAHHP.OMPKIALFHKL)
		{
			return true;
		}
		if (MDANKFBCFDK.OMPKIALFHKL == 0)
		{
			return false;
		}
		if (MDANKFBCFDK.PPPBHNNFAHA != KOKKONFAHHP.PPPBHNNFAHA)
		{
			return true;
		}
		if (MDANKFBCFDK.FEMLALMNGBI.Count != KOKKONFAHHP.FEMLALMNGBI.Count)
		{
			return true;
		}
		for (int i = 0; i < MDANKFBCFDK.FEMLALMNGBI.Count; i++)
		{
			uint num = MDANKFBCFDK.FEMLALMNGBI.get_Item(i);
			uint num2 = KOKKONFAHHP.FEMLALMNGBI.get_Item(i);
			if (num != num2)
			{
				return true;
			}
		}
		if (Singleton<IPOOJMGOLIE>.Instance.ENAENGCPDAH(MDANKFBCFDK.OMPKIALFHKL) != 0)
		{
			if (MDANKFBCFDK.KJBPEPEKGFL.Count != KOKKONFAHHP.KJBPEPEKGFL.Count)
			{
				return true;
			}
			for (int j = 0; j < MDANKFBCFDK.KJBPEPEKGFL.Count; j++)
			{
				uint num3 = MDANKFBCFDK.KJBPEPEKGFL.get_Item(j);
				uint num4 = KOKKONFAHHP.KJBPEPEKGFL.get_Item(j);
				if (num3 != num4)
				{
					return true;
				}
			}
		}
		if (MDANKFBCFDK.CPODEKNMDLN.Count != KOKKONFAHHP.CPODEKNMDLN.Count)
		{
			return true;
		}
		for (int k = 0; k < MDANKFBCFDK.CPODEKNMDLN.Count; k++)
		{
			ulong num5 = MDANKFBCFDK.CPODEKNMDLN.get_Item(k);
			ulong num6 = KOKKONFAHHP.CPODEKNMDLN.get_Item(k);
			if (num5 != num6)
			{
				return true;
			}
		}
		if (MDANKFBCFDK.FNHBKLEJJNA.Count != KOKKONFAHHP.FNHBKLEJJNA.Count)
		{
			return true;
		}
		for (int l = 0; l < MDANKFBCFDK.FNHBKLEJJNA.Count; l++)
		{
			ulong num7 = MDANKFBCFDK.FNHBKLEJJNA.get_Item(l);
			ulong num8 = KOKKONFAHHP.FNHBKLEJJNA.get_Item(l);
			if (num7 != num8)
			{
				return true;
			}
		}
		if (MDANKFBCFDK.MGKEDNOCNOO.Count != KOKKONFAHHP.MGKEDNOCNOO.Count)
		{
			return true;
		}
		for (int m = 0; m < MDANKFBCFDK.MGKEDNOCNOO.Count; m++)
		{
			ulong num9 = MDANKFBCFDK.MGKEDNOCNOO.get_Item(m);
			ulong num10 = KOKKONFAHHP.MGKEDNOCNOO.get_Item(m);
			if (num9 != num10)
			{
				return true;
			}
		}
		if (GMCEPBGNDFK(MDANKFBCFDK, KOKKONFAHHP))
		{
			return true;
		}
		return MGBILBPFPJF.INDCBEGOEJB(MDANKFBCFDK.GCIOIBPMONH, KOKKONFAHHP.GCIOIBPMONH);
	}

	private void AFKAMMAELNC()
	{
		if (DKNLBJLDEBP == null)
		{
			return;
		}
		for (int i = 0; i < DKNLBJLDEBP.LNBMLOJGDML; i++)
		{
			FKLGDKPLALF fKLGDKPLALF = DKNLBJLDEBP.ALFNMINFOGN(i);
			if (fKLGDKPLALF != null)
			{
				DKNLBJLDEBP.MFIMIJGAMGD(fKLGDKPLALF.EJNJEKKMDMC);
				fKLGDKPLALF.OEDJGFMNFME();
			}
		}
	}

	public void ODHFFAJLKCF(NDHMMAOAIGH KOBJLHPCGAJ)
	{
		DKNLBJLDEBP dKNLBJLDEBP = KOBJLHPCGAJ.HGCNENCPLCE(OMPKIALFHKL);
		if (dKNLBJLDEBP == null)
		{
			return;
		}
		for (int i = 0; i < DKNLBJLDEBP.LNBMLOJGDML; i++)
		{
			ulong num = dKNLBJLDEBP.CGNPHDNDJIN(i);
			ulong num2 = DKNLBJLDEBP.CGNPHDNDJIN(i);
			if (num != num2)
			{
				DKNLBJLDEBP.MFIMIJGAMGD(num2);
				DKNLBJLDEBP.NFKGNICIGFP(i, num);
			}
		}
		DKNLBJLDEBP.COPECCIGOLL();
	}

	public bool EDDFJBMJIIP()
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(OMPKIALFHKL);
		return !MGBILBPFPJF.INDCBEGOEJB(GCIOIBPMONH, eOICOPLMKAL.DHANAGEHHOM.HEBPKOOKFJM);
	}

	public ONBLJMJKPGA LHBNJFDAGAL()
	{
		ONBLJMJKPGA oNBLJMJKPGA = new ONBLJMJKPGA();
		if (OMPKIALFHKL == 0)
		{
			return oNBLJMJKPGA;
		}
		oNBLJMJKPGA.OMPKIALFHKL = OMPKIALFHKL;
		oNBLJMJKPGA.IPBAKPFEIOL.AddRange(FEMLALMNGBI);
		oNBLJMJKPGA.FMJKKLNJBLA.AddRange(KJBPEPEKGFL);
		oNBLJMJKPGA.MICIAEFKDCO.AddRange(CPODEKNMDLN);
		oNBLJMJKPGA.LMKMLHHMKJL.AddRange(FNHBKLEJJNA);
		oNBLJMJKPGA.HOHEFNPLCLH = PPPBHNNFAHA;
		oNBLJMJKPGA.PPBLDKLONID.AddRange(MGKEDNOCNOO);
		oNBLJMJKPGA.EOGBFAENNOG = DKNLBJLDEBP?.CHENDFHAIIL;
		uint num = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(PPPBHNNFAHA).CMJCEJMNODO;
		uint num2 = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(num)?.FOMIPFAAFGC ?? 0;
		while (oNBLJMJKPGA.PPBLDKLONID.Count < num2)
		{
			oNBLJMJKPGA.PPBLDKLONID.Add(0uL);
		}
		oNBLJMJKPGA.GCIOIBPMONH = GCIOIBPMONH?.Clone() ?? null;
		return oNBLJMJKPGA;
	}

	public ulong AEIKFFFPJMO(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= MGKEDNOCNOO.Count)
		{
			return 0uL;
		}
		return MGKEDNOCNOO.get_Item(JFDBEBMJNEE);
	}

	private void DFMFNMGAANF()
	{
		if (DKNLBJLDEBP == null)
		{
			return;
		}
		for (int i = 0; i < DKNLBJLDEBP.LNBMLOJGDML; i++)
		{
			FKLGDKPLALF fKLGDKPLALF = DKNLBJLDEBP.ALFNMINFOGN(i);
			if (fKLGDKPLALF != null)
			{
				DKNLBJLDEBP.MFIMIJGAMGD(fKLGDKPLALF.EJNJEKKMDMC);
				fKLGDKPLALF.OEDJGFMNFME();
			}
		}
		DKNLBJLDEBP = null;
	}

	public bool HBANEBNBOMM()
	{
		foreach (uint item in FEMLALMNGBI)
		{
			if (item != 0)
			{
				return false;
			}
		}
		foreach (ulong item2 in CPODEKNMDLN)
		{
			if (item2 != 0L)
			{
				return false;
			}
		}
		foreach (ulong item3 in FNHBKLEJJNA)
		{
			if (item3 != 0L)
			{
				return false;
			}
		}
		foreach (uint item4 in KJBPEPEKGFL)
		{
			if (item4 != 0)
			{
				return false;
			}
		}
		return true;
	}

	public bool FLBIBMBOBPK(ulong DKNCLPFNBIN, out uint GLMHFKJLMDP)
	{
		GLMHFKJLMDP = OMPKIALFHKL;
		if (DKNCLPFNBIN == 0L)
		{
			return false;
		}
		return DKNCLPFNBIN == PPPBHNNFAHA;
	}

	public bool JOGAFABCFMN()
	{
		uint num = OMPKIALFHKL;
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num);
		uint num2 = IJNGNNBCAON.FHLGKOHFGIG(num);
		RepeatedField<ulong> repeatedField = eOICOPLMKAL.DHANAGEHHOM.MICIAEFKDCO;
		for (int i = 0; i < num2; i++)
		{
			ulong num3 = repeatedField[i];
			ulong num4 = CPODEKNMDLN.get_Item(i);
			if (num3 != num4)
			{
				return false;
			}
		}
		uint num5 = IJNGNNBCAON.DBNMCIINBBO(num);
		RepeatedField<ulong> repeatedField2 = eOICOPLMKAL.DHANAGEHHOM.LMKMLHHMKJL;
		for (int j = 0; j < num5; j++)
		{
			ulong num6 = 0uL;
			if (j < repeatedField2.Count)
			{
				num6 = repeatedField2[j];
			}
			ulong num7 = FNHBKLEJJNA.get_Item(j);
			if (num6 != num7)
			{
				return false;
			}
		}
		uint num8 = IJNGNNBCAON.DNALLICIIMN(num);
		RepeatedField<uint> repeatedField3 = eOICOPLMKAL.DHANAGEHHOM.IPBAKPFEIOL;
		for (int k = 0; k < num8; k++)
		{
			uint num9 = repeatedField3[k];
			uint num10 = FEMLALMNGBI.get_Item(k);
			if (num9 != num10)
			{
				return false;
			}
		}
		uint num11 = IJNGNNBCAON.CJIPPFFLPJI(num);
		if (num11 != 0)
		{
			RepeatedField<uint> repeatedField4 = eOICOPLMKAL.DHANAGEHHOM.FMJKKLNJBLA;
			for (int l = 0; l < num11; l++)
			{
				uint num12 = 0u;
				if (l < repeatedField4.Count)
				{
					num12 = repeatedField4[l];
				}
				uint num13 = KJBPEPEKGFL.get_Item(l);
				if (num12 != num13)
				{
					return false;
				}
			}
		}
		return true;
	}

	public void OMHNLCOCOFA(ref CEAEFDODDFO AHIMLLJCLLP)
	{
		AHIMLLJCLLP.MICIAEFKDCO.Clear();
		AHIMLLJCLLP.MICIAEFKDCO.AddRange(CPODEKNMDLN);
		AHIMLLJCLLP.FIBMEDLEBAH.Clear();
		foreach (ulong item in CPODEKNMDLN)
		{
			if (item == 0L)
			{
				AHIMLLJCLLP.FIBMEDLEBAH.Add(0u);
				continue;
			}
			PBABGDFGAPJ pBABGDFGAPJ = Singleton<IPOOJMGOLIE>.Instance.CEOCDAPKNGM(item);
			if (pBABGDFGAPJ == null)
			{
				ICGIBJMKKJL.HCACLDKOOCC("没有查找到对应的TalentSkillItem,talentUid:{0}!", item);
				AHIMLLJCLLP.FIBMEDLEBAH.Add(0u);
			}
			else
			{
				AHIMLLJCLLP.FIBMEDLEBAH.Add(pBABGDFGAPJ.KOKKEMABOMA);
			}
		}
		AHIMLLJCLLP.LMKMLHHMKJL.Clear();
		AHIMLLJCLLP.LMKMLHHMKJL.AddRange(FNHBKLEJJNA);
		AHIMLLJCLLP.NEBNEDNGIJN.Clear();
		foreach (ulong item2 in FNHBKLEJJNA)
		{
			if (item2 == 0L)
			{
				AHIMLLJCLLP.NEBNEDNGIJN.Add(0u);
				continue;
			}
			PBABGDFGAPJ pBABGDFGAPJ2 = Singleton<IPOOJMGOLIE>.Instance.CEOCDAPKNGM(item2);
			if (pBABGDFGAPJ2 == null)
			{
				ICGIBJMKKJL.HCACLDKOOCC("没有查找到对应的TalentSkillItem,talentUid:{0}!", item2);
				AHIMLLJCLLP.NEBNEDNGIJN.Add(0u);
			}
			else
			{
				AHIMLLJCLLP.NEBNEDNGIJN.Add(pBABGDFGAPJ2.KOKKEMABOMA);
			}
		}
		AHIMLLJCLLP.FMJKKLNJBLA.Clear();
		AHIMLLJCLLP.FMJKKLNJBLA.AddRange(KJBPEPEKGFL);
		AHIMLLJCLLP.IPBAKPFEIOL.Clear();
		AHIMLLJCLLP.IPBAKPFEIOL.AddRange(FEMLALMNGBI);
		AHIMLLJCLLP.HEBPKOOKFJM = GCIOIBPMONH?.Clone() ?? MGBILBPFPJF.JGPMMKLIEBK();
	}

	public bool DAJMHFHPJDG(uint EGKGCKCLHHJ)
	{
		if (EGKGCKCLHHJ == 0)
		{
			return false;
		}
		return FEMLALMNGBI.Contains(EGKGCKCLHHJ);
	}

	public void LKKKKIEMMOO()
	{
		for (int i = 0; i < FEMLALMNGBI.Count; i++)
		{
			FEMLALMNGBI.set_Item(i, 0u);
		}
		for (int j = 0; j < KJBPEPEKGFL.Count; j++)
		{
			KJBPEPEKGFL.set_Item(j, 0u);
		}
		for (int k = 0; k < FNHBKLEJJNA.Count; k++)
		{
			FNHBKLEJJNA.set_Item(k, 0uL);
		}
		for (int l = 0; l < CPODEKNMDLN.Count; l++)
		{
			CPODEKNMDLN.set_Item(l, 0uL);
		}
		PPPBHNNFAHA = 0uL;
		for (int m = 0; m < MGKEDNOCNOO.Count; m++)
		{
			MGKEDNOCNOO.set_Item(m, 0uL);
		}
		GCIOIBPMONH = MGBILBPFPJF.JGPMMKLIEBK();
		AFKAMMAELNC();
	}

	public void PFLFKMFFHJP(ulong DKNCLPFNBIN, IList<ulong> ENAOLAOLJEG)
	{
		PPPBHNNFAHA = DKNCLPFNBIN;
		MGKEDNOCNOO.Clear();
		if (ENAOLAOLJEG != null)
		{
			MGKEDNOCNOO.AddRange(ENAOLAOLJEG);
		}
	}

	public void ILDOJOJCLAJ(int JFDBEBMJNEE)
	{
		JGHOMMNALCB = JFDBEBMJNEE;
	}

	public void NIJCKENBIHJ()
	{
		JGHOMMNALCB = -1;
		OMPKIALFHKL = 0u;
		FEMLALMNGBI.Clear();
		KJBPEPEKGFL.Clear();
		CPODEKNMDLN.Clear();
		FNHBKLEJJNA.Clear();
		PPPBHNNFAHA = 0uL;
		MGKEDNOCNOO.Clear();
		GCIOIBPMONH = null;
		DFMFNMGAANF();
	}

	public void PEKALFFGBDG(NDHMMAOAIGH KNJLNGCKBCJ)
	{
		DKNLBJLDEBP dKNLBJLDEBP = Singleton<LIKELBFEHGG>.Instance.HGCNENCPLCE(OMPKIALFHKL);
		if (dKNLBJLDEBP == null)
		{
			return;
		}
		if (DKNLBJLDEBP == null || dKNLBJLDEBP.FMKFMEAFALO != DKNLBJLDEBP.FMKFMEAFALO)
		{
			DKNLBJLDEBP = new DKNLBJLDEBP(OMPKIALFHKL, dKNLBJLDEBP.CHENDFHAIIL, KNJLNGCKBCJ);
			for (int i = 0; i < DKNLBJLDEBP.LNBMLOJGDML; i++)
			{
				DKNLBJLDEBP.ALFNMINFOGN(i)?.CJNFIBJCGGM(OMPKIALFHKL);
			}
		}
		else
		{
			for (int j = 0; j < DKNLBJLDEBP.LNBMLOJGDML; j++)
			{
				ulong num = dKNLBJLDEBP.CGNPHDNDJIN(j);
				ulong num2 = DKNLBJLDEBP.CGNPHDNDJIN(j);
				if (num != num2)
				{
					DKNLBJLDEBP.MFIMIJGAMGD(num2);
					DKNLBJLDEBP.NFKGNICIGFP(j, num);
				}
			}
		}
		DKNLBJLDEBP.COPECCIGOLL();
	}

	public void NELOGJNDMBC(uint GLMHFKJLMDP, NDHMMAOAIGH KNJLNGCKBCJ, MJEADNPFONA PNNOCHJACDB)
	{
		AFICHHMMDCI.Clear();
		for (int i = 0; i < KNJLNGCKBCJ.HKBCLHLLPBK(); i++)
		{
			JABKANNGELA jABKANNGELA = KNJLNGCKBCJ.POAEDOKBCBL(i);
			if (jABKANNGELA == null || jABKANNGELA.OMPKIALFHKL == GLMHFKJLMDP || jABKANNGELA.DKNLBJLDEBP == null)
			{
				continue;
			}
			for (int j = 0; j < DKNLBJLDEBP.LNBMLOJGDML; j++)
			{
				ulong num = jABKANNGELA.DKNLBJLDEBP.CGNPHDNDJIN(j);
				if (num != 0L)
				{
					AFICHHMMDCI.Add(num);
				}
			}
		}
		DKNLBJLDEBP dKNLBJLDEBP = Singleton<LIKELBFEHGG>.Instance.HGCNENCPLCE(GLMHFKJLMDP);
		if (dKNLBJLDEBP == null)
		{
			return;
		}
		FFEFCPKIPME fFEFCPKIPME;
		switch (PNNOCHJACDB)
		{
		case MJEADNPFONA.UsePreparationRoomConfig:
		{
			fFEFCPKIPME = dKNLBJLDEBP.CHENDFHAIIL;
			for (int k = 0; k < DKNLBJLDEBP.LNBMLOJGDML; k++)
			{
				if (fFEFCPKIPME.DKDMEJBBMDG.Count > k)
				{
					ulong item = fFEFCPKIPME.DKDMEJBBMDG[k];
					if (AFICHHMMDCI.Contains(item))
					{
						fFEFCPKIPME.DKDMEJBBMDG[k] = 0uL;
					}
				}
			}
			break;
		}
		case MJEADNPFONA.Default:
			fFEFCPKIPME = dKNLBJLDEBP.OFCLEJCCKEG();
			break;
		case MJEADNPFONA.Dont:
			fFEFCPKIPME = dKNLBJLDEBP.OFCLEJCCKEG();
			break;
		default:
			fFEFCPKIPME = dKNLBJLDEBP.OFCLEJCCKEG();
			ICGIBJMKKJL.HCACLDKOOCC($"预期外的填充方式，注意增加对应处理case, type:{PNNOCHJACDB}.");
			break;
		}
		DKNLBJLDEBP = new DKNLBJLDEBP(GLMHFKJLMDP, fFEFCPKIPME, KNJLNGCKBCJ);
	}

	private void DBOBPABEMKL(IList<ulong> FGJIMDMJBCA)
	{
		CPODEKNMDLN.Clear();
		if (FGJIMDMJBCA != null && FGJIMDMJBCA.Count > 0)
		{
			CPODEKNMDLN.AddRange(FGJIMDMJBCA);
		}
		uint num = IJNGNNBCAON.FHLGKOHFGIG(OMPKIALFHKL);
		if (CPODEKNMDLN.Count < num)
		{
			ICGIBJMKKJL.HCACLDKOOCC("共键数量对不上配置需要数, gunId:{0}, 当前数量:{1}, 需要数量:{2}", OMPKIALFHKL, CPODEKNMDLN.Count, num);
			while (CPODEKNMDLN.Count < num)
			{
				CPODEKNMDLN.Add(0uL);
			}
		}
	}

	public static bool NJFIHJMDGBJ(JABKANNGELA HDKMDADIIDE)
	{
		DKNLBJLDEBP dKNLBJLDEBP = Singleton<LIKELBFEHGG>.Instance.HGCNENCPLCE(HDKMDADIIDE.OMPKIALFHKL);
		if (dKNLBJLDEBP == null && HDKMDADIIDE.DKNLBJLDEBP == null)
		{
			return false;
		}
		if (dKNLBJLDEBP == null || HDKMDADIIDE.DKNLBJLDEBP == null)
		{
			return false;
		}
		if (!HDKMDADIIDE.DKNLBJLDEBP.FMKFMEAFALO.Equals(dKNLBJLDEBP.FMKFMEAFALO))
		{
			return true;
		}
		for (int i = 0; i < DKNLBJLDEBP.LNBMLOJGDML; i++)
		{
			ulong num = HDKMDADIIDE.DKNLBJLDEBP.CGNPHDNDJIN(i);
			ulong num2 = dKNLBJLDEBP.CGNPHDNDJIN(i);
			if (num != num2)
			{
				return true;
			}
		}
		return false;
	}

	public void JLMICOGNMBA(KFGOOGHEJPJ HHONABPMPEP)
	{
		ulong dNKINNAGKKE = HHONABPMPEP.DNKINNAGKKE;
		switch (HHONABPMPEP.NLCEOGLCJCH)
		{
		case AJCHKNJEDDO.Mod:
		{
			for (int j = 0; j < MGKEDNOCNOO.Count; j++)
			{
				if (MGKEDNOCNOO.get_Item(j) == dNKINNAGKKE)
				{
					MGKEDNOCNOO.set_Item(j, 0uL);
					break;
				}
			}
			break;
		}
		case AJCHKNJEDDO.PublicTalent:
		{
			for (int k = 0; k < CPODEKNMDLN.Count; k++)
			{
				if (CPODEKNMDLN.get_Item(k) == dNKINNAGKKE)
				{
					CPODEKNMDLN.set_Item(k, 0uL);
					break;
				}
			}
			break;
		}
		case AJCHKNJEDDO.LoveTalent:
		{
			for (int i = 0; i < FNHBKLEJJNA.Count; i++)
			{
				if (FNHBKLEJJNA.get_Item(i) == dNKINNAGKKE)
				{
					FNHBKLEJJNA.set_Item(i, 0uL);
					break;
				}
			}
			break;
		}
		case AJCHKNJEDDO.Weapon:
			PPPBHNNFAHA = 0uL;
			MGKEDNOCNOO.Clear();
			break;
		}
	}

	public void LDIAICKGAKC(uint EOJEPMCEHJF)
	{
		GKFKBKOLDIF = EOJEPMCEHJF;
	}

	public static JABKANNGELA CFNAOEAFCEB(JABKANNGELA FAGMGGJEEDO, NDHMMAOAIGH KFJMFBHKGFD)
	{
		JABKANNGELA jABKANNGELA = new JABKANNGELA();
		jABKANNGELA.JGHOMMNALCB = FAGMGGJEEDO.JGHOMMNALCB;
		jABKANNGELA.FEMLALMNGBI.AddRange(FAGMGGJEEDO.FEMLALMNGBI);
		jABKANNGELA.CPODEKNMDLN.AddRange(FAGMGGJEEDO.CPODEKNMDLN);
		jABKANNGELA.FNHBKLEJJNA.AddRange(FAGMGGJEEDO.FNHBKLEJJNA);
		jABKANNGELA.KJBPEPEKGFL.AddRange(FAGMGGJEEDO.KJBPEPEKGFL);
		jABKANNGELA.OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
		jABKANNGELA.PPPBHNNFAHA = FAGMGGJEEDO.PPPBHNNFAHA;
		jABKANNGELA.MGKEDNOCNOO.AddRange(FAGMGGJEEDO.MGKEDNOCNOO);
		if (FAGMGGJEEDO.DKNLBJLDEBP != null)
		{
			jABKANNGELA.DKNLBJLDEBP = DKNLBJLDEBP.CFNAOEAFCEB(FAGMGGJEEDO.DKNLBJLDEBP, KFJMFBHKGFD);
		}
		jABKANNGELA.GCIOIBPMONH = FAGMGGJEEDO.GCIOIBPMONH?.Clone() ?? null;
		return jABKANNGELA;
	}

	public bool NALLPABDDOL(ulong EGKGCKCLHHJ, out uint GLMHFKJLMDP)
	{
		GLMHFKJLMDP = OMPKIALFHKL;
		if (EGKGCKCLHHJ == 0L)
		{
			return false;
		}
		return FNHBKLEJJNA.Contains(EGKGCKCLHHJ);
	}

	public void HPPAFMDLCNE(JABKANNGELA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO.OMPKIALFHKL != OMPKIALFHKL)
		{
			ICGIBJMKKJL.HCACLDKOOCC("使用了其他id的人形数据来填充，可能会有数据不对问题, 当前人形id:{0}, 数据来源人形Id:{1}", OMPKIALFHKL, FAGMGGJEEDO.OMPKIALFHKL);
		}
		PFLFKMFFHJP(FAGMGGJEEDO.PPPBHNNFAHA, FAGMGGJEEDO.MGKEDNOCNOO);
		DAJPHFCHBAA(FAGMGGJEEDO.FEMLALMNGBI, FAGMGGJEEDO.KJBPEPEKGFL, FAGMGGJEEDO.FNHBKLEJJNA, FAGMGGJEEDO.CPODEKNMDLN);
		NCCLKIHCLEC(FAGMGGJEEDO.GCIOIBPMONH?.Clone());
	}

	public void HAJGKHAEIEF(IList<uint> CDPBPDHCNGH, IList<uint> BHOPKDLGAGF)
	{
		NHCGLEBPFNB(CDPBPDHCNGH);
		NCNMBILMDJL(BHOPKDLGAGF);
	}

	public bool ICEOKLECKJD()
	{
		uint num = OMPKIALFHKL;
		CCLIEPEBJPB cCLIEPEBJPB = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num).GOOJKACKHMK;
		if (cCLIEPEBJPB.IHCHOJFOAAJ != PPPBHNNFAHA)
		{
			return false;
		}
		RepeatedField<PBFKEBDAPEC.MEEAHAPGCOC.AEONHCKOBJB> repeatedField = cCLIEPEBJPB.LNFLJEKNLOI.PPBLDKLONID;
		if (repeatedField.Count != MGKEDNOCNOO.Count)
		{
			return false;
		}
		for (int i = 0; i < repeatedField.Count; i++)
		{
			PBFKEBDAPEC.MEEAHAPGCOC.AEONHCKOBJB aEONHCKOBJB = repeatedField[i];
			ulong num2 = MGKEDNOCNOO.get_Item(i);
			if (aEONHCKOBJB.BJHIGAPDGBP != num2)
			{
				return false;
			}
		}
		return true;
	}

	public void KALCOEDPCFN(ulong EGKGCKCLHHJ)
	{
		for (int i = 0; i < CPODEKNMDLN.Count; i++)
		{
			if (CPODEKNMDLN.get_Item(i) == EGKGCKCLHHJ)
			{
				CPODEKNMDLN.set_Item(i, 0uL);
			}
		}
	}

	public void DKGMHKOJAGD(ref List<ulong> HPJMJKDONMC, ref List<ulong> CDILNMPJJBJ, ref List<ulong> ENMHMOCIMCF, ref List<ulong> KCCJCMIPGEA, ref List<ulong> CHCMOOCHJJC)
	{
		foreach (ulong item in CPODEKNMDLN)
		{
			if (item != 0L)
			{
				HPJMJKDONMC.Add(item);
			}
		}
		foreach (ulong item2 in FNHBKLEJJNA)
		{
			if (item2 != 0L)
			{
				CDILNMPJJBJ.Add(item2);
			}
		}
		if (PPPBHNNFAHA != 0L)
		{
			ENMHMOCIMCF.Add(PPPBHNNFAHA);
		}
		foreach (ulong item3 in MGKEDNOCNOO)
		{
			if (item3 != 0L)
			{
				KCCJCMIPGEA.Add(item3);
			}
		}
		if (DKNLBJLDEBP == null)
		{
			return;
		}
		for (int i = 0; i < DKNLBJLDEBP.LNBMLOJGDML; i++)
		{
			ulong num = DKNLBJLDEBP.CGNPHDNDJIN(i);
			if (num != 0L)
			{
				CHCMOOCHJJC.Add(num);
			}
		}
	}

	public void BOKBCDPJFLL(bool CFHOEEMHMPB)
	{
		MKBACBHADCP = CFHOEEMHMPB;
	}

	public bool EPDLPHEFOIC(uint EGKGCKCLHHJ)
	{
		if (EGKGCKCLHHJ == 0)
		{
			return false;
		}
		return KJBPEPEKGFL.Contains(EGKGCKCLHHJ);
	}

	public void CEEJCFHNEHJ(FFEFCPKIPME PMGFDNOICDB, NDHMMAOAIGH KNJLNGCKBCJ)
	{
		if (PMGFDNOICDB != null && PMGFDNOICDB.FMKFMEAFALO != 0)
		{
			DKNLBJLDEBP dKNLBJLDEBP = Singleton<LIKELBFEHGG>.Instance.HGCNENCPLCE(OMPKIALFHKL);
			if (dKNLBJLDEBP != null)
			{
				PMGFDNOICDB.CMPPNBJHLLP = dKNLBJLDEBP.PMIPILNEJPJ;
				DKNLBJLDEBP = new DKNLBJLDEBP(OMPKIALFHKL, PMGFDNOICDB, KNJLNGCKBCJ);
			}
		}
	}

	private void NCNMBILMDJL(IList<uint> FGJIMDMJBCA)
	{
		KJBPEPEKGFL.Clear();
		if (FGJIMDMJBCA != null && FGJIMDMJBCA.Count > 0)
		{
			KJBPEPEKGFL.AddRange(FGJIMDMJBCA);
		}
		uint num = IJNGNNBCAON.CJIPPFFLPJI(OMPKIALFHKL);
		if (KJBPEPEKGFL.Count < num)
		{
			while (KJBPEPEKGFL.Count < num)
			{
				KJBPEPEKGFL.Add(0u);
			}
		}
	}

	private void NHCGLEBPFNB(IList<uint> FGJIMDMJBCA)
	{
		FEMLALMNGBI.Clear();
		if (FGJIMDMJBCA != null && FGJIMDMJBCA.Count > 0)
		{
			FEMLALMNGBI.AddRange(FGJIMDMJBCA);
		}
		uint num = IJNGNNBCAON.DNALLICIIMN(OMPKIALFHKL);
		if (FEMLALMNGBI.Count < num)
		{
			ICGIBJMKKJL.HCACLDKOOCC("固键数量对不上配置需要数, gunId:{0}, 当前数量:{1}, 需要数量:{2}", OMPKIALFHKL, FEMLALMNGBI.Count, num);
			while (FEMLALMNGBI.Count < num)
			{
				FEMLALMNGBI.Add(0u);
			}
		}
	}

	public bool NAFHLCKEDAB(ulong ILELHFFFAEP, out uint GLMHFKJLMDP)
	{
		GLMHFKJLMDP = OMPKIALFHKL;
		if (ILELHFFFAEP == 0L)
		{
			return false;
		}
		return MGKEDNOCNOO.Contains(ILELHFFFAEP);
	}

	public void DAJPHFCHBAA(IList<uint> CDPBPDHCNGH, IList<uint> BHOPKDLGAGF, IList<ulong> HPCCOIIALDI, IList<ulong> JGJJJMPIOOE)
	{
		NHCGLEBPFNB(CDPBPDHCNGH);
		NCNMBILMDJL(BHOPKDLGAGF);
		IIOELOGOPGD(HPCCOIIALDI);
		DBOBPABEMKL(JGJJJMPIOOE);
	}

	private static bool GMCEPBGNDFK(JABKANNGELA MDANKFBCFDK, JABKANNGELA KOKKONFAHHP)
	{
		if (MDANKFBCFDK.DKNLBJLDEBP == null && KOKKONFAHHP.DKNLBJLDEBP == null)
		{
			return false;
		}
		if (MDANKFBCFDK.DKNLBJLDEBP == null || KOKKONFAHHP.DKNLBJLDEBP == null)
		{
			return true;
		}
		DKNLBJLDEBP dKNLBJLDEBP = MDANKFBCFDK.DKNLBJLDEBP;
		DKNLBJLDEBP dKNLBJLDEBP2 = KOKKONFAHHP.DKNLBJLDEBP;
		if (!dKNLBJLDEBP.FMKFMEAFALO.Equals(dKNLBJLDEBP2.FMKFMEAFALO))
		{
			return true;
		}
		for (int i = 0; i < DKNLBJLDEBP.LNBMLOJGDML; i++)
		{
			ulong num = dKNLBJLDEBP.CGNPHDNDJIN(i);
			ulong num2 = dKNLBJLDEBP2.CGNPHDNDJIN(i);
			if (num != num2)
			{
				return true;
			}
		}
		return false;
	}

	private void IIOELOGOPGD(IList<ulong> FGJIMDMJBCA)
	{
		FNHBKLEJJNA.Clear();
		if (FGJIMDMJBCA != null && FGJIMDMJBCA.Count > 0)
		{
			FNHBKLEJJNA.AddRange(FGJIMDMJBCA);
		}
		uint num = IJNGNNBCAON.DBNMCIINBBO(OMPKIALFHKL);
		if (FNHBKLEJJNA.Count < num)
		{
			while (FNHBKLEJJNA.Count < num)
			{
				FNHBKLEJJNA.Add(0uL);
			}
		}
	}

	public bool FMNMBEOGKJD(NDHMMAOAIGH KNJLNGCKBCJ)
	{
		DKNLBJLDEBP dKNLBJLDEBP = Singleton<LIKELBFEHGG>.Instance.HGCNENCPLCE(OMPKIALFHKL);
		if (dKNLBJLDEBP == null)
		{
			return false;
		}
		for (int i = 0; i < DKNLBJLDEBP.LNBMLOJGDML; i++)
		{
			ulong iHCHOJFOAAJ = dKNLBJLDEBP.CGNPHDNDJIN(i);
			FKLGDKPLALF fKLGDKPLALF = KNJLNGCKBCJ.NNCKKPJHFAB(iHCHOJFOAAJ);
			if (fKLGDKPLALF != null && fKLGDKPLALF.AAFADPIBLFO != 0 && fKLGDKPLALF.AAFADPIBLFO != OMPKIALFHKL)
			{
				return true;
			}
		}
		return false;
	}

	public bool PMMEIIOEJNC(ulong EGKGCKCLHHJ, out uint GLMHFKJLMDP)
	{
		GLMHFKJLMDP = OMPKIALFHKL;
		if (EGKGCKCLHHJ == 0L)
		{
			return false;
		}
		return CPODEKNMDLN.Contains(EGKGCKCLHHJ);
	}

	public bool GPCNMEFBLNH()
	{
		return !NJFIHJMDGBJ(this);
	}

	public void NCCLKIHCLEC(IICHMKNFKGC PCPAPAOAAMH)
	{
		GCIOIBPMONH = PCPAPAOAAMH ?? MGBILBPFPJF.JGPMMKLIEBK();
	}

	public void HPPAFMDLCNE(uint GLMHFKJLMDP, IList<uint> CDPBPDHCNGH, IList<uint> BHOPKDLGAGF, IList<ulong> HPCCOIIALDI, IList<ulong> JGJJJMPIOOE)
	{
		OMPKIALFHKL = GLMHFKJLMDP;
		NHCGLEBPFNB(CDPBPDHCNGH);
		NCNMBILMDJL(BHOPKDLGAGF);
		DBOBPABEMKL(JGJJJMPIOOE);
		IIOELOGOPGD(HPCCOIIALDI);
	}

	public bool LBOMDBEGOED(NDHMMAOAIGH KNJLNGCKBCJ, NDHMMAOAIGH KOBJLHPCGAJ)
	{
		DKNLBJLDEBP dKNLBJLDEBP = KOBJLHPCGAJ.HGCNENCPLCE(OMPKIALFHKL);
		if (dKNLBJLDEBP == null)
		{
			return false;
		}
		for (int i = 0; i < DKNLBJLDEBP.LNBMLOJGDML; i++)
		{
			ulong iHCHOJFOAAJ = dKNLBJLDEBP.CGNPHDNDJIN(i);
			FKLGDKPLALF fKLGDKPLALF = KNJLNGCKBCJ.NNCKKPJHFAB(iHCHOJFOAAJ);
			if (fKLGDKPLALF != null && fKLGDKPLALF.AAFADPIBLFO != 0 && fKLGDKPLALF.AAFADPIBLFO != OMPKIALFHKL)
			{
				return true;
			}
		}
		return false;
	}

	public void KNGJGKOHOAJ(int JFDBEBMJNEE, ONBLJMJKPGA DJACMPGIJKD, NDHMMAOAIGH GBBGJIHLGHK)
	{
		NIJCKENBIHJ();
		ILDOJOJCLAJ(JFDBEBMJNEE);
		HPPAFMDLCNE(DJACMPGIJKD.OMPKIALFHKL, DJACMPGIJKD.IPBAKPFEIOL, DJACMPGIJKD.FMJKKLNJBLA, DJACMPGIJKD.LMKMLHHMKJL, DJACMPGIJKD.MICIAEFKDCO);
		NCCLKIHCLEC(DJACMPGIJKD.GCIOIBPMONH);
		PFLFKMFFHJP(DJACMPGIJKD.HOHEFNPLCLH, DJACMPGIJKD.PPBLDKLONID);
		LDIAICKGAKC(GBBGJIHLGHK.GKFKBKOLDIF);
		CEEJCFHNEHJ(DJACMPGIJKD.EOGBFAENNOG, GBBGJIHLGHK);
	}
}
