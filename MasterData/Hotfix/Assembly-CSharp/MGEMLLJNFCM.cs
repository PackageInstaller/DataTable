using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MGEMLLJNFCM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class GKMBBOFHJIF
	{
		public uint FBDKOJGOHLN;

		public Action<uint> BJHEHAOCIFC;

		public GKMBBOFHJIF()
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
	private sealed class HDPINDMNHKD
	{
		public MGEMLLJNFCM _003C_003E4__this;

		public MFGDPCEMNDN item;

		internal void BICOMKGPMGH(EOICOPLMKAL gunCmdData)
		{
			_003C_003E4__this.HHPFPPKNONA(item);
		}

		public HDPINDMNHKD()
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

	private GKMBBOFHJIF PMPAIBDPJIO;

	private EOICOPLMKAL EPKCNLCKBAA;

	private uint PCDDIMFPLOK;

	private MFGDPCEMNDN AGNEBIDOHPI;

	private List<EOICOPLMKAL> CCIHMFCHFHP;

	private uint FBDKOJGOHLN;

	private Action<uint> BJHEHAOCIFC;

	private ComScreenItemV2Gun BLHKGHIELEL;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private SuperGridScrollerController DKJOPLEGCKK;

	private Button NOKLFAJKHAO;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private ScrollListChild EIOLKJPFNDD;

	private RectTransform PMGIGMFDFMD;

	private void IMGHLAAAHKD(bool HAGLNLAFGNA)
	{
		NOKLFAJKHAO.KJKHOEOBEPE(!HAGLNLAFGNA);
		PMGIGMFDFMD.KJKHOEOBEPE(HAGLNLAFGNA);
	}

	[CompilerGenerated]
	private void HEGOKAMJJMO(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (null != BLHKGHIELEL)
		{
			BLHKGHIELEL.ADAEDOPGKGA();
		}
		BJHEHAOCIFC?.Invoke(FBDKOJGOHLN);
	}

	private void HHPFPPKNONA(MFGDPCEMNDN GOOGLNGLHJC)
	{
		if (GOOGLNGLHJC != null)
		{
			uint num = GOOGLNGLHJC.MJIOEDAMNJH.IHCHOJFOAAJ;
			IMGHLAAAHKD(FBDKOJGOHLN == num);
			AGNEBIDOHPI?.NKKEJDKGIKJ(HAGLNLAFGNA: false);
			AGNEBIDOHPI = GOOGLNGLHJC;
			AGNEBIDOHPI?.NKKEJDKGIKJ(HAGLNLAFGNA: true);
			EOICOPLMKAL hFFBNOLPGEK = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num);
			NHICBKADMAO(hFFBNOLPGEK);
			PCDDIMFPLOK = num;
		}
	}

	public MGEMLLJNFCM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			PMPAIBDPJIO = BLBAOLKJKLI.CEGOMBCLFEM as GKMBBOFHJIF;
		}
	}

	private void IDNCPPDGAGH(bool HAGLNLAFGNA)
	{
		if (HAGLNLAFGNA)
		{
			HBOFFMCBFLO(KeyCode.Escape);
			OFDLEJHOCPA(KeyCode.Escape, () =>
			{
				BLHKGHIELEL.OFBLAKBJHLF();
			});
		}
		else
		{
			HBOFFMCBFLO(KeyCode.Escape);
			CPABNECANMF(KeyCode.Escape, NLHEFBAELJH);
		}
	}

	[CompilerGenerated]
	private void OJLLHMCPLPF()
	{
		IDNCPPDGAGH(HAGLNLAFGNA: false);
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		EFFCDDFMFGJ();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		OONPFEHKJFE();
	}

	private void OONPFEHKJFE()
	{
		if (BLHKGHIELEL.FNOOFEDENDP() is List<EOICOPLMKAL> collection)
		{
			CCIHMFCHFHP = new List<EOICOPLMKAL>(collection);
		}
		List<uint> iMMMFJKCAHE = HNPDKPBBNJF.CGNGGDFNEIJ(CCIHMFCHFHP);
		DKJOPLEGCKK.EIIEDBELKHI(iMMMFJKCAHE);
		DKJOPLEGCKK.NDHGHLJMJKB = CCIHMFCHFHP.Count;
		AGNEBIDOHPI?.NKKEJDKGIKJ(HAGLNLAFGNA: false);
		AGNEBIDOHPI = null;
		DKJOPLEGCKK.OOBMAFNFHCM();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		FBDKOJGOHLN = PMPAIBDPJIO.FBDKOJGOHLN;
		BJHEHAOCIFC = PMPAIBDPJIO.BJHEHAOCIFC;
		EOICOPLMKAL hFFBNOLPGEK = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(FBDKOJGOHLN);
		NHICBKADMAO(hFFBNOLPGEK);
		DBAJCGGFNIK();
		GHIJHNBBEBK();
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		ButtonEventTriggerListener.GMBACJEEACH(NOKLFAJKHAO.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			FBDKOJGOHLN = PCDDIMFPLOK;
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
	}

	public void DBAJCGGFNIK()
	{
		CCIHMFCHFHP = Singleton<JPNCPBHPNLA>.Instance.JOCJKMLDPKK();
		for (int num = CCIHMFCHFHP.Count - 1; num >= 0; num--)
		{
			EOICOPLMKAL eOICOPLMKAL = CCIHMFCHFHP.get_Item(num);
			if (Singleton<LIKELBFEHGG>.Instance.HGCNENCPLCE((uint)eOICOPLMKAL.IHCHOJFOAAJ) == null)
			{
				CCIHMFCHFHP.RemoveAt(num);
			}
		}
		DKJOPLEGCKK.FNDPOPNPFMI = IMEGMNLEKDE;
		DKJOPLEGCKK.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	private void EFFCDDFMFGJ()
	{
		for (int i = 0; i < CCIHMFCHFHP.Count; i++)
		{
			EOICOPLMKAL eOICOPLMKAL = CCIHMFCHFHP.get_Item(i);
			if (FBDKOJGOHLN == eOICOPLMKAL.IHCHOJFOAAJ)
			{
				DKJOPLEGCKK.CHMBEHKCGJE(i);
				break;
			}
		}
	}

	private void IBKHNIKNMJB(int LMOJOLOLOCJ, LoopGridViewItem FJBGLHBOJJI)
	{
		HDPINDMNHKD CS_0024_003C_003E8__locals12 = new HDPINDMNHKD();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.item = FJBGLHBOJJI.DMLAAAJAFLL as MFGDPCEMNDN;
		EOICOPLMKAL eOICOPLMKAL = CCIHMFCHFHP.get_Item(LMOJOLOLOCJ);
		CS_0024_003C_003E8__locals12.item.PKBKGFGNFBL(eOICOPLMKAL, (EOICOPLMKAL gunCmdData) =>
		{
			CS_0024_003C_003E8__locals12._003C_003E4__this.HHPFPPKNONA(CS_0024_003C_003E8__locals12.item);
		});
		CS_0024_003C_003E8__locals12.item.KENHJPCCCJB(eOICOPLMKAL.KHPNDKKKENF);
		CS_0024_003C_003E8__locals12.item.LIECKMJFODD(JMIBAFKJDJF: false);
		if (EPKCNLCKBAA.OMPKIALFHKL == CS_0024_003C_003E8__locals12.item.MJIOEDAMNJH.BJHIGAPDGBP)
		{
			HHPFPPKNONA(CS_0024_003C_003E8__locals12.item);
			CS_0024_003C_003E8__locals12.item.NKKEJDKGIKJ(HAGLNLAFGNA: true);
		}
		else
		{
			CS_0024_003C_003E8__locals12.item.NKKEJDKGIKJ(HAGLNLAFGNA: false);
		}
		GameObject gameObject = CS_0024_003C_003E8__locals12.item.IIOABMACGMK.gameObject;
		uint kOKKEMABOMA = eOICOPLMKAL.KHPNDKKKENF.IHCHOJFOAAJ;
		Singleton<MessageSystemEx>.Instance.SendMessage(301056u, new ALDGCMEKPEA(gameObject, kOKKEMABOMA, LMOJOLOLOCJ));
	}

	[CompilerGenerated]
	private void JLPHPBFBPCC()
	{
		OONPFEHKJFE();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DKJOPLEGCKK = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mVirtualListEx_GrpList");
		NOKLFAJKHAO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBreak");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		EIOLKJPFNDD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpScreen");
		PMGIGMFDFMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Selected");
	}

	[CompilerGenerated]
	private void BDKGMPAKDCB()
	{
		IDNCPPDGAGH(HAGLNLAFGNA: true);
	}

	[CompilerGenerated]
	private void DMKCOKDCMNO(GameObject PJIBLJBPEAO)
	{
		FBDKOJGOHLN = PCDDIMFPLOK;
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		if (null != BLHKGHIELEL)
		{
			BLHKGHIELEL.MHEEICBDOEE();
		}
	}

	[CompilerGenerated]
	private void GLDBONHCHJN(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void GHIJHNBBEBK()
	{
		if (!(BLHKGHIELEL != null))
		{
			BLHKGHIELEL = Singleton<NNHAJKKJGGJ>.Instance.EMGIGOAJONI(EIOLKJPFNDD.gameObject, CCIHMFCHFHP, () =>
			{
				OONPFEHKJFE();
			}, null, MJFOEKIIKNI: true);
			BLHKGHIELEL.JGOOHIABBHB(1);
			BLHKGHIELEL.MJDAJBNFPFI(() =>
			{
				IDNCPPDGAGH(HAGLNLAFGNA: true);
			});
			BLHKGHIELEL.PMCDMBHKPJN(() =>
			{
				IDNCPPDGAGH(HAGLNLAFGNA: false);
			});
		}
	}

	private void IMEGMNLEKDE(LoopGridViewItem FJBGLHBOJJI)
	{
		MFGDPCEMNDN iMBDBDFDNLH = new MFGDPCEMNDN(FJBGLHBOJJI.transform);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	[CompilerGenerated]
	private void MHFJNGBDNMI()
	{
		BLHKGHIELEL.OFBLAKBJHLF();
	}

	private void NHICBKADMAO(EOICOPLMKAL HFFBNOLPGEK)
	{
		EPKCNLCKBAA = HFFBNOLPGEK;
	}
}
