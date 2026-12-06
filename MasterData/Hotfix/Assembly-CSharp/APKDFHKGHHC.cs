using System.Collections.Generic;
using UnityEngine;

public class APKDFHKGHHC : NIDNNLOIEEE, KMJMILJIFCI, KHGLMFEDMKD, ALEJIAOFHDN, KCGNJLPELGI
{
	private delegate bool FLGPCCJDDOM(IPCNLNKGKOJ POGABIHMLNL, bool DAACHNKEJDM, LIPHGEHPLDJ BIPMJBNFLCE, uint OMJOCAAJNGL);

	internal sealed class MJJODNNGDNI
	{
		internal readonly APKDFHKGHHC GIHKAGKCKEL;

		internal readonly HMNNDEOKFCD JECALPKCGAH;

		internal readonly int LMHIMDMKGGM;

		internal readonly uint[] BMKMIMGDCLN;

		internal readonly uint[] DBPIBCJBICE;

		internal void FLKHFKCODLD()
		{
			GIHKAGKCKEL.DAICHFHCLFB(this);
		}

		internal MJJODNNGDNI(APKDFHKGHHC AGFOOEIJDHF, HMNNDEOKFCD OCHPJOOGPJG, int DDFJFNABFGJ, uint[] DENGGENPBLG, uint[] JKEFPHPKLLL)
		{
			GIHKAGKCKEL = AGFOOEIJDHF;
			JECALPKCGAH = OCHPJOOGPJG;
			LMHIMDMKGGM = DDFJFNABFGJ;
			BMKMIMGDCLN = DENGGENPBLG;
			DBPIBCJBICE = JKEFPHPKLLL;
		}
	}

	public readonly global::OCKAAAOJGID<HMNNDEOKFCD> ENDBPGGKNJL = new global::OCKAAAOJGID<HMNNDEOKFCD>();

	public readonly global::OCKAAAOJGID<HMNNDEOKFCD> FKFCIJFOAFO = new global::OCKAAAOJGID<HMNNDEOKFCD>();

	public readonly global::OCKAAAOJGID<HMNNDEOKFCD> OENGHHJDOAL = new global::OCKAAAOJGID<HMNNDEOKFCD>();

	public readonly global::OCKAAAOJGID<uint> JIKNNAGFGJO = new global::OCKAAAOJGID<uint>();

	private readonly List<FLGPCCJDDOM> FNFHFBGLBFA = new List<FLGPCCJDDOM>(3) { IBKPNLPANOG, MMBGBCPLOBC, GGOHPIGLNBP };

	private readonly Dictionary<uint, HMNNDEOKFCD> HDBJHBOHDDL = new Dictionary<uint, HMNNDEOKFCD>(8);

	private readonly Dictionary<uint, List<HMNNDEOKFCD>> OMFPGCHHAAN = new Dictionary<uint, List<HMNNDEOKFCD>>(4);

	private readonly HashSet<HMNNDEOKFCD> BCIFOJOMEGP = new HashSet<HMNNDEOKFCD>();

	private readonly HashSet<HMNNDEOKFCD> BDFCOLAPMEF = new HashSet<HMNNDEOKFCD>();

	private readonly HashSet<HMNNDEOKFCD> BMPEEOGNBIB = new HashSet<HMNNDEOKFCD>();

	private bool HIDAHFILOEB;

	private readonly List<HMNNDEOKFCD> IJHKCMFHHFA = new List<HMNNDEOKFCD>(8);

	private readonly Dictionary<uint, int> JHNKJMGPMHI = new Dictionary<uint, int>();

	private readonly Dictionary<uint, int> ACGNECEBAKJ = new Dictionary<uint, int>();

	private readonly Dictionary<uint, int> NNNNJLJBEIG = new Dictionary<uint, int>();

	private readonly Dictionary<uint, int> OMEJCAJCKGM = new Dictionary<uint, int>();

	private void HCNOJEAKDOE(HMNNDEOKFCD OCHPJOOGPJG)
	{
		uint num = OCHPJOOGPJG.AKFBPHIKGDJ?.NLNIODAMACF ?? 0;
		if (num != 0)
		{
			if (!OMFPGCHHAAN.TryGetValue(num, out var value))
			{
				value = new List<HMNNDEOKFCD>(4);
				OMFPGCHHAAN.Add(num, value);
			}
			if (!value.Contains(OCHPJOOGPJG))
			{
				value.Add(OCHPJOOGPJG);
			}
			IAICDNMBJIE(num);
		}
	}

