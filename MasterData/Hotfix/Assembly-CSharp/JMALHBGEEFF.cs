using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JMALHBGEEFF
{
	private Transform KDEEIFHFNEE;

	private ScrollListChild EANLGNOHIBE;

	private GameObject CHOFFPGEOAG;

	private OPPCGEEPMEI JIPMMENKHPG;

	private bool PELPOJIADEC;

	public bool LCKAJMEMNGB;

	private bool KOOAAIJOPNA;

	private FPMCGHHDJCP LIBGMKLAIJM;

	private AJKNCHEJGEA PDFIFJDDOGB;

	private Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton HLIJFLBNEJI;

	private Text HEKKHOILICA;

	private Image BKOIDJAIBMC;

	private RectTransform MOAOKKHEJPD;

	private Animator DBMGOJPDOKN;

	public void MLOGMAKDOEA(bool BBIDFCCAKMM, bool IDJOLHPECMD)
	{
		if (IDJOLHPECMD)
		{
			DBMGOJPDOKN.SetBool("Bool", LIBGMKLAIJM.MKLHIFDIEGK());
			if (BBIDFCCAKMM)
			{
				global::CGHNCGPINDG<int, int, object> cHLOOJCBMLD = PEGOCOLKMEK.CPHAJOBJLKL(11, 4, (object)HLIJFLBNEJI);
				JIPMMENKHPG.AKANACKJKBI().NBEFGIJIHBB(5, cHLOOJCBMLD);
			}
			else
			{
				global::LEPKPCNLOJE<int> cHLOOJCBMLD2 = PEGOCOLKMEK.CPHAJOBJLKL(11);
				JIPMMENKHPG.AKANACKJKBI().NBEFGIJIHBB(6, cHLOOJCBMLD2);
			}
		}
		PELPOJIADEC = BBIDFCCAKMM;
		if (HNPDKPBBNJF.HKAJBNMPFNJ(MOAOKKHEJPD))
		{
			return;
		}
		if (IDJOLHPECMD)
		{
			DBMGOJPDOKN.ResetTrigger("Highlighted");
			DBMGOJPDOKN.ResetTrigger("Normal");
			if (BBIDFCCAKMM)
			{
				DBMGOJPDOKN.SetTrigger("Highlighted");
			}
			else
			{
				DBMGOJPDOKN.SetTrigger("Normal");
			}
		}
		MOAOKKHEJPD.gameObject.SetActive(BBIDFCCAKMM);
	}

	public void BIPHEMFGAFD(ScrollListChild IIHMKDNGOAA, OPPCGEEPMEI OENHPMBDGMN, GameObject JEKBCECGHJP)
	{
		KDEEIFHFNEE = Object.Instantiate(IIHMKDNGOAA.childItem);
		CABFAEFNFJI(KDEEIFHFNEE);
		JIPMMENKHPG = OENHPMBDGMN;
		EANLGNOHIBE = IIHMKDNGOAA;
		CHOFFPGEOAG = JEKBCECGHJP;
		MHCKECCEIAH.CDGBJPIFIIN(KDEEIFHFNEE.gameObject, IIHMKDNGOAA.gameObject);
		PELPOJIADEC = false;
		LCKAJMEMNGB = false;
		KOOAAIJOPNA = false;
		DBMGOJPDOKN.keepAnimatorControllerStateOnDisable = true;
		LIBGMKLAIJM = null;
		HLIJFLBNEJI.onClick.AddListener(FABOJDPIMLK);
		HLIJFLBNEJI.KNAIEHMMJBM.AddListener(NLALMFKELLJ);
		if (!HNPDKPBBNJF.HKAJBNMPFNJ(MOAOKKHEJPD))
		{
			MHCKECCEIAH.HHLHDJKKDAG(MOAOKKHEJPD.transform).text = LKPKEOCIFAI.FJHELPGOLFH(903304).EIMFKKINHMG.EFBNCCHMFCE;
			MOAOKKHEJPD.gameObject.SetActive(value: false);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void NLALMFKELLJ()
	{
		if (!PELPOJIADEC && LIBGMKLAIJM != null)
		{
			JIPMMENKHPG.MONNJFEDIJJ(this);
		}
	}

	public void IICDKMLMEOI(bool EFDKDLOJPBC)
	{
		LCKAJMEMNGB = EFDKDLOJPBC;
		if (EFDKDLOJPBC && KNOHAFAPDHF.DDJOICBAOMO(LIBGMKLAIJM.HAHCEGNLBLL))
		{
			HEKKHOILICA.text = string.Format(LIBGMKLAIJM.AKGAKMDGDOC());
			BKOIDJAIBMC.sprite = LIBGMKLAIJM.HMFEOHIHKHC();
		}
	}

	public void FCBNHDKJMLK()
	{
		EHMDJBPDNHP();
		DBMGOJPDOKN.SetTrigger("FadeIn");
		DBMGOJPDOKN.SetBool("Bool", LIBGMKLAIJM.MKLHIFDIEGK());
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HLIJFLBNEJI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Interactive");
		HEKKHOILICA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BKOIDJAIBMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		MOAOKKHEJPD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("Box");
		DBMGOJPDOKN = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
	}

	public void EHMDJBPDNHP()
	{
		DBMGOJPDOKN.ResetTrigger("FadeIn");
		DBMGOJPDOKN.ResetTrigger("FadeOut");
	}

	public void ENGADFKMDHK(bool LJFMEEHFADN)
	{
		if (PELPOJIADEC)
		{
			JIPMMENKHPG.MONNJFEDIJJ(null);
		}
		HLIJFLBNEJI.interactable = false;
		LCKAJMEMNGB = false;
		LIBGMKLAIJM = null;
		if (PDFIFJDDOGB != null)
		{
			PDFIFJDDOGB.OFCHJEBIIKP();
			PDFIFJDDOGB = null;
		}
		if (LJFMEEHFADN)
		{
			EHMDJBPDNHP();
			DBMGOJPDOKN.SetTrigger("FadeOut");
			KOOAAIJOPNA = true;
			PDFIFJDDOGB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
			{
				KOOAAIJOPNA = false;
				PDFIFJDDOGB = null;
				KDEEIFHFNEE.gameObject.SetActive(value: false);
				MHCKECCEIAH.CDGBJPIFIIN(KDEEIFHFNEE.gameObject, CHOFFPGEOAG);
			});
		}
		else
		{
			KOOAAIJOPNA = false;
			KDEEIFHFNEE.gameObject.SetActive(value: false);
			MHCKECCEIAH.CDGBJPIFIIN(KDEEIFHFNEE.gameObject, CHOFFPGEOAG);
		}
		if (!HNPDKPBBNJF.HKAJBNMPFNJ(MOAOKKHEJPD))
		{
			MOAOKKHEJPD.gameObject.SetActive(value: false);
		}
	}

	[CompilerGenerated]
	private void DJFDJPECCNE(object BPHHALPPCME)
	{
		KOOAAIJOPNA = false;
		PDFIFJDDOGB = null;
		KDEEIFHFNEE.gameObject.SetActive(value: false);
		MHCKECCEIAH.CDGBJPIFIIN(KDEEIFHFNEE.gameObject, CHOFFPGEOAG);
	}

	public void FABOJDPIMLK()
	{
		if (LIBGMKLAIJM != null)
		{
			BADMHDJFNBB.NJDAHKKCOKB.DMCKKKIGELD.FLKGOIBBCDB(LIBGMKLAIJM);
		}
	}

	public void MHEEICBDOEE()
	{
		HLIJFLBNEJI.onClick.RemoveListener(FABOJDPIMLK);
		HLIJFLBNEJI.KNAIEHMMJBM.RemoveListener(NLALMFKELLJ);
		KDEEIFHFNEE = null;
		JIPMMENKHPG = null;
		LIBGMKLAIJM = null;
		PELPOJIADEC = false;
		LCKAJMEMNGB = false;
		KOOAAIJOPNA = false;
		if (PDFIFJDDOGB != null)
		{
			PDFIFJDDOGB.OFCHJEBIIKP();
			PDFIFJDDOGB = null;
		}
	}

	public void LLKKLGIOMMI(FPMCGHHDJCP HIKCGIHCPJB, bool LJFMEEHFADN, int JFDBEBMJNEE)
	{
		LIBGMKLAIJM = HIKCGIHCPJB;
		HEKKHOILICA.text = string.Format(HIKCGIHCPJB.AKGAKMDGDOC());
		BKOIDJAIBMC.sprite = HIKCGIHCPJB.HMFEOHIHKHC();
		LCKAJMEMNGB = true;
		KOOAAIJOPNA = false;
		HLIJFLBNEJI.interactable = true;
		if (PDFIFJDDOGB != null)
		{
			PDFIFJDDOGB.OFCHJEBIIKP();
			PDFIFJDDOGB = null;
		}
		else
		{
			MHCKECCEIAH.CDGBJPIFIIN(KDEEIFHFNEE.gameObject, EANLGNOHIBE.gameObject);
			KDEEIFHFNEE.gameObject.SetActive(value: true);
		}
		KDEEIFHFNEE.transform.SetSiblingIndex(JFDBEBMJNEE);
		if (LJFMEEHFADN)
		{
			EHMDJBPDNHP();
			DBMGOJPDOKN.SetTrigger("FadeIn");
			DBMGOJPDOKN.SetBool("Bool", LIBGMKLAIJM.MKLHIFDIEGK());
		}
	}

	public JMALHBGEEFF()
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

	public void HEIOIBOCHLK()
	{
		EHMDJBPDNHP();
		DBMGOJPDOKN.SetTrigger("FadeIn");
		DBMGOJPDOKN.SetBool("Bool", LIBGMKLAIJM.MKLHIFDIEGK());
		if (HNPDKPBBNJF.HKAJBNMPFNJ(MOAOKKHEJPD))
		{
			DBMGOJPDOKN.ResetTrigger("Highlighted");
			DBMGOJPDOKN.ResetTrigger("Normal");
			if (PELPOJIADEC)
			{
				DBMGOJPDOKN.SetTrigger("Highlighted");
			}
			else
			{
				DBMGOJPDOKN.SetTrigger("Normal");
			}
		}
	}
}
