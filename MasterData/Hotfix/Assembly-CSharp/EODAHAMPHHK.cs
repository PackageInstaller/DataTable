using System;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EODAHAMPHHK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class JJBMDAJKBNP
	{
		public Texture2D OBODDBICKKF;

		public EADPKFEFBII DCNCKLOKFJM;

		public JJBMDAJKBNP()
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

	public class MAHKIOMPIEF : EADPKFEFBII
	{
		public bool DAEMJHOIEDL;

		public Action LBICNHFEIDA;

		public HOIONKOFAIM BFNMHCFDELN => HOIONKOFAIM.Party;

		public bool OBBAHOMKLNP
		{
			get
			{
				/*Error: Stack underflow*/;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			}
		}

		public MAHKIOMPIEF()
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

	private sealed class DFPBBOHKDAP : HJDCKFGGDDA
	{
		private MAHKIOMPIEF FAHENGJHJIO;

		private void GHGJFDPBKHF(GameObject ILBHDFODPJI)
		{
			DOOKDDOEPED.PMOIENENINJ();
			if (!FAHENGJHJIO.OBBAHOMKLNP)
			{
				FAHENGJHJIO.LBICNHFEIDA?.Invoke();
			}
			else
			{
				DOOKDDOEPED.OBBAHOMKLNP();
			}
		}

		public override void FALCDMCOLAO()
		{
			DOOKDDOEPED.BNJMLIGGIBH.KJKHOEOBEPE(JLDANEKNAAH: false);
			DOOKDDOEPED.ACFCCFNFLIA.KJKHOEOBEPE(JLDANEKNAAH: true);
			MHCKECCEIAH.DCCGIKDBLPO(DOOKDDOEPED.FEMLMBNDBHM).onClick = null;
			MHCKECCEIAH.DCCGIKDBLPO(DOOKDDOEPED.GDAFPBPJKPG).onClick = null;
			MHCKECCEIAH.DCCGIKDBLPO(DOOKDDOEPED.JBFMOOFOICK).onClick = null;
		}

		private void JDCDBANLCCB(GameObject ILBHDFODPJI)
		{
			DOOKDDOEPED.GPHNFJHIPEF();
			if (!FAHENGJHJIO.OBBAHOMKLNP)
			{
				FAHENGJHJIO.LBICNHFEIDA?.Invoke();
			}
			else
			{
				DOOKDDOEPED.OBBAHOMKLNP();
			}
		}

		protected override void FAGHHFMMNLH(EADPKFEFBII NEJFMIMMPOM)
		{
			FAHENGJHJIO = NEJFMIMMPOM as MAHKIOMPIEF;
			DOOKDDOEPED.BNJMLIGGIBH.KJKHOEOBEPE(JLDANEKNAAH: true);
			DOOKDDOEPED.ACFCCFNFLIA.KJKHOEOBEPE(FAHENGJHJIO.DAEMJHOIEDL);
			DOOKDDOEPED.MDFOHMLJCIC.KJKHOEOBEPE(FAHENGJHJIO.DAEMJHOIEDL);
			DOOKDDOEPED.KFCFKHFOILI.KJKHOEOBEPE(!FAHENGJHJIO.DAEMJHOIEDL);
			MHCKECCEIAH.DCCGIKDBLPO(DOOKDDOEPED.FEMLMBNDBHM).onClick = GHGJFDPBKHF;
			MHCKECCEIAH.DCCGIKDBLPO(DOOKDDOEPED.GDAFPBPJKPG).onClick = JDCDBANLCCB;
			MHCKECCEIAH.DCCGIKDBLPO(DOOKDDOEPED.JBFMOOFOICK).onClick = JDCDBANLCCB;
		}
	}

	public enum HOIONKOFAIM
	{
		Normal,
		Party
	}

	public interface EADPKFEFBII
	{
		HOIONKOFAIM BFNMHCFDELN { get; }

		bool OBBAHOMKLNP { get; }
	}

	private abstract class HJDCKFGGDDA
	{
		protected EODAHAMPHHK DOOKDDOEPED;

		public void LPGHBBNLIFA(EODAHAMPHHK DOOKDDOEPED, EADPKFEFBII NEJFMIMMPOM)
		{
			this.DOOKDDOEPED = DOOKDDOEPED;
			FAGHHFMMNLH(NEJFMIMMPOM);
		}

		public abstract void FALCDMCOLAO();

		protected abstract void FAGHHFMMNLH(EADPKFEFBII NEJFMIMMPOM);

		protected HJDCKFGGDDA()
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

	private static class IOOLIHBIOHM
	{
		public static HJDCKFGGDDA AGNJJNCMIHB(EADPKFEFBII NEJFMIMMPOM)
		{
			if (NEJFMIMMPOM == null)
			{
				return null;
			}
			HOIONKOFAIM hOIONKOFAIM = NEJFMIMMPOM.BFNMHCFDELN;
			if (hOIONKOFAIM == HOIONKOFAIM.Party)
			{
				return new DFPBBOHKDAP();
			}
			LoggerHelper.Error($"未实现的状态类型: {NEJFMIMMPOM.BFNMHCFDELN}");
			return null;
		}
	}

	private static readonly int GHBCIDHNBFE = Animator.StringToHash("Bool");

	private bool NBHCHDAONEA;

	private Texture2D OBODDBICKKF;

	private HJDCKFGGDDA PDDEHMKMKMJ;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Button GDAFPBPJKPG;

	private GFButton JBFMOOFOICK;

	private RawImage NAGLGLCPFOC;

	private RectTransform KIMNNDEBHCG;

	private RawImage OEKGIELDPLE;

	private RectTransform JHHGDMJHFJJ;

	private RectTransform MDHNGMOECPC;

	private GFButton HHKGDFNHPJK;

	private Animator NMMDCMCHMFG;

	private Button FEMLMBNDBHM;

	private Text BGLBMGGCKOP;

	private Text JDOJHOEONOD;

	private RectTransform ACFCCFNFLIA;

	private RectTransform BNJMLIGGIBH;

	private RectTransform MDFOHMLJCIC;

	private RectTransform KFCFKHFOILI;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		JBFMOOFOICK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Close_1");
		NAGLGLCPFOC = EBPOFLJGDIC.GMBACJEEACH<RawImage>("mImg_Photo");
		KIMNNDEBHCG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_FullPhoto");
		OEKGIELDPLE = EBPOFLJGDIC.GMBACJEEACH<RawImage>("mImg_FullPhoto");
		JHHGDMJHFJJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Logo");
		MDHNGMOECPC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_FullLogo");
		HHKGDFNHPJK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LogoSwitch");
		NMMDCMCHMFG = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_LogoSwitch");
		FEMLMBNDBHM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Save");
		BGLBMGGCKOP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LogoId");
		JDOJHOEONOD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_FullLogoId");
		ACFCCFNFLIA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ActionRoot");
		BNJMLIGGIBH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MissionTip");
		MDFOHMLJCIC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MissionSuccess");
		KFCFKHFOILI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MissionFailed");
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(JBFMOOFOICK).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(FEMLMBNDBHM).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(HHKGDFNHPJK).onClick = null;
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(JBFMOOFOICK).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(FEMLMBNDBHM).onClick = GHGJFDPBKHF;
		MHCKECCEIAH.DCCGIKDBLPO(HHKGDFNHPJK).onClick = ODNNGJFAAGE;
	}

	private void GHGJFDPBKHF(GameObject ILBHDFODPJI)
	{
		if (PMOIENENINJ())
		{
			OBBAHOMKLNP();
		}
	}

	private void NAKIGCINPPM()
	{
		NMMDCMCHMFG.SetBool(GHBCIDHNBFE, NBHCHDAONEA);
		JHHGDMJHFJJ.KJKHOEOBEPE(NBHCHDAONEA);
		MDHNGMOECPC.KJKHOEOBEPE(NBHCHDAONEA);
	}

	private bool PMOIENENINJ()
	{
		if (Singleton<MCNEIJBDNHP>.Instance.NKKPCGDPDJE() >= LKPKEOCIFAI.LLAIJLKNGLN.OJHPNGANHCJ)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(802628));
			return false;
		}
		KIMNNDEBHCG.KJKHOEOBEPE(JLDANEKNAAH: true);
		Texture2D texture2D = JFBAPNDCKDN.FMGMCEJGNEJ(KIMNNDEBHCG);
		KIMNNDEBHCG.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (Singleton<MCNEIJBDNHP>.Instance.PMOIENENINJ(texture2D, out var FKJAIBBLNCA, out var _, out var _, out var _))
		{
			Singleton<GCHHAENGHKG>.Instance.EHJLNNLKPDB(HOMJKCMHFCE.OEFJKLGKDEC(802627, FKJAIBBLNCA), GLHBGBMADKM: true);
		}
		UnityEngine.Object.Destroy(texture2D);
		COHEKJIAPEH.IPPFHEJKMPC = true;
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.LobbyPhotoLog, null, null);
		return true;
	}

	public EODAHAMPHHK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	private void GPHNFJHIPEF()
	{
		COHEKJIAPEH.IPPFHEJKMPC = false;
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.LobbyPhotoLog, null, null);
	}

	protected override void FALCDMCOLAO()
	{
		PDDEHMKMKMJ?.FALCDMCOLAO();
		PDDEHMKMKMJ = null;
		GIJKHKOKNJF();
		UnityEngine.Object.Destroy(OBODDBICKKF);
		base.FALCDMCOLAO();
	}

	private void JDCDBANLCCB(GameObject ILBHDFODPJI)
	{
		GPHNFJHIPEF();
		OBBAHOMKLNP();
	}

	private void ODNNGJFAAGE(GameObject ILBHDFODPJI)
	{
		NBHCHDAONEA = !NBHCHDAONEA;
		NAKIGCINPPM();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		if (MMCIMBBDCPD.CEGOMBCLFEM is JJBMDAJKBNP jJBMDAJKBNP)
		{
			OBODDBICKKF = jJBMDAJKBNP.OBODDBICKKF;
			if (jJBMDAJKBNP.DCNCKLOKFJM != null)
			{
				PDDEHMKMKMJ = IOOLIHBIOHM.AGNJJNCMIHB(jJBMDAJKBNP.DCNCKLOKFJM);
				PDDEHMKMKMJ?.LPGHBBNLIFA(this, jJBMDAJKBNP.DCNCKLOKFJM);
			}
		}
		NAGLGLCPFOC.texture = OBODDBICKKF;
		OEKGIELDPLE.texture = OBODDBICKKF;
		Text bGLBMGGCKOP = BGLBMGGCKOP;
		string text = (JDOJHOEONOD.text = HOMJKCMHFCE.OEFJKLGKDEC(802638, Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK));
		bGLBMGGCKOP.text = text;
		NAKIGCINPPM();
	}
}
