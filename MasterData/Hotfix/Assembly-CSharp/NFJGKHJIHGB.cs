using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NFJGKHJIHGB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<EINOGKFBIFH> NGBGMOECBMD = new List<EINOGKFBIFH>();

	private List<DEPHOBFOHLE> NDGKKKCHDBN;

	private DHIDHKENBKA.PBNCELLMFOE.HOCPFOHLANH LCEGJGCPNCE;

	private COOAONBLEPH ENJPDDJNBDO;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button ANDDOHNNLIN;

	private ScrollListChild PMCHLKHEBGI;

	private RectTransform ABDALNLHEPI;

	private SuperGridScrollerController MNPFLMBDKEK;

	private ScrollListChild OLKMDJOICPE;

	private Text IMKIHMAHPHJ;

	private void ELNDJNFKFON(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIShootRankDialog);
	}

	private void DBEMPLHFPHM()
	{
		DEPHOBFOHLE hFBLEJMAMDL = null;
		int jFDBEBMJNEE = -1;
		for (int i = 0; i < NDGKKKCHDBN.Count; i++)
		{
			if (NDGKKKCHDBN.get_Item(i).EEKPIJAHOFK == Singleton<AccountNetCmdHandler>.Instance.GetUID())
			{
				hFBLEJMAMDL = NDGKKKCHDBN.get_Item(i);
				jFDBEBMJNEE = i;
				break;
			}
		}
		if (ENJPDDJNBDO == null)
		{
			ENJPDDJNBDO = new COOAONBLEPH(OLKMDJOICPE.GHHMGPGKEBD());
		}
		ENJPDDJNBDO.PKBKGFGNFBL(jFDBEBMJNEE, hFBLEJMAMDL, LCEGJGCPNCE);
	}

	private void LPGHBBNLIFA()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = ELNDJNFKFON;
		MHCKECCEIAH.DCCGIKDBLPO(ANDDOHNNLIN).onClick = ELNDJNFKFON;
		MNPFLMBDKEK.FNDPOPNPFMI = HIMANOHNOPL;
		MNPFLMBDKEK.PLPAJEHLGFB = PGDFOIKIJLB;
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

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public NFJGKHJIHGB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void IAFAJCBNJPM()
	{
		for (int i = 0; i < 2; i++)
		{
			if (i >= NGBGMOECBMD.Count)
			{
				EINOGKFBIFH item = new EINOGKFBIFH(PMCHLKHEBGI.GHHMGPGKEBD());
				NGBGMOECBMD.Add(item);
			}
			NGBGMOECBMD.get_Item(i).PKBKGFGNFBL(i, CPDPFEMHNLD);
		}
		CPDPFEMHNLD(0);
	}

	private void CPDPFEMHNLD(int JFDBEBMJNEE)
	{
		for (int i = 0; i < NGBGMOECBMD.Count; i++)
		{
			NGBGMOECBMD.get_Item(i).GHFBIPNAGJM(i != JFDBEBMJNEE);
		}
		LCEGJGCPNCE = (DHIDHKENBKA.PBNCELLMFOE.HOCPFOHLANH)JFDBEBMJNEE;
		if (!Singleton<BDFHNBHCONP>.Instance.HDMOJMJNJHN.TryGetValue(LCEGJGCPNCE, out var value))
		{
			value = new RepeatedField<DEPHOBFOHLE>();
		}
		NDGKKKCHDBN = ((IEnumerable<DEPHOBFOHLE>)value).OrderByDescending((Func<DEPHOBFOHLE, uint>)((DEPHOBFOHLE N) =>
		{
			//IL_0003: Invalid comparison between Unknown and F4
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((float)/*Error near IL_0004: Stack underflow*/ <= ((float[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		})).ThenBy((Func<DEPHOBFOHLE, ulong>)((DEPHOBFOHLE N) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		})).ThenBy((Func<DEPHOBFOHLE, ulong>)((DEPHOBFOHLE N) =>
		{
			//IL_0003: Invalid comparison between Unknown and F4
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((float)/*Error near IL_0004: Stack underflow*/ >= ((float[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}))
			.ToList();
		for (int num = NDGKKKCHDBN.Count - 1; num >= 0; num--)
		{
			if (NDGKKKCHDBN.get_Item(num).OOPCDMFNNIE > Singleton<BDFHNBHCONP>.Instance.DFDPHAEAPJB.OOPCDMFNNIE)
			{
				NDGKKKCHDBN.RemoveAt(num);
			}
			else if (NDGKKKCHDBN.get_Item(num).EEKPIJAHOFK != Singleton<AccountNetCmdHandler>.Instance.GetUID() && LCEGJGCPNCE == DHIDHKENBKA.PBNCELLMFOE.HOCPFOHLANH.RankFriend && Singleton<PDAFHONNGIH>.Instance.OHMLAGNBGHO(NDGKKKCHDBN.get_Item(num).EEKPIJAHOFK) == null)
			{
				NDGKKKCHDBN.RemoveAt(num);
			}
		}
		MNPFLMBDKEK.gameObject.JMHGAPHAOEO(NDGKKKCHDBN.Count > 0);
		ABDALNLHEPI.gameObject.JMHGAPHAOEO(NDGKKKCHDBN.Count <= 0);
		if (NDGKKKCHDBN.Count <= 0)
		{
			if (LCEGJGCPNCE == DHIDHKENBKA.PBNCELLMFOE.HOCPFOHLANH.RankGuild && Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() == 0)
			{
				IMKIHMAHPHJ.text = HOMJKCMHFCE.OEFJKLGKDEC(3210034);
			}
			else
			{
				IMKIHMAHPHJ.text = HOMJKCMHFCE.OEFJKLGKDEC(320109);
			}
		}
		MNPFLMBDKEK.NDHGHLJMJKB = NDGKKKCHDBN.Count;
		MNPFLMBDKEK.OOBMAFNFHCM();
		DBEMPLHFPHM();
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		ANDDOHNNLIN = EBPOFLJGDIC.GMBACJEEACH<Button>("mGrp_Close");
		PMCHLKHEBGI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Left");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		MNPFLMBDKEK = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mGrpList");
		OLKMDJOICPE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSelfRank");
		IMKIHMAHPHJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Empty");
	}

	private void HIMANOHNOPL(LoopGridViewItem OIAPNLFMIFI)
	{
		COOAONBLEPH iMBDBDFDNLH = new COOAONBLEPH(OIAPNLFMIFI.transform);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void PGDFOIKIJLB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		(OIAPNLFMIFI.DMLAAAJAFLL as COOAONBLEPH).PKBKGFGNFBL(JFDBEBMJNEE, NDGKKKCHDBN.get_Item(JFDBEBMJNEE), LCEGJGCPNCE);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		LPGHBBNLIFA();
		IAFAJCBNJPM();
	}
}
