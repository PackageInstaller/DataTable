using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IMEIKCBBMKF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class HPEFJOPCPOO
	{
		public uint before;

		public IMEIKCBBMKF _003C_003E4__this;

		internal void AEGBGACIDEO(int ret)
		{
			if (ret == -1000001)
			{
				uint jNHENNBEPJA = Singleton<MHJIIPMGNOD>.Instance.GFBACICECDP;
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESWorldLevelUpgradeDialog, new GOCJMNIINHD
				{
					DIIACNDBBAD = (int)before,
					JNHENNBEPJA = (int)jNHENNBEPJA,
					OBEDKLNBJGK = _003C_003E4__this.HBFKNBJDBAA
				});
			}
		}

		public HPEFJOPCPOO()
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

	private List<GOKCEIIIEDK> DLMADFIHHKE = new List<GOKCEIIIEDK>();

	private List<KEHPNOAAHGK> OABEKBEPMEB = new List<KEHPNOAAHGK>();

	private uint JDFKIAJKFMN;

	private uint BBIDOBPIIEP;

	private ODMHMOHOIGE LEOIHNJADPK;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private GFButton MDOKDHOMPNJ;

	private Text MDPHBEDHNFI;

	private SuperGridScrollerController JCMJAGCJNMC;

	private ScrollListChild NHBIBOACAIH;

	private ScrollListChild NGJJFABMGJA;

	private Button EKENLGPBHKO;

	private Button PHMBPEGAIHM;

	private RectTransform BPHOHGJFFDP;

	private RectTransform EKKPFJKFGAH;

	private RectTransform ABDALNLHEPI;

	private Text IMKIHMAHPHJ;

	private Text GAPBBEOBNKF;

	private ScrollListChild HHMOBLHMICG;

	private RectTransform ELOACBFFLGO;

	[CompilerGenerated]
	private void BCCJPFICBNH(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void PDHNNBNMFIG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JCMJAGCJNMC.OOBMAFNFHCM();
		OOBMAFNFHCM();
	}

	private static int HFPACMMJFEH(uint JJDBINEHHEK)
	{
		return (int)(LKPKEOCIFAI.HBDLHHPLNKP.GetDataById(JJDBINEHHEK, ignoreEmpty: true)?.GOLBJICPKEE ?? 0);
	}

	[CompilerGenerated]
	private void DHKLPABKPNJ(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	[CompilerGenerated]
	private void OKEJJHJBNLN(object NAPOICNDPCB)
	{
		HPEFJOPCPOO CS_0024_003C_003E8__locals5 = new HPEFJOPCPOO();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.before = Singleton<MHJIIPMGNOD>.Instance.GFBACICECDP;
		BBIDOBPIIEP = CS_0024_003C_003E8__locals5.before;
		Singleton<MHJIIPMGNOD>.Instance.AONIKJNFCMK((int ret) =>
		{
			if (ret == -1000001)
			{
				uint jNHENNBEPJA = Singleton<MHJIIPMGNOD>.Instance.GFBACICECDP;
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESWorldLevelUpgradeDialog, new GOCJMNIINHD
				{
					DIIACNDBBAD = (int)CS_0024_003C_003E8__locals5.before,
					JNHENNBEPJA = (int)jNHENNBEPJA,
					OBEDKLNBJGK = CS_0024_003C_003E8__locals5._003C_003E4__this.HBFKNBJDBAA
				});
			}
		});
	}

	private void BFMLDBBMELJ()
	{
		List<CNOGLFDCHIJ> list = LKPKEOCIFAI.MEFKEKFNBPH.GetList();
		JCMJAGCJNMC.FNDPOPNPFMI = PIBJMAKEJHL;
		JCMJAGCJNMC.PLPAJEHLGFB = MKMPIOKOFGB;
		JCMJAGCJNMC.NDHGHLJMJKB = list.Count;
		uint num = Singleton<MHJIIPMGNOD>.Instance.GFBACICECDP;
		CNOGLFDCHIJ dataById = LKPKEOCIFAI.MEFKEKFNBPH.GetDataById(num + 1, ignoreEmpty: true);
		JDFKIAJKFMN = (uint)((dataById != null && DHJELCKDFAM(dataById)) ? ((float)(num + 1)) : Mathf.Max(1f, num));
		int jFDBEBMJNEE = Mathf.Clamp((int)(JDFKIAJKFMN - 1), 0, list.Count - 1);
		JCMJAGCJNMC.CHMBEHKCGJE(jFDBEBMJNEE);
	}

	private void MKMPIOKOFGB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is KHMOGDEBBFI kHMOGDEBBFI)
		{
			CNOGLFDCHIJ cNOGLFDCHIJ = LKPKEOCIFAI.MEFKEKFNBPH.GetList().get_Item(JFDBEBMJNEE);
			uint num = cNOGLFDCHIJ.PJJHLCENELN;
			uint num2 = Singleton<MHJIIPMGNOD>.Instance.GFBACICECDP;
			int num3 = ((num <= num2) ? 2 : ((num != num2 + 1) ? 1 : 0));
			bool kNFEIEGADEF = num3 == 0 && DHJELCKDFAM(cNOGLFDCHIJ);
			kHMOGDEBBFI.PKBKGFGNFBL(num, num3, kNFEIEGADEF, MDKIBJBPKHA);
			kHMOGDEBBFI.NKKEJDKGIKJ(num == JDFKIAJKFMN);
			kHMOGDEBBFI.HIBKCJLJIOC(JFDBEBMJNEE < LKPKEOCIFAI.MEFKEKFNBPH.GetList().Count - 1);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GrpClose");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		JCMJAGCJNMC = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpTabList");
		NHBIBOACAIH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpEffectContent");
		NGJJFABMGJA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpConditionContent");
		EKENLGPBHKO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BreakthroughG");
		PHMBPEGAIHM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BreakthroughO");
		BPHOHGJFFDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Hint");
		EKKPFJKFGAH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCondition");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		IMKIHMAHPHJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Empty");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		HHMOBLHMICG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpExploreLv");
		ELOACBFFLGO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Now");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(EKENLGPBHKO).onClick = (GameObject go) =>
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2026013));
		};
		MHCKECCEIAH.DCCGIKDBLPO(PHMBPEGAIHM).onClick = (GameObject PJIBLJBPEAO) =>
		{
			BACICFDGEAJ();
		};
		BFMLDBBMELJ();
		OOBMAFNFHCM();
		Singleton<MessageSystemEx>.Instance.AddListener(1194u, PDHNNBNMFIG);
	}

	private void MDKIBJBPKHA(uint NAJIIMOICOE)
	{
		JDFKIAJKFMN = NAJIIMOICOE;
		JCMJAGCJNMC.OOBMAFNFHCM();
		OOBMAFNFHCM();
	}

	protected override void FALCDMCOLAO()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1194u, PDHNNBNMFIG);
		base.FALCDMCOLAO();
	}

	private void HBFKNBJDBAA()
	{
		if (BBIDOBPIIEP == 0)
		{
			return;
		}
		uint num = Singleton<MHJIIPMGNOD>.Instance.GFBACICECDP;
		if (num <= BBIDOBPIIEP)
		{
			return;
		}
		BBIDOBPIIEP = 0u;
		uint num2 = LKPKEOCIFAI.MEFKEKFNBPH.GetDataById(num - 1, ignoreEmpty: true)?.GAAMDLMPNJA ?? 0;
		uint num3 = LKPKEOCIFAI.MEFKEKFNBPH.GetDataById(num, ignoreEmpty: true)?.GAAMDLMPNJA ?? 0;
		if (num3 <= num2)
		{
			return;
		}
		uint a = Singleton<MHJIIPMGNOD>.Instance.MOMMBKHJCOP?.LDGIGHCJCIM ?? 0;
		int num4 = Mathf.Min((int)a, HFPACMMJFEH(num2));
		int num5 = Mathf.Min((int)a, HFPACMMJFEH(num3));
		if (DNGPEKOHODC.BPFMKFIILKJ(num5).level > DNGPEKOHODC.BPFMKFIILKJ(num4).level)
		{
			if (LEOIHNJADPK == null)
			{
				LEOIHNJADPK = new ODMHMOHOIGE(HHMOBLHMICG.GHHMGPGKEBD());
			}
			LEOIHNJADPK.PKBKGFGNFBL((uint)num5, (uint)Mathf.Max(0, num5 - num4));
		}
	}

	private void PIBJMAKEJHL(LoopGridViewItem OIAPNLFMIFI)
	{
		OIAPNLFMIFI.DMLAAAJAFLL = new KHMOGDEBBFI(OIAPNLFMIFI.HEBBAPGFALO);
	}

	private KEHPNOAAHGK LMNLABGNHIJ(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= OABEKBEPMEB.Count)
		{
			OABEKBEPMEB.Add(new KEHPNOAAHGK(NGJJFABMGJA.GHHMGPGKEBD()));
		}
		return OABEKBEPMEB.get_Item(JFDBEBMJNEE);
	}

	private void BACICFDGEAJ()
	{
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(2008042), null, (object NAPOICNDPCB) =>
		{
			HPEFJOPCPOO CS_0024_003C_003E8__locals5 = new HPEFJOPCPOO();
			CS_0024_003C_003E8__locals5._003C_003E4__this = this;
			CS_0024_003C_003E8__locals5.before = Singleton<MHJIIPMGNOD>.Instance.GFBACICECDP;
			BBIDOBPIIEP = CS_0024_003C_003E8__locals5.before;
			Singleton<MHJIIPMGNOD>.Instance.AONIKJNFCMK((int ret) =>
			{
				if (ret == -1000001)
				{
					uint jNHENNBEPJA = Singleton<MHJIIPMGNOD>.Instance.GFBACICECDP;
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESWorldLevelUpgradeDialog, new GOCJMNIINHD
					{
						DIIACNDBBAD = (int)CS_0024_003C_003E8__locals5.before,
						JNHENNBEPJA = (int)jNHENNBEPJA,
						OBEDKLNBJGK = CS_0024_003C_003E8__locals5._003C_003E4__this.HBFKNBJDBAA
					});
				}
			});
		}, null, 0, 100, KOOODOBOGBA.OFPKOLFGBEM.Default, GAMGJNIMBJF: true);
	}

	private bool DHJELCKDFAM(CNOGLFDCHIJ NDPOONIEMHK)
	{
		return MHJIIPMGNOD.INFLEAOIFIE(NDPOONIEMHK.PJJHLCENELN);
	}

	private new void OOBMAFNFHCM()
	{
		CNOGLFDCHIJ dataById = LKPKEOCIFAI.MEFKEKFNBPH.GetDataById(JDFKIAJKFMN);
		if (dataById == null)
		{
			return;
		}
		MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(2026018, Singleton<MHJIIPMGNOD>.Instance.GFBACICECDP);
		uint num = Singleton<MHJIIPMGNOD>.Instance.GFBACICECDP;
		int item = DNGPEKOHODC.BPFMKFIILKJ((int)(Singleton<MHJIIPMGNOD>.Instance.MOMMBKHJCOP?.LDGIGHCJCIM ?? 0)).level;
		bool flag = DHJELCKDFAM(dataById);
		int num2 = 0;
		foreach (uint item2 in dataById.GHBEIHIBKEA)
		{
			GOKCEIIIEDK gOKCEIIIEDK = OLKCNGPDALD(num2++);
			gOKCEIIIEDK.AGHHMENBCAK(IDJOLHPECMD: true);
			gOKCEIIIEDK.PKBKGFGNFBL(HOMJKCMHFCE.OEFJKLGKDEC((int)item2));
		}
		for (int i = num2; i < DLMADFIHHKE.Count; i++)
		{
			DLMADFIHHKE.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		bool flag2 = JDFKIAJKFMN > num + 1;
		EKKPFJKFGAH.KJKHOEOBEPE(JDFKIAJKFMN > num);
		if (JDFKIAJKFMN > num)
		{
			if (flag2)
			{
				for (int j = 0; j < OABEKBEPMEB.Count; j++)
				{
					OABEKBEPMEB.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
				}
				ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: true);
				IMKIHMAHPHJ.text = HOMJKCMHFCE.OEFJKLGKDEC(2026008, JDFKIAJKFMN - 1);
			}
			else
			{
				ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: false);
				int num3 = 0;
				uint num4 = MHJIIPMGNOD.MLKCGDPEICP(JDFKIAJKFMN);
				KEHPNOAAHGK kEHPNOAAHGK = LMNLABGNHIJ(num3);
				kEHPNOAAHGK.AGHHMENBCAK(IDJOLHPECMD: true);
				kEHPNOAAHGK.PKBKGFGNFBL(HOMJKCMHFCE.OEFJKLGKDEC(2026011, num4), item >= num4);
				num3++;
				foreach (FDHODBAEACD item3 in PDJCJKCBEOC.EDFCNHEAMJA(dataById.KEMDNDCFJPE))
				{
					KEHPNOAAHGK kEHPNOAAHGK2 = LMNLABGNHIJ(num3);
					kEHPNOAAHGK2.AGHHMENBCAK(IDJOLHPECMD: true);
					kEHPNOAAHGK2.PKBKGFGNFBL(item3.MOLMKCBPIAH, item3.CHBHOPHEGHL);
					num3++;
				}
				if (dataById.AONOBFFFPFK > 0)
				{
					KEHPNOAAHGK kEHPNOAAHGK3 = LMNLABGNHIJ(num3);
					kEHPNOAAHGK3.AGHHMENBCAK(IDJOLHPECMD: true);
					bool flag3 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= dataById.AONOBFFFPFK;
					string cKDEHPPKOEB = (flag3 ? HOMJKCMHFCE.OEFJKLGKDEC(2026010) : HOMJKCMHFCE.OEFJKLGKDEC(2026009, NJLJGIPKOMP.DPNHHMCGAOC(dataById.AONOBFFFPFK)));
					kEHPNOAAHGK3.PKBKGFGNFBL(cKDEHPPKOEB, flag3);
					num3++;
				}
				for (int k = num3; k < OABEKBEPMEB.Count; k++)
				{
					OABEKBEPMEB.get_Item(k).AGHHMENBCAK(IDJOLHPECMD: false);
				}
			}
		}
		ELOACBFFLGO.KJKHOEOBEPE(JDFKIAJKFMN == num);
		if (flag2)
		{
			BPHOHGJFFDP.KJKHOEOBEPE(JLDANEKNAAH: true);
			GAPBBEOBNKF.text = HOMJKCMHFCE.OEFJKLGKDEC(2026007);
		}
		else
		{
			BPHOHGJFFDP.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		bool flag4 = JDFKIAJKFMN == num + 1;
		EKENLGPBHKO.KJKHOEOBEPE(flag4 && !flag);
		PHMBPEGAIHM.KJKHOEOBEPE(flag4 & flag);
	}

	public IMEIKCBBMKF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private GOKCEIIIEDK OLKCNGPDALD(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= DLMADFIHHKE.Count)
		{
			DLMADFIHHKE.Add(new GOKCEIIIEDK(NHBIBOACAIH.GHHMGPGKEBD()));
		}
		return DLMADFIHHKE.get_Item(JFDBEBMJNEE);
	}

	[CompilerGenerated]
	private void GKMBDNKLFPD(GameObject PJIBLJBPEAO)
	{
		BACICFDGEAJ();
	}
}
