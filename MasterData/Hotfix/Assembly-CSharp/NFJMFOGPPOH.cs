using System;
using System.Collections.Generic;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;

public class NFJMFOGPPOH
{
	private List<AOMBBHDCADF> FOBHBDINAEM = new List<AOMBBHDCADF>();

	private GICAIAAJKCK NIFPEEPMCPP;

	private uint AFBMOCCGFBG;

	private int JCDBLMIBHEM;

	private int CPGLHPAPHPA;

	private bool NCBKHGNKOIB;

	private Action<int, int> KHGNNIOLECF;

	public void JHLCHFDPPJE(int OJEHODONHGE, int PNCPHAHDGEM)
	{
		if (KHGNNIOLECF != null)
		{
			KHGNNIOLECF(OJEHODONHGE, PNCPHAHDGEM);
		}
	}

	public uint CMKOFFPLCOJ()
	{
		return AFBMOCCGFBG;
	}

	public void OHFINPJHGHO()
	{
		foreach (AOMBBHDCADF item in FOBHBDINAEM)
		{
			item.OHFINPJHGHO();
		}
	}

	public void LPGHBBNLIFA(uint LLMDPHCBPKF, int EJGDIJCKIIA, int NEGDFCHNILB, bool HOMPIEKPIOP = false)
	{
		AFBMOCCGFBG = LLMDPHCBPKF;
		CPGLHPAPHPA = EJGDIJCKIIA;
		JCDBLMIBHEM = NEGDFCHNILB;
		NIFPEEPMCPP = LKPKEOCIFAI.JEDPJBHPDEI.GetDataById(CPGLHPAPHPA);
		RepeatedField<ulong> repeatedField = NIFPEEPMCPP.DHHMCAOGLEP;
		if (repeatedField.Count == 1)
		{
			int num = 1;
			if (FOBHBDINAEM.Count >= num)
			{
				FOBHBDINAEM.get_Item(num).MPCNKJNKGOL(AFBMOCCGFBG, CPGLHPAPHPA, (long)repeatedField[0], JCDBLMIBHEM, num + 1, HOMPIEKPIOP);
			}
		}
		else if (repeatedField.Count == 3)
		{
			for (int i = 0; i <= repeatedField.Count - 1; i++)
			{
				AOMBBHDCADF aOMBBHDCADF = FOBHBDINAEM.get_Item(i);
				switch (i)
				{
				case 0:
					aOMBBHDCADF.MPCNKJNKGOL(AFBMOCCGFBG, CPGLHPAPHPA, (long)repeatedField[1], JCDBLMIBHEM, i + 1, HOMPIEKPIOP);
					break;
				case 1:
					aOMBBHDCADF.MPCNKJNKGOL(AFBMOCCGFBG, CPGLHPAPHPA, (long)repeatedField[0], JCDBLMIBHEM, i + 1, HOMPIEKPIOP);
					break;
				case 2:
					aOMBBHDCADF.MPCNKJNKGOL(AFBMOCCGFBG, CPGLHPAPHPA, (long)repeatedField[2], JCDBLMIBHEM, i + 1, HOMPIEKPIOP);
					break;
				}
			}
		}
		else
		{
			LoggerHelper.Error("UIChrTalentGroup 点数量错误:" + repeatedField.Count);
		}
		NCBKHGNKOIB = false;
	}

	public bool NFPCBJLKFBL()
	{
		return NCBKHGNKOIB;
	}

	public GICAIAAJKCK LFCOLHGNMDD()
	{
		return NIFPEEPMCPP;
	}

	public void GFHMOAFBIMP(Selectable NLAPLMOGJLC, Selectable GCJPMPHCKAN)
	{
		if (FOBHBDINAEM.Count == 3)
		{
			if (NIFPEEPMCPP.DHHMCAOGLEP.Count == 1)
			{
				FOBHBDINAEM.get_Item(1).JJIOOHMLKLG(NLAPLMOGJLC, GCJPMPHCKAN);
			}
			else if (NIFPEEPMCPP.DHHMCAOGLEP.Count == 3)
			{
				FOBHBDINAEM.get_Item(1).JJIOOHMLKLG(NLAPLMOGJLC, FOBHBDINAEM.get_Item(0).AKMNJHPEAMM());
			}
		}
	}

	public void OOBMAFNFHCM()
	{
		foreach (AOMBBHDCADF item in FOBHBDINAEM)
		{
			item.OOBMAFNFHCM();
		}
	}

	public void MHEEICBDOEE(bool HBBIHLOGEDB)
	{
		AFBMOCCGFBG = 0u;
		JCDBLMIBHEM = 0;
		CPGLHPAPHPA = 0;
		foreach (AOMBBHDCADF item in FOBHBDINAEM)
		{
			item.MHEEICBDOEE(HBBIHLOGEDB);
		}
		FOBHBDINAEM = null;
		NCBKHGNKOIB = false;
	}

	public AOMBBHDCADF BNNLDDAGFBC(int JFDBEBMJNEE)
	{
		return FOBHBDINAEM.get_Item(JFDBEBMJNEE - 1);
	}

	public void IDODJAGIGHL(Action<int, int> FIHOOIBMDFP)
	{
		KHGNNIOLECF = FIHOOIBMDFP;
	}

	public List<AOMBBHDCADF> GLIANBELIHJ()
	{
		return FOBHBDINAEM;
	}

	public void HJKMIFEGAKB(float IMBDBDFDNLH)
	{
		foreach (AOMBBHDCADF item in FOBHBDINAEM)
		{
			item.DGGKOILCEBJ(IMBDBDFDNLH);
		}
	}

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

	public AOMBBHDCADF DEHNLLGMOPO(bool LKCGLCBAMFE = false)
	{
		if ((FOBHBDINAEM?.Count ?? 0) <= 1)
		{
			return null;
		}
		GICAIAAJKCK nIFPEEPMCPP = NIFPEEPMCPP;
		if (nIFPEEPMCPP != null && nIFPEEPMCPP.DHHMCAOGLEP?.Count == 1)
		{
			return FOBHBDINAEM.get_Item(1);
		}
		GICAIAAJKCK nIFPEEPMCPP2 = NIFPEEPMCPP;
		if (nIFPEEPMCPP2 != null && nIFPEEPMCPP2.DHHMCAOGLEP?.Count == 3)
		{
			if (!LKCGLCBAMFE)
			{
				return FOBHBDINAEM.get_Item(0);
			}
			return FOBHBDINAEM.get_Item(1);
		}
		return null;
	}

	public void CBNHIAGIGNK()
	{
		foreach (AOMBBHDCADF item in FOBHBDINAEM)
		{
			item.CBNHIAGIGNK();
		}
	}

	public NFJMFOGPPOH(List<Transform> FGLGJCBLGFN)
	{
		foreach (Transform item2 in FGLGJCBLGFN)
		{
			AOMBBHDCADF item = new AOMBBHDCADF(item2, JHLCHFDPPJE);
			FOBHBDINAEM.Add(item);
		}
	}
}
