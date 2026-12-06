using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FGKAKNNGPJH : FODCEHNFLBG
{
	private List<LAFHHMMEIFI> HIFCABFCJDK = new List<LAFHHMMEIFI>();

	private List<KNOCDKCDKFJ> EPBLGPKEJLF = new List<KNOCDKCDKFJ>();

	private int AEFHNHBMPMC;

	private bool EGIPHAPNDMJ;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild LIMNOMAPAKI;

	private RectTransform ONKCCADILIK;

	private RectTransform IFLOPPILOPH;

	private GFButton OEHFEGDHIBB;

	private GFButton GOBJDDJFKMG;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LIMNOMAPAKI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollList_Dot");
		ONKCCADILIK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ActivityInfo");
		IFLOPPILOPH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mArrow_ViewSwitch");
		OEHFEGDHIBB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_PreGun");
		GOBJDDJFKMG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_NextGun");
	}

	public override void CADMIGPKNIM()
	{
		OHFINPJHGHO();
	}

	public override void HEKGDJBHLCE()
	{
		OHFINPJHGHO();
	}

	public override void FAGHHFMMNLH()
	{
		OEHFEGDHIBB.onClick.AddListener(LPMJHLFIHKA);
		GOBJDDJFKMG.onClick.AddListener(GKFBGPLHFHG);
	}

	private void AMFKOMOJFCE(int CCFNJIAIHMB)
	{
		LIMNOMAPAKI.KJKHOEOBEPE(JLDANEKNAAH: true);
		while (EPBLGPKEJLF.Count < CCFNJIAIHMB)
		{
			KNOCDKCDKFJ item = new KNOCDKCDKFJ(LIMNOMAPAKI.JBJILGPFMHJ());
			EPBLGPKEJLF.Add(item);
		}
		for (int i = 0; i < EPBLGPKEJLF.Count; i++)
		{
			bool flag = i < CCFNJIAIHMB;
			EPBLGPKEJLF.get_Item(i).AGHHMENBCAK(flag);
			if (flag)
			{
				EPBLGPKEJLF.get_Item(i).EABCIINFCBH(i == AEFHNHBMPMC);
			}
		}
	}

	public override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		OHFINPJHGHO();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public override void OHFINPJHGHO()
	{
		if (!EGIPHAPNDMJ)
		{
			BEHFEKPIHFD();
			EGIPHAPNDMJ = true;
		}
		AEFHNHBMPMC = BOLANELLFDM();
		NKDMJOBGFKA();
		ACICCCDGLIF = HIFCABFCJDK.Count == 0;
		if (ACICCCDGLIF)
		{
			JCJADPKHECA?.Invoke();
		}
	}

	private void NKDMJOBGFKA()
	{
		int count = HIFCABFCJDK.Count;
		if (count <= 1)
		{
			IFLOPPILOPH.KJKHOEOBEPE(JLDANEKNAAH: false);
			LIMNOMAPAKI.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			IFLOPPILOPH.KJKHOEOBEPE(JLDANEKNAAH: true);
			OEHFEGDHIBB.gameObject.KJKHOEOBEPE(AEFHNHBMPMC > 0);
			GOBJDDJFKMG.gameObject.KJKHOEOBEPE(AEFHNHBMPMC < count - 1);
			AMFKOMOJFCE(count);
		}
		for (int i = 0; i < count; i++)
		{
			HIFCABFCJDK.get_Item(i).PJAAFIACCHN().KJKHOEOBEPE(i == AEFHNHBMPMC);
		}
		if (AEFHNHBMPMC >= 0 && AEFHNHBMPMC < count)
		{
			OIIOOCMHDAO.FKFDJMPHOPJ(Singleton<MKEEOCNKMMM>.Instance.IAFJDOGNNLM, 1u, HIFCABFCJDK.get_Item(AEFHNHBMPMC).COPHNIIMEGK);
		}
	}

	public FGKAKNNGPJH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void LPMJHLFIHKA()
	{
		if (AEFHNHBMPMC > 0)
		{
			AEFHNHBMPMC--;
			PPEMOOHFFKN();
			NKDMJOBGFKA();
		}
	}

	public override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		for (int i = 0; i < HIFCABFCJDK.Count; i++)
		{
			if (HIFCABFCJDK.get_Item(i) != null)
			{
				HIFCABFCJDK.get_Item(i).CBNHIAGIGNK();
				HIFCABFCJDK.get_Item(i).GCOIBHGFMOC();
			}
		}
		HIFCABFCJDK.Clear();
		for (int j = 0; j < EPBLGPKEJLF.Count; j++)
		{
			EPBLGPKEJLF.get_Item(j)?.MHEEICBDOEE();
		}
		EPBLGPKEJLF.Clear();
	}

	private void GKFBGPLHFHG()
	{
		if (AEFHNHBMPMC < HIFCABFCJDK.Count - 1)
		{
			AEFHNHBMPMC++;
			PPEMOOHFFKN();
			NKDMJOBGFKA();
		}
	}

	private void BEHFEKPIHFD()
	{
		List<ABODIJCIPCF> list = Singleton<AGGGDPHMFMI>.Instance.MGPFDIJGPCG();
		list.Sort((ABODIJCIPCF a, ABODIJCIPCF b) => b.INGKKACELNO.CompareTo(a.INGKKACELNO));
		foreach (ABODIJCIPCF item in list)
		{
			IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(item.BJHIGAPDGBP);
			if (dataById != null && dataById.BDOACHPHOKE == 0 && dataById.PAPJDGEPNMB == 9)
			{
				IHIFABENNDK.NDCIDMFPLPA eCNFCOOPEAB = new IHIFABENNDK.NDCIDMFPLPA
				{
					LLKBPDMLDIB = item,
					FFKOCPJABGH = item.BJHIGAPDGBP,
					HAKHMKADMOO = item.ONICPOLHFEP,
					OCFEEOEPOME = item.INGKKACELNO,
					DACDPDIJGNK = dataById
				};
				uint iHCHOJFOAAJ = 0u;
				if (!MFOJJCADFLK.FNGCCMMKDEK(dataById.IPKGNOECFHL))
				{
					iHCHOJFOAAJ = uint.Parse(dataById.IPKGNOECFHL);
				}
				LAFHHMMEIFI lAFHHMMEIFI = PFNGENPFJAM.GJDJOBEGNEM(dataById.PAPJDGEPNMB, ONKCCADILIK, iHCHOJFOAAJ, eCNFCOOPEAB);
				if (lAFHHMMEIFI != null)
				{
					lAFHHMMEIFI.PKBKGFGNFBL(item);
					lAFHHMMEIFI.PJAAFIACCHN().SetActive(value: false);
					HIFCABFCJDK.Add(lAFHHMMEIFI);
				}
			}
		}
	}

	private int BOLANELLFDM()
	{
		if (IMGJCKONECM == null || IMGJCKONECM.LNPHMFPIMCN <= 0)
		{
			return 0;
		}
		uint num = (uint)IMGJCKONECM.LNPHMFPIMCN;
		for (int i = 0; i < HIFCABFCJDK.Count; i++)
		{
			if (HIFCABFCJDK.get_Item(i).COPHNIIMEGK == num)
			{
				return i;
			}
		}
		return 0;
	}

	protected override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	public override void CBNHIAGIGNK()
	{
		for (int i = 0; i < HIFCABFCJDK.Count; i++)
		{
			HIFCABFCJDK.get_Item(i)?.CBNHIAGIGNK();
		}
	}

	private void PPEMOOHFFKN()
	{
		if (IMGJCKONECM != null && AEFHNHBMPMC >= 0 && AEFHNHBMPMC < HIFCABFCJDK.Count)
		{
			IMGJCKONECM.LNPHMFPIMCN = HIFCABFCJDK.get_Item(AEFHNHBMPMC).COPHNIIMEGK;
		}
	}
}
