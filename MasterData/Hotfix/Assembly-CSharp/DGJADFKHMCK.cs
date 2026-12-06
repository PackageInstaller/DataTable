using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Data;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DGJADFKHMCK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint GLMHFKJLMDP;

	private Action JFDLCLPGJPJ;

	private EOICOPLMKAL HFFBNOLPGEK;

	private List<BKECPHEFIFD> BIDNFMLKAGD = new List<BKECPHEFIFD>();

	private AJKNCHEJGEA POMJAFHMFNI;

	private LuaBindingNew EBPOFLJGDIC;

	private Text KKCAKFGEILN;

	private Text GCLONJHBHCB;

	private Text GCOAFIOCDJL;

	private Button GDAFPBPJKPG;

	private ScrollListChild FAALMOIFKAC;

	private Button HMMBAMEKABH;

	[CompilerGenerated]
	private void GLKAPKAFOEO(object PJIBLJBPEAO)
	{
		GDAFPBPJKPG.interactable = true;
		HMMBAMEKABH.interactable = true;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(HMMBAMEKABH).onClick = PMFPKGHKKNI;
		HFFBNOLPGEK = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		if (HFFBNOLPGEK.JDIGKDIDPMG)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIChrRangePanelV3);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIChrLevelUpDialogV3);
		}
		JFDLCLPGJPJ?.Invoke();
		JFDLCLPGJPJ = null;
	}

	protected override void FALCDMCOLAO()
	{
		JFDLCLPGJPJ?.Invoke();
		JFDLCLPGJPJ = null;
		POMJAFHMFNI?.OFCHJEBIIKP();
		POMJAFHMFNI = null;
		foreach (BKECPHEFIFD item in BIDNFMLKAGD)
		{
			item?.MHEEICBDOEE();
		}
		BIDNFMLKAGD.Clear();
		GLMHFKJLMDP = 0u;
		HFFBNOLPGEK = null;
		base.FALCDMCOLAO();
	}

	public DGJADFKHMCK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		if (BLBAOLKJKLI.CEGOMBCLFEM is BAOLEEPKBFD bAOLEEPKBFD)
		{
			GLMHFKJLMDP = bAOLEEPKBFD.OMPKIALFHKL;
			JFDLCLPGJPJ = bAOLEEPKBFD.HCPHHBEOLJF;
		}
	}

	protected override float JOAAKFCOFED()
	{
		return 0.01f;
	}

	protected override float GOHGCLHMAKJ()
	{
		if (HFFBNOLPGEK.JDIGKDIDPMG)
		{
			return BarrackHelper.JPLAOKPLEJF.FPLLBKMMGMJ(BKKAJGFFAHG.SettlementToOverview);
		}
		return BarrackHelper.JPLAOKPLEJF.KLFHBMENDAD(BKKAJGFFAHG.SettlementToUpgrade);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KKCAKFGEILN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChrName");
		GCLONJHBHCB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumBefore");
		GCOAFIOCDJL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumNow");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		HMMBAMEKABH = EBPOFLJGDIC.GMBACJEEACH<Button>("mPs_Next");
	}

	private void EMCDCOACBCG()
	{
		int num = 0;
		int num2 = 1000;
		foreach (BKECPHEFIFD item in BIDNFMLKAGD)
		{
			item?.MHEEICBDOEE();
		}
		BIDNFMLKAGD.Clear();
		int num3 = 1;
		for (int i = num + 1; i < num2; i++)
		{
			if (Enum.IsDefined(typeof(DevelopProperty), i))
			{
				DevelopProperty developProperty = (DevelopProperty)i;
				int num4 = KJPIAEMBNHH.FFIDHACCMIF((int)GLMHFKJLMDP, (int)HFFBNOLPGEK.LFHHNPJNCFB, developProperty);
				int num5 = HFFBNOLPGEK.OMBIPLFMOCA(developProperty);
				int num6 = num4 + num5;
				int num7 = KJPIAEMBNHH.FFIDHACCMIF((int)GLMHFKJLMDP, HFFBNOLPGEK.JJDBINEHHEK, developProperty);
				int num8 = HFFBNOLPGEK.OMBIPLFMOCA(developProperty);
				int num9 = num7 + num8;
				if (num9 - num6 > 0)
				{
					BKECPHEFIFD bKECPHEFIFD = new BKECPHEFIFD(FAALMOIFKAC.GHHMGPGKEBD());
					bKECPHEFIFD.HMDCFFBDPMH(num3, developProperty, num6, num9, CJDKLCLCPBF: true);
					num3++;
					BIDNFMLKAGD.Add(bKECPHEFIFD);
				}
			}
		}
	}

	private void AJNMOEOAKHG()
	{
		if (HFFBNOLPGEK != null)
		{
			KKCAKFGEILN.text = HFFBNOLPGEK.KHPNDKKKENF.LOFOELMBDBM.EFBNCCHMFCE;
			GCLONJHBHCB.text = HFFBNOLPGEK.LFHHNPJNCFB.ToString();
			GCOAFIOCDJL.text = HFFBNOLPGEK.JJDBINEHHEK.ToString();
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		GDAFPBPJKPG.interactable = false;
		HMMBAMEKABH.interactable = false;
		POMJAFHMFNI?.OFCHJEBIIKP();
		POMJAFHMFNI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object PJIBLJBPEAO) =>
		{
			GDAFPBPJKPG.interactable = true;
			HMMBAMEKABH.interactable = true;
		});
		AJNMOEOAKHG();
		EMCDCOACBCG();
		CCNKNKBHKFO();
	}

	private void CCNKNKBHKFO()
	{
	}
}
