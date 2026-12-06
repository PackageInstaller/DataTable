using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CNJIFPNNIMH : NMLFELCLBME
{
	[CompilerGenerated]
	private readonly GameObject IBABLGDFIFO__BackingField;

	[CompilerGenerated]
	private MJABPNIMNFJ IGFACIHNPMN__BackingField;

	[CompilerGenerated]
	private bool BLKDKJLGANC__BackingField;

	private bool JGNAFKJNONC;

	private bool GJBFALGEICP;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private RectTransform MKLLFHOCHEB;

	private RectTransform HDNOCBKKKCH;

	private RectTransform NGAHDLCHJLE;

	private RectTransform GKDDENBLEGI;

	private RectTransform CJPOOFMFHDF;

	private Animator EOBHELMIIEL;

	public GameObject MLLNNPOCEDM
	{
		[CompilerGenerated]
		get
		{
			return IBABLGDFIFO__BackingField;
		}
	}

	public MJABPNIMNFJ MDOEPDEILIN
	{
		[CompilerGenerated]
		get
		{
			return IGFACIHNPMN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IGFACIHNPMN__BackingField = value;
		}
	}

	public bool FNLGCMJABCJ
	{
		[CompilerGenerated]
		get
		{
			return BLKDKJLGANC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BLKDKJLGANC__BackingField = value;
		}
	}

	public override void OOBMAFNFHCM()
	{
		if (MDOEPDEILIN != null)
		{
			IKNJDCOHGPN iKNJDCOHGPN = IKNJDCOHGPN.GMBACJEEACH();
			FNLGCMJABCJ = iKNJDCOHGPN.NNJLPGDNDBD(MDOEPDEILIN.IHCHOJFOAAJ);
			JGNAFKJNONC = iKNJDCOHGPN.LDMLLKKNOOJ(MDOEPDEILIN.IHCHOJFOAAJ);
			GJBFALGEICP = MDOEPDEILIN.CGBPBKEOHLI > 1 && iKNJDCOHGPN.DFKDFALKIGM(MDOEPDEILIN.IHCHOJFOAAJ);
			EOBHELMIIEL.SetBool("Bool", !FNLGCMJABCJ);
			HDNOCBKKKCH.gameObject.SetActive(FNLGCMJABCJ && !JGNAFKJNONC && GJBFALGEICP);
			GKDDENBLEGI.gameObject.SetActive(FNLGCMJABCJ && JGNAFKJNONC);
		}
	}

	public CNJIFPNNIMH(RectTransform IIHMKDNGOAA)
		: base(IIHMKDNGOAA)
	{
		IBABLGDFIFO__BackingField = IIHMKDNGOAA.gameObject;
		CABFAEFNFJI();
		EOBHELMIIEL.keepAnimatorControllerStateOnDisable = true;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		MKLLFHOCHEB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Line");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		GKDDENBLEGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Complete");
		CJPOOFMFHDF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Hard");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
	}

	protected override void FGHJMIMGFCH(bool GFDABLKFBKG)
	{
		if (MDOEPDEILIN != null && GJBFALGEICP)
		{
			IKNJDCOHGPN.GMBACJEEACH().OFGLJPLHCEA(MDOEPDEILIN.IHCHOJFOAAJ);
			HDNOCBKKKCH.gameObject.SetActive(value: false);
		}
		base.FGHJMIMGFCH(GFDABLKFBKG);
	}

	public override void PFCMEJCNCJO(int JFDBEBMJNEE)
	{
		base.PFCMEJCNCJO(JFDBEBMJNEE);
		MKLLFHOCHEB.gameObject.SetActive(JFDBEBMJNEE != 0);
	}

	public void PKBKGFGNFBL(uint IHCHOJFOAAJ)
	{
		LJIFGCCBABD(NGADOECMJMP: true);
		MDOEPDEILIN = LKPKEOCIFAI.MCKOANPMAPJ.GetDataById(IHCHOJFOAAJ);
		DCLHIBHKHKB.text = MDOEPDEILIN.LOFOELMBDBM.EFBNCCHMFCE;
		CJPOOFMFHDF.gameObject.SetActive(MDOEPDEILIN.CGBPBKEOHLI == 5);
	}
}
