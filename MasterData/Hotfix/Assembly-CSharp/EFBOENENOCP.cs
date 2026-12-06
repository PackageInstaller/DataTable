using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EFBOENENOCP : CNPHHJPJIGD
{
	private int PBBKCEIPGGB;

	private List<uint> FOFAIDLOIGL;

	private List<uint> FLCLIPKLIJL;

	private CLDHDCMPAOB ENLMGGLOEFO;

	private static string FDLKMOGNPML = "{0}/{1}";

	private IMILEHJOKIB KAIEEDGEBEP;

	private ComScreenItemV2 DEHEFBAMMLN;

	private Animator EOBHELMIIEL;

	private int LHIODEKMKLG = Animator.StringToHash("Switch");

	private ELFHGMIKNKC GDNEOGBMPII;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text BIHBJKGMHLJ;

	private Text HBLIMLMDCOG;

	private Text JLANDIPLNBF;

	private Text ALECGJNLLNK;

	private Button DFLMCCHECNG;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild EIOLKJPFNDD;

	private SuperGridScrollerController CMKMNMPAKDE;

	private RectTransform IIFEABDNMHO;

	private Image FIHLBNBAENG;

	private RectTransform FOPFPIDHGJO;

	private RectTransform LAAFPKIIJNJ;

	private RectTransform JJKJHFKIDIE;

	private Image DEAACEKKILK;

	private Image FLMFDPIBHDB;

	private TextImgColorList JBOKBACBHMH;

	private RectTransform GAJNMMIBOMI;

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		GDNEOGBMPII?.OFCHJEBIIKP();
		GDNEOGBMPII = null;
		IMGJCKONECM.JHDPODMPLPF = null;
		IMGJCKONECM.GMMEEFDMEPH = -1;
		if (ENLMGGLOEFO != null)
		{
			ENLMGGLOEFO.GCOIBHGFMOC();
			ENLMGGLOEFO = null;
		}
		DEHEFBAMMLN.NKDMNMGGGKE();
	}

	private void HLJGLJDHNLF(bool NHCMEJDAFLG = true)
	{
		FOFAIDLOIGL = (List<uint>)DEHEFBAMMLN.FNOOFEDENDP();
		if (NHCMEJDAFLG)
		{
			IMGJCKONECM.GMMEEFDMEPH = (int)FOFAIDLOIGL.get_Item(0);
			PBBKCEIPGGB = 0;
		}
		CMKMNMPAKDE.NDHGHLJMJKB = FOFAIDLOIGL.Count;
		CMKMNMPAKDE.FFBODONHIOJ();
		GDNEOGBMPII = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(4, (object MJEDJNCLCDE) =>
		{
			CMKMNMPAKDE.CHMBEHKCGJE(PBBKCEIPGGB, IBNEEGGFFAD: false);
		});
	}

	private string DGFIEEJBPII()
	{
		uint pEFADPLBLEE = (uint)IMGJCKONECM.GMMEEFDMEPH;
		uint num = Singleton<LMAIIFAKIDH>.Instance.NPJOGPAAPOI(pEFADPLBLEE);
		if (num != 0)
		{
			MCBADPAOMJF dataById = LKPKEOCIFAI.JGKBGEIEEOH.GetDataById(num);
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(275131), "<color=#d67849>" + dataById.KFJCBOOLFIP.EFBNCCHMFCE + "</color>");
		}
		HashSet<uint> hashSet = Singleton<LMAIIFAKIDH>.Instance.HDECGBFFKIL(pEFADPLBLEE);
		if (hashSet != null)
		{
			using HashSet<uint>.Enumerator enumerator = hashSet.GetEnumerator();
			if (enumerator.MoveNext())
			{
				FNMBMMLEPIP dataById2 = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(enumerator.Current);
				if (!enumerator.MoveNext())
				{
					return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(275133), "<color=#d67849>" + dataById2.EAJCEDBIOPF.EFBNCCHMFCE + "</color>");
				}
				FNMBMMLEPIP dataById3 = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(enumerator.Current);
				if (!enumerator.MoveNext())
				{
					return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(275134), "<color=#d67849>" + dataById2.EAJCEDBIOPF.EFBNCCHMFCE + "</color>", "<color=#d67849>" + dataById3.EAJCEDBIOPF.EFBNCCHMFCE + "</color>");
				}
				FNMBMMLEPIP dataById4 = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(enumerator.Current);
				return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(275135), "<color=#d67849>" + dataById2.EAJCEDBIOPF.EFBNCCHMFCE + "</color>", "<color=#d67849>" + dataById3.EAJCEDBIOPF.EFBNCCHMFCE + "</color>", "<color=#d67849>" + dataById4.EAJCEDBIOPF.EFBNCCHMFCE + "</color>");
			}
		}
		return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(275131), "???");
	}

	private int DMDFGFGAADG(uint GFHNAHCPKBN)
	{
		return GFHNAHCPKBN switch
		{
			3u => 275139, 
			4u => 275137, 
			5u => 275138, 
			_ => 275139, 
		};
	}

	private void LGCNDICBEGJ()
	{
		DEHEFBAMMLN.LGCNDICBEGJ();
		FOFAIDLOIGL = (List<uint>)DEHEFBAMMLN.FNOOFEDENDP();
	}

	private void JHDPODMPLPF()
	{
		MNCDGGGKNPH();
	}

	protected override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		DEHEFBAMMLN.AKHPANHMLIF();
		LGCNDICBEGJ();
		if (IMGJCKONECM.GMMEEFDMEPH == -1)
		{
			IMGJCKONECM.GMMEEFDMEPH = DFHDJGCEFMK();
		}
		HLJGLJDHNLF(NHCMEJDAFLG: false);
		IMGJCKONECM.JHDPODMPLPF = JHDPODMPLPF;
		MNCDGGGKNPH(LLFIIBDIACI: true);
		PNDICDNABLP();
	}

	private int DFHDJGCEFMK()
	{
		int result = (int)FOFAIDLOIGL.get_Item(0);
		PBBKCEIPGGB = 0;
		for (int i = 0; i < FOFAIDLOIGL.Count; i++)
		{
			if (Singleton<LMAIIFAKIDH>.Instance.GEJAJHGGJLI(FOFAIDLOIGL.get_Item(i)))
			{
				result = (int)FOFAIDLOIGL.get_Item(i);
				PBBKCEIPGGB = i;
				break;
			}
		}
		return result;
	}

	[CompilerGenerated]
	private void CHEHOIPIOAB()
	{
		HLJGLJDHNLF();
	}

	private void MNCDGGGKNPH(bool LLFIIBDIACI = false)
	{
		bool flag = Singleton<LMAIIFAKIDH>.Instance.EILOBDBCBDO((uint)IMGJCKONECM.GMMEEFDMEPH);
		IIFEABDNMHO.KJKHOEOBEPE(JLDANEKNAAH: true);
		GAJNMMIBOMI.KJKHOEOBEPE(flag);
		if (ENLMGGLOEFO != null)
		{
			ENLMGGLOEFO.GCOIBHGFMOC();
			ENLMGGLOEFO = null;
		}
		ENLMGGLOEFO = JIJPKODOOEP.AOBGABCNDCB((uint)IMGJCKONECM.GMMEEFDMEPH, LAAFPKIIJNJ);
		ENLMGGLOEFO.ACCJPAIOENB(!flag);
		UIRedPointWatcher.FNHOIPPPNIL(JJKJHFKIDIE, DIMDDAKHCEB.BIMPPNHBIPG((uint)IMGJCKONECM.GMMEEFDMEPH));
		if (flag)
		{
			FNMBMMLEPIP dataById = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(IMGJCKONECM.GMMEEFDMEPH);
			DCLHIBHKHKB.text = dataById.LDDFOPIDMDE.EFBNCCHMFCE;
			JLANDIPLNBF.text = dataById.NPJOLLGPCEH.EFBNCCHMFCE;
			int num = Singleton<LMAIIFAKIDH>.Instance.AMPNNABGFFE((uint)IMGJCKONECM.GMMEEFDMEPH);
			if (dataById.GIOENGCMHKE.Count > 0)
			{
				if ((uint)(num - 1) <= 1u)
				{
					KAIEEDGEBEP.ODABMLGKIBL.text = dataById.FIFBCOBFDDG[Math.Max(num - 1, 0)].ToString();
				}
				else
				{
					KAIEEDGEBEP.ODABMLGKIBL.text = dataById.FIFBCOBFDDG[0].ToString();
				}
				BIHBJKGMHLJ.text = HOMJKCMHFCE.OEFJKLGKDEC(DMDFGFGAADG(dataById.NMNNDHHFFIC));
				switch (dataById.NMNNDHHFFIC)
				{
				case 3u:
					HBLIMLMDCOG.text = HOMJKCMHFCE.OEFJKLGKDEC(275155);
					KAIEEDGEBEP.NJLJNFOPLFF(1);
					break;
				case 4u:
					HBLIMLMDCOG.text = ((num == 1) ? HOMJKCMHFCE.OEFJKLGKDEC(275154) : HOMJKCMHFCE.OEFJKLGKDEC(275155));
					KAIEEDGEBEP.NJLJNFOPLFF((num != 1) ? 1 : 0);
					break;
				case 5u:
					HBLIMLMDCOG.text = HOMJKCMHFCE.OEFJKLGKDEC(275155);
					KAIEEDGEBEP.NJLJNFOPLFF(1);
					break;
				}
			}
			JIJPKODOOEP.IPPHEICEFJM(DEAACEKKILK, (LMAIIFAKIDH.CAIGMFBNPEB)dataById.HAKLEJAHAPC);
			JIJPKODOOEP.ABJHFFNICFB(FLMFDPIBHDB, JBOKBACBHMH, (LMAIIFAKIDH.CAIGMFBNPEB)dataById.HAKLEJAHAPC);
			PAOLEIDHFDP(BLMAOJBOADE: true);
		}
		else
		{
			FLMFDPIBHDB.color = JBOKBACBHMH.ImageColor.get_Item(3);
			DEAACEKKILK.sprite = APCFNMEIDEM.MACCCIEPAOO("Img_KittyCafeHandbook_Quality_4");
			DCLHIBHKHKB.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(275130), HOMJKCMHFCE.OEFJKLGKDEC(275128));
			JLANDIPLNBF.text = DGFIEEJBPII();
			PAOLEIDHFDP(BLMAOJBOADE: false);
		}
		if (!LLFIIBDIACI)
		{
			EOBHELMIIEL.SetTrigger(LHIODEKMKLG);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void LHHHPBKIBJF(int JFDBEBMJNEE, LoopGridViewItem HPPBJHDCLJE)
	{
		uint num = FOFAIDLOIGL.get_Item(JFDBEBMJNEE);
		BCAPJIINEAD obj = HPPBJHDCLJE.DMLAAAJAFLL as BCAPJIINEAD;
		obj.PKBKGFGNFBL(num, JFDBEBMJNEE);
		bool bBIDFCCAKMM = IMGJCKONECM.GMMEEFDMEPH == num;
		obj.NKKEJDKGIKJ(bBIDFCCAKMM);
		obj.BIAOPJMJOEO(FFJIENICOFH);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BIHBJKGMHLJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextSpecial");
		HBLIMLMDCOG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextFirst");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		DFLMCCHECNG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnPopular");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EIOLKJPFNDD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpScreen");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		IIFEABDNMHO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNormal");
		FIHLBNBAENG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Coffee");
		FOPFPIDHGJO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCoffee");
		LAAFPKIIJNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Chr");
		JJKJHFKIDIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnPopular");
		DEAACEKKILK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityColor ");
		FLMFDPIBHDB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityDeco1");
		JBOKBACBHMH = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mImgTextColorList_QualityDeco1");
		GAJNMMIBOMI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpType");
	}

	private void OFJNDIKMHEI(LoopGridViewItem OIAPNLFMIFI)
	{
		BCAPJIINEAD iMBDBDFDNLH = new BCAPJIINEAD(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void FFJIENICOFH(uint PEFADPLBLEE, BCAPJIINEAD OIAPNLFMIFI)
	{
		IMGJCKONECM.GMMEEFDMEPH = (int)PEFADPLBLEE;
		if (PBBKCEIPGGB != -1)
		{
			LoopGridViewItem loopGridViewItem = CMKMNMPAKDE.LKJODPPBHEN(PBBKCEIPGGB);
			if ((bool)loopGridViewItem && loopGridViewItem.DMLAAAJAFLL != null)
			{
				(loopGridViewItem.DMLAAAJAFLL as BCAPJIINEAD)?.OOBMAFNFHCM();
				(loopGridViewItem.DMLAAAJAFLL as BCAPJIINEAD)?.NKKEJDKGIKJ(BBIDFCCAKMM: false);
			}
		}
		PBBKCEIPGGB = OIAPNLFMIFI.JGHOMMNALCB;
		OIAPNLFMIFI.NKKEJDKGIKJ(BBIDFCCAKMM: true);
	}

	public EFBOENENOCP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		EOBHELMIIEL = IIOABMACGMK.GetComponent<Animator>();
		CMKMNMPAKDE.PLPAJEHLGFB = LHHHPBKIBJF;
		CMKMNMPAKDE.FNDPOPNPFMI = OFJNDIKMHEI;
		int num = Singleton<LMAIIFAKIDH>.Instance.HMAOAJGOOEK();
		DPGHLAKJKEL dataById = LKPKEOCIFAI.OJMKKDIAAOG.GetDataById(num);
		FLCLIPKLIJL = Singleton<LMAIIFAKIDH>.Instance.EFLCBICIFBF((int)dataById.OCJHLDHJBDC);
		KAIEEDGEBEP = new IMILEHJOKIB(DFLMCCHECNG.transform);
		MHCKECCEIAH.DCCGIKDBLPO(KAIEEDGEBEP.EFDKONBCKGP).onClick = MJDALOICBEB;
		DEHEFBAMMLN = Singleton<NNHAJKKJGGJ>.Instance.IIBDIEDGBLD(EIOLKJPFNDD.gameObject, FLCLIPKLIJL, () =>
		{
			HLJGLJDHNLF();
		});
	}

	protected override void FALCDMCOLAO()
	{
		GDNEOGBMPII?.OFCHJEBIIKP();
		GDNEOGBMPII = null;
		IMGJCKONECM.JHDPODMPLPF = null;
		if (ENLMGGLOEFO != null)
		{
			ENLMGGLOEFO.GCOIBHGFMOC();
			ENLMGGLOEFO = null;
		}
		KAIEEDGEBEP.MHEEICBDOEE();
		DEHEFBAMMLN.NKDMNMGGGKE();
		DEHEFBAMMLN.MHEEICBDOEE();
		DEHEFBAMMLN = null;
	}

	private void PNDICDNABLP()
	{
		int num = Singleton<LMAIIFAKIDH>.Instance.HMAOAJGOOEK();
		DPGHLAKJKEL dataById = LKPKEOCIFAI.OJMKKDIAAOG.GetDataById(num);
		ALECGJNLLNK.text = string.Format(FDLKMOGNPML, Singleton<LMAIIFAKIDH>.Instance.LNKBINEIGEB((int)dataById.OCJHLDHJBDC), FOFAIDLOIGL.Count);
	}

	private void MJDALOICBEB(GameObject ILBHDFODPJI)
	{
		if (Singleton<LMAIIFAKIDH>.Instance.GEJAJHGGJLI((uint)IMGJCKONECM.GMMEEFDMEPH))
		{
			Singleton<LMAIIFAKIDH>.Instance.KKPPDMBEOAF((uint)IMGJCKONECM.GMMEEFDMEPH);
		}
	}

	private void PAOLEIDHFDP(bool BLMAOJBOADE)
	{
		if (BLMAOJBOADE)
		{
			FNMBMMLEPIP dataById = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(IMGJCKONECM.GMMEEFDMEPH);
			if (dataById.HAKLEJAHAPC == 5)
			{
				uint num = Singleton<LMAIIFAKIDH>.Instance.GDJPGBAFEAB(dataById.OBLCBPDOBOI);
				if (num != 0)
				{
					FOPFPIDHGJO.KJKHOEOBEPE(JLDANEKNAAH: true);
					MMNMOENLJMI dataById2 = LKPKEOCIFAI.EIKMPICLICC.GetDataById(num);
					FIHLBNBAENG.sprite = APCFNMEIDEM.EMGCMEFOLIM(dataById2.LPJJJAIBMCO);
				}
				else
				{
					FOPFPIDHGJO.KJKHOEOBEPE(JLDANEKNAAH: false);
				}
			}
			else
			{
				FOPFPIDHGJO.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		else
		{
			FOPFPIDHGJO.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	[CompilerGenerated]
	private void JIPPLIEGHFI(object MJEDJNCLCDE)
	{
		CMKMNMPAKDE.CHMBEHKCGJE(PBBKCEIPGGB, IBNEEGGFFAD: false);
	}
}
