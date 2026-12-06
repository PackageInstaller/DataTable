using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JEBKCPIHGCH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class CBOEJFIKPGM
	{
		public int toIndex;

		public JEBKCPIHGCH _003C_003E4__this;

		public CBOEJFIKPGM()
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

		internal void JGDFIMAAGEP(object o)
		{
			_003C_003E4__this.POHNGPLMCKG.CHMBEHKCGJE(toIndex);
		}
	}

	private GCACOPNKDPP EBJHHMABCEE;

	private MOHDKPICDFM NDHJKKBHEHD;

	private List<uint> OFDBJKLGHFC = new List<uint>();

	private int OCHHKJBMCHD;

	private PJAGBMJKEME IEHJGDFOIFB;

	private NKGGOFPEMDB JNLOOGNLJPE;

	private List<IOICAMMBJGL> CFJKFPOAMFH = new List<IOICAMMBJGL>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button EBKJPOHGDOK;

	private Button MAMDEAANJID;

	private Text ALECGJNLLNK;

	private SuperChatScrollerController POHNGPLMCKG;

	private Text MDPHBEDHNFI;

	private Image IIFOGNJODMD;

	private Text DCLHIBHKHKB;

	private RectTransform JKOHDPMFACP;

	private ScrollListChild CDLHNDDHGMK;

	private RectTransform BPHFDKHMCAP;

	private RectTransform OLMGKEKHMNK;

	private Animator KNLOEPNJDIK;

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		(OIAPNLFMIFI.DMLAAAJAFLL as FJPHCKPFODG).PKBKGFGNFBL(OFDBJKLGHFC.get_Item(JFDBEBMJNEE), IEHJGDFOIFB);
	}

	private bool KGGBNGEGEJE()
	{
		return true;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		EBKJPOHGDOK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BGClose");
		MAMDEAANJID = EBPOFLJGDIC.GMBACJEEACH<Button>("mTrans_GrpClose");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		POHNGPLMCKG = EBPOFLJGDIC.GMBACJEEACH<SuperChatScrollerController>("mSuperChatScrollerController_List");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		IIFOGNJODMD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SkillIcon");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		JKOHDPMFACP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Arrow");
		CDLHNDDHGMK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_DotList");
		BPHFDKHMCAP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgDot");
		OLMGKEKHMNK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Power");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public JEBKCPIHGCH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		NDHJKKBHEHD = BLBAOLKJKLI.CEGOMBCLFEM as MOHDKPICDFM;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(EBKJPOHGDOK).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MAMDEAANJID).onClick = ELNDJNFKFON;
		POHNGPLMCKG.FNDPOPNPFMI = GKLOCCJHCMN;
		POHNGPLMCKG.PLPAJEHLGFB = LONFKADMIAH;
		OCHHKJBMCHD = 0;
		JNLOOGNLJPE = new NKGGOFPEMDB(JKOHDPMFACP, JKOHDPMFACP);
		JNLOOGNLJPE.FEJIFPHPEGM(BGAGMMEAHNB);
		JNLOOGNLJPE.EINGKOKPMLD(KGGBNGEGEJE);
		JNLOOGNLJPE.COLOPNEGPOD(JIIKJDCLNMG);
		JNLOOGNLJPE.OCLLDACDFED(ODPPNOFPPMB);
		BPHFDKHMCAP.KJKHOEOBEPE(JLDANEKNAAH: false);
		for (int i = 0; i < NDHJKKBHEHD.EFNNPEABAGO.Count; i++)
		{
			if (i >= CFJKFPOAMFH.Count)
			{
				IOICAMMBJGL item = new IOICAMMBJGL(CDLHNDDHGMK.GHHMGPGKEBD());
				CFJKFPOAMFH.Add(item);
			}
			CFJKFPOAMFH.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: true);
			CFJKFPOAMFH.get_Item(i).MEFAHDKAHJM(IDJOLHPECMD: false);
		}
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

	private void GKLOCCJHCMN(LoopListViewItem2ForChat BPNAMLNEDMJ)
	{
		FJPHCKPFODG iMBDBDFDNLH = new FJPHCKPFODG(BPNAMLNEDMJ.transform);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void BGAGMMEAHNB()
	{
		if (OCHHKJBMCHD <= 0)
		{
			OCHHKJBMCHD = NDHJKKBHEHD.EFNNPEABAGO.Count - 1;
		}
		else
		{
			OCHHKJBMCHD--;
		}
		IEHJGDFOIFB = NDHJKKBHEHD.EFNNPEABAGO.get_Item(OCHHKJBMCHD);
		IPPHGLHMOEI();
		KNLOEPNJDIK.SetTrigger("Preview");
	}

	private void IPPHGLHMOEI()
	{
		if (IEHJGDFOIFB == null)
		{
			LoggerHelper.Error("参数为空，请检查");
			return;
		}
		for (int i = 0; i < CFJKFPOAMFH.Count; i++)
		{
			CFJKFPOAMFH.get_Item(i).MEFAHDKAHJM(i == OCHHKJBMCHD);
		}
		JGBCBIELGPC dataById = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(IEHJGDFOIFB.HMLOCELPAKD);
		MDPHBEDHNFI.text = dataById.NKJEENJHGMG.EFBNCCHMFCE;
		ALECGJNLLNK.text = IEHJGDFOIFB.DGHCHNLHKLC.ToString();
		OLMGKEKHMNK.KJKHOEOBEPE(OCHHKJBMCHD == 0);
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.FGBNGJIAPDI.GetDataById(dataById.AALAACBPIGA)?.BJHIGAPDGBP;
		if (repeatedField != null)
		{
			CBOEJFIKPGM CS_0024_003C_003E8__locals5 = new CBOEJFIKPGM();
			CS_0024_003C_003E8__locals5._003C_003E4__this = this;
			OFDBJKLGHFC = ((IEnumerable<uint>)repeatedField).OrderBy((Func<uint, uint>)((uint o) =>
			{
				//IL_0003: Invalid comparison between Unknown and I4
				int num2 = 5;
				/*OpCode not supported: DebugBreak*/;
				if ((int)/*Error near IL_0005: Stack underflow*/ >= num2)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0007: Metadata token must be either a methoddef, memberref or methodspec*/;
			})).ToList();
			CS_0024_003C_003E8__locals5.toIndex = 0;
			for (int num = 0; num < OFDBJKLGHFC.Count; num++)
			{
				BGEEAGJOFJG dataById2 = LKPKEOCIFAI.DAEENJKOEEM.GetDataById(OFDBJKLGHFC.get_Item(num));
				if (dataById2.GMKDHNNCNDB == IEHJGDFOIFB.GONIKGJDNIG)
				{
					GCBPHKHPKBE dataById3 = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(dataById2.KLIKBGJAFLB);
					IIFOGNJODMD.sprite = APCFNMEIDEM.FJJMIHIFIEA(dataById3.HJANMMINPGN);
					DCLHIBHKHKB.text = dataById3.LOFOELMBDBM.EFBNCCHMFCE;
					CS_0024_003C_003E8__locals5.toIndex = num;
				}
			}
			POHNGPLMCKG.NDHGHLJMJKB = OFDBJKLGHFC.Count;
			POHNGPLMCKG.OOBMAFNFHCM();
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object o) =>
			{
				CS_0024_003C_003E8__locals5._003C_003E4__this.POHNGPLMCKG.CHMBEHKCGJE(CS_0024_003C_003E8__locals5.toIndex);
			});
		}
		JNLOOGNLJPE.MNEMIAPDEKD();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (NDHJKKBHEHD != null && NDHJKKBHEHD.EFNNPEABAGO.Count > 0)
		{
			IEHJGDFOIFB = NDHJKKBHEHD.EFNNPEABAGO.get_Item(OCHHKJBMCHD);
			IPPHGLHMOEI();
		}
	}

	private bool ODPPNOFPPMB()
	{
		return true;
	}

	private void JIIKJDCLNMG()
	{
		if (OCHHKJBMCHD >= NDHJKKBHEHD.EFNNPEABAGO.Count - 1)
		{
			OCHHKJBMCHD = 0;
		}
		else
		{
			OCHHKJBMCHD++;
		}
		IEHJGDFOIFB = NDHJKKBHEHD.EFNNPEABAGO.get_Item(OCHHKJBMCHD);
		IPPHGLHMOEI();
		KNLOEPNJDIK.SetTrigger("Next");
	}

	private void ELNDJNFKFON(GameObject PJIBLJBPEAO)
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
}
