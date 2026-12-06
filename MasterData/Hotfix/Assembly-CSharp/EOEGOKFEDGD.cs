using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EOEGOKFEDGD : LAFHHMMEIFI
{
	private List<uint> EOHAEHNFGAL;

	private KHLHEMECDPM FDNGKGCIFJB;

	private LDLDDKKCPLH KNJIBGLMBJP;

	private uint MDJNOLMPGEP;

	private List<GKKMDBGIBEP> PPECOIMLGOC = new List<GKKMDBGIBEP>();

	private bool HJCCOMMOEAB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text PDBODOOLDOD;

	private UICountdown PCLDJIPGNJB;

	private Button CLGCPGOHAND;

	private RectTransform CFHHCJPAGIG;

	private UIReplaceSkin OOHGBMAODPJ;

	private GFButton MFOACPGPPMN;

	private Text JLANDIPLNBF;

	private Text MKGMOAALMBG;

	private Text BFHCDDBABKH;

	private Text PMJNMNCODMF;

	private Image OKNOCNJOBPK;

	private Image BOKOCDPDGON;

	private Image JLAOPHIJGLJ;

	private SuperGridScrollerController DGAKDPOCMLA;

	private GFButton AIPBNCDFPMP;

	private GFButton OGIFLEFHDFE;

	private RectTransform HEOLPIGDFCC;

	private RectTransform CCHKFGCIEJL;

	private Animator KNLOEPNJDIK;

	private Image IBHCEFLAIKB;

	private ImageGroupColor KOLJHAFIMMH;

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	[CompilerGenerated]
	private void BFCALFDIPGG()
	{
		AFHEODOLNAO();
	}

	[CompilerGenerated]
	private void NPONELLBBMF()
	{
		DPPLMCHMJPC();
	}

	private void EEGBAMBNDKP()
	{
		foreach (GKKMDBGIBEP item in PPECOIMLGOC)
		{
			item.CFDCBILPOGN(MDJNOLMPGEP);
		}
	}

	private void LCIPLJHFBPC(bool LHIODEKMKLG)
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(MDJNOLMPGEP);
		if (dataById == null)
		{
			return;
		}
		OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(dataById.JJJJFNFNCAI[0]);
		if (dataById2 != null)
		{
			if (dataById2.DEMILDDLMBN.Equals(string.Empty))
			{
				OKNOCNJOBPK.color = Color.white;
				BOKOCDPDGON.color = Color.white;
				KOLJHAFIMMH.HEJDOGFIPMM(Color.white);
			}
			else
			{
				OKNOCNJOBPK.color = BJELBPNBMGF.JPDCCPKBBJJ(dataById2.DEMILDDLMBN);
				BOKOCDPDGON.color = BJELBPNBMGF.JPDCCPKBBJJ(dataById2.DEMILDDLMBN);
				KOLJHAFIMMH.HEJDOGFIPMM(BJELBPNBMGF.JPDCCPKBBJJ(dataById2.DEMILDDLMBN));
			}
			JLAOPHIJGLJ.sprite = APCFNMEIDEM.DJPIJMGCPPB("Icon/Avatar/Avatar_Whole_" + dataById2.CLPIBAHMDDP);
			if (LHIODEKMKLG)
			{
				KNLOEPNJDIK.SetTrigger("Switch");
			}
			BFHCDDBABKH.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
			PCODPEIDJAH dataById3 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(dataById2.AFALBEJNOGK);
			PMJNMNCODMF.text = dataById3.LOFOELMBDBM.EFBNCCHMFCE;
			AIPBNCDFPMP.transform.parent.KJKHOEOBEPE(Singleton<KDNAIFILDIH>.Instance.EOACMDIDFFB(dataById2));
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PDBODOOLDOD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextName");
		PCLDJIPGNJB = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mUICountdown_Time");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Detail");
		CFHHCJPAGIG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Detail");
		OOHGBMAODPJ = EBPOFLJGDIC.GMBACJEEACH<UIReplaceSkin>("mUIReplaceSkin_WorldBossEndItem");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Goto");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		MKGMOAALMBG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BtnCost");
		BFHCDDBABKH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SkinName");
		PMJNMNCODMF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AvatarName");
		OKNOCNJOBPK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SkinDeco");
		BOKOCDPDGON = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SkinDeco1");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		DGAKDPOCMLA = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGrid_SkinList");
		AIPBNCDFPMP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Part");
		OGIFLEFHDFE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Type");
		HEOLPIGDFCC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SoldOut");
		CCHKFGCIEJL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SoldBtn");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		IBHCEFLAIKB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Deco1");
		KOLJHAFIMMH = EBPOFLJGDIC.GMBACJEEACH<ImageGroupColor>("mImgGroup_Color");
	}

	private void KFPHNKPNIPP(LoopGridViewItem BPNAMLNEDMJ)
	{
		GKKMDBGIBEP gKKMDBGIBEP = new GKKMDBGIBEP(BPNAMLNEDMJ.transform);
		gKKMDBGIBEP.LFOBCGNGCPB = OJEECEJIDFF;
		PPECOIMLGOC.Add(gKKMDBGIBEP);
		BPNAMLNEDMJ.DMLAAAJAFLL = gKKMDBGIBEP;
	}

	private void AFHEODOLNAO()
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(MDJNOLMPGEP);
		if (dataById != null)
		{
			OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(dataById.JJJJFNFNCAI[0]);
			if (dataById2 != null && dataById2 != null)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSkinDescriptionDialog, new GNHHLMOFCEC.GNHFFGNCPFF(dataById2, GNHHLMOFCEC.LIDIICAHPEO.RepalceableModel));
			}
		}
	}

	private void DPPLMCHMJPC()
	{
		uint aCPHPMADMEP = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL).NEFPHCKAMHC.KBPCOLMMOPB();
		KANEFAGNFOO.AMGGBKPCAPK lCHDHKPOFMB = new KANEFAGNFOO.AMGGBKPCAPK
		{
			LBDGPDDJFGL = KNJIBGLMBJP.IHCHOJFOAAJ,
			ACPHPMADMEP = aCPHPMADMEP
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISkinGiftPackBuyDialog, lCHDHKPOFMB);
	}

	public override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		HJCCOMMOEAB = false;
	}

	private void PENPJMOFLIJ()
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(MDJNOLMPGEP);
		if (dataById != null)
		{
			OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(dataById.JJJJFNFNCAI[0]);
			if (dataById2 != null && dataById2 != null)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSkinDescriptionDialog, new GNHHLMOFCEC.GNHFFGNCPFF(dataById2));
			}
		}
	}

	[CompilerGenerated]
	private void FPABMLAFMEE()
	{
		PENPJMOFLIJ();
	}

	public override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		HJCCOMMOEAB = false;
	}

	public EOEGOKFEDGD(Transform IIHMKDNGOAA)
	{
		HJCCOMMOEAB = false;
		CABFAEFNFJI(IIHMKDNGOAA);
		FAGHHFMMNLH();
	}

	private void PPLLHILLAJP()
	{
		BBAHFHJFANH();
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		PDBODOOLDOD.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		JLANDIPLNBF.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
		PCLDJIPGNJB.KJKHOEOBEPE(JLDANEKNAAH: true);
		PCLDJIPGNJB.GMBABDPHHIL(DFENLGALDEA);
		CCHKFGCIEJL.KJKHOEOBEPE(!KNJIBGLMBJP.NGIAOPAAMNG());
		HEOLPIGDFCC.KJKHOEOBEPE(KNJIBGLMBJP.NGIAOPAAMNG());
		LCIPLJHFBPC(LHIODEKMKLG: false);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem MHKAFCPGLBK)
	{
		(MHKAFCPGLBK.DMLAAAJAFLL as GKKMDBGIBEP).MNCDGGGKNPH(EOHAEHNFGAL.get_Item(JFDBEBMJNEE), MDJNOLMPGEP);
	}

	public void MHEEICBDOEE()
	{
	}

	private void MFOEHOFKJFL()
	{
		FDNGKGCIFJB = null;
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		EOHAEHNFGAL = new List<uint>();
		if (dataById == null || MFOJJCADFLK.FNGCCMMKDEK(dataById.BIHHIMKLKGC))
		{
			return;
		}
		uint num = dataById.BIHHIMKLKGC.KBPCOLMMOPB();
		if (num == 0)
		{
			return;
		}
		FDNGKGCIFJB = LKPKEOCIFAI.GFPDNAOJING.GetDataById(num);
		KNJIBGLMBJP = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(FDNGKGCIFJB.BJHIGAPDGBP);
		if (FDNGKGCIFJB == null)
		{
			return;
		}
		List<MPCAEBJJGFD> list = HOMJKCMHFCE.FKPHOLEIBBK(FDNGKGCIFJB.NLDIEBOKMDP);
		if (list.Count <= 0)
		{
			return;
		}
		int iMJMMNPMIEH = list.get_Item(0).IMJMMNPMIEH;
		CNDLNOCNNAM dataById2 = LKPKEOCIFAI.PPNMBKEDGLO.GetDataById(iMJMMNPMIEH);
		if (dataById2 == null)
		{
			return;
		}
		foreach (List<uint> item in dataById2.LMNFHLNBNOA())
		{
			foreach (uint item2 in item)
			{
				EOHAEHNFGAL.Add(item2);
			}
		}
		MDJNOLMPGEP = EOHAEHNFGAL.get_Item(0);
	}

	private void BBAHFHJFANH()
	{
		if (!HJCCOMMOEAB)
		{
			HJCCOMMOEAB = true;
			MFOEHOFKJFL();
			DGAKDPOCMLA.NDHGHLJMJKB = EOHAEHNFGAL.Count;
			DGAKDPOCMLA.FFBODONHIOJ();
			DGAKDPOCMLA.CHMBEHKCGJE(0);
		}
	}

	public override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CPCHHGOFGPK.JPPFKIJODAG(MFOACPGPPMN.gameObject, () =>
		{
			DPPLMCHMJPC();
		});
		CPCHHGOFGPK.JPPFKIJODAG(OGIFLEFHDFE.gameObject, () =>
		{
			PENPJMOFLIJ();
		});
		CPCHHGOFGPK.JPPFKIJODAG(AIPBNCDFPMP.gameObject, () =>
		{
			AFHEODOLNAO();
		});
		DGAKDPOCMLA.FNDPOPNPFMI = KFPHNKPNIPP;
		DGAKDPOCMLA.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	private void OJEECEJIDFF(uint JCLIANGLPBP)
	{
		MDJNOLMPGEP = JCLIANGLPBP;
		EEGBAMBNDKP();
		LCIPLJHFBPC(LHIODEKMKLG: true);
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		PPLLHILLAJP();
	}
}
