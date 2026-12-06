using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LMJGNPFOAGK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private enum EJEDFDPDJAF
	{
		AnniversarySignIn = 10301,
		Theme,
		GiftFaye,
		AnniversaryGift,
		SkinGacha,
		OptionalRoleGacha,
		AnniversarySignIn2,
		Gift1,
		OptionalGift,
		Coupon,
		End
	}

	private enum JCGIJKBPIOJ
	{
		PlanId,
		OperateActivity,
		ThemeActivity,
		GaChaActivity,
		StoreActivity,
		End
	}

	[CompilerGenerated]
	private sealed class KIAPDFAHMOL
	{
		public long open_time;

		public long close_time;

		public EDMDMPHADHM data;

		public LMJGNPFOAGK _003C_003E4__this;

		public JCGIJKBPIOJ relationTableType;

		public EJEDFDPDJAF welfareType;

		public int jumpID;

		public FPMEMJGMAJF _003C_003E9__1;

		internal void DICBFFKIACE(GameObject go)
		{
			if (close_time != 0L)
			{
				uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
				if (num < open_time)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(272000));
					return;
				}
				if (num >= close_time)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(272001));
					return;
				}
			}
			if (relationTableType == JCGIJKBPIOJ.OperateActivity && !Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(data.IMBDBDFDNLH))
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(272001));
				return;
			}
			FIPBALAHCPI((int)welfareType);
			if (relationTableType == JCGIJKBPIOJ.PlanId)
			{
				_003C_003E4__this.MJMOPEABMOJ(welfareType);
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260364));
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(jumpID);
			}
		}

		public KIAPDFAHMOL()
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

		internal void KMEGGKCKBPK(int code)
		{
			if (code == -1000001)
			{
				_003C_003E4__this.MJMOPEABMOJ(EJEDFDPDJAF.AnniversaryGift);
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, _003C_003E4__this.IJDIMJHJOLG);
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
		}

		internal void OKPGFDFKAAP(GameObject go)
		{
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (num < open_time)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(272000));
				return;
			}
			if (num >= close_time)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(272001));
				return;
			}
			if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Activity))
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(900009));
				return;
			}
			Singleton<MLNAEGGEIGI>.Instance.PBJKCNJGDMP(data.IMBDBDFDNLH, out var _, out var APEJLAGPNBJ);
			if (APEJLAGPNBJ != 0)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(990006));
			}
			else
			{
				if (CPCHHGOFGPK.NADKMOPHAHO())
				{
					return;
				}
				CPCHHGOFGPK.HLOBHDPCLOL();
				HELKEILIGGJ dKMPBDOFJNA = new HELKEILIGGJ
				{
					EGMMPPMFOHG = data.IMBDBDFDNLH
				};
				Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, (int code) =>
				{
					if (code == -1000001)
					{
						_003C_003E4__this.MJMOPEABMOJ(EJEDFDPDJAF.AnniversaryGift);
						PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, _003C_003E4__this.IJDIMJHJOLG);
						Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
					}
				});
			}
		}
	}

	[CompilerGenerated]
	private sealed class ACBDAFIPHCP : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LMJGNPFOAGK _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and F4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				float num = (float)/*Error near IL_0003: Stack underflow*/;
				if ((float)/*Error near IL_0006: Stack underflow*/ > num)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and F4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				float num = (float)/*Error near IL_0003: Stack underflow*/;
				if ((float)/*Error near IL_0006: Stack underflow*/ > num)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public ACBDAFIPHCP(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			LMJGNPFOAGK lMJGNPFOAGK = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(0.5f);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				lMJGNPFOAGK.PNKHGHDDBMC(Vector2.zero);
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	public static uint OEILEEOHFNO = 103u;

	private Canvas NCJNIAKGDKG;

	private uint LNELHJPOFHG;

	private List<Animator> OALDDLDNFNP = new List<Animator>();

	private Action ANJOHJCAHBJ;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MBDILMMLNHD;

	private Text DDMNFKHGCPJ;

	private Text KEMLJCFAFFO;

	private Text OKBDEGHGKBB;

	private Text PMGGIECENPG;

	private Text JHGLGLBCCGJ;

	private Text MCJIFGBNDMA;

	private Text DDGJHILDFBL;

	private Text CJHHIHFEACA;

	private Text LLJCLLKKOLD;

	private Text JKHIPDLJACM;

	private Text LNHJHLABMMC;

	private Text MIDHCNKMJMJ;

	private Text NCIKIPFDKGB;

	private Text JMDJMNLCHML;

	private Text MAFHMENMGKB;

	private Text PNDCIAEAIHM;

	private Text ALECGJNLLNK;

	private Text GDCDGHJDMCP;

	private Text GAFDBGDDMCP;

	private Text DLBIFNJHMLG;

	private Text FEHIBHPHAJI;

	private GFButton KPJIBIJFAEP;

	private GFButton CBAGAAPMDNF;

	private GFButton GGMOOAPGDEF;

	private GFButton LONAPAGEDEP;

	private GFButton OFNBFDNEEEF;

	private GFButton CDHIIFAOCGO;

	private GFButton BDIDNAEMDFD;

	private GFButton IIPDOHCAOFB;

	private GFButton BPPBHHBAOLE;

	private GFButton ALHMGDKMDFE;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private RectTransform HCCCMKBBEIF;

	private RectTransform HLCPHHNFPDO;

	private RectTransform PPJLLJAAKJN;

	private RectTransform LAJMPDNBNJG;

	private RectTransform MKOKLKBGLMO;

	private RectTransform GAFIOMFDJGE;

	private RectTransform CNHCKJEALJP;

	private RectTransform PKLOFMMFDHD;

	private Text IPKKMCNEFKN;

	private Text EGIKCFCIMBD;

	private RectTransform DBLPGCHHCGH;

	private ScrollRect LMENDEHAAFE;

	private Animator FHFMCHFCDOH;

	private Component JINMLBCAIEE;

	private RectTransform ABMNGCFFKCD;

	private RectTransform NJALKCLDKDO;

	private GFButton CJLPPCOELMC;

	private RectTransform BPHOHGJFFDP;

	private Animator NOBOECMMMON;

	private Text BMCFJHDFJCG;

	private Text NCCDDNNOMLL;

	private RectTransform FHFNDPHAJHO;

	private RectTransform HFGHFMJGDEH;

	private Camera CHDILGJOOFN
	{
		get
		{
			_ = 4;
			/*Error near IL_0001: Unknown opcode: 0xE3*/;
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MBDILMMLNHD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time1");
		DDMNFKHGCPJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time2");
		KEMLJCFAFFO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time1_1");
		OKBDEGHGKBB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time2_1");
		PMGGIECENPG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time1_2");
		JHGLGLBCCGJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time2_2");
		MCJIFGBNDMA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time1_3");
		DDGJHILDFBL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time2_3");
		CJHHIHFEACA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time1_4");
		LLJCLLKKOLD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time2_4");
		JKHIPDLJACM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time1_5");
		LNHJHLABMMC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time2_5");
		MIDHCNKMJMJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time1_6");
		NCIKIPFDKGB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time2_6");
		JMDJMNLCHML = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time1_7");
		MAFHMENMGKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time2_7");
		PNDCIAEAIHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tip");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		GDCDGHJDMCP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time1_8");
		GAFDBGDDMCP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time2_8");
		DLBIFNJHMLG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time1_9");
		FEHIBHPHAJI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time2_9");
		KPJIBIJFAEP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SignIn1");
		CBAGAAPMDNF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ClaimAvatar");
		GGMOOAPGDEF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reward");
		LONAPAGEDEP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SignIn2");
		OFNBFDNEEEF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LvGift");
		CDHIIFAOCGO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_FirstRecharge");
		BDIDNAEMDFD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_OptionalGift");
		IIPDOHCAOFB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Gashapon");
		BPPBHHBAOLE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Anniversary1stMain");
		ALHMGDKMDFE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SkinGashapon");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		HLCPHHNFPDO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_1");
		PPJLLJAAKJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_2");
		LAJMPDNBNJG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_3");
		MKOKLKBGLMO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_4");
		GAFIOMFDJGE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_5");
		CNHCKJEALJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_6");
		PKLOFMMFDHD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_7");
		IPKKMCNEFKN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TimeOpen");
		EGIKCFCIMBD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TimeClose");
		DBLPGCHHCGH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Area");
		LMENDEHAAFE = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpContetnList");
		FHFMCHFCDOH = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpSkinGashapon");
		JINMLBCAIEE = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_Sigin1_EndTime");
		ABMNGCFFKCD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_8");
		NJALKCLDKDO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_9");
		CJLPPCOELMC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CouponHint");
		BPHOHGJFFDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Hint");
		NOBOECMMMON = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Coupon");
		BMCFJHDFJCG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time1_10");
		NCCDDNNOMLL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time2_10");
		FHFNDPHAJHO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_10");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
	}

	[IteratorStateMachine(typeof(ACBDAFIPHCP))]
	private IEnumerator JBOMKHJOEFD()
	{
		//yield-return decompiler failed: Could not find currentField
		return new ACBDAFIPHCP(0)
		{
			_003C_003E4__this = this
		};
	}

	protected override void FALCDMCOLAO()
	{
		AJADEGGCNOK();
		OALDDLDNFNP.Clear();
		NCJNIAKGDKG = null;
		base.FALCDMCOLAO();
	}

	private void AJADEGGCNOK()
	{
		LMENDEHAAFE.onValueChanged.RemoveListener(PNKHGHDDBMC);
	}

	private static void FIPBALAHCPI(int EMKDGOKGNDN)
	{
		PlayerPrefs.SetInt("Anniver1st_" + EMKDGOKGNDN + "_" + Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString(), 1);
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			ANJOHJCAHBJ?.Invoke();
		};
		MKFMPMFFOLA.transform.parent.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
	}

	private static bool AKLOJKJOFEA(int EMKDGOKGNDN)
	{
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(EMKDGOKGNDN);
		if (EMKDGOKGNDN == 10304)
		{
			if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Activity))
			{
				return false;
			}
			Singleton<MLNAEGGEIGI>.Instance.PBJKCNJGDMP(dataById.IMBDBDFDNLH, out var _, out var APEJLAGPNBJ);
			return APEJLAGPNBJ == 0;
		}
		switch ((JCGIJKBPIOJ)dataById.PAPJDGEPNMB)
		{
		case JCGIJKBPIOJ.OperateActivity:
		{
			bool flag = true;
			if (dataById.KNEMMMIOCAB != 0)
			{
				JIPGEIIMFKB dataById4 = LKPKEOCIFAI.DNAILGKOLMK.GetDataById(dataById.KNEMMMIOCAB);
				if (dataById4 != null)
				{
					FAFCPDMBAPK dataById5 = LKPKEOCIFAI.FMAENDIFGLI.GetDataById(dataById4.MEEEPLDGHBJ);
					if (dataById5 != null && dataById5.OBHOMLEBHMD != "UIActivityDialog")
					{
						flag = false;
					}
				}
			}
			if (!flag)
			{
				if (!Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(dataById.IMBDBDFDNLH))
				{
					return false;
				}
				return !HGLLAODGAOP(EMKDGOKGNDN);
			}
			if (Singleton<AGGGDPHMFMI>.Instance.AGANGBMGGCI(dataById.IMBDBDFDNLH))
			{
				return false;
			}
			return Singleton<AGGGDPHMFMI>.Instance.HIIEBPJCGFN(dataById.IMBDBDFDNLH);
		}
		case JCGIJKBPIOJ.ThemeActivity:
			if (Singleton<MGAKAMGODCN>.Instance.JLGFPBMFODC(dataById.IMBDBDFDNLH, 0u))
			{
				return true;
			}
			break;
		case JCGIJKBPIOJ.GaChaActivity:
		{
			PPFOGGEBJNC dataById3 = LKPKEOCIFAI.GJLHJFLIMKG.GetDataById(dataById.IMBDBDFDNLH);
			uint num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (dataById3.GINCOJIAGKC > 0 && num2 < dataById3.ACFFDNHHDGH && num2 >= dataById3.GINCOJIAGKC)
			{
				return false;
			}
			return Singleton<HAICIEFCEOB>.Instance.KGJPLIIPIBB(dataById.IMBDBDFDNLH);
		}
		case JCGIJKBPIOJ.StoreActivity:
		{
			KHLHEMECDPM dataById2 = LKPKEOCIFAI.GFPDNAOJING.GetDataById(dataById.IMBDBDFDNLH);
			uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (dataById2.DPNEGCDHJHI > 0 && num < dataById2.MNHAHNPNCGH && num >= dataById2.DPNEGCDHJHI)
			{
				return false;
			}
			break;
		}
		}
		return !HGLLAODGAOP(EMKDGOKGNDN);
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		LNELHJPOFHG = OEILEEOHFNO;
		EAIELJDFLDI();
		PEFEECLIDJG();
		CIBHKKGJLFC();
	}

	private void INMKOGAEEAG(EJEDFDPDJAF EMKDGOKGNDN, EDMDMPHADHM DMLAAAJAFLL)
	{
		KIAPDFAHMOL CS_0024_003C_003E8__locals47 = new KIAPDFAHMOL();
		CS_0024_003C_003E8__locals47.data = DMLAAAJAFLL;
		CS_0024_003C_003E8__locals47._003C_003E4__this = this;
		CS_0024_003C_003E8__locals47.welfareType = EMKDGOKGNDN;
		CS_0024_003C_003E8__locals47.open_time = 0L;
		CS_0024_003C_003E8__locals47.close_time = 0L;
		CS_0024_003C_003E8__locals47.relationTableType = (JCGIJKBPIOJ)CS_0024_003C_003E8__locals47.data.PAPJDGEPNMB;
		switch (CS_0024_003C_003E8__locals47.relationTableType)
		{
		case JCGIJKBPIOJ.OperateActivity:
		{
			IONLBPFBHCB dataById7 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(CS_0024_003C_003E8__locals47.data.IMBDBDFDNLH);
			CS_0024_003C_003E8__locals47.open_time = dataById7.PJGLDKEOBNI;
			CS_0024_003C_003E8__locals47.close_time = dataById7.DPNEGCDHJHI;
			break;
		}
		case JCGIJKBPIOJ.ThemeActivity:
		{
			DALANANJKPD dataById4 = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(CS_0024_003C_003E8__locals47.data.IMBDBDFDNLH);
			KCGABDGICPG dataById5 = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(dataById4.DJLAMPPNPGE[0]);
			FIIHKPPPKLA dataById6 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById5.JCBIJCJMMHJ);
			CS_0024_003C_003E8__locals47.open_time = dataById6.EFEEKGFGNAF();
			CS_0024_003C_003E8__locals47.close_time = dataById6.COCEFBFAFOA();
			break;
		}
		case JCGIJKBPIOJ.GaChaActivity:
		{
			PPFOGGEBJNC dataById3 = LKPKEOCIFAI.GJLHJFLIMKG.GetDataById(CS_0024_003C_003E8__locals47.data.IMBDBDFDNLH);
			CS_0024_003C_003E8__locals47.open_time = dataById3.ACFFDNHHDGH;
			CS_0024_003C_003E8__locals47.close_time = dataById3.GINCOJIAGKC;
			break;
		}
		case JCGIJKBPIOJ.StoreActivity:
		{
			KHLHEMECDPM dataById2 = LKPKEOCIFAI.GFPDNAOJING.GetDataById(CS_0024_003C_003E8__locals47.data.IMBDBDFDNLH);
			CS_0024_003C_003E8__locals47.open_time = dataById2.MNHAHNPNCGH;
			CS_0024_003C_003E8__locals47.close_time = dataById2.DPNEGCDHJHI;
			break;
		}
		case JCGIJKBPIOJ.PlanId:
		{
			FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(CS_0024_003C_003E8__locals47.data.IMBDBDFDNLH);
			CS_0024_003C_003E8__locals47.open_time = dataById.EFEEKGFGNAF();
			CS_0024_003C_003E8__locals47.close_time = dataById.COCEFBFAFOA();
			break;
		}
		default:
			UnityEngine.Debug.LogError($"异常，新增了关联表类型或配置错误, type:{CS_0024_003C_003E8__locals47.data.PAPJDGEPNMB}");
			break;
		}
		CS_0024_003C_003E8__locals47.jumpID = (int)CS_0024_003C_003E8__locals47.data.KNEMMMIOCAB;
		GFButton gFButton = null;
		Text text = null;
		Text text2 = null;
		switch (CS_0024_003C_003E8__locals47.welfareType)
		{
		case EJEDFDPDJAF.AnniversarySignIn:
			gFButton = KPJIBIJFAEP;
			text = MBDILMMLNHD;
			text2 = DDMNFKHGCPJ;
			break;
		case EJEDFDPDJAF.Theme:
			gFButton = BPPBHHBAOLE;
			text = GDCDGHJDMCP;
			text2 = GAFDBGDDMCP;
			PNDCIAEAIHM.text = NJLJGIPKOMP.DPNHHMCGAOC(CS_0024_003C_003E8__locals47.close_time);
			break;
		case EJEDFDPDJAF.GiftFaye:
			gFButton = CBAGAAPMDNF;
			text = KEMLJCFAFFO;
			text2 = OKBDEGHGKBB;
			break;
		case EJEDFDPDJAF.AnniversaryGift:
			OALDDLDNFNP.Add(GGMOOAPGDEF.transform.GetComponent<Animator>());
			MHCKECCEIAH.DCCGIKDBLPO(GGMOOAPGDEF).onClick = (GameObject go) =>
			{
				uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
				if (num < CS_0024_003C_003E8__locals47.open_time)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(272000));
				}
				else if (num >= CS_0024_003C_003E8__locals47.close_time)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(272001));
				}
				else if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Activity))
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(900009));
				}
				else
				{
					Singleton<MLNAEGGEIGI>.Instance.PBJKCNJGDMP(CS_0024_003C_003E8__locals47.data.IMBDBDFDNLH, out var _, out var APEJLAGPNBJ);
					if (APEJLAGPNBJ != 0)
					{
						PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(990006));
					}
					else if (!CPCHHGOFGPK.NADKMOPHAHO())
					{
						CPCHHGOFGPK.HLOBHDPCLOL();
						HELKEILIGGJ dKMPBDOFJNA = new HELKEILIGGJ
						{
							EGMMPPMFOHG = CS_0024_003C_003E8__locals47.data.IMBDBDFDNLH
						};
						Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, (int code) =>
						{
							if (code == -1000001)
							{
								CS_0024_003C_003E8__locals47._003C_003E4__this.MJMOPEABMOJ(EJEDFDPDJAF.AnniversaryGift);
								PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, CS_0024_003C_003E8__locals47._003C_003E4__this.IJDIMJHJOLG);
								Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
							}
						});
					}
				}
			};
			text = PMGGIECENPG;
			text2 = JHGLGLBCCGJ;
			break;
		case EJEDFDPDJAF.SkinGacha:
			gFButton = ALHMGDKMDFE;
			text = DLBIFNJHMLG;
			text2 = FEHIBHPHAJI;
			OALDDLDNFNP.Add(FHFMCHFCDOH);
			break;
		case EJEDFDPDJAF.OptionalRoleGacha:
			gFButton = IIPDOHCAOFB;
			text = JMDJMNLCHML;
			text2 = MAFHMENMGKB;
			break;
		case EJEDFDPDJAF.AnniversarySignIn2:
			gFButton = LONAPAGEDEP;
			text = MCJIFGBNDMA;
			text2 = DDGJHILDFBL;
			break;
		case EJEDFDPDJAF.Gift1:
			gFButton = OFNBFDNEEEF;
			text = CJHHIHFEACA;
			text2 = LLJCLLKKOLD;
			break;
		case EJEDFDPDJAF.OptionalGift:
			gFButton = BDIDNAEMDFD;
			text = MIDHCNKMJMJ;
			text2 = NCIKIPFDKGB;
			break;
		case EJEDFDPDJAF.Coupon:
			NOBOECMMMON.SetBool("Locked", value: true);
			gFButton = CJLPPCOELMC;
			text = BMCFJHDFJCG;
			text2 = NCCDDNNOMLL;
			break;
		}
		if (CS_0024_003C_003E8__locals47.close_time != 0L)
		{
			text2.transform.parent.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			if (text != null)
			{
				text.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals47.open_time);
			}
			if (text != null)
			{
				text2.text = OOIIANCJLMP((uint)CS_0024_003C_003E8__locals47.close_time);
			}
		}
		else
		{
			text2.transform.parent.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		}
		if (!(gFButton != null))
		{
			return;
		}
		Animator component = gFButton.transform.GetComponent<Animator>();
		if (component != null)
		{
			OALDDLDNFNP.Add(component);
		}
		MHCKECCEIAH.DCCGIKDBLPO(gFButton).onClick = (GameObject go) =>
		{
			if (CS_0024_003C_003E8__locals47.close_time != 0L)
			{
				uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
				if (num < CS_0024_003C_003E8__locals47.open_time)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(272000));
					return;
				}
				if (num >= CS_0024_003C_003E8__locals47.close_time)
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(272001));
					return;
				}
			}
			if (CS_0024_003C_003E8__locals47.relationTableType == JCGIJKBPIOJ.OperateActivity && !Singleton<AGGGDPHMFMI>.Instance.OEDNIKCDIDN(CS_0024_003C_003E8__locals47.data.IMBDBDFDNLH))
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(272001));
			}
			else
			{
				FIPBALAHCPI((int)CS_0024_003C_003E8__locals47.welfareType);
				if (CS_0024_003C_003E8__locals47.relationTableType == JCGIJKBPIOJ.PlanId)
				{
					CS_0024_003C_003E8__locals47._003C_003E4__this.MJMOPEABMOJ(CS_0024_003C_003E8__locals47.welfareType);
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260364));
				}
				else
				{
					Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(CS_0024_003C_003E8__locals47.jumpID);
				}
			}
		};
	}

	private void CIBHKKGJLFC()
	{
		LMENDEHAAFE.horizontalNormalizedPosition = 0f;
		OLNBBCAONFF dataById = LKPKEOCIFAI.EGDBLNPADIB.GetDataById(LNELHJPOFHG);
		IPKKMCNEFKN.text = OOIIANCJLMP((uint)dataById.ACFFDNHHDGH);
		EGIKCFCIMBD.text = OOIIANCJLMP((uint)dataById.EIDLLAIHCCC);
		try
		{
			for (EJEDFDPDJAF eJEDFDPDJAF = EJEDFDPDJAF.AnniversarySignIn; eJEDFDPDJAF < EJEDFDPDJAF.End; eJEDFDPDJAF++)
			{
				EDMDMPHADHM dataById2 = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById((long)eJEDFDPDJAF);
				INMKOGAEEAG(eJEDFDPDJAF, dataById2);
			}
		}
		catch (Exception message)
		{
			UnityEngine.Debug.LogError(message);
		}
		MAIFJPCNBGP();
		GAAFJEFCEMP();
	}

	public LMJGNPFOAGK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null && BLBAOLKJKLI.CEGOMBCLFEM is EOICJMJAIJO eOICJMJAIJO)
		{
			ANJOHJCAHBJ = eOICJMJAIJO.JFPNLPHGMGC;
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		BPHOHGJFFDP.KJKHOEOBEPE(HFGHFMJGDEH.anchoredPosition.x + HFGHFMJGDEH.rect.width - 200f > EANLGNOHIBE.GetComponent<RectTransform>().rect.width);
	}

	private static bool HGLLAODGAOP(int EMKDGOKGNDN)
	{
		return PlayerPrefs.GetInt("Anniver1st_" + EMKDGOKGNDN + "_" + Singleton<AccountNetCmdHandler>.Instance.GetUID().ToString()) != 0;
	}

	[CompilerGenerated]
	private void AMBIDNHGJMB(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		ANJOHJCAHBJ?.Invoke();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		IJDIMJHJOLG();
		PNKHGHDDBMC(Vector2.zero);
		EBPOFLJGDIC.StartCoroutine(JBOMKHJOEFD());
		MAIFJPCNBGP();
	}

	private void PNKHGHDDBMC(Vector2 BLPHMCDJGKI)
	{
		Transform transform = DBLPGCHHCGH.transform;
		while (NCJNIAKGDKG == null && transform != null)
		{
			NCJNIAKGDKG = transform.GetComponent<Canvas>();
			transform = transform.parent;
		}
		if (!(NCJNIAKGDKG != null))
		{
			return;
		}
		Vector2 vector = CHDILGJOOFN.WorldToScreenPoint(DBLPGCHHCGH.transform.TransformPoint(DBLPGCHHCGH.rect.min));
		Vector2 vector2 = CHDILGJOOFN.WorldToScreenPoint(DBLPGCHHCGH.transform.TransformPoint(DBLPGCHHCGH.rect.max));
		for (int i = 0; i < OALDDLDNFNP.Count; i++)
		{
			Animator animator = OALDDLDNFNP.get_Item(i);
			if (!(animator == null))
			{
				Vector2 vector3 = CHDILGJOOFN.WorldToScreenPoint(animator.transform.position);
				bool flag = vector3.x > vector.x && vector3.x < vector2.x;
				if (flag != animator.GetBool("Switch"))
				{
					animator.SetBool("Switch", flag);
				}
			}
		}
	}

	private void IJDIMJHJOLG()
	{
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10304L);
		Singleton<MLNAEGGEIGI>.Instance.PBJKCNJGDMP(dataById.IMBDBDFDNLH, out var _, out var APEJLAGPNBJ);
		GGMOOAPGDEF.transform.GetComponent<Animator>().SetBool("Locked", APEJLAGPNBJ == 0);
	}

	private void MJMOPEABMOJ(EJEDFDPDJAF EMKDGOKGNDN)
	{
		RectTransform rectTransform = null;
		switch (EMKDGOKGNDN)
		{
		case EJEDFDPDJAF.AnniversarySignIn:
			rectTransform = HCCCMKBBEIF;
			break;
		case EJEDFDPDJAF.Theme:
			rectTransform = CNHCKJEALJP;
			break;
		case EJEDFDPDJAF.GiftFaye:
			rectTransform = NJALKCLDKDO;
			break;
		case EJEDFDPDJAF.AnniversaryGift:
			rectTransform = ABMNGCFFKCD;
			break;
		case EJEDFDPDJAF.SkinGacha:
			rectTransform = PKLOFMMFDHD;
			break;
		case EJEDFDPDJAF.OptionalRoleGacha:
			rectTransform = GAFIOMFDJGE;
			break;
		case EJEDFDPDJAF.AnniversarySignIn2:
			rectTransform = HLCPHHNFPDO;
			break;
		case EJEDFDPDJAF.Gift1:
			rectTransform = PPJLLJAAKJN;
			break;
		case EJEDFDPDJAF.OptionalGift:
			rectTransform = MKOKLKBGLMO;
			break;
		case EJEDFDPDJAF.Coupon:
			rectTransform = FHFNDPHAJHO;
			break;
		}
		if (!(rectTransform == null))
		{
			rectTransform.parent.gameObject.KLCJCELOAKB(AKLOJKJOFEA((int)EMKDGOKGNDN));
		}
	}

	private void GAAFJEFCEMP()
	{
		EDMDMPHADHM dataById = LKPKEOCIFAI.DHIIEDMOJIH.GetDataById(10303L);
		if (Singleton<MMDKDKCBNDC>.Instance.HADLJHNHFNC == dataById.IMBDBDFDNLH)
		{
			return;
		}
		Singleton<MMDKDKCBNDC>.Instance.GGDHHMDEAAP(dataById.IMBDBDFDNLH, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
			{
				MJMOPEABMOJ(EJEDFDPDJAF.GiftFaye);
			}
		});
	}

	private void PEFEECLIDJG()
	{
		LMENDEHAAFE.onValueChanged.AddListener(PNKHGHDDBMC);
	}

	[CompilerGenerated]
	private void KHFAJLEDELJ(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
		{
			MJMOPEABMOJ(EJEDFDPDJAF.GiftFaye);
		}
	}

	public static bool HIIEBPJCGFN()
	{
		for (EJEDFDPDJAF eJEDFDPDJAF = EJEDFDPDJAF.AnniversarySignIn; eJEDFDPDJAF < EJEDFDPDJAF.End; eJEDFDPDJAF++)
		{
			if (AKLOJKJOFEA((int)eJEDFDPDJAF))
			{
				return true;
			}
		}
		return false;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void MAIFJPCNBGP()
	{
		for (EJEDFDPDJAF eJEDFDPDJAF = EJEDFDPDJAF.AnniversarySignIn; eJEDFDPDJAF < EJEDFDPDJAF.End; eJEDFDPDJAF++)
		{
			MJMOPEABMOJ(eJEDFDPDJAF);
		}
	}

	private string OOIIANCJLMP(uint DJBGJECPPLA)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAF*/;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}
