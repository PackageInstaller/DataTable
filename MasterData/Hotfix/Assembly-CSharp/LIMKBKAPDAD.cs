using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LIMKBKAPDAD : FAEPJHPADLC
{
	private List<uint> BICHLBNJLDL = new List<uint>();

	private HashSet<uint> ODCPHNJOPEH;

	private Dictionary<uint, uint> MMCLKJDJJCA;

	private Dictionary<uint, uint> IHFCFLMGIEI;

	private Animator EOBHELMIIEL;

	private int LHIODEKMKLG = Animator.StringToHash("Switch");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GAPBBEOBNKF;

	private Text JMCMOOLAFJL;

	private GFButton DAOFINHLLOH;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform NLBHANFIGKJ;

	private VirtualListEx HKDKMHGOAKP;

	private Text ACGNCFKMIPG;

	private GFButton NDHJMEADGPD;

	private GFButton NMLPJKFKOEG;

	private RectTransform MDLCLCJIFBF;

	public LIMKBKAPDAD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		EOBHELMIIEL = IIOABMACGMK.GetComponent<Animator>();
		HKDKMHGOAKP.PLPAJEHLGFB = LHHHPBKIBJF;
		HKDKMHGOAKP.ABEOKLHACPO = OFJNDIKMHEI;
		MHCKECCEIAH.DCCGIKDBLPO(DAOFINHLLOH).onClick = FADNIBCFAGB;
		MHCKECCEIAH.DCCGIKDBLPO(NDHJMEADGPD).onClick = EPOPCFGMODG;
		MHCKECCEIAH.DCCGIKDBLPO(NMLPJKFKOEG).onClick = ILMMGEBFOMP;
		FLLGNEFIHJP();
		List<uint> list = Singleton<LMAIIFAKIDH>.Instance.PJLLDPFOAAA;
		BICHLBNJLDL.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			BICHLBNJLDL.Add(list.get_Item(i));
		}
		BICHLBNJLDL.Sort((uint a, uint b) => (a == b) ? (-1) : ((int)(a - b)));
	}

	private OONLPLPJHMF OFJNDIKMHEI()
	{
		MCLGFEEPEPN mCLGFEEPEPN = new MCLGFEEPEPN(FAALMOIFKAC.GHHMGPGKEBD());
		return new OONLPLPJHMF
		{
			DNGMPHCIJAM = mCLGFEEPEPN.IIOABMACGMK.gameObject,
			DMLAAAJAFLL = mCLGFEEPEPN
		};
	}

	private void AOAAHAHGKBA()
	{
		int num = Singleton<LMAIIFAKIDH>.Instance.BNLKNOICNFF();
		List<MIACDPAEBHD> list = LKPKEOCIFAI.JNLHLMKEPJK.GetList();
		if (IMGJCKONECM.BKHOKFMMKOG == -1)
		{
			IMGJCKONECM.BKHOKFMMKOG = num;
		}
		MIACDPAEBHD dataById = LKPKEOCIFAI.JNLHLMKEPJK.GetDataById(IMGJCKONECM.BKHOKFMMKOG);
		ACGNCFKMIPG.text = dataById.DPFKLJOGLIF.EFBNCCHMFCE;
		JMCMOOLAFJL.text = dataById.DPFKLJOGLIF.EFBNCCHMFCE;
		if (num == IMGJCKONECM.BKHOKFMMKOG)
		{
			MDLCLCJIFBF.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			MDLCLCJIFBF.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		NDHJMEADGPD.transform.KJKHOEOBEPE(IMGJCKONECM.BKHOKFMMKOG != list.get_Item(0).BJHIGAPDGBP);
		NMLPJKFKOEG.transform.KJKHOEOBEPE(IMGJCKONECM.BKHOKFMMKOG != list.get_Item(list.Count - 1).BJHIGAPDGBP);
	}

	private void MMBDLBLIPJD()
	{
		List<uint> list = Singleton<LMAIIFAKIDH>.Instance.PJLLDPFOAAA;
		HKDKMHGOAKP.EIIEDBELKHI(BICHLBNJLDL);
		HKDKMHGOAKP.NDHGHLJMJKB = list.Count;
		HKDKMHGOAKP.OOBMAFNFHCM();
	}

	public void MHEEICBDOEE()
	{
	}

	private void ILMMGEBFOMP(GameObject ILBHDFODPJI)
	{
		int index = Math.Min(DKIIDAOMGGP() + 1, (int)(LKPKEOCIFAI.JNLHLMKEPJK.Count - 1));
		IMGJCKONECM.BKHOKFMMKOG = (int)LKPKEOCIFAI.JNLHLMKEPJK.GetDataByIndex(index).IHCHOJFOAAJ;
		AOAAHAHGKBA();
		EOBHELMIIEL.SetTrigger(LHIODEKMKLG);
	}

	private void FADNIBCFAGB(GameObject ILBHDFODPJI)
	{
		Singleton<LMAIIFAKIDH>.Instance.NMDAGHONNOA();
	}

	private void EPOPCFGMODG(GameObject ILBHDFODPJI)
	{
		int index = Math.Max(DKIIDAOMGGP() - 1, 0);
		IMGJCKONECM.BKHOKFMMKOG = (int)LKPKEOCIFAI.JNLHLMKEPJK.GetDataByIndex(index).IHCHOJFOAAJ;
		AOAAHAHGKBA();
		EOBHELMIIEL.SetTrigger(LHIODEKMKLG);
	}

	protected override void FALCDMCOLAO()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void FLLGNEFIHJP()
	{
		int jJDBINEHHEK = Singleton<LMAIIFAKIDH>.Instance.GBEDBMJKOOI();
		MMCLKJDJJCA = Singleton<LMAIIFAKIDH>.Instance.KPDDCLIDNFG();
		ODCPHNJOPEH = Singleton<LMAIIFAKIDH>.Instance.JNHBOAHEPIE(jJDBINEHHEK);
		IHFCFLMGIEI = Singleton<LMAIIFAKIDH>.Instance.AJBJDKIFJKC();
	}

	protected override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		MNCDGGGKNPH(BIEDCEFJHGO: true);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		IMGJCKONECM.BKHOKFMMKOG = -1;
	}

	private void LHHHPBKIBJF(int JFDBEBMJNEE, OONLPLPJHMF OJJGINDBBGO)
	{
		MCLGFEEPEPN mCLGFEEPEPN = OJJGINDBBGO.DMLAAAJAFLL as MCLGFEEPEPN;
		uint value2;
		if (MMCLKJDJJCA.TryGetValue(BICHLBNJLDL.get_Item(JFDBEBMJNEE), out var value))
		{
			mCLGFEEPEPN.PKBKGFGNFBL(BICHLBNJLDL.get_Item(JFDBEBMJNEE), ODCPHNJOPEH.Contains(BICHLBNJLDL.get_Item(JFDBEBMJNEE)), value);
		}
		else if (IHFCFLMGIEI.TryGetValue(BICHLBNJLDL.get_Item(JFDBEBMJNEE), out value2))
		{
			mCLGFEEPEPN.PKBKGFGNFBL(BICHLBNJLDL.get_Item(JFDBEBMJNEE), ODCPHNJOPEH.Contains(BICHLBNJLDL.get_Item(JFDBEBMJNEE)), 0u, value2);
		}
		else
		{
			mCLGFEEPEPN.PKBKGFGNFBL(BICHLBNJLDL.get_Item(JFDBEBMJNEE), ODCPHNJOPEH.Contains(BICHLBNJLDL.get_Item(JFDBEBMJNEE)), 0u);
		}
	}

	private void MNCDGGGKNPH(bool BIEDCEFJHGO = false)
	{
		AOAAHAHGKBA();
		MMBDLBLIPJD();
		int num = Singleton<LMAIIFAKIDH>.Instance.GBEDBMJKOOI();
		DAOFINHLLOH.KJKHOEOBEPE(num > 1);
		if (!BIEDCEFJHGO)
		{
			EOBHELMIIEL.SetTrigger(LHIODEKMKLG);
		}
	}

	private int DKIIDAOMGGP()
	{
		List<MIACDPAEBHD> list = LKPKEOCIFAI.JNLHLMKEPJK.GetList();
		int result = 0;
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).BJHIGAPDGBP == IMGJCKONECM.BKHOKFMMKOG)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		JMCMOOLAFJL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextLevel");
		DAOFINHLLOH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Manage");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		NLBHANFIGKJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Cat");
		HKDKMHGOAKP = EBPOFLJGDIC.GMBACJEEACH<VirtualListEx>("mVirtualListEx_CatInfoList");
		ACGNCFKMIPG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv_1");
		NDHJMEADGPD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Left");
		NMLPJKFKOEG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Right");
		MDLCLCJIFBF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLv");
	}
}
