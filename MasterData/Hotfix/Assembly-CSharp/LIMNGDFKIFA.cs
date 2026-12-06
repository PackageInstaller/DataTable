using System.Runtime.CompilerServices;
using AVG3D.Common;
using AVG3DSystem;
using CommonFrameWork;

public class LIMNGDFKIFA : MHBKGGJEDMD
{
	private AVG3DCommand_PageHold MPDEIJADOGJ;

	public float KPMDGEGDBLH;

	public bool NIFEDKALAAA;

	private AJKNCHEJGEA NGOKLEBGGEJ;

	private uint BAJJJOIMLBD;

	public override bool KOKDAPHLDLA(AVG3DEngine KABEFJGNOMD)
	{
		if (base.KOKDAPHLDLA(KABEFJGNOMD))
		{
			return true;
		}
		return NIFEDKALAAA;
	}

	[CompilerGenerated]
	private unsafe void ACGACPMIHHM(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Invalid branch target*/;
	}

	[CompilerGenerated]
	private unsafe void OOJDKNDMJOP(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Invalid branch target*/;
	}

	internal unsafe override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		BAJJJOIMLBD = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		NIFEDKALAAA = true;
		NGOKLEBGGEJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(KPMDGEGDBLH, (object BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Invalid branch target*/;
		});
	}

	public LIMNGDFKIFA(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			MPDEIJADOGJ = KILDIENPFIK as AVG3DCommand_PageHold;
			KPMDGEGDBLH = MPDEIJADOGJ.holdDuration;
			NIFEDKALAAA = false;
		}
	}

	public unsafe override void EKELMLFAEFL(AVG3DEngine KABEFJGNOMD)
	{
		base.EKELMLFAEFL(KABEFJGNOMD);
		if (KPMDGEGDBLH <= 0f)
		{
			NIFEDKALAAA = false;
			return;
		}
		NIFEDKALAAA = true;
		BAJJJOIMLBD = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		NGOKLEBGGEJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(KPMDGEGDBLH, (object BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Invalid branch target*/;
		});
	}

	public override void OIABGGFHNCL()
	{
		base.OIABGGFHNCL();
		if (NGOKLEBGGEJ != null)
		{
			NGOKLEBGGEJ.OFCHJEBIIKP();
			NGOKLEBGGEJ = null;
		}
		NIFEDKALAAA = false;
	}

	public override void FANBMNGPLKC(AVG3DEngine KABEFJGNOMD)
	{
		base.FANBMNGPLKC(KABEFJGNOMD);
		if (NGOKLEBGGEJ != null)
		{
			NGOKLEBGGEJ.OFCHJEBIIKP();
			NGOKLEBGGEJ = null;
		}
		KPMDGEGDBLH -= DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - BAJJJOIMLBD;
	}
}
