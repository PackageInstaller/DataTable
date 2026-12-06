using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GOOLPHGCHEM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class IKCGGKCGPBK
	{
		public int itemIndex;

		public GOOLPHGCHEM _003C_003E4__this;

		internal void APMBEONJPEJ(GameObject go)
		{
			_003C_003E4__this.BBHGCOOAMNI(itemIndex);
		}

		public IKCGGKCGPBK()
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

		internal void JOPPMAAJAAG(GameObject go)
		{
			_003C_003E4__this.JANJCJEIHJC(itemIndex);
		}
	}

	[CompilerGenerated]
	private sealed class GCOODNGKCCB
	{
		public uint curChapterId;

		public GOOLPHGCHEM _003C_003E4__this;

		internal void LFKFCJNMFHL(object o)
		{
			AMHABFANAKA dataById = LKPKEOCIFAI.OLDIKGIMAAI.GetDataById(curChapterId);
			if (dataById.LBLIKHCKFBE == 1)
			{
				PDOCNHDPILG.LKIEPGNONHF(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(193013), dataById.INBEPFFJIJG, dataById.LOFOELMBDBM.EFBNCCHMFCE));
			}
			PlayerPrefs.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}HardChapterUnlock", (int)curChapterId);
			_003C_003E4__this.CEODOPBHNMG = false;
			_003C_003E4__this.BJKJLDGBGOL();
		}

		public GCOODNGKCCB()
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

	private List<AMHABFANAKA> NDOLAIGDBJH = new List<AMHABFANAKA>();

	private List<GJPCFOPJDBJ> IIHKEDFFOMI = new List<GJPCFOPJDBJ>();

	private GJPCFOPJDBJ MLONBEDCFJL;

	private EHIHILENOFC CBNEOJPKMCF;

	private int MNHANGELNJE;

	private int AGEHGMOPCHJ;

	private int GFIKEPMPAGN;

	private int OLKIMGIIPKB;

	private uint CGJDEJBEFDC;

	private uint OBDCJJGFLDA;

	private bool MJICNOEIPCL;

	private static readonly int GGKJCGLJEKO = Animator.StringToHash("Switch");

	private bool CEODOPBHNMG;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform DFEJNGCDMDK;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private RectTransform FOOKMECADEC;

	private RectTransform IBJOCGEIPMH;

	private Text OMGLINPOJFI;

	private RectTransform HEJOOMNFOPO;

	private RectTransform OBOEPKHJEBJ;

	private Animator BDOHHLOOFPP;

	private RectTransform NKIPNGIMNAI;

	private RectTransform ENBLCMDFKPD;

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void GMBBGOLPEIK()
	{
		OBDCJJGFLDA = CGJDEJBEFDC - Singleton<KILGDGPEMBF>.Instance.KPCMPBNGIAI;
		OMGLINPOJFI.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(112016), OBDCJJGFLDA, CGJDEJBEFDC);
	}

	private void KOCKIABJONC(GJPCFOPJDBJ OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.MLAEJJNBIAI)
		{
			uint num = OIAPNLFMIFI.JPCDKDEOKMG.IHCHOJFOAAJ;
			if (OIAPNLFMIFI.FODBJDFHHJC)
			{
				Singleton<AccountNetCmdHandler>.Instance.IEFNOKCGEIB(num);
				OIAPNLFMIFI.FODBJDFHHJC = false;
			}
			if (OIAPNLFMIFI.IFNELIBFAFL)
			{
				PlayerPrefs.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_ChapterNewUnlockRedPointKey_{num}", 1);
				OIAPNLFMIFI.IFNELIBFAFL = false;
			}
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIHardChapterDetailPanel, new CPJMPOBKCPC.EBKJJNAKCDL
			{
				HLGOBEKGCCA = num,
				JOFKANPGNHN = 32
			});
		}
	}

	private void BJKJLDGBGOL()
	{
		GCOODNGKCCB CS_0024_003C_003E8__locals9 = new GCOODNGKCCB();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		if (!MJICNOEIPCL)
		{
			return;
		}
		CS_0024_003C_003E8__locals9.curChapterId = 0u;
		int num = PlayerPrefs.GetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}HardChapterUnlock");
		for (int i = 0; i < NDOLAIGDBJH.Count; i++)
		{
			AMHABFANAKA aMHABFANAKA = NDOLAIGDBJH.get_Item(i);
			bool flag = Singleton<KILGDGPEMBF>.Instance.HPCAGCJFPHN(aMHABFANAKA.IHCHOJFOAAJ);
			if ((Singleton<ANLAMDLLMCM>.Instance.GPMNADGHKBE(aMHABFANAKA.IHCHOJFOAAJ) & flag) && aMHABFANAKA.IHCHOJFOAAJ > num)
			{
				CS_0024_003C_003E8__locals9.curChapterId = aMHABFANAKA.IHCHOJFOAAJ;
				break;
			}
		}
		if (CS_0024_003C_003E8__locals9.curChapterId != 0)
		{
			CEODOPBHNMG = num != CS_0024_003C_003E8__locals9.curChapterId;
		}
		AGJAEHJDOFL();
		if (!CEODOPBHNMG)
		{
			return;
		}
		JMNKAHAFJKC(0.7f, (object o) =>
		{
			AMHABFANAKA dataById = LKPKEOCIFAI.OLDIKGIMAAI.GetDataById(CS_0024_003C_003E8__locals9.curChapterId);
			if (dataById.LBLIKHCKFBE == 1)
			{
				PDOCNHDPILG.LKIEPGNONHF(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(193013), dataById.INBEPFFJIJG, dataById.LOFOELMBDBM.EFBNCCHMFCE));
			}
			PlayerPrefs.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}HardChapterUnlock", (int)CS_0024_003C_003E8__locals9.curChapterId);
			CS_0024_003C_003E8__locals9._003C_003E4__this.CEODOPBHNMG = false;
			CS_0024_003C_003E8__locals9._003C_003E4__this.BJKJLDGBGOL();
		});
	}

	[CompilerGenerated]
	private void FNECLAICOPH(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JLMFMPLFJFL();
		NDOLAIGDBJH = LKPKEOCIFAI.OLDIKGIMAAI.GetList();
		MNHANGELNJE = Mathf.CeilToInt((float)NDOLAIGDBJH.Count / 5f);
		AGEHGMOPCHJ = (int)Singleton<ANLAMDLLMCM>.Instance.KDDGGPGNAAF;
		GFIKEPMPAGN = -1;
		OLKIMGIIPKB = 6;
		CBNEOJPKMCF = new EHIHILENOFC(FOOKMECADEC);
		BGHDKLHLGAE();
		CGJDEJBEFDC = LKPKEOCIFAI.HJEOEEHIBHG.EGADMDJBLPI;
		OBDCJJGFLDA = CGJDEJBEFDC;
		HEJOOMNFOPO.gameObject.SetActive(CGJDEJBEFDC != 0);
		GMBBGOLPEIK();
		BFMLDBBMELJ();
		AGJAEHJDOFL();
		CBNEOJPKMCF.PCADGMCDCHB();
	}

	private void BFMLDBBMELJ()
	{
		for (int i = 1; i <= OLKIMGIIPKB; i++)
		{
			GJPCFOPJDBJ item = new GJPCFOPJDBJ(DFEJNGCDMDK.Find($"Root/GrpChapterSelection{i}"));
			IIHKEDFFOMI.Add(item);
		}
	}

	private void JLMFMPLFJFL()
	{
		if (!Singleton<ANLAMDLLMCM>.Instance.HNBBJMBNEAE())
		{
			PlayerPrefs.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}DifficultSystem", 1);
		}
	}

	private void BGHDKLHLGAE()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		CBNEOJPKMCF.FEJIFPHPEGM((GameObject PJIBLJBPEAO) =>
		{
			MHLBNNHMPOG(-1);
		});
		CBNEOJPKMCF.COLOPNEGPOD((GameObject PJIBLJBPEAO) =>
		{
			MHLBNNHMPOG(1);
		});
		CBNEOJPKMCF.EINGKOKPMLD(() => AGEHGMOPCHJ > 1);
		CBNEOJPKMCF.OCLLDACDFED(() => AGEHGMOPCHJ < MNHANGELNJE);
	}

	protected override void BLCJCOKPOPD()
	{
		base.BLCJCOKPOPD();
		Singleton<ANLAMDLLMCM>.Instance.BDPBKOFBOMJ((uint)AGEHGMOPCHJ);
	}

	[CompilerGenerated]
	private bool AKJIOHDELKN()
	{
		return AGEHGMOPCHJ > 1;
	}

	private void JANJCJEIHJC(int FBLOLLOFEGM, bool APMNNFNDPJK = false)
	{
		GJPCFOPJDBJ gJPCFOPJDBJ = IIHKEDFFOMI.get_Item(FBLOLLOFEGM - 1);
		if (!gJPCFOPJDBJ.MLAEJJNBIAI)
		{
			if (!APMNNFNDPJK)
			{
				PDOCNHDPILG.DLPJCGHFIBL(gJPCFOPJDBJ.LHABAMLPKKE());
			}
		}
		else if (!gJPCFOPJDBJ.HOELENKDIFN)
		{
			if (!APMNNFNDPJK)
			{
				AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(gJPCFOPJDBJ.OENJFOPDLBM());
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(103031), dataById.JJDBINEHHEK));
			}
		}
		else
		{
			KOCKIABJONC(gJPCFOPJDBJ);
		}
	}

	private void MHLBNNHMPOG(int NLICIHAFMDA)
	{
		AGEHGMOPCHJ += NLICIHAFMDA;
		AGEHGMOPCHJ = Mathf.Clamp(AGEHGMOPCHJ, 1, MNHANGELNJE);
		AGJAEHJDOFL(CAIHPBAGPOP: true);
	}

	private void BBHGCOOAMNI(int FBLOLLOFEGM)
	{
		GJPCFOPJDBJ gJPCFOPJDBJ = IIHKEDFFOMI.get_Item(FBLOLLOFEGM);
		gJPCFOPJDBJ.GHMPEKMPECH();
		if (gJPCFOPJDBJ.OLPLGBLGLOI)
		{
			if (OBDCJJGFLDA == 0)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(193024));
			}
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(193014));
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		MJICNOEIPCL = false;
	}

	private void AGJAEHJDOFL(bool CAIHPBAGPOP = false)
	{
		if (CAIHPBAGPOP)
		{
			BDOHHLOOFPP.SetTrigger(GGKJCGLJEKO);
		}
		MLONBEDCFJL = null;
		int num = AGEHGMOPCHJ * 5;
		num = ((num > NDOLAIGDBJH.Count) ? NDOLAIGDBJH.Count : num);
		int num2 = 5 * (AGEHGMOPCHJ - 1);
		int num3 = num2 + 5;
		for (int i = 0; i < IIHKEDFFOMI.Count; i++)
		{
			int num4 = i + 1;
			IIHKEDFFOMI.get_Item(i).AGHHMENBCAK(num4 <= num3 && num4 > num2);
		}
		for (int j = num2; j < num3; j++)
		{
			IKCGGKCGPBK CS_0024_003C_003E8__locals8 = new IKCGGKCGPBK();
			CS_0024_003C_003E8__locals8._003C_003E4__this = this;
			CS_0024_003C_003E8__locals8.itemIndex = j + 1;
			if (CS_0024_003C_003E8__locals8.itemIndex <= IIHKEDFFOMI.Count)
			{
				GJPCFOPJDBJ gJPCFOPJDBJ = IIHKEDFFOMI.get_Item(CS_0024_003C_003E8__locals8.itemIndex - 1);
				AMHABFANAKA aMHABFANAKA = NDOLAIGDBJH.get_Item(j);
				gJPCFOPJDBJ.AGHHMENBCAK(IDJOLHPECMD: true);
				bool flag = Singleton<KILGDGPEMBF>.Instance.HPCAGCJFPHN(aMHABFANAKA.IHCHOJFOAAJ);
				bool flag2 = Singleton<ANLAMDLLMCM>.Instance.GPMNADGHKBE(aMHABFANAKA.IHCHOJFOAAJ) & flag;
				gJPCFOPJDBJ.PKBKGFGNFBL(aMHABFANAKA);
				gJPCFOPJDBJ.MPHBCDMLDIK(OBDCJJGFLDA);
				gJPCFOPJDBJ.HHJFKIFEALP(flag2);
				MHCKECCEIAH.DCCGIKDBLPO(gJPCFOPJDBJ.NKMCDPPKOMH()).onClick = (GameObject go) =>
				{
					CS_0024_003C_003E8__locals8._003C_003E4__this.JANJCJEIHJC(CS_0024_003C_003E8__locals8.itemIndex);
				};
				MHCKECCEIAH.DCCGIKDBLPO(gJPCFOPJDBJ.KBPDDCHCABL()).onClick = (GameObject go) =>
				{
					CS_0024_003C_003E8__locals8._003C_003E4__this.BBHGCOOAMNI(CS_0024_003C_003E8__locals8.itemIndex);
				};
				bool flag3 = !flag2 && MLONBEDCFJL == null;
				if (flag3)
				{
					MLONBEDCFJL = gJPCFOPJDBJ;
				}
				gJPCFOPJDBJ.LMPIBIKGHIH(flag3);
				gJPCFOPJDBJ.EPPIPHOEEOE();
			}
		}
		OBOEPKHJEBJ.gameObject.SetActive(num3 > num);
		CBNEOJPKMCF.MNEMIAPDEKD();
		bool active = PLMLNKEDIMI(1);
		ENBLCMDFKPD.gameObject.SetActive(active);
		bool active2 = PLMLNKEDIMI(-1);
		NKIPNGIMNAI.gameObject.SetActive(active2);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DFEJNGCDMDK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Center");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		FOOKMECADEC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_ViewSwitch");
		IBJOCGEIPMH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Bottom");
		OMGLINPOJFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TotalRaidNum");
		HEJOOMNFOPO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Times");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		BDOHHLOOFPP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Self");
		NKIPNGIMNAI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPointL");
		ENBLCMDFKPD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPointR");
	}

	[CompilerGenerated]
	private void KAJLLCJNOOL(GameObject PJIBLJBPEAO)
	{
		MHLBNNHMPOG(1);
	}

	public GOOLPHGCHEM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	[CompilerGenerated]
	private void POPBDOPAEPD(GameObject PJIBLJBPEAO)
	{
		MHLBNNHMPOG(-1);
	}

	[CompilerGenerated]
	private void GGMEFFDFDFE(object BPHHALPPCME)
	{
		MJICNOEIPCL = true;
		BJKJLDGBGOL();
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		GMBBGOLPEIK();
		BJKJLDGBGOL();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		MJICNOEIPCL = true;
		for (int i = 0; i < 5; i++)
		{
			Animator animator = IIHKEDFFOMI.get_Item(i).HLAGFBCMFPI();
			animator.Update(10f);
			animator.Update(10f);
			animator.Update(0.1f);
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		GMBBGOLPEIK();
		JMNKAHAFJKC(0.5f, (object BPHHALPPCME) =>
		{
			MJICNOEIPCL = true;
			BJKJLDGBGOL();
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

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private bool LGHKOBNEOMD()
	{
		return AGEHGMOPCHJ < MNHANGELNJE;
	}

	private bool PLMLNKEDIMI(int NLICIHAFMDA)
	{
		int num = AGEHGMOPCHJ + NLICIHAFMDA;
		int num2 = 0;
		if (num >= 1 && num <= MNHANGELNJE)
		{
			int num3 = num * 5;
			num3 = ((num3 > NDOLAIGDBJH.Count) ? NDOLAIGDBJH.Count : num3);
			int num4 = 5 * (num - 1);
			int num5 = num4 + 5;
			num5 = ((num5 > num3) ? num3 : num5);
			for (int i = num4; i < num5; i++)
			{
				AMHABFANAKA aMHABFANAKA = NDOLAIGDBJH.get_Item(i);
				uint num6 = aMHABFANAKA.IHCHOJFOAAJ;
				bool flag = true;
				for (int j = 0; j < aMHABFANAKA.AKJFLNJEBCF.Count; j++)
				{
					if (!Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(aMHABFANAKA.AKJFLNJEBCF[j]))
					{
						flag = false;
					}
				}
				bool flag2 = Singleton<AccountNetCmdHandler>.Instance.GetLevel() >= aMHABFANAKA.JJDBINEHHEK;
				bool flag3 = Singleton<ANLAMDLLMCM>.Instance.IFFCBAACGOF(num6) != 0;
				bool flag4 = Singleton<KILGDGPEMBF>.Instance.PMNKEIMHDFI(num6);
				bool flag5 = Singleton<ANLAMDLLMCM>.Instance.DAKEIJFBBBD(num6);
				if ((flag3 | flag4 | flag5) && flag && flag2)
				{
					num2++;
				}
			}
		}
		return num2 > 0;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}
}
