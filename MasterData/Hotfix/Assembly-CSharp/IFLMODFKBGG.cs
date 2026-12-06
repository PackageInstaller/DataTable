using System.Collections.Generic;
using CommonFrameWork;
using MiniGames.Motorcycle;
using UnityEngine;
using XLua.LuaUiBind;

public class IFLMODFKBGG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<Transform> NLNNMGADFEE = new List<Transform>();

	private float GKNMLJBOLLD;

	private int JDJOLFMIOBA;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform AMLDDKEMCLJ;

	private RectTransform OAIAPMGJCJB;

	private RectTransform ILAPJEIKENA;

	private RectTransform KFNPOLNJMAB;

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (Time.time - GKNMLJBOLLD > 1f)
		{
			GKNMLJBOLLD = Time.time;
			if (JDJOLFMIOBA < NLNNMGADFEE.Count)
			{
				NLNNMGADFEE.get_Item(JDJOLFMIOBA).gameObject.SetActive(value: true);
				JDJOLFMIOBA++;
			}
			else
			{
				OBBAHOMKLNP();
				MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.JNGEEGEOFCI();
			}
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		AMLDDKEMCLJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Img3");
		OAIAPMGJCJB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Img2");
		ILAPJEIKENA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Img1");
		KFNPOLNJMAB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgGo");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		NLNNMGADFEE.Add(AMLDDKEMCLJ);
		NLNNMGADFEE.Add(OAIAPMGJCJB);
		NLNNMGADFEE.Add(ILAPJEIKENA);
		NLNNMGADFEE.Add(KFNPOLNJMAB);
	}

	public IFLMODFKBGG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		EIJFLKEIEOB = false;
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}
}
