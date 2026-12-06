using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NNPLDPNPILP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public sealed class PHKBFOHANIE
	{
		public uint NGOCNKHHEDF;

		public Action<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF> CDGBJPIFIIN;

		public PHKBFOHANIE(uint KHLMPDEDEAD, Action<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF> MLMFBAEMDBM)
		{
			CDGBJPIFIIN = MLMFBAEMDBM;
			NGOCNKHHEDF = KHLMPDEDEAD;
		}

		public PHKBFOHANIE(Action<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF> MLMFBAEMDBM)
		{
			CDGBJPIFIIN = MLMFBAEMDBM;
		}
	}

	private class LCCGMPKFCOB : NMLFELCLBME
	{
		private Image GEIMLLHGDCC;

		private Text DCLHIBHKHKB;

		private Text MECHKOLEEEN;

		private Text GAPBBEOBNKF;

		private Button CDMHCAJBMCM;

		private Image JACADCHOLAN;

		private Image JLJOHOMBBEP;

		private ScrollListChild INCDIOFHGBK;

		private Text JEFNCPAIKOK;

		private Animator EOBHELMIIEL;

		[CompilerGenerated]
		private uint KBJKMABMGCE__BackingField;

		[CompilerGenerated]
		private uint CCAABNJENJO__BackingField;

		[CompilerGenerated]
		private uint OPDCGLJGCIN__BackingField;

		public uint OMPKIALFHKL
		{
			[CompilerGenerated]
			get
			{
				return KBJKMABMGCE__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				KBJKMABMGCE__BackingField = value;
			}
		}

		public uint AEDLHNGCBEP
		{
			[CompilerGenerated]
			get
			{
				return CCAABNJENJO__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				CCAABNJENJO__BackingField = value;
			}
		}

		public uint OKKOOLHAJIJ
		{
			[CompilerGenerated]
			get
			{
				return OPDCGLJGCIN__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				OPDCGLJGCIN__BackingField = value;
			}
		}

		protected override void IBFLLHDMMKE()
		{
			OMPKIALFHKL = 0u;
			INCDIOFHGBK.PNIJEOPHBEE();
			ButtonEventTriggerListener buttonEventTriggerListener = MHCKECCEIAH.DCCGIKDBLPO(CDMHCAJBMCM);
			buttonEventTriggerListener.onClick = (ButtonEventTriggerListener.KLCLKGNOJHB)Delegate.Remove(buttonEventTriggerListener.onClick, new ButtonEventTriggerListener.KLCLKGNOJHB(JCHIPHEOOJO));
			base.IBFLLHDMMKE();
		}

		public override void OOBMAFNFHCM()
		{
			CDMHCAJBMCM.KJKHOEOBEPE(OMPKIALFHKL != 0);
			if (OMPKIALFHKL != 0)
			{
				if (!IAGMCJFLOIF.GDFMBHJDOPB(OMPKIALFHKL, AEDLHNGCBEP, out var HIHOPLBLHGM))
				{
					ICGIBJMKKJL.HCACLDKOOCC("not find preset, gunId:{0}, grade:{1}", OMPKIALFHKL, AEDLHNGCBEP);
					return;
				}
				HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(HIHOPLBLHGM);
				MECHKOLEEEN.text = Singleton<JPNCPBHPNLA>.Instance.GLOAPAPKPAK((int)HIHOPLBLHGM).ToString();
				JEFNCPAIKOK.text = dataById.MFEDIPDEJIO.ToString();
				INCDIOFHGBK.KJKHOEOBEPE(dataById.MFEDIPDEJIO != 0);
				GAPBBEOBNKF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(901061), dataById.JJDBINEHHEK);
				PCODPEIDJAH dataById2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(OMPKIALFHKL);
				string dODKGCADFJN = "Assets/_UI/UIRes/Atlas/Icon/Avatar/Avatar_Half_" + dataById2.FKDGELDHGHP + ".png";
				GEIMLLHGDCC.sprite = APCFNMEIDEM.FMDKIMCMDMB(dODKGCADFJN);
				DCLHIBHKHKB.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
				JACADCHOLAN.color = HOMJKCMHFCE.BNKHNBLJLLJ(dataById2.LLHOLOLDGHL);
				JLJOHOMBBEP.sprite = APCFNMEIDEM.NICJEEFJIAD(dataById2.NLICOIEBJDC);
			}
		}

		public LCCGMPKFCOB(RectTransform IIHMKDNGOAA)
			: base(IIHMKDNGOAA)
		{
			LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			GEIMLLHGDCC = componentInChildren.GMBACJEEACH<Image>("mImage_Char");
			DCLHIBHKHKB = componentInChildren.GMBACJEEACH<Text>("mText_Name");
			MECHKOLEEEN = componentInChildren.GMBACJEEACH<Text>("mText_Power");
			GAPBBEOBNKF = componentInChildren.GMBACJEEACH<Text>("mText_Lv");
			CDMHCAJBMCM = componentInChildren.GMBACJEEACH<Button>("mBtn_Info");
			JACADCHOLAN = componentInChildren.GMBACJEEACH<Image>("mImg_Rank");
			JLJOHOMBBEP = componentInChildren.GMBACJEEACH<Image>("mImg_Duty");
			INCDIOFHGBK = componentInChildren.GMBACJEEACH<ScrollListChild>("mChild_Stage");
			JEFNCPAIKOK = INCDIOFHGBK.JBJILGPFMHJ().GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_Num");
			EOBHELMIIEL = componentInChildren.GMBACJEEACH<Animator>("mAnimator");
			ButtonEventTriggerListener buttonEventTriggerListener = MHCKECCEIAH.DCCGIKDBLPO(CDMHCAJBMCM);
			buttonEventTriggerListener.onClick = (ButtonEventTriggerListener.KLCLKGNOJHB)Delegate.Combine(buttonEventTriggerListener.onClick, new ButtonEventTriggerListener.KLCLKGNOJHB(JCHIPHEOOJO));
		}

		public void EKPALGJNNIE()
		{
			if (EOBHELMIIEL != null)
			{
				EOBHELMIIEL.SetTrigger("FadeIn");
			}
		}

		private void JCHIPHEOOJO(GameObject PJIBLJBPEAO)
		{
			if (IAGMCJFLOIF.GDFMBHJDOPB(OMPKIALFHKL, AEDLHNGCBEP, out var HIHOPLBLHGM))
			{
				Singleton<BAOMMGKLFOI>.Instance.HIIIEHMKNEK(HIHOPLBLHGM, OKKOOLHAJIJ);
			}
		}

		public void KENHJPCCCJB(uint GLMHFKJLMDP, uint GLANDJOGNNG, uint NLCJHAFHLMG)
		{
			OMPKIALFHKL = GLMHFKJLMDP;
			AEDLHNGCBEP = GLANDJOGNNG;
			OKKOOLHAJIJ = NLCJHAFHLMG;
		}
	}

	private Button EKLHLCICAGO;

	private Button JDLNOFKHOFC;

	private Button LDCNPBDAFHA;

	private Text CLBFILNHHCB;

	private ScrollListChild OIFCPKPCIFE;

	private readonly global::HPDPDBICJFG<LCCGMPKFCOB> MJPGHMECBDF = new global::HPDPDBICJFG<LCCGMPKFCOB>();

	private int PLNDEKDFFBJ = -1;

	private PHKBFOHANIE ADDKIFNONCJ;

	private void IECCHDGHPPE()
	{
		MJPGHMECBDF.MLOGMAKDOEA(-1);
		FPJNGMHIONI bBMNEBPFMPL = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<FPJNGMHIONI>(LODPNJFOIBN.UIRogueChapterPanel);
		PBHNNFLPLEH.JINGALLECEE(JGDEGEEOIKC.CMBGNGIDOAN.HIPNIICNNCB.Refresh, JGDEGEEOIKC.CMBGNGIDOAN.OPDLKECHFLG.Gun, 0u, bBMNEBPFMPL, (int CLPIBAHMDDP) =>
		{
			BLNADMDHGNK();
		});
	}

	[CompilerGenerated]
	private void HMDDCDPLNAF(int CLPIBAHMDDP)
	{
		BLNADMDHGNK();
	}

	[CompilerGenerated]
	private void JMMODBKBNNK(int CLPIBAHMDDP)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xC7*/;
	}

	private void MBGMEJJPDIA()
	{
		FPJNGMHIONI bBMNEBPFMPL = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<FPJNGMHIONI>(LODPNJFOIBN.UIRogueChapterPanel);
		PBHNNFLPLEH.JINGALLECEE(JGDEGEEOIKC.CMBGNGIDOAN.HIPNIICNNCB.Giveup, JGDEGEEOIKC.CMBGNGIDOAN.OPDLKECHFLG.Gun, 0u, bBMNEBPFMPL, (int CLPIBAHMDDP) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xC7*/;
		});
	}

	public NNPLDPNPILP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	[CompilerGenerated]
	private void OEKKOKHNFEC(object PDHMIFOADMN)
	{
		MBGMEJJPDIA();
	}

	private void AKNJPMCADIH(GameObject PJIBLJBPEAO)
	{
		if (PLNDEKDFFBJ < 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(381110L).NHIJNFCHPLL.EFBNCCHMFCE);
			return;
		}
		LCCGMPKFCOB lCCGMPKFCOB = MJPGHMECBDF.CLFKLDPMKCE(PLNDEKDFFBJ);
		FPJNGMHIONI bBMNEBPFMPL = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<FPJNGMHIONI>(LODPNJFOIBN.UIRogueChapterPanel);
		PBHNNFLPLEH.JINGALLECEE(JGDEGEEOIKC.CMBGNGIDOAN.HIPNIICNNCB.Pick, JGDEGEEOIKC.CMBGNGIDOAN.OPDLKECHFLG.Gun, lCCGMPKFCOB.OMPKIALFHKL, bBMNEBPFMPL, (int CLPIBAHMDDP) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xC7*/;
		});
	}

	private void IIPMFMPDKFC(GameObject PJIBLJBPEAO)
	{
		MessageBox.FJCKNDEFDKB(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(381158), PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.BCIMICOODHH()), (object PDHMIFOADMN) =>
		{
			IECCHDGHPPE();
		}, (object p) =>
		{
		});
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		ADDKIFNONCJ = (PHKBFOHANIE)MMCIMBBDCPD.CEGOMBCLFEM;
		RepeatedField<FBGCLIOMHED> repeatedField = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.NKCOLPMIOFP();
		ADDKIFNONCJ.CDGBJPIFIIN?.Invoke(this);
		OIFCPKPCIFE.PNIJEOPHBEE();
		foreach (FBGCLIOMHED item in repeatedField)
		{
			_ = item;
			LCCGMPKFCOB pKLEOMAJGNO = new LCCGMPKFCOB(OIFCPKPCIFE.JBJILGPFMHJ().GetComponent<RectTransform>());
			MJPGHMECBDF.EFODBKIKGHK(pKLEOMAJGNO);
		}
		MJPGHMECBDF.LFGFNNMLBCC(BMFCNNGCNIO);
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = AKNJPMCADIH;
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, JDLNOFKHOFC);
		BLNADMDHGNK();
	}

	protected override void FGIGFEIJEMG()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0007: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (3u > 4294967194u)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000c: Unknown opcode: 0x24*/;
	}

	private void ENDFGAEOONO(GameObject PJIBLJBPEAO)
	{
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(381133), (object PDHMIFOADMN) =>
		{
			MBGMEJJPDIA();
		}, (object p) =>
		{
		});
	}

	protected override void FALCDMCOLAO()
	{
		KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
		base.FALCDMCOLAO();
	}

	[CompilerGenerated]
	private void DOIAJPBGMHJ(object PDHMIFOADMN)
	{
		IECCHDGHPPE();
	}

	[CompilerGenerated]
	private void IKCDEGEJFIB(int CLPIBAHMDDP)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xC7*/;
	}

	private void NLDOADIGHNG()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void BLNADMDHGNK()
	{
		RepeatedField<FBGCLIOMHED> repeatedField = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.NKCOLPMIOFP();
		for (int i = 0; i < repeatedField.Count; i++)
		{
			LCCGMPKFCOB lCCGMPKFCOB = MJPGHMECBDF.CLFKLDPMKCE(i);
			lCCGMPKFCOB.KENHJPCCCJB(repeatedField[i].OMPKIALFHKL, repeatedField[i].FFILLFGDAOE, repeatedField[i].OKKOOLHAJIJ);
			lCCGMPKFCOB.NKKEJDKGIKJ(GFDABLKFBKG: false);
			lCCGMPKFCOB.OOBMAFNFHCM();
			lCCGMPKFCOB.EKPALGJNNIE();
		}
		uint num = PBHNNFLPLEH.GMBACJEEACH().EJCBONLLKJL.BCIMICOODHH();
		LDCNPBDAFHA.gameObject.SetActive(num != 0);
		CLBFILNHHCB.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(381131), num);
	}

	private void BMFCNNGCNIO(int NLAPLMOGJLC, int MBJFDNPFFDM)
	{
		PLNDEKDFFBJ = MJPGHMECBDF.CLFKLDPMKCE(MBJFDNPFFDM)?.JGHOMMNALCB ?? (-1);
		EKLHLCICAGO.KJKHOEOBEPE(PLNDEKDFFBJ > -1);
	}

	protected override void INBCAKGPCNG()
	{
		base.INBCAKGPCNG();
		LuaBindingNew componentInChildren = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OIFCPKPCIFE = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_GunContent");
		EKLHLCICAGO = componentInChildren.GMBACJEEACH<Button>("mBtn_Confirm");
		EKLHLCICAGO.KJKHOEOBEPE(JLDANEKNAAH: false);
		JDLNOFKHOFC = componentInChildren.GMBACJEEACH<Button>("mBtn_GiveUp");
		if (JDLNOFKHOFC != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(JDLNOFKHOFC).onClick = ENDFGAEOONO;
		}
		LDCNPBDAFHA = componentInChildren.GMBACJEEACH<Button>("mBtn_Refresh");
		if (LDCNPBDAFHA != null)
		{
			LDCNPBDAFHA.gameObject.GetComponent<LuaBindingNew>().DEEGNNPPAOH<Text>("mText_Name", out CLBFILNHHCB);
			MHCKECCEIAH.DCCGIKDBLPO(LDCNPBDAFHA).onClick = IIPMFMPDKFC;
		}
	}
}
