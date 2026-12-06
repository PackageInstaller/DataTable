using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FPHIBFOFFFH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class MGMOAIGJEJK
	{
		public Action<string> NJJGBKBEEOJ;

		public uint AEKPKNMDGKC;

		public MGMOAIGJEJK()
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

	public class BHBHNHLDNIC
	{
		public int IHCHOJFOAAJ;

		public string LOFOELMBDBM;

		public string DJOJONLPDIG;

		public string HJANMMINPGN;

		public OIJFLKHENML OEDJAIAEONJ;

		public bool OLNJLCGMCGL;

		public int HDJGHIGNODI;

		public string JEOKMDDJOLH;

		public int HDLBLNMJEIF;

		public string HCOOIDAADAF;

		public string LMPKNNDBFFF;

		public int JFDBEBMJNEE;

		public BHBHNHLDNIC()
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
	private sealed class JJIEGBMJGFA
	{
		public FPHIBFOFFFH _003C_003E4__this;

		public BNNAOAFAJNL item;

		internal void ABFEGJCACLH(GameObject o)
		{
			_003C_003E4__this.LDGGLKMDPDJ(item);
		}

		public JJIEGBMJGFA()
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

	private Action<string> OHGNMLCHPAA;

	private uint AEKPKNMDGKC;

	private List<BHBHNHLDNIC> GALEGAHKOHE = new List<BHBHNHLDNIC>();

	private BHBHNHLDNIC KBBLPOAOGBB;

	private BHBHNHLDNIC MBOCCMFNNAL;

	private int EFGBPJPOMLI = -1;

	private LuaBindingNew EBPOFLJGDIC;

	private Button EKLHLCICAGO;

	private Button GDAFPBPJKPG;

	private Button DCIBENLFOJL;

	private RectTransform BCIOLGAPDEI;

	private Image OAAENOOPAMI;

	private Text FGDDOMHAFJN;

	private Text ODKJLBBEBMC;

	private RectTransform FCBJHGMNFNN;

	private RectTransform IIOJHCBMEDD;

	private RectTransform DLKGNKNFGEA;

	private ScrollListChild KOKFHAABAGN;

	private Image MNBBBILNDFM;

	private Text AEAEMNGPIFA;

	private RectTransform AFBFNKMBHCI;

	private Text HDLPCNLFAGL;

	private RectTransform OHAIHHHMKEA;

	private Button MFOACPGPPMN;

	private RectTransform HFGHFMJGDEH;

	private SuperChatScrollerController NPFJCNFNOAB;

	public void DDCBOIPDLOH()
	{
		if (MBOCCMFNNAL != null)
		{
			FGDDOMHAFJN.text = MBOCCMFNNAL.LOFOELMBDBM;
			if (MBOCCMFNNAL.OLNJLCGMCGL)
			{
				HDLPCNLFAGL.text = MBOCCMFNNAL.HCOOIDAADAF;
			}
			else
			{
				AEAEMNGPIFA.text = HOMJKCMHFCE.OEFJKLGKDEC(82003) + "\n" + MBOCCMFNNAL.LMPKNNDBFFF;
				HDLPCNLFAGL.text = MBOCCMFNNAL.OEDJAIAEONJ.HPIFBBHAPHL.EFBNCCHMFCE;
			}
			if (MBOCCMFNNAL.IHCHOJFOAAJ == LKPKEOCIFAI.HJEOEEHIBHG.OOMHDIEOHEA)
			{
				FGDDOMHAFJN.text = MBOCCMFNNAL.DJOJONLPDIG;
				AEAEMNGPIFA.gameObject.SetActive(value: false);
				FGDDOMHAFJN.gameObject.SetActive(value: true);
				HDLPCNLFAGL.gameObject.SetActive(value: false);
				AFBFNKMBHCI.gameObject.SetActive(value: false);
				OHAIHHHMKEA.gameObject.SetActive(value: true);
			}
			else
			{
				OAAENOOPAMI.sprite = APCFNMEIDEM.IDCLFCHCJHK("Item", MBOCCMFNNAL.HJANMMINPGN);
				AEAEMNGPIFA.gameObject.SetActive(!MBOCCMFNNAL.OLNJLCGMCGL);
				FGDDOMHAFJN.gameObject.SetActive(value: true);
				HDLPCNLFAGL.gameObject.SetActive(value: true);
				AFBFNKMBHCI.gameObject.SetActive(value: true);
				OHAIHHHMKEA.gameObject.SetActive(value: false);
			}
			IIOJHCBMEDD.gameObject.SetActive(MBOCCMFNNAL.IHCHOJFOAAJ == KBBLPOAOGBB.IHCHOJFOAAJ);
			DLKGNKNFGEA.gameObject.SetActive(MBOCCMFNNAL.IHCHOJFOAAJ != KBBLPOAOGBB.IHCHOJFOAAJ && MBOCCMFNNAL.OLNJLCGMCGL && MBOCCMFNNAL.HDJGHIGNODI == 0);
			MFOACPGPPMN.gameObject.SetActive(MBOCCMFNNAL.IHCHOJFOAAJ != KBBLPOAOGBB.IHCHOJFOAAJ && MBOCCMFNNAL.OLNJLCGMCGL && MBOCCMFNNAL.HDJGHIGNODI != 0);
			FCBJHGMNFNN.gameObject.EJIOKCJNFOL(MBOCCMFNNAL.IHCHOJFOAAJ != KBBLPOAOGBB.IHCHOJFOAAJ && !MBOCCMFNNAL.OLNJLCGMCGL);
		}
	}

	private void GNIFFODEJIG(LoopListViewItem2ForChat BPNAMLNEDMJ)
	{
		BNNAOAFAJNL iMBDBDFDNLH = new BNNAOAFAJNL(BPNAMLNEDMJ.transform);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MGMOAIGJEJK mGMOAIGJEJK = MMCIMBBDCPD.CEGOMBCLFEM as MGMOAIGJEJK;
		OHGNMLCHPAA = mGMOAIGJEJK.NJJGBKBEEOJ;
		AEKPKNMDGKC = mGMOAIGJEJK.AEKPKNMDGKC;
		GALEGAHKOHE = IHOPLCBEHGB();
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO.gameObject).onClick = EEPAMAJIIPI;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG.gameObject).onClick = GPPHFCCOBHM;
		MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL.gameObject).onClick = GPPHFCCOBHM;
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN.gameObject).onClick = LAOHAIGECEA;
		HFGHFMJGDEH.anchoredPosition = new Vector2(HFGHFMJGDEH.anchoredPosition.x, 0f);
		NPFJCNFNOAB.FNDPOPNPFMI = GNIFFODEJIG;
		NPFJCNFNOAB.PLPAJEHLGFB = PLPAJEHLGFB;
		DOPDLIAHOOA();
		Singleton<MessageSystemEx>.Instance.AddListener(2020u, PHLDJPJEFPJ);
	}

	private void PLPAJEHLGFB(int AJHOHMNKFJH, LoopListViewItem2ForChat MHKAFCPGLBK)
	{
		JJIEGBMJGFA CS_0024_003C_003E8__locals24 = new JJIEGBMJGFA();
		CS_0024_003C_003E8__locals24._003C_003E4__this = this;
		CS_0024_003C_003E8__locals24.item = MHKAFCPGLBK.DMLAAAJAFLL as BNNAOAFAJNL;
		if (AJHOHMNKFJH >= GALEGAHKOHE.Count || AJHOHMNKFJH < 0)
		{
			LoggerHelper.Error($"{AJHOHMNKFJH}下标异常！当前的medalDataList长度为{GALEGAHKOHE.Count}");
			return;
		}
		CS_0024_003C_003E8__locals24.item.DMLAAAJAFLL = GALEGAHKOHE.get_Item(AJHOHMNKFJH);
		CS_0024_003C_003E8__locals24.item.PKBKGFGNFBL(GALEGAHKOHE.get_Item(AJHOHMNKFJH).HJANMMINPGN, AJHOHMNKFJH);
		CS_0024_003C_003E8__locals24.item.OKDGDDLGOAH(GALEGAHKOHE.get_Item(AJHOHMNKFJH).OLNJLCGMCGL);
		CS_0024_003C_003E8__locals24.item.LIECKMJFODD(CS_0024_003C_003E8__locals24.item.DMLAAAJAFLL.IHCHOJFOAAJ != LKPKEOCIFAI.HJEOEEHIBHG.OOMHDIEOHEA && Singleton<BJMKLHLNMJL>.Instance.AILEGKEGMIP(36u, CS_0024_003C_003E8__locals24.item.DMLAAAJAFLL.OEDJAIAEONJ.IHCHOJFOAAJ));
		CS_0024_003C_003E8__locals24.item.BMCMCIJOKPP(GALEGAHKOHE.get_Item(AJHOHMNKFJH).IHCHOJFOAAJ == AEKPKNMDGKC);
		if (GALEGAHKOHE.get_Item(AJHOHMNKFJH).IHCHOJFOAAJ == LKPKEOCIFAI.HJEOEEHIBHG.OOMHDIEOHEA)
		{
			CS_0024_003C_003E8__locals24.item.OHAIHHHMKEA.KJKHOEOBEPE(JLDANEKNAAH: true);
			CS_0024_003C_003E8__locals24.item.ENDPNGAIIKP.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			CS_0024_003C_003E8__locals24.item.OHAIHHHMKEA.KJKHOEOBEPE(JLDANEKNAAH: false);
			CS_0024_003C_003E8__locals24.item.ENDPNGAIIKP.KJKHOEOBEPE(JLDANEKNAAH: true);
			CS_0024_003C_003E8__locals24.item.DCLHIBHKHKB.text = GALEGAHKOHE.get_Item(AJHOHMNKFJH).OEDJAIAEONJ.LOFOELMBDBM.EFBNCCHMFCE;
			if (GALEGAHKOHE.get_Item(AJHOHMNKFJH).OLNJLCGMCGL)
			{
				if (!string.IsNullOrEmpty(GALEGAHKOHE.get_Item(AJHOHMNKFJH).JEOKMDDJOLH))
				{
					CS_0024_003C_003E8__locals24.item.EGGFMCMCMOK.KJKHOEOBEPE(JLDANEKNAAH: true);
					CS_0024_003C_003E8__locals24.item.EGGFMCMCMOK.text = GALEGAHKOHE.get_Item(AJHOHMNKFJH).JEOKMDDJOLH;
				}
				else
				{
					CS_0024_003C_003E8__locals24.item.EGGFMCMCMOK.KJKHOEOBEPE(JLDANEKNAAH: false);
				}
				CS_0024_003C_003E8__locals24.item.EGGFMCMCMOK.text = string.Format(GALEGAHKOHE.get_Item(AJHOHMNKFJH).DJOJONLPDIG, Singleton<BKOLMKMKCJA>.Instance.IBHMCIPOBGC(DHBLIJOFKJI.CounterSystemIdcard, (uint)GALEGAHKOHE.get_Item(AJHOHMNKFJH).IHCHOJFOAAJ));
			}
			else
			{
				CS_0024_003C_003E8__locals24.item.EGGFMCMCMOK.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		CS_0024_003C_003E8__locals24.item.GEDGCPJHPGL.interactable = MBOCCMFNNAL != CS_0024_003C_003E8__locals24.item.DMLAAAJAFLL;
		if (EFGBPJPOMLI == AJHOHMNKFJH && MBOCCMFNNAL != null)
		{
			DDCBOIPDLOH();
		}
		MHCKECCEIAH.DCCGIKDBLPO(CS_0024_003C_003E8__locals24.item.GEDGCPJHPGL.gameObject).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals24._003C_003E4__this.LDGGLKMDPDJ(CS_0024_003C_003E8__locals24.item);
		};
	}

	private void LAOHAIGECEA(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(MBOCCMFNNAL.HDJGHIGNODI);
	}

	private void GPPHFCCOBHM(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UICommonMedalModifyPanel);
	}

	private void EEPAMAJIIPI(GameObject PJIBLJBPEAO)
	{
		if (OHGNMLCHPAA != null && MBOCCMFNNAL != null)
		{
			OHGNMLCHPAA(MBOCCMFNNAL.IHCHOJFOAAJ.ToString());
		}
	}

	[CompilerGenerated]
	private int CCMLMIBAOLE(BHBHNHLDNIC ACCGGGPIHAM, BHBHNHLDNIC FMDHHEJLPML)
	{
		if (ACCGGGPIHAM.HDLBLNMJEIF == 9999 && FMDHHEJLPML.HDLBLNMJEIF != 9999)
		{
			return -1;
		}
		if (ACCGGGPIHAM.HDLBLNMJEIF != 9999 && FMDHHEJLPML.HDLBLNMJEIF == 9999)
		{
			return 1;
		}
		if (ACCGGGPIHAM.IHCHOJFOAAJ == AEKPKNMDGKC && FMDHHEJLPML.IHCHOJFOAAJ != AEKPKNMDGKC)
		{
			return -1;
		}
		if (ACCGGGPIHAM.IHCHOJFOAAJ != AEKPKNMDGKC && FMDHHEJLPML.IHCHOJFOAAJ == AEKPKNMDGKC)
		{
			return 1;
		}
		if (Singleton<BJMKLHLNMJL>.Instance.AILEGKEGMIP(36u, ACCGGGPIHAM.OEDJAIAEONJ.IHCHOJFOAAJ) && !Singleton<BJMKLHLNMJL>.Instance.AILEGKEGMIP(36u, FMDHHEJLPML.OEDJAIAEONJ.IHCHOJFOAAJ))
		{
			return -1;
		}
		if (!Singleton<BJMKLHLNMJL>.Instance.AILEGKEGMIP(36u, ACCGGGPIHAM.OEDJAIAEONJ.IHCHOJFOAAJ) && Singleton<BJMKLHLNMJL>.Instance.AILEGKEGMIP(36u, FMDHHEJLPML.OEDJAIAEONJ.IHCHOJFOAAJ))
		{
			return 1;
		}
		if (!ACCGGGPIHAM.OLNJLCGMCGL && FMDHHEJLPML.OLNJLCGMCGL)
		{
			return -1;
		}
		if (ACCGGGPIHAM.OLNJLCGMCGL && !FMDHHEJLPML.OLNJLCGMCGL)
		{
			return 1;
		}
		return -ACCGGGPIHAM.HDLBLNMJEIF.CompareTo(FMDHHEJLPML.HDLBLNMJEIF);
	}

	public void DOPDLIAHOOA()
	{
		NPFJCNFNOAB.NDHGHLJMJKB = GALEGAHKOHE.Count;
		NPFJCNFNOAB.OOBMAFNFHCM();
	}

	public FPHIBFOFFFH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DCIBENLFOJL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_CloseBg");
		BCIOLGAPDEI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MedalList");
		OAAENOOPAMI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_DisplayMedal");
		FGDDOMHAFJN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MedalName");
		ODKJLBBEBMC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_MedalDesc");
		FCBJHGMNFNN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Replace");
		IIOJHCBMEDD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Equipped");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		KOKFHAABAGN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollList_Badge");
		MNBBBILNDFM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Badge");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		AFBFNKMBHCI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BadgeIcon");
		HDLPCNLFAGL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Process");
		OHAIHHHMKEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_No");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		NPFJCNFNOAB = EBPOFLJGDIC.GMBACJEEACH<SuperChatScrollerController>("mSuper_LeftList");
	}

	public void LDGGLKMDPDJ(BNNAOAFAJNL OIAPNLFMIFI)
	{
		if (MBOCCMFNNAL != null)
		{
			EFGBPJPOMLI = MBOCCMFNNAL.JFDBEBMJNEE;
		}
		MBOCCMFNNAL = OIAPNLFMIFI.DMLAAAJAFLL;
		if (EFGBPJPOMLI != -1)
		{
			NPFJCNFNOAB.GDHKJHHKLAN(EFGBPJPOMLI);
		}
		NPFJCNFNOAB.GDHKJHHKLAN(MBOCCMFNNAL.JFDBEBMJNEE);
		if (Singleton<BJMKLHLNMJL>.Instance.AILEGKEGMIP(36u, OIAPNLFMIFI.DMLAAAJAFLL.OEDJAIAEONJ.IHCHOJFOAAJ))
		{
			Singleton<BJMKLHLNMJL>.Instance.KMNODLGBOFE(36u, OIAPNLFMIFI.DMLAAAJAFLL.OEDJAIAEONJ.IHCHOJFOAAJ);
			OIAPNLFMIFI.LIECKMJFODD(Singleton<BJMKLHLNMJL>.Instance.AILEGKEGMIP(36u, OIAPNLFMIFI.DMLAAAJAFLL.OEDJAIAEONJ.IHCHOJFOAAJ));
			Singleton<MessageSystemEx>.Instance.SendMessage(1150u, null);
		}
		DDCBOIPDLOH();
	}

	public void GPFNCJKAHGL(int JFDBEBMJNEE)
	{
		MBOCCMFNNAL = GALEGAHKOHE.get_Item(JFDBEBMJNEE);
		EFGBPJPOMLI = JFDBEBMJNEE;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (MBOCCMFNNAL == null)
		{
			GPFNCJKAHGL(KBBLPOAOGBB.JFDBEBMJNEE);
			NPFJCNFNOAB.CHMBEHKCGJE(0, 0f);
			HFGHFMJGDEH.anchoredPosition = new Vector2(HFGHFMJGDEH.anchoredPosition.x, 0f);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		GALEGAHKOHE.Clear();
		MBOCCMFNNAL = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(2020u, PHLDJPJEFPJ);
	}

	public List<BHBHNHLDNIC> IHOPLCBEHGB()
	{
		List<BHBHNHLDNIC> list = new List<BHBHNHLDNIC>();
		List<AOIKLDHDCKF> list2 = LKPKEOCIFAI.DCJPLGCDMPG.GetList();
		for (int i = 0; i < list2.Count; i++)
		{
			bool flag = HOMJKCMHFCE.LCKCNCHCODK(list2.get_Item(i).BJHIGAPDGBP, HOMJKCMHFCE.AMIMOHLAOML.IdcardMedal);
			if (list2.get_Item(i).DJKLINDEHIN == 0 || !flag)
			{
				continue;
			}
			BHBHNHLDNIC bHBHNHLDNIC = new BHBHNHLDNIC();
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(list2.get_Item(i).IHCHOJFOAAJ);
			if (dataById == null)
			{
				continue;
			}
			bHBHNHLDNIC.IHCHOJFOAAJ = (int)list2.get_Item(i).IHCHOJFOAAJ;
			bHBHNHLDNIC.LOFOELMBDBM = list2.get_Item(i).LOFOELMBDBM.EFBNCCHMFCE;
			bHBHNHLDNIC.DJOJONLPDIG = list2.get_Item(i).DJOJONLPDIG.EFBNCCHMFCE;
			bHBHNHLDNIC.HJANMMINPGN = list2.get_Item(i).HJANMMINPGN;
			bHBHNHLDNIC.OEDJAIAEONJ = dataById;
			bHBHNHLDNIC.OLNJLCGMCGL = !Singleton<BJMKLHLNMJL>.Instance.BPFNCFLNLLC(list2.get_Item(i).IHCHOJFOAAJ);
			bHBHNHLDNIC.HDJGHIGNODI = (int)list2.get_Item(i).HJKPCMBFLKK;
			bHBHNHLDNIC.JEOKMDDJOLH = list2.get_Item(i).EFGBCBBAMGO.EFBNCCHMFCE;
			bHBHNHLDNIC.HDLBLNMJEIF = (int)list2.get_Item(i).HDLBLNMJEIF;
			if (bHBHNHLDNIC.IHCHOJFOAAJ == AEKPKNMDGKC)
			{
				KBBLPOAOGBB = bHBHNHLDNIC;
			}
			if (bHBHNHLDNIC.OLNJLCGMCGL)
			{
				if (list2.get_Item(i).DJOJONLPDIG.EFBNCCHMFCE.Contains("{0}"))
				{
					bHBHNHLDNIC.HCOOIDAADAF = string.Format(list2.get_Item(i).DJOJONLPDIG.EFBNCCHMFCE, Singleton<BKOLMKMKCJA>.Instance.IBHMCIPOBGC(DHBLIJOFKJI.CounterSystemIdcard, list2.get_Item(i).IHCHOJFOAAJ));
				}
				else
				{
					bHBHNHLDNIC.HCOOIDAADAF = list2.get_Item(i).DJOJONLPDIG.EFBNCCHMFCE;
				}
			}
			else
			{
				bHBHNHLDNIC.LMPKNNDBFFF = Singleton<BJMKLHLNMJL>.Instance.OEMPMNICPDL(36u, (uint)bHBHNHLDNIC.IHCHOJFOAAJ);
			}
			list.Add(bHBHNHLDNIC);
		}
		list.Sort((BHBHNHLDNIC ACCGGGPIHAM, BHBHNHLDNIC FMDHHEJLPML) =>
		{
			if (ACCGGGPIHAM.HDLBLNMJEIF == 9999 && FMDHHEJLPML.HDLBLNMJEIF != 9999)
			{
				return -1;
			}
			if (ACCGGGPIHAM.HDLBLNMJEIF != 9999 && FMDHHEJLPML.HDLBLNMJEIF == 9999)
			{
				return 1;
			}
			if (ACCGGGPIHAM.IHCHOJFOAAJ == AEKPKNMDGKC && FMDHHEJLPML.IHCHOJFOAAJ != AEKPKNMDGKC)
			{
				return -1;
			}
			if (ACCGGGPIHAM.IHCHOJFOAAJ != AEKPKNMDGKC && FMDHHEJLPML.IHCHOJFOAAJ == AEKPKNMDGKC)
			{
				return 1;
			}
			if (Singleton<BJMKLHLNMJL>.Instance.AILEGKEGMIP(36u, ACCGGGPIHAM.OEDJAIAEONJ.IHCHOJFOAAJ) && !Singleton<BJMKLHLNMJL>.Instance.AILEGKEGMIP(36u, FMDHHEJLPML.OEDJAIAEONJ.IHCHOJFOAAJ))
			{
				return -1;
			}
			if (!Singleton<BJMKLHLNMJL>.Instance.AILEGKEGMIP(36u, ACCGGGPIHAM.OEDJAIAEONJ.IHCHOJFOAAJ) && Singleton<BJMKLHLNMJL>.Instance.AILEGKEGMIP(36u, FMDHHEJLPML.OEDJAIAEONJ.IHCHOJFOAAJ))
			{
				return 1;
			}
			if (!ACCGGGPIHAM.OLNJLCGMCGL && FMDHHEJLPML.OLNJLCGMCGL)
			{
				return -1;
			}
			return (ACCGGGPIHAM.OLNJLCGMCGL && !FMDHHEJLPML.OLNJLCGMCGL) ? 1 : (-ACCGGGPIHAM.HDLBLNMJEIF.CompareTo(FMDHHEJLPML.HDLBLNMJEIF));
		});
		for (int num = 0; num < list.Count; num++)
		{
			list.get_Item(num).JFDBEBMJNEE = num;
		}
		return list;
	}

	public void PHLDJPJEFPJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		AEKPKNMDGKC = Singleton<AccountNetCmdHandler>.Instance.EPNDKOLOEAJ().CKENMDODMMH;
		NPFJCNFNOAB.GDHKJHHKLAN(KBBLPOAOGBB.JFDBEBMJNEE);
		for (int i = 0; i < GALEGAHKOHE.Count; i++)
		{
			if (GALEGAHKOHE.get_Item(i).IHCHOJFOAAJ == AEKPKNMDGKC)
			{
				KBBLPOAOGBB = GALEGAHKOHE.get_Item(i);
			}
		}
		NPFJCNFNOAB.GDHKJHHKLAN(KBBLPOAOGBB.JFDBEBMJNEE);
		DDCBOIPDLOH();
	}
}
