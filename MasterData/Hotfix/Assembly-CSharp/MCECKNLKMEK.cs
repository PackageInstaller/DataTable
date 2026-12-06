using System;
using System.Linq;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MCECKNLKMEK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class OGOFOKPKOCP
	{
		public Action<bool> FLENMJFHPKK;

		public OGOFOKPKOCP()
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

	private static readonly int FIKGBBEJGEI = Animator.StringToHash("State");

	private OGOFOKPKOCP PMPAIBDPJIO;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GAPBBEOBNKF;

	private Button GDAFPBPJKPG;

	private ScrollListChild LHLAAEDHKGI;

	private Animator KNLOEPNJDIK;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		LHLAAEDHKGI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAttributeList");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	private void NLDOADIGHNG()
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xE4*/;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PMPAIBDPJIO = (OGOFOKPKOCP)MMCIMBBDCPD.CEGOMBCLFEM;
		GDAFPBPJKPG.ABKMCKCGHPF(NLDOADIGHNG);
		IPNFKGMIGKJ();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		KNLOEPNJDIK.Rebind();
		KNLOEPNJDIK.SetBool(FIKGBBEJGEI, value: true);
	}

	private void IPNFKGMIGKJ()
	{
		uint num = Singleton<ELCLECKEIGP>.Instance.NIHEDHBBFOA;
		KIKJDCOFFCL dataById = LKPKEOCIFAI.LKIOOPGAHFC.GetDataById(num);
		LHLAAEDHKGI.PNIJEOPHBEE();
		new FMPMCGNJNPB(LHLAAEDHKGI.JBJILGPFMHJ()).MPHJAACACAG(dataById.HJIEKEMOAPE, dataById.AGIAEBKPEIM.First());
		GAPBBEOBNKF.text = num.ToString();
	}

	public MCECKNLKMEK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<MessageSystemEx>.Instance.SendMessage(41309u, null);
		PMPAIBDPJIO?.FLENMJFHPKK?.Invoke(obj: true);
	}
}
