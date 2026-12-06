using System.Collections.Generic;
using LogEngine;

public class LCMODEIGHAC
{
	public uint OBABGIKACIM;

	public int DCCEHPDGNOM;

	public List<uint> FOGDIGADEFL;

	internal static LCMODEIGHAC DHNJGOJFJMN(string KFDOAIKNDKH, int JFDBEBMJNEE)
	{
		string[] array = KFDOAIKNDKH.Split(',');
		if (array.Length != 6 && array.Length != 2)
		{
			LoggerHelper.ErrorFormat("config error!! ({0})", KFDOAIKNDKH);
			return null;
		}
		if (!uint.TryParse(array[0], out var result) || !int.TryParse(array[1], out var result2))
		{
			LoggerHelper.ErrorFormat("config error!! ({0})", KFDOAIKNDKH);
			return null;
		}
		LCMODEIGHAC lCMODEIGHAC = new LCMODEIGHAC
		{
			OBABGIKACIM = result,
			DCCEHPDGNOM = result2
		};
		if (array.Length == 2)
		{
			return lCMODEIGHAC;
		}
		if (!uint.TryParse(array[2], out var result3) || !uint.TryParse(array[3], out var result4) || !uint.TryParse(array[4], out var result5) || !uint.TryParse(array[5], out var result6))
		{
			LoggerHelper.ErrorFormat("config error!! ({0})", KFDOAIKNDKH);
			return lCMODEIGHAC;
		}
		lCMODEIGHAC.FOGDIGADEFL = new List<uint> { result3, result4, result5, result6 };
		return lCMODEIGHAC;
	}

	public LCMODEIGHAC()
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
