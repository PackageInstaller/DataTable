using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BOMLECMDMML : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class APOELBJJICI
	{
		public GJGNLALBAMG GJGNLALBAMG;

		public List<EOICOPLMKAL> EDDADHMIKGP;

		public List<uint> KKPHKPOLBJK;

		public Action<List<uint>> GDIFOGEPNHI;

		public List<uint> JOEGGCHHPEL;

		public APOELBJJICI()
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
	}

	[CompilerGenerated]
	private sealed class MEBEIEJICHL
	{
		public BOMLECMDMML _003C_003E4__this;

		public PJNPACGBAKN chrItemV2;

		public EOICOPLMKAL gunCmdData;

		internal void BICOMKGPMGH()
		{
			_003C_003E4__this.CFHIPHDPNFF(chrItemV2, gunCmdData);
		}

		public MEBEIEJICHL()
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
	}

	private JPMPMFICJBO DGDAFPKHAFH;

	private GJGNLALBAMG BJGDNCCBMCO;

	private APOELBJJICI IDGJLKCJKIE;

	private Dictionary<uint, JECAOIAKGOH.DNHOGBNPAIB> MJPOEPJHIOB;

	private List<EOICOPLMKAL> FFHAFGCCHHG;

	private List<uint> OKMIHACMKMN;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button HLBCLDBCECP;

	private Button EKLHLCICAGO;

	private ScrollListChild KAJIADBBMCL;

	private ScrollListChild FAALMOIFKAC;

	private Text DIPELDNAGKI;

	private SuperGridScrollerController FBNCCLAAPGF;

	private void EKIFFOHJCLB()
	{
		FBNCCLAAPGF.NDHGHLJMJKB = IDGJLKCJKIE.EDDADHMIKGP.Count;
		FBNCCLAAPGF.FNDPOPNPFMI = IMEGMNLEKDE;
		FBNCCLAAPGF.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PCPANOLKFGF();
		INFJDNLEKBB();
		EKIFFOHJCLB();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void CFHIPHDPNFF(PJNPACGBAKN OIAPNLFMIFI, EOICOPLMKAL HFFBNOLPGEK)
	{
		if (HFFBNOLPGEK.NBFBMMFLOMP == FBMAHOJBHKD.NAHPBEBEEFN.Assessing)
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(400043), null, (object o) =>
			{
				_ = 5;
				/*Error near IL_0001: Unknown opcode: 0xED*/;
			});
			return;
		}
		if (HFFBNOLPGEK.LCDIABMMHJG)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(400044));
			return;
		}
		if (OKMIHACMKMN.Contains(HFFBNOLPGEK.OMPKIALFHKL))
		{
			OKMIHACMKMN.Remove(HFFBNOLPGEK.OMPKIALFHKL);
			OIAPNLFMIFI.OCJHPGDFPFE(JMIBAFKJDJF: false);
		}
		else
		{
			if (OKMIHACMKMN.Count >= 2)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(400045));
				return;
			}
			OKMIHACMKMN.Add(HFFBNOLPGEK.OMPKIALFHKL);
			OIAPNLFMIFI.OCJHPGDFPFE(JMIBAFKJDJF: true);
		}
		CDANDDCACOC();
	}

	private void IMEGMNLEKDE(LoopGridViewItem FJBGLHBOJJI)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
	}

	private void CDANDDCACOC()
	{
		bool flag = false;
		foreach (KeyValuePair<uint, JECAOIAKGOH.DNHOGBNPAIB> item in MJPOEPJHIOB)
		{
			JECAOIAKGOH.DNHOGBNPAIB value = item.Value;
			value.CDANDDCACOC(OKMIHACMKMN);
			flag |= value.ANCLLGMIGPE;
		}
		DIPELDNAGKI.text = HOMJKCMHFCE.OEFJKLGKDEC(400039, OKMIHACMKMN.Count);
	}

	private void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG.gameObject).onClick = (GameObject go) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIControlRoomDispatchSelectChrDialog);
		};
		ButtonEventTriggerListener.GMBACJEEACH(MDOKDHOMPNJ.gameObject).onClick = (GameObject go) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIControlRoomDispatchSelectChrDialog);
		};
		ButtonEventTriggerListener.GMBACJEEACH(HLBCLDBCECP.gameObject).onClick = (GameObject go) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIControlRoomDispatchSelectChrDialog);
		};
		ButtonEventTriggerListener.GMBACJEEACH(EKLHLCICAGO.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			DGODDHGMIIL();
		};
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		DIPELDNAGKI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Number");
		FBNCCLAAPGF = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_AvatarList");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void DGODDHGMIIL()
	{
		IDGJLKCJKIE.GDIFOGEPNHI?.Invoke(OKMIHACMKMN);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIControlRoomDispatchSelectChrDialog);
	}

	private void IBKHNIKNMJB(int LMOJOLOLOCJ, LoopGridViewItem FJBGLHBOJJI)
	{
		MEBEIEJICHL CS_0024_003C_003E8__locals18 = new MEBEIEJICHL();
		CS_0024_003C_003E8__locals18._003C_003E4__this = this;
		CS_0024_003C_003E8__locals18.chrItemV2 = FJBGLHBOJJI.DMLAAAJAFLL as PJNPACGBAKN;
		CS_0024_003C_003E8__locals18.gunCmdData = IDGJLKCJKIE.EDDADHMIKGP.get_Item(LMOJOLOLOCJ);
		CS_0024_003C_003E8__locals18.chrItemV2.KENHJPCCCJB(CS_0024_003C_003E8__locals18.gunCmdData);
		CS_0024_003C_003E8__locals18.chrItemV2.HPNKAIJKCGL(HAGLNLAFGNA: false);
		CS_0024_003C_003E8__locals18.chrItemV2.FKMOPLFDHKC(() =>
		{
			CS_0024_003C_003E8__locals18._003C_003E4__this.CFHIPHDPNFF(CS_0024_003C_003E8__locals18.chrItemV2, CS_0024_003C_003E8__locals18.gunCmdData);
		});
		CS_0024_003C_003E8__locals18.chrItemV2.OCJHPGDFPFE(OKMIHACMKMN.Contains(CS_0024_003C_003E8__locals18.gunCmdData.OMPKIALFHKL));
		bool aMCINFDGPOO = IDGJLKCJKIE.KKPHKPOLBJK.Contains(CS_0024_003C_003E8__locals18.gunCmdData.OMPKIALFHKL);
		bool flag = CS_0024_003C_003E8__locals18.gunCmdData.NBFBMMFLOMP == FBMAHOJBHKD.NAHPBEBEEFN.Assessed;
		CS_0024_003C_003E8__locals18.chrItemV2.FHIDHNLMJCA(flag && !CS_0024_003C_003E8__locals18.gunCmdData.LCDIABMMHJG);
		MMDDCGIIIPI mMDDCGIIIPI = CS_0024_003C_003E8__locals18.gunCmdData.GBKKCIIIALI;
		if (mMDDCGIIIPI != null)
		{
			Sprite jNBEAMCADBB = APCFNMEIDEM.AHPLGKIEBKA("ControlRoom", mMDDCGIIIPI.HJANMMINPGN + "_B");
			CS_0024_003C_003E8__locals18.chrItemV2.NBCJLCOLAGM(!flag, aMCINFDGPOO, jNBEAMCADBB);
		}
	}

	private void PKBKGFGNFBL()
	{
		CDANDDCACOC();
	}

	public BOMLECMDMML(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		IDGJLKCJKIE = BLBAOLKJKLI.CEGOMBCLFEM as APOELBJJICI;
		DGDAFPKHAFH = IDGJLKCJKIE.GJGNLALBAMG.AJIKNEKEDEB;
		BJGDNCCBMCO = IDGJLKCJKIE.GJGNLALBAMG;
		OKMIHACMKMN = new List<uint>(IDGJLKCJKIE.JOEGGCHHPEL);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		PKBKGFGNFBL();
		FBNCCLAAPGF.ABIEAFHLELM = 1f;
		FBNCCLAAPGF.OOBMAFNFHCM();
	}

	private void INFJDNLEKBB()
	{
		MJPOEPJHIOB = new Dictionary<uint, JECAOIAKGOH.DNHOGBNPAIB>();
		HNPDKPBBNJF.ABABFFDGNDJ(KAJIADBBMCL.transform, ECACABAAFDJ: false);
		RepeatedField<uint> repeatedField = BJGDNCCBMCO.CHMEIGMIDOF.AFGENGNGGDF;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			Transform transform = ((i < KAJIADBBMCL.transform.childCount) ? KAJIADBBMCL.transform.GetChild(i) : KAJIADBBMCL.GHHMGPGKEBD());
			transform.KJKHOEOBEPE(JLDANEKNAAH: true);
			uint num = repeatedField[i];
			JECAOIAKGOH.DNHOGBNPAIB value = new JECAOIAKGOH.DNHOGBNPAIB(transform, num);
			MJPOEPJHIOB.Add(num, value);
		}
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

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void GGEEBDOGEHG(GameObject PJIBLJBPEAO)
	{
		DGODDHGMIIL();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}
}
