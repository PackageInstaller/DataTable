using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FFDLALCLJAH
{
	[CompilerGenerated]
	private readonly GameObject IBABLGDFIFO__BackingField;

	[CompilerGenerated]
	private int KIDODLABFEO__BackingField;

	private Action<int> JKEHPFJFLLO;

	private uint FFEKBIMOLKK;

	private bool OEDLBAHOGDB;

	private bool IGADDFPFCKF;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton LGIJLGKEHGO;

	private Animator EOBHELMIIEL;

	private Image GCLAMIDCKEG;

	private RectTransform HDNOCBKKKCH;

	private RectTransform MKLLFHOCHEB;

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

	private void LFOBCGNGCPB(GameObject PJIBLJBPEAO)
	{
		JKEHPFJFLLO?.Invoke(JGHOMMNALCB);
	}

	public void PFCMEJCNCJO(int JFDBEBMJNEE)
	{
		JGHOMMNALCB = JFDBEBMJNEE;
		MKLLFHOCHEB.gameObject.SetActive(JGHOMMNALCB > 0);
	}

	public void PKBKGFGNFBL(uint IHCHOJFOAAJ)
	{
		FFEKBIMOLKK = IHCHOJFOAAJ;
		if (FFEKBIMOLKK == 0)
		{
			GCLAMIDCKEG.sprite = APCFNMEIDEM.INFDKHBCLGO("Icon_RogueStore_Type0");
			return;
		}
		PNLFMPHBADK dataById = LKPKEOCIFAI.DACEGIKHFLO.GetDataById(FFEKBIMOLKK);
		if (dataById != null)
		{
			GCLAMIDCKEG.sprite = APCFNMEIDEM.INFDKHBCLGO(dataById.HJANMMINPGN);
		}
	}

	public void MPJLIKCKPBC(Action<int> FAPMMFAGJFE)
	{
		JKEHPFJFLLO = FAPMMFAGJFE;
	}

	public FFDLALCLJAH(Transform IIHMKDNGOAA)
	{
		IBABLGDFIFO__BackingField = IIHMKDNGOAA.gameObject;
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(LGIJLGKEHGO).onClick = LFOBCGNGCPB;
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		if (OEDLBAHOGDB != AEGBDPPNNHC)
		{
			OEDLBAHOGDB = AEGBDPPNNHC;
			LGIJLGKEHGO.interactable = !OEDLBAHOGDB;
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LGIJLGKEHGO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		MKLLFHOCHEB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Line");
	}

	public void OOBMAFNFHCM()
	{
		HDNOCBKKKCH.gameObject.SetActive(IKNJDCOHGPN.GMBACJEEACH().KDLMMKDBNIE.AMKHAGPDIGP(FFEKBIMOLKK));
	}
}
