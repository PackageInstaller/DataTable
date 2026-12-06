using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GJKKAGCEPDH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class POANEPOBCJB
	{
		public uint IHAAMANEKNM;

		public HashSet<uint> DICNLKACNLM;

		public POANEPOBCJB()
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

	private List<BDLGLNFJLKA> NJCPAAGCFIA = new List<BDLGLNFJLKA>();

	private POANEPOBCJB LADMAMLMJLG;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private ScrollListChild BPBNPJJHEKA;

	protected override void FALCDMCOLAO()
	{
		KOLLBCBJPCF.BMEMGGNDHLN();
		BPBNPJJHEKA.PNIJEOPHBEE();
		NJCPAAGCFIA.Clear();
		base.FALCDMCOLAO();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, GDAFPBPJKPG);
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
		try
		{
			LADMAMLMJLG = MMCIMBBDCPD.CEGOMBCLFEM as POANEPOBCJB;
			foreach (uint item in LADMAMLMJLG.DICNLKACNLM)
			{
				CFEAMNMAPBE dataById = LKPKEOCIFAI.HBOKCIPFMGE.GetDataById(item);
				BDLGLNFJLKA bDLGLNFJLKA = new BDLGLNFJLKA(BPBNPJJHEKA.JBJILGPFMHJ());
				bDLGLNFJLKA.PKBKGFGNFBL(dataById, LADMAMLMJLG.IHAAMANEKNM == item);
				NJCPAAGCFIA.Add(bDLGLNFJLKA);
			}
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
		}
	}

	public GJKKAGCEPDH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object KFGMKBJHBGB, bool GGFGOGAMPAF)
	{
		base.KHFKMDGIENM(LJOKKHADJFE, PDPDNNHGBML, KFGMKBJHBGB, GGFGOGAMPAF);
		CABFAEFNFJI();
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		BPBNPJJHEKA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}
}
