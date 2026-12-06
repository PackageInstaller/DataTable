using System;
using System.Collections.Generic;

internal sealed class AHNFHIDJHDG
{
	internal enum FBPCOIMNMEN
	{
		Recorded,
		Folded,
		Invalidated
	}

	internal sealed class OAFBOAJMEAH
	{
		internal bool KHDOHAOPMGH = true;

		internal bool OKADOOHEPGB;

		internal long FGOAMNNDPLH;

		internal bool HHJKPIJFBKN;

		internal uint HGHBNPOAOEP;

		internal readonly List<FKPMILDLIIG> NMDEIGADJOP = new List<FKPMILDLIIG>();

		internal readonly List<GFKMDMNAAOG> EPCNJHKNNLB = new List<GFKMDMNAAOG>();

		internal bool PNANHENHAHO;
	}

	internal enum BMHKLFFICPJ
	{
		None,
		NotExecuted,
		Accepted,
		Unknown,
		Settled,
		Resync
	}

	internal sealed class FKPMILDLIIG
	{
		internal OAFBOAJMEAH BFNMHCFDELN;

		internal int OMLJOLDNBOE;

		internal long JCCIOMCKNOH;

		internal bool CLMHKIKNFKA = true;

		internal bool CPAHKBLJFJM;

		internal bool HEKJLDNAKBJ;

		internal uint HGHBNPOAOEP;

		internal uint JGHOMMNALCB;

		internal bool HIGEEIBOOAC;

		internal BMHKLFFICPJ NAGJHFHAIGI;
	}

	internal sealed class GFKMDMNAAOG
	{
		internal long JCCIOMCKNOH;

		internal bool HHJKPIJFBKN;

		internal uint HGHBNPOAOEP;

		public GFKMDMNAAOG()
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

	internal const int LFAFEPAPPEN = 50;

	internal const int OKLNELHEMHO = 64;

	private readonly Dictionary<int, OAFBOAJMEAH> NEKKIPPOBPN = new Dictionary<int, OAFBOAJMEAH>();

	private readonly Func<int, long, int> DJKNOOMIOFC;

	private readonly Func<uint> MPACNCEGGGL;

	private readonly List<FKPMILDLIIG> NAFFBNIDNKC = new List<FKPMILDLIIG>(8);

	private readonly List<FKPMILDLIIG> NIOGADLBNCE = new List<FKPMILDLIIG>(2);

	private readonly List<FKPMILDLIIG> IFPJJHGMGPB = new List<FKPMILDLIIG>(4);

	internal bool OBHNPDEGHFN => NIOGADLBNCE.Count > 0;

	internal bool AFFJPPPMDLD(int JJHIEGJDPCP)
	{
		if (NEKKIPPOBPN.TryGetValue(JJHIEGJDPCP, out var value))
		{
			return value.KHDOHAOPMGH;
		}
		return true;
	}

	internal void NIJCKENBIHJ()
	{
		foreach (OAFBOAJMEAH value in NEKKIPPOBPN.Values)
		{
			KLHCJCNOCMH(value);
		}
		NEKKIPPOBPN.Clear();
	}

	private void KLHCJCNOCMH(OAFBOAJMEAH DCNCKLOKFJM)
	{
		DCNCKLOKFJM.OKADOOHEPGB |= DCNCKLOKFJM.NMDEIGADJOP.Count > 0;
		DCNCKLOKFJM.KHDOHAOPMGH = false;
		foreach (FKPMILDLIIG item in DCNCKLOKFJM.NMDEIGADJOP)
		{
			item.CLMHKIKNFKA = false;
		}
		DCNCKLOKFJM.NMDEIGADJOP.Clear();
		DCNCKLOKFJM.EPCNJHKNNLB.Clear();
	}

	internal void GHBMOGLGNPK(IList<FKPMILDLIIG> PEAPNNGJCBM)
	{
		for (int i = 0; i < PEAPNNGJCBM.Count; i++)
		{
			OOMDNBKIBFH(PEAPNNGJCBM.get_Item(i), BMHKLFFICPJ.Settled);
		}
	}

