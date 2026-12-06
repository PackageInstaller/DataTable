using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Data;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LBDPGPOAGFC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint GLMHFKJLMDP;

	private EOICOPLMKAL HFFBNOLPGEK;

	private Action JFDLCLPGJPJ;

	private AJKNCHEJGEA POMJAFHMFNI;

	private AJKNCHEJGEA BOMKPBHBCBC;

	private List<BKECPHEFIFD> BIDNFMLKAGD = new List<BKECPHEFIFD>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text KKCAKFGEILN;

	private Text ALECGJNLLNK;

	private Button GDAFPBPJKPG;

	private ScrollListChild FAALMOIFKAC;

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		FCHGPGONDMM(KGLHBNLBMMA: true);
		GDAFPBPJKPG.interactable = false;
		POMJAFHMFNI?.OFCHJEBIIKP();
		POMJAFHMFNI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object PJIBLJBPEAO) =>
		{
			if (GDAFPBPJKPG != null)
			{
				GDAFPBPJKPG.interactable = true;
			}
		});
		AJNMOEOAKHG();
		EMCDCOACBCG();
		CCNKNKBHKFO();
	}

	private void CCNKNKBHKFO()
	{
	}

	private void EMCDCOACBCG()
	{
		int num = 0;
		int num2 = 1000;
		int num3 = 1;
		foreach (BKECPHEFIFD item in BIDNFMLKAGD)
		{
			item?.MHEEICBDOEE();
		}
		BIDNFMLKAGD.Clear();
		for (int i = num + 1; i < num2; i++)
		{
			if (Enum.IsDefined(typeof(DevelopProperty), i))
			{
				DevelopProperty developProperty = (DevelopProperty)i;
				int num4 = KJPIAEMBNHH.FFIDHACCMIF((int)GLMHFKJLMDP, HFFBNOLPGEK.JJDBINEHHEK, developProperty) + HFFBNOLPGEK.KHBJNHJKCIF(developProperty, HFFBNOLPGEK.MCKNCEFNPOP - 1);
				int num5 = KJPIAEMBNHH.FFIDHACCMIF((int)GLMHFKJLMDP, HFFBNOLPGEK.JJDBINEHHEK, developProperty) + HFFBNOLPGEK.OMBIPLFMOCA(developProperty);
				if (num5 - num4 > 0)
				{
					BKECPHEFIFD bKECPHEFIFD = new BKECPHEFIFD(FAALMOIFKAC.GHHMGPGKEBD());
					bKECPHEFIFD.HMDCFFBDPMH(num3, developProperty, num4, num5, CJDKLCLCPBF: true);
					num3++;
					BIDNFMLKAGD.Add(bKECPHEFIFD);
				}
			}
		}
	}

	protected override float GOHGCLHMAKJ()
	{
		if (HFFBNOLPGEK.JDIGKDIDPMG)
		{
			return BarrackHelper.JPLAOKPLEJF.FPLLBKMMGMJ(BKKAJGFFAHG.SettlementToOverview);
		}
		return BarrackHelper.JPLAOKPLEJF.KLFHBMENDAD(BKKAJGFFAHG.SettlementToUpgrade);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		if (HFFBNOLPGEK.JDIGKDIDPMG)
		{
			FCHGPGONDMM(KGLHBNLBMMA: false);
			float pBJNMIALFIJ = BarrackHelper.JPLAOKPLEJF.KLFHBMENDAD(BKKAJGFFAHG.SettlementToOverview);
			BOMKPBHBCBC?.OFCHJEBIIKP();
			BOMKPBHBCBC = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(pBJNMIALFIJ, (object o) =>
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIChrRangePanelV3);
			});
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIChrBreakDialogV3);
		}
		JFDLCLPGJPJ?.Invoke();
		JFDLCLPGJPJ = null;
	}

	[CompilerGenerated]
	private void DBCLFJLHBIG(object PJIBLJBPEAO)
	{
		if (GDAFPBPJKPG != null)
		{
			GDAFPBPJKPG.interactable = true;
		}
	}

	private void AJNMOEOAKHG()
	{
		if (HFFBNOLPGEK != null)
		{
			KKCAKFGEILN.text = HFFBNOLPGEK.KHPNDKKKENF.LOFOELMBDBM.EFBNCCHMFCE;
			ALECGJNLLNK.text = HFFBNOLPGEK.LNAPAONAFNB.ToString();
		}
	}

	protected override float JOAAKFCOFED()
	{
		return 0.01f;
	}

	protected override void FALCDMCOLAO()
	{
		POMJAFHMFNI?.OFCHJEBIIKP();
		POMJAFHMFNI = null;
		BOMKPBHBCBC?.OFCHJEBIIKP();
		BOMKPBHBCBC = null;
		JFDLCLPGJPJ?.Invoke();
		JFDLCLPGJPJ = null;
		foreach (BKECPHEFIFD item in BIDNFMLKAGD)
		{
			item?.MHEEICBDOEE();
		}
		BIDNFMLKAGD.Clear();
		GLMHFKJLMDP = 0u;
		HFFBNOLPGEK = null;
		base.FALCDMCOLAO();
	}

	public LBDPGPOAGFC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		if (BLBAOLKJKLI.CEGOMBCLFEM is MJBNDCCJHAL mJBNDCCJHAL)
		{
			GLMHFKJLMDP = mJBNDCCJHAL.OMPKIALFHKL;
			JFDLCLPGJPJ = mJBNDCCJHAL.HCPHHBEOLJF;
			HFFBNOLPGEK = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KKCAKFGEILN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChrName");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}
}
