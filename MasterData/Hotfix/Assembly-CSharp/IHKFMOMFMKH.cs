using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class IHKFMOMFMKH : INHMPGLAMAO
{
	private uint CNIFPJFEAJE;

	protected override void GONOJHNEOEH(object LCHDHKPOFMB)
	{
		CNIFPJFEAJE = Singleton<HNODGCDADKL>.Instance.JCHDEKKGHOB;
		switch (CBHLMCCJJEE.BACHCHMANHB.IKKFIHEJIJM)
		{
		case JBMCOJOIJKO.FNFAPNNDOMG.IKIMEJJMKFK.Build:
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnWriteNewReport, LAPEEEBLNEP.BuildEvent, new List<int>
			{
				(int)CNIFPJFEAJE,
				(int)CBHLMCCJJEE.BACHCHMANHB.LODIOEFIEEP
			});
			break;
		case JBMCOJOIJKO.FNFAPNNDOMG.IKIMEJJMKFK.Buy:
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnWriteNewReport, LAPEEEBLNEP.TakeOverBuild, new List<int>
			{
				(int)CNIFPJFEAJE,
				CBHLMCCJJEE.BACHCHMANHB.CGFHJMNIIGK,
				(int)CBHLMCCJJEE.BACHCHMANHB.LODIOEFIEEP
			});
			break;
		case JBMCOJOIJKO.FNFAPNNDOMG.IKIMEJJMKFK.Rebuild:
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnWriteNewReport, LAPEEEBLNEP.ChangeBuild, new List<int>
			{
				(int)CNIFPJFEAJE,
				(int)CBHLMCCJJEE.BACHCHMANHB.IELMNOPBBCN,
				(int)CBHLMCCJJEE.BACHCHMANHB.LODIOEFIEEP
			});
			break;
		}
	}

	public override void NALMLFBHNBK()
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

	public IHKFMOMFMKH()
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

	public override void GCOIBHGFMOC()
	{
	}

	protected override void HPEMFOAJBLD(object LCHDHKPOFMB)
	{
		CNIFPJFEAJE = Singleton<HNODGCDADKL>.Instance.JCHDEKKGHOB;
		switch (CBHLMCCJJEE.BACHCHMANHB.IKKFIHEJIJM)
		{
		case JBMCOJOIJKO.FNFAPNNDOMG.IKIMEJJMKFK.Build:
			Singleton<HNODGCDADKL>.Instance.HAHPOEOJKOK(CNIFPJFEAJE, CBHLMCCJJEE.BACHCHMANHB.FDGIKCFGPLB);
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnScoreUpdate, CNIFPJFEAJE, CBHLMCCJJEE.BACHCHMANHB.FDGIKCFGPLB);
			if (CNIFPJFEAJE != 0)
			{
				string arg2 = LKPKEOCIFAI.HKOGCJJHNOJ.GetDataById(CBHLMCCJJEE.BACHCHMANHB.LODIOEFIEEP).GDPKCKNNJFG.EFBNCCHMFCE;
				Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnAIEventUpdate, CNIFPJFEAJE, string.Format(HOMJKCMHFCE.OEFJKLGKDEC(410252), arg2));
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnAddNewReport, LAPEEEBLNEP.BuildEvent, new List<int>
			{
				(int)CNIFPJFEAJE,
				(int)CBHLMCCJJEE.BACHCHMANHB.LODIOEFIEEP
			});
			break;
		case JBMCOJOIJKO.FNFAPNNDOMG.IKIMEJJMKFK.Buy:
		{
			Singleton<HNODGCDADKL>.Instance.HAHPOEOJKOK(CNIFPJFEAJE, CBHLMCCJJEE.BACHCHMANHB.FDGIKCFGPLB);
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnScoreUpdate, CNIFPJFEAJE, CBHLMCCJJEE.BACHCHMANHB.FDGIKCFGPLB);
			JBMCOJOIJKO.FNFAPNNDOMG.HFEONDBAKJL hFEONDBAKJL = Singleton<HNODGCDADKL>.Instance.KCMKEAGNNJL((uint)CBHLMCCJJEE.BACHCHMANHB.CGFHJMNIIGK);
			if (hFEONDBAKJL != null && !hFEONDBAKJL.HEOOJPLCFJB)
			{
				Singleton<HNODGCDADKL>.Instance.HAHPOEOJKOK((uint)CBHLMCCJJEE.BACHCHMANHB.CGFHJMNIIGK, -1 * CBHLMCCJJEE.BACHCHMANHB.FDGIKCFGPLB);
				Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnScoreUpdate, (uint)CBHLMCCJJEE.BACHCHMANHB.CGFHJMNIIGK, -1 * CBHLMCCJJEE.BACHCHMANHB.FDGIKCFGPLB);
			}
			if (CNIFPJFEAJE != 0)
			{
				string arg = LKPKEOCIFAI.HKOGCJJHNOJ.GetDataById(CBHLMCCJJEE.BACHCHMANHB.LODIOEFIEEP).GDPKCKNNJFG.EFBNCCHMFCE;
				Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnAIEventUpdate, CNIFPJFEAJE, string.Format(HOMJKCMHFCE.OEFJKLGKDEC(410253), arg));
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnAddNewReport, LAPEEEBLNEP.TakeOverBuild, new List<int>
			{
				(int)CNIFPJFEAJE,
				CBHLMCCJJEE.BACHCHMANHB.CGFHJMNIIGK,
				(int)CBHLMCCJJEE.BACHCHMANHB.LODIOEFIEEP
			});
			break;
		}
		case JBMCOJOIJKO.FNFAPNNDOMG.IKIMEJJMKFK.Rebuild:
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnAddNewReport, LAPEEEBLNEP.ChangeBuild, new List<int>
			{
				(int)CNIFPJFEAJE,
				(int)CBHLMCCJJEE.BACHCHMANHB.IELMNOPBBCN,
				(int)CBHLMCCJJEE.BACHCHMANHB.LODIOEFIEEP
			});
			break;
		}
		IGEEDENCGJL(1f, (object BPHHALPPCME) =>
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
}
