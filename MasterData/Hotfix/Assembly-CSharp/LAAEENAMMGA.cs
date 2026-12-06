using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LAAEENAMMGA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<ONFNGGELFAE> BIDNFMLKAGD = new List<ONFNGGELFAE>();

	private int HDMKLIHONJN;

	private AADMMJGCHJK LFGIJAEJCLA;

	private LuaBindingNew EBPOFLJGDIC;

	private Button DFKHKPJCBEP;

	private Button MDOKDHOMPNJ;

	private ScrollListChild JOKCHHEMMMA;

	private void FOAGAGHGOEM()
	{
		List<CANGFAFCLFG> list = Singleton<MGPGAIFINMN>.Instance.CDAPILCINGO();
		Transform childItem = JOKCHHEMMMA.childItem;
		int num = 0;
		foreach (CANGFAFCLFG item in list)
		{
			ONFNGGELFAE oNFNGGELFAE = new ONFNGGELFAE(Object.Instantiate(childItem, JOKCHHEMMMA.transform));
			oNFNGGELFAE.PKBKGFGNFBL(num, item, HDMKLIHONJN, () =>
			{
				FMKPEMJOGKN();
			});
			num++;
			BIDNFMLKAGD.Add(oNFNGGELFAE);
		}
	}

	public new void OOBMAFNFHCM()
	{
		foreach (ONFNGGELFAE item in BIDNFMLKAGD)
		{
			item?.OOBMAFNFHCM();
		}
	}

	public LAAEENAMMGA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		HDMKLIHONJN = (int)BLBAOLKJKLI.CEGOMBCLFEM;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		JOKCHHEMMMA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollItem_Element");
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xE6*/;
	}

	[CompilerGenerated]
	private void GCANMOPELJM()
	{
		FMKPEMJOGKN();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		FOAGAGHGOEM();
		LFGIJAEJCLA = (DNJBEJGCEKM msg) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		Singleton<MessageSystemEx>.Instance.AddListener(6008u, LFGIJAEJCLA);
	}

	protected override void INBCAKGPCNG()
	{
		base.INBCAKGPCNG();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(DFKHKPJCBEP).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
		BIDNFMLKAGD = new List<ONFNGGELFAE>();
	}

	protected override void FALCDMCOLAO()
	{
		if (BIDNFMLKAGD != null)
		{
			for (int i = 0; i < BIDNFMLKAGD.Count; i++)
			{
				BIDNFMLKAGD.get_Item(i)?.MHEEICBDOEE();
			}
		}
		Singleton<MessageSystemEx>.Instance.RemoveListener(6008u, LFGIJAEJCLA);
		base.FALCDMCOLAO();
	}

	private void FMKPEMJOGKN()
	{
		OOBMAFNFHCM();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		OOBMAFNFHCM();
	}

	protected override void MHEEICBDOEE()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ ^ /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
