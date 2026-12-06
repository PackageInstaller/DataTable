using System.Collections.Generic;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KCAOJANCOEK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private DANBANMBJHL DPOJDKCOLCA;

	private List<PJNCEDLJHLL> PEMAAABMCHN = new List<PJNCEDLJHLL>();

	private uint AEOGONDJLKH;

	private LuaBindingNew EBPOFLJGDIC;

	private Button LKCDBAIEFKO;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private RectTransform DFPEHKNGGPM;

	private RectTransform IKENEOJGBGO;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild CAGOOGALKNF;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LKCDBAIEFKO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Start");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		DFPEHKNGGPM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_ImgArrow1");
		IKENEOJGBGO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_ImgArrow2");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
	}

	private void JOPOBCPDHCB()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = FPACMHCIAJP;
		MHCKECCEIAH.DCCGIKDBLPO(LKCDBAIEFKO).onClick = EKDBNFGOFHG;
	}

	private void JHFGNMKEANC(int MKMECBCAONH)
	{
		if (MKMECBCAONH == -1000001)
		{
			Singleton<OMJKCNPMLBH>.Instance.CMOAPHLBAJD(Singleton<BDFHNBHCONP>.Instance.HALKIJFLACK, AEOGONDJLKH, Singleton<LLDABKLNGOM>.Instance.DBAOJAMOMGC);
			Singleton<LLDABKLNGOM>.Instance.PILFGDCHEAF(Singleton<BDFHNBHCONP>.Instance.PFAOIOFDNDI.ONICPOLHFEP);
			Singleton<FBMILMFLJFI>.Instance.EMCKNBHCAHB();
		}
	}

	private void FPACMHCIAJP(GameObject PJIBLJBPEAO)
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

	public KCAOJANCOEK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	private void EKDBNFGOFHG(GameObject PJIBLJBPEAO)
	{
		Singleton<BDFHNBHCONP>.Instance.KPIGBAPLNDO(Singleton<LLDABKLNGOM>.Instance.DCMDGJBDAFI, AEOGONDJLKH, JHFGNMKEANC);
	}

	private void OONPFEHKJFE()
	{
		RepeatedField<uint> repeatedField = DPOJDKCOLCA.GBLNDGCCJJJ;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			PJNCEDLJHLL pJNCEDLJHLL = null;
			if (i >= PEMAAABMCHN.Count)
			{
				pJNCEDLJHLL = new PJNCEDLJHLL(FAALMOIFKAC.GHHMGPGKEBD());
				PEMAAABMCHN.Add(pJNCEDLJHLL);
			}
			else
			{
				pJNCEDLJHLL = PEMAAABMCHN.get_Item(i);
			}
			pJNCEDLJHLL.PKBKGFGNFBL(repeatedField[i], CKPMCCCGHCG);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JOPOBCPDHCB();
		DPOJDKCOLCA = LKPKEOCIFAI.NLLCGKOLKID.GetDataById(Singleton<BDFHNBHCONP>.Instance.HALKIJFLACK);
		OONPFEHKJFE();
		CKPMCCCGHCG(DPOJDKCOLCA.GBLNDGCCJJJ[0], PEMAAABMCHN.get_Item(0));
	}

	private void CKPMCCCGHCG(uint AJHOHMNKFJH, PJNCEDLJHLL MHKAFCPGLBK)
	{
		AEOGONDJLKH = AJHOHMNKFJH;
		for (int i = 0; i < PEMAAABMCHN.Count; i++)
		{
			PEMAAABMCHN.get_Item(i).ABDJHMBFMBN(NGADOECMJMP: true);
			PEMAAABMCHN.get_Item(i).PKBOPPHBMCE(OMMJIBKJKGE.KOKDAPHLDLA);
		}
		MHKAFCPGLBK.ABDJHMBFMBN(NGADOECMJMP: false);
		MHKAFCPGLBK.PKBOPPHBMCE(OMMJIBKJKGE.FEEJPOONKEC);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		for (int i = 0; i < PEMAAABMCHN.Count; i++)
		{
			PEMAAABMCHN.get_Item(i).MHEEICBDOEE();
		}
		PEMAAABMCHN.Clear();
	}
}