	private void JBBFHNJHNOJ()
	{
		if (BDFCOLAPMEF.Count == 0)
		{
			return;
		}
		List<HMNNDEOKFCD> list = new List<HMNNDEOKFCD>(BDFCOLAPMEF);
		BDFCOLAPMEF.Clear();
		foreach (HMNNDEOKFCD item in list)
		{
			if (!BMPEEOGNBIB.Contains(item) && HDBJHBOHDDL.TryGetValue(item.MCECGOJNAPA, out var value) && value == item && BCIFOJOMEGP.Add(item))
			{
				NEAGGELPLLJ(item);
				ENDBPGGKNJL.KPOBJBNKLJP(item);
			}
		}
		HNGMPHLDEMC();
	}

	internal void BHHIECJMDEB()
	{
		EEIJGDIEBAJ();
	}

	public void MBBKNMKKGNO()
	{
		DNCPDCJEAIG.IMDADOEHFMG?.MBBKNMKKGNO();
		DNCPDCJEAIG.GPOLBJDHLIF?.PNLDNJCHIDI();
		foreach (HMNNDEOKFCD item in new List<HMNNDEOKFCD>(HDBJHBOHDDL.Values))
		{
			if (!BMPEEOGNBIB.Contains(item) && HDBJHBOHDDL.TryGetValue(item.MCECGOJNAPA, out var value) && value == item)
			{
				item.MBBKNMKKGNO();
			}
		}
	}

	private void DAICHFHCLFB(MJJODNNGDNI IAJDEGIHEDP)
	{
		HMNNDEOKFCD jECALPKCGAH = IAJDEGIHEDP.JECALPKCGAH;
		if (jECALPKCGAH.EIABMFHFBFI || KAMJGIKJPIL(jECALPKCGAH.MCECGOJNAPA) != jECALPKCGAH)
		{
			return;
		}
		jECALPKCGAH.LIABOFBOIJE();
		if (jECALPKCGAH.CJFFAAECAPD <= 0)
		{
			if (BMPEEOGNBIB.Add(jECALPKCGAH))
			{
				BDFCOLAPMEF.Remove(jECALPKCGAH);
				jECALPKCGAH.CIHOBLAFLGL(LIPHGEHPLDJ.Dispelled, HGJHFBHHLCE: false);
			}
			return;
		}
		bool num = IAJDEGIHEDP.BMKMIMGDCLN != null && jECALPKCGAH.NKLFAMELIFO(IAJDEGIHEDP.DBPIBCJBICE);
		if (IAJDEGIHEDP.LMHIMDMKGGM > 0 && jECALPKCGAH.JGELFPBBMKF(-IAJDEGIHEDP.LMHIMDMKGGM))
		{
			FKFCIJFOAFO.KPOBJBNKLJP(jECALPKCGAH);
			IAICDNMBJIE(jECALPKCGAH.AKFBPHIKGDJ?.NLNIODAMACF ?? 0);
		}
		if (num)
		{
			jECALPKCGAH.PMBALALCBJD(IAJDEGIHEDP.BMKMIMGDCLN);
		}
	}

	public void BMKIFNNPDNC()
	{
		BMKIFNNPDNC(ENGOPBEEHCJ: false);
	}

	private static bool GGOHPIGLNBP(IPCNLNKGKOJ POGABIHMLNL, bool DAACHNKEJDM, LIPHGEHPLDJ BIPMJBNFLCE, uint OMJOCAAJNGL)
	{
		if (OMJOCAAJNGL == 0)
		{
			return true;
		}
		AIDEPNELMKP dataById = LKPKEOCIFAI.NCGIKCIFDFP.GetDataById(OMJOCAAJNGL);
		if (dataById != null)
		{
			return dataById.MJFDHLHKEGI != 1;
		}
		return true;
	}

	private void LLKMDLBHLIO(HMNNDEOKFCD KJLHNJLPNBD, bool DAACHNKEJDM = false, LIPHGEHPLDJ BIPMJBNFLCE = LIPHGEHPLDJ.Dispelled, uint OMJOCAAJNGL = 0u, NOIBENINIII IMJEPJKHLDA = null)
	{
		if (BMPEEOGNBIB.Add(KJLHNJLPNBD))
		{
			BDFCOLAPMEF.Remove(KJLHNJLPNBD);
			KMNEPNLDFAO(IPCNLNKGKOJ.Remove, KJLHNJLPNBD, KJLHNJLPNBD.PEKNBPKFMBB, BIPMJBNFLCE, DAACHNKEJDM, OMJOCAAJNGL, IMJEPJKHLDA);
			KJLHNJLPNBD.CIHOBLAFLGL(BIPMJBNFLCE);
		}
	}

