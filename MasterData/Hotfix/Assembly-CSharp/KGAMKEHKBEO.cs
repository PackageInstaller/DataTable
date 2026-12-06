using System.Runtime.CompilerServices;
using CommonFrameWork;

public sealed class KGAMKEHKBEO : HNFCJLGPKNG
{
	[CompilerGenerated]
	private sealed class DAEHBMDFMMI
	{
		public CKAPHICAFCE targetSex;

		public uint id;

		internal void EPPGDBPBKGG(object o)
		{
			FJDLBDKOCDG dKMPBDOFJNA = new FJDLBDKOCDG
			{
				FNECFFMCLPM = targetSex,
				HFECNFHCGGM = id,
				DLNMMODBIIJ = 1u
			};
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, (int errorCode) =>
			{
				if (errorCode == -1000001)
				{
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(652002));
				}
			});
		}

		public DAEHBMDFMMI()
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

	public override bool ENGPOFDJBNB(uint IHCHOJFOAAJ)
	{
		return true;
	}

	public override bool LKPGKDIIPAL(uint IHCHOJFOAAJ)
	{
		return true;
	}

	public override void PNOONBJFEGM(uint IHCHOJFOAAJ)
	{
		DAEHBMDFMMI CS_0024_003C_003E8__locals5 = new DAEHBMDFMMI();
		CS_0024_003C_003E8__locals5.id = IHCHOJFOAAJ;
		CKAPHICAFCE cKAPHICAFCE = (CKAPHICAFCE)Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD;
		CS_0024_003C_003E8__locals5.targetSex = ((cKAPHICAFCE == CKAPHICAFCE.Male) ? CKAPHICAFCE.Female : CKAPHICAFCE.Male);
		string text = HOMJKCMHFCE.OEFJKLGKDEC(104013);
		string text2 = HOMJKCMHFCE.OEFJKLGKDEC(104014);
		MessageBox.FJCKNDEFDKB(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(652001), (cKAPHICAFCE == CKAPHICAFCE.Male) ? text : text2, (CS_0024_003C_003E8__locals5.targetSex == CKAPHICAFCE.Male) ? text : text2), (object o) =>
		{
			FJDLBDKOCDG dKMPBDOFJNA = new FJDLBDKOCDG
			{
				FNECFFMCLPM = CS_0024_003C_003E8__locals5.targetSex,
				HFECNFHCGGM = CS_0024_003C_003E8__locals5.id,
				DLNMMODBIIJ = 1u
			};
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, (int errorCode) =>
			{
				if (errorCode == -1000001)
				{
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(652002));
				}
			});
		});
	}
}