	internal void AGKKJNAMEEF(FKPMILDLIIG FLJLLILPOHI)
	{
		if (FLJLLILPOHI != null && !FLJLLILPOHI.HIGEEIBOOAC)
		{
			FLJLLILPOHI.HIGEEIBOOAC = true;
			NIOGADLBNCE.Add(FLJLLILPOHI);
		}
	}

	internal bool NLMAIMLNKJC(int JJHIEGJDPCP)
	{
		if (NEKKIPPOBPN.TryGetValue(JJHIEGJDPCP, out var value))
		{
			if (value.NMDEIGADJOP.Count <= 0 && value.EPCNJHKNNLB.Count <= 0)
			{
				return value.OKADOOHEPGB;
			}
			return true;
		}
		return false;
	}

	internal void GGMBBFPLMHH(int JJHIEGJDPCP)
	{
		if (NEKKIPPOBPN.TryGetValue(JJHIEGJDPCP, out var value))
		{
			KLHCJCNOCMH(value);
			NEKKIPPOBPN.Remove(JJHIEGJDPCP);
		}
	}

	private static void AADOJIDGOLG(OAFBOAJMEAH DCNCKLOKFJM, long LNMBPJHDCHD, bool IJMBPEKMKCK, uint ECBCNGFNLMP)
	{
		List<GFKMDMNAAOG> ePCNJHKNNLB = DCNCKLOKFJM.EPCNJHKNNLB;
		if (ePCNJHKNNLB.Count > 0)
		{
			GFKMDMNAAOG gFKMDMNAAOG = ePCNJHKNNLB.get_Item(ePCNJHKNNLB.Count - 1);
			if (gFKMDMNAAOG.HHJKPIJFBKN == IJMBPEKMKCK && gFKMDMNAAOG.HGHBNPOAOEP == ECBCNGFNLMP)
			{
				gFKMDMNAAOG.JCCIOMCKNOH += LNMBPJHDCHD;
				return;
			}
		}
		if (ePCNJHKNNLB.Count >= 64)
		{
			DCNCKLOKFJM.PNANHENHAHO = true;
			GFKMDMNAAOG gFKMDMNAAOG2 = ePCNJHKNNLB.get_Item(0);
			ePCNJHKNNLB.RemoveAt(0);
			GFKMDMNAAOG gFKMDMNAAOG3 = ePCNJHKNNLB.get_Item(0);
			gFKMDMNAAOG3.JCCIOMCKNOH += gFKMDMNAAOG2.JCCIOMCKNOH;
			if (!gFKMDMNAAOG3.HHJKPIJFBKN && gFKMDMNAAOG2.HHJKPIJFBKN)
			{
				gFKMDMNAAOG3.HHJKPIJFBKN = true;
				gFKMDMNAAOG3.HGHBNPOAOEP = gFKMDMNAAOG2.HGHBNPOAOEP;
			}
			else if (gFKMDMNAAOG3.HHJKPIJFBKN && gFKMDMNAAOG2.HHJKPIJFBKN && ACICDLHOIDK.MGKENBOMABJ(gFKMDMNAAOG3.HGHBNPOAOEP, gFKMDMNAAOG2.HGHBNPOAOEP))
			{
				gFKMDMNAAOG3.HGHBNPOAOEP = gFKMDMNAAOG2.HGHBNPOAOEP;
			}
		}
		ePCNJHKNNLB.Add(new GFKMDMNAAOG
		{
			JCCIOMCKNOH = LNMBPJHDCHD,
			HHJKPIJFBKN = IJMBPEKMKCK,
			HGHBNPOAOEP = ECBCNGFNLMP
		});
	}

