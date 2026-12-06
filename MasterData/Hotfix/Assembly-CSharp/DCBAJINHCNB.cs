using System.Collections.Generic;
using GF2.Data;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DCBAJINHCNB
{
	private DGKGGJCCNMH GMFJKODBDOL;

	private int NHBKAFPBKBH;

	private bool LHPDCCEGCEH;

	private List<CMMLIPOHEPF> NOFDNDOCIDN = new List<CMMLIPOHEPF>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Text MDPHBEDHNFI;

	private ScrollListChild FAALMOIFKAC;

	private Animator EOBHELMIIEL;

	public void FCHGPGONDMM(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE(bool HBBIHLOGEDB)
	{
		GMFJKODBDOL = null;
		foreach (CMMLIPOHEPF item in NOFDNDOCIDN)
		{
			item.MHEEICBDOEE(HBBIHLOGEDB: true);
		}
		NOFDNDOCIDN = null;
		if (HBBIHLOGEDB)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
		IIOABMACGMK = null;
	}

	public DCBAJINHCNB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void LPGHBBNLIFA(DGKGGJCCNMH NAOAOFPLNKN, int JFDBEBMJNEE, bool CPIEJAMGDKA)
	{
		GMFJKODBDOL = NAOAOFPLNKN;
		NHBKAFPBKBH = JFDBEBMJNEE;
		LHPDCCEGCEH = CPIEJAMGDKA;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
	}

	public void OOBMAFNFHCM()
	{
		foreach (CMMLIPOHEPF item2 in NOFDNDOCIDN)
		{
			item2.FCHGPGONDMM(IDJOLHPECMD: false);
		}
		if (GMFJKODBDOL == null)
		{
			return;
		}
		ALECGJNLLNK.text = NHBKAFPBKBH.ToString();
		MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(140044, GMFJKODBDOL.ACCKFBHMHNN);
		int num = 1000;
		int num2 = 0;
		uint iHCHOJFOAAJ = GMFJKODBDOL.NJAPFKJDJBP;
		for (int i = 0 + 1; i <= num - 1; i++)
		{
			DevelopProperty developProperty = (DevelopProperty)i;
			if (developProperty == DevelopProperty.None)
			{
				continue;
			}
			int num3 = DHCBOKOAOOE.DBCGCFFKLEO(iHCHOJFOAAJ, developProperty);
			if (num3 > 0)
			{
				if (num2 >= NOFDNDOCIDN.Count)
				{
					CMMLIPOHEPF item = new CMMLIPOHEPF(FAALMOIFKAC.GHHMGPGKEBD());
					NOFDNDOCIDN.Add(item);
				}
				CMMLIPOHEPF cMMLIPOHEPF = NOFDNDOCIDN.get_Item(num2);
				cMMLIPOHEPF.NJBKCLNCDEE(developProperty, num3);
				cMMLIPOHEPF.FCHGPGONDMM(IDJOLHPECMD: true);
				num2++;
			}
		}
		_ = LHPDCCEGCEH;
		EOBHELMIIEL.SetBool("CurrentLevel", LHPDCCEGCEH);
	}
}