	public void LPLEKFGCNIC(KKGDMPALLHC OCHPJOOGPJG)
	{
		if (HIDAHFILOEB)
		{
			return;
		}
		if (HDBJHBOHDDL.TryGetValue(OCHPJOOGPJG.MCECGOJNAPA, out var value) && !BMPEEOGNBIB.Contains(value))
		{
			int num = value.PLOJGEPEHHL;
			bool flag = !value.EIABMFHFBFI;
			value.OGOCJGMCCCI(OCHPJOOGPJG);
			if (flag)
			{
				ENDBPGGKNJL?.KPOBJBNKLJP(value);
			}
			if (num != OCHPJOOGPJG.CBLHHMLLKCE)
			{
				FKFCIJFOAFO.KPOBJBNKLJP(value);
			}
			IAICDNMBJIE(value.AKFBPHIKGDJ?.NLNIODAMACF ?? 0);
		}
		else
		{
			value = new HMNNDEOKFCD(DNCPDCJEAIG);
			value.FEFCMDCNIAL(OCHPJOOGPJG);
			MGENFCLAJHM(value, DAACHNKEJDM: true);
		}
	}

	public void GFNBPMODLHC(uint JDIOPLGDMBD)
	{
		if (HDBJHBOHDDL.TryGetValue(JDIOPLGDMBD, out var value))
		{
			LLKMDLBHLIO(JDIOPLGDMBD, value.PLOJGEPEHHL, DAACHNKEJDM: true);
		}
	}

	public void PNLGPGHKBDG()
	{
		MBBKNMKKGNO();
	}

	private static void NEEDIACFAKB(Dictionary<uint, int> KOPIEFHPHKJ, List<uint> CJNGNFKPNBF, bool HMPHEPOAIDO)
	{
		if (CJNGNFKPNBF == null)
		{
			return;
		}
		foreach (uint item in CJNGNFKPNBF)
		{
			if (item == 0)
			{
				continue;
			}
			int value2;
			if (HMPHEPOAIDO)
			{
				KOPIEFHPHKJ.TryGetValue(item, out var value);
				KOPIEFHPHKJ.set_Item(item, value + 1);
			}
			else if (KOPIEFHPHKJ.TryGetValue(item, out value2))
			{
				if (value2 <= 1)
				{
					KOPIEFHPHKJ.Remove(item);
				}
				else
				{
					KOPIEFHPHKJ.set_Item(item, value2 - 1);
				}
			}
		}
	}

	private void MDOACNHOOIO(HMNNDEOKFCD OCHPJOOGPJG)
	{
		uint num = OCHPJOOGPJG.AKFBPHIKGDJ?.NLNIODAMACF ?? 0;
		if (num != 0 && OMFPGCHHAAN.TryGetValue(num, out var value))
		{
			value.Remove(OCHPJOOGPJG);
			if (value.Count == 0)
			{
				OMFPGCHHAAN.Remove(num);
			}
			IAICDNMBJIE(num);
		}
	}

	public void FGEMEAAKNNJ(float PHLIBECGKMO)
	{
		JBBFHNJHNOJ();
		IMFPBBMDMCG();
	}

	public bool DLOCKPDAGCO(uint CGCPOKBPJLJ)
	{
		if (!OMFPGCHHAAN.TryGetValue(CGCPOKBPJLJ, out var value))
		{
			return false;
		}
		foreach (HMNNDEOKFCD item in value)
		{
			if (item.AKFBPHIKGDJ != null && item.AKFBPHIKGDJ.NLNIODAMACF == CGCPOKBPJLJ && item.JHPBPHNNDNB && item.PLOJGEPEHHL > 0)
			{
				return true;
			}
		}
		return false;
	}

	private void LLKMDLBHLIO(uint JDIOPLGDMBD, int CCFNJIAIHMB, bool DAACHNKEJDM, uint OMJOCAAJNGL = 0u, NOIBENINIII IMJEPJKHLDA = null)
	{
		if (!HDBJHBOHDDL.TryGetValue(JDIOPLGDMBD, out var value) || BMPEEOGNBIB.Contains(value))
		{
			return;
		}
		if (DAACHNKEJDM)
		{
			LLKMDLBHLIO(value, DAACHNKEJDM: true);
			return;
		}
		value.LIABOFBOIJE();
		int num = ((CCFNJIAIHMB > 0) ? CCFNJIAIHMB : value.PLOJGEPEHHL);
		bool flag = value.JGELFPBBMKF(-num);
		if (flag)
		{
			FKFCIJFOAFO.KPOBJBNKLJP(value);
			IAICDNMBJIE(value.AKFBPHIKGDJ?.NLNIODAMACF ?? 0);
		}
		if (value.CJFFAAECAPD <= 0)
		{
			LLKMDLBHLIO(value, DAACHNKEJDM: false, LIPHGEHPLDJ.Dispelled, OMJOCAAJNGL, IMJEPJKHLDA);
		}
		else if (flag || OMJOCAAJNGL != 0)
		{
			KMNEPNLDFAO(IPCNLNKGKOJ.Update, value, value.PEKNBPKFMBB, LIPHGEHPLDJ.Expired, DAACHNKEJDM: false, OMJOCAAJNGL, IMJEPJKHLDA);
		}
	}

