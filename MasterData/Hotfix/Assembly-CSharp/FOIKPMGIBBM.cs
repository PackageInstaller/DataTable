using CommonFrameWork;
using UnityEngine.UI;

public class FOIKPMGIBBM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private Text[] DDPLOGMCHIO;

	public void IAGMDIIOKOG()
	{
		Text[] dDPLOGMCHIO = DDPLOGMCHIO;
		for (int i = 0; i < dDPLOGMCHIO.Length; i++)
		{
			dDPLOGMCHIO[i].text = string.Empty;
		}
	}

	protected override void HEIOIBOCHLK()
	{
		DDPLOGMCHIO = MLLNNPOCEDM.transform.Find("Content").GetComponentsInChildren<Text>();
		OOBMAFNFHCM();
	}

	public FOIKPMGIBBM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000a: Invalid comparison between I4 and F4
		//IL_000e: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7f == 4.1026937E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0010: Stack underflow*/ > ((long[])/*Error near IL_000e: Stack underflow*/)[(short)/*Error near IL_000d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	protected override void CGECMKLPJAO()
	{
		string text = Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK;
		Text[] dDPLOGMCHIO = DDPLOGMCHIO;
		for (int i = 0; i < dDPLOGMCHIO.Length; i++)
		{
			dDPLOGMCHIO[i].text = text;
		}
	}
}
