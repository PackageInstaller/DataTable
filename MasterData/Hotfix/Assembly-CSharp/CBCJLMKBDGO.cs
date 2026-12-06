using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CBCJLMKBDGO
{
	[CompilerGenerated]
	private sealed class HDBFIELKIMH
	{
		public CCACJCMPLPE chipData;

		public CBCJLMKBDGO _003C_003E4__this;

		public FPMEMJGMAJF _003C_003E9__1;

		internal void CGBKABCIPCH(int ret)
		{
			if (ret == -1000001)
			{
				_003C_003E4__this.AIGJGMNLGKL(chipData);
			}
		}

		internal void FOBAHHBGOPE(bool isOn)
		{
			if (isOn == chipData.GMAAODLDPNI)
			{
				return;
			}
			Singleton<CDKEAIBCBLG>.Instance.LPGGAHBACIJ(chipData.BJHIGAPDGBP, isOn, (int ret) =>
			{
				if (ret == -1000001)
				{
					_003C_003E4__this.AIGJGMNLGKL(chipData);
				}
			});
		}

		public HDBFIELKIMH()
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
	private sealed class MDHNPDOPJFG
	{
		public GFPDJEOLCMC coreChip;

		public MDHNPDOPJFG()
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

		internal void LHLMGOCJBKD(GameObject o)
		{
			PLMLENLHCCD.PKFOFNKKNMC lCHDHKPOFMB = new PLMLENLHCCD.PKFOFNKKNMC
			{
				JONOLPJOCKG = 1,
				OLEBFBNCDFH = coreChip.BJHIGAPDGBP
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSupportChipPartsReplacePanel, lCHDHKPOFMB);
		}
	}

	[CompilerGenerated]
	private sealed class BNHLDKEMBNG
	{
		public GFPDJEOLCMC chipData;

		public CBCJLMKBDGO _003C_003E4__this;

		public FPMEMJGMAJF _003C_003E9__1;

		internal void OGKMNHBGFMN(bool isOn)
		{
			if (isOn == chipData.GMAAODLDPNI)
			{
				return;
			}
			Singleton<CDKEAIBCBLG>.Instance.GNOKKLGIAHM(chipData.BJHIGAPDGBP, isOn, (int ret) =>
			{
				if (ret == -1000001)
				{
					_003C_003E4__this.FDJKGBEHCBP(chipData);
				}
			});
		}

		public BNHLDKEMBNG()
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

		internal void JJDBDFKIJHH(int ret)
		{
			if (ret == -1000001)
			{
				_003C_003E4__this.FDJKGBEHCBP(chipData);
			}
		}
	}

	private object ILMCIKHNKDB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text KOLGCLAAODI;

	private Text APKDNHLAMPL;

	private Image JACADCHOLAN;

	private Image LCKKCOKLMAN;

	private Image JFFBIOLGOOG;

	private ScrollListChild ELDEJKNDLCB;

	private Text HKEELKNACOI;

	private UIRichText JJAIBAEIBDI;

	private Image MJKBJGEFNAM;

	private GFToggle ALLNLEHBKFJ;

	private Button MBJNIMKJDGM;

	private RectTransform CIKIPLMPJHJ;

	private RectTransform DLKGNKNFGEA;

	private RectTransform LIKIPOLGHFO;

	private RectTransform AKFMLBBBLBL;

	private ScrollListChild FBKMOKDCFMO;

	private RectTransform DLPMECBHHME;

	private RectTransform GNBKKFBKFMI;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private bool LHPNLCDDGJJ()
	{
		if (ILMCIKHNKDB == null)
		{
			return false;
		}
		return ILMCIKHNKDB is GFPDJEOLCMC;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KOLGCLAAODI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChipName");
		APKDNHLAMPL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChipType");
		JACADCHOLAN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Rank");
		LCKKCOKLMAN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImprintIcon");
		JFFBIOLGOOG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ChipBreakNum");
		ELDEJKNDLCB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_CoreChipAttribute");
		HKEELKNACOI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChipSkillNameAndLevel");
		JJAIBAEIBDI = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mText_ChipSkillDes");
		MJKBJGEFNAM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Break");
		ALLNLEHBKFJ = EBPOFLJGDIC.GMBACJEEACH<GFToggle>("mToggle_Lock");
		MBJNIMKJDGM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_ChipDetail");
		CIKIPLMPJHJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChipDetail");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		LIKIPOLGHFO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCore");
		AKFMLBBBLBL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBreakNum");
		FBKMOKDCFMO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_BaseChipAttribute");
		DLPMECBHHME = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBase");
		GNBKKFBKFMI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ButtomBtn");
	}

	public CBCJLMKBDGO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private bool BOJDPPCICOE()
	{
		if (ILMCIKHNKDB == null)
		{
			return false;
		}
		return ILMCIKHNKDB is CCACJCMPLPE;
	}

	public void PKBKGFGNFBL(object DMLAAAJAFLL, bool AJPLKDNFJHJ)
	{
		if (DMLAAAJAFLL != null)
		{
			ILMCIKHNKDB = DMLAAAJAFLL;
			ACCIJFAGCJA(AJPLKDNFJHJ);
			PHOEDPEKNAD(AJPLKDNFJHJ);
		}
	}

	private void PHOEDPEKNAD(bool AJPLKDNFJHJ)
	{
		MDHNPDOPJFG CS_0024_003C_003E8__locals12 = new MDHNPDOPJFG();
		if (!LHPNLCDDGJJ())
		{
			return;
		}
		CS_0024_003C_003E8__locals12.coreChip = ILMCIKHNKDB as GFPDJEOLCMC;
		EGAJENCNBJL eGAJENCNBJL = CS_0024_003C_003E8__locals12.coreChip.INPCDELNIBI();
		if (eGAJENCNBJL != null)
		{
			KOLGCLAAODI.text = JPKBLHJDOAI.MEKONCAOKFG(eGAJENCNBJL.MOLMKCBPIAH);
			APKDNHLAMPL.text = HOMJKCMHFCE.OEFJKLGKDEC(823001);
			APCFNMEIDEM.KCDPEBICDPI((int)CS_0024_003C_003E8__locals12.coreChip.MCGAGLHLLPG, LCKKCOKLMAN);
			JACADCHOLAN.color = HOMJKCMHFCE.BNKHNBLJLLJ(CS_0024_003C_003E8__locals12.coreChip.KKDEEFDHFBM(), JACADCHOLAN.color.a);
			AKFMLBBBLBL.EJIOKCJNFOL(JMIBAFKJDJF: true);
			KOHOOBALENF.ANHHACKHMLD(MJKBJGEFNAM, CS_0024_003C_003E8__locals12.coreChip.ABNCCEFKMDP, eGAJENCNBJL.BIKAHDKDGHE, true);
			KOHOOBALENF.FJNDJDPCFMI(JFFBIOLGOOG, CS_0024_003C_003E8__locals12.coreChip.ABNCCEFKMDP + 1, eGAJENCNBJL.BIKAHDKDGHE + 1, true);
			LIKIPOLGHFO.EJIOKCJNFOL(JMIBAFKJDJF: true);
			DLPMECBHHME.EJIOKCJNFOL(JMIBAFKJDJF: false);
			GNBKKFBKFMI.EJIOKCJNFOL(AJPLKDNFJHJ && CS_0024_003C_003E8__locals12.coreChip.ABNCCEFKMDP < eGAJENCNBJL.BIKAHDKDGHE);
			FDJKGBEHCBP(CS_0024_003C_003E8__locals12.coreChip);
			FBKMOKDCFMO.PNIJEOPHBEE();
			HOOKCBGHHLC hOOKCBGHHLC = CS_0024_003C_003E8__locals12.coreChip.CMFKNPKNIGO();
			if (hOOKCBGHHLC != null)
			{
				HKEELKNACOI.text = hOOKCBGHHLC.LOFOELMBDBM.EFBNCCHMFCE + KOMCKEPGAAF.MJIJPLDACEL(hOOKCBGHHLC.CBLHHMLLKCE);
				string text = EOICOPLMKAL.JGDNDCLHBNO(hOOKCBGHHLC.IHCHOJFOAAJ);
				JJAIBAEIBDI.GetComponent<UIRichText>()?.EDGMLECEGOB(null);
				JJAIBAEIBDI.text = text;
			}
			CDKEAIBCBLG.DEPNOIDIMHC(CS_0024_003C_003E8__locals12.coreChip, ELDEJKNDLCB);
			Text text2 = MBJNIMKJDGM.transform.Find("Root/GrpText/Text_Name")?.GetComponent<Text>();
			if (text2 != null)
			{
				text2.text = HOMJKCMHFCE.OEFJKLGKDEC(823008);
			}
			MHCKECCEIAH.DCCGIKDBLPO(MBJNIMKJDGM).onClick = (GameObject o) =>
			{
				PLMLENLHCCD.PKFOFNKKNMC lCHDHKPOFMB = new PLMLENLHCCD.PKFOFNKKNMC
				{
					JONOLPJOCKG = 1,
					OLEBFBNCDFH = CS_0024_003C_003E8__locals12.coreChip.BJHIGAPDGBP
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSupportChipPartsReplacePanel, lCHDHKPOFMB);
			};
			NDFBEFMLEDL(CS_0024_003C_003E8__locals12.coreChip);
		}
	}

	public void MHEEICBDOEE()
	{
		MHCKECCEIAH.DCCGIKDBLPO(MBJNIMKJDGM).onClick = null;
	}

	public void GNJLEIANCPI(CCACJCMPLPE ILMCIKHNKDB)
	{
		HDBFIELKIMH CS_0024_003C_003E8__locals6 = new HDBFIELKIMH();
		CS_0024_003C_003E8__locals6.chipData = ILMCIKHNKDB;
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		ALLNLEHBKFJ.LIBEDOBEFKF();
		ALLNLEHBKFJ.onValueChanged.AddListener((bool isOn) =>
		{
			if (isOn != CS_0024_003C_003E8__locals6.chipData.GMAAODLDPNI)
			{
				Singleton<CDKEAIBCBLG>.Instance.LPGGAHBACIJ(CS_0024_003C_003E8__locals6.chipData.BJHIGAPDGBP, isOn, (int ret) =>
				{
					if (ret == -1000001)
					{
						CS_0024_003C_003E8__locals6._003C_003E4__this.AIGJGMNLGKL(CS_0024_003C_003E8__locals6.chipData);
					}
				});
			}
		});
	}

	private void ACCIJFAGCJA(bool AJPLKDNFJHJ)
	{
		if (!BOJDPPCICOE())
		{
			return;
		}
		CCACJCMPLPE cCACJCMPLPE = ILMCIKHNKDB as CCACJCMPLPE;
		KJJCMBGPOAE kJJCMBGPOAE = cCACJCMPLPE.INPCDELNIBI();
		if (kJJCMBGPOAE != null)
		{
			KOLGCLAAODI.text = JPKBLHJDOAI.MEKONCAOKFG(kJJCMBGPOAE.MOLMKCBPIAH);
			APKDNHLAMPL.text = HOMJKCMHFCE.OEFJKLGKDEC(823002);
			APCFNMEIDEM.KCDPEBICDPI((int)cCACJCMPLPE.MCGAGLHLLPG, LCKKCOKLMAN);
			JACADCHOLAN.color = HOMJKCMHFCE.BNKHNBLJLLJ(cCACJCMPLPE.EHJGHLOHAAP(), JACADCHOLAN.color.a);
			AKFMLBBBLBL.EJIOKCJNFOL(JMIBAFKJDJF: false);
			LIKIPOLGHFO.EJIOKCJNFOL(JMIBAFKJDJF: false);
			DLPMECBHHME.EJIOKCJNFOL(JMIBAFKJDJF: true);
			GNBKKFBKFMI.EJIOKCJNFOL(AJPLKDNFJHJ);
			AIGJGMNLGKL(cCACJCMPLPE);
			CDKEAIBCBLG.DCOKEIOEKOF(cCACJCMPLPE, FBKMOKDCFMO);
			Text text = MBJNIMKJDGM.transform.Find("Root/GrpText/Text_Name")?.GetComponent<Text>();
			if (text != null)
			{
				text.text = HOMJKCMHFCE.OEFJKLGKDEC(823007);
			}
			bool flag = LobbyHelper.CPNLJKGNMAK() && !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene;
			MBJNIMKJDGM.transform.parent.EJIOKCJNFOL(!flag);
			MHCKECCEIAH.DCCGIKDBLPO(MBJNIMKJDGM).onClick = (GameObject o) =>
			{
				Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.Barrack);
				(Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE(OPAIOHOAACK.Barrack) as PLDJEJPNAMB)?.FCHGPGONDMM(KGLHBNLBMMA: true, PLDJEJPNAMB.KEFDPJLHFCE.Support);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSupportMainPanel);
			};
			GNJLEIANCPI(cCACJCMPLPE);
		}
	}

	public void NDFBEFMLEDL(GFPDJEOLCMC ILMCIKHNKDB)
	{
		BNHLDKEMBNG CS_0024_003C_003E8__locals6 = new BNHLDKEMBNG();
		CS_0024_003C_003E8__locals6.chipData = ILMCIKHNKDB;
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		ALLNLEHBKFJ.LIBEDOBEFKF();
		ALLNLEHBKFJ.onValueChanged.AddListener((bool isOn) =>
		{
			if (isOn != CS_0024_003C_003E8__locals6.chipData.GMAAODLDPNI)
			{
				Singleton<CDKEAIBCBLG>.Instance.GNOKKLGIAHM(CS_0024_003C_003E8__locals6.chipData.BJHIGAPDGBP, isOn, (int ret) =>
				{
					if (ret == -1000001)
					{
						CS_0024_003C_003E8__locals6._003C_003E4__this.FDJKGBEHCBP(CS_0024_003C_003E8__locals6.chipData);
					}
				});
			}
		});
	}

	public void AIGJGMNLGKL(CCACJCMPLPE ILMCIKHNKDB)
	{
		bool flag = ILMCIKHNKDB.GMAAODLDPNI;
		GFToggle aLLNLEHBKFJ = ALLNLEHBKFJ;
		if (aLLNLEHBKFJ.isOn != flag)
		{
			aLLNLEHBKFJ.SetIsOnWithoutNotify(flag);
			aLLNLEHBKFJ.NNOOAIPJDMF(flag);
		}
	}

	public void FDJKGBEHCBP(GFPDJEOLCMC ILMCIKHNKDB)
	{
		bool flag = ILMCIKHNKDB.GMAAODLDPNI;
		GFToggle aLLNLEHBKFJ = ALLNLEHBKFJ;
		if (aLLNLEHBKFJ.isOn != flag)
		{
			aLLNLEHBKFJ.SetIsOnWithoutNotify(flag);
			aLLNLEHBKFJ.NNOOAIPJDMF(flag);
		}
	}
}
