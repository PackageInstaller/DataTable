using System;

public sealed class IONJGDOCINB : IDisposable
{
	private IntPtr PBIKPFAHDPB;

	public IntPtr CINCEPAENNM
	{
		get
		{
			JKGGLOCIBEI();
			return PBIKPFAHDPB;
		}
	}

	public EODKCPEHHAO HAPFJCHMCHA(int IPBDKDHIFPD)
	{
		JKGGLOCIBEI();
		return (EODKCPEHHAO)BBBFILKGJLC.MKDKKBMBKKB(PBIKPFAHDPB, IPBDKDHIFPD);
	}

	private void JKGGLOCIBEI()
	{
		if (PBIKPFAHDPB == IntPtr.Zero)
		{
			throw new ObjectDisposedException("RcnCrowd");
		}
	}

	public void Dispose()
	{
		if (PBIKPFAHDPB != IntPtr.Zero)
		{
			BBBFILKGJLC.ACLHCOMLMLI(PBIKPFAHDPB);
			PBIKPFAHDPB = IntPtr.Zero;
		}
		GC.SuppressFinalize(this);
	}

	public static IONJGDOCINB CPHAJOBJLKL(MGLMJCEGIAO FCNGLBJAKCO, int CMADAPPDGEN, float PLOGBBKFLLN)
	{
		IntPtr intPtr = BBBFILKGJLC.ICLALLGGJLF(FCNGLBJAKCO.CINCEPAENNM, CMADAPPDGEN, PLOGBBKFLLN);
		if (intPtr == IntPtr.Zero)
		{
			throw new InvalidOperationException("rcnCreateCrowd failed");
		}
		return new IONJGDOCINB(intPtr);
	}

	public int OPLAECLMDKP(float[] HIBJHKBGELE, ref MBGJDFPMMBM JPIJNGIIFJG)
	{
		JKGGLOCIBEI();
		if (HIBJHKBGELE != null && HIBJHKBGELE.Length < 3)
		{
			throw new ArgumentException("pos 长度不足,需要至少 3");
		}
		return BBBFILKGJLC.GFIFBBJKEJK(PBIKPFAHDPB, HIBJHKBGELE, ref JPIJNGIIFJG);
	}

	public EODKCPEHHAO Update(float PBJNMIALFIJ)
	{
		JKGGLOCIBEI();
		return (EODKCPEHHAO)BBBFILKGJLC.GPENEFECLAL(PBIKPFAHDPB, PBJNMIALFIJ);
	}

	public EODKCPEHHAO KCODLJHLBFC(int IPBDKDHIFPD, float[] OBNJGDLOMLJ, float[] INOIDMFDMKP, out int LKCBDJCPCCG)
	{
		JKGGLOCIBEI();
		if (OBNJGDLOMLJ != null && OBNJGDLOMLJ.Length < 3)
		{
			throw new ArgumentException("outPos 长度不足,需要至少 3");
		}
		if (INOIDMFDMKP != null && INOIDMFDMKP.Length < 3)
		{
			throw new ArgumentException("outVel 长度不足,需要至少 3");
		}
		return (EODKCPEHHAO)BBBFILKGJLC.HNLMPFHFFEN(PBIKPFAHDPB, IPBDKDHIFPD, OBNJGDLOMLJ, INOIDMFDMKP, out LKCBDJCPCCG);
	}

	~IONJGDOCINB()
	{
		Dispose();
	}

	public EODKCPEHHAO IGAJFADIIPF(int IPBDKDHIFPD, ref MBGJDFPMMBM JPIJNGIIFJG)
	{
		JKGGLOCIBEI();
		return (EODKCPEHHAO)BBBFILKGJLC.MJMNHAAAFFF(PBIKPFAHDPB, IPBDKDHIFPD, ref JPIJNGIIFJG);
	}

	public EODKCPEHHAO DJPMMAOLPNL(int IPBDKDHIFPD, float[] HIBJHKBGELE, float[] DKGMOEBPAEL)
	{
		JKGGLOCIBEI();
		if (HIBJHKBGELE != null && HIBJHKBGELE.Length < 3)
		{
			throw new ArgumentException("pos 长度不足,需要至少 3");
		}
		if (DKGMOEBPAEL != null && DKGMOEBPAEL.Length < 3)
		{
			throw new ArgumentException("halfExtents 长度不足,需要至少 3");
		}
		return (EODKCPEHHAO)BBBFILKGJLC.NNGDFOMJLPD(PBIKPFAHDPB, IPBDKDHIFPD, HIBJHKBGELE, DKGMOEBPAEL);
	}

	private IONJGDOCINB(IntPtr CBFDFEGPHDG)
	{
		PBIKPFAHDPB = CBFDFEGPHDG;
	}
}
