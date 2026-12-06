using System;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PFFEPAHCOLI
{
	[CompilerGenerated]
	private sealed class CFKHIDLMKEL
	{
		public Action<HDPEHEPCJPD> onClick;

		public HDPEHEPCJPD unlockData;

		internal void IONALCKIEOG(GameObject go)
		{
			onClick?.Invoke(unlockData);
		}

		public CFKHIDLMKEL()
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
	private sealed class OOJNGPIIFBG
	{
		public Action<int> onClick;

		public int index;

		internal void IONALCKIEOG(GameObject go)
		{
			onClick?.Invoke(index);
		}

		public OOJNGPIIFBG()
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

	private Action<PFFEPAHCOLI> FAPMMFAGJFE;

	public HDPEHEPCJPD IMANAFKHDDF;

	public int JFDBEBMJNEE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text EHJJHDDOCPM;

	private GFButton BHMBNPHKLKN;

	private RectTransform HCCCMKBBEIF;

	private RectTransform DLKGNKNFGEA;

	private Component JAKDJPNCGMH;

	private Image GCLAMIDCKEG;

	private RectTransform HDNOCBKKKCH;

	private RectTransform ONJEPNEHPFF;

	private Image IHOKAIMKAEC;

	private Component HBIICEPNCLH;

	private Animator BDOHHLOOFPP;

	private Component FPKEGPJIAHE;

	private RectTransform PJDDKBPFDHA;

	private RectTransform CMKLGAFEKJI;

	private GFButton FBCLCCGJPPP;

	private RectTransform EKJGDDINJEG;

	private RectTransform NKIAHJHJNLN;

	private RectTransform DCHIELBJNIC;

	public void MHEEICBDOEE()
	{
	}

	public PFFEPAHCOLI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void GHFBIPNAGJM(bool JJBLGHEKMCD)
	{
		FBCLCCGJPPP.interactable = JJBLGHEKMCD;
	}

	public void PKBKGFGNFBL(HDPEHEPCJPD IMANAFKHDDF, Action<HDPEHEPCJPD> FAPMMFAGJFE = null)
	{
		CFKHIDLMKEL CS_0024_003C_003E8__locals11 = new CFKHIDLMKEL();
		CS_0024_003C_003E8__locals11.onClick = FAPMMFAGJFE;
		CS_0024_003C_003E8__locals11.unlockData = IMANAFKHDDF;
		this.IMANAFKHDDF = CS_0024_003C_003E8__locals11.unlockData;
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(CS_0024_003C_003E8__locals11.unlockData.LOFOELMBDBM);
		if (CS_0024_003C_003E8__locals11.unlockData.PAPJDGEPNMB == 2 || CS_0024_003C_003E8__locals11.unlockData.PAPJDGEPNMB == 3)
		{
			GCLAMIDCKEG.KJKHOEOBEPE(JLDANEKNAAH: true);
			LEHLFIHMDPK dataById = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(CS_0024_003C_003E8__locals11.unlockData.CEFIFEKCNNL[0]);
			BNJBENDKAPP dataById2 = LKPKEOCIFAI.MIFGFBHKOBM.GetDataById(dataById.ICHENGEAMGJ);
			GCLAMIDCKEG.sprite = APCFNMEIDEM.HGJMPLEJCPI(dataById2.PEFKNNBECBM);
		}
		else
		{
			GCLAMIDCKEG.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		int value = Singleton<KCCEOAPFOEH>.Instance.PBFBBPMKLLI(CS_0024_003C_003E8__locals11.unlockData.IHCHOJFOAAJ);
		BDOHHLOOFPP.SetInteger("Switch", value);
		DCHIELBJNIC.KJKHOEOBEPE(JLDANEKNAAH: false);
		bool jLDANEKNAAH = Singleton<KCCEOAPFOEH>.Instance.HOKFAFIOLLN(CS_0024_003C_003E8__locals11.unlockData);
		HDNOCBKKKCH.KJKHOEOBEPE(jLDANEKNAAH);
		MHCKECCEIAH.DCCGIKDBLPO(FBCLCCGJPPP).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals11.onClick?.Invoke(CS_0024_003C_003E8__locals11.unlockData);
		};
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		EHJJHDDOCPM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNum");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		JAKDJPNCGMH = EBPOFLJGDIC.GMBACJEEACH<Component>("mImg_IconPay");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		ONJEPNEHPFF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GoldConsume");
		IHOKAIMKAEC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_CostIcon");
		HBIICEPNCLH = EBPOFLJGDIC.GMBACJEEACH<Component>("mImg_Bar");
		BDOHHLOOFPP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Self");
		FPKEGPJIAHE = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_IconFeature");
		PJDDKBPFDHA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpFinish");
		CMKLGAFEKJI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpIcon");
		FBCLCCGJPPP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LobbyCleanItem");
		EKJGDDINJEG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgBgNormal");
		NKIAHJHJNLN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgBgLock");
		DCHIELBJNIC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AvatarMax");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(POAKFPDCHCF MMPKPAEKMHG, int JFDBEBMJNEE, Action<int> FAPMMFAGJFE = null)
	{
		OOJNGPIIFBG CS_0024_003C_003E8__locals4 = new OOJNGPIIFBG();
		CS_0024_003C_003E8__locals4.onClick = FAPMMFAGJFE;
		CS_0024_003C_003E8__locals4.index = JFDBEBMJNEE;
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(MMPKPAEKMHG.LGAPKKMEMLO);
		GCLAMIDCKEG.sprite = APCFNMEIDEM.HGJMPLEJCPI(MMPKPAEKMHG.GFFGPEFPMMF);
		if (MMPKPAEKMHG.FEDNBMLDFPE == 1)
		{
			string jOKMLKMJMFD = "Main/Lobby/Clean/Part/" + MMPKPAEKMHG.EKOGLCCPAPK;
			HDNOCBKKKCH.KJKHOEOBEPE(Singleton<EDKIFPKEJCF>.Instance.KNNDKJODPIM(jOKMLKMJMFD) > 0);
		}
		else
		{
			HDNOCBKKKCH.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (!Singleton<KCCEOAPFOEH>.Instance.AOEHMNIPLBF(MMPKPAEKMHG.FDDMBOMMIPI) || MMPKPAEKMHG.LBMALCOBPLO > Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL)
		{
			ONJEPNEHPFF.KJKHOEOBEPE(!MMPKPAEKMHG.NDOHFEGLJOC);
			if (MMPKPAEKMHG.JINKPHMFNAN.Count > 0)
			{
				IHOKAIMKAEC.sprite = APCFNMEIDEM.JDOODAFMHIC(MMPKPAEKMHG.JINKPHMFNAN.First().Key);
				EHJJHDDOCPM.text = MMPKPAEKMHG.JINKPHMFNAN.First().Value.ToString();
				if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(MMPKPAEKMHG.JINKPHMFNAN.First().Key, 0L) >= MMPKPAEKMHG.JINKPHMFNAN.First().Value)
				{
					EHJJHDDOCPM.color = BJELBPNBMGF.JPDCCPKBBJJ("403D38");
				}
				else
				{
					EHJJHDDOCPM.color = OGHFECDKBND.PKGCJACBLPD;
				}
				DCHIELBJNIC.KJKHOEOBEPE(MMPKPAEKMHG.EHDGFHEKNMC >= 1);
			}
			BDOHHLOOFPP.SetInteger("Switch", 0);
		}
		else if (Singleton<KCCEOAPFOEH>.Instance.OOIACOFHJGD(MMPKPAEKMHG.EKOGLCCPAPK))
		{
			ONJEPNEHPFF.KJKHOEOBEPE(JLDANEKNAAH: false);
			BDOHHLOOFPP.SetInteger("Switch", 2);
			DCHIELBJNIC.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			ONJEPNEHPFF.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (MMPKPAEKMHG.JINKPHMFNAN.Count > 0)
			{
				IHOKAIMKAEC.sprite = APCFNMEIDEM.JDOODAFMHIC(MMPKPAEKMHG.JINKPHMFNAN.First().Key);
				EHJJHDDOCPM.text = MMPKPAEKMHG.JINKPHMFNAN.First().Value.ToString();
				if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(MMPKPAEKMHG.JINKPHMFNAN.First().Key, 0L) >= MMPKPAEKMHG.JINKPHMFNAN.First().Value)
				{
					EHJJHDDOCPM.color = BJELBPNBMGF.JPDCCPKBBJJ("403D38");
				}
				else
				{
					EHJJHDDOCPM.color = OGHFECDKBND.PKGCJACBLPD;
				}
				DCHIELBJNIC.KJKHOEOBEPE(MMPKPAEKMHG.EHDGFHEKNMC >= 1);
			}
			BDOHHLOOFPP.SetInteger("Switch", 1);
		}
		MHCKECCEIAH.DCCGIKDBLPO(FBCLCCGJPPP).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals4.onClick?.Invoke(CS_0024_003C_003E8__locals4.index);
		};
	}
}
