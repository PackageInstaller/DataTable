using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using Utage;
using XLua.LuaUiBind;

public class LMJHFHGMNOA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class HHBMFIGECNL
	{
		public uint BBADBPKMNDA;

		public uint LBDGPDDJFGL;

		public HHBMFIGECNL()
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

	private uint BBADBPKMNDA;

	private uint LBDGPDDJFGL;

	private LuaBindingNew EBPOFLJGDIC;

	private Text EGGFMCMCMOK;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button GGPMFIEAIDD;

	private Button KGLJMHCFNAP;

	private RectTransform INDJIGPILHB;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		GGPMFIEAIDD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBuy");
		KGLJMHCFNAP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnInvite");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BECGLGNGOJH();
		BAPLPIKFMKH();
	}

	private void EJLFEFIKMJD(GameObject ILBHDFODPJI)
	{
		OBBAHOMKLNP();
		Singleton<GAGOEMAOEOB>.Instance.KPAINPNLFCE(BBADBPKMNDA);
	}

	public LMJHFHGMNOA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM is HHBMFIGECNL hHBMFIGECNL)
		{
			BBADBPKMNDA = hHBMFIGECNL.BBADBPKMNDA;
			LBDGPDDJFGL = hHBMFIGECNL.LBDGPDDJFGL;
		}
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(GGPMFIEAIDD).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(KGLJMHCFNAP).onClick = null;
	}

	private void JDCDBANLCCB(GameObject ILBHDFODPJI)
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

	private void BECGLGNGOJH()
	{
		uint num = Singleton<GAGOEMAOEOB>.Instance.AJGCCJJMBOE(LBDGPDDJFGL);
		KHLHEMECDPM dataById = LKPKEOCIFAI.GFPDNAOJING.GetDataById(LBDGPDDJFGL);
		IONLBPFBHCB dataById2 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		List<MPCAEBJJGFD> list = HOMJKCMHFCE.FKPHOLEIBBK(dataById.AGIAEBKPEIM);
		if (list.Count <= 0)
		{
			LoggerHelper.Error("商品(" + dataById.LOFOELMBDBM.EFBNCCHMFCE + ")绑定的奖励(" + dataById.AGIAEBKPEIM + ")有误，请确定配置。");
			return;
		}
		OIJFLKHENML dataById3 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(list.get_Item(0).IMJMMNPMIEH);
		if (dataById3 != null)
		{
			string text = ColorUtil.AddColorTag(dataById3.LOFOELMBDBM.EFBNCCHMFCE, HOMJKCMHFCE.BNKHNBLJLLJ(dataById3.LLHOLOLDGHL));
			EGGFMCMCMOK.text = HOMJKCMHFCE.OEFJKLGKDEC(279010, num, text, dataById2.IMIEEMKCOIF);
		}
	}

	private void DKOBKGGBFPB(GameObject ILBHDFODPJI)
	{
		OBBAHOMKLNP();
		KHLHEMECDPM dataById = LKPKEOCIFAI.GFPDNAOJING.GetDataById(LBDGPDDJFGL);
		List<MPCAEBJJGFD> list = HOMJKCMHFCE.FKPHOLEIBBK(dataById.AGIAEBKPEIM);
		uint pJKJJMPGAJL = 0u;
		for (int i = 0; i < list.Count; i++)
		{
			OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(list.get_Item(i).IMJMMNPMIEH);
			if (dataById2.PAPJDGEPNMB == 13)
			{
				pJKJJMPGAJL = (uint)dataById2.FJOHFBDLKDH[0];
				break;
			}
		}
		DPAHFGLAJGK.KMCOJAJKKKK kMCOJAJKKKK = new DPAHFGLAJGK.KMCOJAJKKKK(pJKJJMPGAJL, dataById.LCHJEDDDPLP);
		kMCOJAJKKKK.JIKMHHMOFHD = Singleton<GAGOEMAOEOB>.Instance.CBHELCKBLBK(LBDGPDDJFGL);
		kMCOJAJKKKK.CIJCGLFHPIH(() =>
		{
			Singleton<GAGOEMAOEOB>.Instance.KANIBGJLAED(BBADBPKMNDA, LBDGPDDJFGL);
		});
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreChrSkinBuyDialog, kMCOJAJKKKK);
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		base.FALCDMCOLAO();
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(GGPMFIEAIDD).onClick = DKOBKGGBFPB;
		MHCKECCEIAH.DCCGIKDBLPO(KGLJMHCFNAP).onClick = EJLFEFIKMJD;
	}

	[CompilerGenerated]
	private void GKPBLHNDGCN()
	{
		Singleton<GAGOEMAOEOB>.Instance.KANIBGJLAED(BBADBPKMNDA, LBDGPDDJFGL);
	}
}
