using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OBIBEPNIECF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class IKIGDEOEKKA
	{
		public OIJFLKHENML itemData;

		internal void KIOHKCDHOCN()
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRepositoryBoxDialog, itemData);
		}

		public IKIGDEOEKKA()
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

	private List<BBIPLPPPFFN> JPCDKDEOKMG = new List<BBIPLPPPFFN>();

	private LuaBindingNew EBPOFLJGDIC;

	private Component LDIMAGLOLCN;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private RectTransform INDJIGPILHB;

	private ScrollListChild FAALMOIFKAC;

	private Button EKLHLCICAGO;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EAIELJDFLDI();
		BLNADMDHGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_Text");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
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

	public OBIBEPNIECF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		JPCDKDEOKMG = BLBAOLKJKLI.CEGOMBCLFEM as List<BBIPLPPPFFN>;
	}

	private void BLNADMDHGNK()
	{
		if (JPCDKDEOKMG == null)
		{
			return;
		}
		foreach (BBIPLPPPFFN item in JPCDKDEOKMG)
		{
			IKIGDEOEKKA CS_0024_003C_003E8__locals6 = new IKIGDEOEKKA();
			CS_0024_003C_003E8__locals6.itemData = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item.CICBJAGANKJ);
			if (CS_0024_003C_003E8__locals6.itemData == null || CS_0024_003C_003E8__locals6.itemData.PEHPKKFOKGN == 0)
			{
				continue;
			}
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD());
			Action gLJMANKBFFB = null;
			if (CS_0024_003C_003E8__locals6.itemData.PAPJDGEPNMB == 8)
			{
				gLJMANKBFFB = () =>
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRepositoryBoxDialog, CS_0024_003C_003E8__locals6.itemData);
				};
			}
			mJHJCPICCOD.AGBIEHDPONB(DFCNLEAMKFG: LKPKEOCIFAI.HJEOEEHIBHG.HAPBLGOFMPL == 1, OEDJAIAEONJ: CS_0024_003C_003E8__locals6.itemData, INBEPFFJIJG: item.KPLBBCMGMKJ, FLHJHNHEODB: 0L, NNDHIEINDCA: false, BLPNAKJNIMC: null, GLJMANKBFFB: gLJMANKBFFB, LOJFBLFMMMJ: false, GLHLJCMAEEH: true, EKLEMOKFHNL: true, HKPEGBNEMKM: 0L);
		}
	}

	private void DHKANLEIBBF(GameObject PJIBLJBPEAO)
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

	private void EAIELJDFLDI()
	{
		GDAFPBPJKPG.HNHNMLLJGOI(DHKANLEIBBF);
		MDOKDHOMPNJ.HNHNMLLJGOI(DHKANLEIBBF);
		EKLHLCICAGO.HNHNMLLJGOI(DHKANLEIBBF);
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}
}