	internal bool FLKHFKCODLD(int JJHIEGJDPCP, IList<FKPMILDLIIG> PEAPNNGJCBM, bool OBLPGKNMAGO, out int ICBPCMGJHIP, out bool JOOBMBDAIKD)
	{
		ICBPCMGJHIP = 0;
		JOOBMBDAIKD = false;
		for (int i = 0; i < PEAPNNGJCBM.Count; i++)
		{
			FKPMILDLIIG fKPMILDLIIG = PEAPNNGJCBM.get_Item(i);
			if (fKPMILDLIIG != null && (!OBLPGKNMAGO || !fKPMILDLIIG.CPAHKBLJFJM))
			{
				OOMDNBKIBFH(fKPMILDLIIG, BMHKLFFICPJ.NotExecuted);
				if (fKPMILDLIIG.HIGEEIBOOAC && NIOGADLBNCE.Remove(fKPMILDLIIG))
				{
					JOOBMBDAIKD = true;
				}
			}
		}
		if (!NEKKIPPOBPN.TryGetValue(JJHIEGJDPCP, out var value) || !value.KHDOHAOPMGH)
		{
			return false;
		}
		bool flag = false;
		for (int j = 0; j < PEAPNNGJCBM.Count; j++)
		{
			FKPMILDLIIG fKPMILDLIIG2 = PEAPNNGJCBM.get_Item(j);
			if (JMPMDLNJKKJ(fKPMILDLIIG2) && fKPMILDLIIG2.BFNMHCFDELN == value && (!OBLPGKNMAGO || !fKPMILDLIIG2.CPAHKBLJFJM))
			{
				fKPMILDLIIG2.CLMHKIKNFKA = false;
				if (value.NMDEIGADJOP.Remove(fKPMILDLIIG2))
				{
					flag = true;
				}
			}
		}
		if (!flag)
		{
			return false;
		}
		ICBPCMGJHIP = AHABHBKNAOB(JJHIEGJDPCP, value);
		return true;
	}

	internal FBPCOIMNMEN CFAGEAGKLIM(FKPMILDLIIG FLJLLILPOHI, int DIIACNDBBAD, int JNHENNBEPJA)
	{
		if (DIIACNDBBAD == JNHENNBEPJA)
		{
			return FBPCOIMNMEN.Recorded;
		}
		FBPCOIMNMEN result = FBPCOIMNMEN.Recorded;
		if (FLJLLILPOHI.JCCIOMCKNOH == 0L)
		{
			OAFBOAJMEAH bFNMHCFDELN = FLJLLILPOHI.BFNMHCFDELN;
			if (bFNMHCFDELN.NMDEIGADJOP.Count >= 50)
			{
				if (!HNDNJIEPCAK(bFNMHCFDELN))
				{
					KLHCJCNOCMH(bFNMHCFDELN);
					return FBPCOIMNMEN.Invalidated;
				}
				result = FBPCOIMNMEN.Folded;
			}
			bFNMHCFDELN.NMDEIGADJOP.Add(FLJLLILPOHI);
		}
		FLJLLILPOHI.JCCIOMCKNOH += (long)JNHENNBEPJA - (long)DIIACNDBBAD;
		if (FLJLLILPOHI.JCCIOMCKNOH == 0L)
		{
			FLJLLILPOHI.BFNMHCFDELN.NMDEIGADJOP.Remove(FLJLLILPOHI);
		}
		return result;
	}

	internal void CKGEAFEKBMO(IList<FKPMILDLIIG> PEAPNNGJCBM)
	{
		for (int i = 0; i < PEAPNNGJCBM.Count; i++)
		{
			FKPMILDLIIG fKPMILDLIIG = PEAPNNGJCBM.get_Item(i);
			OOMDNBKIBFH(fKPMILDLIIG, BMHKLFFICPJ.Accepted);
			if (JMPMDLNJKKJ(fKPMILDLIIG) && fKPMILDLIIG.CPAHKBLJFJM)
			{
				fKPMILDLIIG.HEKJLDNAKBJ = true;
			}
		}
		for (int j = 0; j < PEAPNNGJCBM.Count; j++)
		{
			FKPMILDLIIG fKPMILDLIIG2 = PEAPNNGJCBM.get_Item(j);
			if (JMPMDLNJKKJ(fKPMILDLIIG2))
			{
				while (fKPMILDLIIG2.BFNMHCFDELN.NMDEIGADJOP.Count >= 50 && HNDNJIEPCAK(fKPMILDLIIG2.BFNMHCFDELN))
				{
				}
			}
		}
	}

	internal void GKJKHALLHPJ(uint ECBCNGFNLMP)
	{
		for (int num = NIOGADLBNCE.Count - 1; num >= 0; num--)
		{
			FKPMILDLIIG fKPMILDLIIG = NIOGADLBNCE.get_Item(num);
			if (fKPMILDLIIG.NAGJHFHAIGI == BMHKLFFICPJ.NotExecuted || CPAACEMKJGN(fKPMILDLIIG, ECBCNGFNLMP))
			{
				NIOGADLBNCE.RemoveAt(num);
			}
		}
	}

