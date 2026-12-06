using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class CGKCKCMMIPA
{
	[CompilerGenerated]
	private readonly Dictionary<uint, PKHHCCFIGGL> EHJDILDICML__BackingField;

	public Dictionary<uint, PKHHCCFIGGL> CONMKNPOAPA
	{
		[CompilerGenerated]
		get
		{
			return EHJDILDICML__BackingField;
		}
	}

	public CGKCKCMMIPA()
	{
		EHJDILDICML__BackingField = new Dictionary<uint, PKHHCCFIGGL>();
	}

	public void NNOGEEDJIGN(uint BJKOBKNMBMA, uint BEABJALEGBO)
	{
		PKHHCCFIGGL pKHHCCFIGGL = NGNHMPOIACE(BJKOBKNMBMA);
		PKHHCCFIGGL bHPNAHLMIHE = NGNHMPOIACE(BEABJALEGBO);
		pKHHCCFIGGL.LJKLKBMJIJN(bHPNAHLMIHE);
	}

	private bool MIMLLKMMEBM(PKHHCCFIGGL NMHIDLMLBHE, Dictionary<uint, int> DCNCKLOKFJM)
	{
		DCNCKLOKFJM.set_Item(NMHIDLMLBHE.BJHIGAPDGBP, 1);
		foreach (PKHHCCFIGGL item in NMHIDLMLBHE.ADKHGECBJEB)
		{
			if (DCNCKLOKFJM.get_Item(item.BJHIGAPDGBP) == 1)
			{
				return true;
			}
			if (DCNCKLOKFJM.get_Item(item.BJHIGAPDGBP) == 0 && MIMLLKMMEBM(item, DCNCKLOKFJM))
			{
				return true;
			}
		}
		DCNCKLOKFJM.set_Item(NMHIDLMLBHE.BJHIGAPDGBP, 2);
		return false;
	}

	private PKHHCCFIGGL NGNHMPOIACE(uint IHCHOJFOAAJ)
	{
		if (!CONMKNPOAPA.ContainsKey(IHCHOJFOAAJ))
		{
			CONMKNPOAPA.set_Item(IHCHOJFOAAJ, new PKHHCCFIGGL(IHCHOJFOAAJ));
		}
		return CONMKNPOAPA.get_Item(IHCHOJFOAAJ);
	}

	public bool GFICHDHAEEP()
	{
		Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
		foreach (PKHHCCFIGGL value in CONMKNPOAPA.Values)
		{
			dictionary.set_Item(value.BJHIGAPDGBP, 0);
		}
		foreach (PKHHCCFIGGL value2 in CONMKNPOAPA.Values)
		{
			if (dictionary.get_Item(value2.BJHIGAPDGBP) == 0 && MIMLLKMMEBM(value2, dictionary))
			{
				return true;
			}
		}
		return false;
	}
}
