using System;
using System.Collections.Generic;

public class MBAIELLLPIB
{
	private Dictionary<int, List<BHFILJAOGFE>> ELPCHDDGFPI;

	private HashSet<string> NNHMNBKNOAM;

	public void NHADGMBGJIC(int DCNCKLOKFJM, BHFILJAOGFE BLBAOLKJKLI)
	{
		if (ELPCHDDGFPI == null)
		{
			ELPCHDDGFPI = new Dictionary<int, List<BHFILJAOGFE>>();
		}
		if (NNHMNBKNOAM == null)
		{
			NNHMNBKNOAM = new HashSet<string>();
		}
		if (BLBAOLKJKLI.BIAIIEJMPKO == BCJFNAKFEHD.Trigger && !string.IsNullOrEmpty(BLBAOLKJKLI.BJJOMCGHLOM))
		{
			NNHMNBKNOAM.Add(BLBAOLKJKLI.BJJOMCGHLOM);
		}
		List<BHFILJAOGFE> value = null;
		if (!ELPCHDDGFPI.TryGetValue(DCNCKLOKFJM, out value))
		{
			value = new List<BHFILJAOGFE>();
			ELPCHDDGFPI.Add(DCNCKLOKFJM, value);
		}
		value.Add(BLBAOLKJKLI);
	}

	public HashSet<string> BCDDHNMFBMK()
	{
		return NNHMNBKNOAM;
	}

	public void NHADGMBGJIC<T>(T DCNCKLOKFJM, BHFILJAOGFE BLBAOLKJKLI) where T : Enum
	{
		NHADGMBGJIC(DCNCKLOKFJM.GetHashCode(), BLBAOLKJKLI);
	}

	public bool HPLEJNFMHJN(int DCNCKLOKFJM, out List<BHFILJAOGFE> HOOOEBMAFED)
	{
		if (ELPCHDDGFPI == null)
		{
			HOOOEBMAFED = null;
			return false;
		}
		return ELPCHDDGFPI.TryGetValue(DCNCKLOKFJM, out HOOOEBMAFED);
	}

	public MBAIELLLPIB()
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
