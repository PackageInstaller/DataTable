using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HINDPHPEKON : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint NAJLGICBCHE;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Text HFNPHAELKID;

	private Text EGGFMCMCMOK;

	private Button MDOKDHOMPNJ;

	private void BLNADMDHGNK()
	{
		if (NAJLGICBCHE != 0)
		{
			IGNLPDCKGJD dataById = LKPKEOCIFAI.GDHEPFAPLCC.GetDataById(NAJLGICBCHE, ignoreEmpty: true);
			if (HFNPHAELKID != null)
			{
				HFNPHAELKID.text = ((dataById != null && dataById.IBMCDMHDJNO != null) ? dataById.IBMCDMHDJNO.EFBNCCHMFCE : string.Empty);
			}
			if (EGGFMCMCMOK != null)
			{
				EGGFMCMCMOK.text = ((dataById != null && dataById.EFAOABPGIJN != null) ? dataById.EFAOABPGIJN.EFBNCCHMFCE : string.Empty);
			}
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		HJOMJBKODMC();
		BLNADMDHGNK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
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

	private void HJOMJBKODMC()
	{
		GDAFPBPJKPG.HNHNMLLJGOI(PMFPKGHKKNI);
		MDOKDHOMPNJ.HNHNMLLJGOI(PMFPKGHKKNI);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		HFNPHAELKID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTitle");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
	}

	public HINDPHPEKON(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is uint nAJLGICBCHE)
		{
			NAJLGICBCHE = nAJLGICBCHE;
		}
	}
}
