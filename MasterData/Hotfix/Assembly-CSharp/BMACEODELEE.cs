using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BMACEODELEE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<uint> BJNELCKPIGI = new List<uint>();

	private Dictionary<int, GOIKALGEJJG> OFDAOFFIABD = new Dictionary<int, GOIKALGEJJG>(5);

	private int GHFJDEEEPHP = -1;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Text ODBKPPCJABF;

	private Button IBLKJPFNKJE;

	private ScrollListChild FAALMOIFKAC;

	private GFButton CLGCPGOHAND;

	private void JOPOBCPDHCB()
	{
		IBLKJPFNKJE.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			if (GHFJDEEEPHP == -1)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(410192));
			}
			else
			{
				Singleton<HNODGCDADKL>.Instance.MGLDBBGJAKM(BJNELCKPIGI.get_Item(GHFJDEEEPHP), (int JDDALMNFPKL) =>
				{
					if (JDDALMNFPKL == -1000001)
					{
						OBBAHOMKLNP();
						Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnFinishBuffPick, null, null);
					}
				});
			}
		});
		CLGCPGOHAND.HNHNMLLJGOI((GameObject go) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityTourBuffDialog);
		});
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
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

	[CompilerGenerated]
	private void JOKLILNOPED(GameObject PJIBLJBPEAO)
	{
		if (GHFJDEEEPHP == -1)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(410192));
			return;
		}
		Singleton<HNODGCDADKL>.Instance.MGLDBBGJAKM(BJNELCKPIGI.get_Item(GHFJDEEEPHP), (int JDDALMNFPKL) =>
		{
			if (JDDALMNFPKL == -1000001)
			{
				OBBAHOMKLNP();
				Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnFinishBuffPick, null, null);
			}
		});
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void CFHIPHDPNFF(int JFDBEBMJNEE, GOIKALGEJJG OIAPNLFMIFI)
	{
		if (GHFJDEEEPHP != -1 && OFDAOFFIABD.TryGetValue(GHFJDEEEPHP, out var value))
		{
			value.DFIDBCJBPLO(GFDABLKFBKG: false);
		}
		GHFJDEEEPHP = JFDBEBMJNEE;
		OIAPNLFMIFI.DFIDBCJBPLO(GFDABLKFBKG: true);
	}

	public BMACEODELEE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		BJNELCKPIGI = BLBAOLKJKLI.CEGOMBCLFEM as List<uint>;
	}

	[CompilerGenerated]
	private void ENLAPEGMJNK(int JFDBEBMJNEE, Transform HJNEJBFGHNJ)
	{
		if (!OFDAOFFIABD.TryGetValue(JFDBEBMJNEE, out var value))
		{
			value = new GOIKALGEJJG(HJNEJBFGHNJ);
			OFDAOFFIABD.set_Item(JFDBEBMJNEE, value);
		}
		if (JFDBEBMJNEE < BJNELCKPIGI.Count)
		{
			value.AGHHMENBCAK(IDJOLHPECMD: true);
			value.PKBKGFGNFBL(JFDBEBMJNEE, BJNELCKPIGI.get_Item(JFDBEBMJNEE), CFHIPHDPNFF);
		}
		else
		{
			value.AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	[CompilerGenerated]
	private void GHBKOIHNPOL(int JDDALMNFPKL)
	{
		if (JDDALMNFPKL == -1000001)
		{
			OBBAHOMKLNP();
			Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnFinishBuffPick, null, null);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		ODBKPPCJABF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tips");
		IBLKJPFNKJE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Select");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Detail");
	}

	private void BLNADMDHGNK()
	{
		FAALMOIFKAC.transform.IMOPKEPAJEB(FAALMOIFKAC.childItem.gameObject, BJNELCKPIGI.Count, (int JFDBEBMJNEE, Transform HJNEJBFGHNJ) =>
		{
			if (!OFDAOFFIABD.TryGetValue(JFDBEBMJNEE, out var value))
			{
				value = new GOIKALGEJJG(HJNEJBFGHNJ);
				OFDAOFFIABD.set_Item(JFDBEBMJNEE, value);
			}
			if (JFDBEBMJNEE < BJNELCKPIGI.Count)
			{
				value.AGHHMENBCAK(IDJOLHPECMD: true);
				value.PKBKGFGNFBL(JFDBEBMJNEE, BJNELCKPIGI.get_Item(JFDBEBMJNEE), CFHIPHDPNFF);
			}
			else
			{
				value.AGHHMENBCAK(IDJOLHPECMD: false);
			}
		});
		if (BJNELCKPIGI.Count == 1)
		{
			CFHIPHDPNFF(0, OFDAOFFIABD.get_Item(0));
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BPEABJHNNOE.JFHELBAHNIM(EANLGNOHIBE);
		JOPOBCPDHCB();
		BLNADMDHGNK();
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
}
