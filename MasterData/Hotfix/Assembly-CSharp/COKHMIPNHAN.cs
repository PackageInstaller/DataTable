using CommonFrameWork;

public class COKHMIPNHAN : NFECNCMMLNB
{
	public NIBCPFBPOKA HBKIBINNGGJ => NIBCPFBPOKA.Diyfurniture;

	public COKHMIPNHAN()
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

	public bool ECBLHHENBHI(PBLCBBPBEGJ OHOBGIGFMNL)
	{
		uint eONGALBBLOO = OHOBGIGFMNL.NNJNGGJPLEG;
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(eONGALBBLOO);
		LDLDDKKCPLH lDLDDKKCPLH2 = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(OHOBGIGFMNL.BBHADLCJJBB);
		if (lDLDDKKCPLH.MLJBDOFEPOG.NNIGEIDJMFH == 3)
		{
			return lDLDDKKCPLH2.JFJCAGEAKFK == 0;
		}
		if (lDLDDKKCPLH.MLJBDOFEPOG.NNIGEIDJMFH == 4)
		{
			if (lDLDDKKCPLH2.JFJCAGEAKFK != 0)
			{
				return lDLDDKKCPLH.JFJCAGEAKFK == 0;
			}
			return false;
		}
		return false;
	}

	public void KKGLEBGLMLO(PBLCBBPBEGJ OHOBGIGFMNL)
	{
		uint num = OHOBGIGFMNL.NNJNGGJPLEG;
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(num);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreChrSkinBuyDialog, new DPAHFGLAJGK.KMCOJAJKKKK(num, lDLDDKKCPLH.LCHJEDDDPLP, LGKMAACCKOO.LobbyFurnitureSuit));
	}
}
