using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class DJLGGPOFPLC : EJPIMCCPBIG
{
	[CompilerGenerated]
	private sealed class DACKOACOIKE
	{
		public Dictionary<uint, int> rewardDic;

		public DACKOACOIKE()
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

		internal void EBMCFHAGGGL(object obj)
		{
			PDOCNHDPILG.DDKFNNNCHPN(new NGKFNJPIPGL(rewardDic));
		}
	}

	protected override OMBAEBPLJPG.BPLPGODEKHO FPKOKNHAMMA()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public DJLGGPOFPLC()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((IntPtr[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (IntPtr)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xF1*/;
	}

	protected override bool IAEAODFINFO(OMBAEBPLJPG OHLLHOPBMBI, bool LDIKKALICGJ)
	{
		DACKOACOIKE CS_0024_003C_003E8__locals3 = new DACKOACOIKE();
		KAPAEOHGOBA kAPAEOHGOBA = OHLLHOPBMBI.NLDIEBOKMDP;
		if (kAPAEOHGOBA == null)
		{
			return false;
		}
		List<JCEEGBFFOHL> list = new List<JCEEGBFFOHL>();
		Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
		foreach (FCCBPBKGKCN item in kAPAEOHGOBA.CDLGLPAMBLK)
		{
			uint num = (uint)item.BJHIGAPDGBP;
			int num2 = item.DNKINNAGKKE;
			if (num != 0 && num2 > 0)
			{
				if (dictionary.TryGetValue(num, out var value))
				{
					list.get_Item(value).OOGLEBGMADC(num2);
					continue;
				}
				dictionary.Add(num, list.Count);
				list.Add(new JCEEGBFFOHL(num, num2));
			}
		}
		if (list.Count == 0)
		{
			return true;
		}
		CS_0024_003C_003E8__locals3.rewardDic = new Dictionary<uint, int>(list.Count);
		foreach (JCEEGBFFOHL item2 in list)
		{
			CS_0024_003C_003E8__locals3.rewardDic.Add(item2.HFECNFHCGGM, item2.PLOJGEPEHHL);
		}
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.5f, (object obj) =>
		{
			PDOCNHDPILG.DDKFNNNCHPN(new NGKFNJPIPGL(CS_0024_003C_003E8__locals3.rewardDic));
		});
		return true;
	}
}
