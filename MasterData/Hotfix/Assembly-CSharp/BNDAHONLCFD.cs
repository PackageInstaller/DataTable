using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BNDAHONLCFD
{
	private List<MMHMPMJMHHN> GINBBJILDEJ = new List<MMHMPMJMHHN>();

	private List<MMHMPMJMHHN> PAPHDDJCAPO = new List<MMHMPMJMHHN>();

	private List<uint> FIMOHHMMJGA = new List<uint>();

	public MMHMPMJMHHN BMGMMIOIKBP;

	private JCBIIKLGCCD PMHJOPOHAPM;

	private JCBIIKLGCCD JLBILPGALMI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text PDBODOOLDOD;

	private Text DCMBJCNLOPN;

	private Text PKFKHBDEMNG;

	private ScrollListChild FAALMOIFKAC;

	private Component HJILLEJACJN;

	private RectTransform GIGIBDCPNPK;

	private Image IIFOGNJODMD;

	private Image OLLHFPJANGP;

	private Image JKOJCJNILPM;

	private RectTransform GAJNMMIBOMI;

	private Image HJJFKAAPBBD;

	private ScrollRect MNKKBCOADOF;

	private Animator NDDEDDLFIPA;

	private Image BAHNNJJDHLL;

	private void MPCNKJNKGOL()
	{
		LKPKEOCIFAI.PBKIOJKNIAI.ForcePreLoadAll();
		List<MMHMPMJMHHN> list = LKPKEOCIFAI.PBKIOJKNIAI.GetList();
		PAPHDDJCAPO.Clear();
		GINBBJILDEJ.Clear();
		FIMOHHMMJGA.Clear();
		foreach (MMHMPMJMHHN item in list)
		{
			if (item.PAPJDGEPNMB == 1 && !MFDKDAHIGMG(item.IHCHOJFOAAJ))
			{
				GINBBJILDEJ.Add(item);
				FIMOHHMMJGA.Add(item.IHCHOJFOAAJ);
				FIMOHHMMJGA.AddRange(item.NLMOIPKKPHK);
			}
			else if (item.PAPJDGEPNMB == 2 && !MFDKDAHIGMG(item.IHCHOJFOAAJ))
			{
				PAPHDDJCAPO.Add(item);
				FIMOHHMMJGA.Add(item.IHCHOJFOAAJ);
				FIMOHHMMJGA.AddRange(item.NLMOIPKKPHK);
			}
		}
		PAPHDDJCAPO = ((IEnumerable<MMHMPMJMHHN>)PAPHDDJCAPO).OrderByDescending((Func<MMHMPMJMHHN, uint>)((MMHMPMJMHHN cardData) =>
		{
			//IL_0004: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0006: Stack underflow*/ > (nint)checked((nuint)(double)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		})).ThenBy((Func<MMHMPMJMHHN, uint>)((MMHMPMJMHHN cardData) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		})).ThenBy((Func<MMHMPMJMHHN, bool>)((MMHMPMJMHHN cardData) =>
		{
			double num = ((double[])/*Error near IL_0002: Stack underflow*/)[5];
			if (!(num <= num))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Metadata token must be either a methoddef, memberref or methodspec*/;
		}))
			.ToList();
		GINBBJILDEJ = ((IEnumerable<MMHMPMJMHHN>)GINBBJILDEJ).OrderByDescending((Func<MMHMPMJMHHN, uint>)((MMHMPMJMHHN cardData) =>
		{
			//IL_0004: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0006: Stack underflow*/ > (nint)checked((nuint)(double)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		})).ThenBy((Func<MMHMPMJMHHN, uint>)((MMHMPMJMHHN cardData) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		})).ThenBy((Func<MMHMPMJMHHN, bool>)((MMHMPMJMHHN cardData) =>
		{
			double num = ((double[])/*Error near IL_0002: Stack underflow*/)[5];
			if (!(num <= num))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Metadata token must be either a methoddef, memberref or methodspec*/;
		}))
			.ToList();
	}

	private bool MFDKDAHIGMG(uint MCIINMAPGGK)
	{
		return FIMOHHMMJGA.Contains(MCIINMAPGGK);
	}

	public void FJCKNDEFDKB()
	{
		BMGMMIOIKBP = PAPHDDJCAPO.get_Item(0);
		LPGHBBNLIFA();
		PMHJOPOHAPM.NKKEJDKGIKJ(BMGMMIOIKBP);
		JLBILPGALMI.NKKEJDKGIKJ(BMGMMIOIKBP);
		MNKKBCOADOF.verticalNormalizedPosition = 1f;
		PDDKCICBCNF();
	}

	private void COKFDBMFOJN(MMHMPMJMHHN NJGENGMECOO)
	{
		PMHJOPOHAPM.JGCNDOKNHNG();
		JLBILPGALMI.JGCNDOKNHNG();
		BMGMMIOIKBP = NJGENGMECOO;
		PDDKCICBCNF();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		PDBODOOLDOD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextName");
		DCMBJCNLOPN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Desc");
		PKFKHBDEMNG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_1");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		HJILLEJACJN = EBPOFLJGDIC.GMBACJEEACH<Component>("mSuperGridScrollerController_GrpDetailsList");
		GIGIBDCPNPK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChrExclusive");
		IIFOGNJODMD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SkillIcon");
		OLLHFPJANGP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Head");
		JKOJCJNILPM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_PropsIcon");
		GAJNMMIBOMI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpType");
		HJJFKAAPBBD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Quality");
		MNKKBCOADOF = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpDetailsList");
		NDDEDDLFIPA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpCardGuide");
		BAHNNJJDHLL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Quality2");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public BNDAHONLCFD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MPCNKJNKGOL();
	}

	public void FALCDMCOLAO()
	{
		FAALMOIFKAC.PNIJEOPHBEE();
		PMHJOPOHAPM = null;
		JLBILPGALMI = null;
	}

	private void PDDKCICBCNF()
	{
		IIFOGNJODMD.KJKHOEOBEPE(JLDANEKNAAH: false);
		JKOJCJNILPM.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (BMGMMIOIKBP.PAPJDGEPNMB == 1)
		{
			IIFOGNJODMD.KJKHOEOBEPE(JLDANEKNAAH: true);
			IIFOGNJODMD.sprite = APCFNMEIDEM.HKAOKHNKAIE(BMGMMIOIKBP.HJANMMINPGN);
			GAJNMMIBOMI.KJKHOEOBEPE(JLDANEKNAAH: true);
			BEJLHJLCOEJ dataById = LKPKEOCIFAI.IMKBEOKKEBE.GetDataById(BMGMMIOIKBP.PAPJDGEPNMB);
			PDBODOOLDOD.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
		}
		else if (BMGMMIOIKBP.PAPJDGEPNMB == 2)
		{
			JKOJCJNILPM.KJKHOEOBEPE(JLDANEKNAAH: true);
			JKOJCJNILPM.sprite = APCFNMEIDEM.HKAOKHNKAIE(BMGMMIOIKBP.HJANMMINPGN);
			GAJNMMIBOMI.KJKHOEOBEPE(JLDANEKNAAH: true);
			BEJLHJLCOEJ dataById2 = LKPKEOCIFAI.IMKBEOKKEBE.GetDataById(BMGMMIOIKBP.PAPJDGEPNMB);
			PDBODOOLDOD.text = dataById2.MOLMKCBPIAH.EFBNCCHMFCE;
		}
		DCLHIBHKHKB.text = BMGMMIOIKBP.LOFOELMBDBM.EFBNCCHMFCE;
		HJJFKAAPBBD.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)BMGMMIOIKBP.LLHOLOLDGHL);
		BAHNNJJDHLL.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)BMGMMIOIKBP.LLHOLOLDGHL);
		if (Singleton<IKLGPGLPCHM>.Instance.CHMEJPDIIOK(BMGMMIOIKBP.IHCHOJFOAAJ) == PICOKICCCCL.Lock)
		{
			DCMBJCNLOPN.text = HOMJKCMHFCE.OEFJKLGKDEC(660181);
		}
		else
		{
			DCMBJCNLOPN.text = DLPLGNHPJKE.EPDFFHFCNMB(BMGMMIOIKBP.CKDEHPPKOEB.EFBNCCHMFCE);
		}
		if (BMGMMIOIKBP.EIHBLNKMIKN != 0)
		{
			GIGIBDCPNPK.KJKHOEOBEPE(JLDANEKNAAH: true);
			OLLHFPJANGP.sprite = DLPLGNHPJKE.EKNGEJOEJBB(BMGMMIOIKBP.EIHBLNKMIKN);
			PICCAADLCED dataById3 = LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(BMGMMIOIKBP.EIHBLNKMIKN);
			PKFKHBDEMNG.text = HOMJKCMHFCE.OEFJKLGKDEC(660128, dataById3.LOFOELMBDBM.EFBNCCHMFCE);
		}
		else
		{
			GIGIBDCPNPK.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		NDDEDDLFIPA.SetTrigger("Info_Switch");
	}

	private void LPGHBBNLIFA()
	{
		if (PMHJOPOHAPM == null)
		{
			PMHJOPOHAPM = new JCBIIKLGCCD(FAALMOIFKAC.JBJILGPFMHJ());
			BEJLHJLCOEJ dataById = LKPKEOCIFAI.IMKBEOKKEBE.GetDataById(2L);
			string iNBEPFFJIJG = $"{Singleton<IKLGPGLPCHM>.Instance.JHPDILDJHLG.Count}/{PAPHDDJCAPO.Count}";
			PMHJOPOHAPM.PKBKGFGNFBL(dataById.LOFOELMBDBM.EFBNCCHMFCE, iNBEPFFJIJG, PAPHDDJCAPO, COKFDBMFOJN);
			PMHJOPOHAPM.NKKEJDKGIKJ(BMGMMIOIKBP);
		}
		if (JLBILPGALMI == null)
		{
			JLBILPGALMI = new JCBIIKLGCCD(FAALMOIFKAC.JBJILGPFMHJ());
			BEJLHJLCOEJ dataById2 = LKPKEOCIFAI.IMKBEOKKEBE.GetDataById(1L);
			string iNBEPFFJIJG2 = GINBBJILDEJ.Count.ToString() ?? "";
			JLBILPGALMI.PKBKGFGNFBL(dataById2.LOFOELMBDBM.EFBNCCHMFCE, iNBEPFFJIJG2, GINBBJILDEJ, COKFDBMFOJN);
			JLBILPGALMI.NKKEJDKGIKJ(BMGMMIOIKBP);
		}
	}
}
