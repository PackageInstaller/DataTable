using System.Collections.Generic;
using LogEngine;
using UnityEngine;

public abstract class MAIJMBNIEIM<T>
{
	private GBPPAFFPGME IIBAPMFOMCA;

	private List<EDODLFHKHPG> AMOHLHBDGEL = new List<EDODLFHKHPG>(8);

	private List<EDODLFHKHPG> CAMPFIBIAGB = new List<EDODLFHKHPG>(8);

	private int IGGCJOGFCEA;

	protected unsafe static Collider[] DFJGEJEAIEB
	{
		get
		{
			if ((int)(*(double*)(nint)/*Error near IL_0001: Stack underflow*/) == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Read out of bounds.*/;
		}
	}

	protected static RaycastHit[] LBLMIENIEDM => KBEBLHEANKM.LBLMIENIEDM;

	protected MAIJMBNIEIM(GBPPAFFPGME BKAAJALFCPE)
	{
		IIBAPMFOMCA = BKAAJALFCPE;
	}

	public void GCOIBHGFMOC()
	{
		foreach (EDODLFHKHPG item in AMOHLHBDGEL)
		{
			item.OnTriggerExit(FPHBDIAKPAP: false);
		}
		AMOHLHBDGEL.Clear();
		CAMPFIBIAGB.Clear();
	}

	public void IAOOLHKJEIM(T FJOHFBDLKDH)
	{
		IIMNMENPAAL(FJOHFBDLKDH);
	}

	protected abstract void IIMNMENPAAL(T FJOHFBDLKDH);

	protected void PPOLEPAOFEE(Collider KILFPECINGN)
	{
		if (IIBAPMFOMCA.PPOLEPAOFEE(KILFPECINGN, FPHBDIAKPAP: false, out var NMHIDLMLBHE))
		{
			AMOHLHBDGEL.Add(NMHIDLMLBHE);
		}
	}

	protected void CLALIDLLIOC(GEDOJPFMCMG IOJPEFJHEJM)
	{
		EDODLFHKHPG NMHIDLMLBHE;
		if (IOJPEFJHEJM == null)
		{
			LoggerHelper.Error("role is null!");
		}
		else if (IIBAPMFOMCA.CLALIDLLIOC(IOJPEFJHEJM, out NMHIDLMLBHE))
		{
			AMOHLHBDGEL.Add(NMHIDLMLBHE);
		}
	}

	public void NIJCKENBIHJ()
	{
		foreach (EDODLFHKHPG item in CAMPFIBIAGB)
		{
			item.OnTriggerExit(FPHBDIAKPAP: false);
		}
		CAMPFIBIAGB.Clear();
	}

	public void MMBGGAAFHCF()
	{
		NIJCKENBIHJ();
		List<EDODLFHKHPG> aMOHLHBDGEL = AMOHLHBDGEL;
		List<EDODLFHKHPG> cAMPFIBIAGB = CAMPFIBIAGB;
		CAMPFIBIAGB = aMOHLHBDGEL;
		AMOHLHBDGEL = cAMPFIBIAGB;
	}
}