	private void BMKIFNNPDNC(bool ENGOPBEEHCJ)
	{
		if (HIDAHFILOEB)
		{
			return;
		}
		HIDAHFILOEB = true;
		try
		{
			HashSet<HMNNDEOKFCD> hashSet = new HashSet<HMNNDEOKFCD>(HDBJHBOHDDL.Values);
			hashSet.UnionWith(BCIFOJOMEGP);
			hashSet.UnionWith(BDFCOLAPMEF);
			hashSet.UnionWith(BMPEEOGNBIB);
			List<uint> list = new List<uint>(OMFPGCHHAAN.Keys);
			BDFCOLAPMEF.Clear();
			BMPEEOGNBIB.Clear();
			BCIFOJOMEGP.Clear();
			HDBJHBOHDDL.Clear();
			JHNKJMGPMHI.Clear();
			ACGNECEBAKJ.Clear();
			NNNNJLJBEIG.Clear();
			OMEJCAJCKGM.Clear();
			OMFPGCHHAAN.Clear();
			foreach (HMNNDEOKFCD item in hashSet)
			{
				item.CIHOBLAFLGL(LIPHGEHPLDJ.Dispelled, HGJHFBHHLCE: false);
				if (ENGOPBEEHCJ)
				{
					OENGHHJDOAL.KPOBJBNKLJP(item);
				}
			}
			foreach (uint item2 in list)
			{
				IAICDNMBJIE(item2);
			}
		}
		finally
		{
			HIDAHFILOEB = false;
		}
	}

	private void EEIJGDIEBAJ()
	{
		BMKIFNNPDNC(ENGOPBEEHCJ: true);
	}

	public void AICGDHBOOMO(uint OHIEAEDCIGB, uint CPMIKNACCMH)
	{
		JBBFHNJHNOJ();
		foreach (HMNNDEOKFCD item in BCIFOJOMEGP)
		{
			if (!BMPEEOGNBIB.Contains(item) && !item.AICGDHBOOMO(OHIEAEDCIGB))
			{
				LLKMDLBHLIO(item, DAACHNKEJDM: false, LIPHGEHPLDJ.Expired);
			}
		}
		IMFPBBMDMCG();
		HNGMPHLDEMC();
	}

	private bool PJNBEOHFODK(HMNNDEOKFCD KJLHNJLPNBD)
	{
		if (JHNKJMGPMHI.ContainsKey(KJLHNJLPNBD.MCECGOJNAPA))
		{
			return true;
		}
		uint num = KJLHNJLPNBD.AKFBPHIKGDJ?.NLNIODAMACF ?? 0;
		if (num != 0 && ACGNECEBAKJ.ContainsKey(num))
		{
			return true;
		}
		return KJLHNJLPNBD.NDAFLGOHGCP();
	}

	public override void GCOIBHGFMOC()
	{
		BMKIFNNPDNC();
		ENDBPGGKNJL.CLKGDNFMIEO();
		OENGHHJDOAL.CLKGDNFMIEO();
		FKFCIJFOAFO.CLKGDNFMIEO();
		JIKNNAGFGJO.CLKGDNFMIEO();
	}

	internal HMNNDEOKFCD MGENFCLAJHM(JHKKLBHNJEL OCHPJOOGPJG, out MJJODNNGDNI IIPAADMMDJH)
	{
		IIPAADMMDJH = null;
		if (HIDAHFILOEB || ENMMDFKOBEK(OCHPJOOGPJG.MCECGOJNAPA))
		{
			return null;
		}
		uint num = ((OCHPJOOGPJG.DIFODMKJDCG == KKIBAKJBOII.Skill) ? OCHPJOOGPJG.PMFHNCIIDAG : 0u);
		JJBPLKFAJEL dataById = LKPKEOCIFAI.OHHKJNKPPLD.GetDataById(OCHPJOOGPJG.MCECGOJNAPA, ignoreEmpty: true);
		if (dataById != null && dataById.NLNIODAMACF != 0 && OMFPGCHHAAN.TryGetValue(dataById.NLNIODAMACF, out var value))
		{
			List<HMNNDEOKFCD> list = null;
			foreach (HMNNDEOKFCD item in value)
			{
				if (item.AKFBPHIKGDJ == null || BMPEEOGNBIB.Contains(item))
				{
					continue;
				}
				if (item.AKFBPHIKGDJ.PNENHJNNDGN > dataById.PNENHJNNDGN)
				{
					return null;
				}
				if (item.AKFBPHIKGDJ.PNENHJNNDGN < dataById.PNENHJNNDGN)
				{
					if (list == null)
					{
						list = new List<HMNNDEOKFCD>();
					}
					list.Add(item);
				}
			}
			if (list != null)
			{
				foreach (HMNNDEOKFCD item2 in list)
				{
					LLKMDLBHLIO(item2, DAACHNKEJDM: false, LIPHGEHPLDJ.Dispelled, num, OCHPJOOGPJG.LOHJAGBDEKK);
				}
			}
		}
		if (HDBJHBOHDDL.TryGetValue(OCHPJOOGPJG.MCECGOJNAPA, out var value2) && !BMPEEOGNBIB.Contains(value2))
		{
			int num2 = value2.PLOJGEPEHHL;
			uint[] dENGGENPBLG = value2.CDPIJCLLHKM();
			value2.OGPNFBIMKID();
			bool flag = value2.JGELFPBBMKF(OCHPJOOGPJG.PLOJGEPEHHL, OCHPJOOGPJG.GJIOAGGGBPM);
			if (flag)
			{
				FKFCIJFOAFO.KPOBJBNKLJP(value2);
				IAICDNMBJIE(value2.AKFBPHIKGDJ?.NLNIODAMACF ?? 0);
			}
			MJJODNNGDNI mJJODNNGDNI = new MJJODNNGDNI(this, value2, value2.PLOJGEPEHHL - num2, dENGGENPBLG, value2.CDPIJCLLHKM());
			if ((!flag && num == 0) || !KMNEPNLDFAO(IPCNLNKGKOJ.Add, value2, value2.PEKNBPKFMBB, LIPHGEHPLDJ.Expired, DAACHNKEJDM: false, num, OCHPJOOGPJG.LOHJAGBDEKK, mJJODNNGDNI))
			{
				IIPAADMMDJH = mJJODNNGDNI;
			}
		}
		else
		{
			value2 = new HMNNDEOKFCD(DNCPDCJEAIG);
			value2.FEFCMDCNIAL(OCHPJOOGPJG);
			IIPAADMMDJH = MGENFCLAJHM(value2);
		}
		return value2;
	}

