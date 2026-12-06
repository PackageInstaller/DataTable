using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OJLBGALIPII : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private int EGFILAMMODB = 999;

	private List<uint> COINOKMHKFN = new List<uint>();

	public MapField<uint, JDEJMJAMGAI> DAACDNPIGCE;

	private LuaBindingNew EBPOFLJGDIC;

	private Button EKLHLCICAGO;

	private ScrollListChild JOKCHHEMMMA;

	private SuperGridScrollerController LIGLBKFIFHD;

	private void KFPHNKPNIPP(LoopGridViewItem BPNAMLNEDMJ)
	{
		ONPPPMMJCME iMBDBDFDNLH = new ONPPPMMJCME(BPNAMLNEDMJ.transform);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void IBKHNIKNMJB(int AJHOHMNKFJH, LoopGridViewItem MHKAFCPGLBK)
	{
		ONPPPMMJCME obj = MHKAFCPGLBK.DMLAAAJAFLL as ONPPPMMJCME;
		DAACDNPIGCE.TryGetValue(COINOKMHKFN.get_Item(AJHOHMNKFJH), out var value);
		obj.PKBKGFGNFBL(COINOKMHKFN.get_Item(AJHOHMNKFJH), !Singleton<KIENJEIHOOM>.Instance.CDJOMCPLLMJ && AJHOHMNKFJH > EGFILAMMODB, value);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		BMHOOFBADHJ();
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public OJLBGALIPII(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	[CompilerGenerated]
	private void NKDNKJPEONN(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DAACDNPIGCE = Singleton<CPODIFCBKBB>.Instance.EGAJHCPILKF();
		List<EPNAAAKLIGB> list = Singleton<CPODIFCBKBB>.Instance.IIKBEJBFINI();
		for (int i = 0; i < list.Count; i++)
		{
			EPNAAAKLIGB ePNAAAKLIGB = list.get_Item(i);
			if (Singleton<KIENJEIHOOM>.Instance.HJPAABGGOED != 0)
			{
				if (ePNAAAKLIGB.IHCHOJFOAAJ == (uint)Singleton<KIENJEIHOOM>.Instance.HJPAABGGOED)
				{
					EGFILAMMODB = COINOKMHKFN.Count - 1;
				}
			}
			else if (DAACDNPIGCE.ContainsKey(ePNAAAKLIGB.IHCHOJFOAAJ) && DAACDNPIGCE[ePNAAAKLIGB.IHCHOJFOAAJ].CDLGLPAMBLK != null && DAACDNPIGCE[ePNAAAKLIGB.IHCHOJFOAAJ].CDLGLPAMBLK.Count > 0)
			{
				EGFILAMMODB = COINOKMHKFN.Count;
			}
			if (Singleton<KIENJEIHOOM>.Instance.IKMNEAFHKNE((OCIEHHIFJED)ePNAAAKLIGB.IHCHOJFOAAJ).DKENJBEGMMI())
			{
				COINOKMHKFN.Add(ePNAAAKLIGB.IHCHOJFOAAJ);
			}
		}
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		LIGLBKFIFHD.FNDPOPNPFMI = KFPHNKPNIPP;
		LIGLBKFIFHD.PLPAJEHLGFB = IBKHNIKNMJB;
		LIGLBKFIFHD.NDHGHLJMJKB = COINOKMHKFN.Count;
		LIGLBKFIFHD.FFBODONHIOJ();
		Singleton<CPODIFCBKBB>.Instance.OIJPNDFGGJJ();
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		JOKCHHEMMMA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollItem_Element");
		LIGLBKFIFHD = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperList");
	}

	private void BMHOOFBADHJ()
	{
		if (DAACDNPIGCE == null || DAACDNPIGCE.Count <= 0)
		{
			return;
		}
		List<CPCHHGOFGPK.DFADGOHHMJC> list = new List<CPCHHGOFGPK.DFADGOHHMJC>();
		List<uint> pOHJOGGAIMF = new List<uint>();
		foreach (JDEJMJAMGAI value in DAACDNPIGCE.Values)
		{
			if (value == null)
			{
				continue;
			}
			if (!value.PLNKLPAGDGJ.IsEmpty)
			{
				PKNEJOIFPNG pKNEJOIFPNG = new PKNEJOIFPNG(AccountNetCmdHandler.GIPNMGBCHHP<CHKBENPKPCC>(value.PLNKLPAGDGJ.ToByteArray()));
				PBAGCMJFFDJ.MGBCKPDDFNP(list, pOHJOGGAIMF, pKNEJOIFPNG.OJMFDCDMILN, pKNEJOIFPNG);
			}
			else
			{
				if (value.CDLGLPAMBLK.Count <= 0)
				{
					continue;
				}
				foreach (KeyValuePair<uint, uint> item2 in value.CDLGLPAMBLK)
				{
					CPCHHGOFGPK.DFADGOHHMJC item = new CPCHHGOFGPK.DFADGOHHMJC
					{
						FFHELMIJJNE = new PGCEMCDNEJI
						{
							HFECNFHCGGM = item2.Key,
							MBDABOECGJH = item2.Value
						}
					};
					list.Add(item);
				}
			}
		}
		KOOODOBOGBA.FKCEBIAEDAC(list);
	}

	protected override void HEKGDJBHLCE()
	{
		LIGLBKFIFHD.FFBODONHIOJ();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}
}
