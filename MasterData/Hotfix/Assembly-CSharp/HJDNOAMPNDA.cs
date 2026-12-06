using System;
using System.Runtime.CompilerServices;

public class HJDNOAMPNDA
{
	protected readonly float DENGLLACCJK;

	protected float FBHBBMAJFEB;

	private readonly Action NEPOGOKDDJK;

	[CompilerGenerated]
	private bool HNKCBKCNBCM__BackingField;

	public bool LBKEJKENBKG
	{
		[CompilerGenerated]
		get
		{
			return HNKCBKCNBCM__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			HNKCBKCNBCM__BackingField = value;
		}
	}

	protected virtual void HPEMFOAJBLD()
	{
		NEPOGOKDDJK?.Invoke();
	}

	public virtual void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		FBHBBMAJFEB += PHLIBECGKMO;
		if (DENGLLACCJK <= FBHBBMAJFEB && !LBKEJKENBKG)
		{
			LBKEJKENBKG = true;
			HPEMFOAJBLD();
		}
	}

	public HJDNOAMPNDA(float JEMPFKMFOPL, Action LBMGENDDBAI = null)
	{
		DENGLLACCJK = JEMPFKMFOPL;
		NEPOGOKDDJK = LBMGENDDBAI;
	}
}
