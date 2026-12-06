using System;

public sealed class HCDJPKEKGEO : IDisposable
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

	public EODKCPEHHAO CHNMBALOPAG(float[] IELCECJECBE, float[] LLMIPOFIFOC, float[] DKGMOEBPAEL, ushort BHKOAEIBLKN, ushort POINHIHJFOC, float[] KEAGBBCBGEM)
	{
		JKGGLOCIBEI();
		if (IELCECJECBE != null && IELCECJECBE.Length < 3)
		{
			throw new ArgumentException("startPos 长度不足,需要至少 3");
		}
		if (LLMIPOFIFOC != null && LLMIPOFIFOC.Length < 3)
		{
			throw new ArgumentException("endPos 长度不足,需要至少 3");
		}
		if (DKGMOEBPAEL != null && DKGMOEBPAEL.Length < 3)
		{
			throw new ArgumentException("halfExtents 长度不足,需要至少 3");
		}
		if (KEAGBBCBGEM != null && KEAGBBCBGEM.Length < 3)
		{
			throw new ArgumentException("outResultPos 长度不足,需要至少 3");
		}
		return (EODKCPEHHAO)BBBFILKGJLC.HIHLOFADJMA(PBIKPFAHDPB, IELCECJECBE, LLMIPOFIFOC, DKGMOEBPAEL, BHKOAEIBLKN, POINHIHJFOC, KEAGBBCBGEM);
	}

	public EODKCPEHHAO IDHOONCBBCH(int FHPEIBHNCNJ, float HJIEKEMOAPE)
	{
		JKGGLOCIBEI();
		return (EODKCPEHHAO)BBBFILKGJLC.JCBMKANFFKM(PBIKPFAHDPB, FHPEIBHNCNJ, HJIEKEMOAPE);
	}

	public EODKCPEHHAO IMHBIDPMKNF(float[] IELCECJECBE, float[] LLMIPOFIFOC, float[] DKGMOEBPAEL, ushort BHKOAEIBLKN, ushort POINHIHJFOC, float[] OCOJEJNGIBA)
	{
		JKGGLOCIBEI();
		if (IELCECJECBE != null && IELCECJECBE.Length < 3)
		{
			throw new ArgumentException("startPos 长度不足,需要至少 3");
		}
		if (LLMIPOFIFOC != null && LLMIPOFIFOC.Length < 3)
		{
			throw new ArgumentException("endPos 长度不足,需要至少 3");
		}
		if (DKGMOEBPAEL != null && DKGMOEBPAEL.Length < 3)
		{
			throw new ArgumentException("halfExtents 长度不足,需要至少 3");
		}
		if (OCOJEJNGIBA != null && OCOJEJNGIBA.Length < 3)
		{
			throw new ArgumentException("outHitPos 长度不足,需要至少 3");
		}
		return (EODKCPEHHAO)BBBFILKGJLC.PEKIHDBAOLF(PBIKPFAHDPB, IELCECJECBE, LLMIPOFIFOC, DKGMOEBPAEL, BHKOAEIBLKN, POINHIHJFOC, OCOJEJNGIBA);
	}

	private HCDJPKEKGEO(IntPtr CBFDFEGPHDG)
	{
		PBIKPFAHDPB = CBFDFEGPHDG;
	}

	public EODKCPEHHAO PBPCFGMFBLC(float[] OEKBDIEELED, float[] DKGMOEBPAEL, ushort BHKOAEIBLKN, ushort POINHIHJFOC, float[] CMMLMFBDICC, out ulong FKNNAHBOIOI)
	{
		JKGGLOCIBEI();
		if (OEKBDIEELED != null && OEKBDIEELED.Length < 3)
		{
			throw new ArgumentException("center 长度不足,需要至少 3");
		}
		if (DKGMOEBPAEL != null && DKGMOEBPAEL.Length < 3)
		{
			throw new ArgumentException("halfExtents 长度不足,需要至少 3");
		}
		if (CMMLMFBDICC != null && CMMLMFBDICC.Length < 3)
		{
			throw new ArgumentException("outPoint 长度不足,需要至少 3");
		}
		return (EODKCPEHHAO)BBBFILKGJLC.GCHHGILBJJG(PBIKPFAHDPB, OEKBDIEELED, DKGMOEBPAEL, BHKOAEIBLKN, POINHIHJFOC, CMMLMFBDICC, out FKNNAHBOIOI);
	}

	public void JJCOIEELGHG(uint GIHANCHNOKE)
	{
		JKGGLOCIBEI();
		BBBFILKGJLC.PMLANOABIOJ(PBIKPFAHDPB, GIHANCHNOKE);
	}

	public EODKCPEHHAO OPGENMKECGA(float[] IELCECJECBE, float[] LLMIPOFIFOC, float[] DKGMOEBPAEL, ushort BHKOAEIBLKN, ushort POINHIHJFOC, float[] PPLHDGJPDJK, int PHCNBEIHNIE, out int MCKAAEJLBNA)
	{
		JKGGLOCIBEI();
		if (IELCECJECBE != null && IELCECJECBE.Length < 3)
		{
			throw new ArgumentException("startPos 长度不足,需要至少 3");
		}
		if (LLMIPOFIFOC != null && LLMIPOFIFOC.Length < 3)
		{
			throw new ArgumentException("endPos 长度不足,需要至少 3");
		}
		if (DKGMOEBPAEL != null && DKGMOEBPAEL.Length < 3)
		{
			throw new ArgumentException("halfExtents 长度不足,需要至少 3");
		}
		if (PPLHDGJPDJK != null && PPLHDGJPDJK.Length < PHCNBEIHNIE * 3)
		{
			throw new ArgumentException("outPoints 长度不足,需要至少 maxPoints*3");
		}
		return (EODKCPEHHAO)BBBFILKGJLC.ANGKOJLNMGG(PBIKPFAHDPB, IELCECJECBE, LLMIPOFIFOC, DKGMOEBPAEL, BHKOAEIBLKN, POINHIHJFOC, PPLHDGJPDJK, PHCNBEIHNIE, out MCKAAEJLBNA);
	}

	~HCDJPKEKGEO()
	{
		Dispose();
	}

	public EODKCPEHHAO LLGDIKHPBEB(ushort BHKOAEIBLKN, ushort POINHIHJFOC, float[] CMMLMFBDICC, out ulong FKNNAHBOIOI)
	{
		JKGGLOCIBEI();
		if (CMMLMFBDICC != null && CMMLMFBDICC.Length < 3)
		{
			throw new ArgumentException("outPoint 长度不足,需要至少 3");
		}
		return (EODKCPEHHAO)BBBFILKGJLC.MLLDHEAIAEC(PBIKPFAHDPB, BHKOAEIBLKN, POINHIHJFOC, CMMLMFBDICC, out FKNNAHBOIOI);
	}

	private void JKGGLOCIBEI()
	{
		if (PBIKPFAHDPB == IntPtr.Zero)
		{
			throw new ObjectDisposedException("RcnNavQuery");
		}
	}

	public void Dispose()
	{
		if (PBIKPFAHDPB != IntPtr.Zero)
		{
			BBBFILKGJLC.CFMPINFOKNL(PBIKPFAHDPB);
			PBIKPFAHDPB = IntPtr.Zero;
		}
		GC.SuppressFinalize(this);
	}

	public EODKCPEHHAO CCFPKHPAFLJ(float[] OEKBDIEELED, float KKLLNAOJDIL, float[] DKGMOEBPAEL, ushort BHKOAEIBLKN, ushort POINHIHJFOC, float[] CMMLMFBDICC)
	{
		JKGGLOCIBEI();
		if (OEKBDIEELED != null && OEKBDIEELED.Length < 3)
		{
			throw new ArgumentException("center 长度不足,需要至少 3");
		}
		if (DKGMOEBPAEL != null && DKGMOEBPAEL.Length < 3)
		{
			throw new ArgumentException("halfExtents 长度不足,需要至少 3");
		}
		if (CMMLMFBDICC != null && CMMLMFBDICC.Length < 3)
		{
			throw new ArgumentException("outPoint 长度不足,需要至少 3");
		}
		return (EODKCPEHHAO)BBBFILKGJLC.PAPGPGBIKED(PBIKPFAHDPB, OEKBDIEELED, KKLLNAOJDIL, DKGMOEBPAEL, BHKOAEIBLKN, POINHIHJFOC, CMMLMFBDICC);
	}

	public EODKCPEHHAO LHBPJLKGNKD(float[] OEKBDIEELED, float HPAOEKPHOJO, float[] DKGMOEBPAEL, ushort BHKOAEIBLKN, ushort POINHIHJFOC, out float COIIDJMPNPC, float[] OCOJEJNGIBA, float[] PHFBHOKGDLP)
	{
		JKGGLOCIBEI();
		if (OEKBDIEELED != null && OEKBDIEELED.Length < 3)
		{
			throw new ArgumentException("center 长度不足,需要至少 3");
		}
		if (DKGMOEBPAEL != null && DKGMOEBPAEL.Length < 3)
		{
			throw new ArgumentException("halfExtents 长度不足,需要至少 3");
		}
		if (OCOJEJNGIBA != null && OCOJEJNGIBA.Length < 3)
		{
			throw new ArgumentException("outHitPos 长度不足,需要至少 3");
		}
		if (PHFBHOKGDLP != null && PHFBHOKGDLP.Length < 3)
		{
			throw new ArgumentException("outHitNormal 长度不足,需要至少 3");
		}
		return (EODKCPEHHAO)BBBFILKGJLC.NFMCAFKFJGO(PBIKPFAHDPB, OEKBDIEELED, HPAOEKPHOJO, DKGMOEBPAEL, BHKOAEIBLKN, POINHIHJFOC, out COIIDJMPNPC, OCOJEJNGIBA, PHFBHOKGDLP);
	}

	public EODKCPEHHAO BPGOINLJBFA(float[] HIBJHKBGELE, float[] DKGMOEBPAEL, ushort BHKOAEIBLKN, ushort POINHIHJFOC, float[] NMMPMGAODAH)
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
		if (NMMPMGAODAH != null && NMMPMGAODAH.Length < 3)
		{
			throw new ArgumentException("outGroundPos 长度不足,需要至少 3");
		}
		return (EODKCPEHHAO)BBBFILKGJLC.CDFJMDLICBH(PBIKPFAHDPB, HIBJHKBGELE, DKGMOEBPAEL, BHKOAEIBLKN, POINHIHJFOC, NMMPMGAODAH);
	}

	public static HCDJPKEKGEO CPHAJOBJLKL(MGLMJCEGIAO FCNGLBJAKCO, int JHMEFJJEDFB)
	{
		IntPtr intPtr = BBBFILKGJLC.BDBECMLKHOA(FCNGLBJAKCO.CINCEPAENNM, JHMEFJJEDFB);
		if (intPtr == IntPtr.Zero)
		{
			throw new InvalidOperationException("rcnCreateNavQuery failed");
		}
		return new HCDJPKEKGEO(intPtr);
	}
}
