using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IFJGDNMINEN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private IKNJDCOHGPN OFFKBMHLHEF;

	private List<CBFDLEMLGCH> JHGOMKODEBB;

	private bool AAPGMLLHCHJ = true;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MKKIEBOAPAL;

	private Text JDHONFBEKIM;

	private ScrollListChild BPBNPJJHEKA;

	private RectTransform AEJKHIPKDNJ;

	private Button HLBCLDBCECP;

	private Button EKLHLCICAGO;

	public IFJGDNMINEN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM is bool aAPGMLLHCHJ)
		{
			AAPGMLLHCHJ = aAPGMLLHCHJ;
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MKKIEBOAPAL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close1");
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level");
		BPBNPJJHEKA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild");
		AEJKHIPKDNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Action");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
	}

	protected override void FALCDMCOLAO()
	{
		KOLLBCBJPCF.BMEMGGNDHLN();
		BPBNPJJHEKA.GCOIBHGFMOC();
		JHGOMKODEBB.Clear();
		base.FALCDMCOLAO();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, GDAFPBPJKPG);
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MKKIEBOAPAL).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = BELMFFBCGBO;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = DHKANLEIBBF;
		AEJKHIPKDNJ?.gameObject.SetActive(AAPGMLLHCHJ);
		OFFKBMHLHEF = IKNJDCOHGPN.GMBACJEEACH();
		List<uint> list = OFFKBMHLHEF.AKFBPHIKGDJ.EJMNFPHKEHM();
		JHGOMKODEBB = new List<CBFDLEMLGCH>(list.Count);
		foreach (uint item in list)
		{
			CBFDLEMLGCH cBFDLEMLGCH = new CBFDLEMLGCH(BPBNPJJHEKA.JBJILGPFMHJ());
			cBFDLEMLGCH.EPCNDENDMDJ(BLNADMDHGNK);
			cBFDLEMLGCH.GHFBIPNAGJM(AAPGMLLHCHJ);
			uint num = (AAPGMLLHCHJ ? OFFKBMHLHEF.DOBPJKAEKBP.IFOIIEDEGLE(item) : OFFKBMHLHEF.DOBPJKAEKBP.FJIGIBEMGFF(item));
			string text = OFFKBMHLHEF.AKFBPHIKGDJ.OJEPPHJHBAF(item);
			if (num != 0)
			{
				text += $" <color=#e24c38>+{num}</color>";
			}
			cBFDLEMLGCH.PKBKGFGNFBL(item, text);
			uint jJDBINEHHEK = num;
			cBFDLEMLGCH.ABAGOKIGIEJ(jJDBINEHHEK);
			JHGOMKODEBB.Add(cBFDLEMLGCH);
		}
		BLNADMDHGNK();
	}

	protected override void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object KFGMKBJHBGB, bool GGFGOGAMPAF)
	{
		base.KHFKMDGIENM(LJOKKHADJFE, PDPDNNHGBML, KFGMKBJHBGB, GGFGOGAMPAF);
		CABFAEFNFJI();
	}

	private void BELMFFBCGBO(GameObject PJIBLJBPEAO)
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

	private void DHKANLEIBBF(GameObject PJIBLJBPEAO)
	{
		foreach (CBFDLEMLGCH item in JHGOMKODEBB)
		{
			OFFKBMHLHEF.DOBPJKAEKBP.CCHNFCCDCCF(item.NLCEOGLCJCH, item.CBLHHMLLKCE);
			PGCDLFJOLEL.JLMFMPLFJFL($"/RogueV2/Challenge/{OFFKBMHLHEF.AKFBPHIKGDJ.EGLPDPCLLEL.IHCHOJFOAAJ}/{item.NLCEOGLCJCH}", (int)item.CBLHHMLLKCE);
		}
		OBBAHOMKLNP();
	}

	private void BLNADMDHGNK()
	{
		uint num = 0u;
		foreach (CBFDLEMLGCH item in JHGOMKODEBB)
		{
			num += item.CBLHHMLLKCE;
		}
		JDHONFBEKIM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(382062), num);
	}
}
