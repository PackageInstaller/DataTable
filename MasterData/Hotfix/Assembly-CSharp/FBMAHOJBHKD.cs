using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FBMAHOJBHKD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum NAHPBEBEEFN
	{
		Assessing,
		Assessed
	}

	[CompilerGenerated]
	private sealed class KJFCHMBONMG
	{
		public int i1;

		public FBMAHOJBHKD _003C_003E4__this;

		public KJFCHMBONMG()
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

		internal void OOAMCCJKFDD(GameObject o)
		{
			_003C_003E4__this.JANJCJEIHJC(i1);
		}
	}

	private List<KPNNKECJIHH> MEHOHEFMACC;

	private KPNNKECJIHH EEIIGLMIPPJ;

	private int AKIAOKHAPHL;

	private ComScreenItemV2Gun PADBMGPLEPK;

	private List<EOICOPLMKAL> FFHAFGCCHHG;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild KKNFAEHGLGF;

	private ScrollListChild EMDFAECEFCL;

	private SuperGridScrollerController ACMHOLFIKCH;

	private void IMEGMNLEKDE(LoopGridViewItem FJBGLHBOJJI)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
	}

	private void JMBIJHPIHBI()
	{
		if (AKIAOKHAPHL == 0)
		{
			FFHAFGCCHHG = Singleton<JPNCPBHPNLA>.Instance.JOCJKMLDPKK();
			FFHAFGCCHHG = FFHAFGCCHHG.OrderBy((EOICOPLMKAL o) => (o.NBFBMMFLOMP != NAHPBEBEEFN.Assessing) ? 1 : 0).ThenBy((Func<EOICOPLMKAL, int>)checked((EOICOPLMKAL o) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = (long)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0x77*/;
			})).ThenByDescending((Func<EOICOPLMKAL, uint>)((EOICOPLMKAL o) =>
			{
				/*Error: Unknown opcode: 0x24*/;
			}))
				.ThenByDescending((Func<EOICOPLMKAL, int>)((EOICOPLMKAL o) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xFF*/;
				}))
				.ThenBy((EOICOPLMKAL o) => o.OMPKIALFHKL)
				.ToList();
		}
		else
		{
			FFHAFGCCHHG = Singleton<JPNCPBHPNLA>.Instance.NMOAAEPELKA;
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void IBKHNIKNMJB(int LMOJOLOLOCJ, LoopGridViewItem FJBGLHBOJJI)
	{
		BKKGACKOHHE bKKGACKOHHE = FJBGLHBOJJI.DMLAAAJAFLL as BKKGACKOHHE;
		bKKGACKOHHE.NHICBKADMAO(FFHAFGCCHHG.get_Item(LMOJOLOLOCJ), CFHIPHDPNFF);
		bKKGACKOHHE.PAPOKOHEKNB(FFHAFGCCHHG.get_Item(LMOJOLOLOCJ).NBFBMMFLOMP);
		bKKGACKOHHE.LIECKMJFODD();
		if (FFHAFGCCHHG.get_Item(LMOJOLOLOCJ).GBKKCIIIALI != null)
		{
			Sprite iFECOKPIPNB = APCFNMEIDEM.AHPLGKIEBKA("ControlRoom", FFHAFGCCHHG.get_Item(LMOJOLOLOCJ).GBKKCIIIALI.HJANMMINPGN + "_B");
			bKKGACKOHHE.ECDCGNFDDGF(iFECOKPIPNB);
		}
	}

	private void EKIFFOHJCLB()
	{
		JMBIJHPIHBI();
		ACMHOLFIKCH.FNDPOPNPFMI = IMEGMNLEKDE;
		ACMHOLFIKCH.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	private void CFHIPHDPNFF(EOICOPLMKAL DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.AFJBHENALFN)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(400061));
			return;
		}
		MCBOFECBMHN.CAFFDALEDKP cAFFDALEDKP = new MCBOFECBMHN.CAFFDALEDKP();
		cAFFDALEDKP.EOICOPLMKAL = DMLAAAJAFLL;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIControlRoomAssessTaskDialog, cAFFDALEDKP);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		EEIIGLMIPPJ?.GHFBIPNAGJM(NGADOECMJMP: true);
	}

	public FBMAHOJBHKD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		JANJCJEIHJC(0);
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		LGDIDFJKNKA();
		JMBIJHPIHBI();
		ACMHOLFIKCH.OOBMAFNFHCM();
	}

	private void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH.gameObject).onClick = (GameObject go) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIControlRoomAssessPanel);
		};
		ButtonEventTriggerListener.GMBACJEEACH(MKFMPMFFOLA.gameObject).onClick = (GameObject go) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		JANJCJEIHJC(0);
	}

	private void NKMKAMAAGBN()
	{
		MEHOHEFMACC = new List<KPNNKECJIHH>();
		for (int i = 0; i < 2; i++)
		{
			KJFCHMBONMG CS_0024_003C_003E8__locals4 = new KJFCHMBONMG();
			CS_0024_003C_003E8__locals4._003C_003E4__this = this;
			Transform transform;
			if (i + 1 >= EMDFAECEFCL.transform.childCount)
			{
				transform = EMDFAECEFCL.GHHMGPGKEBD();
				transform.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			else
			{
				transform = EMDFAECEFCL.transform.GetChild(i + 1);
			}
			KPNNKECJIHH kPNNKECJIHH = new KPNNKECJIHH(transform, (uint)i);
			MEHOHEFMACC.Add(kPNNKECJIHH);
			kPNNKECJIHH.AGHHMENBCAK(IDJOLHPECMD: true);
			CS_0024_003C_003E8__locals4.i1 = i;
			kPNNKECJIHH.JOPOBCPDHCB((GameObject o) =>
			{
				CS_0024_003C_003E8__locals4._003C_003E4__this.JANJCJEIHJC(CS_0024_003C_003E8__locals4.i1);
			});
		}
		MEHOHEFMACC.get_Item(0).MHCBHMHCEJC(HOMJKCMHFCE.OEFJKLGKDEC(400088));
		MEHOHEFMACC.get_Item(1).MHCBHMHCEJC(HOMJKCMHFCE.OEFJKLGKDEC(400089));
		EMDFAECEFCL.transform.KJKHOEOBEPE(Singleton<JPNCPBHPNLA>.Instance.NMOAAEPELKA.Count != 0);
	}

	private void GHIJHNBBEBK()
	{
		KKNFAEHGLGF.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		KKNFAEHGLGF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_BtnScreen");
		EMDFAECEFCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_1");
		ACMHOLFIKCH = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpChrList");
	}

	private void JANJCJEIHJC(int OFIODIIEEBC)
	{
		EEIIGLMIPPJ?.GHFBIPNAGJM(NGADOECMJMP: true);
		EEIIGLMIPPJ = MEHOHEFMACC.get_Item(OFIODIIEEBC);
		AKIAOKHAPHL = OFIODIIEEBC;
		EEIIGLMIPPJ?.GHFBIPNAGJM(NGADOECMJMP: false);
		LGDIDFJKNKA();
		IFKFMAKFBGJ();
	}

	private void LGDIDFJKNKA()
	{
		string text = "";
		switch (AKIAOKHAPHL)
		{
		case 0:
		{
			List<EOICOPLMKAL> list = Singleton<JPNCPBHPNLA>.Instance.JOCJKMLDPKK();
			string text2 = HOMJKCMHFCE.OEFJKLGKDEC(400090);
			int num = 0;
			foreach (EOICOPLMKAL item in list)
			{
				if (item.NBFBMMFLOMP == NAHPBEBEEFN.Assessed)
				{
					num++;
				}
			}
			string text3 = HOMJKCMHFCE.OEFJKLGKDEC(400091, num, list.Count);
			text = text2 + "  " + text3;
			break;
		}
		case 1:
			text = HOMJKCMHFCE.OEFJKLGKDEC(400089);
			break;
		}
		LDIMAGLOLCN.text = text;
	}

	private void IFKFMAKFBGJ()
	{
		JMBIJHPIHBI();
		int count = FFHAFGCCHHG.Count;
		ACMHOLFIKCH.NDHGHLJMJKB = count;
		ACMHOLFIKCH.OOBMAFNFHCM();
		ACMHOLFIKCH.ABIEAFHLELM = 1f;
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PCPANOLKFGF();
		NKMKAMAAGBN();
		EKIFFOHJCLB();
		GHIJHNBBEBK();
	}

	private void BDKNOKGCHKB()
	{
		IFKFMAKFBGJ();
	}
}
