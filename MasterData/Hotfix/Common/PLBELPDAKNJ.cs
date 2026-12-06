using System.Collections.Generic;

public class PLBELPDAKNJ : OCLKAEDMMAH, CCNHLBBPHCM, AGJJAJMOEEO, ADBLGNPIBCJ
{
	private static global::CBJBMMNFNCJ<List<uint>> LMMGMMFEAJI = new global::CBJBMMNFNCJ<List<uint>>(8);

	private JJDDFACEDFC HHDKPEHCMHC;

	private Dictionary<NPPFGNCNFMM, List<uint>> KBKMIEBNOPK;

	private Dictionary<uint, NPPFGNCNFMM> JDJHNCIEIGO;

	private MHGNBDFBDCB EHCJMCFKFKF;

	private int OJMMNBKHOOP;

	public int IAFJDOGNNLM => OJMMNBKHOOP;

	public virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		HHDKPEHCMHC = null;
		HNHBCCDGDDP.POKFADCPIHE<Dictionary<NPPFGNCNFMM, List<uint>>, NPPFGNCNFMM, List<uint>>(KBKMIEBNOPK);
		KBKMIEBNOPK = null;
		HNHBCCDGDDP.POKFADCPIHE<Dictionary<uint, NPPFGNCNFMM>, uint, NPPFGNCNFMM>(JDJHNCIEIGO);
		JDJHNCIEIGO = null;
		EHCJMCFKFKF = null;
		OJMMNBKHOOP = 0;
	}

	public bool FNKMEAABNDJ(uint HOHKFNFOLMA, out NPPFGNCNFMM EAFOJNMLPIC)
	{
		return JDJHNCIEIGO.TryGetValue(HOHKFNFOLMA, out EAFOJNMLPIC);
	}

	public void NIJCKENBIHJ()
	{
		foreach (KeyValuePair<NPPFGNCNFMM, List<uint>> item in KBKMIEBNOPK)
		{
			global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(item.Value);
		}
		KBKMIEBNOPK.Clear();
		JDJHNCIEIGO.Clear();
		OJMMNBKHOOP++;
	}

	private void CJNJHJCNECK()
	{
		JDJHNCIEIGO.Clear();
		foreach (KeyValuePair<NPPFGNCNFMM, List<uint>> item in KBKMIEBNOPK)
		{
			if (!item.Key.HOPILGHBKGC())
			{
				continue;
			}
			foreach (uint item2 in item.Value)
			{
				if (JDJHNCIEIGO.ContainsKey(item2))
				{
					if (JDJHNCIEIGO.get_Item(item2).NLCEOGLCJCH != FEEBKCEFLHH.eBodyPart || item.Key.NLCEOGLCJCH != FEEBKCEFLHH.eMultiPartRole)
					{
						JDJHNCIEIGO.set_Item(item2, item.Key);
					}
				}
				else
				{
					JDJHNCIEIGO.Add(item2, item.Key);
				}
			}
		}
	}

	public virtual void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, AEIKPGOKMEG(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	protected void KDDHKNKGMEJ(in OKBEIFHAMBG HJKOGMNPIOM, EEOOCJKKFLF MLJAAIOBKGA)
	{
		HHDKPEHCMHC = MLJAAIOBKGA.DIIELFEDCEA<JJDDFACEDFC>(HJKOGMNPIOM.HHDKPEHCMHC);
		Dictionary<NPPFGNCNFMM, OGLGGHCHOLG> dictionary = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<NPPFGNCNFMM, OGLGGHCHOLG>, NPPFGNCNFMM, OGLGGHCHOLG>(HJKOGMNPIOM.KBKMIEBNOPK, DNHLBKCLKLM: true);
		Dictionary<NPPFGNCNFMM, List<uint>> dictionary2 = null;
		if (dictionary != null)
		{
			dictionary2 = new Dictionary<NPPFGNCNFMM, List<uint>>();
			foreach (KeyValuePair<NPPFGNCNFMM, OGLGGHCHOLG> item in dictionary)
			{
				List<uint> value = MLJAAIOBKGA.HMAHCAJJIFG<List<uint>, uint>(item.Value);
				dictionary2.Add(item.Key, value);
			}
		}
		KBKMIEBNOPK = dictionary2;
		Dictionary<uint, NPPFGNCNFMM> jDJHNCIEIGO = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<uint, NPPFGNCNFMM>, uint, NPPFGNCNFMM>(HJKOGMNPIOM.JDJHNCIEIGO);
		JDJHNCIEIGO = jDJHNCIEIGO;
		EHCJMCFKFKF = MLJAAIOBKGA.DIIELFEDCEA<MHGNBDFBDCB>(HJKOGMNPIOM.EHCJMCFKFKF);
		OJMMNBKHOOP = HJKOGMNPIOM.OJMMNBKHOOP;
	}

	public void GFFCNJHFDIE(NPPFGNCNFMM IOJPEFJHEJM, NCNLJOAEJGK FEJNILNCPEL, NCNLJOAEJGK BHPNAHLMIHE, uint MICLJJNHJEA)
	{
		List<uint> list = LMMGMMFEAJI.KIOMHMGBHLJ();
		OEOECJDKKGM.NLIHLIECCCH(BHPNAHLMIHE, MICLJJNHJEA, list);
		KBKMIEBNOPK.TryGetValue(IOJPEFJHEJM, out var value);
		HHDKPEHCMHC?.GFFCNJHFDIE(IOJPEFJHEJM, FEJNILNCPEL, value, BHPNAHLMIHE, list);
		JCKJLKCFCIC(IOJPEFJHEJM);
		KBKMIEBNOPK.Add(IOJPEFJHEJM, list);
		CJNJHJCNECK();
		OJMMNBKHOOP++;
	}

	public bool BEPLNHDONMN(uint FOOKPHHLEJB, bool FJHCEGBHBJM = false)
	{
		if (JDJHNCIEIGO.TryGetValue(FOOKPHHLEJB, out var value))
		{
			if (!FJHCEGBHBJM)
			{
				return !value.KHJNDMJFLDB;
			}
			return true;
		}
		return false;
	}

	public bool EKJDFKIAJEG(uint ADGAEJOCILH, uint DAEOFHFNLCE, long MGCHOMNCHKJ)
	{
		PJMCJFAEDFP pJMCJFAEDFP = EHCJMCFKFKF.ICELANLPIMM(ADGAEJOCILH);
		NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.EFNOKNLJFLE(ADGAEJOCILH);
		if (nCNLJOAEJGK == null)
		{
			return false;
		}
		uint num = DAEOFHFNLCE / 2;
		uint num2 = nCNLJOAEJGK.HMAFMFPMMAA;
		uint num3 = nCNLJOAEJGK.PDJKLHDPGMC;
		for (uint num4 = num2 - num; num4 <= num2 + num; num4++)
		{
			for (uint num5 = num3 - num; num5 <= num3 + num; num5++)
			{
				NCNLJOAEJGK nCNLJOAEJGK2 = pJMCJFAEDFP.KOABAJHAPNJ((ushort)num4, (ushort)num5);
				if (nCNLJOAEJGK2 != null && JDJHNCIEIGO.TryGetValue(nCNLJOAEJGK2.GPNEDNDNELJ, out var value) && (MGCHOMNCHKJ == 0L || value.GPNEDNDNELJ != MGCHOMNCHKJ))
				{
					return true;
				}
			}
		}
		return false;
	}

	public override string ToString()
	{
		string text = string.Empty;
		if (JDJHNCIEIGO == null)
		{
			return base.ToString();
		}
		foreach (KeyValuePair<uint, NPPFGNCNFMM> item in JDJHNCIEIGO)
		{
			text += $"occupy grid : {item.Key} occpuy role {item.Value.GPNEDNDNELJ}";
		}
		return text;
	}

	public bool LMGDJNALIML(uint ADGAEJOCILH, StageSide ECPLMNIMDGH, bool IBCCCKFAFJG = false)
	{
		if (JDJHNCIEIGO.TryGetValue(ADGAEJOCILH, out var value))
		{
			if (IBCCCKFAFJG)
			{
				return (ECPLMNIMDGH & value.HPMLIOLJFFH) != 0;
			}
			if (!value.KHJNDMJFLDB)
			{
				return (ECPLMNIMDGH & value.HPMLIOLJFFH) != 0;
			}
			return false;
		}
		return false;
	}

	public OKBEIFHAMBG AEIKPGOKMEG(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OKBEIFHAMBG result = new OKBEIFHAMBG
		{
			HHDKPEHCMHC = MLJAAIOBKGA.DCNPFJFDNCK(HHDKPEHCMHC),
			KBKMIEBNOPK = MLJAAIOBKGA.LCFLIKEAFNJ(KBKMIEBNOPK)
		};
		if (KBKMIEBNOPK != null)
		{
			foreach (KeyValuePair<NPPFGNCNFMM, List<uint>> item in KBKMIEBNOPK)
			{
				MLJAAIOBKGA.JFMHLCOKBOA(item.Value);
			}
		}
		result.JDJHNCIEIGO = MLJAAIOBKGA.LCFLIKEAFNJ(JDJHNCIEIGO);
		result.EHCJMCFKFKF = MLJAAIOBKGA.DCNPFJFDNCK(EHCJMCFKFKF);
		result.OJMMNBKHOOP = OJMMNBKHOOP;
		return result;
	}

	public long HIHGMJKGBID(uint HOHKFNFOLMA, bool FJHCEGBHBJM = false)
	{
		JDJHNCIEIGO.TryGetValue(HOHKFNFOLMA, out var value);
		if (value == null)
		{
			return 0L;
		}
		if (!FJHCEGBHBJM && value.KHJNDMJFLDB)
		{
			return 0L;
		}
		return value.GPNEDNDNELJ;
	}

	public bool FFMEKDMOGKK(NPPFGNCNFMM KOFJODCCHHI)
	{
		return KBKMIEBNOPK.ContainsKey(KOFJODCCHHI);
	}

	public PLBELPDAKNJ(INNEPKDCCGK LBAGFFMFJLC)
	{
		HHDKPEHCMHC = LBAGFFMFJLC.NKGFNBPBCGI<JJDDFACEDFC>();
		KBKMIEBNOPK = global::CBJBMMNFNCJ<Dictionary<NPPFGNCNFMM, List<uint>>>.BPNNBLKPKGL();
		JDJHNCIEIGO = global::CBJBMMNFNCJ<Dictionary<uint, NPPFGNCNFMM>>.BPNNBLKPKGL();
		EHCJMCFKFKF = LBAGFFMFJLC.NKGFNBPBCGI<MHGNBDFBDCB>();
	}

	private void JCKJLKCFCIC(NPPFGNCNFMM IOJPEFJHEJM)
	{
		if (IOJPEFJHEJM != null && KBKMIEBNOPK.TryGetValue(IOJPEFJHEJM, out var value))
		{
			KBKMIEBNOPK.Remove(IOJPEFJHEJM);
			LMMGMMFEAJI.GCOIBHGFMOC(value);
		}
	}

	public bool FNDOPDJKPLK(uint FOOKPHHLEJB, StageSide JHFANBOIACB, bool IBCCCKFAFJG = false)
	{
		if (JDJHNCIEIGO.TryGetValue(FOOKPHHLEJB, out var value))
		{
			if (IBCCCKFAFJG)
			{
				return FEIGEFKHBMM.OOGGGLJHJKG(value.HPMLIOLJFFH, JHFANBOIACB);
			}
			if (!value.KHJNDMJFLDB)
			{
				return FEIGEFKHBMM.OOGGGLJHJKG(value.HPMLIOLJFFH, JHFANBOIACB);
			}
			return false;
		}
		return false;
	}

	public PLBELPDAKNJ FIHOLANNLPP()
	{
		PLBELPDAKNJ pLBELPDAKNJ = new PLBELPDAKNJ();
		pLBELPDAKNJ.KBKMIEBNOPK = global::CBJBMMNFNCJ<Dictionary<NPPFGNCNFMM, List<uint>>>.BPNNBLKPKGL();
		pLBELPDAKNJ.JDJHNCIEIGO = global::CBJBMMNFNCJ<Dictionary<uint, NPPFGNCNFMM>>.BPNNBLKPKGL();
		foreach (KeyValuePair<NPPFGNCNFMM, List<uint>> item in KBKMIEBNOPK)
		{
			List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
			list.AddRange(item.Value);
			pLBELPDAKNJ.KBKMIEBNOPK.Add(item.Key, list);
		}
		foreach (KeyValuePair<uint, NPPFGNCNFMM> item2 in JDJHNCIEIGO)
		{
			pLBELPDAKNJ.JDJHNCIEIGO.Add(item2.Key, item2.Value);
		}
		return pLBELPDAKNJ;
	}

	public NBNCGDIPEPO BBHDGMKAKCG(uint ADGAEJOCILH)
	{
		JDJHNCIEIGO.TryGetValue(ADGAEJOCILH, out var value);
		if (value != null)
		{
			return new NBNCGDIPEPO
			{
				IEBJBCIMBDM = value.GPNEDNDNELJ,
				ABJMHMEFHOE = value.HPMLIOLJFFH
			};
		}
		return default;
	}

	public void JFPLOCGFHMP(NPPFGNCNFMM IOJPEFJHEJM)
	{
		JCKJLKCFCIC(IOJPEFJHEJM);
		CJNJHJCNECK();
		OJMMNBKHOOP++;
	}

	public PLBELPDAKNJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}

	public bool MFLECJCIEJM(uint ADGAEJOCILH, bool FJHCEGBHBJM = false)
	{
		return BEPLNHDONMN(ADGAEJOCILH, FJHCEGBHBJM);
	}

	public void KFJIBPKCDIP(NPPFGNCNFMM IOJPEFJHEJM, ICollection<uint> MKBIHGNJEKO)
	{
		if (IOJPEFJHEJM == null || !IOJPEFJHEJM.HOPILGHBKGC() || !KBKMIEBNOPK.TryGetValue(IOJPEFJHEJM, out var value))
		{
			return;
		}
		foreach (uint item in value)
		{
			MKBIHGNJEKO.Add(item);
		}
	}

	public virtual void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<OKBEIFHAMBG>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	public void GCOIBHGFMOC()
	{
		NIJCKENBIHJ();
		global::CBJBMMNFNCJ<Dictionary<NPPFGNCNFMM, List<uint>>>.ReleaseGlobal(KBKMIEBNOPK);
		KBKMIEBNOPK = null;
		global::CBJBMMNFNCJ<Dictionary<uint, NPPFGNCNFMM>>.ReleaseGlobal(JDJHNCIEIGO);
		JDJHNCIEIGO = null;
	}
}
