using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OJOBPJGCLHG : global::IEHFMHJIOKH<BPDEIIKJMKI>
{
	[CompilerGenerated]
	private readonly GameObject IBABLGDFIFO__BackingField;

	[CompilerGenerated]
	private int KIDODLABFEO__BackingField;

	private Action<int> JKEHPFJFLLO;

	private bool OEDLBAHOGDB;

	private bool IGADDFPFCKF;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton LGIJLGKEHGO;

	private Animator EOBHELMIIEL;

	private Image GCLAMIDCKEG;

	private Image HJJFKAAPBBD;

	private RectTransform NDKDJMEBOGA;

	private RectTransform DLKGNKNFGEA;

	private RectTransform HDNOCBKKKCH;

	public GameObject MLLNNPOCEDM
	{
		[CompilerGenerated]
		get
		{
			return IBABLGDFIFO__BackingField;
		}
	}

	public int JGHOMMNALCB
	{
		[CompilerGenerated]
		get
		{
			return KIDODLABFEO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KIDODLABFEO__BackingField = value;
		}
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		if (OEDLBAHOGDB != AEGBDPPNNHC)
		{
			OEDLBAHOGDB = AEGBDPPNNHC;
			EOBHELMIIEL.SetBool("FadeIn", OEDLBAHOGDB);
			LGIJLGKEHGO.interactable = !OEDLBAHOGDB;
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LGIJLGKEHGO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		HJJFKAAPBBD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Quality");
		NDKDJMEBOGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_New");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
	}

	public void PFCMEJCNCJO(int JFDBEBMJNEE)
	{
		JGHOMMNALCB = JFDBEBMJNEE;
	}

	public OJOBPJGCLHG(RectTransform IIHMKDNGOAA)
		: base(IIHMKDNGOAA)
	{
		IBABLGDFIFO__BackingField = IIHMKDNGOAA.gameObject;
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(LGIJLGKEHGO).onClick = LFOBCGNGCPB;
	}

	private void LFOBCGNGCPB(GameObject PJIBLJBPEAO)
	{
		if (IGADDFPFCKF)
		{
			IGADDFPFCKF = false;
			JPCDKDEOKMG.DOHDOPNKGLC();
		}
		JKEHPFJFLLO?.Invoke(JGHOMMNALCB);
	}

	public override void OOBMAFNFHCM()
	{
		if (JPCDKDEOKMG != null)
		{
			GCLAMIDCKEG.sprite = APCFNMEIDEM.NKNPPPJIJLH(JPCDKDEOKMG.DINABJJDKJM());
			HJJFKAAPBBD.DMDCAAIMKDO(APCFNMEIDEM.INFDKHBCLGO($"Img_Rogue2Archives_Qulity{5 - JPCDKDEOKMG.IILPPJKCLIO}_S"));
			DLKGNKNFGEA.gameObject.SetActive(JPCDKDEOKMG.OCPCPAPOHFG());
			IGADDFPFCKF = JPCDKDEOKMG.FODBJDFHHJC();
			NDKDJMEBOGA.gameObject.SetActive(IGADDFPFCKF);
			if (IGADDFPFCKF)
			{
				HDNOCBKKKCH.gameObject.SetActive(value: false);
			}
			else
			{
				HDNOCBKKKCH.gameObject.SetActive(JPCDKDEOKMG.HIIEBPJCGFN());
			}
		}
	}

	public void MPJLIKCKPBC(Action<int> FAPMMFAGJFE)
	{
		JKEHPFJFLLO = FAPMMFAGJFE;
	}
}