	internal void PDCMJMAIOLB(int JJHIEGJDPCP, uint ECBCNGFNLMP)
	{
		NIOGADLBNCE.Add(new FKPMILDLIIG
		{
			OMLJOLDNBOE = JJHIEGJDPCP,
			CLMHKIKNFKA = false,
			CPAHKBLJFJM = true,
			HGHBNPOAOEP = ECBCNGFNLMP,
			HIGEEIBOOAC = true,
			NAGJHFHAIGI = BMHKLFFICPJ.Unknown
		});
	}

	private bool JMPMDLNJKKJ(FKPMILDLIIG FLJLLILPOHI)
	{
		if (FLJLLILPOHI != null && FLJLLILPOHI.CLMHKIKNFKA && FLJLLILPOHI.BFNMHCFDELN.KHDOHAOPMGH && NEKKIPPOBPN.TryGetValue(FLJLLILPOHI.OMLJOLDNBOE, out var value))
		{
			return value == FLJLLILPOHI.BFNMHCFDELN;
		}
		return false;
	}

	internal bool GIMGOJMGJAO(uint ECBCNGFNLMP)
	{
		if (ECBCNGFNLMP == 0 || NIOGADLBNCE.Count == 0)
		{
			return false;
		}
		foreach (FKPMILDLIIG item in NIOGADLBNCE)
		{
			if (item.NAGJHFHAIGI != BMHKLFFICPJ.NotExecuted && (item.NAGJHFHAIGI == BMHKLFFICPJ.Resync || !CPAACEMKJGN(item, ECBCNGFNLMP)))
			{
				return false;
			}
		}
		return true;
	}

	internal AHNFHIDJHDG(Func<int, long, int> KBELFMLALEI, Func<uint> KMIPKFJKGNN = null)
	{
		DJKNOOMIOFC = KBELFMLALEI;
		MPACNCEGGGL = KMIPKFJKGNN;
	}

	private static bool HNDNJIEPCAK(OAFBOAJMEAH DCNCKLOKFJM)
	{
		for (int i = 0; i < DCNCKLOKFJM.NMDEIGADJOP.Count; i++)
		{
			FKPMILDLIIG fKPMILDLIIG = DCNCKLOKFJM.NMDEIGADJOP.get_Item(i);
			if (fKPMILDLIIG.HEKJLDNAKBJ && !fKPMILDLIIG.HIGEEIBOOAC)
			{
				fKPMILDLIIG.CLMHKIKNFKA = false;
				DCNCKLOKFJM.NMDEIGADJOP.RemoveAt(i);
				AADOJIDGOLG(DCNCKLOKFJM, fKPMILDLIIG.JCCIOMCKNOH, IJMBPEKMKCK: true, fKPMILDLIIG.HGHBNPOAOEP);
				return true;
			}
		}
		return false;
	}

	internal bool NKNPOMLJLAP(int JJHIEGJDPCP, out int ICBPCMGJHIP)
	{
		ICBPCMGJHIP = 0;
		if (!NEKKIPPOBPN.TryGetValue(JJHIEGJDPCP, out var value) || !value.KHDOHAOPMGH)
		{
			return false;
		}
		ICBPCMGJHIP = AHABHBKNAOB(JJHIEGJDPCP, value);
		return true;
	}

	internal bool AADKNDOFKHG(int JJHIEGJDPCP, long LNMBPJHDCHD, bool IJMBPEKMKCK, uint ECBCNGFNLMP)
	{
		if (LNMBPJHDCHD == 0L || !NEKKIPPOBPN.TryGetValue(JJHIEGJDPCP, out var value) || !value.KHDOHAOPMGH)
		{
			return false;
		}
		AADOJIDGOLG(value, LNMBPJHDCHD, IJMBPEKMKCK, ECBCNGFNLMP);
		return true;
	}