	private void HNGMPHLDEMC()
	{
		foreach (HMNNDEOKFCD item in BCIFOJOMEGP)
		{
			APGFJFDKKEO(item);
		}
		foreach (HMNNDEOKFCD item2 in BDFCOLAPMEF)
		{
			if (!BCIFOJOMEGP.Contains(item2))
			{
				APGFJFDKKEO(item2);
			}
		}
	}

	public HMNNDEOKFCD OMBEDLLEOMM(uint JDIOPLGDMBD)
	{
		if (HDBJHBOHDDL.TryGetValue(JDIOPLGDMBD, out var value))
		{
			return value;
		}
		return null;
	}

	public void DFKAKKKNFME(uint JDIOPLGDMBD, bool PPHIDOPBEJG, bool DBBNKDDFAOC = true)
	{
		if (JDIOPLGDMBD == 0)
		{
			return;
		}
		if (PPHIDOPBEJG)
		{
			JHNKJMGPMHI.TryGetValue(JDIOPLGDMBD, out var value);
			JHNKJMGPMHI.set_Item(JDIOPLGDMBD, value + 1);
		}
		else
		{
			if (!JHNKJMGPMHI.TryGetValue(JDIOPLGDMBD, out var value2))
			{
				return;
			}
			if (value2 <= 1)
			{
				JHNKJMGPMHI.Remove(JDIOPLGDMBD);
			}
			else
			{
				JHNKJMGPMHI.set_Item(JDIOPLGDMBD, value2 - 1);
			}
		}
		if (DBBNKDDFAOC)
		{
			HNGMPHLDEMC();
		}
	}

	public void LLKMDLBHLIO(uint JDIOPLGDMBD, int CCFNJIAIHMB, uint OMJOCAAJNGL = 0u, NOIBENINIII IMJEPJKHLDA = null)
	{
		LLKMDLBHLIO(JDIOPLGDMBD, CCFNJIAIHMB, DAACHNKEJDM: false, OMJOCAAJNGL, IMJEPJKHLDA);
	}

	public void BEMBALCMCID(IEnumerable<MEJIDMNBFLE> MJCKAFAFJCH)
	{
		EEIJGDIEBAJ();
		if (MJCKAFAFJCH == null)
		{
			return;
		}
		foreach (MEJIDMNBFLE item in MJCKAFAFJCH)
		{
			foreach (KKGDMPALLHC item2 in item.DIKIAIPKKEG)
			{
				LPLEKFGCNIC(item2);
			}
		}
		JBBFHNJHNOJ();
	}

	private bool ENMMDFKOBEK(uint JDIOPLGDMBD)
	{
		if (NNNNJLJBEIG.ContainsKey(JDIOPLGDMBD))
		{
			return true;
		}
		if (OMEJCAJCKGM.Count == 0)
		{
			return false;
		}
		JJBPLKFAJEL dataById = LKPKEOCIFAI.OHHKJNKPPLD.GetDataById(JDIOPLGDMBD, ignoreEmpty: true);
		if (dataById != null && dataById.NLNIODAMACF != 0)
		{
			return OMEJCAJCKGM.ContainsKey(dataById.NLNIODAMACF);
		}
		return false;
	}

