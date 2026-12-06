using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class CPENOIGFADC : global::EDELCGCIDME<KJODNOPNGKC>
{
	[CompilerGenerated]
	private sealed class HKOMDDDCNLG
	{
		public bool ascend;

		internal int LAHGCCKLGOD(KJODNOPNGKC l, KJODNOPNGKC r)
		{
			int num = l.DMLAAAJAFLL.FLEIMLDEGPM.CompareTo(r.DMLAAAJAFLL.FLEIMLDEGPM);
			if (num == 0)
			{
				num = l.DMLAAAJAFLL.KCLMEGHNBAH.CompareTo(r.DMLAAAJAFLL.KCLMEGHNBAH);
			}
			if (!ascend)
			{
				num = -num;
			}
			return num;
		}

		public HKOMDDDCNLG()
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

	public string MOLMKCBPIAH => HOMJKCMHFCE.OEFJKLGKDEC(802123);

	public CPENOIGFADC()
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

	public void JDFJOKBIIHK(List<KJODNOPNGKC> JPFCMHEDDEJ, bool JOOGCPECIOF)
	{
		HKOMDDDCNLG CS_0024_003C_003E8__locals2 = new HKOMDDDCNLG();
		CS_0024_003C_003E8__locals2.ascend = JOOGCPECIOF;
		JPFCMHEDDEJ.Sort((KJODNOPNGKC l, KJODNOPNGKC r) =>
		{
			int num = l.DMLAAAJAFLL.FLEIMLDEGPM.CompareTo(r.DMLAAAJAFLL.FLEIMLDEGPM);
			if (num == 0)
			{
				num = l.DMLAAAJAFLL.KCLMEGHNBAH.CompareTo(r.DMLAAAJAFLL.KCLMEGHNBAH);
			}
			if (!CS_0024_003C_003E8__locals2.ascend)
			{
				num = -num;
			}
			return num;
		});
	}
}
