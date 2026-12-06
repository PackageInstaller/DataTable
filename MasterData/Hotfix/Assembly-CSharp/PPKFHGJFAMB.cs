public class PPKFHGJFAMB
{
	public static bool OFJJNAEHCGC(uint KKEKLOFIBOE, out NLMFOLLAHIC PLDNADKNAIA)
	{
		PLDNADKNAIA = null;
		INANBOKMMBD dataById = LKPKEOCIFAI.FGIBHMGMGCN.GetDataById(KKEKLOFIBOE, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		foreach (uint item in dataById.FNNPJGIMHLK)
		{
			HOOKCBGHHLC dataById2 = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(item);
			if (dataById2 == null)
			{
				continue;
			}
			uint num = dataById2.DOBCPFILOAM;
			if (num != 0)
			{
				PLDNADKNAIA = LKPKEOCIFAI.CFDFFKFKAJB.GetDataById(num);
				if (PLDNADKNAIA != null)
				{
					break;
				}
			}
		}
		return PLDNADKNAIA != null;
	}

	public PPKFHGJFAMB()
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
