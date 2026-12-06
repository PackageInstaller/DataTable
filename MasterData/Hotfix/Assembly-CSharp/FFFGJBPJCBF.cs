using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using CommonFrameWork;
using GF2.Message;

public class FFFGJBPJCBF : INHMPGLAMAO
{
	private CancellationTokenSource FGLCPIKICMK;

	private void JHLGGPIKDCL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnDiceNumUpdate, null, null);
		DIANOKICJPO();
		IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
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

	public FFFGJBPJCBF()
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

	[CompilerGenerated]
	private void OLFCHBLHIHE(object BPHHALPPCME)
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

	public override void GCOIBHGFMOC()
	{
	}

	private void OBCBGFBEIOB(object KADMGCKFHND)
	{
		if (Singleton<CKLDCNIBFAG>.Instance.EGDOIPPLKJI)
		{
			Singleton<CKLDCNIBFAG>.Instance.EGDOIPPLKJI = false;
			HOBJOPKIAIN();
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.FinishedRollingDice, JHLGGPIKDCL);
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.StartRollingDice, CBHLMCCJJEE.MOLNBGJGIPN, CBHLMCCJJEE.MOLNBGJGIPN.BHJJHABHLIL);
			EPHNJKCDJCK(10f);
		}
	}

	protected override void HPEMFOAJBLD(object LCHDHKPOFMB)
	{
		if (CBHLMCCJJEE.MOLNBGJGIPN.BHJJHABHLIL == 0)
		{
			Singleton<CKLDCNIBFAG>.Instance.POMHDKJFMIP = false;
			Singleton<HNODGCDADKL>.Instance.MBCOBPKFHBN(JBMCOJOIJKO.FNFAPNNDOMG.MEICBKILDEM.Normal);
			Singleton<HNODGCDADKL>.Instance.CGAGOOCOIHF((int)CBHLMCCJJEE.MOLNBGJGIPN.NLKCEHGPKIG, CBHLMCCJJEE.MOLNBGJGIPN.FGBJJOCFBKP);
		}
		HIKBIPGBMCJ cCLJEOGLOGC = Singleton<HAPJHGJPHMA>.Instance.PJOPLFMLOPC(CBHLMCCJJEE.MOLNBGJGIPN.BHJJHABHLIL);
		JIMOHDHHHHO(cCLJEOGLOGC);
		IGEEDENCGJL(0.5f, OBCBGFBEIOB);
	}

	private void DIANOKICJPO()
	{
		if (FGLCPIKICMK != null && !FGLCPIKICMK.IsCancellationRequested)
		{
			FGLCPIKICMK.Cancel();
		}
	}

	public override void NALMLFBHNBK()
	{
		if (FGLCPIKICMK != null)
		{
			FGLCPIKICMK.Dispose();
			FGLCPIKICMK = null;
		}
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.FinishedRollingDice, JHLGGPIKDCL);
	}

	private async void EPHNJKCDJCK(float GBCDHGCNHLD)
	{
		FGLCPIKICMK = new CancellationTokenSource();
		try
		{
			await Task.Delay(TimeSpan.FromSeconds(GBCDHGCNHLD), FGLCPIKICMK.Token);
		}
		catch (OperationCanceledException)
		{
		}
		finally
		{
			FGLCPIKICMK?.Dispose();
			FGLCPIKICMK = null;
		}
		HOBJOPKIAIN();
	}
}
