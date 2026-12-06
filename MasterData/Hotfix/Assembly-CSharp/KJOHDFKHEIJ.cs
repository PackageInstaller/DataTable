using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KJOHDFKHEIJ
{
	[CompilerGenerated]
	private sealed class JKGPKKDEFAF
	{
		public uint id;

		public KJOHDFKHEIJ _003C_003E4__this;

		public JKGPKKDEFAF()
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

		internal void NGDBAGFFFEM()
		{
			_003C_003E4__this.GLMKMBEGLBH(id, _003C_003E4__this.MDOEPDEILIN);
		}
	}

	private const uint KGCBILACJHC = 2u;

	[CompilerGenerated]
	private ELCLECKEIGP.DJHIIOKMHGH IGFACIHNPMN__BackingField;

	[CompilerGenerated]
	private int KIDODLABFEO__BackingField;

	private List<GCLCOEKFMAH> MOLLBAIAKEA = new List<GCLCOEKFMAH>();

	private Action<KJOHDFKHEIJ> LCFOKDFLPPJ;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton BHMBNPHKLKN;

	private Animator BDOHHLOOFPP;

	private Image NBPOCKDHPGP;

	private Text JLLDEAEFBBJ;

	private Image FANAECILGBB;

	private Text JPHHEMKJIKF;

	private RectTransform HGJPKMGEJHA;

	private ScrollListChild PLBHBMKCKME;

	private RectTransform DLKGNKNFGEA;

	private RectTransform HDNOCBKKKCH;

	private Text LDIMAGLOLCN;

	private Image NDJLMJHLAGO;

	private TextImgColorList AFDGOIELJCC;

	public ELCLECKEIGP.DJHIIOKMHGH MDOEPDEILIN
	{
		[CompilerGenerated]
		get
		{
			return IGFACIHNPMN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IGFACIHNPMN__BackingField = value;
		}
	}

	public int JGHOMMNALCB
	{
		[CompilerGenerated]
		get
		{
			return KIDODLABFEO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KIDODLABFEO__BackingField = value;
		}
	}

	private void JOMHGNNDNDC(bool INKLLJLDMCA, string IHOJBNAMOAI)
	{
		BDOHHLOOFPP.SetBool("UnLock", !INKLLJLDMCA);
		PLBHBMKCKME.KJKHOEOBEPE(!INKLLJLDMCA);
		LDIMAGLOLCN.text = IHOJBNAMOAI;
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		BHMBNPHKLKN.interactable = !AEGBDPPNNHC;
		if (AEGBDPPNNHC)
		{
			Singleton<ELCLECKEIGP>.Instance.EJEJLDKDMCG(MDOEPDEILIN.AKFBPHIKGDJ.JMKKBGLBBEP);
			CEJJMJODDOJ(IDJOLHPECMD: false);
		}
	}

	private void GLMKMBEGLBH(uint IHCHOJFOAAJ, ELCLECKEIGP.DJHIIOKMHGH LJHJIADJGLI)
	{
		BHMBNPHKLKN.onClick.Invoke();
		DALNMNILJPK.DNEOIPFGIAP lCHDHKPOFMB = new DALNMNILJPK.DNEOIPFGIAP
		{
			CKOEAFHBGGN = IHCHOJFOAAJ,
			HGEGBGBIFDN = LJHJIADJGLI.BJHIGAPDGBP
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGymGameItemDialog, lCHDHKPOFMB);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		BDOHHLOOFPP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Self");
		NBPOCKDHPGP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ChrLeft");
		JLLDEAEFBBJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NameLeft");
		FANAECILGBB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ChrRight");
		JPHHEMKJIKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NameRight");
		HGJPKMGEJHA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Watched");
		PLBHBMKCKME = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpPropsList");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		NDJLMJHLAGO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Tag");
		AFDGOIELJCC = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_Tag");
	}

	[CompilerGenerated]
	private void IFABJFJLMBB(GameObject BPHHALPPCME)
	{
		if (MDOEPDEILIN != null)
		{
			if (OINOJLCNEIH(out var CKHELPNANHC))
			{
				PDOCNHDPILG.DLPJCGHFIBL(CKHELPNANHC);
			}
			else
			{
				LCFOKDFLPPJ?.Invoke(this);
			}
		}
	}

	public KJOHDFKHEIJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		BDOHHLOOFPP.keepAnimatorControllerStateOnDisable = true;
		BHMBNPHKLKN.HNHNMLLJGOI((GameObject BPHHALPPCME) =>
		{
			if (MDOEPDEILIN != null)
			{
				if (OINOJLCNEIH(out var CKHELPNANHC))
				{
					PDOCNHDPILG.DLPJCGHFIBL(CKHELPNANHC);
				}
				else
				{
					LCFOKDFLPPJ?.Invoke(this);
				}
			}
		});
	}

	private void NGCAJCKPPCM()
	{
		IPGHLHANMKG iPGHLHANMKG = MDOEPDEILIN.AKFBPHIKGDJ;
		if (iPGHLHANMKG != null)
		{
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(iPGHLHANMKG.KENHNJAEDFL);
			PCODPEIDJAH dataById2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(iPGHLHANMKG.PEFIKOHHFCA);
			NBPOCKDHPGP.sprite = APCFNMEIDEM.MGDHICNJGFG(dataById?.CLPIBAHMDDP);
			JLLDEAEFBBJ.text = dataById2?.LOFOELMBDBM.EFBNCCHMFCE ?? "";
			OOEDOMCFFAM dataById3 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(iPGHLHANMKG.MMKJDGLHHMH);
			PCODPEIDJAH dataById4 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(iPGHLHANMKG.LHHDFCELKMB);
			FANAECILGBB.sprite = APCFNMEIDEM.MGDHICNJGFG(dataById3?.CLPIBAHMDDP);
			JPHHEMKJIKF.text = dataById4?.LOFOELMBDBM.EFBNCCHMFCE ?? "";
		}
	}

	private void EKLNFDPMOHG()
	{
		IPGHLHANMKG iPGHLHANMKG = MDOEPDEILIN.AKFBPHIKGDJ;
		if (iPGHLHANMKG != null)
		{
			uint num = iPGHLHANMKG.FCMKJABEDAA;
			string oICLNGFHCKK = Singleton<ELCLECKEIGP>.Instance.KHLMMGHBCKM((ELCLECKEIGP.BBPACABGNMM)num);
			NDJLMJHLAGO.sprite = APCFNMEIDEM.JKJJINICGJN(oICLNGFHCKK);
			if (num - 1 < AFDGOIELJCC.ImageColor.Count)
			{
				NDJLMJHLAGO.color = AFDGOIELJCC.ImageColor.get_Item((int)(num - 1));
			}
		}
	}

	private bool OINOJLCNEIH(out string CKHELPNANHC)
	{
		CKHELPNANHC = string.Empty;
		if (MDOEPDEILIN == null)
		{
			return false;
		}
		bool flag = false;
		if (MDOEPDEILIN.BFNMHCFDELN == ELCLECKEIGP.KFIEOPFFIDK.LockedCuzTime)
		{
			string text = DKPKAKAEJLO.FGFEBGGJAKA((uint)((int)Singleton<ELCLECKEIGP>.Instance.IFJJKBIAPBP + (int)MDOEPDEILIN.AKFBPHIKGDJ.PJGLDKEOBNI) - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
			CKHELPNANHC = HOMJKCMHFCE.OEFJKLGKDEC(802510, text);
			flag = true;
		}
		if (!flag && MDOEPDEILIN.BFNMHCFDELN == ELCLECKEIGP.KFIEOPFFIDK.LockedCuzPre)
		{
			MJMMGICIOHO dataById = LKPKEOCIFAI.CKGGLKEHLCH.GetDataById(MDOEPDEILIN.AKFBPHIKGDJ.MCFNCFFNAAJ);
			object[] array = new object[1];
			JPKBLHJDOAI jPKBLHJDOAI = dataById?.KFJCBOOLFIP;
			array[0] = ((jPKBLHJDOAI != null) ? JPKBLHJDOAI.MEKONCAOKFG(jPKBLHJDOAI) : "");
			CKHELPNANHC = HOMJKCMHFCE.OEFJKLGKDEC(808006, array);
			flag = true;
		}
		JOMHGNNDNDC(flag, CKHELPNANHC);
		return flag;
	}

	public void PKBKGFGNFBL(ELCLECKEIGP.DJHIIOKMHGH DMLAAAJAFLL, int JFDBEBMJNEE, Action<KJOHDFKHEIJ> JJKNCOLEFOO)
	{
		MDOEPDEILIN = DMLAAAJAFLL;
		JGHOMMNALCB = JFDBEBMJNEE;
		LCFOKDFLPPJ = JJKNCOLEFOO;
		if (MDOEPDEILIN != null)
		{
			NGCAJCKPPCM();
			EKLNFDPMOHG();
			KHIFGNHPHBA();
			BFPFCMHFCDO();
			if (!OINOJLCNEIH(out var _))
			{
				bool flag = Singleton<ELCLECKEIGP>.Instance.LBPMEPMJCDC(MDOEPDEILIN.BJHIGAPDGBP);
				CEJJMJODDOJ(!flag);
			}
			else
			{
				CEJJMJODDOJ(IDJOLHPECMD: false);
			}
		}
	}

	private void CEJJMJODDOJ(bool IDJOLHPECMD)
	{
		HDNOCBKKKCH.KJKHOEOBEPE(IDJOLHPECMD);
	}

	private void KHIFGNHPHBA()
	{
		HGJPKMGEJHA.KJKHOEOBEPE(MDOEPDEILIN.BFNMHCFDELN == ELCLECKEIGP.KFIEOPFFIDK.Completed);
	}

	public void MHEEICBDOEE()
	{
		foreach (GCLCOEKFMAH item in MOLLBAIAKEA)
		{
			item.MHEEICBDOEE();
		}
		MOLLBAIAKEA.Clear();
	}

	private void BFPFCMHFCDO()
	{
		IPGHLHANMKG iPGHLHANMKG = MDOEPDEILIN.AKFBPHIKGDJ;
		if (iPGHLHANMKG == null)
		{
			return;
		}
		List<uint> list = iPGHLHANMKG.PDEEOEDOEGA.Keys.ToList();
		list.Sort();
		for (int i = 0; (long)i < 2L; i++)
		{
			if (i >= MOLLBAIAKEA.Count)
			{
				Transform iIHMKDNGOAA = PLBHBMKCKME.GHHMGPGKEBD();
				MOLLBAIAKEA.Add(new GCLCOEKFMAH(iIHMKDNGOAA));
			}
			if (i >= list.Count)
			{
				MOLLBAIAKEA.get_Item(i).PKBKGFGNFBL(0u);
				continue;
			}
			JKGPKKDEFAF CS_0024_003C_003E8__locals7 = new JKGPKKDEFAF();
			CS_0024_003C_003E8__locals7._003C_003E4__this = this;
			CS_0024_003C_003E8__locals7.id = list.get_Item(i);
			uint iNBEPFFJIJG = iPGHLHANMKG.PDEEOEDOEGA[CS_0024_003C_003E8__locals7.id];
			MOLLBAIAKEA.get_Item(i).PKBKGFGNFBL(CS_0024_003C_003E8__locals7.id, iNBEPFFJIJG, () =>
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.GLMKMBEGLBH(CS_0024_003C_003E8__locals7.id, CS_0024_003C_003E8__locals7._003C_003E4__this.MDOEPDEILIN);
			});
		}
	}
}
