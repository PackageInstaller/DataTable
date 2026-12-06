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

public class OJJFNMIMDBP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<HANAGBMDCKM> NGBGMOECBMD = new List<HANAGBMDCKM>();

	private List<DEPHOBFOHLE> NDGKKKCHDBN;

	private GLFPDCJGILN.GLODCKNEHJF.JKFAPOCBCEL LCEGJGCPNCE;

	private JMDEAGFIODD ENJPDDJNBDO;

	private Dictionary<GLFPDCJGILN.GLODCKNEHJF.JKFAPOCBCEL, RepeatedField<DEPHOBFOHLE>> IEHJGDFOIFB;

	private KMAGFDJFJOP JDCFMIMOADF;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button ANDDOHNNLIN;

	private ScrollListChild PMCHLKHEBGI;

	private RectTransform ABDALNLHEPI;

	private SuperGridScrollerController MNPFLMBDKEK;

	private ScrollListChild OLKMDJOICPE;

	private Text IMKIHMAHPHJ;

	public OJJFNMIMDBP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		DFPNANHHJIJ dFPNANHHJIJ = BLBAOLKJKLI.CEGOMBCLFEM as DFPNANHHJIJ;
		JDCFMIMOADF = dFPNANHHJIJ.NCOMDIFMKLO;
		IEHJGDFOIFB = dFPNANHHJIJ.BEBCKBIEIDE;
	}

	private void CPDPFEMHNLD(int JFDBEBMJNEE)
	{
		for (int i = 0; i < NGBGMOECBMD.Count; i++)
		{
			NGBGMOECBMD.get_Item(i).GHFBIPNAGJM(i != JFDBEBMJNEE);
		}
		LCEGJGCPNCE = (GLFPDCJGILN.GLODCKNEHJF.JKFAPOCBCEL)JFDBEBMJNEE;
		if (!IEHJGDFOIFB.TryGetValue(LCEGJGCPNCE, out var value))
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
			if (NDGKKKCHDBN.get_Item(num).EEKPIJAHOFK != Singleton<AccountNetCmdHandler>.Instance.GetUID() && LCEGJGCPNCE == GLFPDCJGILN.GLODCKNEHJF.JKFAPOCBCEL.RankFriend && Singleton<PDAFHONNGIH>.Instance.OHMLAGNBGHO(NDGKKKCHDBN.get_Item(num).EEKPIJAHOFK) == null)
			{
				NDGKKKCHDBN.RemoveAt(num);
			}
		}
		MNPFLMBDKEK.gameObject.JMHGAPHAOEO(NDGKKKCHDBN.Count > 0);
		ABDALNLHEPI.gameObject.JMHGAPHAOEO(NDGKKKCHDBN.Count <= 0);
		if (NDGKKKCHDBN.Count <= 0)
		{
			if (LCEGJGCPNCE == GLFPDCJGILN.GLODCKNEHJF.JKFAPOCBCEL.RankGuild && Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() == 0)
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

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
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

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void ELNDJNFKFON(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILobbyMiniGameRankDialog);
	}

	private void PGDFOIKIJLB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		(OIAPNLFMIFI.DMLAAAJAFLL as JMDEAGFIODD).PKBKGFGNFBL(JFDBEBMJNEE, NDGKKKCHDBN.get_Item(JFDBEBMJNEE), LCEGJGCPNCE, JDCFMIMOADF);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		LPGHBBNLIFA();
		IAFAJCBNJPM();
	}

	private void LPGHBBNLIFA()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = ELNDJNFKFON;
		MHCKECCEIAH.DCCGIKDBLPO(ANDDOHNNLIN).onClick = ELNDJNFKFON;
		MNPFLMBDKEK.FNDPOPNPFMI = HIMANOHNOPL;
		MNPFLMBDKEK.PLPAJEHLGFB = PGDFOIKIJLB;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void HIMANOHNOPL(LoopGridViewItem OIAPNLFMIFI)
	{
		JMDEAGFIODD iMBDBDFDNLH = new JMDEAGFIODD(OIAPNLFMIFI.transform);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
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
			ENJPDDJNBDO = new JMDEAGFIODD(OLKMDJOICPE.GHHMGPGKEBD());
		}
		ENJPDDJNBDO.PKBKGFGNFBL(jFDBEBMJNEE, hFBLEJMAMDL, LCEGJGCPNCE, JDCFMIMOADF);
	}

	private void IAFAJCBNJPM()
	{
		for (int i = 0; i < 3; i++)
		{
			if (i >= NGBGMOECBMD.Count)
			{
				HANAGBMDCKM item = new HANAGBMDCKM(PMCHLKHEBGI.GHHMGPGKEBD());
				NGBGMOECBMD.Add(item);
			}
			HANAGBMDCKM hANAGBMDCKM = NGBGMOECBMD.get_Item(i);
			hANAGBMDCKM.PKBKGFGNFBL(i, CPDPFEMHNLD);
			hANAGBMDCKM.AGHHMENBCAK(i >= 2);
		}
		CPDPFEMHNLD(NGBGMOECBMD.Count - 1);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}
}
