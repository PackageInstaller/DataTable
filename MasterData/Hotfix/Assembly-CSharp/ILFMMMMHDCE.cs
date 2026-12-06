using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ILFMMMMHDCE
{
	[CompilerGenerated]
	private global::PKKCAFOCAAL<HIOANJLOEJH, BDNMKOMGJCE> JPLBDAENEAA__BackingField;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private Text ACHMCPDFFNM;

	private Text IOJBJAMMPDH;

	private Text BENCIODCELI;

	private RectTransform FJDGFPKBMCD;

	private Image GCLAMIDCKEG;

	private Image NAMGEHAAGAI;

	public global::PKKCAFOCAAL<HIOANJLOEJH, BDNMKOMGJCE> GKCAIGGFDLA
	{
		[CompilerGenerated]
		get
		{
			return JPLBDAENEAA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JPLBDAENEAA__BackingField = value;
		}
	}

	public void HEANDFJMODL(HIOANJLOEJH IIAFALNHEHI)
	{
		IIAFALNHEHI.AGHHMENBCAK(IDJOLHPECMD: false);
	}

	public static ILFMMMMHDCE CPHAJOBJLKL(Transform IIHMKDNGOAA)
	{
		ScrollListChild component = IIHMKDNGOAA.GetComponent<ScrollListChild>();
		if (null == component)
		{
			ICGIBJMKKJL.HCACLDKOOCC(" UIDarkzoneMapQuestTargetItemV2  Create root is  NULL");
			return null;
		}
		return new ILFMMMMHDCE(AGAKLCLLJEN.KELFAFLJCMA(component.childItem.gameObject, IIHMKDNGOAA).transform);
	}

	public void NMLNGNLNIJB(HIOANJLOEJH IIAFALNHEHI, BDNMKOMGJCE OIAPNLFMIFI)
	{
		IIAFALNHEHI.AGHHMENBCAK(IDJOLHPECMD: true);
		IIAFALNHEHI.GFLBMHNJPDB(OIAPNLFMIFI);
	}

	public static void GCOIBHGFMOC(ILFMMMMHDCE OIAPNLFMIFI)
	{
		OIAPNLFMIFI.MHEEICBDOEE();
	}

	public void MHEEICBDOEE()
	{
		GKCAIGGFDLA.MHEEICBDOEE();
		Object.DestroyImmediate(IIOABMACGMK.gameObject);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.SetActive(IDJOLHPECMD);
	}

	public ILFMMMMHDCE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ACHFFPBFLIM();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		ACHMCPDFFNM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tittle");
		IOJBJAMMPDH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Target");
		BENCIODCELI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Describe");
		FJDGFPKBMCD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Target");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		NAMGEHAAGAI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_FinishIcon");
	}

	private void ACHFFPBFLIM()
	{
		KNLOEPNJDIK.keepAnimatorControllerStateOnDisable = true;
		GKCAIGGFDLA = new global::PKKCAFOCAAL<HIOANJLOEJH, BDNMKOMGJCE>(FJDGFPKBMCD);
		GKCAIGGFDLA.OBONONEGGED(NMLNGNLNIJB);
		GKCAIGGFDLA.DCBINPMIJKJ(HEANDFJMODL);
		GKCAIGGFDLA.NBOIKMMBPBA(HIOANJLOEJH.CPHAJOBJLKL);
		GKCAIGGFDLA.FOOCFPKFGFJ(HIOANJLOEJH.GCOIBHGFMOC);
	}

	public void NLIILDCBGNO(KEKOLFKLDFI JBMFNALODFH)
	{
		string text = MHCKECCEIAH.GEFJENOHGNG(JBMFNALODFH.OMIBMHHMEMM.CKDEHPPKOEB);
		BENCIODCELI.text = text;
		KNLOEPNJDIK.SetBool("Bool", value: true);
		GKCAIGGFDLA?.NEBGFILMOBN(JBMFNALODFH.COBIGFECNEL);
	}
}
