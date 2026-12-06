using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FKHFNGEKIIB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint KOKKEMABOMA;

	private Texture AOADCNPBNJH;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private RawImage FOBCCEGPHCE;

	private Button MDOKDHOMPNJ;

	public FKHFNGEKIIB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		KOKKEMABOMA = (uint)BLBAOLKJKLI.CEGOMBCLFEM;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PEFEECLIDJG();
		BLNADMDHGNK();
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (AOADCNPBNJH != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(AOADCNPBNJH);
			AOADCNPBNJH = null;
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<RawImage>("mImg_Pic");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
	}

	private void BLNADMDHGNK()
	{
		PALHEGKLGIL dataById = LKPKEOCIFAI.ANCOPMPACGP.GetDataById(KOKKEMABOMA, ignoreEmpty: true);
		if (dataById != null)
		{
			AOADCNPBNJH = Singleton<JIHMNDGPNMF>.Instance.NOKJENGDOCF(dataById.EALOGOBLEGN);
			if (AOADCNPBNJH != null)
			{
				FOBCCEGPHCE.texture = AOADCNPBNJH;
				FOBCCEGPHCE.uvRect = new Rect(0f, 0.25f, 1f, 0.5f);
				FOBCCEGPHCE.SetNativeSize();
			}
		}
	}

	private void PEFEECLIDJG()
	{
		MDOKDHOMPNJ.HNHNMLLJGOI(PMFPKGHKKNI);
	}
}
