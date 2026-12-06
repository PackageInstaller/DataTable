using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;

public class GODGDALJJPB : INHMPGLAMAO
{
	public override void NALMLFBHNBK()
	{
	}

	public override void GCOIBHGFMOC()
	{
	}

	public GODGDALJJPB()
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

	protected override void GONOJHNEOEH(object LCHDHKPOFMB)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnWriteNewReport, LAPEEEBLNEP.Round, new List<int> { (int)CBHLMCCJJEE.KKKCENBMFKI.KKKCENBMFKI });
	}

	protected override void HPEMFOAJBLD(object LCHDHKPOFMB)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.EndActorMove, null, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnAddNewReport, LAPEEEBLNEP.Round, new List<int> { (int)CBHLMCCJJEE.KKKCENBMFKI.KKKCENBMFKI });
		if (CBHLMCCJJEE.KKKCENBMFKI.KKKCENBMFKI == 1)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnWriteNewReport, LAPEEEBLNEP.Round, new List<int> { (int)CBHLMCCJJEE.KKKCENBMFKI.KKKCENBMFKI });
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnTurnChange, CBHLMCCJJEE.KKKCENBMFKI.KKKCENBMFKI, null);
		Singleton<HNODGCDADKL>.Instance.LOMFGDEEKFP(CBHLMCCJJEE.KKKCENBMFKI.KKKCENBMFKI);
		HOBJOPKIAIN();
	}
}