	internal bool DNGOOEBKGBL(FKPMILDLIIG FLJLLILPOHI, uint ECBCNGFNLMP, uint JFDBEBMJNEE)
	{
		if (FLJLLILPOHI == null || FLJLLILPOHI.CPAHKBLJFJM)
		{
			return false;
		}
		if (!JMPMDLNJKKJ(FLJLLILPOHI) || FLJLLILPOHI.JCCIOMCKNOH == 0L)
		{
			if (FLJLLILPOHI.HIGEEIBOOAC)
			{
				HCLOPMEKDPD(FLJLLILPOHI, ECBCNGFNLMP, JFDBEBMJNEE);
			}
			return false;
		}
		if (ECBCNGFNLMP == 0 || (FLJLLILPOHI.BFNMHCFDELN.HHJKPIJFBKN && ACICDLHOIDK.NKPPALFJDKH(FLJLLILPOHI.BFNMHCFDELN.HGHBNPOAOEP, ECBCNGFNLMP)))
		{
			HCLOPMEKDPD(FLJLLILPOHI, ECBCNGFNLMP, JFDBEBMJNEE);
			KLHCJCNOCMH(FLJLLILPOHI.BFNMHCFDELN);
			return true;
		}
		FLJLLILPOHI.CPAHKBLJFJM = true;
		FLJLLILPOHI.HGHBNPOAOEP = ECBCNGFNLMP;
		FLJLLILPOHI.JGHOMMNALCB = JFDBEBMJNEE;
		return false;
	}

	internal void LCGLEINFLKL()
	{
		foreach (FKPMILDLIIG item in NIOGADLBNCE)
		{
			item.HIGEEIBOOAC = false;
		}
		NIOGADLBNCE.Clear();
	}

	private int AHABHBKNAOB(int JJHIEGJDPCP, OAFBOAJMEAH DCNCKLOKFJM)
	{
		long num = DCNCKLOKFJM.FGOAMNNDPLH;
		foreach (FKPMILDLIIG item in DCNCKLOKFJM.NMDEIGADJOP)
		{
			num += item.JCCIOMCKNOH;
		}
		foreach (GFKMDMNAAOG item2 in DCNCKLOKFJM.EPCNJHKNNLB)
		{
			num += item2.JCCIOMCKNOH;
		}
		return DJKNOOMIOFC(JJHIEGJDPCP, num);
	}

	internal bool FAJECFOEFHH(int JJHIEGJDPCP, int IMBDBDFDNLH, uint ECBCNGFNLMP, bool LAPECPONGPF, int JOCLPKEJGPM, out bool FKPGPAIKLHA, out int ICBPCMGJHIP, out bool JLBINKDCLFP, out bool EECHJBEKAJE)
	{
		JLBINKDCLFP = true;
		FKPGPAIKLHA = true;
		EECHJBEKAJE = false;
		ICBPCMGJHIP = IMBDBDFDNLH;
		NEKKIPPOBPN.TryGetValue(JJHIEGJDPCP, out var value);
		if (!LAPECPONGPF && ECBCNGFNLMP != 0 && value != null && value.HHJKPIJFBKN && ACICDLHOIDK.MGKENBOMABJ(ECBCNGFNLMP, value.HGHBNPOAOEP))
		{
			return false;
		}
		if (!LAPECPONGPF && ECBCNGFNLMP != 0 && value != null && value.KHDOHAOPMGH && FAPKLPEBMDB(JJHIEGJDPCP, value, IMBDBDFDNLH, ECBCNGFNLMP))
		{
			JLBINKDCLFP = true;
			FKPGPAIKLHA = false;
			ICBPCMGJHIP = JOCLPKEJGPM;
		}
		else if (!LAPECPONGPF && ECBCNGFNLMP != 0 && value != null && value.KHDOHAOPMGH)
		{
			long num = value.FGOAMNNDPLH;
			long num2 = 0L;
			foreach (FKPMILDLIIG item in value.NMDEIGADJOP)
			{
				if (BGNGGONFOED(item, ECBCNGFNLMP))
				{
					num += item.JCCIOMCKNOH;
				}
				else
				{
					num2 += item.JCCIOMCKNOH;
				}
			}
			foreach (GFKMDMNAAOG item2 in value.EPCNJHKNNLB)
			{
				if (MMANCOPNPHI(item2, ECBCNGFNLMP))
				{
					num += item2.JCCIOMCKNOH;
				}
				else
				{
					num2 += item2.JCCIOMCKNOH;
				}
			}
			JLBINKDCLFP = DJKNOOMIOFC(JJHIEGJDPCP, num) == IMBDBDFDNLH;
			FKPGPAIKLHA = !JLBINKDCLFP;
			ICBPCMGJHIP = (FKPGPAIKLHA ? DJKNOOMIOFC(JJHIEGJDPCP, IMBDBDFDNLH + num2) : JOCLPKEJGPM);
			for (int num3 = value.NMDEIGADJOP.Count - 1; num3 >= 0; num3--)
			{
				FKPMILDLIIG fKPMILDLIIG = value.NMDEIGADJOP.get_Item(num3);
				if (BGNGGONFOED(fKPMILDLIIG, ECBCNGFNLMP))
				{
					fKPMILDLIIG.CLMHKIKNFKA = false;
					value.NMDEIGADJOP.RemoveAt(num3);
				}
			}
			for (int num4 = value.EPCNJHKNNLB.Count - 1; num4 >= 0; num4--)
			{
				if (MMANCOPNPHI(value.EPCNJHKNNLB.get_Item(num4), ECBCNGFNLMP))
				{
					value.EPCNJHKNNLB.RemoveAt(num4);
				}
			}
		}
		else
		{
			EECHJBEKAJE = true;
			GGMBBFPLMHH(JJHIEGJDPCP);
			value = new OAFBOAJMEAH();
			NEKKIPPOBPN.set_Item(JJHIEGJDPCP, value);
		}
		value.FGOAMNNDPLH = IMBDBDFDNLH;
		value.HHJKPIJFBKN = ECBCNGFNLMP != 0;
		value.HGHBNPOAOEP = ECBCNGFNLMP;
		return true;
	}