	internal bool LNHOBFAEBAI(HMNNDEOKFCD OCHPJOOGPJG)
	{
		if (OCHPJOOGPJG == null || KAMJGIKJPIL(OCHPJOOGPJG.MCECGOJNAPA) != OCHPJOOGPJG || !OCHPJOOGPJG.HFKGLBEOGBM())
		{
			return false;
		}
		KMNEPNLDFAO(IPCNLNKGKOJ.Update, OCHPJOOGPJG, OCHPJOOGPJG.PEKNBPKFMBB);
		return true;
	}

	public void HOIKHNLECJP(uint COMOPPJNCBP, int CCFNJIAIHMB, uint OMJOCAAJNGL = 0u, NOIBENINIII IMJEPJKHLDA = null)
	{
		if (CCFNJIAIHMB <= 0)
		{
			return;
		}
		if (IJHKCMFHHFA.Count > 0)
		{
			IJHKCMFHHFA.Clear();
		}
		foreach (HMNNDEOKFCD item2 in BCIFOJOMEGP)
		{
			if (item2.AKFBPHIKGDJ.PAPJDGEPNMB == COMOPPJNCBP && !BMPEEOGNBIB.Contains(item2))
			{
				IJHKCMFHHFA.Add(item2);
			}
		}
		if (IJHKCMFHHFA.Count == 0)
		{
			return;
		}
		int num = ((CCFNJIAIHMB >= IJHKCMFHHFA.Count) ? IJHKCMFHHFA.Count : CCFNJIAIHMB);
		HashSet<int> hashSet = new HashSet<int>();
		int num2 = 0;
		while (hashSet.Count < num)
		{
			int item = Random.Range(0, IJHKCMFHHFA.Count);
			if (!hashSet.Contains(item))
			{
				hashSet.Add(item);
			}
			num2++;
			if (num2 > 50)
			{
				break;
			}
		}
		foreach (int item3 in hashSet)
		{
			LLKMDLBHLIO(IJHKCMFHHFA.get_Item(item3).MCECGOJNAPA, 0, OMJOCAAJNGL, IMJEPJKHLDA);
		}
		IJHKCMFHHFA.Clear();
	}

	private void NEAGGELPLLJ(HMNNDEOKFCD IMJEPJKHLDA)
	{
		CABDMMMIJPO(IMJEPJKHLDA, PPHIDOPBEJG: true);
	}

	public void HGAEIPJKLKM(uint JDIOPLGDMBD, int GEHEJEKGCGI)
	{
		if (HDBJHBOHDDL.TryGetValue(JDIOPLGDMBD, out var value) && !BMPEEOGNBIB.Contains(value))
		{
			int num = GEHEJEKGCGI - value.PLOJGEPEHHL;
			if (num != 0 && value.JGELFPBBMKF(num))
			{
				FKFCIJFOAFO.KPOBJBNKLJP(value);
				IAICDNMBJIE(value.AKFBPHIKGDJ?.NLNIODAMACF ?? 0);
				KMNEPNLDFAO(IPCNLNKGKOJ.Update, value, value.PEKNBPKFMBB);
			}
		}
	}

	private bool KMNEPNLDFAO(IPCNLNKGKOJ POGABIHMLNL, HMNNDEOKFCD KJLHNJLPNBD, int FOMPNNHJCKD = -1, LIPHGEHPLDJ BIPMJBNFLCE = LIPHGEHPLDJ.Expired, bool DAACHNKEJDM = false, uint OMJOCAAJNGL = 0u, NOIBENINIII IMJEPJKHLDA = null, MJJODNNGDNI IAJDEGIHEDP = null)
	{
		if (!BNKGPMKKJCN(POGABIHMLNL, DAACHNKEJDM, BIPMJBNFLCE, OMJOCAAJNGL))
		{
			return false;
		}
		bool flag = OMJOCAAJNGL != 0;
		NOIBENINIII nOIBENINIII = (flag ? (IMJEPJKHLDA ?? KJLHNJLPNBD.FOGGPDJOKBP) : KJLHNJLPNBD.FOGGPDJOKBP);
		KKIBAKJBOII jIOGAHLDAJJ = (flag ? KKIBAKJBOII.Skill : KJLHNJLPNBD.DIFODMKJDCG);
		uint jCHOMONDHAK = (flag ? OMJOCAAJNGL : KJLHNJLPNBD.PMFHNCIIDAG);
		IFDFPIGHBAG.LBNEBCGOFEG<MDLPHEPOIMH>()?.FEFCMDCNIAL(POGABIHMLNL, KJLHNJLPNBD.MCECGOJNAPA, nOIBENINIII?.EJNJEKKMDMC ?? 0, DNCPDCJEAIG.EJNJEKKMDMC, KJLHNJLPNBD.PLOJGEPEHHL, jIOGAHLDAJJ, jCHOMONDHAK, FOMPNNHJCKD, BIPMJBNFLCE).DOCKOPHFPBB(IAJDEGIHEDP).KACFPBGMEPG();
		return true;
	}

