using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class AJLFHPAOLGG
{
	private LGFAIDCGEPJ BLFOEJILJML;

	[CompilerGenerated]
	private readonly Dictionary<uint, bool> JALAPCPHPGK__BackingField = new Dictionary<uint, bool>();

	[CompilerGenerated]
	private readonly Dictionary<uint, bool> EIABPPCBMJH__BackingField = new Dictionary<uint, bool>();

	[CompilerGenerated]
	private readonly Dictionary<uint, bool> AFKELCAOPPB__BackingField = new Dictionary<uint, bool>();

	[CompilerGenerated]
	private readonly Dictionary<uint, bool> AADDJHNCBJI__BackingField = new Dictionary<uint, bool>();

	private const string NPLJPCJMHIM = "/RogueV2/{0}";

	private const string KPFCBGDHIJG = "Ending/{0}";

	private const string HEGGANIAAKF = "Chip/{0}";

	private const string CHNFPDIBBCD = "Precious/{0}";

	private const string KADPBFCCFFP = "Event/{0}";

	public Dictionary<uint, bool> BOGGAAAKMCA
	{
		[CompilerGenerated]
		get
		{
			return JALAPCPHPGK__BackingField;
		}
	}

	public Dictionary<uint, bool> GDGDELMJCPI
	{
		[CompilerGenerated]
		get
		{
			return EIABPPCBMJH__BackingField;
		}
	}

	public Dictionary<uint, bool> BLEEPHPJDJO
	{
		[CompilerGenerated]
		get
		{
			return AFKELCAOPPB__BackingField;
		}
	}

	public Dictionary<uint, bool> FJJCMIECJCN
	{
		[CompilerGenerated]
		get
		{
			return AADDJHNCBJI__BackingField;
		}
	}

	public void PIPNKOJKDFD(uint IHCHOJFOAAJ)
	{
		if (IHCHOJFOAAJ != 0)
		{
			MPGFMBHOCEL("Ending/{0}", IHCHOJFOAAJ);
		}
	}

	public (int, int) CMLPCPOACCC()
	{
		return (BOGGAAAKMCA.Count, BLFOEJILJML.KJPMIIFBDKC().Count);
	}

	public void EHDJHHDCNCM(uint IHCHOJFOAAJ)
	{
		if (IHCHOJFOAAJ != 0)
		{
			MPGFMBHOCEL("Chip/{0}", IHCHOJFOAAJ);
		}
	}

	public bool DJBHOBIDLLK()
	{
		return AMKHAGPDIGP(0u);
	}

	public void KMPNFHJNCBF(uint IHCHOJFOAAJ)
	{
		foreach (uint item in BLFOEJILJML.OHGKHOBNHHH(IHCHOJFOAAJ))
		{
			if (GINNPFOACJM(item))
			{
				EHDJHHDCNCM(item);
			}
		}
	}

	public void JGIEEEEOJEK()
	{
		foreach (uint key in GDGDELMJCPI.Keys)
		{
			LKGGKMKIDON(key);
		}
	}

	public List<uint> BOIJGMFPOGK()
	{
		List<uint> list = new List<uint>();
		foreach (uint key in BLEEPHPJDJO.Keys)
		{
			if (BLEEPHPJDJO.get_Item(key))
			{
				list.Add(key);
			}
		}
		return list;
	}

	public void MPNFEBACCAI(uint IHCHOJFOAAJ)
	{
		if (IHCHOJFOAAJ != 0)
		{
			MPGFMBHOCEL("Event/{0}", IHCHOJFOAAJ);
		}
	}

	public bool JFBIPGEFIJF(uint IHCHOJFOAAJ)
	{
		if (BLEEPHPJDJO.ContainsKey(IHCHOJFOAAJ))
		{
			return DCMGJEGNOPO("Event/{0}", IHCHOJFOAAJ);
		}
		return false;
	}

	public bool OLJDLGOKKAC(uint IHCHOJFOAAJ)
	{
		if (BLEEPHPJDJO.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return value;
		}
		return false;
	}

	private void MPGFMBHOCEL(string JJHIEGJDPCP)
	{
		PGCDLFJOLEL.JLMFMPLFJFL($"/RogueV2/{JJHIEGJDPCP}", 1);
	}

	public bool HFLAODIJFNJ(uint IHCHOJFOAAJ)
	{
		return FJJCMIECJCN.ContainsKey(IHCHOJFOAAJ);
	}

	public bool BFJDHPKKBJL(uint IHCHOJFOAAJ)
	{
		if (GDGDELMJCPI.ContainsKey(IHCHOJFOAAJ))
		{
			return DCMGJEGNOPO("Precious/{0}", IHCHOJFOAAJ);
		}
		return false;
	}

	public bool JFBBMIBOFBA(uint ABKJENFFECL, uint DHDHCEGLJPO)
	{
		return true;
	}

	public bool HIIEBPJCGFN()
	{
		if (!EDGGADHEBKF() && !DJBHOBIDLLK() && !HMOINLCBFEO())
		{
			return LLGLPMBAPHJ();
		}
		return true;
	}

	public bool HOGGEIMCDPG(uint IHCHOJFOAAJ)
	{
		return OLJDLGOKKAC(IHCHOJFOAAJ);
	}

	public bool AMKHAGPDIGP(uint IHCHOJFOAAJ)
	{
		foreach (uint item in BLFOEJILJML.OHGKHOBNHHH(IHCHOJFOAAJ))
		{
			if (GINNPFOACJM(item))
			{
				return true;
			}
		}
		return false;
	}

	public bool CNLJBBBONOA(uint IHCHOJFOAAJ)
	{
		if (GDGDELMJCPI.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return value;
		}
		return false;
	}

	public void JBPKCCPHNCO(MALOBHBEHJC CBJNHMPKKCN)
	{
		BOGGAAAKMCA.Clear();
		GDGDELMJCPI.Clear();
		BLEEPHPJDJO.Clear();
		FJJCMIECJCN.Clear();
		if (CBJNHMPKKCN == null)
		{
			return;
		}
		if (CBJNHMPKKCN.BOGGAAAKMCA != null)
		{
			foreach (KeyValuePair<uint, bool> item in CBJNHMPKKCN.BOGGAAAKMCA)
			{
				BOGGAAAKMCA.Add(item.Key, item.Value);
			}
		}
		if (CBJNHMPKKCN.GDGDELMJCPI != null)
		{
			foreach (KeyValuePair<uint, bool> item2 in CBJNHMPKKCN.GDGDELMJCPI)
			{
				GDGDELMJCPI.Add(item2.Key, item2.Value);
			}
		}
		if (CBJNHMPKKCN.BLEEPHPJDJO != null)
		{
			foreach (KeyValuePair<uint, bool> item3 in CBJNHMPKKCN.BLEEPHPJDJO)
			{
				BLEEPHPJDJO.Add(item3.Key, item3.Value);
			}
		}
		if (CBJNHMPKKCN.FJJCMIECJCN == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, bool> item4 in CBJNHMPKKCN.FJJCMIECJCN)
		{
			FJJCMIECJCN.Add(item4.Key, item4.Value);
		}
	}

	private bool DCMGJEGNOPO(string BBKGLKJHKAJ, params object[] FJOHFBDLKDH)
	{
		string jJHIEGJDPCP = string.Format(BBKGLKJHKAJ, FJOHFBDLKDH);
		return DCMGJEGNOPO(jJHIEGJDPCP);
	}

	private bool DCMGJEGNOPO(string JJHIEGJDPCP)
	{
		return PGCDLFJOLEL.OOCOIBFDPPE($"/RogueV2/{JJHIEGJDPCP}", 0) == 0;
	}

	public (int, int) BMKFOLIDFEP()
	{
		return (FJJCMIECJCN.Count, BLFOEJILJML.NLOJCNMEIKJ().Count);
	}

	public bool GFBLPCBDFHL(uint IHCHOJFOAAJ)
	{
		if (FJJCMIECJCN.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return value;
		}
		return false;
	}

	public void JBPKCCPHNCO(FGBJBFGGLFA CBJNHMPKKCN)
	{
		switch (CBJNHMPKKCN.IABFELBOBMC)
		{
		case FGBJBFGGLFA.NFCNLPFLIMG.MHMOHKBBMBC.CollectionChip:
		{
			foreach (uint key in CBJNHMPKKCN.PBOAIIHLMIN.Keys)
			{
				BOGGAAAKMCA.set_Item(key, CBJNHMPKKCN.PBOAIIHLMIN[key]);
			}
			break;
		}
		case FGBJBFGGLFA.NFCNLPFLIMG.MHMOHKBBMBC.CollectionPrecious:
		{
			foreach (uint key2 in CBJNHMPKKCN.PBOAIIHLMIN.Keys)
			{
				GDGDELMJCPI.set_Item(key2, CBJNHMPKKCN.PBOAIIHLMIN[key2]);
			}
			break;
		}
		case FGBJBFGGLFA.NFCNLPFLIMG.MHMOHKBBMBC.CollectionEnding:
		{
			foreach (uint key3 in CBJNHMPKKCN.PBOAIIHLMIN.Keys)
			{
				FJJCMIECJCN.set_Item(key3, CBJNHMPKKCN.PBOAIIHLMIN[key3]);
			}
			break;
		}
		case FGBJBFGGLFA.NFCNLPFLIMG.MHMOHKBBMBC.CollectionEvent:
		{
			foreach (uint key4 in CBJNHMPKKCN.PBOAIIHLMIN.Keys)
			{
				BLEEPHPJDJO.set_Item(key4, CBJNHMPKKCN.PBOAIIHLMIN[key4]);
			}
			break;
		}
		}
	}

	public void FGLOCIMOBKM()
	{
		foreach (uint key in BOGGAAAKMCA.Keys)
		{
			EHDJHHDCNCM(key);
		}
	}

	public bool CINHNEOOJGK(uint IHCHOJFOAAJ)
	{
		if (FJJCMIECJCN.ContainsKey(IHCHOJFOAAJ))
		{
			return DCMGJEGNOPO("Ending/{0}", IHCHOJFOAAJ);
		}
		return false;
	}

	public (int, int) GODGHCKMCND()
	{
		return (GDGDELMJCPI.Count, BLFOEJILJML.JHPMNKPCFOM().Count);
	}

	public bool EDGGADHEBKF()
	{
		foreach (bool value in FJJCMIECJCN.Values)
		{
			if (value)
			{
				return true;
			}
		}
		return false;
	}

	public bool IAGMEBGALIO(uint IHCHOJFOAAJ)
	{
		return BLEEPHPJDJO.ContainsKey(IHCHOJFOAAJ);
	}

	public (int, int) BGCCBEACOFK()
	{
		int num = 0;
		List<uint> list = BLFOEJILJML.FKPHDNCIFLB();
		foreach (uint key in BLEEPHPJDJO.Keys)
		{
			if (list.Contains(key))
			{
				num++;
			}
		}
		return (num, BLFOEJILJML.FKPHDNCIFLB().Count);
	}

	public bool OKDKDLOANFM(uint IHCHOJFOAAJ)
	{
		return BOGGAAAKMCA.ContainsKey(IHCHOJFOAAJ);
	}

	public bool HMOINLCBFEO()
	{
		foreach (bool value in GDGDELMJCPI.Values)
		{
			if (value)
			{
				return true;
			}
		}
		return false;
	}

	public AJLFHPAOLGG(LGFAIDCGEPJ OHOBGIGFMNL)
	{
		BLFOEJILJML = OHOBGIGFMNL;
	}

	public bool LOPPEMNAIHE()
	{
		if (FJJCMIECJCN.Count == 0)
		{
			return false;
		}
		foreach (uint item in BLFOEJILJML.NLOJCNMEIKJ())
		{
			if (!FJJCMIECJCN.ContainsKey(item) && LKPKEOCIFAI.DGNPEIAHDAM.GetDataById(item).PBEJLPDBFKO != 2)
			{
				return false;
			}
		}
		return true;
	}

	public bool IPFEKCBKCPK(uint IHCHOJFOAAJ)
	{
		return GFBLPCBDFHL(IHCHOJFOAAJ);
	}

	private void MPGFMBHOCEL(string BBKGLKJHKAJ, params object[] FJOHFBDLKDH)
	{
		string jJHIEGJDPCP = string.Format(BBKGLKJHKAJ, FJOHFBDLKDH);
		MPGFMBHOCEL(jJHIEGJDPCP);
	}

	public bool MGIGGLEGGIL(uint IHCHOJFOAAJ)
	{
		return !GDGDELMJCPI.ContainsKey(IHCHOJFOAAJ);
	}

	public bool GINNPFOACJM(uint IHCHOJFOAAJ)
	{
		if (BOGGAAAKMCA.ContainsKey(IHCHOJFOAAJ))
		{
			return DCMGJEGNOPO("Chip/{0}", IHCHOJFOAAJ);
		}
		return false;
	}

	public bool LLGLPMBAPHJ()
	{
		List<uint> list = BLFOEJILJML.FKPHDNCIFLB();
		foreach (uint key in BLEEPHPJDJO.Keys)
		{
			if (list.Contains(key) && HOGGEIMCDPG(key))
			{
				return true;
			}
		}
		return false;
	}

	public List<uint> AGNNFEFOMAD()
	{
		List<uint> list = new List<uint>();
		foreach (uint key in GDGDELMJCPI.Keys)
		{
			if (GDGDELMJCPI.get_Item(key))
			{
				list.Add(key);
			}
		}
		return list;
	}

	public void LKGGKMKIDON(uint IHCHOJFOAAJ)
	{
		if (IHCHOJFOAAJ != 0)
		{
			MPGFMBHOCEL("Precious/{0}", IHCHOJFOAAJ);
		}
	}
}