	internal bool HDAEKGAKDGL(FKPMILDLIIG FLJLLILPOHI)
	{
		return JMPMDLNJKKJ(FLJLLILPOHI);
	}

	internal void KAEKJKFGMMF()
	{
		foreach (FKPMILDLIIG item in NIOGADLBNCE)
		{
			if (item.NAGJHFHAIGI != BMHKLFFICPJ.NotExecuted)
			{
				item.NAGJHFHAIGI = BMHKLFFICPJ.Resync;
			}
		}
	}

	internal FKPMILDLIIG DPKIFEBIKEK(int JJHIEGJDPCP, int DIIACNDBBAD)
	{
		if (!NEKKIPPOBPN.TryGetValue(JJHIEGJDPCP, out var value))
		{
			value = new OAFBOAJMEAH
			{
				FGOAMNNDPLH = DIIACNDBBAD
			};
			NEKKIPPOBPN.Add(JJHIEGJDPCP, value);
		}
		return new FKPMILDLIIG
		{
			BFNMHCFDELN = value,
			OMLJOLDNBOE = JJHIEGJDPCP,
			CLMHKIKNFKA = value.KHDOHAOPMGH
		};
	}

	private static int NINPOMIONIH(FKPMILDLIIG ACCGGGPIHAM, FKPMILDLIIG FMDHHEJLPML)
	{
		if (ACCGGGPIHAM.HGHBNPOAOEP != FMDHHEJLPML.HGHBNPOAOEP)
		{
			if (!ACICDLHOIDK.MGKENBOMABJ(ACCGGGPIHAM.HGHBNPOAOEP, FMDHHEJLPML.HGHBNPOAOEP))
			{
				return 1;
			}
			return -1;
		}
		return ACCGGGPIHAM.JGHOMMNALCB.CompareTo(FMDHHEJLPML.JGHOMMNALCB);
	}

	internal bool PIHPPNHMKFA(int JJHIEGJDPCP)
	{
		if (!NEKKIPPOBPN.TryGetValue(JJHIEGJDPCP, out var value) || !value.PNANHENHAHO)
		{
			return false;
		}
		value.PNANHENHAHO = false;
		return true;
	}

	internal bool FLKHFKCODLD(int JJHIEGJDPCP, IList<FKPMILDLIIG> PEAPNNGJCBM, bool OBLPGKNMAGO, out int ICBPCMGJHIP)
	{
		bool JOOBMBDAIKD;
		return FLKHFKCODLD(JJHIEGJDPCP, PEAPNNGJCBM, OBLPGKNMAGO, out ICBPCMGJHIP, out JOOBMBDAIKD);
	}

