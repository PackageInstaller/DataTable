using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IHNEHIMOPEC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class CKPPMGAPAMG
	{
		public DJPFBGFCPHG.KGEOOMPPDFE JDHFDOCGBMJ;

		public bool LKOGFAPPGEP;

		public CKPPMGAPAMG()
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

	private DJPFBGFCPHG.KGEOOMPPDFE OFLFFNOBGLD;

	private AABOCAELEDE DCCGOALCGOO;

	private bool FBCEHNJIHEH;

	private int FJPHCKNOLDO;

	private List<uint> ELKDCIDLILK = new List<uint>();

	private List<Transform> NICEAOLGLFM = new List<Transform>();

	private List<uint> IKMCCENEPAP = new List<uint>();

	private List<uint> PDBBELNBHMO = new List<uint>();

	private List<uint> EIEFALPHOGC = new List<uint>();

	private PNNLADICLEM OPKOMAMKOFM;

	private GEHFOOKPGAI BPDAGJGEOKI;

	private List<NPHDKEMIOIC> EMLCAEGLFDL = new List<NPHDKEMIOIC>();

	private List<NPHDKEMIOIC> JKMDEOBHFLL = new List<NPHDKEMIOIC>();

	private List<NPHDKEMIOIC> AKJEHKOJJNH = new List<NPHDKEMIOIC>();

	private const uint JNPFKJJLAFE = 5u;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button NJFFKACCHID;

	private Button GNMDPCKDLIC;

	private RectTransform PFBABGBJCEC;

	private Text FEPCBPFKOEC;

	private Text LFFONDCMKCH;

	private RectTransform EGJPFLGCDAL;

	private RectTransform GBOPMKNFKLN;

	private RectTransform BNADOGNKBNI;

	private Text PGNJGOFEKHH;

	private RectTransform ONOJDJIMIOI;

	private Text MBDILMMLNHD;

	private Text CACFOENHGOB;

	private RectTransform BPHMCIPFHJH;

	private Text DDMNFKHGCPJ;

	private Text GELHFCNDIFB;

	private RectTransform HMPDDAFECDN;

	private Text EHGFKIENAKF;

	private GFButton GGMOOAPGDEF;

	private RectTransform DMIKCECDGDC;

	private RectTransform BJDKKBHOBPJ;

	private RectTransform FOCFJHAFIMD;

	private RectTransform NHFGKEAOLAF;

	private RectTransform FGOBLOOAKDB;

	private Text IKEKNMOBAGK;

	private SmoothMask DCDGMPGPJHJ;

	private ScrollListChild GFAHBNKEDAL;

	private ScrollListChild GNFIAJLCKHA;

	private ScrollListChild DBPINPEEJLA;

	private ScrollListChild BLNKMILBMFF;

	private RectTransform MKHIDAGGAKH;

	private Button NMLEDDFACCG;

	private RectTransform BJMKDCDECLB;

	private RectTransform IHHLEABFOGE;

	private RectTransform DDIHNIFCKCP;

	private GFButton HBKIENBOAFH;

	private Text BALPIFAECBK;

	private Animator KNLOEPNJDIK;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ELKDCIDLILK = Singleton<DJPFBGFCPHG>.Instance.OAPOALMCGGM();
		FJPHCKNOLDO = ELKDCIDLILK.Count - 1;
		if (Singleton<DJPFBGFCPHG>.Instance.LFLJDDMIPHP() == null)
		{
			FBCEHNJIHEH = false;
		}
		HJOMJBKODMC();
		DJMENECNOFL();
		BLNADMDHGNK();
	}

	private void EDDDMKHKHEM(GameObject PJIBLJBPEAO)
	{
		CBLHNAADKHA.JPNOHNAHJDF();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public bool IAKOBPHBMBG()
	{
		if (ELKDCIDLILK.Count <= 1 || FJPHCKNOLDO == 0)
		{
			return false;
		}
		int num = FJPHCKNOLDO;
		while (num > 0)
		{
			num--;
			uint aLILHFIFOGH = Singleton<DJPFBGFCPHG>.Instance.MGNFANHMHDK(ELKDCIDLILK.get_Item(num));
			if (Singleton<DJPFBGFCPHG>.Instance.HOBAOCDBFCL(aLILHFIFOGH, ELKDCIDLILK.get_Item(num)).Count > 0)
			{
				return true;
			}
			if (Singleton<DJPFBGFCPHG>.Instance.MFANCJEHAIP(ELKDCIDLILK.get_Item(num)))
			{
				return true;
			}
		}
		return false;
	}

	private void PKNOHHGCDKA(GameObject PJIBLJBPEAO)
	{
		OFLFFNOBGLD = DJPFBGFCPHG.KGEOOMPPDFE.WorldQuest;
		FJPHCKNOLDO = ELKDCIDLILK.Count - 1;
		BLNADMDHGNK();
		KNLOEPNJDIK.SetTrigger("Switch");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	[CompilerGenerated]
	private bool AMPIDMAOOOC()
	{
		return FJPHCKNOLDO < ELKDCIDLILK.Count - 1;
	}

	private void HJOMJBKODMC()
	{
		NLHEFBAELJH.HNHNMLLJGOI(ELNDJNFKFON);
		NJFFKACCHID.HNHNMLLJGOI(PKNOHHGCDKA);
		GNMDPCKDLIC.HNHNMLLJGOI(NBDHEHKCDKM);
		GGMOOAPGDEF.HNHNMLLJGOI(JFNODGJEAMI);
		NMLEDDFACCG.HNHNMLLJGOI(BBBDNDNIHNJ);
		HBKIENBOAFH.HNHNMLLJGOI(EDDDMKHKHEM);
		MLMKNPCIAIB(HEODNAMEOGK.OnWorldQuestRefresh, BNCPMPOMLNB);
		if (DCCGOALCGOO == null)
		{
			DCCGOALCGOO = new AABOCAELEDE(PFBABGBJCEC);
		}
		DCCGOALCGOO.FEJIFPHPEGM(CCPAPKGJGFM);
		DCCGOALCGOO.COLOPNEGPOD(CNHAJLFHDOG);
		DCCGOALCGOO.EINGKOKPMLD(() => FJPHCKNOLDO > 0);
		DCCGOALCGOO.OCLLDACDFED(() => FJPHCKNOLDO < ELKDCIDLILK.Count - 1);
	}

	private void BLNADMDHGNK()
	{
		HDELGMBNCLE();
		CFFGGIFIPIA();
		switch (OFLFFNOBGLD)
		{
		case DJPFBGFCPHG.KGEOOMPPDFE.WorldQuest:
			OEMEGGNMFBH();
			DCCGOALCGOO.MNEMIAPDEKD();
			DCCGOALCGOO.KHKDFHCDADJ(IAKOBPHBMBG());
			DCCGOALCGOO.OCFEDDOAMEM(GFFJADBLFPG());
			break;
		case DJPFBGFCPHG.KGEOOMPPDFE.DailyQuest:
			DEEGHBEGGJG();
			break;
		}
		DMIKCECDGDC.KJKHOEOBEPE(Singleton<DJPFBGFCPHG>.Instance.MFANCJEHAIP(ELKDCIDLILK.get_Item(FJPHCKNOLDO)));
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void JFNODGJEAMI(GameObject PJIBLJBPEAO)
	{
		uint num = ELKDCIDLILK.get_Item(FJPHCKNOLDO);
		if (Singleton<DJPFBGFCPHG>.Instance.MFANCJEHAIP(num))
		{
			Singleton<DJPFBGFCPHG>.Instance.LGDLOAJHIKB(5u, OPKOMAMKOFM.IHCHOJFOAAJ, new RepeatedField<uint>(), (int errCode) =>
			{
				//IL_0015: Unknown result type (might be due to invalid IL or missing references)
				//IL_0019: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					if (/*Error near IL_0018: Stack underflow*/ < checked(/*Error near IL_0016: Stack underflow*/ + /*Error near IL_0016: Stack underflow*/))
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_001f: Stack underflow*/ < /*Error near IL_001a: Stack underflow*// 8)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error: End of method reached without returning.*/;
				}
				/*Error near IL_0002: Not a type handle*/;
			});
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarRankRewardDialog, num);
		}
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

	private void CFFGGIFIPIA()
	{
		uint num = ELKDCIDLILK.get_Item(FJPHCKNOLDO);
		GGCJNLGIJMO dataById = LKPKEOCIFAI.MPGNODMMEAI.GetDataById(num);
		if (dataById != null)
		{
			FEPCBPFKOEC.text = dataById.OFMPDOCELNF.EFBNCCHMFCE;
			uint num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (num2 >= dataById.ACFFDNHHDGH && num2 < dataById.GINCOJIAGKC)
			{
				LFFONDCMKCH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(108146), DKPKAKAEJLO.FGFEBGGJAKA((uint)(int)dataById.GINCOJIAGKC - num2));
			}
			else
			{
				LFFONDCMKCH.text = HOMJKCMHFCE.OEFJKLGKDEC(399518);
			}
		}
		List<uint> list = Singleton<DJPFBGFCPHG>.Instance.GPEEILBNGFE(num);
		PGNJGOFEKHH.text = Singleton<DJPFBGFCPHG>.Instance.JPFIHIEEFAA(list.get_Item(0), num);
		float num3 = Singleton<DJPFBGFCPHG>.Instance.MJIELEJMFKF(list.get_Item(0), num);
		ONOJDJIMIOI.KJKHOEOBEPE(num3 >= 1f);
		EGJPFLGCDAL.localScale = DBLFAAICAOI(num3) * Vector3.one;
		if (num3 >= 1f)
		{
			DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(Singleton<DJPFBGFCPHG>.Instance.NHNFIGFOCKK(list.get_Item(0), num).MCGICLOLOFP);
			MBDILMMLNHD.text = dateTime.ToString("MM/dd HH:mm");
		}
		CACFOENHGOB.text = Singleton<DJPFBGFCPHG>.Instance.JPFIHIEEFAA(list.get_Item(1), num);
		float num4 = Singleton<DJPFBGFCPHG>.Instance.MJIELEJMFKF(list.get_Item(1), num);
		BPHMCIPFHJH.KJKHOEOBEPE(num4 >= 1f);
		GBOPMKNFKLN.localScale = DBLFAAICAOI(num4) * Vector3.one;
		if (num4 >= 1f)
		{
			DateTime dateTime2 = DKPKAKAEJLO.ODOGCFLNIEM(Singleton<DJPFBGFCPHG>.Instance.NHNFIGFOCKK(list.get_Item(1), num).MCGICLOLOFP);
			DDMNFKHGCPJ.text = dateTime2.ToString("MM/dd HH:mm");
		}
		GELHFCNDIFB.text = Singleton<DJPFBGFCPHG>.Instance.JPFIHIEEFAA(list.get_Item(2), num);
		float num5 = Singleton<DJPFBGFCPHG>.Instance.MJIELEJMFKF(list.get_Item(2), num);
		HMPDDAFECDN.KJKHOEOBEPE(num5 >= 1f);
		BNADOGNKBNI.localScale = DBLFAAICAOI(num5) * Vector3.one;
		if (num5 >= 1f)
		{
			DateTime dateTime3 = DKPKAKAEJLO.ODOGCFLNIEM(Singleton<DJPFBGFCPHG>.Instance.NHNFIGFOCKK(list.get_Item(2), num).MCGICLOLOFP);
			EHGFKIENAKF.text = dateTime3.ToString("MM/dd HH:mm");
		}
		EIEFALPHOGC = Singleton<DJPFBGFCPHG>.Instance.CBPBEEFDCLM(num);
		List<RectTransform> list2 = new List<RectTransform> { BJMKDCDECLB, IHHLEABFOGE, DDIHNIFCKCP };
		for (int i = 0; i < EIEFALPHOGC.Count; i++)
		{
			KCLHJMIBIGJ dataById2 = LKPKEOCIFAI.NCJNKAMDEOH.GetDataById(EIEFALPHOGC.get_Item(i));
			LuaBindingNew component = list2.get_Item(i).GetComponent<LuaBindingNew>();
			component.GMBACJEEACH<Text>("mText_Name").text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
			if (num3 == 0f && num4 == 0f && num5 == 0f)
			{
				component.GMBACJEEACH<Text>("mText_Rank").text = "--";
			}
			else
			{
				component.GMBACJEEACH<Text>("mText_Rank").text = $"NO.{i + 1}";
			}
			component.GMBACJEEACH<RectTransform>("mTrans_Now").KJKHOEOBEPE(EIEFALPHOGC.get_Item(i) == Singleton<DJPFBGFCPHG>.Instance.MGNFANHMHDK(num));
			component.GMBACJEEACH<TextImgColorList>("mTextImgColorList_ImgDot").JPMGGLICMPB(list.IndexOf(EIEFALPHOGC.get_Item(i)));
		}
	}

	private void CCPAPKGJGFM()
	{
		FJPHCKNOLDO--;
		if (FJPHCKNOLDO < 0)
		{
			FJPHCKNOLDO = 0;
		}
		BLNADMDHGNK();
		KNLOEPNJDIK.SetTrigger("Switch");
	}

	private void NBDHEHKCDKM(GameObject PJIBLJBPEAO)
	{
		OFLFFNOBGLD = DJPFBGFCPHG.KGEOOMPPDFE.DailyQuest;
		FJPHCKNOLDO = ELKDCIDLILK.Count - 1;
		BLNADMDHGNK();
		KNLOEPNJDIK.SetTrigger("Switch");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void DEEGHBEGGJG()
	{
		NHFGKEAOLAF.KJKHOEOBEPE(JLDANEKNAAH: true);
		FGOBLOOAKDB.KJKHOEOBEPE(JLDANEKNAAH: true);
		BJDKKBHOBPJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		FOCFJHAFIMD.KJKHOEOBEPE(JLDANEKNAAH: false);
		DCCGOALCGOO.AGHHMENBCAK(IDJOLHPECMD: false);
		GGMOOAPGDEF.KJKHOEOBEPE(JLDANEKNAAH: false);
		BPDAGJGEOKI = Singleton<DJPFBGFCPHG>.Instance.LFLJDDMIPHP();
		if (BPDAGJGEOKI == null)
		{
			return;
		}
		uint num = Singleton<DJPFBGFCPHG>.Instance.IOANCMCDCJG();
		uint aMBEGJFIDFJ = Singleton<DJPFBGFCPHG>.Instance.OAPOALMCGGM().Last();
		List<uint> list = new List<uint>();
		List<uint> list2 = new List<uint>();
		if (num == BPDAGJGEOKI.CFCAMLPFFJL)
		{
			list.AddRange(BPDAGJGEOKI.NCJHKNKJBHM);
			list2.AddRange(BPDAGJGEOKI.OEDOCMAMKFP);
		}
		else if (num == BPDAGJGEOKI.AOGDNDDDPNH)
		{
			list.AddRange(BPDAGJGEOKI.BANHFBBHMNO);
			list2.AddRange(BPDAGJGEOKI.MGBFPHFKDCM);
		}
		else if (num == BPDAGJGEOKI.BFLHKFNMEIK)
		{
			list.AddRange(BPDAGJGEOKI.GHOBLLJJPPA);
			list2.AddRange(BPDAGJGEOKI.PBGBGOLGEPL);
		}
		foreach (NPHDKEMIOIC item in JKMDEOBHFLL)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int i = 0; i < list.Count; i++)
		{
			NPHDKEMIOIC nPHDKEMIOIC = null;
			if (i < JKMDEOBHFLL.Count)
			{
				nPHDKEMIOIC = JKMDEOBHFLL.get_Item(i);
			}
			else
			{
				nPHDKEMIOIC = new NPHDKEMIOIC(DBPINPEEJLA.GHHMGPGKEBD());
				JKMDEOBHFLL.Add(nPHDKEMIOIC);
			}
			nPHDKEMIOIC.AGHHMENBCAK(IDJOLHPECMD: true);
			nPHDKEMIOIC.LKNALMGHDAC(num, aMBEGJFIDFJ, BPDAGJGEOKI, list.get_Item(i));
		}
		foreach (NPHDKEMIOIC item2 in AKJEHKOJJNH)
		{
			item2.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int j = 0; j < list2.Count; j++)
		{
			NPHDKEMIOIC nPHDKEMIOIC2 = null;
			if (j < AKJEHKOJJNH.Count)
			{
				nPHDKEMIOIC2 = AKJEHKOJJNH.get_Item(j);
			}
			else
			{
				nPHDKEMIOIC2 = new NPHDKEMIOIC(BLNKMILBMFF.GHHMGPGKEBD());
				AKJEHKOJJNH.Add(nPHDKEMIOIC2);
			}
			nPHDKEMIOIC2.AGHHMENBCAK(IDJOLHPECMD: true);
			nPHDKEMIOIC2.GNFEIHOJBLD(num, aMBEGJFIDFJ, BPDAGJGEOKI, list2.get_Item(j));
		}
		PDBBELNBHMO = Singleton<DJPFBGFCPHG>.Instance.FLFOJJHDGPO(BPDAGJGEOKI.IHCHOJFOAAJ);
		MKHIDAGGAKH.KJKHOEOBEPE(PDBBELNBHMO.Count > 0);
	}

	[CompilerGenerated]
	private void IBPHMGOMDON()
	{
		BLNADMDHGNK();
		Singleton<EDKIFPKEJCF>.Instance.CHBLHFDLFMF("Main/Activity/Activity_GuildWar/Root/WorldQuest");
		Singleton<EDKIFPKEJCF>.Instance.CHBLHFDLFMF("Main/Activity/Activity_GuildWar/Root/GuildQuest");
	}

	private void DJMENECNOFL()
	{
		UIRedPointWatcher.FNHOIPPPNIL(NJFFKACCHID.transform.Find("Trans_RedPoint"), "Main/Activity/Activity_GuildWar/Root/WorldQuest");
		UIRedPointWatcher.FNHOIPPPNIL(GNMDPCKDLIC.transform.Find("Trans_RedPoint"), "Main/Activity/Activity_GuildWar/Root/GuildQuest");
	}

	private void BBBDNDNIHNJ(GameObject PJIBLJBPEAO)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		if (OFLFFNOBGLD == DJPFBGFCPHG.KGEOOMPPDFE.WorldQuest)
		{
			if (IKMCCENEPAP.Count <= 0)
			{
				return;
			}
			Singleton<DJPFBGFCPHG>.Instance.LGDLOAJHIKB(1u, OPKOMAMKOFM.IHCHOJFOAAJ, new RepeatedField<uint> { IKMCCENEPAP }, (int errCode) =>
			{
				//IL_0015: Unknown result type (might be due to invalid IL or missing references)
				//IL_0019: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					if (/*Error near IL_0018: Stack underflow*/ < checked(/*Error near IL_0016: Stack underflow*/ + /*Error near IL_0016: Stack underflow*/))
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_001f: Stack underflow*/ < /*Error near IL_001a: Stack underflow*// 8)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error: End of method reached without returning.*/;
				}
				/*Error near IL_0002: Not a type handle*/;
			});
		}
		else
		{
			if (OFLFFNOBGLD != DJPFBGFCPHG.KGEOOMPPDFE.DailyQuest || PDBBELNBHMO.Count <= 0)
			{
				return;
			}
			Singleton<DJPFBGFCPHG>.Instance.LGDLOAJHIKB(6u, BPDAGJGEOKI.IHCHOJFOAAJ, new RepeatedField<uint> { PDBBELNBHMO }, (int errCode) =>
			{
				//IL_0015: Unknown result type (might be due to invalid IL or missing references)
				//IL_0019: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					if (/*Error near IL_0018: Stack underflow*/ < checked(/*Error near IL_0016: Stack underflow*/ + /*Error near IL_0016: Stack underflow*/))
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_001f: Stack underflow*/ < /*Error near IL_001a: Stack underflow*// 8)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error: End of method reached without returning.*/;
				}
				/*Error near IL_0002: Not a type handle*/;
			});
		}
	}

	private float DBLFAAICAOI(float CJKIMHCCNEJ)
	{
		return 0.8f * Mathf.Sqrt(CJKIMHCCNEJ) + 0.2f;
	}

	private void HDELGMBNCLE()
	{
		NJFFKACCHID.interactable = OFLFFNOBGLD != DJPFBGFCPHG.KGEOOMPPDFE.WorldQuest;
		GNMDPCKDLIC.interactable = OFLFFNOBGLD != DJPFBGFCPHG.KGEOOMPPDFE.DailyQuest;
		GNMDPCKDLIC.transform.parent.KJKHOEOBEPE(FBCEHNJIHEH);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/Activity_GuildWar/Root/WorldQuest");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/Activity_GuildWar/Root/GuildQuest");
	}

	private void BNCPMPOMLNB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
		{
			BLNADMDHGNK();
			Singleton<EDKIFPKEJCF>.Instance.CHBLHFDLFMF("Main/Activity/Activity_GuildWar/Root/WorldQuest");
			Singleton<EDKIFPKEJCF>.Instance.CHBLHFDLFMF("Main/Activity/Activity_GuildWar/Root/GuildQuest");
		});
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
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

	public bool GFFJADBLFPG()
	{
		if (ELKDCIDLILK.Count <= 1 || FJPHCKNOLDO == ELKDCIDLILK.Count - 1)
		{
			return false;
		}
		int num = FJPHCKNOLDO;
		while (num < ELKDCIDLILK.Count - 1)
		{
			num++;
			uint aLILHFIFOGH = Singleton<DJPFBGFCPHG>.Instance.MGNFANHMHDK(ELKDCIDLILK.get_Item(num));
			if (Singleton<DJPFBGFCPHG>.Instance.HOBAOCDBFCL(aLILHFIFOGH, ELKDCIDLILK.get_Item(num)).Count > 0)
			{
				return true;
			}
			if (Singleton<DJPFBGFCPHG>.Instance.MFANCJEHAIP(ELKDCIDLILK.get_Item(num)))
			{
				return true;
			}
		}
		return false;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		NJFFKACCHID = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnTarget");
		GNMDPCKDLIC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnQuest");
		PFBABGBJCEC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpArrow");
		FEPCBPFKOEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Step");
		LFFONDCMKCH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StepTime");
		EGJPFLGCDAL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSector1");
		GBOPMKNFKLN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSector2");
		BNADOGNKBNI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSector3");
		PGNJGOFEKHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num1");
		ONOJDJIMIOI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTime1");
		MBDILMMLNHD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time1");
		CACFOENHGOB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num2");
		BPHMCIPFHJH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTime2");
		DDMNFKHGCPJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time2");
		GELHFCNDIFB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num3");
		HMPDDAFECDN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTime3");
		EHGFKIENAKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time3");
		GGMOOAPGDEF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reward");
		DMIKCECDGDC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardRedPoint");
		BJDKKBHOBPJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpProgress");
		FOCFJHAFIMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpReward");
		NHFGKEAOLAF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpFaction");
		FGOBLOOAKDB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCollaboration");
		IKEKNMOBAGK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ProgressInfo");
		DCDGMPGPJHJ = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_ImgProgressBar ");
		GFAHBNKEDAL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpDotList");
		GNFIAJLCKHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpListQuest1");
		DBPINPEEJLA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpListQuest2");
		BLNKMILBMFF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpListQuest3");
		MKHIDAGGAKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAction");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		BJMKDCDECLB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Rank1");
		IHHLEABFOGE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Rank2");
		DDIHNIFCKCP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Rank3");
		HBKIENBOAFH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Avg");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	public IHNEHIMOPEC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		CKPPMGAPAMG cKPPMGAPAMG = BLBAOLKJKLI.CEGOMBCLFEM as CKPPMGAPAMG;
		OFLFFNOBGLD = cKPPMGAPAMG.JDHFDOCGBMJ;
		FBCEHNJIHEH = cKPPMGAPAMG.LKOGFAPPGEP;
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

	[CompilerGenerated]
	private bool ECOOBPMPDKP()
	{
		return FJPHCKNOLDO > 0;
	}

	private void OEMEGGNMFBH()
	{
		BJDKKBHOBPJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		FOCFJHAFIMD.KJKHOEOBEPE(JLDANEKNAAH: true);
		NHFGKEAOLAF.KJKHOEOBEPE(JLDANEKNAAH: false);
		FGOBLOOAKDB.KJKHOEOBEPE(JLDANEKNAAH: false);
		DCCGOALCGOO.AGHHMENBCAK(IDJOLHPECMD: true);
		GGMOOAPGDEF.KJKHOEOBEPE(JLDANEKNAAH: true);
		uint aMBEGJFIDFJ = ELKDCIDLILK.get_Item(FJPHCKNOLDO);
		uint aLILHFIFOGH = Singleton<DJPFBGFCPHG>.Instance.MGNFANHMHDK(aMBEGJFIDFJ);
		IKEKNMOBAGK.text = Singleton<DJPFBGFCPHG>.Instance.JPFIHIEEFAA(aLILHFIFOGH, aMBEGJFIDFJ);
		float num = Singleton<DJPFBGFCPHG>.Instance.MJIELEJMFKF(aLILHFIFOGH, aMBEGJFIDFJ);
		DCDGMPGPJHJ.FillAmount = num;
		bool jLDANEKNAAH = EIEFALPHOGC.get_Item(0) == Singleton<DJPFBGFCPHG>.Instance.MGNFANHMHDK(aMBEGJFIDFJ) && num >= 1f;
		HBKIENBOAFH.KJKHOEOBEPE(jLDANEKNAAH);
		BALPIFAECBK.text = HOMJKCMHFCE.OEFJKLGKDEC(399524);
		OPKOMAMKOFM = Singleton<DJPFBGFCPHG>.Instance.HOOINNPIBLL(aLILHFIFOGH, aMBEGJFIDFJ);
		List<float> list = Singleton<DJPFBGFCPHG>.Instance.KMMKLBJNNOD(aLILHFIFOGH, aMBEGJFIDFJ);
		foreach (Transform item in NICEAOLGLFM)
		{
			item.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		GFAHBNKEDAL.childItem.KJKHOEOBEPE(JLDANEKNAAH: false);
		RectTransform rectTransform = GFAHBNKEDAL.AJCPPGBMDJO();
		Canvas.ForceUpdateCanvases();
		LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
		float width = rectTransform.rect.width;
		for (int i = 0; (long)i < 5L; i++)
		{
			Transform transform = null;
			if (i < NICEAOLGLFM.Count)
			{
				transform = NICEAOLGLFM.get_Item(i);
			}
			else
			{
				transform = GFAHBNKEDAL.GHHMGPGKEBD();
				NICEAOLGLFM.Add(transform);
			}
			if (transform != null)
			{
				RectTransform rectTransform2 = transform.AJCPPGBMDJO();
				Vector2 anchorMin = rectTransform2.anchorMin;
				Vector2 anchorMax = rectTransform2.anchorMax;
				anchorMin.x = 0f;
				anchorMax.x = 0f;
				rectTransform2.anchorMin = anchorMin;
				rectTransform2.anchorMax = anchorMax;
				float num2 = Mathf.Clamp01(list.get_Item(i));
				rectTransform2.anchoredPosition = new Vector2(width * num2, rectTransform2.anchoredPosition.y);
				transform.Find("Trans_ImgComplete").KJKHOEOBEPE(num >= list.get_Item(i));
				transform.Find("Trans_ImgNone").KJKHOEOBEPE(num < list.get_Item(i));
				transform.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}
		foreach (NPHDKEMIOIC item2 in EMLCAEGLFDL)
		{
			item2.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int j = 0; (long)j < 5L; j++)
		{
			NPHDKEMIOIC nPHDKEMIOIC = null;
			if (j < EMLCAEGLFDL.Count)
			{
				nPHDKEMIOIC = EMLCAEGLFDL.get_Item(j);
			}
			else
			{
				nPHDKEMIOIC = new NPHDKEMIOIC(GNFIAJLCKHA.GHHMGPGKEBD());
				EMLCAEGLFDL.Add(nPHDKEMIOIC);
			}
			nPHDKEMIOIC.AGHHMENBCAK(IDJOLHPECMD: true);
			nPHDKEMIOIC.HKAEKHEMHIK(aLILHFIFOGH, aMBEGJFIDFJ, j);
		}
		IKMCCENEPAP = Singleton<DJPFBGFCPHG>.Instance.HOBAOCDBFCL(aLILHFIFOGH, aMBEGJFIDFJ);
		MKHIDAGGAKH.KJKHOEOBEPE(IKMCCENEPAP.Count > 0);
	}

	private void CNHAJLFHDOG()
	{
		FJPHCKNOLDO++;
		if (FJPHCKNOLDO >= ELKDCIDLILK.Count)
		{
			FJPHCKNOLDO = ELKDCIDLILK.Count - 1;
		}
		BLNADMDHGNK();
		KNLOEPNJDIK.SetTrigger("Switch");
	}
}
