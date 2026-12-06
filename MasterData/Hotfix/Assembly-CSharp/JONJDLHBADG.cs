using System;
using System.IO;
using GF2.Battle.Replay;

public class JONJDLHBADG : NLOILMGANEK
{
	public ReplayFile KAHDGHAEOPC(byte[] CBGJPGEAHKH)
	{
		if (CBGJPGEAHKH == null)
		{
			return null;
		}
		if (CBGJPGEAHKH.Length == 0)
		{
			return null;
		}
		using MemoryStream pIDKCNDGKEF = new MemoryStream(CBGJPGEAHKH);
		using BHKIHAEFDDF bHKIHAEFDDF = new BHKIHAEFDDF(pIDKCNDGKEF);
		return bHKIHAEFDDF.HIPMECGJPNO();
	}

	public byte[] NDOOMPLEEBK(ReplayFile NNHJEPJNHBO)
	{
		if (NNHJEPJNHBO == null)
		{
			throw new ArgumentNullException("replayFile", "对象不能为null");
		}
		using MemoryStream memoryStream = new MemoryStream();
		using (EPHFMGECLMJ ePHFMGECLMJ = new EPHFMGECLMJ(memoryStream))
		{
			ePHFMGECLMJ.LAJNKGJGNHL(NNHJEPJNHBO);
		}
		return memoryStream.ToArray();
	}

	public JONJDLHBADG()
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
