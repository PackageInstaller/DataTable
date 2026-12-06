using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GOLCJGGLDCM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class KDFPDCGCGKB
	{
		public uint BBADBPKMNDA;

		public Action FJBCNJNOEKJ;

		public KDFPDCGCGKB()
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
	private sealed class OGCAEFMOKJC
	{
		public uint requestNum;

		public GOLCJGGLDCM _003C_003E4__this;

		public OGCAEFMOKJC()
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

		internal void BPEBBHHGOPP(int code)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error near IL_0003: Not a type handle*/;
			}
			/*Error near IL_0016: Unknown opcode: 0xC1*/;
		}

		internal void ENFJFGKFAJM(int code)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error near IL_0003: Not a type handle*/;
			}
			/*Error near IL_0016: Unknown opcode: 0xC1*/;
		}
	}

	private List<KAGFOMLJAAK> NMADCNHILHG = new List<KAGFOMLJAAK>();

	private List<MJHJCPICCOD> MGMOEAHIOKF = new List<MJHJCPICCOD>();

	private uint BBADBPKMNDA;

	private Action FJBCNJNOEKJ;

	private AJKNCHEJGEA EFAIGMCHBIF;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild KJANJDLOCEC;

	private ScrollRect INOAGEMGOAL;

	private RectTransform FADLIAOMDFA;

	private Text AMFPGGLMNAH;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform HDNOCBKKKCH;

	private GFButton JIPGMNKEEDN;

	private Image HBIICEPNCLH;

	private GridLayoutGroup MGPNGPJMNEM;

	private RectTransform HFGHFMJGDEH;

	private Text ALECGJNLLNK;

	private RectTransform EMFBHFFAOBC;

	private Button DFKHKPJCBEP;

	private Button NLHEFBAELJH;

	private uint JGCHJNDCACB => LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA)?.CIJCPACCDMD.KBPCOLMMOPB() ?? 0;

	public void CHLJGGPMFOA()
	{
		Singleton<JIOGEJPBIEP>.Instance.HMCHLCOPJCB((int ACLKPJIAEPK) =>
		{
			if (!ACLKPJIAEPK.PDGJBGCPCDD())
			{
				return;
			}
			PPFHDBPIGEG();
			foreach (KAGFOMLJAAK item in NMADCNHILHG)
			{
				item.OOBMAFNFHCM();
			}
		});
	}

	private void PKODHKPDCJK(GameObject BPHHALPPCME)
	{
		OGCAEFMOKJC CS_0024_003C_003E8__locals4 = new OGCAEFMOKJC();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.requestNum = 0u;
		List<uint> list = Singleton<EFEPLNMFCBB>.Instance.ADAFGHMHMBN(BBADBPKMNDA);
		if (list.Count > 0)
		{
			CS_0024_003C_003E8__locals4.requestNum++;
			Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.EventEndlessTower, list.ToArray(), (int code) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error near IL_0003: Not a type handle*/;
				}
				/*Error near IL_0016: Unknown opcode: 0xC1*/;
			});
		}
		if (!Singleton<EFEPLNMFCBB>.Instance.JICMEOJKLNA(BBADBPKMNDA))
		{
			return;
		}
		CS_0024_003C_003E8__locals4.requestNum++;
		Singleton<EFEPLNMFCBB>.Instance.ONBKMJLCKOM(BBADBPKMNDA, (int code) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error near IL_0003: Not a type handle*/;
			}
			/*Error near IL_0016: Unknown opcode: 0xC1*/;
		});
	}

	private void HNOFCEEMFKG()
	{
		EMFBHFFAOBC.EJIOKCJNFOL(KBEBLHEANKM.LHPJEEKKJCE());
		FADLIAOMDFA.EJIOKCJNFOL(JMIBAFKJDJF: true);
		foreach (MJHJCPICCOD item2 in MGMOEAHIOKF)
		{
			item2?.MHEEICBDOEE();
		}
		MGMOEAHIOKF.Clear();
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return;
		}
		uint num = dataById.CIJCPACCDMD.KBPCOLMMOPB();
		CNPODNALAPB dataById2 = LKPKEOCIFAI.OICNMJGBONB.GetDataById(num);
		if (dataById2 != null && dataById2.KIGJNNGIFCL != null)
		{
			RectTransform component = HBIICEPNCLH.GetComponent<RectTransform>();
			RectTransform component2 = FADLIAOMDFA.GetComponent<RectTransform>();
			uint num2 = dataById2.MMHOBJNADHM;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(screenPoint: component.TransformPoint(new Vector3((0f - component.pivot.x) * component.rect.width, 0f, 0f)) + component.TransformVector(Vector3.right) * component.rect.width * num2 / 100f, rect: (RectTransform)component2.parent, cam: null, localPoint: out var localPoint);
			Vector2 anchoredPosition = component2.anchoredPosition;
			anchoredPosition.x = localPoint.x;
			component2.anchoredPosition = anchoredPosition;
			for (int i = 0; i < dataById2.KIGJNNGIFCL.OMLJOLDNBOE.Count; i++)
			{
				_ = dataById2.KIGJNNGIFCL.OMLJOLDNBOE[i];
				_ = dataById2.KIGJNNGIFCL.DNKINNAGKKE[i];
				MJHJCPICCOD item = new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD());
				MGMOEAHIOKF.Add(item);
			}
			PPFHDBPIGEG();
		}
	}

	[CompilerGenerated]
	private void KMAGLDPKINH(DNJBEJGCEKM IHIJNGMLPPK)
	{
		foreach (KAGFOMLJAAK item in NMADCNHILHG)
		{
			item.OOBMAFNFHCM();
		}
	}

	[CompilerGenerated]
	private void NPAENCKBFOE(GameObject BPHHALPPCME)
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

	[CompilerGenerated]
	private void BFGLILLFMDK(object BPHHALPPCME)
	{
		float num = MGPNGPJMNEM.spacing.x + MGPNGPJMNEM.cellSize.x;
		float num2 = 0f;
		List<uint> list = Singleton<EFEPLNMFCBB>.Instance.ADAFGHMHMBN(BBADBPKMNDA);
		if (list.Count == 0)
		{
			return;
		}
		uint num3 = EFEPLNMFCBB.NEEFPBAAEHJ(BBADBPKMNDA);
		uint num4 = 2147483647u;
		foreach (uint item in list)
		{
			uint num5 = item - num3;
			num4 = ((num5 < num4) ? num5 : num4);
		}
		num2 = num * (float)num4;
		Vector2 anchoredPosition = HFGHFMJGDEH.anchoredPosition;
		anchoredPosition.x -= num2;
		HFGHFMJGDEH.anchoredPosition = anchoredPosition;
	}

	private void AFEGDNCCJKO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		foreach (KAGFOMLJAAK item in NMADCNHILHG)
		{
			item?.OOBMAFNFHCM();
		}
		PPFHDBPIGEG();
	}

	private void GOLONOFCGCP()
	{
		INOAGEMGOAL.horizontalNormalizedPosition = 0f;
		foreach (KAGFOMLJAAK item in NMADCNHILHG)
		{
			item?.MHEEICBDOEE();
		}
		NMADCNHILHG.Clear();
		CNPODNALAPB dataById = LKPKEOCIFAI.OICNMJGBONB.GetDataById(JGCHJNDCACB);
		if (dataById == null)
		{
			return;
		}
		FHDKJOPKMKE dataById2 = LKPKEOCIFAI.KMJAKMKAMNJ.GetDataById(dataById.LKENPCMGGMN);
		if (dataById2 == null || dataById2.BJHIGAPDGBP == null)
		{
			return;
		}
		foreach (uint item2 in dataById2.BJHIGAPDGBP)
		{
			KAGFOMLJAAK kAGFOMLJAAK = new KAGFOMLJAAK(KJANJDLOCEC.GHHMGPGKEBD());
			NMADCNHILHG.Add(kAGFOMLJAAK);
			kAGFOMLJAAK.PKBKGFGNFBL(BBADBPKMNDA, item2, PPFHDBPIGEG, CHLJGGPMFOA);
		}
	}

	[CompilerGenerated]
	private void HAKFCIDEBBN(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			AFEGDNCCJKO(null);
			FJBCNJNOEKJ?.Invoke();
		}
	}

	[CompilerGenerated]
	private void OMFAMKBBKHB(object BPHHALPPCME)
	{
		HFGHFMJGDEH.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		HFGHFMJGDEH.KJKHOEOBEPE(JLDANEKNAAH: false);
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = (GameObject BPHHALPPCME) =>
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
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, DFKHKPJCBEP);
		MHCKECCEIAH.DCCGIKDBLPO(JIPGMNKEEDN).onClick = PKODHKPDCJK;
		Singleton<MessageSystemEx>.Instance.AddListener(42051u, AFEGDNCCJKO);
		MLMKNPCIAIB(42253u, (DNJBEJGCEKM IHIJNGMLPPK) =>
		{
			foreach (KAGFOMLJAAK item in NMADCNHILHG)
			{
				item.OOBMAFNFHCM();
			}
		});
		GOLONOFCGCP();
		HNOFCEEMFKG();
	}

	public GOLCJGGLDCM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is KDFPDCGCGKB kDFPDCGCGKB)
		{
			BBADBPKMNDA = kDFPDCGCGKB.BBADBPKMNDA;
			FJBCNJNOEKJ = kDFPDCGCGKB.FJBCNJNOEKJ;
		}
	}

	private void IKNEJLCCNKC()
	{
		HashSet<uint> hashSet = new HashSet<uint>();
		CNPODNALAPB dataById = LKPKEOCIFAI.OICNMJGBONB.GetDataById(JGCHJNDCACB);
		FHDKJOPKMKE dataById2 = LKPKEOCIFAI.KMJAKMKAMNJ.GetDataById(dataById.CALAGKJPPDG);
		if (dataById2 == null)
		{
			return;
		}
		foreach (uint item in dataById2.BJHIGAPDGBP)
		{
			IFOGAEMDMCK dataById3 = LKPKEOCIFAI.NNOEJELBJMA.GetDataById(item);
			hashSet.Add(dataById3.NMILCOEHABC);
		}
		if (hashSet.Count <= 0)
		{
			return;
		}
		foreach (uint item2 in hashSet)
		{
			Singleton<EFEPLNMFCBB>.Instance.BBKJCKNPFBD(BBADBPKMNDA, item2, 1u, 3u);
		}
	}

	[CompilerGenerated]
	private void FGPHIKGLJJL()
	{
		Singleton<EFEPLNMFCBB>.Instance.ONBKMJLCKOM(BBADBPKMNDA, (int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				AFEGDNCCJKO(null);
				FJBCNJNOEKJ?.Invoke();
			}
		});
	}

	[CompilerGenerated]
	private void DNLOLIPDEBL(GameObject BPHHALPPCME)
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		Singleton<EFEPLNMFCBB>.Instance.GPAMHOCGJKH(BBADBPKMNDA);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void FOHIPPGHNPE()
	{
		if (EFAIGMCHBIF != null)
		{
			EFAIGMCHBIF.OFCHJEBIIKP();
			EFAIGMCHBIF = null;
		}
		EFAIGMCHBIF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object BPHHALPPCME) =>
		{
			float num = MGPNGPJMNEM.spacing.x + MGPNGPJMNEM.cellSize.x;
			float num2 = 0f;
			List<uint> list = Singleton<EFEPLNMFCBB>.Instance.ADAFGHMHMBN(BBADBPKMNDA);
			if (list.Count != 0)
			{
				uint num3 = EFEPLNMFCBB.NEEFPBAAEHJ(BBADBPKMNDA);
				uint num4 = 2147483647u;
				foreach (uint item in list)
				{
					uint num5 = item - num3;
					num4 = ((num5 < num4) ? num5 : num4);
				}
				num2 = num * (float)num4;
				Vector2 anchoredPosition = HFGHFMJGDEH.anchoredPosition;
				anchoredPosition.x -= num2;
				HFGHFMJGDEH.anchoredPosition = anchoredPosition;
			}
		});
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

	private void PPFHDBPIGEG()
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return;
		}
		uint num = dataById.CIJCPACCDMD.KBPCOLMMOPB();
		CNPODNALAPB dataById2 = LKPKEOCIFAI.OICNMJGBONB.GetDataById(num);
		if (dataById2 == null)
		{
			return;
		}
		HMGNKIMGGFL hMGNKIMGGFL = Singleton<EFEPLNMFCBB>.Instance.FEDCHJEMBIF(BBADBPKMNDA);
		if (hMGNKIMGGFL == null)
		{
			return;
		}
		uint num2 = Singleton<EFEPLNMFCBB>.Instance.ODDFMJMCLMK(BBADBPKMNDA);
		AMFPGGLMNAH.text = $"{dataById2.MMHOBJNADHM}%";
		ALECGJNLLNK.text = $"{num2}%";
		HBIICEPNCLH.fillAmount = (float)num2 / 100f;
		for (int i = 0; i < dataById2.KIGJNNGIFCL.OMLJOLDNBOE.Count && i < MGMOEAHIOKF.Count; i++)
		{
			uint num3 = dataById2.KIGJNNGIFCL.OMLJOLDNBOE[i];
			uint iNBEPFFJIJG = dataById2.KIGJNNGIFCL.DNKINNAGKKE[i];
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(num3);
			if (oIJFLKHENML == null)
			{
				continue;
			}
			if (hMGNKIMGGFL.FJAGHJMDNHI || num2 < dataById2.MMHOBJNADHM)
			{
				MGMOEAHIOKF.get_Item(i)?.AGBIEHDPONB(oIJFLKHENML, (int)iNBEPFFJIJG, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
				continue;
			}
			MGMOEAHIOKF.get_Item(i)?.AGBIEHDPONB(oIJFLKHENML, (int)iNBEPFFJIJG, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, () =>
			{
				Singleton<EFEPLNMFCBB>.Instance.ONBKMJLCKOM(BBADBPKMNDA, (int CLPIBAHMDDP) =>
				{
					if (CLPIBAHMDDP == -1000001)
					{
						Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
						AFEGDNCCJKO(null);
						FJBCNJNOEKJ?.Invoke();
					}
				});
			}, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
		}
		uint num4 = Singleton<EFEPLNMFCBB>.Instance.FEHPEEEEAPN(BBADBPKMNDA);
		HDNOCBKKKCH.EJIOKCJNFOL(num4 != 0);
		bool jMIBAFKJDJF = Singleton<EFEPLNMFCBB>.Instance.JICMEOJKLNA(BBADBPKMNDA) || Singleton<EFEPLNMFCBB>.Instance.ADAFGHMHMBN(BBADBPKMNDA).Count > 0;
		JIPGMNKEEDN.EJIOKCJNFOL(jMIBAFKJDJF);
		foreach (MJHJCPICCOD item in MGMOEAHIOKF)
		{
			item?.FJMNGEOGJKF(hMGNKIMGGFL.FJAGHJMDNHI);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KJANJDLOCEC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mList_Content");
		INOAGEMGOAL = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScroll_Item");
		FADLIAOMDFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reward");
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		JIPGMNKEEDN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Get");
		HBIICEPNCLH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bar");
		MGPNGPJMNEM = EBPOFLJGDIC.GMBACJEEACH<GridLayoutGroup>("mGridLayoutGroup_Content");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		EMFBHFFAOBC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Refresh");
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
	}

	[CompilerGenerated]
	private void PBENCFNIGAC(int ACLKPJIAEPK)
	{
		if (!ACLKPJIAEPK.PDGJBGCPCDD())
		{
			return;
		}
		PPFHDBPIGEG();
		foreach (KAGFOMLJAAK item in NMADCNHILHG)
		{
			item.OOBMAFNFHCM();
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (KAGFOMLJAAK item in NMADCNHILHG)
		{
			item?.MHEEICBDOEE();
		}
		NMADCNHILHG.Clear();
		foreach (MJHJCPICCOD item2 in MGMOEAHIOKF)
		{
			item2?.MHEEICBDOEE();
		}
		MGMOEAHIOKF.Clear();
		EFAIGMCHBIF.OFCHJEBIIKP();
		EFAIGMCHBIF = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(42051u, AFEGDNCCJKO);
		KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		FOHIPPGHNPE();
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object BPHHALPPCME) =>
		{
			HFGHFMJGDEH.KJKHOEOBEPE(JLDANEKNAAH: true);
		});
		IKNEJLCCNKC();
		CHLJGGPMFOA();
	}
}
