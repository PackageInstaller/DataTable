using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class FLOJKCBJLJJ : INHMPGLAMAO
{
	protected override void HPEMFOAJBLD(object LCHDHKPOFMB)
	{
		Singleton<HNODGCDADKL>.Instance.JCHDEKKGHOB = CBHLMCCJJEE.FGPPMAOCOHB.HCCEKGHIDPL;
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.StartActorMove, CBHLMCCJJEE.FGPPMAOCOHB.HCCEKGHIDPL, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnActorReactionChat, CBHLMCCJJEE.FGPPMAOCOHB.HCCEKGHIDPL, KNEIEALBCIK.LECPLDOLIBO.TurnStart);
		if (CBHLMCCJJEE.FGPPMAOCOHB.HCCEKGHIDPL == 0)
		{
			if (Singleton<CKLDCNIBFAG>.Instance.LONKMFKJALA() == ELEDEFGDLKB.GameEnd)
			{
				Singleton<JPEAOPCAEDK>.Instance.HNAFAKEHJHJ();
				return;
			}
			Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnUseDiceFinished, JFABBLBAJCC);
			Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnUsePositiveCard, JFABBLBAJCC);
			Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnUseReBuildCard, HLKLBPGFMGJ);
			HIKBIPGBMCJ cCLJEOGLOGC = Singleton<HAPJHGJPHMA>.Instance.PJOPLFMLOPC(CBHLMCCJJEE.FGPPMAOCOHB.HCCEKGHIDPL);
			JIMOHDHHHHO(cCLJEOGLOGC, MIKODJNIDJE: false, () =>
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.CancelCameraFollow, null, null);
			});
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.CancelBlockActivityTourMainPanel, null, null);
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.ShowCommandPanel, null, null);
			if (!Singleton<KMLMIFNHHKP>.Instance.FJDFLINCLEK)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.ShowSelfTurnStart, null, null);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnTurnChange, Singleton<HNODGCDADKL>.Instance.HOLGLJJKALN, null);
			if (Singleton<HNODGCDADKL>.Instance.HOLGLJJKALN == 1 && !Singleton<KMLMIFNHHKP>.Instance.FJDFLINCLEK)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.ShowHideTips, null, null);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnCardsRefresh, null, null);
			return;
		}
		HIKBIPGBMCJ cCLJEOGLOGC2 = Singleton<HAPJHGJPHMA>.Instance.PJOPLFMLOPC(CBHLMCCJJEE.FGPPMAOCOHB.HCCEKGHIDPL);
		JIMOHDHHHHO(cCLJEOGLOGC2, MIKODJNIDJE: false, () =>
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

	private void JFABBLBAJCC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.BlockActivityTourMainPanel, null, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.HideCommandPanel, null, null);
		HOBJOPKIAIN();
	}

	protected override void GONOJHNEOEH(object LCHDHKPOFMB)
	{
		Singleton<HNODGCDADKL>.Instance.JCHDEKKGHOB = CBHLMCCJJEE.FGPPMAOCOHB.HCCEKGHIDPL;
	}

	public override void NALMLFBHNBK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnUseDiceFinished, JFABBLBAJCC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnUsePositiveCard, JFABBLBAJCC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnUseReBuildCard, HLKLBPGFMGJ);
	}

	public FLOJKCBJLJJ()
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

	private void HLKLBPGFMGJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.BlockActivityTourMainPanel, null, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.HideMainTopPanel, null, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.HideCommandPanel, null, null);
		HOBJOPKIAIN();
	}

	public override void GCOIBHGFMOC()
	{
	}

	[CompilerGenerated]
	private void LBNMJAEHJEG()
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
}
