using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HKPECHLAJPP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class PDCIFBDOKDO : NMLFELCLBME
	{
		private Text DCLHIBHKHKB;

		private Text POLLHGLNHMB;

		private Text BENCIODCELI;

		private Text MBONKMDDAOK;

		private GFButton FFMKONOGMHJ;

		private RectTransform BLDJJFDKDJN;

		private Image CKGMOEGALKN;

		private uint CIPKCJDAKIG;

		public uint NLBNNJFGHKE => CIPKCJDAKIG;

		protected override void FGHJMIMGFCH(bool GFDABLKFBKG)
		{
			BLDJJFDKDJN.gameObject.KLCJCELOAKB(GFDABLKFBKG);
			FFMKONOGMHJ.GetComponent<Animator>().SetInteger(AMNKFHIODAF.FBPKKOMEGMF, GFDABLKFBKG ? 1 : 0);
			CanvasGroup component = BLDJJFDKDJN.gameObject.GetComponent<CanvasGroup>();
			if ((bool)component)
			{
				component.alpha = (GFDABLKFBKG ? 1 : 0);
			}
		}

		public override void OOBMAFNFHCM()
		{
			FFILLMLEFHB dataById = LKPKEOCIFAI.IHFDEMNJEID.GetDataById(CIPKCJDAKIG);
			if (dataById != null)
			{
				DCLHIBHKHKB.text = dataById.PMMJGAJAOOM.EFBNCCHMFCE;
				BENCIODCELI.text = dataById.OLDKIIDFMDC.EFBNCCHMFCE;
				Sprite iFECOKPIPNB = APCFNMEIDEM.LGJEJJEGPKH(dataById.HJANMMINPGN);
				CKGMOEGALKN.DMDCAAIMKDO(iFECOKPIPNB);
			}
		}

		public PDCIFBDOKDO(RectTransform IIHMKDNGOAA)
			: base(IIHMKDNGOAA)
		{
			LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			DCLHIBHKHKB = componentInChildren.GMBACJEEACH<Text>("mText_Name");
			POLLHGLNHMB = componentInChildren.GMBACJEEACH<Text>("mText_Type");
			BENCIODCELI = componentInChildren.GMBACJEEACH<Text>("mText_Describe");
			MBONKMDDAOK = componentInChildren.GMBACJEEACH<Text>("mText_Chip");
			FFMKONOGMHJ = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Root");
			BLDJJFDKDJN = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Sel");
			CKGMOEGALKN = componentInChildren.GMBACJEEACH<Image>("mImage_Icon");
			BLDJJFDKDJN.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			POLLHGLNHMB.KJKHOEOBEPE(JLDANEKNAAH: false);
		}

		public void GHFBIPNAGJM(bool NMBFAHLNFFF)
		{
			FFMKONOGMHJ.interactable = NMBFAHLNFFF;
		}

		public void PKBKGFGNFBL(uint CIPKCJDAKIG)
		{
			this.CIPKCJDAKIG = CIPKCJDAKIG;
		}
	}

	private uint IHCIBNAFMOE;

	private readonly global::HPDPDBICJFG<PDCIFBDOKDO> MJPGHMECBDF = new global::HPDPDBICJFG<PDCIFBDOKDO>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Text ODBKPPCJABF;

	private ScrollListChild FAALMOIFKAC;

	private Button ENIHGNMFCMH;

	private Button OMBLGEKENFA;

	public HKPECHLAJPP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	[CompilerGenerated]
	private void MOGGGBIPDKF(int FBALCCPOKGO)
	{
		//IL_0004: Invalid comparison between Unknown and I
		//IL_0048: Invalid comparison between Unknown and Obj
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			if ((nint)/*Error near IL_0006: Stack underflow*/ > (nint)((IntPtr[])/*Error near IL_0004: Stack underflow*/)[3])
			{
				/*Error near IL_0006: Metadata token must be either a methoddef, memberref or methodspec*/;
			}
			if (/*Error near IL_003b: Stack underflow*/ <= /*Error near IL_003b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_003d: Stack underflow*/ < /*Error near IL_003d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			object obj = ((object[])/*Error near IL_0048: Stack underflow*/)[(nint)((IntPtr[])/*Error near IL_0047: Stack underflow*/)[4.861972675379683E+145]];
			if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_004a: Stack underflow*/) >= Unsafe.As<object, UIntPtr>(ref obj))
			{
				/*Error: Invalid branch target*/;
			}
			_ = null;
			/*Error near IL_004b: Read out of bounds.*/;
		}
		/*Error near IL_001f: Unknown opcode: 0x24*/;
	}

	private void GKIFPBIANGC(GameObject PJIBLJBPEAO)
	{
		if (IHCIBNAFMOE == 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(381152L).NHIJNFCHPLL.EFBNCCHMFCE);
			return;
		}
		BBAHHKGOAOP.JFPAFKOMEHO(MLLNNPOCEDM, HJEDLAKFEPN: false);
		PBHNNFLPLEH.PJOOJPLAAGB(IHCIBNAFMOE, (int FBALCCPOKGO) =>
		{
			//IL_0004: Invalid comparison between Unknown and I
			//IL_0048: Invalid comparison between Unknown and Obj
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error near IL_001f: Unknown opcode: 0x24*/;
			}
			if ((nint)/*Error near IL_0006: Stack underflow*/ > (nint)((IntPtr[])/*Error near IL_0004: Stack underflow*/)[3])
			{
				/*Error near IL_0006: Metadata token must be either a methoddef, memberref or methodspec*/;
			}
			if (/*Error near IL_003b: Stack underflow*/ <= /*Error near IL_003b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_003d: Stack underflow*/ < /*Error near IL_003d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			object obj = ((object[])/*Error near IL_0048: Stack underflow*/)[(nint)((IntPtr[])/*Error near IL_0047: Stack underflow*/)[4.861972675379683E+145]];
			if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_004a: Stack underflow*/) >= Unsafe.As<object, UIntPtr>(ref obj))
			{
				/*Error: Invalid branch target*/;
			}
			_ = null;
			/*Error near IL_004b: Read out of bounds.*/;
		});
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = GAMHBELBNHH;
		MHCKECCEIAH.DCCGIKDBLPO(ENIHGNMFCMH).onClick = GKIFPBIANGC;
		foreach (uint item in PBHNNFLPLEH.GMBACJEEACH().DPOONOKMJJC())
		{
			PDCIFBDOKDO pDCIFBDOKDO = new PDCIFBDOKDO(FAALMOIFKAC.JBJILGPFMHJ() as RectTransform);
			pDCIFBDOKDO.PKBKGFGNFBL(item);
			pDCIFBDOKDO.OOBMAFNFHCM();
			MJPGHMECBDF.EFODBKIKGHK(pDCIFBDOKDO);
		}
		MJPGHMECBDF.LFGFNNMLBCC(BMFCNNGCNIO);
	}

	private void GAMHBELBNHH(GameObject PJIBLJBPEAO)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xE4*/;
	}

	protected override void FALCDMCOLAO()
	{
		foreach (PDCIFBDOKDO item in MJPGHMECBDF.COAHHEFIFAA)
		{
			if (item.LNHBGBEAHIP)
			{
				item.NKKEJDKGIKJ(GFDABLKFBKG: false);
			}
		}
		FAALMOIFKAC.PNIJEOPHBEE();
		base.FALCDMCOLAO();
	}

	private void BMFCNNGCNIO(int NLAPLMOGJLC, int MBJFDNPFFDM)
	{
		IHCIBNAFMOE = MJPGHMECBDF.CLFKLDPMKCE(MBJFDNPFFDM)?.NLBNNJFGHKE ?? 0;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		ODBKPPCJABF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tips");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		ENIHGNMFCMH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Next");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
	}
}
