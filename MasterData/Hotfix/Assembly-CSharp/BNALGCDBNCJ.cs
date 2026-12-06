using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct BNALGCDBNCJ : HAJKBPMKPKJ
{
	public int FLFDCHOOANI
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public bool AGLNCOHJFDO(NOIBENINIII GEEIOAEFEIG)
	{
		return true;
	}

	public void ANAKHIOHHFB(NOIBENINIII GEEIOAEFEIG)
	{
		IKGIAKKDHIC iKGIAKKDHIC = GEEIOAEFEIG.HPMHAMDGPII.JMPFMEIHELG;
		iKGIAKKDHIC.HOFNHGOGACB("RunHold", IMBDBDFDNLH: false);
		iKGIAKKDHIC.HOFNHGOGACB("RunReady", IMBDBDFDNLH: false);
		int num = iKGIAKKDHIC.OOCOIBFDPPE("RunModeKey");
		if (FLFDCHOOANI == num)
		{
			bool flag = iKGIAKKDHIC.HMJGALHBBFB("IsMove");
			if (flag)
			{
				iKGIAKKDHIC.HOFNHGOGACB("IsRun", IMBDBDFDNLH: false);
			}
			if (iKGIAKKDHIC.HMJGALHBBFB("IsRoll"))
			{
				PGPOCOHLIKM.EEAGOIDBJPG iMBDBDFDNLH = (flag ? PGPOCOHLIKM.EEAGOIDBJPG.FromMove : PGPOCOHLIKM.EEAGOIDBJPG.FromStand);
				iKGIAKKDHIC.JLMFMPLFJFL("FormState", (int)iMBDBDFDNLH);
			}
		}
	}
}
