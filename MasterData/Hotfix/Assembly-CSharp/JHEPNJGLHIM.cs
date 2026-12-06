using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;

public class JHEPNJGLHIM : INHMPGLAMAO
{
	public JHEPNJGLHIM()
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

	protected override void HPEMFOAJBLD(object LCHDHKPOFMB)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnAddNewReport, LAPEEEBLNEP.TriggerCard, new List<int>
		{
			0,
			(int)CBHLMCCJJEE.OHDOFNNDCFA.MCECGOJNAPA
		});
		HOBJOPKIAIN();
	}

	public override void GCOIBHGFMOC()
	{
	}

	protected override void GONOJHNEOEH(object LCHDHKPOFMB)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnWriteNewReport, LAPEEEBLNEP.TriggerCard, new List<int>
		{
			0,
			(int)CBHLMCCJJEE.OHDOFNNDCFA.MCECGOJNAPA
		});
	}

	public override void NALMLFBHNBK()
	{
	}
}
