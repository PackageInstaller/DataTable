using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GANBLJADODJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class ANDDOKKBPLO
	{
		public uint FNDIHMBGMJJ;

		public ANDDOKKBPLO()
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

	[CompilerGenerated]
	private sealed class OMCBCHCLLNC
	{
		public int index;

		public GANBLJADODJ _003C_003E4__this;

		public OMCBCHCLLNC()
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

		internal void LOLAHEANDMD(object obj)
		{
			_003C_003E4__this.CMKMNMPAKDE.CHMBEHKCGJE(index);
		}
	}

	private uint MOPAOOBHOAK;

	private RepeatedField<uint> BDEHDBKJDDB;

	private AJKNCHEJGEA NLEILHGLGBC;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private SuperChatScrollerController CMKMNMPAKDE;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JLJCALAECFH();
		CMKMNMPAKDE.FNDPOPNPFMI = GKLOCCJHCMN;
		CMKMNMPAKDE.PLPAJEHLGFB = LONFKADMIAH;
		uint num = ((MOPAOOBHOAK != 0) ? MOPAOOBHOAK : Singleton<DJPFBGFCPHG>.Instance.MGHAHEAOMCA);
		KCLHJMIBIGJ dataById = LKPKEOCIFAI.NCJNKAMDEOH.GetDataById(num);
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.EDGGLLGJMLH.GetDataById(dataById.IFPHLBGDADC)?.BJHIGAPDGBP;
		if (repeatedField == null)
		{
			return;
		}
		OMCBCHCLLNC CS_0024_003C_003E8__locals6 = new OMCBCHCLLNC();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		BDEHDBKJDDB = repeatedField;
		CMKMNMPAKDE.NDHGHLJMJKB = BDEHDBKJDDB.Count;
		CMKMNMPAKDE.OOBMAFNFHCM();
		CS_0024_003C_003E8__locals6.index = BDEHDBKJDDB.Count - 1;
		for (int i = 0; i < BDEHDBKJDDB.Count; i++)
		{
			EKGHIEDEMBA dataById2 = LKPKEOCIFAI.GDLHHABMMDM.GetDataById(BDEHDBKJDDB[i]);
			if (MOPAOOBHOAK != 0)
			{
				if (dataById2.JJDBINEHHEK == Singleton<DJPFBGFCPHG>.Instance.KNENEGNKHEB(num))
				{
					CS_0024_003C_003E8__locals6.index = i;
				}
			}
			else if (dataById2.JJDBINEHHEK == Singleton<DJPFBGFCPHG>.Instance.EDJOGLDMKIF)
			{
				CS_0024_003C_003E8__locals6.index = i;
			}
		}
		NLEILHGLGBC = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.2f, (object obj) =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.CMKMNMPAKDE.CHMBEHKCGJE(CS_0024_003C_003E8__locals6.index);
		});
	}

	private void ELNDJNFKFON(GameObject PJIBLJBPEAO)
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
		NLEILHGLGBC?.OFCHJEBIIKP();
		NLEILHGLGBC = null;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void JLJCALAECFH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = ELNDJNFKFON;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = ELNDJNFKFON;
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

	private void GKLOCCJHCMN(LoopListViewItem2ForChat BPNAMLNEDMJ)
	{
		EABDBIIIKEA iMBDBDFDNLH = new EABDBIIIKEA(BPNAMLNEDMJ.transform);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	public GANBLJADODJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is ANDDOKKBPLO aNDDOKKBPLO)
		{
			MOPAOOBHOAK = aNDDOKKBPLO.FNDIHMBGMJJ;
		}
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperChatScrollerController>("mSuperGridScrollerController_GrpList");
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopListViewItem2ForChat BPNAMLNEDMJ)
	{
		(BPNAMLNEDMJ.DMLAAAJAFLL as EABDBIIIKEA).PKBKGFGNFBL(JFDBEBMJNEE, BDEHDBKJDDB[JFDBEBMJNEE], MOPAOOBHOAK);
	}
}
