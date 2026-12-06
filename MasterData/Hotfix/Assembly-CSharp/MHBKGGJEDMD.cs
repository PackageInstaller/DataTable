using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AVG3D.Common;
using AVG3DSystem;
using CommonFrameWork;

public abstract class MHBKGGJEDMD
{
	[CompilerGenerated]
	private sealed class NHMICKKMHHL
	{
		public MHBKGGJEDMD _003C_003E4__this;

		public AVG3DEngine engine;

		internal void CAHFMFMDGGN(object o)
		{
			_003C_003E4__this.IDELALHLBFE(engine);
		}

		public NHMICKKMHHL()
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
	}

	private AVG3DEngine GPEGEAIJLGG;

	protected AVG3DCommandBase KILDIENPFIK;

	private List<string> HBOMBGPIOLI;

	private AJKNCHEJGEA OKHPDMDAGKD;

	public bool NCNLOGIKHPB;

	public bool CMIOCMOILCK;

	[CompilerGenerated]
	private AVG3DThread HIBBGBFECOH__BackingField;

	public AVG3DEngine HEKHEAHDAFN
	{
		get
		{
			if (GPEGEAIJLGG == null)
			{
				GPEGEAIJLGG = AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK;
			}
			return GPEGEAIJLGG;
		}
		set
		{
			GPEGEAIJLGG = value;
		}
	}

	public List<string> CPELCBHLCAE => HBOMBGPIOLI;

	public AVG3DThread PLICMPDKOLA
	{
		[CompilerGenerated]
		get
		{
			return HIBBGBFECOH__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HIBBGBFECOH__BackingField = value;
		}
	}

	public void MLPLHOKHBLE(AVG3DEngine KABEFJGNOMD)
	{
		NHMICKKMHHL CS_0024_003C_003E8__locals6 = new NHMICKKMHHL();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.engine = KABEFJGNOMD;
		if (KILDIENPFIK is AVG3DCommandWithDelayBase aVG3DCommandWithDelayBase)
		{
			if (aVG3DCommandWithDelayBase.delay == 0f)
			{
				IDELALHLBFE(CS_0024_003C_003E8__locals6.engine);
				return;
			}
			OKHPDMDAGKD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(aVG3DCommandWithDelayBase.delay, (object o) =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.IDELALHLBFE(CS_0024_003C_003E8__locals6.engine);
			});
		}
		else
		{
			IDELALHLBFE(CS_0024_003C_003E8__locals6.engine);
		}
	}

	protected MHBKGGJEDMD(AVG3DCommandBase MDBDANPOIGA)
	{
		KILDIENPFIK = MDBDANPOIGA;
		CMIOCMOILCK = MDBDANPOIGA.IsMergeCommand;
	}

	internal virtual void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		OKHPDMDAGKD?.OFCHJEBIIKP();
		OKHPDMDAGKD = null;
		NCNLOGIKHPB = true;
	}

	public virtual bool KOKDAPHLDLA(AVG3DEngine KABEFJGNOMD)
	{
		return OKHPDMDAGKD != null;
	}

	public virtual void OIABGGFHNCL()
	{
		if (OKHPDMDAGKD != null)
		{
			OKHPDMDAGKD?.OFCHJEBIIKP();
		}
		OKHPDMDAGKD = null;
	}

	public virtual bool PIPFPHLHFGG()
	{
		return true;
	}

	public virtual void FANBMNGPLKC(AVG3DEngine KABEFJGNOMD)
	{
	}

	public virtual void HCNACLAIJAB(AVG3DEngine KABEFJGNOMD)
	{
	}

	public virtual void IOBOFNIBBHM(DCHOHJHIGOA JPOCADNPBHI)
	{
	}

	public virtual void EKELMLFAEFL(AVG3DEngine KABEFJGNOMD)
	{
	}
}
