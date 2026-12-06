using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class GPNJNLNABHE : LALHAIBCKIK, ODOMBFEBKBN
{
	private PlayerComponents FOKCCMBPPMC;

	private bool HOFFOPOJEMO;

	private bool GMCJLKGGHIN;

	public void PHLHJPABECN()
	{
		if (GMCJLKGGHIN)
		{
			GMCJLKGGHIN = false;
			Singleton<MessageSystemEx>.Instance.RemoveListener(LAMIONDELAC.MiniJoyStickPointerUp, AABKBDMJANA);
			Singleton<MessageSystemEx>.Instance.RemoveListener(LAMIONDELAC.MiniJoyStickPointerDown, BODJKGJNCML);
			Singleton<MessageSystemEx>.Instance.RemoveListener(LAMIONDELAC.MiniJoyStickChanged, BJBMHPDPNIE);
		}
	}

	public void Update(PlayerComponents FOKCCMBPPMC)
	{
		if (!HOFFOPOJEMO)
		{
			FOKCCMBPPMC.playerInput = MKKBGFEOMCK();
		}
	}

	public void HPKAAMFOCCB(PlayerComponents FOKCCMBPPMC)
	{
	}

	public void AABKBDMJANA(DNJBEJGCEKM IHIJNGMLPPK)
	{
		HOFFOPOJEMO = false;
	}

	public void MPOAKOBGLAA()
	{
		if (!GMCJLKGGHIN)
		{
			GMCJLKGGHIN = true;
			Singleton<MessageSystemEx>.Instance.AddListener(LAMIONDELAC.MiniJoyStickPointerUp, AABKBDMJANA);
			Singleton<MessageSystemEx>.Instance.AddListener(LAMIONDELAC.MiniJoyStickPointerDown, BODJKGJNCML);
			Singleton<MessageSystemEx>.Instance.AddListener(LAMIONDELAC.MiniJoyStickChanged, BJBMHPDPNIE);
		}
	}

	private unsafe Vector2 MKKBGFEOMCK()
	{
		//IL_0001: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0003: Stack underflow*/ >= (int)(*(sbyte*)(nint)/*Error near IL_0001: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 8;
		/*Error near IL_0006: Unknown opcode: 0xA9*/;
	}

	public void Start(PlayerComponents FOKCCMBPPMC)
	{
		this.FOKCCMBPPMC = FOKCCMBPPMC;
	}

	public void BJBMHPDPNIE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		FOKCCMBPPMC.playerInput = (Vector2)IHIJNGMLPPK.NGKDJOAJPGD;
	}

	public void BODJKGJNCML(DNJBEJGCEKM IHIJNGMLPPK)
	{
		HOFFOPOJEMO = true;
	}

	public GPNJNLNABHE()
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
}
