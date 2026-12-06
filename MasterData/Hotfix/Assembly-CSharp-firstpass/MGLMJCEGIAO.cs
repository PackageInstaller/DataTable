using System;
using System.Runtime.InteropServices;

public sealed class MGLMJCEGIAO : IDisposable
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

	private void JKGGLOCIBEI()
	{
		if (PBIKPFAHDPB == IntPtr.Zero)
		{
			throw new ObjectDisposedException("RcnNavMesh");
		}
	}

	public void Dispose()
	{
		if (PBIKPFAHDPB != IntPtr.Zero)
		{
			BBBFILKGJLC.IHCGOPAJKBG(PBIKPFAHDPB);
			PBIKPFAHDPB = IntPtr.Zero;
		}
		GC.SuppressFinalize(this);
	}

	public EODKCPEHHAO NGNGCAJGBMB(out int JKKEFHKJEFL, out int FCBBIAPGIMF)
	{
		JKGGLOCIBEI();
		return (EODKCPEHHAO)BBBFILKGJLC.DGMINBGBFBL(PBIKPFAHDPB, out JKKEFHKJEFL, out FCBBIAPGIMF);
	}

	private MGLMJCEGIAO(IntPtr CBFDFEGPHDG)
	{
		PBIKPFAHDPB = CBFDFEGPHDG;
	}

	public int FJOFBMNGAHD()
	{
		JKGGLOCIBEI();
		return BBBFILKGJLC.GAHMKDFFAGD(PBIKPFAHDPB);
	}

	public static MGLMJCEGIAO HCNACLAIJAB(byte[] DMLAAAJAFLL, int MICLJJNHJEA)
	{
		IntPtr intPtr = BBBFILKGJLC.GOFCLNOECOC(DMLAAAJAFLL, MICLJJNHJEA);
		if (intPtr == IntPtr.Zero)
		{
			throw new InvalidOperationException("rcnLoadNavMesh failed");
		}
		return new MGLMJCEGIAO(intPtr);
	}

	public EODKCPEHHAO BKHHFCILPBH(int FEGOCKJALNN, int PEMJGELLAAL)
	{
		JKGGLOCIBEI();
		return (EODKCPEHHAO)BBBFILKGJLC.DAPMALJCAJL(PBIKPFAHDPB, FEGOCKJALNN, PEMJGELLAAL);
	}

	public EODKCPEHHAO EMIPHNEDBMN(out IntPtr KJOPGNCHDOD, out int FNNOBLAGGFP)
	{
		JKGGLOCIBEI();
		return (EODKCPEHHAO)BBBFILKGJLC.HEHELDGBBNL(PBIKPFAHDPB, out KJOPGNCHDOD, out FNNOBLAGGFP);
	}

	public static MGLMJCEGIAO KJBCCBLGOID(float[] FPCBBCBABEO, float KGINOMHGFJL, int IEGGACIEJBK, int OLBEKMFNNKI)
	{
		IntPtr intPtr = BBBFILKGJLC.ENMDMMABOKM(FPCBBCBABEO, KGINOMHGFJL, IEGGACIEJBK, OLBEKMFNNKI);
		if (intPtr == IntPtr.Zero)
		{
			throw new InvalidOperationException("rcnCreateTiledNavMesh failed");
		}
		return new MGLMJCEGIAO(intPtr);
	}

	public EODKCPEHHAO NOMFEAHNMEC(float[] FHMBOLGPFHJ, int[] FLNBPCBHBAI, byte[] PDPMKBIGFCI)
	{
		JKGGLOCIBEI();
		return (EODKCPEHHAO)BBBFILKGJLC.OFCHLDFKBDD(PBIKPFAHDPB, FHMBOLGPFHJ, FLNBPCBHBAI, PDPMKBIGFCI);
	}

	public EODKCPEHHAO GDMFCEKKAIA(byte[] DMLAAAJAFLL, int MICLJJNHJEA)
	{
		JKGGLOCIBEI();
		if (DMLAAAJAFLL != null && DMLAAAJAFLL.Length < MICLJJNHJEA)
		{
			throw new ArgumentException("data 长度不足,需要至少 size");
		}
		return (EODKCPEHHAO)BBBFILKGJLC.NJJKFGALMJA(PBIKPFAHDPB, DMLAAAJAFLL, MICLJJNHJEA);
	}

	public byte[] EMIPHNEDBMN()
	{
		JKGGLOCIBEI();
		int num = BBBFILKGJLC.HEHELDGBBNL(PBIKPFAHDPB, out var KJOPGNCHDOD, out var FNNOBLAGGFP);
		if (num != 0)
		{
			throw new InvalidOperationException("rcnSaveNavMesh failed: " + (EODKCPEHHAO)num);
		}
		try
		{
			byte[] array = new byte[FNNOBLAGGFP];
			Marshal.Copy(KJOPGNCHDOD, array, 0, FNNOBLAGGFP);
			return array;
		}
		finally
		{
			BBBFILKGJLC.GBFHFAGFAII(KJOPGNCHDOD);
		}
	}

	~MGLMJCEGIAO()
	{
		Dispose();
	}
}
