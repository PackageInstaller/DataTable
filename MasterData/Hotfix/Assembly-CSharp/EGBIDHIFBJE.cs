using System.Collections.Generic;
using CommonFrameWork;

public class EGBIDHIFBJE : NFECNCMMLNB
{
	public NIBCPFBPOKA HBKIBINNGGJ
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public void KKGLEBGLMLO(PBLCBBPBEGJ OHOBGIGFMNL)
	{
		LDLDDKKCPLH lDLDDKKCPLH = BDEMBHPNBFK(OHOBGIGFMNL);
		if (lDLDDKKCPLH != null)
		{
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(5107, NKMHJCKPONM: false, new List<int> { (int)lDLDDKKCPLH.IHCHOJFOAAJ });
			MNFAIDGAPKG.CIFHNBGDJJJ lCHDHKPOFMB = new MNFAIDGAPKG.CIFHNBGDJJJ(lDLDDKKCPLH, 0L, null, PIENLHHAGHK: true);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreBoughtBuyDialog, lCHDHKPOFMB);
		}
	}

	public bool ECBLHHENBHI(PBLCBBPBEGJ OHOBGIGFMNL)
	{
		LDLDDKKCPLH lDLDDKKCPLH = BDEMBHPNBFK(OHOBGIGFMNL);
		if (lDLDDKKCPLH != null && lDLDDKKCPLH.NHNONCOPGKP && Singleton<OILGONAIODM>.Instance.KLIOFJIOKHK(lDLDDKKCPLH.MLJBDOFEPOG))
		{
			return true;
		}
		return false;
	}

	public EGBIDHIFBJE()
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

	private LDLDDKKCPLH BDEMBHPNBFK(PBLCBBPBEGJ OHOBGIGFMNL)
	{
		uint iHCHOJFOAAJ = OHOBGIGFMNL.NNJNGGJPLEG;
		uint iHCHOJFOAAJ2 = OHOBGIGFMNL.FDDMJFDONPO;
		uint pDKIBPIHLMB = OHOBGIGFMNL.GCCCPMPEPNO;
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(iHCHOJFOAAJ).HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH);
		LDLDDKKCPLH result = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(iHCHOJFOAAJ2);
		uint num = (uint)oIJFLKHENML.FJOHFBDLKDH[0];
		if (Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)LGKMAACCKOO.Costume.GetHashCode(), num) <= 0)
		{
			return result;
		}
		if (!JOMNPLKBHNN(num, pDKIBPIHLMB))
		{
			return result;
		}
		return null;
	}

	private bool JOMNPLKBHNN(uint JCLIANGLPBP, uint PDKIBPIHLMB)
	{
		EHNKCJFKNHE dataById = LKPKEOCIFAI.GDBEAAGJCAJ.GetDataById(JCLIANGLPBP, ignoreEmpty: true);
		if (dataById == null)
		{
			return true;
		}
		foreach (uint item in dataById.LGEEEPBGCFA)
		{
			BEKIHEFNAOA dataById2 = LKPKEOCIFAI.DCCJMOKCKND.GetDataById(item);
			if (dataById2 == null || dataById2.KOBNLBNFJHA == PDKIBPIHLMB)
			{
				continue;
			}
			foreach (uint item2 in dataById2.OFHDNCKBNJE)
			{
				if (LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(item2).HPIFEMHEEMJ != 1 && Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)LGKMAACCKOO.ClothesPart.GetHashCode(), item2) == 0)
				{
					return false;
				}
			}
		}
		return true;
	}
}