	private static bool MMANCOPNPHI(GFKMDMNAAOG IGLBPMHDBDM, uint ECBCNGFNLMP)
	{
		if (IGLBPMHDBDM.HHJKPIJFBKN)
		{
			return ACICDLHOIDK.NKPPALFJDKH(ECBCNGFNLMP, IGLBPMHDBDM.HGHBNPOAOEP);
		}
		return true;
	}

	private bool BGNGGONFOED(FKPMILDLIIG FLJLLILPOHI, uint ECBCNGFNLMP)
	{
		if (FLJLLILPOHI.HIGEEIBOOAC)
		{
			return CPAACEMKJGN(FLJLLILPOHI, ECBCNGFNLMP);
		}
		if (FLJLLILPOHI.CPAHKBLJFJM)
		{
			return ACICDLHOIDK.NKPPALFJDKH(ECBCNGFNLMP, FLJLLILPOHI.HGHBNPOAOEP);
		}
		return false;
	}

	private static void HCLOPMEKDPD(FKPMILDLIIG FLJLLILPOHI, uint ECBCNGFNLMP, uint JFDBEBMJNEE)
	{
		FLJLLILPOHI.CPAHKBLJFJM = true;
		FLJLLILPOHI.HGHBNPOAOEP = ECBCNGFNLMP;
		FLJLLILPOHI.JGHOMMNALCB = JFDBEBMJNEE;
	}

	private bool CPAACEMKJGN(FKPMILDLIIG FLJLLILPOHI, uint ECBCNGFNLMP)
	{
		switch (FLJLLILPOHI.NAGJHFHAIGI)
		{
		case BMHKLFFICPJ.Resync:
			return true;
		case BMHKLFFICPJ.Accepted:
		case BMHKLFFICPJ.Unknown:
		{
			if (ECBCNGFNLMP == 0 || FLJLLILPOHI.HGHBNPOAOEP == 0)
			{
				return false;
			}
			uint num = ((MPACNCEGGGL != null) ? MPACNCEGGGL() : 0u);
			return ACICDLHOIDK.NKPPALFJDKH(ECBCNGFNLMP - num, FLJLLILPOHI.HGHBNPOAOEP);
		}
		default:
			return false;
		}
	}

	internal bool GFFJNBAPCPI(int JJHIEGJDPCP, IList<FKPMILDLIIG> PEAPNNGJCBM, out int ICBPCMGJHIP)
	{
		ICBPCMGJHIP = 0;
		IFPJJHGMGPB.Clear();
		for (int i = 0; i < PEAPNNGJCBM.Count; i++)
		{
			FKPMILDLIIG fKPMILDLIIG = PEAPNNGJCBM.get_Item(i);
			OOMDNBKIBFH(fKPMILDLIIG, BMHKLFFICPJ.Unknown);
			if (fKPMILDLIIG != null && !fKPMILDLIIG.HIGEEIBOOAC)
			{
				IFPJJHGMGPB.Add(fKPMILDLIIG);
			}
		}
		bool result = IFPJJHGMGPB.Count > 0 && FLKHFKCODLD(JJHIEGJDPCP, IFPJJHGMGPB, OBLPGKNMAGO: false, out ICBPCMGJHIP, out var _);
		IFPJJHGMGPB.Clear();
		return result;
	}

