using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OJFIFGCJIJE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum OOJGCFGGFNL
	{
		CancelCraft,
		FastCreate,
		ConfirmTip
	}

	public class NFDPMJGCJEJ
	{
		public OOJGCFGGFNL GDOKHMHOCKH;

		public uint AIHEPMBNIJA;

		public uint MFKPKHGPOCK;

		public uint MAHPLAAOBNC;

		public uint OBMMJFNAGLB;

		public uint GGFCIBLINLA;

		public Action OMIFNKBIAJJ;

		public Func<bool> BOICJEFEJLN;

		public string HMCPPCEIBMN;

		public string FCMKJABEDAA;

		public NFDPMJGCJEJ()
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
	private sealed class COAFHLACHJP
	{
		public OJFIFGCJIJE _003C_003E4__this;

		public uint diamondNeed;

		public uint lackCount;

		public string fastName;

		internal void IHILLIFOKBB(object o)
		{
			if (_003C_003E4__this.AMAIPMPMFOP())
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2018050));
				return;
			}
			double num = Singleton<JPNCPBHPNLA>.Instance.KMOBNOBDDKI();
			if (num >= (double)diamondNeed)
			{
				_003C_003E4__this.DLOKNNGIBAD();
				_003C_003E4__this.LGNIHDFGMBA();
			}
			else
			{
				_003C_003E4__this.OBBAHOMKLNP();
				_003C_003E4__this.HAFOIAMOPLC((double)diamondNeed - num, lackCount, fastName);
			}
		}

		public COAFHLACHJP()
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
	private sealed class OPDJBMDGMNK
	{
		public Action onReplenished;

		public OJFIFGCJIJE _003C_003E4__this;

		internal void ECCOEENDICC()
		{
			if (onReplenished != null)
			{
				onReplenished();
				return;
			}
			if (_003C_003E4__this.AMAIPMPMFOP())
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2018050));
				return;
			}
			_003C_003E4__this.DLOKNNGIBAD();
			_003C_003E4__this.LGNIHDFGMBA();
		}

		public OPDJBMDGMNK()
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

	private const string HAMBBHLNIBA = "ESComHintItemCancelCraft";

	private const string NGBJACEEGCA = "ESComHintItemFastCreate";

	private OOJGCFGGFNL GDOKHMHOCKH;

	private uint AIHEPMBNIJA;

	private uint MFKPKHGPOCK;

	private uint MAHPLAAOBNC;

	private uint OBMMJFNAGLB;

	private uint GGFCIBLINLA;

	private Action OMIFNKBIAJJ;

	private Func<bool> BOICJEFEJLN;

	private string HMCPPCEIBMN;

	private string FCMKJABEDAA;

	private bool ECHOGLOBACE;

	private readonly Dictionary<uint, uint> MNCLMIOOMFO = new Dictionary<uint, uint>();

	private readonly Dictionary<uint, uint> JHOHCHAMIHG = new Dictionary<uint, uint>();

	private LuaBindingNew EBPOFLJGDIC;

	private Animator JODIKCJCEIP;

	private Button DFKHKPJCBEP;

	private Button HLBCLDBCECP;

	private Button GDAFPBPJKPG;

	private Button KOBDCEGGJPP;

	private Text MDPHBEDHNFI;

	private RectTransform COMMPNEGLEG;

	private RectTransform BAIKEMNEPEE;

	private ScrollListChild NPNJLJDKJKB;

	private Text EGGFMCMCMOK;

	private GFButton MLOPJAHHHPE;

	private Animator MKEHIAMNNHB;

	private RectTransform CDCHLLMNFCA;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		JODIKCJCEIP = EBPOFLJGDIC.GMBACJEEACH<Animator>("animator");
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		KOBDCEGGJPP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Ok");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		COMMPNEGLEG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Cancel");
		BAIKEMNEPEE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Ok");
		NPNJLJDKJKB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ItemContent");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		MLOPJAHHHPE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_TodayHint");
		MKEHIAMNNHB = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_TodayHint");
		CDCHLLMNFCA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgOn");
	}

	private void LGNCLADGAGH(uint DPCDMNPKHKD, uint CPJJLEIGOBN)
	{
		COAFHLACHJP CS_0024_003C_003E8__locals18 = new COAFHLACHJP();
		CS_0024_003C_003E8__locals18._003C_003E4__this = this;
		CS_0024_003C_003E8__locals18.lackCount = CPJJLEIGOBN;
		CS_0024_003C_003E8__locals18.diamondNeed = LGADMJBCICO.CPDDANLIACI(DPCDMNPKHKD, CS_0024_003C_003E8__locals18.lackCount);
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(1L);
		OIJFLKHENML oIJFLKHENML2 = HOMJKCMHFCE.OMFPOKKFHHO(DPCDMNPKHKD);
		string text = ((oIJFLKHENML != null) ? oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE : string.Empty);
		CS_0024_003C_003E8__locals18.fastName = ((oIJFLKHENML2 != null) ? oIJFLKHENML2.LOFOELMBDBM.EFBNCCHMFCE : string.Empty);
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(2018071, CS_0024_003C_003E8__locals18.fastName, CS_0024_003C_003E8__locals18.diamondNeed, text, CS_0024_003C_003E8__locals18.lackCount, CS_0024_003C_003E8__locals18.fastName), null, (object o) =>
		{
			if (CS_0024_003C_003E8__locals18._003C_003E4__this.AMAIPMPMFOP())
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2018050));
			}
			else
			{
				double num = Singleton<JPNCPBHPNLA>.Instance.KMOBNOBDDKI();
				if (num >= (double)CS_0024_003C_003E8__locals18.diamondNeed)
				{
					CS_0024_003C_003E8__locals18._003C_003E4__this.DLOKNNGIBAD();
					CS_0024_003C_003E8__locals18._003C_003E4__this.LGNIHDFGMBA();
				}
				else
				{
					CS_0024_003C_003E8__locals18._003C_003E4__this.OBBAHOMKLNP();
					CS_0024_003C_003E8__locals18._003C_003E4__this.HAFOIAMOPLC((double)CS_0024_003C_003E8__locals18.diamondNeed - num, CS_0024_003C_003E8__locals18.lackCount, CS_0024_003C_003E8__locals18.fastName);
				}
			}
		}, null, 0, 100, KOOODOBOGBA.OFPKOLFGBEM.Default, GAMGJNIMBJF: true);
	}

	private void DLOFEACKEEJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(DFKHKPJCBEP).onClick = (GameObject BPHHALPPCME) =>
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
		};
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = (GameObject BPHHALPPCME) =>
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
		};
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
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
		};
		MHCKECCEIAH.DCCGIKDBLPO(KOBDCEGGJPP).onClick = GPIBLKGLEHD;
		MHCKECCEIAH.DCCGIKDBLPO(MLOPJAHHHPE).onClick = DBELNFGCOHN;
	}

	private void DFOLPBJGCLN()
	{
		MNCLMIOOMFO.Clear();
		JHOHCHAMIHG.Clear();
		foreach (Transform item in NPNJLJDKJKB.transform)
		{
			if (item.gameObject.activeSelf)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}
		if (GDOKHMHOCKH == OOJGCFGGFNL.FastCreate || GDOKHMHOCKH == OOJGCFGGFNL.ConfirmTip)
		{
			AFOFBMHCJAO();
		}
		else
		{
			GDDLJLKBAHH();
		}
		foreach (KeyValuePair<uint, uint> item2 in MNCLMIOOMFO)
		{
			new CBCGPNPIKAL(NPNJLJDKJKB.GHHMGPGKEBD()).PKBKGFGNFBL(item2.Key, item2.Value);
		}
	}

	[CompilerGenerated]
	private void CANOMCLOPCK()
	{
		DLOKNNGIBAD();
		OMIFNKBIAJJ?.Invoke();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DLOFEACKEEJ();
		ECHOGLOBACE = false;
		EPCEKIIEPEG();
		if (!string.IsNullOrEmpty(FCMKJABEDAA))
		{
			EGGFMCMCMOK.text = FCMKJABEDAA;
		}
		else
		{
			EGGFMCMCMOK.text = HOMJKCMHFCE.OEFJKLGKDEC((GDOKHMHOCKH == OOJGCFGGFNL.FastCreate) ? 2018032 : 2018047);
		}
		DFOLPBJGCLN();
	}

	private string JCMCOGCBOJN()
	{
		if (!string.IsNullOrEmpty(HMCPPCEIBMN))
		{
			return HMCPPCEIBMN;
		}
		if (GDOKHMHOCKH == OOJGCFGGFNL.FastCreate)
		{
			return "ESComHintItemFastCreate";
		}
		if (GDOKHMHOCKH == OOJGCFGGFNL.ConfirmTip)
		{
			return "ESComHintItemConfirmTip";
		}
		return "ESComHintItemCancelCraft";
	}

	private unsafe void GPIBLKGLEHD(GameObject PJIBLJBPEAO)
	{
		if (GDOKHMHOCKH == OOJGCFGGFNL.ConfirmTip)
		{
			if (BOICJEFEJLN == null || BOICJEFEJLN())
			{
				DDGLAGLIDOE();
			}
			return;
		}
		if (JHOHCHAMIHG.Count > 0 && !Singleton<MHJIIPMGNOD>.Instance.HFMECIPLIPH(JHOHCHAMIHG))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2018049));
			return;
		}
		if (GDOKHMHOCKH == OOJGCFGGFNL.FastCreate)
		{
			if (AMAIPMPMFOP())
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2018050));
				return;
			}
			uint num = LKPKEOCIFAI.PBKDJDIEMAG.LMECAJKJNJF;
			if (num != 0 && GGFCIBLINLA != 0)
			{
				int num2 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num, 0L);
				if (num2 < GGFCIBLINLA)
				{
					LGNCLADGAGH(num, GGFCIBLINLA - (uint)num2);
					return;
				}
			}
			DLOKNNGIBAD();
			LGNIHDFGMBA();
			return;
		}
		DLOKNNGIBAD();
		Singleton<MHJIIPMGNOD>.Instance.EHMNELLJJOC(AIHEPMBNIJA, MFKPKHGPOCK, (int FBALCCPOKGO) =>
		{
			//IL_0017: Invalid comparison between Unknown and I4
			//IL_001b: Expected F4, but got I4
			checked
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					_ = (nint)(byte)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0004: Unknown opcode: 0xC5*/;
				}
			}
			if ((int)/*Error near IL_0019: Stack underflow*/ >= 6)
			{
				/*Error: Invalid branch target*/;
			}
			*(float*)(nint)/*Error near IL_001b: Stack underflow*/ = 8f;
			/*Error near IL_001b: Read out of bounds.*/;
		});
	}

	private void DBELNFGCOHN(GameObject PJIBLJBPEAO)
	{
		ECHOGLOBACE = !ECHOGLOBACE;
		EPCEKIIEPEG();
	}

	private bool AMAIPMPMFOP()
	{
		EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD lENOPOHNOGD = Singleton<MHJIIPMGNOD>.Instance.FDLPCOMEKOB(AIHEPMBNIJA);
		if (lENOPOHNOGD == null || MFKPKHGPOCK >= lENOPOHNOGD.CGEIPFNNNGC.Count)
		{
			return false;
		}
		EJAIBCHNOLL.PFOACBGJPJP.BJOFKALNDIG bJOFKALNDIG = lENOPOHNOGD.CGEIPFNNNGC[(int)MFKPKHGPOCK];
		if (bJOFKALNDIG != null && bJOFKALNDIG.PJANDAKLMFD != 0)
		{
			return DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= bJOFKALNDIG.OLHCEDOOEKK;
		}
		return false;
	}

	private void DDGLAGLIDOE()
	{
		uint num = LKPKEOCIFAI.PBKDJDIEMAG.LMECAJKJNJF;
		int num2 = ((num != 0) ? Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num, 0L) : 0);
		if (num2 < 0)
		{
			num2 = 0;
		}
		uint num3 = (uint)num2;
		uint cPJJLEIGOBN = ((GGFCIBLINLA > num3) ? (GGFCIBLINLA - num3) : 0u);
		uint num4 = LGADMJBCICO.CPDDANLIACI(num, cPJJLEIGOBN);
		double num5 = Singleton<JPNCPBHPNLA>.Instance.KMOBNOBDDKI();
		if (num5 >= (double)num4)
		{
			DLOKNNGIBAD();
			OBBAHOMKLNP();
			OMIFNKBIAJJ?.Invoke();
			return;
		}
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(num);
		string iIFKFKKDPAP = ((oIJFLKHENML != null) ? oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE : string.Empty);
		OBBAHOMKLNP();
		HAFOIAMOPLC((double)num4 - num5, cPJJLEIGOBN, iIFKFKKDPAP, () =>
		{
			DLOKNNGIBAD();
			OMIFNKBIAJJ?.Invoke();
		}, BOICJEFEJLN);
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_0006: Stack underflow*/ > ((float[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xC4*/;
	}

	private unsafe void LGNIHDFGMBA()
	{
		Singleton<MHJIIPMGNOD>.Instance.JDHBLKGAENH(AIHEPMBNIJA, MFKPKHGPOCK, (int FBALCCPOKGO) =>
		{
			//IL_0017: Invalid comparison between Unknown and I4
			//IL_001b: Expected F4, but got I4
			checked
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					_ = (nint)(byte)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0004: Unknown opcode: 0xC5*/;
				}
			}
			if ((int)/*Error near IL_0019: Stack underflow*/ >= 6)
			{
				/*Error: Invalid branch target*/;
			}
			*(float*)(nint)/*Error near IL_001b: Stack underflow*/ = 8f;
			/*Error near IL_001b: Read out of bounds.*/;
		});
	}

	public OJFIFGCJIJE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is NFDPMJGCJEJ nFDPMJGCJEJ)
		{
			GDOKHMHOCKH = nFDPMJGCJEJ.GDOKHMHOCKH;
			AIHEPMBNIJA = nFDPMJGCJEJ.AIHEPMBNIJA;
			MFKPKHGPOCK = nFDPMJGCJEJ.MFKPKHGPOCK;
			MAHPLAAOBNC = nFDPMJGCJEJ.MAHPLAAOBNC;
			OBMMJFNAGLB = nFDPMJGCJEJ.OBMMJFNAGLB;
			GGFCIBLINLA = nFDPMJGCJEJ.GGFCIBLINLA;
			OMIFNKBIAJJ = nFDPMJGCJEJ.OMIFNKBIAJJ;
			BOICJEFEJLN = nFDPMJGCJEJ.BOICJEFEJLN;
			HMCPPCEIBMN = nFDPMJGCJEJ.HMCPPCEIBMN;
			FCMKJABEDAA = nFDPMJGCJEJ.FCMKJABEDAA;
		}
	}

	private void GDDLJLKBAHH()
	{
		BFOOMNDFDBJ dataById = LKPKEOCIFAI.PMBJAOEJOIG.GetDataById(MAHPLAAOBNC, ignoreEmpty: true);
		if (dataById != null && OBMMJFNAGLB != 0)
		{
			for (int i = 0; i < dataById.MOFGFHODELK.OMLJOLDNBOE.Count; i++)
			{
				uint kOKKEMABOMA = dataById.MOFGFHODELK.OMLJOLDNBOE[i];
				uint cCFNJIAIHMB = dataById.MOFGFHODELK.DNKINNAGKKE[i] * OBMMJFNAGLB;
				GKAKGENMOGH(MNCLMIOOMFO, kOKKEMABOMA, cCFNJIAIHMB);
				GKAKGENMOGH(JHOHCHAMIHG, kOKKEMABOMA, cCFNJIAIHMB);
			}
			for (int j = 0; j < dataById.LJGDCPCHKKO.OMLJOLDNBOE.Count; j++)
			{
				uint kOKKEMABOMA2 = dataById.LJGDCPCHKKO.OMLJOLDNBOE[j];
				uint cCFNJIAIHMB2 = dataById.LJGDCPCHKKO.DNKINNAGKKE[j] * OBMMJFNAGLB;
				GKAKGENMOGH(MNCLMIOOMFO, kOKKEMABOMA2, cCFNJIAIHMB2);
				GKAKGENMOGH(JHOHCHAMIHG, kOKKEMABOMA2, cCFNJIAIHMB2);
			}
		}
	}

	private void AFOFBMHCJAO()
	{
		uint num = LKPKEOCIFAI.PBKDJDIEMAG.LMECAJKJNJF;
		if (num != 0 && GGFCIBLINLA != 0)
		{
			GKAKGENMOGH(MNCLMIOOMFO, num, GGFCIBLINLA);
		}
		BFOOMNDFDBJ dataById = LKPKEOCIFAI.PMBJAOEJOIG.GetDataById(MAHPLAAOBNC, ignoreEmpty: true);
		if (dataById != null && OBMMJFNAGLB != 0)
		{
			GKAKGENMOGH(JHOHCHAMIHG, dataById.HFECNFHCGGM, GJHAFBDILAB.JKDJEHCNDOC(dataById.HDCICCGPIGL, OBMMJFNAGLB, AIHEPMBNIJA, dataById.JFDCJHCLCCB));
		}
	}

	[CompilerGenerated]
	private void FDGENEAGAEA(GameObject BPHHALPPCME)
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

	public static void FHDIGCLAJLG(double FLMCCPHGMCC, uint CPJJLEIGOBN, string IIFKFKKDPAP, Action KAPDHMGIPNN, Func<bool> BOICJEFEJLN = null)
	{
		HPFBHCMJPFD.FJCKNDEFDKB(FLMCCPHGMCC, CPJJLEIGOBN, IIFKFKKDPAP, KAPDHMGIPNN, BOICJEFEJLN);
	}

	[CompilerGenerated]
	private void GGLGHJBEOIG(GameObject BPHHALPPCME)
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

	private void HAFOIAMOPLC(double FLMCCPHGMCC, uint CPJJLEIGOBN, string IIFKFKKDPAP, Action KAPDHMGIPNN = null, Func<bool> BOICJEFEJLN = null)
	{
		OPDJBMDGMNK CS_0024_003C_003E8__locals7 = new OPDJBMDGMNK();
		CS_0024_003C_003E8__locals7.onReplenished = KAPDHMGIPNN;
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		FHDIGCLAJLG(FLMCCPHGMCC, CPJJLEIGOBN, IIFKFKKDPAP, () =>
		{
			if (CS_0024_003C_003E8__locals7.onReplenished != null)
			{
				CS_0024_003C_003E8__locals7.onReplenished();
			}
			else if (CS_0024_003C_003E8__locals7._003C_003E4__this.AMAIPMPMFOP())
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2018050));
			}
			else
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.DLOKNNGIBAD();
				CS_0024_003C_003E8__locals7._003C_003E4__this.LGNIHDFGMBA();
			}
		}, BOICJEFEJLN);
	}

	[CompilerGenerated]
	private unsafe void FJEPDHJIIBC(int FBALCCPOKGO)
	{
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_001b: Expected F4, but got I4
		checked
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				_ = (nint)(byte)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0004: Unknown opcode: 0xC5*/;
			}
		}
		if ((int)/*Error near IL_0019: Stack underflow*/ >= 6)
		{
			/*Error: Invalid branch target*/;
		}
		*(float*)(nint)/*Error near IL_001b: Stack underflow*/ = 8f;
		/*Error near IL_001b: Read out of bounds.*/;
	}

	[CompilerGenerated]
	private void AAKKPOFKNBI(GameObject BPHHALPPCME)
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	[CompilerGenerated]
	private unsafe void FILLEBAIEFA(int FBALCCPOKGO)
	{
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_001b: Expected F4, but got I4
		checked
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				_ = (nint)(byte)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0004: Unknown opcode: 0xC5*/;
			}
		}
		if ((int)/*Error near IL_0019: Stack underflow*/ >= 6)
		{
			/*Error: Invalid branch target*/;
		}
		*(float*)(nint)/*Error near IL_001b: Stack underflow*/ = 8f;
		/*Error near IL_001b: Read out of bounds.*/;
	}

	private void EPCEKIIEPEG()
	{
		CDCHLLMNFCA.KJKHOEOBEPE(ECHOGLOBACE);
	}

	private void DLOKNNGIBAD()
	{
		if (ECHOGLOBACE)
		{
			DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
			string value = $"{dateTime.Year}_{dateTime.Month}_{dateTime.Day}";
			PlayerPrefs.SetString(MessageBox.PIJJJKMCLNF(JCMCOGCBOJN()), value);
			ECHOGLOBACE = false;
		}
	}

	private unsafe static void GKAKGENMOGH(Dictionary<uint, uint> ELPCHDDGFPI, uint KOKKEMABOMA, uint CCFNJIAIHMB)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0007: Stack underflow*/ >= 4)
			{
				if ((int)/*Error near IL_000c: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000e: Stack underflow*/ < /*Error near IL_000e: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 6;
				/*Error near IL_000f: Metadata token must be either a methoddef, memberref or methodspec*/;
			}
			if ((int)/*Error near IL_001f: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0020: Stack underflow*/ = /*Error near IL_0020: Stack underflow*/;
			/*Error near IL_0020: Unknown opcode: 0xE3*/;
		}
		if (/*Error near IL_001c: Stack underflow*/ < /*Error near IL_001c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0021: Stack underflow*/ > /*Error near IL_0021: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0026: Stack underflow*/ <= /*Error near IL_0026: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0028: Stack underflow*/ != /*Error near IL_0028: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0029: Stack underflow*/+ /*Error near IL_0029: Stack underflow*/;
		/*Error near IL_0029: Unknown opcode: 0xE2*/;
	}
}
