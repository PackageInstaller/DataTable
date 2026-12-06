using System;
using System.Collections.Generic;

[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
internal sealed class PAHBFDAMEIH : NDNCLKONPHL, AGJJAJMOEEO, ADBLGNPIBCJ
{
	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	public List<EGIAOLOPOLM> DIKIAIPKKEG = new List<EGIAOLOPOLM>();

	[AKKEFECJKHH]
	public Dictionary<int, MPPHCKGIHCF> GNCIIBBOCBA = new Dictionary<int, MPPHCKGIHCF>();

	public List<GNAFDEDJGMD> GLEFHDBFFHF = new List<GNAFDEDJGMD>();

	public List<int> BNEMNJIFGGJ;

	public bool BIOGELCGAHA(ulong PAPJDGEPNMB, List<int> JPFCMHEDDEJ, bool HDGIKJHENAL = true)
	{
		return GMIMGFEMEOL(PAPJDGEPNMB, JPFCMHEDDEJ, HDGIKJHENAL);
	}

	public bool OLILIGJMHDM(int JDIOPLGDMBD, ref int FCILLNLJEMA)
	{
		FCILLNLJEMA = -1;
		EAEGOBPPEJE eAEGOBPPEJE = LKPKEOCIFAI.OOPEALBMGJO(JDIOPLGDMBD);
		if (eAEGOBPPEJE == null)
		{
			return false;
		}
		if (eAEGOBPPEJE.OOKNFKBILLD == 0)
		{
			return true;
		}
		MPPHCKGIHCF mPPHCKGIHCF = OJBOKJAHINN((int)eAEGOBPPEJE.OOKNFKBILLD);
		if (mPPHCKGIHCF == null)
		{
			return true;
		}
		int num = 0;
		int[] hFEFEINFMKI = mPPHCKGIHCF.HFEFEINFMKI;
		foreach (int cDIDIODFJPD in hFEFEINFMKI)
		{
			EGIAOLOPOLM eGIAOLOPOLM = DGMNJDMNPKG(cDIDIODFJPD);
			if (eGIAOLOPOLM != null)
			{
				num += eGIAOLOPOLM.NGPABPFGPOL;
			}
		}
		if (num <= mPPHCKGIHCF.CIHOAIMEOJO)
		{
			FCILLNLJEMA = mPPHCKGIHCF.CIHOAIMEOJO - num;
			return true;
		}
		return false;
	}

	public void NONJLMHBFPP(EGIAOLOPOLM[] AKOMKDPNCMD)
	{
		if (AKOMKDPNCMD == null)
		{
			return;
		}
		Array.Clear(AKOMKDPNCMD, 0, AKOMKDPNCMD.Length);
		int count = DIKIAIPKKEG.Count;
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			if (!DIKIAIPKKEG.get_Item(i).LADOMFNPHAO)
			{
				AKOMKDPNCMD[num++] = DIKIAIPKKEG.get_Item(i);
			}
		}
	}

	public NMNCKHDAALE NDEELIGCDFE(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new NMNCKHDAALE
		{
			NDLNINNCHLP = JFIALBFINIP(MLJAAIOBKGA),
			DIKIAIPKKEG = MLJAAIOBKGA.JFMHLCOKBOA(DIKIAIPKKEG),
			GLEFHDBFFHF = MLJAAIOBKGA.JFMHLCOKBOA(GLEFHDBFFHF),
			BNEMNJIFGGJ = MLJAAIOBKGA.JFMHLCOKBOA(BNEMNJIFGGJ)
		};
	}

	public void AMKGLIAHAGF(int NBCFIFBPFAE, IList<EGIAOLOPOLM> CDEDFNDDOHP)
	{
		if (CDEDFNDDOHP == null)
		{
			return;
		}
		CDEDFNDDOHP.Clear();
		GIGKDGKFFGO dataById = LKPKEOCIFAI.BODALEFFIFJ.GetDataById(NBCFIFBPFAE);
		if (dataById == null)
		{
			return;
		}
		foreach (EGIAOLOPOLM item in DIKIAIPKKEG)
		{
			if (!item.LADOMFNPHAO && dataById.HHKEJPOJIOE.Contains(item.OOFNHKBPKHK.BJHIGAPDGBP))
			{
				CDEDFNDDOHP.Add(item);
			}
		}
	}

	public EGIAOLOPOLM DGMNJDMNPKG(int CDIDIODFJPD, bool NFBPHAPAJJK = false)
	{
		if (!ELGKOHNMLAJ(CDIDIODFJPD, out var OCHPJOOGPJG, NFBPHAPAJJK))
		{
			return null;
		}
		return OCHPJOOGPJG;
	}

	public bool ELGKOHNMLAJ(int JDIOPLGDMBD, out EGIAOLOPOLM OCHPJOOGPJG, bool NFBPHAPAJJK = false)
	{
		foreach (EGIAOLOPOLM item in DIKIAIPKKEG)
		{
			if (JDIOPLGDMBD == item.MCECGOJNAPA && (!item.LADOMFNPHAO | NFBPHAPAJJK))
			{
				OCHPJOOGPJG = item;
				return true;
			}
		}
		OCHPJOOGPJG = null;
		return false;
	}

	public override void GCOIBHGFMOC()
	{
		if (DIKIAIPKKEG.Count > 0)
		{
			foreach (EGIAOLOPOLM item in DIKIAIPKKEG)
			{
				item.NIJCKENBIHJ();
			}
			DIKIAIPKKEG.Clear();
			DIKIAIPKKEG = null;
		}
		GNCIIBBOCBA?.Clear();
		GNCIIBBOCBA = null;
		foreach (GNAFDEDJGMD item2 in GLEFHDBFFHF)
		{
			item2.Clear();
		}
		GLEFHDBFFHF.Clear();
		GLEFHDBFFHF = null;
		BNEMNJIFGGJ = null;
		base.GCOIBHGFMOC();
	}

	public new void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<NMNCKHDAALE>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	public void NONJLMHBFPP(IList<EGIAOLOPOLM> AKOMKDPNCMD)
	{
		if (AKOMKDPNCMD == null)
		{
			return;
		}
		AKOMKDPNCMD.Clear();
		int count = DIKIAIPKKEG.Count;
		for (int i = 0; i < count; i++)
		{
			if (!DIKIAIPKKEG.get_Item(i).LADOMFNPHAO)
			{
				AKOMKDPNCMD.Add(DIKIAIPKKEG.get_Item(i));
			}
		}
	}

	public MPPHCKGIHCF OJBOKJAHINN(int DONIJOKCEHD)
	{
		if (!GNCIIBBOCBA.TryGetValue(DONIJOKCEHD, out var value))
		{
			value = CNCNIMPHOAM.OJBOKJAHINN(DHLGBHIAGFO.JEMNLBHCIAK.IDHPIPJFOED.DNBBMBFIJIP(PNLNNEAOHFK), (uint)DONIJOKCEHD);
			if (value != null)
			{
				GNCIIBBOCBA.Add(DONIJOKCEHD, value);
			}
		}
		return value;
	}

	public void AMKGLIAHAGF(int NBCFIFBPFAE, IList<int> CDEDFNDDOHP)
	{
		if (CDEDFNDDOHP == null)
		{
			return;
		}
		CDEDFNDDOHP.Clear();
		GIGKDGKFFGO dataById = LKPKEOCIFAI.BODALEFFIFJ.GetDataById(NBCFIFBPFAE);
		if (dataById == null)
		{
			return;
		}
		foreach (EGIAOLOPOLM item in DIKIAIPKKEG)
		{
			if (!item.LADOMFNPHAO && dataById.HHKEJPOJIOE.Contains(item.OOFNHKBPKHK.BJHIGAPDGBP))
			{
				CDEDFNDDOHP.Add(item.MCECGOJNAPA);
			}
		}
	}

	public bool OFNNLILPOMB(int NNMDCBMDMAA)
	{
		if (NNMDCBMDMAA <= 0 || DIKIAIPKKEG == null)
		{
			return false;
		}
		foreach (EGIAOLOPOLM item in DIKIAIPKKEG)
		{
			if (!item.LADOMFNPHAO && !item.OFEIFPEDEIF && item.OJLKEMGFGFI && item.OOFNHKBPKHK.LFLCNMLKKPG == NNMDCBMDMAA)
			{
				return true;
			}
		}
		return false;
	}

	public new void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		base.APPDBDPPKNO(HNHBCCDGDDP);
		HNHBCCDGDDP.CNCPCIANMPM<List<EGIAOLOPOLM>, EGIAOLOPOLM>(DIKIAIPKKEG);
		DIKIAIPKKEG = null;
		HNHBCCDGDDP.CNCPCIANMPM<List<GNAFDEDJGMD>, GNAFDEDJGMD>(GLEFHDBFFHF);
		GLEFHDBFFHF = null;
		HNHBCCDGDDP.CNCPCIANMPM<List<int>, int>(BNEMNJIFGGJ);
		BNEMNJIFGGJ = null;
	}

	public EGIAOLOPOLM EIDCAPBGLCH()
	{
		foreach (EGIAOLOPOLM item in DIKIAIPKKEG)
		{
			if (!item.LADOMFNPHAO && item.OOFNHKBPKHK.INGIJDFEDDP != 0)
			{
				return item;
			}
		}
		return null;
	}

	public EGIAOLOPOLM JGJMGNBELNP(int DONIJOKCEHD)
	{
		foreach (EGIAOLOPOLM item in DIKIAIPKKEG)
		{
			if (!item.LADOMFNPHAO && item.NIGNAOPNOIE == DONIJOKCEHD)
			{
				return item;
			}
		}
		return null;
	}

	public int PHKIEKKCLAM()
	{
		int num = 0;
		foreach (EGIAOLOPOLM item in DIKIAIPKKEG)
		{
			if (!item.LADOMFNPHAO)
			{
				num |= item.KPKEHGGODDO();
				if ((item.OOFNHKBPKHK.ICHCBOKGKHF & 0x8000) != 0)
				{
					break;
				}
			}
		}
		return num;
	}

	public override void Clear()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public bool OCLCEHELBIM(ulong PAPJDGEPNMB, List<EGIAOLOPOLM> FAANOPPGIOB, bool HDGIKJHENAL = true)
	{
		if (PAPJDGEPNMB == 0L || FAANOPPGIOB == null)
		{
			return false;
		}
		FAANOPPGIOB.Clear();
		foreach (EGIAOLOPOLM item in DIKIAIPKKEG)
		{
			if (!item.LADOMFNPHAO && (HDGIKJHENAL ? ((item.OOFNHKBPKHK.NFFKJPBFJEF & PAPJDGEPNMB) == PAPJDGEPNMB) : ((item.OOFNHKBPKHK.NFFKJPBFJEF & PAPJDGEPNMB) != 0)))
			{
				FAANOPPGIOB.Add(item);
			}
		}
		return FAANOPPGIOB.Count > 0;
	}

	public bool GBDNIKNIJBD(int DONIJOKCEHD, List<int> JNPKKNPHAOK)
	{
		JNPKKNPHAOK.Clear();
		foreach (EGIAOLOPOLM item in DIKIAIPKKEG)
		{
			if (!item.LADOMFNPHAO && item.OOFNHKBPKHK.EFGJAIHBMAI == DONIJOKCEHD)
			{
				JNPKKNPHAOK.Add(item.MCECGOJNAPA);
			}
		}
		return JNPKKNPHAOK.Count > 0;
	}

	public bool GMIMGFEMEOL(ulong PAPJDGEPNMB, List<int> FAANOPPGIOB, bool HDGIKJHENAL = true)
	{
		if (PAPJDGEPNMB == 0L || FAANOPPGIOB == null)
		{
			return false;
		}
		FAANOPPGIOB.Clear();
		foreach (EGIAOLOPOLM item in DIKIAIPKKEG)
		{
			if (!item.LADOMFNPHAO && (HDGIKJHENAL ? ((item.OOFNHKBPKHK.NFFKJPBFJEF & PAPJDGEPNMB) == PAPJDGEPNMB) : ((item.OOFNHKBPKHK.NFFKJPBFJEF & PAPJDGEPNMB) != 0)))
			{
				FAANOPPGIOB.Add(item.MCECGOJNAPA);
			}
		}
		return FAANOPPGIOB.Count > 0;
	}

	public new void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, NDEELIGCDFE(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	public void OCAOPKCGNDF(int JDIOPLGDMBD)
	{
		BNEMNJIFGGJ?.Remove(JDIOPLGDMBD);
	}

	public void LLKMDLBHLIO(int JDIOPLGDMBD)
	{
		for (int i = 0; i < DIKIAIPKKEG.Count; i++)
		{
			if (DIKIAIPKKEG.get_Item(i).MCECGOJNAPA == JDIOPLGDMBD)
			{
				DIKIAIPKKEG.RemoveAt(i);
				break;
			}
		}
	}

	public void HKJGGFADJJO(int JDIOPLGDMBD)
	{
		if (BNEMNJIFGGJ == null)
		{
			BNEMNJIFGGJ = new List<int>();
		}
		if (!BNEMNJIFGGJ.Contains(JDIOPLGDMBD))
		{
			BNEMNJIFGGJ.Add(JDIOPLGDMBD);
		}
	}

	public bool GBBEGEEJPOA(int JDIOPLGDMBD)
	{
		EGIAOLOPOLM OCHPJOOGPJG;
		return ELGKOHNMLAJ(JDIOPLGDMBD, out OCHPJOOGPJG);
	}

	protected void KDDHKNKGMEJ(in NMNCKHDAALE HFFEHLACMNP, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(in HFFEHLACMNP.NDLNINNCHLP, MLJAAIOBKGA);
		List<EGIAOLOPOLM> dIKIAIPKKEG = MLJAAIOBKGA.HMAHCAJJIFG<List<EGIAOLOPOLM>, EGIAOLOPOLM>(HFFEHLACMNP.DIKIAIPKKEG);
		DIKIAIPKKEG = dIKIAIPKKEG;
		List<GNAFDEDJGMD> gLEFHDBFFHF = MLJAAIOBKGA.HMAHCAJJIFG<List<GNAFDEDJGMD>, GNAFDEDJGMD>(HFFEHLACMNP.GLEFHDBFFHF);
		GLEFHDBFFHF = gLEFHDBFFHF;
		List<int> bNEMNJIFGGJ = MLJAAIOBKGA.HMAHCAJJIFG<List<int>, int>(HFFEHLACMNP.BNEMNJIFGGJ);
		BNEMNJIFGGJ = bNEMNJIFGGJ;
	}

	public bool BBBJNMAABCJ(int DONIJOKCEHD, out EGIAOLOPOLM JHHCFGNIIHO)
	{
		foreach (EGIAOLOPOLM item in DIKIAIPKKEG)
		{
			if (!item.LADOMFNPHAO && item.NIGNAOPNOIE == DONIJOKCEHD)
			{
				JHHCFGNIIHO = item;
				return true;
			}
		}
		JHHCFGNIIHO = null;
		return false;
	}
}
