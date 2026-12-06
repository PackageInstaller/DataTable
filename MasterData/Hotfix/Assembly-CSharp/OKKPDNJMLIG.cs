using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OKKPDNJMLIG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private OMJJABGPOJB IEHJGDFOIFB;

	private List<uint> MKBBMJOLNHO;

	private int BNOGHFEADGN = -1;

	private List<OCDPEMMOHNK> NOFNFIBPBCJ = new List<OCDPEMMOHNK>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button EFNGIBDCLCK;

	private Button AHPKDCHMMLK;

	private RectTransform INDJIGPILHB;

	private ScrollListChild FAALMOIFKAC;

	private Text FMPEDIBPFIE;

	private Text MDPHBEDHNFI;

	private Text DCMBJCNLOPN;

	private void NLDOADIGHNG()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGuildJoinLabelChooseDialog);
	}

	private void NMGGHMIEONN()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = ELNDJNFKFON;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = ELNDJNFKFON;
		MHCKECCEIAH.DCCGIKDBLPO(EFNGIBDCLCK).onClick = ELNDJNFKFON;
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = PKKDCGOHICB;
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void FNJPAKCNHFP()
	{
		for (int i = 0; i < IEHJGDFOIFB.GFJNNAJHGCB.Count; i++)
		{
			int num = MKBBMJOLNHO.IndexOf(IEHJGDFOIFB.GFJNNAJHGCB.get_Item(i));
			if (num > -1)
			{
				NOFNFIBPBCJ.get_Item(num).FFCMNMGOOHN(i + 1);
			}
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		FMPEDIBPFIE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Choose");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		DCMBJCNLOPN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Desc");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void PKKDCGOHICB(GameObject PJIBLJBPEAO)
	{
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(113039));
		IEHJGDFOIFB.HPNJLGMHKAB?.Invoke(IEHJGDFOIFB.GFJNNAJHGCB);
		NLDOADIGHNG();
	}

	public OKKPDNJMLIG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		IEHJGDFOIFB = BLBAOLKJKLI.CEGOMBCLFEM as OMJJABGPOJB;
	}

	private bool HDKMEMGEPGA(AMFFFIDGLBF MNPDIANPGJD)
	{
		if (MNPDIANPGJD.LPCJFHNJHGJ[0] == 0)
		{
			return true;
		}
		if (Singleton<BGOLELMCJCK>.Instance.ABCPDDIOOJG != null)
		{
			if (MNPDIANPGJD.JKDMCLFLPLF == 1 || Singleton<BGOLELMCJCK>.Instance.ABCPDDIOOJG.LMDGJGBIIGF.IndexOf(MNPDIANPGJD.IHCHOJFOAAJ) > -1)
			{
				return true;
			}
			return false;
		}
		return false;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void LOGBAKNKMNM()
	{
		MKBBMJOLNHO = new List<uint>();
		LKPKEOCIFAI.GGLFNJOJJLD.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.GGLFNJOJJLD.Count; i++)
		{
			if (HDKMEMGEPGA(LKPKEOCIFAI.GGLFNJOJJLD[i]))
			{
				MKBBMJOLNHO.Add(LKPKEOCIFAI.GGLFNJOJJLD[i].BJHIGAPDGBP);
			}
		}
		MKBBMJOLNHO.Sort();
		for (int j = 0; j < MKBBMJOLNHO.Count; j++)
		{
			OCDPEMMOHNK oCDPEMMOHNK = new OCDPEMMOHNK(FAALMOIFKAC.GHHMGPGKEBD());
			oCDPEMMOHNK.PKBKGFGNFBL(j, MKBBMJOLNHO.get_Item(j));
			oCDPEMMOHNK.PPCLPDHBEPJ(ECGJPGKGEDE);
			NOFNFIBPBCJ.Add(oCDPEMMOHNK);
		}
		FNJPAKCNHFP();
		PIFEODEPDGD();
		BNOGHFEADGN = 0;
		JBPKCCPHNCO();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		NMGGHMIEONN();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void ECGJPGKGEDE(int JFDBEBMJNEE, uint IHCHOJFOAAJ)
	{
		BNOGHFEADGN = JFDBEBMJNEE;
		JBPKCCPHNCO();
		if (!Singleton<BGOLELMCJCK>.Instance.EDHLEAACPEO(IHCHOJFOAAJ))
		{
			return;
		}
		int num = IEHJGDFOIFB.GFJNNAJHGCB.IndexOf(IHCHOJFOAAJ);
		if (num > -1)
		{
			NOFNFIBPBCJ.get_Item(JFDBEBMJNEE).FFCMNMGOOHN(0);
			IEHJGDFOIFB.GFJNNAJHGCB.RemoveAt(num);
			FNJPAKCNHFP();
		}
		else
		{
			if (IEHJGDFOIFB.GFJNNAJHGCB.Count >= LKPKEOCIFAI.LLICJMKAENC.MJMAMPLOFMN)
			{
				PDOCNHDPILG.JNOJPPPBCKA(HOMJKCMHFCE.OEFJKLGKDEC(390214));
				return;
			}
			NOFNFIBPBCJ.get_Item(JFDBEBMJNEE).FFCMNMGOOHN(IEHJGDFOIFB.GFJNNAJHGCB.Count + 1);
			IEHJGDFOIFB.GFJNNAJHGCB.Add(IHCHOJFOAAJ);
		}
		PIFEODEPDGD();
	}

	private void PIFEODEPDGD()
	{
		FMPEDIBPFIE.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(390069), IEHJGDFOIFB.GFJNNAJHGCB.Count, LKPKEOCIFAI.LLICJMKAENC.MJMAMPLOFMN);
	}

	private void ELNDJNFKFON(GameObject PJIBLJBPEAO)
	{
		NLDOADIGHNG();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		LOGBAKNKMNM();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void JBPKCCPHNCO()
	{
		if (BNOGHFEADGN < 0)
		{
			MDPHBEDHNFI.text = "";
			DCMBJCNLOPN.text = "";
		}
		else
		{
			AMFFFIDGLBF dataById = LKPKEOCIFAI.GGLFNJOJJLD.GetDataById(MKBBMJOLNHO.get_Item(BNOGHFEADGN));
			MDPHBEDHNFI.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.MOLMKCBPIAH);
			DCMBJCNLOPN.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.LFGKLDPELDJ);
		}
	}
}
