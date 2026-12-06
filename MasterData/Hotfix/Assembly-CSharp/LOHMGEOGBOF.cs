using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LOHMGEOGBOF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class AIMHCJGAOMJ
	{
		public uint GLMHFKJLMDP;

		public AIMHCJGAOMJ(uint GLMHFKJLMDP)
		{
			this.GLMHFKJLMDP = GLMHFKJLMDP;
		}
	}

	private AIMHCJGAOMJ IDFBMBLBLPB;

	private List<AAGFPNLJNJN> ODOFBGJCOIF = new List<AAGFPNLJNJN>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private RectTransform INDJIGPILHB;

	private ScrollListChild FAALMOIFKAC;

	private ScrollRect ODDKEKFADEO;

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = CAEBIIHMHNN;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = CAEBIIHMHNN;
		foreach (uint item in LKPKEOCIFAI.OJOIIKPMCHJ.GetDataById(IDFBMBLBLPB.GLMHFKJLMDP).BJHIGAPDGBP)
		{
			AAGFPNLJNJN dataById = LKPKEOCIFAI.HPGFBCCHFHC.GetDataById(item);
			ODOFBGJCOIF.Add(dataById);
		}
		ODOFBGJCOIF = ODOFBGJCOIF.OrderBy((AAGFPNLJNJN x) => x.JJDBINEHHEK).ToList();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		ODDKEKFADEO = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpList");
	}

	public LOHMGEOGBOF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void CAEBIIHMHNN(GameObject PJIBLJBPEAO)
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

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		ODDKEKFADEO.verticalNormalizedPosition = 1f;
		FAALMOIFKAC.PNIJEOPHBEE();
		foreach (AAGFPNLJNJN item in ODOFBGJCOIF)
		{
			new NHINDPKJLII(FAALMOIFKAC.JBJILGPFMHJ()).PKBKGFGNFBL(item);
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		IDFBMBLBLPB = MMCIMBBDCPD.CEGOMBCLFEM as AIMHCJGAOMJ;
		ODOFBGJCOIF.Clear();
	}
}
