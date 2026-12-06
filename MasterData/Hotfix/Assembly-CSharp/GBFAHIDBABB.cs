using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class GBFAHIDBABB : INHMPGLAMAO
{
	protected override void HPEMFOAJBLD(object LCHDHKPOFMB)
	{
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnBuildingConfirmed, AEIMEFJBJPM);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.BlockActivityTourMainPanel, null, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.HideActivityTourMainPanel, null, null);
		EKKKHKMDFCI eKKKHKMDFCI = Singleton<KMLMIFNHHKP>.Instance.JOICIHLOJPC(CBHLMCCJJEE.LCDPGLOIAGK.BHHDFGNPJGE);
		if (eKKKHKMDFCI != null)
		{
			Singleton<GAHOKFNCHNN>.Instance.OMIMENABECG(eKKKHKMDFCI, null, MIKODJNIDJE: false, -3f);
		}
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityTourBuildingPanel, CBHLMCCJJEE.LCDPGLOIAGK);
	}

	public GBFAHIDBABB()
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

	private void AEIMEFJBJPM(DNJBEJGCEKM DKMPBDOFJNA)
	{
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

	public override void NALMLFBHNBK()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.ShowMainTopPanel, null, null);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnBuildingConfirmed, AEIMEFJBJPM);
	}

	[CompilerGenerated]
	private void DGIKJLAHKPH(object BPHHALPPCME)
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
