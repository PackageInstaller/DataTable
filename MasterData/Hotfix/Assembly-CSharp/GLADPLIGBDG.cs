using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public abstract class GLADPLIGBDG
{
	[CompilerGenerated]
	private PEKJCKICBOP IGAHCIDJAEM__BackingField;

	protected FOHJNJLNMFD MKNOGFAJHIE;

	protected NOIBENINIII DNCPDCJEAIG;

	private readonly Action LCFOKDFLPPJ;

	private KCDEOJMLMNC AONKHHLOEFJ;

	protected JPJJPPCBAON KDPOBKGDMDA;

	public abstract CNEANJAGBHH PGLFKGMIOIB { get; }

	public PEKJCKICBOP CINCEPAENNM
	{
		[CompilerGenerated]
		get
		{
			return IGAHCIDJAEM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IGAHCIDJAEM__BackingField = value;
		}
	}

	public virtual bool IOGKIIDMBLJ
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	internal bool JLLNDKCPGDC
	{
		get
		{
			if (AONKHHLOEFJ is HMNNDEOKFCD hMNNDEOKFCD)
			{
				return !hMNNDEOKFCD.GOJEOEPMLJK;
			}
			if (AONKHHLOEFJ is KKNLEHECDDI kKNLEHECDDI)
			{
				if (!kKNLEHECDDI.CCLNFHBHAFC)
				{
					return !kKNLEHECDDI.GOJEOEPMLJK;
				}
				return false;
			}
			return true;
		}
	}

	public void MHMNHHGDGPL()
	{
		NNHHLNDPHAK();
		AONKHHLOEFJ = null;
		MKNOGFAJHIE = null;
		DNCPDCJEAIG = null;
	}

	public virtual void LKOLLIOIEBI(float PHLIBECGKMO)
	{
	}

	protected void GCCONEJODBG()
	{
		if (!JLLNDKCPGDC)
		{
			return;
		}
		try
		{
			LCFOKDFLPPJ?.Invoke();
		}
		catch (Exception arg)
		{
			Debug.LogError($"TriggerListener 回调异常 type={PGLFKGMIOIB} : {arg}");
		}
	}

	internal virtual void CHJEEGJPFMN()
	{
	}

	protected virtual void NNHHLNDPHAK()
	{
	}

	public void EGHPPCJIHKA(FOHJNJLNMFD EIKBPCDDPBM, PEKJCKICBOP CBFDFEGPHDG, KCDEOJMLMNC BOEELJBBKPE = null)
	{
		AONKHHLOEFJ = BOEELJBBKPE;
		MKNOGFAJHIE = EIKBPCDDPBM;
		DNCPDCJEAIG = EIKBPCDDPBM.GIHKAGKCKEL;
		CINCEPAENNM = CBFDFEGPHDG;
		FLDFEHBAFLL();
	}

	protected bool DBOINDNBNJP(bool DFOHHLDOJHC)
	{
		return KDPOBKGDMDA switch
		{
			JPJJPPCBAON.Must => DFOHHLDOJHC, 
			JPJJPPCBAON.Not => !DFOHHLDOJHC, 
			_ => true, 
		};
	}

	protected virtual void FLDFEHBAFLL()
	{
	}

	protected GLADPLIGBDG(Action JJKNCOLEFOO)
	{
		LCFOKDFLPPJ = JJKNCOLEFOO;
	}
}
