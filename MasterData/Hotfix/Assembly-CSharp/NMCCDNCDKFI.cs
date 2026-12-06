using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class NMCCDNCDKFI : INHMPGLAMAO
{
	private uint CNIFPJFEAJE;

	protected override void HPEMFOAJBLD(object LCHDHKPOFMB)
	{
		CNIFPJFEAJE = Singleton<HNODGCDADKL>.Instance.JCHDEKKGHOB;
		Singleton<HNODGCDADKL>.Instance.HAHPOEOJKOK(CNIFPJFEAJE, CBHLMCCJJEE.CFOOAMCFCLI.CFOOAMCFCLI, PLLABHOLKDB: true);
		int num = Singleton<HNODGCDADKL>.Instance.NHOBGLPKAJC;
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnScoreUpdate, CNIFPJFEAJE, null);
		if (CBHLMCCJJEE.CFOOAMCFCLI.CFOOAMCFCLI != 0)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnAddNewReport, LAPEEEBLNEP.BasicScore, new List<int>
			{
				(int)CNIFPJFEAJE,
				CBHLMCCJJEE.CFOOAMCFCLI.CFOOAMCFCLI
			});
		}
		if (num != 0)
		{
			IGEEDENCGJL(2f, (object BPHHALPPCME) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0002: ldloca 14 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			});
		}
		else
		{
			HOBJOPKIAIN();
		}
	}

	protected override void GONOJHNEOEH(object LCHDHKPOFMB)
	{
		if (CBHLMCCJJEE.CFOOAMCFCLI.CFOOAMCFCLI != 0)
		{
			CNIFPJFEAJE = Singleton<HNODGCDADKL>.Instance.JCHDEKKGHOB;
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnWriteNewReport, LAPEEEBLNEP.BasicScore, new List<int>
			{
				(int)CNIFPJFEAJE,
				CBHLMCCJJEE.CFOOAMCFCLI.CFOOAMCFCLI
			});
		}
	}

	public override void GCOIBHGFMOC()
	{
	}

	[CompilerGenerated]
	private void GFBEGPMHGIO(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0002: ldloca 14 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override void NALMLFBHNBK()
	{
	}

	public NMCCDNCDKFI()
	{
		//IL_0005: Invalid comparison between I4 and Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (3 < (int)/*Error near IL_0003: ldarg 52 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
