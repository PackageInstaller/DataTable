using CommonFrameWork;

public class PCDLFIPIEOC
{
	public static bool DINPLDJLGLK(uint LBDGPDDJFGL)
	{
		KHLHEMECDPM dataById = LKPKEOCIFAI.GFPDNAOJING.GetDataById(LBDGPDDJFGL);
		if (dataById == null || dataById.CDKCEHCLDDC == 0)
		{
			return false;
		}
		uint num = dataById.CDKCEHCLDDC;
		if (num == 1)
		{
			return ABPEOHDDOFF(dataById);
		}
		return false;
	}

	public PCDLFIPIEOC()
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

	private static bool ABPEOHDDOFF(KHLHEMECDPM OHOBGIGFMNL)
	{
		if (OHOBGIGFMNL.NNIGEIDJMFH != 2)
		{
			return false;
		}
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(OHOBGIGFMNL.IHCHOJFOAAJ);
		if (lDLDDKKCPLH.JOPFAHLGKHJ || lDLDDKKCPLH.OBEKMJGNOBK)
		{
			return false;
		}
		if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(OHOBGIGFMNL.EPAKHCCCINF, 0L) > 0)
		{
			return false;
		}
		AKIKFKDOLOF dataById = LKPKEOCIFAI.FPMDIMOIMCJ.GetDataById(OHOBGIGFMNL.LEEOJJADBJO);
		if (dataById == null)
		{
			return false;
		}
		FIIHKPPPKLA dataById2 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById.OBEPKIONOOC);
		if (dataById2 == null)
		{
			return false;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (dataById2.PJGLDKEOBNI > num || dataById2.DPNEGCDHJHI < num)
		{
			return false;
		}
		if (HGHMECHBDHE.DFMMFMLGDAK(dataById.OLJNLKIMMFB[0]) == DIOOFOPGADF.CanReceive)
		{
			return true;
		}
		return false;
	}
}
