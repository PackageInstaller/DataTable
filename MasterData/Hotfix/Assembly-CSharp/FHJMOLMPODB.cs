using System.Runtime.CompilerServices;
using CommonFrameWork;

public class FHJMOLMPODB : GFPKAOMCCAD
{
	[CompilerGenerated]
	private sealed class MMPMELPCAKN
	{
		public MADPHEKFNMM sys;

		public MNEBNGBPJIN args;

		public MMPMELPCAKN()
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

		internal void NHNENDMNADO(object _)
		{
			sys?.PADJHECFOCO(in args);
		}
	}

	private uint FFEKBIMOLKK;

	private uint LEKKDDLJNLD;

	private string JICGODOHJEM;

	private AJKNCHEJGEA DAJCDMAMFBD;

	public override void GCOIBHGFMOC()
	{
		if (DAJCDMAMFBD != null)
		{
			DAJCDMAMFBD.OFCHJEBIIKP();
			DAJCDMAMFBD = null;
		}
	}

	public FHJMOLMPODB()
	{
		FFEKBIMOLKK = 0u;
		LEKKDDLJNLD = 0u;
	}

	public sealed override void CGOLMBEAJIA(NOIBENINIII DKCCIKDMMLJ)
	{
		MMPMELPCAKN CS_0024_003C_003E8__locals7 = new MMPMELPCAKN();
		if (FFEKBIMOLKK == 0)
		{
			return;
		}
		if (!string.IsNullOrWhiteSpace(JICGODOHJEM) && !KJFMEJDLHDM.AGBJJACKJAO(JICGODOHJEM))
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Story);
			return;
		}
		CS_0024_003C_003E8__locals7.sys = MADPHEKFNMM.IMEHFOJFKKB;
		if (CS_0024_003C_003E8__locals7.sys == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[LevelFlow] play opening failed, cutscene system missing");
			return;
		}
		CS_0024_003C_003E8__locals7.args = new MNEBNGBPJIN
		{
			BBMEMCDLKCO = FFEKBIMOLKK,
			DGFNHEKFACP = true,
			IMGJCKONECM = null
		};
		if (LEKKDDLJNLD == 0)
		{
			CS_0024_003C_003E8__locals7.sys.PADJHECFOCO(in CS_0024_003C_003E8__locals7.args);
			return;
		}
		DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL((float)LEKKDDLJNLD * 0.001f, (object _) =>
		{
			CS_0024_003C_003E8__locals7.sys?.PADJHECFOCO(in CS_0024_003C_003E8__locals7.args);
		});
	}

	public void IEPPECHLFCD(string BLBAOLKJKLI)
	{
		uint result = 0u;
		uint result2 = 0u;
		string jICGODOHJEM = "";
		string[] array = BLBAOLKJKLI.Split(',');
		if (array.Length < 1 || !uint.TryParse(array[0], out result))
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Story);
		}
		if (array.Length < 2 || !uint.TryParse(array[1], out result2))
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Story);
		}
		if (array.Length < 3)
		{
			if (!IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Story))
			{
			}
		}
		else
		{
			jICGODOHJEM = array[2];
		}
		FFEKBIMOLKK = result;
		LEKKDDLJNLD = result2;
		JICGODOHJEM = jICGODOHJEM;
	}
}
