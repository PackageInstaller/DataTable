using System.Collections.Generic;
using CommonFrameWork;

public class KJMHFEOJLLN : NFECNCMMLNB
{
	public NIBCPFBPOKA HBKIBINNGGJ => NIBCPFBPOKA.Clothpartpush1;

	public KJMHFEOJLLN()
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
		uint iHCHOJFOAAJ3 = OHOBGIGFMNL.GCCCPMPEPNO;
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(iHCHOJFOAAJ).HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH);
		int num = Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI((uint)LGKMAACCKOO.Costume.GetHashCode(), (uint)oIJFLKHENML.FJOHFBDLKDH[0]);
		LDLDDKKCPLH lDLDDKKCPLH = null;
		if (num == 0)
		{
			return Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(iHCHOJFOAAJ2);
		}
		return Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(iHCHOJFOAAJ3);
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

	public void KKGLEBGLMLO(PBLCBBPBEGJ OHOBGIGFMNL)
	{
		LDLDDKKCPLH lDLDDKKCPLH = BDEMBHPNBFK(OHOBGIGFMNL);
		Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(5107, NKMHJCKPONM: false, new List<int> { (int)lDLDDKKCPLH.IHCHOJFOAAJ });
		MNFAIDGAPKG.CIFHNBGDJJJ lCHDHKPOFMB = new MNFAIDGAPKG.CIFHNBGDJJJ(lDLDDKKCPLH, 0L, null, PIENLHHAGHK: true);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreBoughtBuyDialog, lCHDHKPOFMB);
	}
}
