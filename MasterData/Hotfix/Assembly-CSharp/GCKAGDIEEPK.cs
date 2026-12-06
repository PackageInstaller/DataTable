using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GCKAGDIEEPK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private int HNJDPGKLKAK;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MKKIEBOAPAL;

	private Text JDHONFBEKIM;

	private Text BALPIFAECBK;

	private ScrollListChild BPBNPJJHEKA;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, GDAFPBPJKPG);
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MKKIEBOAPAL).onClick = PMFPKGHKKNI;
		IKNJDCOHGPN iKNJDCOHGPN = IKNJDCOHGPN.GMBACJEEACH();
		uint num = 0u;
		num = ((HNJDPGKLKAK <= 0) ? (iKNJDCOHGPN.GKOCPPCFGLO?.GBAHOHHICCB.MMDABBJGEAC ?? 0) : ((uint)HNJDPGKLKAK));
		foreach (uint item in iKNJDCOHGPN.AKFBPHIKGDJ.LCLLNMKHOKJ())
		{
			MJABPNIMNFJ dataById = LKPKEOCIFAI.MCKOANPMAPJ.GetDataById(item);
			if (dataById != null && dataById.CKKJHFLBMDM != 0)
			{
				HAMAECMLOOC hAMAECMLOOC = new HAMAECMLOOC(BPBNPJJHEKA.JBJILGPFMHJ());
				hAMAECMLOOC.FEFCMDCNIAL(item);
				hAMAECMLOOC.OCJHPGDFPFE(item == num);
			}
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MKKIEBOAPAL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close1");
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		BPBNPJJHEKA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild");
	}

	public GCKAGDIEEPK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM is uint hNJDPGKLKAK)
		{
			HNJDPGKLKAK = (int)hNJDPGKLKAK;
		}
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

	protected override void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object KFGMKBJHBGB, bool GGFGOGAMPAF)
	{
		base.KHFKMDGIENM(LJOKKHADJFE, PDPDNNHGBML, KFGMKBJHBGB, GGFGOGAMPAF);
		CABFAEFNFJI();
	}

	protected override void FALCDMCOLAO()
	{
		KOLLBCBJPCF.BMEMGGNDHLN();
		BPBNPJJHEKA.GCOIBHGFMOC();
		base.FALCDMCOLAO();
	}
}
