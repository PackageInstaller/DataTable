using System.Runtime.CompilerServices;
using UnityEngine;

public abstract class BFBGKPLCHHB
{
	public const float DPDKMBAKALE = 0.3f;

	[CompilerGenerated]
	private Vector3 JKCBBGHLOEA__BackingField;

	[CompilerGenerated]
	private Vector3 KMFLHPODDJM__BackingField;

	[CompilerGenerated]
	private bool MGNDIDJOLGB__BackingField;

	protected Vector3 FAIIENDDDAB;

	protected Vector3 MDCIBFIPOCF;

	protected int FGBDJEOILHE;

	protected readonly FOLIEOFGDCF CLOEALKFFOF;

	protected int DAGOOPKAJFH = 120;

	protected AAONPFIMGLM GFKBKBMMPCO;

	[CompilerGenerated]
	private DFGCIEMFOOG OBHFGHGJPJD__BackingField;

	[CompilerGenerated]
	private ENCNFDNCNNN CKDMHMNDDJI__BackingField;

	private bool FFHIGOBCGLB;

	private string LALIDKKMJJC = EGKLCIMIGDP.NCKJMBBKBOL.Idle.ToString();

	private string BHMFGHFJBAJ = EGKLCIMIGDP.NCKJMBBKBOL.LowCoverIdle.ToString();

	private string IBNMEEGKKDI = EGKLCIMIGDP.NCKJMBBKBOL.HighCoverIdle.ToString();

	public Vector3 EIKJBOCFHBH
	{
		[CompilerGenerated]
		get
		{
			return JKCBBGHLOEA__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			JKCBBGHLOEA__BackingField = value;
		}
	}

	public Vector3 EODBMLMOJAP
	{
		[CompilerGenerated]
		get
		{
			return KMFLHPODDJM__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			KMFLHPODDJM__BackingField = value;
		}
	}

	public bool EDIHDDEOMGA
	{
		[CompilerGenerated]
		get
		{
			return MGNDIDJOLGB__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			MGNDIDJOLGB__BackingField = value;
		}
	}

	protected DFGCIEMFOOG LFPPIPOANDF
	{
		[CompilerGenerated]
		get
		{
			return OBHFGHGJPJD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OBHFGHGJPJD__BackingField = value;
		}
	}

	protected ENCNFDNCNNN JOPHHGNACBO
	{
		[CompilerGenerated]
		get
		{
			return CKDMHMNDDJI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CKDMHMNDDJI__BackingField = value;
		}
	}

	public virtual void EBOAIFHGNCL()
	{
	}

	protected bool PIEIHFHJEPA(float GDNJPCENNJF)
	{
		if (LFPPIPOANDF.OIGOFJGGCIM())
		{
			return true;
		}
		AnimatorStateInfo animatorStateInfo = LFPPIPOANDF.KANFNBPGIFB();
		return Mathf.Clamp01(1f - animatorStateInfo.normalizedTime) * animatorStateInfo.length < GDNJPCENNJF;
	}

	protected bool NFAHIIDBCIJ(string BJJOMCGHLOM)
	{
		if (LFPPIPOANDF.MJHNAKGINED(BJJOMCGHLOM))
		{
			return true;
		}
		if (LFPPIPOANDF.OIGOFJGGCIM() && LFPPIPOANDF.DJPCDDEDMMM().IsName(BJJOMCGHLOM))
		{
			return true;
		}
		return false;
	}

	protected virtual void KBIEPEIGKDF()
	{
	}

	protected abstract bool Update();

	protected bool LCKAMNFPNGG(float CIHICAFGHPJ)
	{
		if ((float)(++FGBDJEOILHE) > CIHICAFGHPJ)
		{
			return true;
		}
		return false;
	}

	public virtual bool AMCHCGGPHAC(float GDNJPCENNJF)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	protected Vector3 JCGOKOEGKKA()
	{
		if (JOPHHGNACBO is HCHPLKAFICM hCHPLKAFICM)
		{
			return hCHPLKAFICM.OIMEGPGIPKD;
		}
		return JOPHHGNACBO.BMPKMJAHGJB;
	}

	public virtual void Start()
	{
		FGBDJEOILHE = 0;
		FFHIGOBCGLB = false;
	}

	public void FLNAEOLGHGM()
	{
		EDIHDDEOMGA = true;
	}

	public virtual void MIOJLKOMEMC()
	{
	}

	public void MKIPCPPLKBJ()
	{
		KBIEPEIGKDF();
	}

	protected bool PJDHHBLKCCM()
	{
		if (!LFPPIPOANDF.MJHNAKGINED(LALIDKKMJJC) && !LFPPIPOANDF.MJHNAKGINED(BHMFGHFJBAJ))
		{
			return LFPPIPOANDF.MJHNAKGINED(IBNMEEGKKDI);
		}
		return true;
	}

	public virtual void DEOLKPJOOIJ()
	{
	}

	public bool COPDHIACDBJ()
	{
		return Update();
	}

	protected BFBGKPLCHHB(FOLIEOFGDCF IOJPEFJHEJM, AAONPFIMGLM MABCKMJCDCD)
	{
		CLOEALKFFOF = IOJPEFJHEJM;
		JOPHHGNACBO = IOJPEFJHEJM.JILALONNJLE;
		LFPPIPOANDF = JOPHHGNACBO.PPLFOJFOEFD;
		GFKBKBMMPCO = MABCKMJCDCD;
	}
}
