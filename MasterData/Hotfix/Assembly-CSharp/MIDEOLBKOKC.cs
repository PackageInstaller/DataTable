using System.Runtime.CompilerServices;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MIDEOLBKOKC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint ADBFHJCNNJJ;

	private uint JPAPGDJCKHM;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Text JLANDIPLNBF;

	private Text DCLHIBHKHKB;

	private Button GDAFPBPJKPG;

	private ScrollRect FGCAIJDMMHH;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		FGCAIJDMMHH = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpDescribe");
	}

	public MIDEOLBKOKC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		ADBFHJCNNJJ = (uint)BLBAOLKJKLI.CEGOMBCLFEM;
	}

	private void PEFEECLIDJG()
	{
		GDAFPBPJKPG.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
	}

	private void BLNADMDHGNK()
	{
		foreach (GKJIJCBHLCJ item in LKPKEOCIFAI.ALGLLADMOEN.GetList())
		{
			if (item.CICBJAGANKJ == ADBFHJCNNJJ && item.OPLCEEHMELG != 0)
			{
				JPAPGDJCKHM = item.OPLCEEHMELG;
			}
		}
		LOBOHHCJIFM dataById = LKPKEOCIFAI.HPNBDDACHGE.GetDataById(JPAPGDJCKHM);
		if (dataById == null)
		{
			LoggerHelper.Error($"没有相关纪念品id：{ADBFHJCNNJJ}信相关配置，请检查配置");
			return;
		}
		MDPHBEDHNFI.text = dataById.GOLAOIABNFD.EFBNCCHMFCE;
		JLANDIPLNBF.text = dataById.NGKDJOAJPGD.EFBNCCHMFCE;
		DCLHIBHKHKB.text = dataById.OEDBMKNOLAF.EFBNCCHMFCE;
		FGCAIJDMMHH.verticalNormalizedPosition = 1f;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PEFEECLIDJG();
		BLNADMDHGNK();
	}

	[CompilerGenerated]
	private void CNHCOMCNMBB(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}
}
