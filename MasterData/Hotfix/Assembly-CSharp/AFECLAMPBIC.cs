using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AFECLAMPBIC
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct DEGDBKAJGHE
	{
		public KFKOHHDIAKG config;

		public Dictionary<DJPFBGFCPHG.LIKPMHEOGHO, uint> resourceMap;
	}

	[CompilerGenerated]
	private sealed class APFMOOEEOFN
	{
		public uint collectionId;

		internal void KKFFCJDEEBK(int index)
		{
			CFLDFBFEKPP.NJCIFIOEKHK lCHDHKPOFMB = new CFLDFBFEKPP.NJCIFIOEKHK
			{
				OEFOFOENJAE = collectionId
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarSpecialItemDetailsDialog, lCHDHKPOFMB);
		}

		public APFMOOEEOFN()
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

	private uint KAGIJDFEJLF;

	private Action ADFAGMIPDFG;

	private List<MOMECPNIJDH> MNFFBGKNNIA = new List<MOMECPNIJDH>();

	private List<OIBKMMNCFEP> ACIBEIOKKMK = new List<OIBKMMNCFEP>();

	private List<ICEDNPPKEOC> AEBIBAJNJND = new List<ICEDNPPKEOC>();

	private List<MJHJCPICCOD> CANOAFMBLPC = new List<MJHJCPICCOD>();

	private COCAFHBMANJ AFIPAPIHMAM;

	private List<LKHMDGMFJMB> OHMPPOAEAIP = new List<LKHMDGMFJMB>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private ScrollListChild GPEMMLIMJAF;

	private ScrollListChild EIOOJOLPDPL;

	private Image FDDLDACIDGD;

	private Text ALECGJNLLNK;

	private GFButton DGOCDBAAALO;

	private Image GCLAMIDCKEG;

	private TextImgColorList JFMOKIHMIPB;

	private Text JLANDIPLNBF;

	private TextImgColorList OCOAFKPLEFN;

	private RectTransform JFABOIMIEPG;

	private RectTransform GNKBEFFADIE;

	private RectTransform FHGIIILBCKC;

	private RectTransform CMKLGAFEKJI;

	private RectTransform NPPMBHAFBPG;

	private RectTransform MMJDLBKLMAM;

	private ScrollListChild GPCLICMFLOO;

	private RectTransform FOCFJHAFIMD;

	private ScrollListChild EJBAFIEOODL;

	private RectTransform CPHCDODFONE;

	private RectTransform GILKFBDDIKF;

	private RectTransform LCKJBGABEPM;

	private ScrollListChild GGBIGCCHLKD;

	private Text BALPIFAECBK;

	private GFButton DLGIJCBELIG;

	private ScrollListChild FAALMOIFKAC;

	private Text NFBOJOAFJLI;

	private RectTransform ABDALNLHEPI;

	private RectTransform HFGHFMJGDEH;

	private void FHBLEKICDME(KFKOHHDIAKG OHOBGIGFMNL)
	{
		DEGDBKAJGHE dEGDBKAJGHE = default;
		dEGDBKAJGHE.config = OHOBGIGFMNL;
		dEGDBKAJGHE.resourceMap = Singleton<DJPFBGFCPHG>.Instance.DINNEJNLALO(KAGIJDFEJLF);
		List<DJPFBGFCPHG.LIKPMHEOGHO> list = new List<DJPFBGFCPHG.LIKPMHEOGHO>
		{
			DJPFBGFCPHG.LIKPMHEOGHO.Monster,
			DJPFBGFCPHG.LIKPMHEOGHO.Collect,
			DJPFBGFCPHG.LIKPMHEOGHO.Exploration,
			DJPFBGFCPHG.LIKPMHEOGHO.Mapping
		};
		int num = 0;
		foreach (DJPFBGFCPHG.LIKPMHEOGHO item in list)
		{
			if (num >= MNFFBGKNNIA.Count)
			{
				MNFFBGKNNIA.Add(new MOMECPNIJDH(GPEMMLIMJAF.GHHMGPGKEBD()));
			}
			MOMECPNIJDH mOMECPNIJDH = MNFFBGKNNIA.get_Item(num);
			mOMECPNIJDH.PKBKGFGNFBL(item);
			var (num2, num3) = FKHAOOPEDPA(item, ref dEGDBKAJGHE);
			mOMECPNIJDH.PJLLJJMAMCD(num3 != 0);
			mOMECPNIJDH.ECBLHLCPHJH(1f * (float)math.min(num2 + num3, 10u) / 10f);
			mOMECPNIJDH.AGHHMENBCAK(IDJOLHPECMD: true);
			num++;
		}
	}

	[CompilerGenerated]
	private void GBENDJLNGPL(int ACLKPJIAEPK)
	{
		if (ACLKPJIAEPK.PDGJBGCPCDD())
		{
			LLLAEFENGBB.AFGMJNOPPJC lCHDHKPOFMB = new LLLAEFENGBB.AFGMJNOPPJC
			{
				LIDADPMIDBC = true,
				PDPEEFFBCGK = false
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarMainPanel, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
			{
				ADFAGMIPDFG?.Invoke();
			});
		}
	}

	public AFECLAMPBIC(Transform IIHMKDNGOAA, Action JAJLPLAJDGB)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ADFAGMIPDFG = JAJLPLAJDGB;
		ButtonEventTriggerListener.GMBACJEEACH(DGOCDBAAALO).onClick = (GameObject BPHHALPPCME) =>
		{
			if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				IGJLCHAFCHH();
			}
		};
		ButtonEventTriggerListener.GMBACJEEACH(DLGIJCBELIG).onClick = (GameObject BPHHALPPCME) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarBossReportPanel, new PEMOPPOLDJD.OPLCHPKADNI
			{
				IFAGJBMDIEC = KAGIJDFEJLF
			});
		};
		FDDLDACIDGD.sprite = APCFNMEIDEM.JDOODAFMHIC(LKPKEOCIFAI.KBFJJEPNPOD.HNEBLIGLOGH);
	}

	[CompilerGenerated]
	private void CPDAFEPBINI(GameObject BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarBossReportPanel, new PEMOPPOLDJD.OPLCHPKADNI
		{
			IFAGJBMDIEC = KAGIJDFEJLF
		});
	}

	private void JCMDMKIBHLD(KFKOHHDIAKG OHOBGIGFMNL)
	{
		List<(uint, int, int)> list = new List<(uint, int, int)>();
		List<JHCFGJPMEPJ> list2 = new List<JHCFGJPMEPJ> { OHOBGIGFMNL.FDOIOMELPJK, OHOBGIGFMNL.KNAPPOIOCJC, OHOBGIGFMNL.BEHIDLJNABC, OHOBGIGFMNL.EKOOGNGGEKK, OHOBGIGFMNL.APOIKLLIAOP };
		int num = 0;
		(uint, int, int) item = (0u, 0, 0);
		foreach (JHCFGJPMEPJ item2 in list2)
		{
			num++;
			if (item2 != null)
			{
				for (int i = 0; i < item2.OMLJOLDNBOE.Count; i++)
				{
					list.Add((item2.OMLJOLDNBOE[i], (int)item2.DNKINNAGKKE[i], num));
				}
			}
		}
		if (item.Item1 != 0)
		{
			list.Add(item);
		}
		list.Sort(((uint, int, int) a, (uint, int, int) b) =>
		{
			int num6 = a.Item1.CompareTo(b.Item1);
			return (num6 == 0) ? a.Item3.CompareTo(b.Item3) : num6;
		});
		uint num2 = Singleton<DJPFBGFCPHG>.Instance.BOIEDFDBJGM(OHOBGIGFMNL.IHCHOJFOAAJ);
		int num3 = EFBEMALADAI.PPLMNKKBOBJ(OHOBGIGFMNL.IHCHOJFOAAJ, num2);
		int num4 = 0;
		foreach (var item3 in list)
		{
			if (num4 >= CANOAFMBLPC.Count)
			{
				CANOAFMBLPC.Add(new MJHJCPICCOD(EJBAFIEOODL.GHHMGPGKEBD()));
			}
			MJHJCPICCOD mJHJCPICCOD = CANOAFMBLPC.get_Item(num4++);
			mJHJCPICCOD.OEFDOBHINHI(item3.Item1, item3.Item2, 0L);
			mJHJCPICCOD.LAHEHCAECDC(APCFNMEIDEM.GNJPECGNGKP($"Icon_GuildWarOutsideMap_Rated_{item3.Item3}_S"));
			mJHJCPICCOD.FCCAHDPPBFK(KGLHBNLBMMA: true);
			mJHJCPICCOD.FJMNGEOGJKF(num2 != 0 && num3 >= item3.Item3);
			mJHJCPICCOD.IGPGPFPFPKL().KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		for (int num5 = num4; num5 < CANOAFMBLPC.Count; num5++)
		{
			CANOAFMBLPC.get_Item(num5).IGPGPFPFPKL().KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void IIHJDNMLBOM()
	{
		bool flag = (LKPKEOCIFAI.BKEBIMINHNF.GetDataById(KAGIJDFEJLF)?.PAPJDGEPNMB ?? 0) == 9;
		int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(LKPKEOCIFAI.KBFJJEPNPOD.HNEBLIGLOGH, 0L);
		int num2 = 1;
		bool flag2 = num >= num2;
		ALECGJNLLNK.text = $"{num}";
		ALECGJNLLNK.color = ((num < num2) ? OGHFECDKBND.PKGCJACBLPD : OGHFECDKBND.PKJAFLNHDMA);
		CMKLGAFEKJI.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (flag)
		{
			FHGIIILBCKC.KJKHOEOBEPE(JLDANEKNAAH: true);
			GNKBEFFADIE.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			FHGIIILBCKC.KJKHOEOBEPE(flag2);
			GNKBEFFADIE.KJKHOEOBEPE(!flag2);
		}
	}

	private void IGJLCHAFCHH()
	{
		if (!Singleton<DJPFBGFCPHG>.Instance.PGOOONNMCLK())
		{
			LoggerHelper.Error("[GuildWar] 非探索期，不能开启探索！");
			return;
		}
		KFKOHHDIAKG dataById = LKPKEOCIFAI.BKEBIMINHNF.GetDataById(KAGIJDFEJLF);
		if (dataById == null)
		{
			return;
		}
		if (dataById.PAPJDGEPNMB != 9)
		{
			uint num = LKPKEOCIFAI.KBFJJEPNPOD.HNEBLIGLOGH;
			int num2 = 1;
			if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num, 0L) < num2)
			{
				string arg = HOMJKCMHFCE.OMFPOKKFHHO(num)?.LOFOELMBDBM?.EFBNCCHMFCE ?? "";
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(399382), arg));
				return;
			}
		}
		bool flag = Singleton<DJPFBGFCPHG>.Instance.DMLILHMBKIH();
		bool flag2 = dataById.PAPJDGEPNMB == 8;
		if (dataById.PAPJDGEPNMB != 9 && (flag ^ flag2))
		{
			string fGEANDDHBBM = HOMJKCMHFCE.OEFJKLGKDEC(64);
			string fCMKJABEDAA = (flag2 ? HOMJKCMHFCE.OEFJKLGKDEC(399464) : HOMJKCMHFCE.OEFJKLGKDEC(399463));
			MessageBox.DIONNNOHNPO(fGEANDDHBBM, fCMKJABEDAA, (object BPNAMLNEDMJ) =>
			{
				LIGMJLFCLNG();
			});
		}
		else
		{
			LIGMJLFCLNG();
		}
	}

	public void PKBKGFGNFBL(uint PCBGAALPLEI, int JFDBEBMJNEE)
	{
		KAGIJDFEJLF = PCBGAALPLEI;
		KFKOHHDIAKG dataById = LKPKEOCIFAI.BKEBIMINHNF.GetDataById(KAGIJDFEJLF);
		if (dataById != null)
		{
			if (dataById.PAPJDGEPNMB == 9)
			{
				GCLAMIDCKEG.sprite = APCFNMEIDEM.GNJPECGNGKP("Icon_GuildWarOutsideMap_Area_Tutorial");
			}
			else
			{
				GCLAMIDCKEG.sprite = APCFNMEIDEM.GNJPECGNGKP($"Icon_GuildWarOutsideMap_Area_Lv{JFDBEBMJNEE - 1}");
			}
			DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
			NPPMBHAFBPG.KJKHOEOBEPE(JLDANEKNAAH: false);
			IIHJDNMLBOM();
			bool flag = dataById.PAPJDGEPNMB == 2;
			MMJDLBKLMAM.KJKHOEOBEPE(!flag);
			CPHCDODFONE.KJKHOEOBEPE(!flag);
			JFABOIMIEPG.KJKHOEOBEPE(!flag);
			FOCFJHAFIMD.KJKHOEOBEPE(!flag);
			GILKFBDDIKF.KJKHOEOBEPE(flag);
			LCKJBGABEPM.KJKHOEOBEPE(flag);
			if (flag)
			{
				DLEOIHILPGK();
				ELHBGKFJPJL();
				return;
			}
			KJNJIAMMJNB(dataById);
			JCMDMKIBHLD(dataById);
			FHBLEKICDME(dataById);
			APONPOBLEOE();
		}
	}

	private void APONPOBLEOE()
	{
		OIBKMMNCFEP oIBKMMNCFEP = null;
		int num = 0;
		foreach (var item in Singleton<DJPFBGFCPHG>.Instance.NBACECCCDIN())
		{
			LoggerHelper.Info($"[LD] Buff Area[{item.Item1.IFAGJBMDIEC}] target area:[{KAGIJDFEJLF}]");
			bool flag = Singleton<DJPFBGFCPHG>.Instance.HGKOPOOBHOK(item.Item2.OEHBJHOIKDN);
			bool flag2 = Singleton<DJPFBGFCPHG>.Instance.BOFGCNOJHKK(item.Item2.OEHBJHOIKDN);
			bool flag3 = false;
			if (flag)
			{
				List<string> list = Singleton<DJPFBGFCPHG>.Instance.LJJEKLPOGCJ(item.Item2.IHCHOJFOAAJ);
				if (list.Count > 0 && uint.TryParse(list.get_Item(0), out var result))
				{
					flag3 = result == KAGIJDFEJLF;
				}
			}
			else if (flag2 && item.Item1.IFAGJBMDIEC == KAGIJDFEJLF)
			{
				flag3 = true;
			}
			if (flag3)
			{
				if (num >= ACIBEIOKKMK.Count)
				{
					ACIBEIOKKMK.Add(new OIBKMMNCFEP(EIOOJOLPDPL.GHHMGPGKEBD()));
				}
				oIBKMMNCFEP = ACIBEIOKKMK.get_Item(num++);
				oIBKMMNCFEP.PKBKGFGNFBL(item.Item2);
				oIBKMMNCFEP.KCKMOHCANIL(IDJOLHPECMD: true);
				oIBKMMNCFEP.AGHHMENBCAK(IDJOLHPECMD: true);
			}
		}
		oIBKMMNCFEP?.KCKMOHCANIL(IDJOLHPECMD: false);
		for (int i = num; i < ACIBEIOKKMK.Count; i++)
		{
			ACIBEIOKKMK.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		JFABOIMIEPG.KJKHOEOBEPE(num > 0);
	}

	[CompilerGenerated]
	private void DCEMCLGIOPJ(object BPNAMLNEDMJ)
	{
		LIGMJLFCLNG();
	}

	[CompilerGenerated]
	private void MIGLKABGAGH()
	{
		ADFAGMIPDFG?.Invoke();
	}

	[CompilerGenerated]
	internal static (uint, uint) FKHAOOPEDPA(DJPFBGFCPHG.LIKPMHEOGHO PAPJDGEPNMB, ref DEGDBKAJGHE P_1)
	{
		uint item = 0u;
		switch (PAPJDGEPNMB)
		{
		case DJPFBGFCPHG.LIKPMHEOGHO.Monster:
			item = P_1.config.OGLBPCBJMIO;
			break;
		case DJPFBGFCPHG.LIKPMHEOGHO.Collect:
			item = P_1.config.OJDOJADCPCL;
			break;
		case DJPFBGFCPHG.LIKPMHEOGHO.Exploration:
			item = P_1.config.OLNFDACPLAO;
			break;
		case DJPFBGFCPHG.LIKPMHEOGHO.Mapping:
			item = P_1.config.KLFCJOPMPAL;
			break;
		}
		P_1.resourceMap.TryGetValue(PAPJDGEPNMB, out var value);
		return (item, value);
	}

	private void KJNJIAMMJNB(KFKOHHDIAKG OHOBGIGFMNL)
	{
		RepeatedField<uint> repeatedField = OHOBGIGFMNL.CFPDINLKEEA;
		if (repeatedField == null || repeatedField.Count == 0)
		{
			MMJDLBKLMAM.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		MMJDLBKLMAM.KJKHOEOBEPE(JLDANEKNAAH: true);
		int num = 0;
		foreach (uint item in OHOBGIGFMNL.CFPDINLKEEA)
		{
			if (num >= AEBIBAJNJND.Count)
			{
				AEBIBAJNJND.Add(new ICEDNPPKEOC(GPCLICMFLOO.GHHMGPGKEBD()));
			}
			ICEDNPPKEOC iCEDNPPKEOC = AEBIBAJNJND.get_Item(num);
			iCEDNPPKEOC.PKBKGFGNFBL(num + 1, item);
			iCEDNPPKEOC.AGHHMENBCAK(IDJOLHPECMD: true);
			num++;
		}
		for (int i = num; i < AEBIBAJNJND.Count; i++)
		{
			AEBIBAJNJND.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GPEMMLIMJAF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpListResource");
		EIOOJOLPDPL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpListResource_1");
		FDDLDACIDGD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Item");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		DGOCDBAAALO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Explore");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		JFMOKIHMIPB = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_Img_Icon");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		OCOAFKPLEFN = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_Text_Info");
		JFABOIMIEPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChange");
		GNKBEFFADIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finish");
		FHGIIILBCKC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Explore");
		CMKLGAFEKJI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpIcon");
		NPPMBHAFBPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDes");
		MMJDLBKLMAM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpScore");
		GPCLICMFLOO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpScore");
		FOCFJHAFIMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpReward");
		EJBAFIEOODL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Reward");
		CPHCDODFONE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpResource");
		GILKFBDDIKF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBossReward");
		LCKJBGABEPM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpPlayerNum");
		GGBIGCCHLKD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpContentItem");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		DLGIJCBELIG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Details");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content ");
		NFBOJOAFJLI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PlayerRankNum");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content ");
	}

	[CompilerGenerated]
	private void MDEOPLJMOLO(GameObject BPHHALPPCME)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			IGJLCHAFCHH();
		}
	}

	private void ELHBGKFJPJL()
	{
		List<NBCLEJGIAPP> list = Singleton<DJPFBGFCPHG>.Instance.MJFDPNPHDCJ.ToList();
		list.Sort((NBCLEJGIAPP a, NBCLEJGIAPP b) => a.CFAGEAGKLIM.KBHCBAHHAOO.CompareTo(b.CFAGEAGKLIM.KBHCBAHHAOO));
		int num = 0;
		HashSet<ulong> hashSet = new HashSet<ulong>();
		foreach (NBCLEJGIAPP item in list)
		{
			if (item.CFAGEAGKLIM.IFAGJBMDIEC != KAGIJDFEJLF)
			{
				continue;
			}
			FAKAOGGEFPN fAKAOGGEFPN = FAKAOGGEFPN.IDHIIDONIOL.ParseFrom(item.JBGLLFEKJMH.MDOEPDEILIN);
			if (!hashSet.Add(fAKAOGGEFPN.EEKPIJAHOFK))
			{
				continue;
			}
			if (num < 3)
			{
				if (num >= OHMPPOAEAIP.Count)
				{
					OHMPPOAEAIP.Add(new LKHMDGMFJMB(FAALMOIFKAC.GHHMGPGKEBD()));
				}
				LKHMDGMFJMB lKHMDGMFJMB = OHMPPOAEAIP.get_Item(num);
				lKHMDGMFJMB.PKBKGFGNFBL(fAKAOGGEFPN);
				lKHMDGMFJMB.AGHHMENBCAK(IDJOLHPECMD: true);
			}
			num++;
		}
		for (int num2 = num; num2 < OHMPPOAEAIP.Count; num2++)
		{
			OHMPPOAEAIP.get_Item(num2).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		NFBOJOAFJLI.IADCEMBKBHK(num.ToString());
		ABDALNLHEPI.KJKHOEOBEPE(num == 0);
		HFGHFMJGDEH.KJKHOEOBEPE(num > 0);
	}

	private void LIGMJLFCLNG()
	{
		Singleton<EJNANJKMKOA>.Instance.BMJNFAIAJHK(KAGIJDFEJLF, CNGDKBAHIJF: false, (int ACLKPJIAEPK) =>
		{
			if (ACLKPJIAEPK.PDGJBGCPCDD())
			{
				LLLAEFENGBB.AFGMJNOPPJC lCHDHKPOFMB = new LLLAEFENGBB.AFGMJNOPPJC
				{
					LIDADPMIDBC = true,
					PDPEEFFBCGK = false
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarMainPanel, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
				{
					ADFAGMIPDFG?.Invoke();
				});
			}
		});
	}

	public void MHEEICBDOEE()
	{
		foreach (MOMECPNIJDH mNFFBGKNNIum in MNFFBGKNNIA)
		{
			mNFFBGKNNIum.MHEEICBDOEE();
		}
		MNFFBGKNNIA.Clear();
		foreach (OIBKMMNCFEP item in ACIBEIOKKMK)
		{
			item.MHEEICBDOEE();
		}
		ACIBEIOKKMK.Clear();
		foreach (ICEDNPPKEOC item2 in AEBIBAJNJND)
		{
			item2.MHEEICBDOEE();
		}
		AEBIBAJNJND.Clear();
		foreach (MJHJCPICCOD item3 in CANOAFMBLPC)
		{
			item3.MHEEICBDOEE();
		}
		CANOAFMBLPC.Clear();
		foreach (LKHMDGMFJMB item4 in OHMPPOAEAIP)
		{
			item4.MHEEICBDOEE();
		}
		OHMPPOAEAIP.Clear();
		AFIPAPIHMAM?.MHEEICBDOEE();
		if ((bool)IIOABMACGMK)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	private void DLEOIHILPGK()
	{
		APFMOOEEOFN CS_0024_003C_003E8__locals4 = new APFMOOEEOFN();
		KFKOHHDIAKG dataById = LKPKEOCIFAI.BKEBIMINHNF.GetDataById(KAGIJDFEJLF);
		if (dataById == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals4.collectionId = ((dataById.FOFPNFPPPPF.Count > 0) ? dataById.FOFPNFPPPPF[0] : 0u);
		if (CS_0024_003C_003E8__locals4.collectionId != 0)
		{
			if (AFIPAPIHMAM == null)
			{
				AFIPAPIHMAM = new COCAFHBMANJ(GGBIGCCHLKD.GHHMGPGKEBD());
			}
			AFIPAPIHMAM.PBGMGGFDEEJ(CS_0024_003C_003E8__locals4.collectionId);
			AFIPAPIHMAM.GGHHALOKJPF(IDJOLHPECMD: false);
			AFIPAPIHMAM.BBHKCMPPLOE(0, (int index) =>
			{
				CFLDFBFEKPP.NJCIFIOEKHK lCHDHKPOFMB = new CFLDFBFEKPP.NJCIFIOEKHK
				{
					OEFOFOENJAE = CS_0024_003C_003E8__locals4.collectionId
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarSpecialItemDetailsDialog, lCHDHKPOFMB);
			});
			int num = Singleton<DJPFBGFCPHG>.Instance.OGGPADKHGID(KAGIJDFEJLF);
			uint num2 = dataById.FFALELKAMCG;
			AFIPAPIHMAM.LKOFIPCLDFP($"{num}/{num2}");
			BALPIFAECBK.IADCEMBKBHK(HOMJKCMHFCE.OEFJKLGKDEC(399541, num2));
		}
	}
}
