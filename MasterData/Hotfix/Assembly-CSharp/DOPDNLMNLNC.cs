using System;
using System.Collections.Generic;
using LogEngine;
using UnityEngine;

public class DOPDNLMNLNC
{
	private List<AOMBBHDCADF> FOBHBDINAEM = new List<AOMBBHDCADF>();

	private uint AFBMOCCGFBG;

	private int JCDBLMIBHEM;

	private List<uint> CPGLHPAPHPA = new List<uint>();

	private bool NCBKHGNKOIB;

	private Action<int, int> KHGNNIOLECF;

	public void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		if (NCBKHGNKOIB != KGLHBNLBMMA)
		{
			float iMBDBDFDNLH = 1f;
			if (!KGLHBNLBMMA)
			{
				iMBDBDFDNLH = 0f;
			}
			HJKMIFEGAKB(iMBDBDFDNLH);
			NCBKHGNKOIB = KGLHBNLBMMA;
		}
	}

	public void OOBMAFNFHCM()
	{
		foreach (AOMBBHDCADF item in FOBHBDINAEM)
		{
			item.OOBMAFNFHCM();
		}
	}

	public DOPDNLMNLNC(List<Transform> FGLGJCBLGFN)
	{
		foreach (Transform item2 in FGLGJCBLGFN)
		{
			AOMBBHDCADF item = new AOMBBHDCADF(item2, JHLCHFDPPJE);
			FOBHBDINAEM.Add(item);
		}
	}

	public bool NFPCBJLKFBL()
	{
		return NCBKHGNKOIB;
	}

	public void JHLCHFDPPJE(int OJEHODONHGE, int PNCPHAHDGEM)
	{
		if (KHGNNIOLECF != null)
		{
			KHGNNIOLECF(OJEHODONHGE, PNCPHAHDGEM);
		}
	}

	public void CBNHIAGIGNK()
	{
		foreach (AOMBBHDCADF item in FOBHBDINAEM)
		{
			item.CBNHIAGIGNK();
		}
	}

	public void IDODJAGIGHL(Action<int, int> FIHOOIBMDFP)
	{
		KHGNNIOLECF = FIHOOIBMDFP;
	}

	public void OHFINPJHGHO()
	{
		foreach (AOMBBHDCADF item in FOBHBDINAEM)
		{
			item.OHFINPJHGHO();
		}
	}

	public List<AOMBBHDCADF> GLIANBELIHJ()
	{
		return FOBHBDINAEM;
	}

	public void LPGHBBNLIFA(uint LLMDPHCBPKF, List<uint> EJGDIJCKIIA, int NEGDFCHNILB, bool IBKGIMEHCIL = false, bool HOMPIEKPIOP = false)
	{
		AFBMOCCGFBG = LLMDPHCBPKF;
		CPGLHPAPHPA = EJGDIJCKIIA;
		JCDBLMIBHEM = NEGDFCHNILB;
		if (CPGLHPAPHPA.Count == 3)
		{
			for (int i = 0; i <= CPGLHPAPHPA.Count - 1; i++)
			{
				switch (i)
				{
				case 0:
					FOBHBDINAEM.get_Item(0).MPCNKJNKGOL(DONIJOKCEHD: (long)LKPKEOCIFAI.JEDPJBHPDEI.GetDataById(CPGLHPAPHPA.get_Item(i)).DHHMCAOGLEP[0], GLMHFKJLMDP: AFBMOCCGFBG, EJGDIJCKIIA: (int)CPGLHPAPHPA.get_Item(i), NEGDFCHNILB: JCDBLMIBHEM, MFKPKHGPOCK: 1, HOMPIEKPIOP: HOMPIEKPIOP);
					break;
				case 1:
					FOBHBDINAEM.get_Item(2).MPCNKJNKGOL(DONIJOKCEHD: (long)LKPKEOCIFAI.JEDPJBHPDEI.GetDataById(CPGLHPAPHPA.get_Item(i)).DHHMCAOGLEP[0], GLMHFKJLMDP: AFBMOCCGFBG, EJGDIJCKIIA: (int)CPGLHPAPHPA.get_Item(i), NEGDFCHNILB: JCDBLMIBHEM, MFKPKHGPOCK: 3, HOMPIEKPIOP: HOMPIEKPIOP);
					break;
				case 2:
					FOBHBDINAEM.get_Item(1).MPCNKJNKGOL(DONIJOKCEHD: (long)LKPKEOCIFAI.JEDPJBHPDEI.GetDataById(CPGLHPAPHPA.get_Item(i)).DHHMCAOGLEP[0], GLMHFKJLMDP: AFBMOCCGFBG, EJGDIJCKIIA: (int)CPGLHPAPHPA.get_Item(i), NEGDFCHNILB: JCDBLMIBHEM, MFKPKHGPOCK: 2, HOMPIEKPIOP: HOMPIEKPIOP);
					break;
				}
			}
		}
		else if (CPGLHPAPHPA.Count == 2)
		{
			for (int j = 0; j <= CPGLHPAPHPA.Count - 1; j++)
			{
				switch (j)
				{
				case 0:
					FOBHBDINAEM.get_Item(0).MPCNKJNKGOL(DONIJOKCEHD: (long)LKPKEOCIFAI.JEDPJBHPDEI.GetDataById(CPGLHPAPHPA.get_Item(j)).DHHMCAOGLEP[0], GLMHFKJLMDP: AFBMOCCGFBG, EJGDIJCKIIA: (int)CPGLHPAPHPA.get_Item(j), NEGDFCHNILB: JCDBLMIBHEM, MFKPKHGPOCK: 1, HOMPIEKPIOP: HOMPIEKPIOP);
					break;
				case 1:
					FOBHBDINAEM.get_Item(2).MPCNKJNKGOL(DONIJOKCEHD: (long)LKPKEOCIFAI.JEDPJBHPDEI.GetDataById(CPGLHPAPHPA.get_Item(j)).DHHMCAOGLEP[0], GLMHFKJLMDP: AFBMOCCGFBG, EJGDIJCKIIA: (int)CPGLHPAPHPA.get_Item(j), NEGDFCHNILB: JCDBLMIBHEM, MFKPKHGPOCK: 3, HOMPIEKPIOP: HOMPIEKPIOP);
					break;
				}
			}
		}
		else
		{
			LoggerHelper.Error("UIExtraChrTalentGroup 点数量错误:" + CPGLHPAPHPA.Count);
		}
		NCBKHGNKOIB = false;
	}

	public void MHEEICBDOEE(bool HBBIHLOGEDB)
	{
		AFBMOCCGFBG = 0u;
		JCDBLMIBHEM = 0;
		CPGLHPAPHPA.Clear();
		foreach (AOMBBHDCADF item in FOBHBDINAEM)
		{
			item.MHEEICBDOEE(HBBIHLOGEDB);
		}
		FOBHBDINAEM = null;
		NCBKHGNKOIB = false;
	}

	public uint CMKOFFPLCOJ()
	{
		return AFBMOCCGFBG;
	}

	public void HJKMIFEGAKB(float IMBDBDFDNLH)
	{
		foreach (AOMBBHDCADF item in FOBHBDINAEM)
		{
			item.DGGKOILCEBJ(IMBDBDFDNLH);
		}
	}

	public AOMBBHDCADF BNNLDDAGFBC(int JFDBEBMJNEE)
	{
		return FOBHBDINAEM.get_Item(JFDBEBMJNEE - 1);
	}
}