	private bool FAPKLPEBMDB(int JJHIEGJDPCP, OAFBOAJMEAH DCNCKLOKFJM, int IMBDBDFDNLH, uint ECBCNGFNLMP)
	{
		uint num = ((MPACNCEGGGL != null) ? MPACNCEGGGL() : 0u);
		if (num == 0)
		{
			return false;
		}
		uint eCBCNGFNLMP = ECBCNGFNLMP - num;
		long num2 = DCNCKLOKFJM.FGOAMNNDPLH;
		NAFFBNIDNKC.Clear();
		foreach (FKPMILDLIIG item in DCNCKLOKFJM.NMDEIGADJOP)
		{
			if (item.HIGEEIBOOAC)
			{
				if (CPAACEMKJGN(item, ECBCNGFNLMP))
				{
					num2 += item.JCCIOMCKNOH;
				}
			}
			else if (item.CPAHKBLJFJM && ACICDLHOIDK.NKPPALFJDKH(ECBCNGFNLMP, item.HGHBNPOAOEP))
			{
				if (ACICDLHOIDK.NKPPALFJDKH(eCBCNGFNLMP, item.HGHBNPOAOEP))
				{
					num2 += item.JCCIOMCKNOH;
				}
				else
				{
					NAFFBNIDNKC.Add(item);
				}
			}
		}
		if (NAFFBNIDNKC.Count == 0)
		{
			return false;
		}
		foreach (GFKMDMNAAOG item2 in DCNCKLOKFJM.EPCNJHKNNLB)
		{
			if (MMANCOPNPHI(item2, ECBCNGFNLMP))
			{
				num2 += item2.JCCIOMCKNOH;
			}
		}
		NAFFBNIDNKC.Sort(NINPOMIONIH);
		int num3 = -1;
		long num4 = num2;
		if (DJKNOOMIOFC(JJHIEGJDPCP, num4) == IMBDBDFDNLH)
		{
			num3 = 0;
		}
		for (int i = 0; i < NAFFBNIDNKC.Count; i++)
		{
			num4 += NAFFBNIDNKC.get_Item(i).JCCIOMCKNOH;
			if (DJKNOOMIOFC(JJHIEGJDPCP, num4) == IMBDBDFDNLH)
			{
				num3 = i + 1;
			}
		}
		if (num3 < 0)
		{
			NAFFBNIDNKC.Clear();
			return false;
		}
		for (int num5 = DCNCKLOKFJM.NMDEIGADJOP.Count - 1; num5 >= 0; num5--)
		{
			FKPMILDLIIG fKPMILDLIIG = DCNCKLOKFJM.NMDEIGADJOP.get_Item(num5);
			bool flag;
			if (fKPMILDLIIG.HIGEEIBOOAC)
			{
				flag = CPAACEMKJGN(fKPMILDLIIG, ECBCNGFNLMP);
			}
			else
			{
				if (!fKPMILDLIIG.CPAHKBLJFJM || !ACICDLHOIDK.NKPPALFJDKH(ECBCNGFNLMP, fKPMILDLIIG.HGHBNPOAOEP))
				{
					continue;
				}
				flag = ACICDLHOIDK.NKPPALFJDKH(eCBCNGFNLMP, fKPMILDLIIG.HGHBNPOAOEP);
			}
			if (!flag && !fKPMILDLIIG.HIGEEIBOOAC)
			{
				int num6 = NAFFBNIDNKC.IndexOf(fKPMILDLIIG);
				flag = num6 >= 0 && num6 < num3;
			}
			if (flag)
			{
				fKPMILDLIIG.CLMHKIKNFKA = false;
				DCNCKLOKFJM.NMDEIGADJOP.RemoveAt(num5);
			}
		}
		for (int num7 = DCNCKLOKFJM.EPCNJHKNNLB.Count - 1; num7 >= 0; num7--)
		{
			if (MMANCOPNPHI(DCNCKLOKFJM.EPCNJHKNNLB.get_Item(num7), ECBCNGFNLMP))
			{
				DCNCKLOKFJM.EPCNJHKNNLB.RemoveAt(num7);
			}
		}
		NAFFBNIDNKC.Clear();
		return true;
	}

	internal void IEGGKLKNIIP(int JJHIEGJDPCP)
	{
		if (!NEKKIPPOBPN.TryGetValue(JJHIEGJDPCP, out var value) || !value.KHDOHAOPMGH)
		{
			return;
		}
		foreach (FKPMILDLIIG item in value.NMDEIGADJOP)
		{
			if (item.JCCIOMCKNOH < 0)
			{
				AGKKJNAMEEF(item);
			}
		}
	}

	private static void OOMDNBKIBFH(FKPMILDLIIG FLJLLILPOHI, BMHKLFFICPJ HHPODBOIGHF)
	{
		if (FLJLLILPOHI != null && FLJLLILPOHI.NAGJHFHAIGI == BMHKLFFICPJ.None)
		{
			FLJLLILPOHI.NAGJHFHAIGI = HHPODBOIGHF;
		}
	}
}
