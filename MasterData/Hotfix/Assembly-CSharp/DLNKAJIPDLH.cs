using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DLNKAJIPDLH
{
	[CompilerGenerated]
	private OIJFLKHENML PDPMNPNIAEC__BackingField;

	private AJKNCHEJGEA JBKOIADHPOB;

	private AJKNCHEJGEA KMGFPHLENDL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image DPNHJLGFNJA;

	private Text CFBPPNDBJFI;

	private Text ALECGJNLLNK;

	private RectTransform ALFLNHEGBMC;

	private LayoutElement EBBIMEHODJO;

	private Image JACADCHOLAN;

	private Animator KNLOEPNJDIK;

	public OIJFLKHENML JPCDKDEOKMG
	{
		[CompilerGenerated]
		get
		{
			return PDPMNPNIAEC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PDPMNPNIAEC__BackingField = value;
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DPNHJLGFNJA = EBPOFLJGDIC.GMBACJEEACH<Image>("mIma_Icon");
		CFBPPNDBJFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mTex_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		ALFLNHEGBMC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTran_Root");
		EBBIMEHODJO = EBPOFLJGDIC.GMBACJEEACH<LayoutElement>("mLay_Out");
		JACADCHOLAN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Rank");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	public DLNKAJIPDLH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
		if (null != IIOABMACGMK)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		if (IIOABMACGMK != null)
		{
			IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
		}
	}

	[CompilerGenerated]
	private void IJOEAIKJIFH(object BPNAMLNEDMJ)
	{
		if (IIOABMACGMK != null && KNLOEPNJDIK != null)
		{
			KNLOEPNJDIK.SetTrigger("FadeOut");
		}
	}

	public void AGBIEHDPONB(OIJFLKHENML OEDJAIAEONJ, int INBEPFFJIJG = 0)
	{
		JPCDKDEOKMG = OEDJAIAEONJ;
		APCFNMEIDEM.KCDPEBICDPI((int)JPCDKDEOKMG.IHCHOJFOAAJ, DPNHJLGFNJA);
		Color color = HOMJKCMHFCE.BNKHNBLJLLJ(JPCDKDEOKMG.LLHOLOLDGHL);
		JACADCHOLAN.color = color;
		ALECGJNLLNK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(800014), INBEPFFJIJG);
		CFBPPNDBJFI.text = JPKBLHJDOAI.MEKONCAOKFG(JPCDKDEOKMG.MOLMKCBPIAH);
	}

	[CompilerGenerated]
	private void NIDNFHMJFMG(object BPNAMLNEDMJ)
	{
		AGHHMENBCAK(IDJOLHPECMD: false);
	}

	public void OEFDOBHINHI(uint IHCHOJFOAAJ, int INBEPFFJIJG = 0)
	{
		OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(IHCHOJFOAAJ);
		AGBIEHDPONB(oEDJAIAEONJ, INBEPFFJIJG);
		KMGFPHLENDL?.OFCHJEBIIKP();
		KMGFPHLENDL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object BPNAMLNEDMJ) =>
		{
			if (IIOABMACGMK != null && KNLOEPNJDIK != null)
			{
				KNLOEPNJDIK.SetTrigger("FadeOut");
			}
		});
		JBKOIADHPOB?.OFCHJEBIIKP();
		JBKOIADHPOB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(3f, (object BPNAMLNEDMJ) =>
		{
			AGHHMENBCAK(IDJOLHPECMD: false);
		});
	}
}
