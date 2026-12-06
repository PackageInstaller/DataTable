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

public class IEKPCMJLEBL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class DCBELKKKNFM
	{
		public uint FBDKOJGOHLN;

		public Action GABHIJJKEOE;

		public DCBELKKKNFM()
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
	private sealed class PKAFMJEMDHM
	{
		public IEKPCMJLEBL _003C_003E4__this;

		public MFGDPCEMNDN item;

		public PKAFMJEMDHM()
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

		internal void BICOMKGPMGH(EOICOPLMKAL gunCmdData)
		{
			_003C_003E4__this.HHPFPPKNONA(item);
		}
	}

	private DCBELKKKNFM PMPAIBDPJIO;

	private EOICOPLMKAL EPKCNLCKBAA;

	private PCODPEIDJAH MJIOEDAMNJH;

	private MFGDPCEMNDN AGNEBIDOHPI;

	private List<EOICOPLMKAL> CCIHMFCHFHP;

	private uint FBDKOJGOHLN;

	private Action GABHIJJKEOE;

	private ComScreenItemV2Gun BLHKGHIELEL;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Animator KNLOEPNJDIK;

	private SuperGridScrollerController DKJOPLEGCKK;

	private Button NOKLFAJKHAO;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild EIOLKJPFNDD;

	private RectTransform PMGIGMFDFMD;

	private RectTransform EGMFPKKIBJF;

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		if (null != BLHKGHIELEL)
		{
			BLHKGHIELEL.MHEEICBDOEE();
			BLHKGHIELEL = null;
		}
	}

	[CompilerGenerated]
	private void PGFGDBOEAFM()
	{
		BLHKGHIELEL.OFBLAKBJHLF();
	}

	[CompilerGenerated]
	private void FNMKLMGBAEB()
	{
		JIDCHIHOJIF(NMBFAHLNFFF: true);
	}

	[CompilerGenerated]
	private void FGFMHNAHHJB(GameObject PJIBLJBPEAO)
	{
		JBLBCFBENHD(HAGLNLAFGNA: true);
	}

	private void HHPFPPKNONA(MFGDPCEMNDN GOOGLNGLHJC, bool ADOBKAFKOAL = true)
	{
		if (GOOGLNGLHJC == null)
		{
			return;
		}
		uint num = GOOGLNGLHJC.MJIOEDAMNJH.IHCHOJFOAAJ;
		IMGHLAAAHKD(FBDKOJGOHLN == num);
		if (AGNEBIDOHPI == null || AGNEBIDOHPI.MJIOEDAMNJH.IHCHOJFOAAJ != num)
		{
			AGNEBIDOHPI?.NKKEJDKGIKJ(HAGLNLAFGNA: false, MIFDOCHHBBB: true);
			AGNEBIDOHPI = GOOGLNGLHJC;
			AGNEBIDOHPI?.NKKEJDKGIKJ(HAGLNLAFGNA: true, MIFDOCHHBBB: true);
			EOICOPLMKAL hFFBNOLPGEK = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num);
			NHICBKADMAO(hFFBNOLPGEK);
			if (ADOBKAFKOAL)
			{
				MFIGKICNJOP();
			}
		}
	}

	private void GELLBDICEAL()
	{
		Singleton<KPAPOJAFCEN>.Instance.CDODJDILIDJ(EPKCNLCKBAA);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		FBDKOJGOHLN = PMPAIBDPJIO.FBDKOJGOHLN;
		GABHIJJKEOE = PMPAIBDPJIO.GABHIJJKEOE;
		EOICOPLMKAL hFFBNOLPGEK = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(FBDKOJGOHLN);
		NHICBKADMAO(hFFBNOLPGEK);
		DBAJCGGFNIK();
		GHIJHNBBEBK();
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			JBLBCFBENHD(HAGLNLAFGNA: true);
		};
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			JBLBCFBENHD(HAGLNLAFGNA: true);
		};
		ButtonEventTriggerListener.GMBACJEEACH(MKFMPMFFOLA.gameObject).onClick = (GameObject go) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(NOKLFAJKHAO.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			JBLBCFBENHD(HAGLNLAFGNA: true);
		};
	}

	private void MFIGKICNJOP()
	{
		uint num = EPKCNLCKBAA.HOHEFNPLCLH;
		Singleton<MessageSystemEx>.Instance.SendMessage(29005u, num);
		Singleton<MessageSystemEx>.Instance.SendMessage(29010u, EPKCNLCKBAA.OMPKIALFHKL);
	}

	private void IMEGMNLEKDE(LoopGridViewItem FJBGLHBOJJI)
	{
		MFGDPCEMNDN iMBDBDFDNLH = new MFGDPCEMNDN(FJBGLHBOJJI.transform);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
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
			BLHKGHIELEL.GFAECFADMHI(() =>
			{
				JIDCHIHOJIF(NMBFAHLNFFF: true);
			});
			BLHKGHIELEL.LNIMLDKACDE(() =>
			{
				JIDCHIHOJIF(NMBFAHLNFFF: false);
			});
			BLHKGHIELEL.EEPHCCGGNCD(DNKBNPIIJHJ: true);
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	[CompilerGenerated]
	private void ICCDIHENALP()
	{
		JIDCHIHOJIF(NMBFAHLNFFF: false);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		GELLBDICEAL();
		if (null != BLHKGHIELEL)
		{
			BLHKGHIELEL.ADAEDOPGKGA();
		}
		if (null != BLHKGHIELEL)
		{
			BLHKGHIELEL.MHEEICBDOEE();
			BLHKGHIELEL = null;
		}
		GABHIJJKEOE?.Invoke();
	}

	private void JBLBCFBENHD(bool HAGLNLAFGNA)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIChrWeaponChangeEquipedChrDialog);
	}

	private void JIDCHIHOJIF(bool NMBFAHLNFFF)
	{
		if (NMBFAHLNFFF)
		{
			EBPOFLJGDIC.IJHDOHIDJAF(EGMFPKKIBJF);
		}
		else
		{
			EBPOFLJGDIC.LOBPLAJMABN(EGMFPKKIBJF);
		}
	}

	public IEKPCMJLEBL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			PMPAIBDPJIO = BLBAOLKJKLI.CEGOMBCLFEM as DCBELKKKNFM;
		}
	}

	[CompilerGenerated]
	private void JNGDBCKACHB()
	{
		IDNCPPDGAGH(HAGLNLAFGNA: false);
	}

	[CompilerGenerated]
	private void GLDBONHCHJN(GameObject PJIBLJBPEAO)
	{
		JBLBCFBENHD(HAGLNLAFGNA: true);
	}

	private void IMGHLAAAHKD(bool HAGLNLAFGNA)
	{
		HNPDKPBBNJF.EJIOKCJNFOL(NOKLFAJKHAO, !HAGLNLAFGNA);
		HNPDKPBBNJF.EJIOKCJNFOL(PMGIGMFDFMD, HAGLNLAFGNA);
	}

	[CompilerGenerated]
	private void DBOOHIDGOAM()
	{
		IDNCPPDGAGH(HAGLNLAFGNA: true);
	}

	[CompilerGenerated]
	private void HEGOKAMJJMO(GameObject PJIBLJBPEAO)
	{
		JBLBCFBENHD(HAGLNLAFGNA: true);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		OONPFEHKJFE();
	}

	private void IBKHNIKNMJB(int LMOJOLOLOCJ, LoopGridViewItem FJBGLHBOJJI)
	{
		PKAFMJEMDHM CS_0024_003C_003E8__locals12 = new PKAFMJEMDHM();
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
			HHPFPPKNONA(CS_0024_003C_003E8__locals12.item, ADOBKAFKOAL: false);
			CS_0024_003C_003E8__locals12.item.NKKEJDKGIKJ(HAGLNLAFGNA: true, MIFDOCHHBBB: true);
		}
		else
		{
			CS_0024_003C_003E8__locals12.item.NKKEJDKGIKJ(HAGLNLAFGNA: false, MIFDOCHHBBB: true);
		}
		GameObject gameObject = CS_0024_003C_003E8__locals12.item.IIOABMACGMK.gameObject;
		uint kOKKEMABOMA = eOICOPLMKAL.KHPNDKKKENF.IHCHOJFOAAJ;
		Singleton<MessageSystemEx>.Instance.SendMessage(301056u, new ALDGCMEKPEA(gameObject, kOKKEMABOMA, LMOJOLOLOCJ));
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

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		EFFCDDFMFGJ();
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		DKJOPLEGCKK = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mVirtualListEx_GrpList");
		NOKLFAJKHAO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBreak");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EIOLKJPFNDD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpScreen");
		PMGIGMFDFMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Selected");
		EGMFPKKIBJF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PsBindRoot");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void OONPFEHKJFE()
	{
		List<EOICOPLMKAL> collection = BLHKGHIELEL.FNOOFEDENDP() as List<EOICOPLMKAL>;
		CCIHMFCHFHP = new List<EOICOPLMKAL>(collection);
		List<uint> iMMMFJKCAHE = HNPDKPBBNJF.CGNGGDFNEIJ(CCIHMFCHFHP);
		DKJOPLEGCKK.EIIEDBELKHI(iMMMFJKCAHE);
		DKJOPLEGCKK.NDHGHLJMJKB = CCIHMFCHFHP.Count;
		AGNEBIDOHPI?.NKKEJDKGIKJ(HAGLNLAFGNA: false, MIFDOCHHBBB: true);
		AGNEBIDOHPI = null;
		DKJOPLEGCKK.OOBMAFNFHCM();
	}

	public void DBAJCGGFNIK()
	{
		CCIHMFCHFHP = Singleton<JPNCPBHPNLA>.Instance.JOCJKMLDPKK();
		DKJOPLEGCKK.FNDPOPNPFMI = IMEGMNLEKDE;
		DKJOPLEGCKK.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	[CompilerGenerated]
	private void PMJKCOKHADD()
	{
		OONPFEHKJFE();
	}

	private void NHICBKADMAO(EOICOPLMKAL HFFBNOLPGEK)
	{
		EPKCNLCKBAA = HFFBNOLPGEK;
		MJIOEDAMNJH = HFFBNOLPGEK.GOPBIHCCKAD;
	}
}