	private static bool MMBGBCPLOBC(IPCNLNKGKOJ POGABIHMLNL, bool DAACHNKEJDM, LIPHGEHPLDJ BIPMJBNFLCE, uint OMJOCAAJNGL)
	{
		if (POGABIHMLNL == IPCNLNKGKOJ.Remove)
		{
			return BIPMJBNFLCE != LIPHGEHPLDJ.Expired;
		}
		return true;
	}

	private void LIDMGMJMHDF(HMNNDEOKFCD IMJEPJKHLDA)
	{
		CABDMMMIJPO(IMJEPJKHLDA, PPHIDOPBEJG: false);
	}

	public void ENNLADGPKPG()
	{
		if (DNCPDCJEAIG.HCGBDHCOGDF)
		{
			MBBKNMKKGNO();
		}
		else
		{
			EEIJGDIEBAJ();
		}
	}

	public void KPMMOMDKLMP(uint JDIOPLGDMBD, int FANNFMDPCFB)
	{
		HMNNDEOKFCD hMNNDEOKFCD = KAMJGIKJPIL(JDIOPLGDMBD);
		if (hMNNDEOKFCD != null && hMNNDEOKFCD.CMFMNPFPEMG(FANNFMDPCFB))
		{
			KMNEPNLDFAO(IPCNLNKGKOJ.Update, hMNNDEOKFCD, hMNNDEOKFCD.PEKNBPKFMBB);
		}
	}

	public HMNNDEOKFCD MGENFCLAJHM(JHKKLBHNJEL OCHPJOOGPJG)
	{
		MJJODNNGDNI IIPAADMMDJH;
		return MGENFCLAJHM(OCHPJOOGPJG, out IIPAADMMDJH);
	}

	private void CABDMMMIJPO(HMNNDEOKFCD IMJEPJKHLDA, bool PPHIDOPBEJG)
	{
		JJBPLKFAJEL jJBPLKFAJEL = IMJEPJKHLDA.AKFBPHIKGDJ;
		if (jJBPLKFAJEL == null || string.IsNullOrEmpty(jJBPLKFAJEL.DLOHKKKHMDM))
		{
			return;
		}
		string[] array = jJBPLKFAJEL.DLOHKKKHMDM.Split(',');
		foreach (string text in array)
		{
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			string[] array2 = text.Split(':');
			if (array2.Length >= 2 && uint.TryParse(array2[0], out var result) && uint.TryParse(array2[1], out var result2))
			{
				switch (result)
				{
				case 1u:
					DFKAKKKNFME(result2, PPHIDOPBEJG, DBBNKDDFAOC: false);
					break;
				case 2u:
					AJGDDFDOLBL(result2, PPHIDOPBEJG, DBBNKDDFAOC: false);
					break;
				}
			}
		}
		HNGMPHLDEMC();
	}

	private void IMFPBBMDMCG()
	{
		if (BMPEEOGNBIB.Count == 0)
		{
			return;
		}
		foreach (HMNNDEOKFCD item in new List<HMNNDEOKFCD>(BMPEEOGNBIB))
		{
			if (BCIFOJOMEGP.Remove(item))
			{
				LIDMGMJMHDF(item);
			}
			if (HDBJHBOHDDL.TryGetValue(item.MCECGOJNAPA, out var value) && value == item)
			{
				HDBJHBOHDDL.Remove(item.MCECGOJNAPA);
			}
			MDOACNHOOIO(item);
			OENGHHJDOAL.KPOBJBNKLJP(item);
			BMPEEOGNBIB.Remove(item);
		}
		HNGMPHLDEMC();
	}

	private static bool IBKPNLPANOG(IPCNLNKGKOJ POGABIHMLNL, bool DAACHNKEJDM, LIPHGEHPLDJ BIPMJBNFLCE, uint OMJOCAAJNGL)
	{
		return !DAACHNKEJDM;
	}

	public int CPBNDLCFFPL(List<HMNNDEOKFCD> PIDKCNDGKEF)
	{
		if (PIDKCNDGKEF == null)
		{
			return 0;
		}
		PIDKCNDGKEF.Clear();
		foreach (HMNNDEOKFCD item in BCIFOJOMEGP)
		{
			PIDKCNDGKEF.Add(item);
		}
		return PIDKCNDGKEF.Count;
	}

	private void IAICDNMBJIE(uint DONIJOKCEHD)
	{
		if (DONIJOKCEHD != 0)
		{
			JIKNNAGFGJO.KPOBJBNKLJP(DONIJOKCEHD);
		}
	}

	public List<HMNNDEOKFCD> NLDKNOOAPGI(uint CGCPOKBPJLJ)
	{
		if (OMFPGCHHAAN.TryGetValue(CGCPOKBPJLJ, out var value))
		{
			return value;
		}
		return null;
	}

