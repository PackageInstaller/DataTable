using System.Runtime.CompilerServices;
using Activities.ActivityKittyCafe;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IKKNHNGFILP
{
	private ActivityKittycafe2ArticleModel DJBAGMGEOEH;

	private uint KLNBMONFMIL;

	private Canvas EJCPHFOOKNF;

	private Canvas JHEBGGACNIK;

	private RectTransform NEIDCEBIFNK;

	private RectTransform FGEEBCJFJGA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton COBPPKNDJLD;

	private RectTransform HCCCMKBBEIF;

	private RectTransform DLKGNKNFGEA;

	private Image GCLAMIDCKEG;

	private Animator ENMDDHJOKHP;

	private RectTransform KPCKEDONDFO;

	private Text LDKFKIKKCHN;

	public uint EEIHHPDOLBF
	{
		get
		{
			if (!(null != DJBAGMGEOEH))
			{
				return 0u;
			}
			return DJBAGMGEOEH.FFBPLOIDHDG;
		}
	}

	public void FHPIIEHCGHG(bool HAGLNLAFGNA)
	{
		if (ENMDDHJOKHP.GetBool("Bool"))
		{
			ENMDDHJOKHP.SetBool("Tips", HAGLNLAFGNA);
		}
		else
		{
			ENMDDHJOKHP.SetBool("Tips", value: false);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKCIKMMAODB()
	{
		HNPDKPBBNJF.FEKOJFEJNMA(Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, DJBAGMGEOEH.JOAJJJMMHIC(), JHEBGGACNIK.transform as RectTransform, FGEEBCJFJGA, Camera.main);
	}

	[CompilerGenerated]
	private void GLCDNCBBIHA(GameObject PJIBLJBPEAO)
	{
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.LHLBCFPFCGL(DJBAGMGEOEH);
	}

	public void HDIIKFLHFON(ActivityKittycafe2ArticleModel CJOFCHKDNGO)
	{
		DJBAGMGEOEH = CJOFCHKDNGO;
		ButtonEventTriggerListener.GMBACJEEACH(COBPPKNDJLD.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.LHLBCFPFCGL(DJBAGMGEOEH);
		};
		DCLHIBHKHKB.text = DJBAGMGEOEH.PKCMHEJCJNC.PAHGGMFHDJO.EFBNCCHMFCE;
		IIOABMACGMK.name = DJBAGMGEOEH.PKCMHEJCJNC.EDNHHEIJAFM + DJBAGMGEOEH.PKCMHEJCJNC.OAECAMNLCID;
		GCLAMIDCKEG.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/KittyCafe/" + DJBAGMGEOEH.PKCMHEJCJNC.EDNHHEIJAFM);
		MAIFJPCNBGP();
		POHMCJOBCEN();
	}

	private void IPNFKGMIGKJ()
	{
		JHEBGGACNIK = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.Default)?.NJGOAIEBIIC();
		EJCPHFOOKNF = Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC;
		NEIDCEBIFNK = EJCPHFOOKNF?.GetComponent<RectTransform>();
		FGEEBCJFJGA = IIOABMACGMK.GetComponent<RectTransform>();
	}

	public void HOFNHGOGACB()
	{
		if (!(DJBAGMGEOEH == null))
		{
			ENMDDHJOKHP.SetBool("Bool", value: true);
			if (DJBAGMGEOEH.ONAOEOJKGFD() && Singleton<LMAIIFAKIDH>.Instance.DFNPBBMMBIL().Count == 0)
			{
				ENMDDHJOKHP.SetBool("Bool", value: false);
			}
			if (DJBAGMGEOEH.PFJOMJKHELJ())
			{
				bool value = Singleton<LMAIIFAKIDH>.Instance.LODDFGLDPKO.Count > 0;
				ENMDDHJOKHP.SetBool("Bool", value);
			}
			if (DJBAGMGEOEH.CPBBLICNAGD())
			{
				bool value2 = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.MFKJNBOIMGL() != null;
				ENMDDHJOKHP.SetBool("Bool", value2);
			}
		}
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void POHMCJOBCEN()
	{
		if (DJBAGMGEOEH.PFJOMJKHELJ())
		{
			bool jLDANEKNAAH = Singleton<LMAIIFAKIDH>.Instance.LODDFGLDPKO.Count > 0;
			KPCKEDONDFO.KJKHOEOBEPE(jLDANEKNAAH);
			LDKFKIKKCHN.text = $"{Singleton<LMAIIFAKIDH>.Instance.NKGGKGGIAEG}/{LKPKEOCIFAI.MEMFGCNAAMO.KGEPCACAAFB}";
		}
		else
		{
			KPCKEDONDFO.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public IKKNHNGFILP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		IPNFKGMIGKJ();
		KLNBMONFMIL = 0u;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		COBPPKNDJLD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_KittyCafeMainFunctionItem");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		ENMDDHJOKHP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_KittyCafeMainFunctionItem");
		KPCKEDONDFO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Resource");
		LDKFKIKKCHN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Resource");
	}

	public void NEKENOLFAJM(bool HAGLNLAFGNA)
	{
		DLKGNKNFGEA.KJKHOEOBEPE(HAGLNLAFGNA);
	}

	public void OKLKJLAPMGP()
	{
		if (!(DJBAGMGEOEH == null) && DJBAGMGEOEH.PFJOMJKHELJ() && Singleton<LMAIIFAKIDH>.Instance.LODDFGLDPKO.Count > 0)
		{
			KPCKEDONDFO.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (KLNBMONFMIL != Singleton<LMAIIFAKIDH>.Instance.NKGGKGGIAEG)
			{
				LDKFKIKKCHN.text = $"{Singleton<LMAIIFAKIDH>.Instance.NKGGKGGIAEG}/{LKPKEOCIFAI.MEMFGCNAAMO.KGEPCACAAFB}";
				KLNBMONFMIL = Singleton<LMAIIFAKIDH>.Instance.NKGGKGGIAEG;
			}
		}
	}

	public void MAIFJPCNBGP()
	{
		HCCCMKBBEIF.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (!(DJBAGMGEOEH == null))
		{
			if (DJBAGMGEOEH.ONAOEOJKGFD())
			{
				bool jLDANEKNAAH = Singleton<LMAIIFAKIDH>.Instance.LDBJCBPKCPD();
				HCCCMKBBEIF.transform.parent.KJKHOEOBEPE(jLDANEKNAAH);
			}
			else if (DJBAGMGEOEH.HLNNPHBBLEB())
			{
				bool flag = Singleton<LMAIIFAKIDH>.Instance.LEBODLAGEDD() != 0;
				bool flag2 = Singleton<LMAIIFAKIDH>.Instance.LFLIHNMPCOC();
				bool flag3 = Singleton<LMAIIFAKIDH>.Instance.HCCMACEGMII();
				HCCCMKBBEIF.transform.parent.KJKHOEOBEPE(flag2 | flag | flag3);
			}
			else if (DJBAGMGEOEH.CPBBLICNAGD())
			{
				bool jLDANEKNAAH2 = Singleton<LMAIIFAKIDH>.Instance.DGPCMCMCDEB();
				HCCCMKBBEIF.transform.parent.KJKHOEOBEPE(jLDANEKNAAH2);
			}
			else if (DJBAGMGEOEH.PFJOMJKHELJ())
			{
				bool jLDANEKNAAH3 = Singleton<LMAIIFAKIDH>.Instance.CPKINJELNNM();
				HCCCMKBBEIF.transform.parent.KJKHOEOBEPE(jLDANEKNAAH3);
			}
		}
	}
}
