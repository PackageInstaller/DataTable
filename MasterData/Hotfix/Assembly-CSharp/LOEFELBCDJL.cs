using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LOEFELBCDJL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class JHFADCICPPN
	{
		public HashSet<uint> NNCAANMCPEJ;

		public HashSet<uint> NFGIOIFGBHL;

		public HashSet<uint> FNIEJJNLCDF;

		public Action JJKNCOLEFOO;

		public JHFADCICPPN()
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

	private JHFADCICPPN PIHNHAGCCOM;

	private JIKCMPPLPFJ OHHBLEDOCCL;

	private JIKCMPPLPFJ ICIBOODNJEB;

	private JIKCMPPLPFJ HJNDAKFMMND;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button EFNGIBDCLCK;

	private Button AHPKDCHMMLK;

	private ScrollListChild FAALMOIFKAC;

	public LOEFELBCDJL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		PIHNHAGCCOM = BLBAOLKJKLI.CEGOMBCLFEM as JHFADCICPPN;
	}

	private void FENBNFIADNK(GameObject PJIBLJBPEAO)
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

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		OHHBLEDOCCL.AGHHMENBCAK(PIHNHAGCCOM.NNCAANMCPEJ.Count > 0);
		ICIBOODNJEB.AGHHMENBCAK(PIHNHAGCCOM.NFGIOIFGBHL.Count > 0);
		HJNDAKFMMND.AGHHMENBCAK(PIHNHAGCCOM.FNIEJJNLCDF.Count > 0);
		OHHBLEDOCCL.PKBKGFGNFBL(HOMJKCMHFCE.OEFJKLGKDEC(823020), PIHNHAGCCOM.NNCAANMCPEJ);
		ICIBOODNJEB.PKBKGFGNFBL(HOMJKCMHFCE.OEFJKLGKDEC(823021), PIHNHAGCCOM.NFGIOIFGBHL);
		HJNDAKFMMND.PKBKGFGNFBL(HOMJKCMHFCE.OEFJKLGKDEC(823022), PIHNHAGCCOM.FNIEJJNLCDF);
	}

	private void KIDDODKFDKF(GameObject PJIBLJBPEAO)
	{
		OBBAHOMKLNP();
		PIHNHAGCCOM.JJKNCOLEFOO?.Invoke();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		OHHBLEDOCCL = new JIKCMPPLPFJ(FAALMOIFKAC.GHHMGPGKEBD());
		ICIBOODNJEB = new JIKCMPPLPFJ(FAALMOIFKAC.GHHMGPGKEBD());
		HJNDAKFMMND = new JIKCMPPLPFJ(FAALMOIFKAC.GHHMGPGKEBD());
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = FENBNFIADNK;
		ButtonEventTriggerListener.GMBACJEEACH(EFNGIBDCLCK).onClick = FENBNFIADNK;
		ButtonEventTriggerListener.GMBACJEEACH(MDOKDHOMPNJ).onClick = FENBNFIADNK;
		ButtonEventTriggerListener.GMBACJEEACH(AHPKDCHMMLK).onClick = KIDDODKFDKF;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}
}
