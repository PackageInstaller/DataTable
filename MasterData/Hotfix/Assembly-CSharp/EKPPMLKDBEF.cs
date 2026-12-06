using CommonFrameWork;
using GF2.Message;

public class EKPPMLKDBEF : global::LKIEDBJHDOG<DMDLBCIBNFF>
{
	private bool ABHINHHJCAO;

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<DMDLBCIBNFF> FFFGAJGEOLP, global::LKIEDBJHDOG<DMDLBCIBNFF> PPDCFMMNJGJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0009: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private string GOHMBAEPIHM()
	{
		return $"{Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK}_{0}_CandyCatch_PPt";
	}

	private bool FPBNBDAMIBO()
	{
		ABHINHHJCAO = GameSettingConfig.GetInt(GOHMBAEPIHM()) != 1;
		if (ABHINHHJCAO)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(DMJCLCOPFCA.OnShowCandyCatchPPT, null, null);
		}
		return ABHINHHJCAO;
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<DMDLBCIBNFF> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		Singleton<MessageSystemEx>.Instance.AddListener(1146u, JIENBHIFLOE);
		if (!FPBNBDAMIBO())
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICandyCatchBeginDialog);
		}
	}

	private void JIENBHIFLOE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		int num = (int)DKMPBDOFJNA.NGKDJOAJPGD;
		if (ABHINHHJCAO && (num == 648 || num == 10060))
		{
			ABHINHHJCAO = false;
			GameSettingConfig.SetInt(GOHMBAEPIHM(), 1);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICandyCatchBeginDialog);
		}
	}

	public EKPPMLKDBEF()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0007: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
