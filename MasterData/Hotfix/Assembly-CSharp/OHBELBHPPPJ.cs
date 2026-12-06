using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OHBELBHPPPJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class OLBFCFLMHNI
	{
		public int PLNDEKDFFBJ;

		public List<uint> DGCMFJOIBPA;

		public OLBFCFLMHNI()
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

	private static readonly int POCODBPIKJM = Animator.StringToHash("Previous");

	private static readonly int MCHDLFOLIFB = Animator.StringToHash("Next");

	private CDEMELDJFOM FJAJIKGFAEC;

	private List<PAANJAKFGPN> DMGOLPOEOOI = new List<PAANJAKFGPN>();

	private int PLNDEKDFFBJ;

	private List<uint> DGCMFJOIBPA;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button EOEFCKDNDBN;

	private Text DCLHIBHKHKB;

	private Text JDHONFBEKIM;

	private Text JNIFLDMOINM;

	private Image GCLAMIDCKEG;

	private Text NLGMDBEMDCI;

	private Text MONHECGPJKC;

	private Slider EOKDKNJPAGL;

	private GFButton DBBKKHGINEH;

	private GFButton DCKPLANBEOG;

	private RectTransform JKOHDPMFACP;

	private SuperChatScrollerController JKEENLDLJPB;

	private Animator EJLEMHGCKJK;

	private Image EPKFAHEHLCM;

	private Image IDMFJKDIBBF;

	private void GLDGDNMAMKA(GameObject ILBHDFODPJI)
	{
		PLNDEKDFFBJ++;
		if (PLNDEKDFFBJ >= DGCMFJOIBPA.Count)
		{
			PLNDEKDFFBJ = 0;
		}
		EJLEMHGCKJK.SetTrigger(MCHDLFOLIFB);
		ANJDEGDPFDF(DGCMFJOIBPA.get_Item(PLNDEKDFFBJ));
	}

	private void ANJDEGDPFDF(uint HICPEGCMABM)
	{
		OHDGMEALJJP dataById = LKPKEOCIFAI.GBAKKJLPGPN.GetDataById(HICPEGCMABM);
		DCLHIBHKHKB.text = dataById.FKJKNOAMEEP.EFBNCCHMFCE;
		JNIFLDMOINM.text = dataById.MNEHPNNCKOD.EFBNCCHMFCE;
		FJAJIKGFAEC = Singleton<KILCFJOMFKF>.Instance.FJCPONBDKGP(HICPEGCMABM);
		JDHONFBEKIM.text = OKIDDACBIPG.LPLOLEKPNGK(FJAJIKGFAEC.CBLHHMLLKCE);
		GCLAMIDCKEG.sprite = dataById.JONHOBCGNJI();
		EPKFAHEHLCM.sprite = dataById.BOMINKOLAGD();
		IDMFJKDIBBF.sprite = dataById.LKAHOJIEBBB();
		NLGMDBEMDCI.text = HOMJKCMHFCE.OEFJKLGKDEC(826097, FJAJIKGFAEC.CBLHHMLLKCE);
		INMIEANCBOC dataById2 = LKPKEOCIFAI.IPNMHKGEHHO.GetDataById(HICPEGCMABM);
		DMGOLPOEOOI.Clear();
		for (int i = 0; i < dataById2.BJHIGAPDGBP.Count; i++)
		{
			PAANJAKFGPN dataById3 = LKPKEOCIFAI.HDONELDMGAF.GetDataById(dataById2.BJHIGAPDGBP[i]);
			if (dataById3.KIEOKGHMCDE != null && dataById3.KIEOKGHMCDE.OMLJOLDNBOE.Count > 0)
			{
				DMGOLPOEOOI.Add(dataById3);
			}
		}
		DMGOLPOEOOI.Sort((PAANJAKFGPN l, PAANJAKFGPN r) => l.LGJIOAFMIFH.CompareTo(r.LGJIOAFMIFH));
		JKEENLDLJPB.FHFAPLPACHG(DMGOLPOEOOI.Count);
		JKEENLDLJPB.OOBMAFNFHCM();
		JKEENLDLJPB.MIKPPGCBDMC();
		if (FJAJIKGFAEC.GMJOBBMGFDD != 0)
		{
			LKPKEOCIFAI.HDONELDMGAF.GetDataById(dataById2.BJHIGAPDGBP[(int)FJAJIKGFAEC.CBLHHMLLKCE]);
			EOKDKNJPAGL.value = (float)FJAJIKGFAEC.LDGIGHCJCIM / (float)FJAJIKGFAEC.GMJOBBMGFDD;
			MONHECGPJKC.text = HOMJKCMHFCE.OEFJKLGKDEC(826098, FJAJIKGFAEC.LDGIGHCJCIM, FJAJIKGFAEC.GMJOBBMGFDD);
			MONHECGPJKC.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			MONHECGPJKC.KJKHOEOBEPE(JLDANEKNAAH: false);
			EOKDKNJPAGL.value = 1f;
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level");
		JNIFLDMOINM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Description");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		NLGMDBEMDCI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LevelOnSlide");
		MONHECGPJKC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LevelUpExp");
		EOKDKNJPAGL = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlide_LevelUpExp");
		DBBKKHGINEH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LeftArrow");
		DCKPLANBEOG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_RightArrow");
		JKOHDPMFACP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Arrow");
		JKEENLDLJPB = EBPOFLJGDIC.GMBACJEEACH<SuperChatScrollerController>("mScroll_LevelInfo");
		EJLEMHGCKJK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_MerchantSwitch");
		EPKFAHEHLCM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_TextLogo");
		IDMFJKDIBBF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_BackgroundLogo");
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = MCLMDBMMILG;
		MHCKECCEIAH.DCCGIKDBLPO(DBBKKHGINEH).onClick = OLDDFHMAGFI;
		MHCKECCEIAH.DCCGIKDBLPO(DCKPLANBEOG).onClick = GLDGDNMAMKA;
		JKEENLDLJPB.FNDPOPNPFMI = CNAANNEACOC;
		JKEENLDLJPB.PLPAJEHLGFB = GLAIBADEPGI;
	}

	public OHBELBHPPPJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	private void OLDDFHMAGFI(GameObject ILBHDFODPJI)
	{
		PLNDEKDFFBJ--;
		if (PLNDEKDFFBJ < 0)
		{
			PLNDEKDFFBJ = DGCMFJOIBPA.Count - 1;
		}
		EJLEMHGCKJK.SetTrigger(POCODBPIKJM);
		ANJDEGDPFDF(DGCMFJOIBPA.get_Item(PLNDEKDFFBJ));
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		base.FALCDMCOLAO();
	}

	private void JDCDBANLCCB(GameObject ILBHDFODPJI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void CNAANNEACOC(LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		MAHIDDJCBKP iMBDBDFDNLH = new MAHIDDJCBKP(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.NBDMNNLCMBP = iMBDBDFDNLH;
	}

	private void MCLMDBMMILG(GameObject ILBHDFODPJI)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(DBBKKHGINEH).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(DCKPLANBEOG).onClick = null;
		JKEENLDLJPB.FNDPOPNPFMI = null;
		JKEENLDLJPB.PLPAJEHLGFB = null;
	}

	private void GLAIBADEPGI(int JFDBEBMJNEE, LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.NBDMNNLCMBP is MAHIDDJCBKP mAHIDDJCBKP)
		{
			PAANJAKFGPN pAANJAKFGPN = DMGOLPOEOOI.get_Item(JFDBEBMJNEE);
			mAHIDDJCBKP.PKBKGFGNFBL(pAANJAKFGPN);
			mAHIDDJCBKP.JNKNIEOFDCE(FJAJIKGFAEC.CBLHHMLLKCE >= pAANJAKFGPN.LGJIOAFMIFH);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		if (MMCIMBBDCPD.CEGOMBCLFEM is OLBFCFLMHNI oLBFCFLMHNI)
		{
			DGCMFJOIBPA = oLBFCFLMHNI.DGCMFJOIBPA;
			PLNDEKDFFBJ = oLBFCFLMHNI.PLNDEKDFFBJ;
			JKOHDPMFACP.KJKHOEOBEPE(DGCMFJOIBPA.Count > 1);
			ANJDEGDPFDF(DGCMFJOIBPA.get_Item(PLNDEKDFFBJ));
		}
	}
}