	private void APGFJFDKKEO(HMNNDEOKFCD KJLHNJLPNBD)
	{
		if (!BMPEEOGNBIB.Contains(KJLHNJLPNBD))
		{
			bool flag = !PJNBEOHFODK(KJLHNJLPNBD);
			if (KJLHNJLPNBD.JHPBPHNNDNB != flag)
			{
				KJLHNJLPNBD.ABDJHMBFMBN(flag);
				IAICDNMBJIE(KJLHNJLPNBD.AKFBPHIKGDJ?.NLNIODAMACF ?? 0);
			}
		}
	}

	public void AJGDDFDOLBL(uint CGCPOKBPJLJ, bool PPHIDOPBEJG, bool DBBNKDDFAOC = true)
	{
		if (CGCPOKBPJLJ == 0)
		{
			return;
		}
		if (PPHIDOPBEJG)
		{
			ACGNECEBAKJ.TryGetValue(CGCPOKBPJLJ, out var value);
			ACGNECEBAKJ.set_Item(CGCPOKBPJLJ, value + 1);
		}
		else
		{
			if (!ACGNECEBAKJ.TryGetValue(CGCPOKBPJLJ, out var value2))
			{
				return;
			}
			if (value2 <= 1)
			{
				ACGNECEBAKJ.Remove(CGCPOKBPJLJ);
			}
			else
			{
				ACGNECEBAKJ.set_Item(CGCPOKBPJLJ, value2 - 1);
			}
		}
		if (DBBNKDDFAOC)
		{
			HNGMPHLDEMC();
		}
	}

	internal HMNNDEOKFCD KAMJGIKJPIL(uint JDIOPLGDMBD)
	{
		if (HDBJHBOHDDL.TryGetValue(JDIOPLGDMBD, out var value) && !BMPEEOGNBIB.Contains(value))
		{
			return value;
		}
		return null;
	}

	private MJJODNNGDNI MGENFCLAJHM(HMNNDEOKFCD KJLHNJLPNBD, bool DAACHNKEJDM = false)
	{
		KJLHNJLPNBD.OGPNFBIMKID();
		HDBJHBOHDDL.set_Item(KJLHNJLPNBD.MCECGOJNAPA, KJLHNJLPNBD);
		BDFCOLAPMEF.Add(KJLHNJLPNBD);
		KJLHNJLPNBD.ABDJHMBFMBN(!PJNBEOHFODK(KJLHNJLPNBD));
		KJLHNJLPNBD.Start();
		HCNOJEAKDOE(KJLHNJLPNBD);
		if (DAACHNKEJDM)
		{
			return null;
		}
		uint oMJOCAAJNGL = ((KJLHNJLPNBD.DIFODMKJDCG == KKIBAKJBOII.Skill) ? KJLHNJLPNBD.PMFHNCIIDAG : 0u);
		MJJODNNGDNI mJJODNNGDNI = new MJJODNNGDNI(this, KJLHNJLPNBD, KJLHNJLPNBD.PLOJGEPEHHL, null, null);
		if (!KMNEPNLDFAO(IPCNLNKGKOJ.Add, KJLHNJLPNBD, KJLHNJLPNBD.PEKNBPKFMBB, LIPHGEHPLDJ.Expired, DAACHNKEJDM: false, oMJOCAAJNGL, null, mJJODNNGDNI))
		{
			return mJJODNNGDNI;
		}
		return null;
	}

	public int DONMHMNHKMO(uint COMOPPJNCBP)
	{
		int num = 0;
		foreach (HMNNDEOKFCD value in HDBJHBOHDDL.Values)
		{
			if (value.AKFBPHIKGDJ != null && value.AKFBPHIKGDJ.PAPJDGEPNMB == COMOPPJNCBP && value.PLOJGEPEHHL > 0 && !BMPEEOGNBIB.Contains(value))
			{
				num++;
			}
		}
		return num;
	}

	private bool BNKGPMKKJCN(IPCNLNKGKOJ POGABIHMLNL, bool DAACHNKEJDM, LIPHGEHPLDJ BIPMJBNFLCE, uint OMJOCAAJNGL)
	{
		foreach (FLGPCCJDDOM item in FNFHFBGLBFA)
		{
			if (!item(POGABIHMLNL, DAACHNKEJDM, BIPMJBNFLCE, OMJOCAAJNGL))
			{
				return false;
			}
		}
		return true;
	}

	internal void ECIIACNPODA(List<uint> ECIEEIFPAII, List<uint> DAFCIHJAFLM, bool HMPHEPOAIDO)
	{
		NEEDIACFAKB(NNNNJLJBEIG, ECIEEIFPAII, HMPHEPOAIDO);
		NEEDIACFAKB(OMEJCAJCKGM, DAFCIHJAFLM, HMPHEPOAIDO);
	}
}
