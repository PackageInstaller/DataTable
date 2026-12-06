using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MEBPHCONCPB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private IKNJDCOHGPN OFFKBMHLHEF;

	private uint PHCADDKOBOK;

	private List<PMFNHMKDIMJ> NJCPAAGCFIA = new List<PMFNHMKDIMJ>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private Text ALECGJNLLNK;

	private ScrollListChild BPBNPJJHEKA;

	private ScrollListChild AHEKAJBMAIF;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		BPBNPJJHEKA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild");
		AHEKAJBMAIF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Final");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = PMFPKGHKKNI;
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, OMBLGEKENFA);
		OFFKBMHLHEF = IKNJDCOHGPN.GMBACJEEACH();
		foreach (uint item in OFFKBMHLHEF.AKFBPHIKGDJ.NLOJCNMEIKJ())
		{
			NKBILMBBIKL dataById = LKPKEOCIFAI.DGNPEIAHDAM.GetDataById(item);
			if (dataById.PBEJLPDBFKO == 2)
			{
				PMFNHMKDIMJ pMFNHMKDIMJ = new PMFNHMKDIMJ(AHEKAJBMAIF.JBJILGPFMHJ());
				pMFNHMKDIMJ.PKBKGFGNFBL(dataById);
				NJCPAAGCFIA.Add(pMFNHMKDIMJ);
			}
			else
			{
				PMFNHMKDIMJ pMFNHMKDIMJ2 = new PMFNHMKDIMJ(BPBNPJJHEKA.JBJILGPFMHJ());
				pMFNHMKDIMJ2.PKBKGFGNFBL(dataById);
				NJCPAAGCFIA.Add(pMFNHMKDIMJ2);
			}
		}
		BLNADMDHGNK();
	}

	private void BLNADMDHGNK()
	{
		(int, int) tuple = OFFKBMHLHEF.KDLMMKDBNIE.BMKFOLIDFEP();
		ALECGJNLLNK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(382025), tuple.Item1, tuple.Item2);
		foreach (PMFNHMKDIMJ nJCPAAGCFIum in NJCPAAGCFIA)
		{
			nJCPAAGCFIum.OOBMAFNFHCM();
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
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

	public MEBPHCONCPB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
	}

	protected override void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object KFGMKBJHBGB, bool GGFGOGAMPAF)
	{
		base.KHFKMDGIENM(LJOKKHADJFE, PDPDNNHGBML, KFGMKBJHBGB, GGFGOGAMPAF);
		CABFAEFNFJI();
	}

	protected override void FALCDMCOLAO()
	{
		KOLLBCBJPCF.BMEMGGNDHLN();
		NJCPAAGCFIA.Clear();
		AHEKAJBMAIF.GCOIBHGFMOC();
		BPBNPJJHEKA.GCOIBHGFMOC();
		base.FALCDMCOLAO();
	}
}
