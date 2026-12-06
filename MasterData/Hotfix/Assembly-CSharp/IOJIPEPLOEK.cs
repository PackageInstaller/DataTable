using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class IOJIPEPLOEK : AHADIJFKFAO
{
	[CompilerGenerated]
	private sealed class FHEAJPMFMNP
	{
		public uint planId;

		public FHEAJPMFMNP()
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

		internal bool NNKDKKHBALG(Dictionary<uint, uint> cost)
		{
			IKNJDCOHGPN iKNJDCOHGPN = IKNJDCOHGPN.GMBACJEEACH(planId);
			foreach (KeyValuePair<uint, uint> item in cost)
			{
				if (item.Value > iKNJDCOHGPN.HEHJDJENJCG())
				{
					return false;
				}
			}
			return true;
		}
	}

	private static uint ELDHIKJAECJ()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public static void JBGBEADBNIJ(NodeTree OPAMHLMAHEE, List<uint> JPFCMHEDDEJ, uint OAENJCJJELG)
	{
		FHEAJPMFMNP CS_0024_003C_003E8__locals2 = new FHEAJPMFMNP();
		CS_0024_003C_003E8__locals2.planId = OAENJCJJELG;
		AHADIJFKFAO.JBGBEADBNIJ(OPAMHLMAHEE, JPFCMHEDDEJ, ELDHIKJAECJ, (Dictionary<uint, uint> cost) =>
		{
			IKNJDCOHGPN iKNJDCOHGPN = IKNJDCOHGPN.GMBACJEEACH(CS_0024_003C_003E8__locals2.planId);
			foreach (KeyValuePair<uint, uint> item in cost)
			{
				if (item.Value > iKNJDCOHGPN.HEHJDJENJCG())
				{
					return false;
				}
			}
			return true;
		});
	}

	public IOJIPEPLOEK()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
