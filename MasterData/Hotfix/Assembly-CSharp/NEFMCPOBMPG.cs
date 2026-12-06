using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CommonFrameWork;
using GF2.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public sealed class NEFMCPOBMPG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class CLPEKHJPEGC
	{
		public NEFMCPOBMPG _003C_003E4__this;

		public MKFHEECIGCB.IKEFILMBLPK param1;

		public CLPEKHJPEGC()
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

		internal async void DBJOLJCEPEJ(int ret)
		{
			BBAHHKGOAOP.JFPAFKOMEHO(_003C_003E4__this.MLLNNPOCEDM, HJEDLAKFEPN: true);
			if (ret == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueLoadingDialog, param1, 0u, KOOODOBOGBA.OFPKOLFGBEM.SystemLoadScene);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueChapterPanel);
				Task task = Task.Delay(3000);
				await Task.WhenAll(task);
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIRogueLoadingDialog, KOOODOBOGBA.OFPKOLFGBEM.SystemLoadScene);
				Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<FPJNGMHIONI>(LODPNJFOIBN.UIRogueChapterPanel)?.DLCMLIFHFPD();
			}
		}
	}

	private Button AGLAIEFDKKO;

	private Button GFKJCDIECBK;

	private Button NLHEFBAELJH;

	private ScrollListChild KAJIADBBMCL;

	private AutoScrollFade ICCDAHHJDBC;

	private ScrollListChild EKLGLFENLLE;

	private Image BPKACMGPDBN;

	private Text LGKPOCPFKCN;

	private readonly List<BFBHOPNFDKO> IIOAMIOIHCP = new List<BFBHOPNFDKO>();

	private MELNKINIBCA FCCANFHHODB;

	private bool FIKIEOJBCLJ = true;

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void CGECMKLPJAO()
	{
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		CGECMKLPJAO();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void CADMIGPKNIM()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (sbyte)/*Error near IL_0002: ldloc 3 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xBB*/;
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		CGECMKLPJAO();
	}

	private void CNGEGAEDEOE(GameObject PJIBLJBPEAO)
	{
		string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(381105);
		string fCMKJABEDAA = HOMJKCMHFCE.OEFJKLGKDEC(381106);
		MessageBox.FJCKNDEFDKB(fGEANDDHBBM, fCMKJABEDAA, null, (object BPNAMLNEDMJ) =>
		{
			PBHNNFLPLEH.OJCEMDKHFOB((int FBALCCPOKGO) =>
			{
				if (FBALCCPOKGO == -1000001)
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
					BBAHHKGOAOP.JFPAFKOMEHO(MLLNNPOCEDM, HJEDLAKFEPN: false);
					PBHNNFLPLEH.PBLMNABPNML(PBHNNFLPLEH.GMBACJEEACH().NJMIDEOHLHO(), (int AHKPMMPGKJA) =>
					{
						BBAHHKGOAOP.JFPAFKOMEHO(MLLNNPOCEDM, HJEDLAKFEPN: true);
						if (AHKPMMPGKJA == -1000001)
						{
							int nEJIDECLNML = PBHNNFLPLEH.GMBACJEEACH().JFDOBPEEBFL(JMNBONJKGKE.None);
							Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(nEJIDECLNML);
						}
					});
				}
			});
		}, null, KOOODOBOGBA.OFPKOLFGBEM.Default);
	}

	[CompilerGenerated]
	private void MNBLIOBEMDP(object BPNAMLNEDMJ)
	{
		PBHNNFLPLEH.OJCEMDKHFOB((int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
				BBAHHKGOAOP.JFPAFKOMEHO(MLLNNPOCEDM, HJEDLAKFEPN: false);
				PBHNNFLPLEH.PBLMNABPNML(PBHNNFLPLEH.GMBACJEEACH().NJMIDEOHLHO(), (int AHKPMMPGKJA) =>
				{
					BBAHHKGOAOP.JFPAFKOMEHO(MLLNNPOCEDM, HJEDLAKFEPN: true);
					if (AHKPMMPGKJA == -1000001)
					{
						int nEJIDECLNML = PBHNNFLPLEH.GMBACJEEACH().JFDOBPEEBFL(JMNBONJKGKE.None);
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(nEJIDECLNML);
					}
				});
			}
		});
	}

	protected override void INBCAKGPCNG()
	{
		base.INBCAKGPCNG();
		LuaBindingNew componentInChildren = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		AGLAIEFDKKO = componentInChildren.GMBACJEEACH<Button>("mBtn_BtnReFleet");
		GFKJCDIECBK = componentInChildren.GMBACJEEACH<Button>("mBtn_BtnStart");
		NLHEFBAELJH = componentInChildren.GMBACJEEACH<Button>("mBtn_BtnBack");
		KAJIADBBMCL = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList");
		ICCDAHHJDBC = KAJIADBBMCL.GetComponent<AutoScrollFade>();
		EKLGLFENLLE = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpChip");
		BPKACMGPDBN = componentInChildren.GMBACJEEACH<Image>("mImg_SchoolIcon");
		LGKPOCPFKCN = componentInChildren.GMBACJEEACH<Text>("mText_SchoolName");
		MHCKECCEIAH.DCCGIKDBLPO(AGLAIEFDKKO).onClick = CNGEGAEDEOE;
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = GAMHBELBNHH;
		MHCKECCEIAH.DCCGIKDBLPO(GFKJCDIECBK).onClick = DOALAHNLDHF;
	}

	[CompilerGenerated]
	private void GHDIAFANGKL(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO != -1000001)
		{
			return;
		}
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		BBAHHKGOAOP.JFPAFKOMEHO(MLLNNPOCEDM, HJEDLAKFEPN: false);
		PBHNNFLPLEH.PBLMNABPNML(PBHNNFLPLEH.GMBACJEEACH().NJMIDEOHLHO(), (int AHKPMMPGKJA) =>
		{
			BBAHHKGOAOP.JFPAFKOMEHO(MLLNNPOCEDM, HJEDLAKFEPN: true);
			if (AHKPMMPGKJA == -1000001)
			{
				int nEJIDECLNML = PBHNNFLPLEH.GMBACJEEACH().JFDOBPEEBFL(JMNBONJKGKE.None);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(nEJIDECLNML);
			}
		});
	}

	protected override void MHEEICBDOEE()
	{
		FCCANFHHODB.GCOIBHGFMOC();
		IIOAMIOIHCP.HIBOLFFMMNI();
		base.MHEEICBDOEE();
	}

	private void GAMHBELBNHH(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	[CompilerGenerated]
	private void GFFAENDEMDG(int AHKPMMPGKJA)
	{
		BBAHHKGOAOP.JFPAFKOMEHO(MLLNNPOCEDM, HJEDLAKFEPN: true);
		if (AHKPMMPGKJA == -1000001)
		{
			int nEJIDECLNML = PBHNNFLPLEH.GMBACJEEACH().JFDOBPEEBFL(JMNBONJKGKE.None);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(nEJIDECLNML);
		}
	}

	protected override void HEKGDJBHLCE()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)checked(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xBB*/;
	}

	protected override void ALOHINJCNFG()
	{
		if (FIKIEOJBCLJ)
		{
			FIKIEOJBCLJ = false;
			ICCDAHHJDBC.JIIOAIEHLDE();
			EKLGLFENLLE.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		base.ALOHINJCNFG();
	}

	private async void DOALAHNLDHF(GameObject PJIBLJBPEAO)
	{
		CLPEKHJPEGC CS_0024_003C_003E8__locals4 = new CLPEKHJPEGC();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		if (PBHNNFLPLEH.GMBACJEEACH().NFEOLLKPOPG() == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals4.param1 = new MKFHEECIGCB.IKEFILMBLPK();
		BBAHHKGOAOP.JFPAFKOMEHO(MLLNNPOCEDM, HJEDLAKFEPN: false);
		PBHNNFLPLEH.JBHLKIELLHE(async (int ret) =>
		{
			BBAHHKGOAOP.JFPAFKOMEHO(CS_0024_003C_003E8__locals4._003C_003E4__this.MLLNNPOCEDM, HJEDLAKFEPN: true);
			if (ret == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueLoadingDialog, CS_0024_003C_003E8__locals4.param1, 0u, KOOODOBOGBA.OFPKOLFGBEM.SystemLoadScene);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueChapterPanel);
				Task task = Task.Delay(3000);
				await Task.WhenAll(task);
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIRogueLoadingDialog, KOOODOBOGBA.OFPKOLFGBEM.SystemLoadScene);
				Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<FPJNGMHIONI>(LODPNJFOIBN.UIRogueChapterPanel)?.DLCMLIFHFPD();
			}
		});
	}

	protected override void FAGHHFMMNLH()
	{
		List<HJAKEIBFOIP> list = PBHNNFLPLEH.GMBACJEEACH().NFEOLLKPOPG();
		if (list == null)
		{
			return;
		}
		foreach (HJAKEIBFOIP item in list)
		{
			BFBHOPNFDKO bFBHOPNFDKO = new BFBHOPNFDKO(KAJIADBBMCL.AGKMMNILDEP());
			bFBHOPNFDKO.LINKLEHOKJE(item.MGHHIKEPMBM);
			bFBHOPNFDKO.PMIBPHFKOAG(NMBFAHLNFFF: false);
			bFBHOPNFDKO.OOBMAFNFHCM();
			IIOAMIOIHCP.Add(bFBHOPNFDKO);
		}
		uint iMLAGEILNJN = PBHNNFLPLEH.GMBACJEEACH().NHMKIIBDKMH();
		RectTransform iIHMKDNGOAA = EKLGLFENLLE.AGKMMNILDEP();
		FCCANFHHODB = new MELNKINIBCA(iIHMKDNGOAA);
		FCCANFHHODB.PKBKGFGNFBL(iMLAGEILNJN);
		FCCANFHHODB.GHFBIPNAGJM(NMBFAHLNFFF: false);
		FCCANFHHODB.OOBMAFNFHCM();
		EKLGLFENLLE.KJKHOEOBEPE(JLDANEKNAAH: false);
		uint num = PBHNNFLPLEH.GMBACJEEACH().FOJLNJGPJFJ();
		FFILLMLEFHB dataById = LKPKEOCIFAI.IHFDEMNJEID.GetDataById(num);
		Sprite sprite = APCFNMEIDEM.LGJEJJEGPKH(dataById.HJANMMINPGN);
		BPKACMGPDBN.sprite = sprite;
		LGKPOCPFKCN.text = dataById.PMMJGAJAOOM.EFBNCCHMFCE;
		base.FAGHHFMMNLH();
	}

	public NEFMCPOBMPG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void FLNLBDPMHCN()
	{
	}
}
