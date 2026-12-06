using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class LEAFMCEKMJE : global::EDELCGCIDME<uint>
{
	[CompilerGenerated]
	private sealed class EENIGNKBGBB
	{
		public bool ascend;

		public EENIGNKBGBB()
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

		internal int LAHGCCKLGOD(uint l, uint r)
		{
			int num = FOHMHEIJGFL.BOIJHEPMOKM(l, r, ascend);
			if (num == 0)
			{
				num = FOHMHEIJGFL.NCJKHLKIFKB(l, r, ascend);
			}
			return num;
		}
	}

	public string MOLMKCBPIAH => HOMJKCMHFCE.OEFJKLGKDEC(590020);

	public LEAFMCEKMJE()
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

	public void JDFJOKBIIHK(List<uint> JPFCMHEDDEJ, bool JOOGCPECIOF)
	{
		EENIGNKBGBB CS_0024_003C_003E8__locals3 = new EENIGNKBGBB();
		CS_0024_003C_003E8__locals3.ascend = JOOGCPECIOF;
		JPFCMHEDDEJ.Sort((uint l, uint r) =>
		{
			int num = FOHMHEIJGFL.BOIJHEPMOKM(l, r, CS_0024_003C_003E8__locals3.ascend);
			if (num == 0)
			{
				num = FOHMHEIJGFL.NCJKHLKIFKB(l, r, CS_0024_003C_003E8__locals3.ascend);
			}
			return num;
		});
	}
}
