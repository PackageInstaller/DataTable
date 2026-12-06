using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class AMKGKOGLAGF : global::ANCBEFNHEDD<BFHFPAOIPCP>, EFLHNFKDIHH
{
	[CompilerGenerated]
	private sealed class BAGJCLOHLIH
	{
		public AMKGKOGLAGF _003C_003E4__this;

		public OKAMLMKPLPG item;

		public GHOPJIEINBE eventItem;

		public LCBFFIOHIHL attackItem;

		internal void BLEMOMHKHIN()
		{
			_003C_003E4__this.HBCLDGGDBLJ.Remove(eventItem);
		}

		public BAGJCLOHLIH()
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

		internal void JLACIOPALJG()
		{
			_003C_003E4__this.FGDILMNJHBL.Remove(item);
		}

		internal void GGBGPLKOECI()
		{
			_003C_003E4__this.GFHDCGDHGAK.Remove(attackItem);
		}
	}

	private OKAMLMKPLPG LLJCPFAOEFJ;

	private Dictionary<uint, OKAMLMKPLPG> JAOMNEJNMEK = new Dictionary<uint, OKAMLMKPLPG>();

	private Dictionary<uint, GHOPJIEINBE> EHLCIILGKNE = new Dictionary<uint, GHOPJIEINBE>();

	private Dictionary<uint, LCBFFIOHIHL> IEBDMIKIACI = new Dictionary<uint, LCBFFIOHIHL>();

	private readonly HashSet<OKAMLMKPLPG> FGDILMNJHBL = new HashSet<OKAMLMKPLPG>();

	private readonly HashSet<GHOPJIEINBE> HBCLDGGDBLJ = new HashSet<GHOPJIEINBE>();

	private readonly HashSet<LCBFFIOHIHL> GFHDCGDHGAK = new HashSet<LCBFFIOHIHL>();

	private static AMKGKOGLAGF EPGBNJAPBAE;

	private bool PDMFCJDJNOH;

	public override void OONPKLNIDAK()
	{
		GJHLMEAGIJD();
		base.OONPKLNIDAK();
	}

	private void LIAMGOPOGPH(NOIBENINIII DKCCIKDMMLJ)
	{
		FHKMCLOJIBG fHKMCLOJIBG = DKCCIKDMMLJ.KOLPLDHJBPC?.LJLEALOFAFO;
		if (fHKMCLOJIBG != null && fHKMCLOJIBG.MBPPEJKHOEG)
		{
			uint key = DKCCIKDMMLJ.DECAHODEMEC;
			if (!JAOMNEJNMEK.TryGetValue(key, out var value))
			{
				value = AJEIKDPGGEK.HKBCHDBBDND();
				JAOMNEJNMEK.Add(key, value);
			}
			value.LLKKLGIOMMI(DKCCIKDMMLJ);
		}
	}

	private void GFMFPBDIBDH(NOIBENINIII DKCCIKDMMLJ)
	{
		uint num = DKCCIKDMMLJ.EECLMFDFDOC?.AKFBPHIKGDJ.MBFMPGDLIKN ?? 0;
		if (num == 0)
		{
			return;
		}
		KKIDELNELBM dataById = LKPKEOCIFAI.AANFAPLBELO.GetDataById(num);
		if (dataById == null || dataById.HOBCJMLODFI == 0)
		{
			return;
		}
		FHKMCLOJIBG fHKMCLOJIBG = DKCCIKDMMLJ.KOLPLDHJBPC?.LJLEALOFAFO;
		if (fHKMCLOJIBG != null && fHKMCLOJIBG.KELBPMLGAHE)
		{
			uint key = DKCCIKDMMLJ.DECAHODEMEC;
			if (!IEBDMIKIACI.TryGetValue(key, out var value))
			{
				value = AJEIKDPGGEK.NFKGNOHJLDP();
				IEBDMIKIACI.Add(key, value);
			}
			value.LLKKLGIOMMI(DKCCIKDMMLJ);
		}
	}

	private void HONDFEPNGGF()
	{
		foreach (GHOPJIEINBE value in EHLCIILGKNE.Values)
		{
			value.HONDFEPNGGF();
		}
	}

	public void IDEDHPLLMMC()
	{
		PMNDGJJMIOH pMNDGJJMIOH = DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK;
		pMNDGJJMIOH.PNNOCLNCJMC.MKLNJNKBMMD.MODICEEOPPK(PBEGIDNOFKI);
		pMNDGJJMIOH.PNNOCLNCJMC.CKDFDCBGAEM.MODICEEOPPK(FDGGOBFKJKC);
	}

	public override void CBNHIAGIGNK()
	{
		GJHLMEAGIJD();
	}

	private void GKAKGENMOGH(NOIBENINIII DKCCIKDMMLJ)
	{
		LIAMGOPOGPH(DKCCIKDMMLJ);
		KGMDPAHFFEA(DKCCIKDMMLJ);
		GFMFPBDIBDH(DKCCIKDMMLJ);
	}

	private void JBEOMPGEAOK()
	{
		if (!PDMFCJDJNOH)
		{
			PDMFCJDJNOH = true;
			BHFJEOOGDDK.GAANNDBMILB.BKLNOBHICGJ(GAANNDBMILB);
			BHFJEOOGDDK.PEMFMLEEJDL.BKLNOBHICGJ(HONDFEPNGGF);
			BHFJEOOGDDK.CDJMABNCJGJ.BKLNOBHICGJ(HONDFEPNGGF);
			BHFJEOOGDDK.JCLKIFIJIJN.BKLNOBHICGJ(HONDFEPNGGF);
		}
	}

	public void KEPCFEKAHOD()
	{
		PMNDGJJMIOH pMNDGJJMIOH = DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK;
		pMNDGJJMIOH.PNNOCLNCJMC.MKLNJNKBMMD.BKLNOBHICGJ(PBEGIDNOFKI);
		pMNDGJJMIOH.PNNOCLNCJMC.CKDFDCBGAEM.BKLNOBHICGJ(FDGGOBFKJKC);
	}

	private void FDGGOBFKJKC(NOIBENINIII DKCCIKDMMLJ, bool BBIDFCCAKMM)
	{
		if (JAOMNEJNMEK.TryGetValue(DKCCIKDMMLJ.DECAHODEMEC, out var value))
		{
			value.MLOGMAKDOEA(BBIDFCCAKMM);
		}
	}

	public override void IMMBAAMFMKB()
	{
		if (PDMFCJDJNOH)
		{
			HONDFEPNGGF();
		}
	}

	private void PDNFCHDDDBL(NOIBENINIII DKCCIKDMMLJ)
	{
		BAGJCLOHLIH CS_0024_003C_003E8__locals16 = new BAGJCLOHLIH();
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		uint key = DKCCIKDMMLJ.DECAHODEMEC;
		if (JAOMNEJNMEK.TryGetValue(key, out CS_0024_003C_003E8__locals16.item))
		{
			FGDILMNJHBL.Add(CS_0024_003C_003E8__locals16.item);
			AJEIKDPGGEK.MPHLDFBIBMG(CS_0024_003C_003E8__locals16.item, () =>
			{
				CS_0024_003C_003E8__locals16._003C_003E4__this.FGDILMNJHBL.Remove(CS_0024_003C_003E8__locals16.item);
			});
			JAOMNEJNMEK.Remove(key);
		}
		if (EHLCIILGKNE.TryGetValue(key, out CS_0024_003C_003E8__locals16.eventItem))
		{
			HBCLDGGDBLJ.Add(CS_0024_003C_003E8__locals16.eventItem);
			AJEIKDPGGEK.MMIOLNKLOCD(CS_0024_003C_003E8__locals16.eventItem, () =>
			{
				CS_0024_003C_003E8__locals16._003C_003E4__this.HBCLDGGDBLJ.Remove(CS_0024_003C_003E8__locals16.eventItem);
			});
			EHLCIILGKNE.Remove(key);
		}
		if (IEBDMIKIACI.TryGetValue(key, out CS_0024_003C_003E8__locals16.attackItem))
		{
			GFHDCGDHGAK.Add(CS_0024_003C_003E8__locals16.attackItem);
			AJEIKDPGGEK.FDOHHKKBIIN(CS_0024_003C_003E8__locals16.attackItem, () =>
			{
				CS_0024_003C_003E8__locals16._003C_003E4__this.GFHDCGDHGAK.Remove(CS_0024_003C_003E8__locals16.attackItem);
			});
			IEBDMIKIACI.Remove(key);
		}
	}

	public void IFEOEGOLKAI()
	{
		foreach (OKAMLMKPLPG value in JAOMNEJNMEK.Values)
		{
			value.KBIEPEIGKDF();
		}
		foreach (GHOPJIEINBE value2 in EHLCIILGKNE.Values)
		{
			value2.KBIEPEIGKDF();
		}
		foreach (LCBFFIOHIHL value3 in IEBDMIKIACI.Values)
		{
			value3.KBIEPEIGKDF();
		}
	}

	private List<(uint, int)> HAOMLOMDHNE(List<EKHDPFPMIKK> JHPCNHGMEID)
	{
		if (JHPCNHGMEID == null || JHPCNHGMEID.Count == 0)
		{
			return null;
		}
		List<(uint, int)> list = null;
		foreach (EKHDPFPMIKK item in JHPCNHGMEID)
		{
			if (item.PBNPHDDDOHB == null || item.PBNPHDDDOHB.Count == 0)
			{
				continue;
			}
			for (int i = 0; i < item.PBNPHDDDOHB.Count; i++)
			{
				uint num = item.PBNPHDDDOHB.get_Item(i);
				int num2 = item.CMEMMMLKMOC.get_Item(i);
				if (num != 0 && num2 != 0)
				{
					if (list == null)
					{
						list = new List<(uint, int)>();
					}
					list.Add((num, num2));
				}
			}
		}
		return list;
	}

	private void GJHLMEAGIJD()
	{
		if (PDMFCJDJNOH)
		{
			PDMFCJDJNOH = false;
			BHFJEOOGDDK.GAANNDBMILB.MODICEEOPPK(GAANNDBMILB);
			BHFJEOOGDDK.PEMFMLEEJDL.MODICEEOPPK(HONDFEPNGGF);
			BHFJEOOGDDK.CDJMABNCJGJ.MODICEEOPPK(HONDFEPNGGF);
			BHFJEOOGDDK.JCLKIFIJIJN.MODICEEOPPK(HONDFEPNGGF);
		}
	}

	private void GAANNDBMILB(IFMPPNOEGIK CHKEMPKIOCP, int MFKPKHGPOCK, MEIPFEEBMBE ABPIIJDOEPO)
	{
		if (CHKEMPKIOCP == IFMPPNOEGIK.Backpack)
		{
			HONDFEPNGGF();
		}
	}

	public static void OFFNFILLFHB()
	{
		if (EPGBNJAPBAE == null)
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Guide);
			return;
		}
		int num = 0;
		foreach (OKAMLMKPLPG value in EPGBNJAPBAE.JAOMNEJNMEK.Values)
		{
			if (value.OEDHOLMAHJC())
			{
				num++;
			}
		}
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Guide);
	}

	public override void OHFINPJHGHO(bool LAPECPONGPF)
	{
		JBEOMPGEAOK();
		HONDFEPNGGF();
		foreach (OKAMLMKPLPG value in JAOMNEJNMEK.Values)
		{
			value.HEIOIBOCHLK();
		}
		foreach (GHOPJIEINBE value2 in EHLCIILGKNE.Values)
		{
			value2.HEIOIBOCHLK();
		}
		foreach (LCBFFIOHIHL value3 in IEBDMIKIACI.Values)
		{
			value3.HEIOIBOCHLK();
		}
	}

	private void PBEGIDNOFKI(NOIBENINIII DKCCIKDMMLJ, bool JLLFDNDLELD)
	{
		if (JLLFDNDLELD)
		{
			GKAKGENMOGH(DKCCIKDMMLJ);
		}
		else
		{
			PDNFCHDDDBL(DKCCIKDMMLJ);
		}
	}

	public override void KHKKOIACPJF(BDFKKLCPFGI DMLAAAJAFLL)
	{
		EPGBNJAPBAE = this;
		KEPCFEKAHOD();
		foreach (NOIBENINIII item in DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK.PNNOCLNCJMC.JKMLBEBNMCC)
		{
			GKAKGENMOGH(item);
		}
	}

	public override void FALCDMCOLAO(bool KOIOGLNOFPH)
	{
		GJHLMEAGIJD();
		if (EPGBNJAPBAE == this)
		{
			EPGBNJAPBAE = null;
		}
		IDEDHPLLMMC();
		foreach (OKAMLMKPLPG value in JAOMNEJNMEK.Values)
		{
			value.MHEEICBDOEE();
		}
		foreach (OKAMLMKPLPG item in FGDILMNJHBL)
		{
			item.MHEEICBDOEE();
		}
		foreach (GHOPJIEINBE value2 in EHLCIILGKNE.Values)
		{
			value2.MHEEICBDOEE();
		}
		foreach (GHOPJIEINBE item2 in HBCLDGGDBLJ)
		{
			item2.MHEEICBDOEE();
		}
		foreach (LCBFFIOHIHL value3 in IEBDMIKIACI.Values)
		{
			value3.MHEEICBDOEE();
		}
		foreach (LCBFFIOHIHL item3 in GFHDCGDHGAK)
		{
			item3.MHEEICBDOEE();
		}
		AJEIKDPGGEK.JCIEPCBNPIO();
		AJEIKDPGGEK.DLLNDOAKBKJ();
		AJEIKDPGGEK.BBICLBPECNK();
		JAOMNEJNMEK.Clear();
		EHLCIILGKNE.Clear();
		IEBDMIKIACI.Clear();
		FGDILMNJHBL.Clear();
		HBCLDGGDBLJ.Clear();
		GFHDCGDHGAK.Clear();
	}

	private void KGMDPAHFFEA(NOIBENINIII DKCCIKDMMLJ)
	{
		FHKMCLOJIBG fHKMCLOJIBG = DKCCIKDMMLJ.KOLPLDHJBPC?.LJLEALOFAFO;
		if (fHKMCLOJIBG == null)
		{
			return;
		}
		List<EKHDPFPMIKK> ADKOJCBHAGK = null;
		CFHKLIAJCDN ADKOJCBHAGK2 = null;
		if (!fHKMCLOJIBG.MBPPEJKHOEG)
		{
			return;
		}
		fHKMCLOJIBG.GGEJCJKPBNP.DFDGMMHKHGI.KFEKDACBHJA(ref ADKOJCBHAGK);
		fHKMCLOJIBG.GGEJCJKPBNP.DFDGMMHKHGI.KICPMDMEJON<CFHKLIAJCDN>(out ADKOJCBHAGK2);
		List<(uint, int)> list = HAOMLOMDHNE(ADKOJCBHAGK);
		if ((list != null && list.Count > 0) || ADKOJCBHAGK2 != null)
		{
			uint key = DKCCIKDMMLJ.DECAHODEMEC;
			if (!EHLCIILGKNE.TryGetValue(key, out var value))
			{
				value = AJEIKDPGGEK.KOAPICNALBG();
				EHLCIILGKNE.Add(key, value);
			}
			value.LLKKLGIOMMI(DKCCIKDMMLJ, list, ADKOJCBHAGK2);
		}
	}
}
