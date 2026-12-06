using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Activities.ActivityKittyCafe;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MFNLNMMIDAP : NFGMGLEHCMD
{
	private List<AIJGAHNDALM> FPJCMIPHMCC = new List<AIJGAHNDALM>(3);

	private RepeatedField<uint> DLKNANHLDID;

	private Animator EOBHELMIIEL;

	private int LHIODEKMKLG = Animator.StringToHash("Switch");

	private Text GJPMNGMCICH;

	private AJKNCHEJGEA LHOHBODNCDL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text PCDAIGGMDHP;

	private Button GFKJCDIECBK;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild FNBLHGINFIM;

	private SuperGridScrollerController FEGBOKJAHCJ;

	private RectTransform IFPEEKIAIJG;

	private Text MDPHBEDHNFI;

	private Text IKHMHJJCBEB;

	private RectTransform EOHECAADGAN;

	private Text DCLHIBHKHKB;

	private RectTransform EAGNMJDPHIL;

	private ScrollListChild GIBDNCBPLFG;

	private RectTransform DLKGNKNFGEA;

	private RectTransform KLCEEGBDPEG;

	private GFButton NDHJMEADGPD;

	private GFButton NMLPJKFKOEG;

	private Text GAPBBEOBNKF;

	private RectTransform GNKBEFFADIE;

	private Text NIGKADBICFO;

	private Text OFCMKPLABOG;

	private RectTransform LAAFPKIIJNJ;

	private Image LBHEJMDLBEI;

	private Image GBDMLFHHAMF;

	private Image FOBCCEGPHCE;

	protected override void FALCDMCOLAO()
	{
		PCFANCANBJF();
		IMGJCKONECM.KGECGOCFIML = null;
	}

	private void KGECGOCFIML()
	{
		MNCDGGGKNPH();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PCDAIGGMDHP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lock");
		GFKJCDIECBK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnStart");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		FNBLHGINFIM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Goal_Content");
		FEGBOKJAHCJ = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpListDate");
		IFPEEKIAIJG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpFestival");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		IKHMHJJCBEB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GuestLevel");
		EOHECAADGAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnStart");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		EAGNMJDPHIL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RareGuest");
		GIBDNCBPLFG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Goal");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		KLCEEGBDPEG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Achieved");
		NDHJMEADGPD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Left");
		NMLPJKFKOEG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Right");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		GNKBEFFADIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finish");
		NIGKADBICFO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_guestNum");
		OFCMKPLABOG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_bestLevel");
		LAAFPKIIJNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Chr");
		LBHEJMDLBEI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Chr");
		GBDMLFHHAMF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Empty");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
	}

	private void MCBEBOIMGCK()
	{
		MCBADPAOMJF dataById = LKPKEOCIFAI.JGKBGEIEEOH.GetDataById(IMGJCKONECM.GBBLCAPLFEH);
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= dataById.BJOBIOMLHOD)
		{
			PCFANCANBJF();
			MNCDGGGKNPH();
		}
		else
		{
			PCDAIGGMDHP.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(275077), NJLJGIPKOMP.DPNHHMCGAOC(dataById.BJOBIOMLHOD));
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		PCFANCANBJF();
		DLKNANHLDID = null;
		IMGJCKONECM.KGECGOCFIML = null;
	}

	[CompilerGenerated]
	private void PNDPBFCHBLI(object LCHDHKPOFMB)
	{
		MCBEBOIMGCK();
	}

	public MFNLNMMIDAP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		EOBHELMIIEL = IIOABMACGMK.GetComponent<Animator>();
		FEGBOKJAHCJ.FNDPOPNPFMI = KFPHNKPNIPP;
		FEGBOKJAHCJ.PLPAJEHLGFB = IBKHNIKNMJB;
		MHCKECCEIAH.DCCGIKDBLPO(GFKJCDIECBK).onClick = FDLJOFLLPCM;
		MHCKECCEIAH.DCCGIKDBLPO(NDHJMEADGPD).onClick = DAHOMMONDGD;
		MHCKECCEIAH.DCCGIKDBLPO(NMLPJKFKOEG).onClick = KPMHAFBJMKL;
		GJPMNGMCICH = GFKJCDIECBK.GetComponentInChildren<Text>();
	}

	private void DAHOMMONDGD(GameObject ILBHDFODPJI)
	{
		int index = Math.Max(EBLGNAHHJOA() - 1, 0);
		IMGJCKONECM.GBBLCAPLFEH = DLKNANHLDID[index];
	}

	public void MHEEICBDOEE()
	{
	}

	private void BBBMAOBOJMP()
	{
		PCFANCANBJF();
		LHOHBODNCDL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object LCHDHKPOFMB) =>
		{
			MCBEBOIMGCK();
		}, null, -1);
	}

	private void MNCDGGGKNPH(bool BIEDCEFJHGO = false)
	{
		PCFANCANBJF();
		if (IMGJCKONECM.GBBLCAPLFEH == 0)
		{
			return;
		}
		MCBADPAOMJF dataById = LKPKEOCIFAI.JGKBGEIEEOH.GetDataById(IMGJCKONECM.GBBLCAPLFEH);
		DCLHIBHKHKB.text = dataById.KFJCBOOLFIP.EFBNCCHMFCE;
		string text = dataById.FAJOABKODDO;
		text = ((text == null || !text.Contains("Main_Festival")) ? "" : text.Replace("Main_Festival", "Level"));
		FOBCCEGPHCE.sprite = APCFNMEIDEM.MACCCIEPAOO(text);
		bool flag = Singleton<LMAIIFAKIDH>.Instance.CIOHLCDKADJ(IMGJCKONECM.GBBLCAPLFEH);
		bool flag2 = Singleton<LMAIIFAKIDH>.Instance.GOAENMHGIFA(IMGJCKONECM.GBBLCAPLFEH);
		if (flag)
		{
			EOHECAADGAN.KJKHOEOBEPE(JLDANEKNAAH: true);
			KLCEEGBDPEG.KJKHOEOBEPE(JLDANEKNAAH: false);
			DLKGNKNFGEA.KJKHOEOBEPE(JLDANEKNAAH: false);
			GNKBEFFADIE.KJKHOEOBEPE(flag2);
			GJPMNGMCICH.text = HOMJKCMHFCE.OEFJKLGKDEC(flag2 ? 275161 : 275125);
		}
		else
		{
			KLCEEGBDPEG.KJKHOEOBEPE(JLDANEKNAAH: false);
			EOHECAADGAN.KJKHOEOBEPE(JLDANEKNAAH: false);
			DLKGNKNFGEA.KJKHOEOBEPE(JLDANEKNAAH: true);
			GNKBEFFADIE.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= dataById.BJOBIOMLHOD)
			{
				PCDAIGGMDHP.text = HOMJKCMHFCE.OEFJKLGKDEC(275106);
			}
			else
			{
				PCDAIGGMDHP.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(275077), NJLJGIPKOMP.DPNHHMCGAOC(dataById.BJOBIOMLHOD));
				BBBMAOBOJMP();
			}
		}
		List<uint> list = Singleton<LMAIIFAKIDH>.Instance.OEMAIEFKACA(dataById.NNOABMEPPBB);
		if (FPJCMIPHMCC.Count < list.Count)
		{
			for (int i = FPJCMIPHMCC.Count; i <= list.Count; i++)
			{
				FPJCMIPHMCC.Add(new AIJGAHNDALM(GIBDNCBPLFG.JBJILGPFMHJ()));
			}
		}
		for (int j = 0; j < FPJCMIPHMCC.Count; j++)
		{
			if (j < list.Count)
			{
				FPJCMIPHMCC.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: true);
				FPJCMIPHMCC.get_Item(j).PKBKGFGNFBL(list.get_Item(j));
			}
			else
			{
				FPJCMIPHMCC.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
			}
		}
		uint num = Singleton<LMAIIFAKIDH>.Instance.AGGCLOPNFEC(dataById.LNOPKIOKCKE);
		if (num != 0)
		{
			LBHEJMDLBEI.KJKHOEOBEPE(flag2);
			GBDMLFHHAMF.KJKHOEOBEPE(!flag2);
			if (flag2)
			{
				LKIGGIKILNI dataById2 = LKPKEOCIFAI.FIGPAAHJIEM.GetDataById(num);
				JIJPKODOOEP.GNNPHGEDHHK(LBHEJMDLBEI, dataById2.OBLCBPDOBOI);
			}
		}
		EAGNMJDPHIL.KJKHOEOBEPE(num != 0);
		int num2 = EBLGNAHHJOA();
		NDHJMEADGPD.transform.KJKHOEOBEPE(num2 != 0);
		NMLPJKFKOEG.transform.KJKHOEOBEPE(num2 != DLKNANHLDID.Count - 1);
		GAPBBEOBNKF.text = (num2 + 1).ToString();
		FEGBOKJAHCJ.NDHGHLJMJKB = DLKNANHLDID.Count;
		FEGBOKJAHCJ.FFBODONHIOJ();
		int num3 = Singleton<LMAIIFAKIDH>.Instance.FEIBPEGCMNO(dataById.LNOPKIOKCKE);
		NIGKADBICFO.text = $"{HOMJKCMHFCE.OEFJKLGKDEC(275102)} {num3}";
		MIACDPAEBHD dataById3 = LKPKEOCIFAI.JNLHLMKEPJK.GetDataById(dataById.DPFKLJOGLIF);
		OFCMKPLABOG.text = HOMJKCMHFCE.OEFJKLGKDEC(275103) + " " + dataById3.DPFKLJOGLIF.EFBNCCHMFCE;
		if (!BIEDCEFJHGO)
		{
			EOBHELMIIEL.SetTrigger(LHIODEKMKLG);
		}
	}

	protected override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		DLKNANHLDID = Singleton<LMAIIFAKIDH>.Instance.HEADNLLPICI();
		if (IMGJCKONECM.GBBLCAPLFEH == 0)
		{
			MCBADPAOMJF mCBADPAOMJF = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.MFKJNBOIMGL();
			if (mCBADPAOMJF != null)
			{
				IMGJCKONECM.GBBLCAPLFEH = mCBADPAOMJF.BJHIGAPDGBP;
			}
			else
			{
				uint iMBDBDFDNLH = DLKNANHLDID[0];
				foreach (uint item in DLKNANHLDID)
				{
					if (Singleton<LMAIIFAKIDH>.Instance.CIOHLCDKADJ(item))
					{
						iMBDBDFDNLH = item;
					}
				}
				IMGJCKONECM.GBBLCAPLFEH = iMBDBDFDNLH;
			}
		}
		IMGJCKONECM.KGECGOCFIML = KGECGOCFIML;
		MNCDGGGKNPH(BIEDCEFJHGO: true);
	}

	private void KFPHNKPNIPP(LoopGridViewItem FJBGLHBOJJI)
	{
		EIOCJPAOFNK iMBDBDFDNLH = new EIOCJPAOFNK(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void KPMHAFBJMKL(GameObject ILBHDFODPJI)
	{
		int index = Math.Min(EBLGNAHHJOA() + 1, DLKNANHLDID.Count - 1);
		IMGJCKONECM.GBBLCAPLFEH = DLKNANHLDID[index];
	}

	private void PCFANCANBJF()
	{
		if (LHOHBODNCDL != null)
		{
			LHOHBODNCDL.OFCHJEBIIKP();
			LHOHBODNCDL = null;
		}
	}

	private int EBLGNAHHJOA()
	{
		for (int i = 0; i < DLKNANHLDID.Count; i++)
		{
			if (DLKNANHLDID[i] == IMGJCKONECM.GBBLCAPLFEH)
			{
				return i;
			}
		}
		return 0;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void FDLJOFLLPCM(GameObject ILBHDFODPJI)
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		MCBADPAOMJF dataById = LKPKEOCIFAI.JGKBGEIEEOH.GetDataById(IMGJCKONECM.GBBLCAPLFEH, ignoreEmpty: true);
		if (num >= dataById.BJOBIOMLHOD)
		{
			Singleton<LMAIIFAKIDH>.Instance.CPABKIPFJMH(IMGJCKONECM.GBBLCAPLFEH);
		}
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		(OIAPNLFMIFI.DMLAAAJAFLL as EIOCJPAOFNK).PKBKGFGNFBL(JFDBEBMJNEE, Singleton<LMAIIFAKIDH>.Instance.CIOHLCDKADJ(DLKNANHLDID[JFDBEBMJNEE]));
	}
}
