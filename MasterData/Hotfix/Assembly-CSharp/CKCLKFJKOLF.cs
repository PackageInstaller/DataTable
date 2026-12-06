using System.Collections.Generic;

internal sealed class CKCLKFJKOLF : JKHKOJOFLOO
{
	private readonly List<uint> EFFNPFOPEFJ = new List<uint>();

	private readonly List<uint> KIPKECPEHEI = new List<uint>();

	private readonly Dictionary<uint, LEKFMBELDME> NJLEOHMFOEM = new Dictionary<uint, LEKFMBELDME>();

	private readonly Dictionary<uint, CFOAFNKEMCH> OKDBLAMFJDB = new Dictionary<uint, CFOAFNKEMCH>();

	private readonly HashSet<NOIBENINIII> HFACMOPDIGB = new HashSet<NOIBENINIII>();

	private bool FENPBAMCPMP;

	private float ADCLNAACPMP;

	private uint GBDKJIJNIPC;

	private void FDPPGEIMOJE(string CGKKIBMNPAE)
	{
		EFFNPFOPEFJ.Clear();
		KIPKECPEHEI.Clear();
		if (!string.IsNullOrEmpty(CGKKIBMNPAE))
		{
			string[] array = CGKKIBMNPAE.Split(';');
			if (array.Length != 0)
			{
				BBKBLGFELID(array[0], EFFNPFOPEFJ);
			}
			if (array.Length > 1)
			{
				BBKBLGFELID(array[1], KIPKECPEHEI);
			}
		}
	}

	private void EEHNEJECDKC()
	{
		for (int i = 0; i < EFFNPFOPEFJ.Count; i++)
		{
			GMLEPFJKOBN(EFFNPFOPEFJ.get_Item(i));
		}
		for (int j = 0; j < KIPKECPEHEI.Count; j++)
		{
			MJEDAAMENCB(KIPKECPEHEI.get_Item(j));
		}
		FENPBAMCPMP = NJLEOHMFOEM.Count >= EFFNPFOPEFJ.Count && OKDBLAMFJDB.Count >= KIPKECPEHEI.Count;
	}

	public override void FKBEHNIDJED()
	{
		foreach (LEKFMBELDME value in NJLEOHMFOEM.Values)
		{
			if (value != null)
			{
				value.CGPFEIHBEDA -= BPALMOBDJOL;
			}
		}
		NJLEOHMFOEM.Clear();
		OKDBLAMFJDB.Clear();
		HFACMOPDIGB.Clear();
	}

	protected override void AICGDHBOOMO(uint OHIEAEDCIGB, uint CPMIKNACCMH)
	{
		if (!FENPBAMCPMP)
		{
			EEHNEJECDKC();
		}
	}

	protected override void LOJAHJOGHKB()
	{
		EEHNEJECDKC();
	}

	public CKCLKFJKOLF(DHNNPHNHDEF LBAGFFMFJLC)
		: base(LBAGFFMFJLC)
	{
	}

	private void GMLEPFJKOBN(uint OPKGGMEDAML)
	{
		if (!NJLEOHMFOEM.ContainsKey(OPKGGMEDAML) && IMGJCKONECM.EGPOKHLBGIN.KBCPNNHNDLA(OPKGGMEDAML, out var DKCCIKDMMLJ) && DKCCIKDMMLJ.GFPLDNLBCKM != null)
		{
			DKCCIKDMMLJ.GFPLDNLBCKM.CGPFEIHBEDA += BPALMOBDJOL;
			DKCCIKDMMLJ.GFPLDNLBCKM.EPHDMPNNAAB(ADCLNAACPMP);
			NJLEOHMFOEM.set_Item(OPKGGMEDAML, DKCCIKDMMLJ.GFPLDNLBCKM);
		}
	}

	private static void BBKBLGFELID(string OCMBBOHMIPN, List<uint> PLDNADKNAIA)
	{
		if (string.IsNullOrEmpty(OCMBBOHMIPN))
		{
			return;
		}
		string[] array = OCMBBOHMIPN.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			if (uint.TryParse(array[i].Trim(), out var result))
			{
				PLDNADKNAIA.Add(result);
			}
		}
	}

	private void BPALMOBDJOL(uint BELEJMIPJMO)
	{
		HFACMOPDIGB.Clear();
		foreach (CFOAFNKEMCH value in OKDBLAMFJDB.Values)
		{
			value?.AIBANLGPMHI(HFACMOPDIGB, BELEJMIPJMO);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		LNOMHKBHGLK(DHHDCBFEGND);
		FDPPGEIMOJE(CMPBLLLLJFC);
	}

	private void LNOMHKBHGLK(string IBOGKECBFEI)
	{
		ADCLNAACPMP = 0f;
		GBDKJIJNIPC = 407u;
		if (!string.IsNullOrEmpty(IBOGKECBFEI))
		{
			string[] array = IBOGKECBFEI.Split(';');
			if (array.Length != 0 && uint.TryParse(array[0], out var result))
			{
				ADCLNAACPMP = (float)result / 1000f;
			}
			if (array.Length > 1 && uint.TryParse(array[1], out var result2))
			{
				GBDKJIJNIPC = result2;
			}
		}
	}

	private void MJEDAAMENCB(uint OPKGGMEDAML)
	{
		if (!OKDBLAMFJDB.ContainsKey(OPKGGMEDAML) && IMGJCKONECM.EGPOKHLBGIN.KBCPNNHNDLA(OPKGGMEDAML, out var DKCCIKDMMLJ) && DKCCIKDMMLJ.JPDCHDIIHOK != null)
		{
			OKDBLAMFJDB.set_Item(OPKGGMEDAML, DKCCIKDMMLJ.JPDCHDIIHOK);
			DKCCIKDMMLJ.JPDCHDIIHOK.BFHOLCNEEFC(GBDKJIJNIPC);
		}
	}
}
