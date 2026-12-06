using System;
using System.IO;

public abstract class LKIMADEPCBK
{
	protected const int AAHPPOKGHIH = 4096;

	protected readonly byte[] AMDBJGJAGKP = new byte[4096];

	protected internal abstract long BMPKMJAHGJB { get; set; }

	protected internal abstract long LFBGOBBCKDE { get; }

	protected internal abstract int DIIELFEDCEA(byte[] EJAPKFKLGAL, int INLLLLLKLDA, int JKGKBGCPPDN);

	protected internal abstract void KKOFLOEDLCF(byte[] EJAPKFKLGAL, int INLLLLLKLDA, int JKGKBGCPPDN);

	protected internal abstract void FJHOBBDJDBP(long MKEMAJFGGCH, SeekOrigin FPCBBCBABEO);

	protected internal abstract void CLNKDGHHHDO(byte IMBDBDFDNLH);

	protected internal int DIIELFEDCEA(Stream MLJAAIOBKGA, int JKGKBGCPPDN)
	{
		int num = 0;
		int num2 = JKGKBGCPPDN;
		while ((num = DIIELFEDCEA(AMDBJGJAGKP, 0, (num2 < 4096) ? num2 : 4096)) > 0)
		{
			num2 -= num;
			MLJAAIOBKGA.Write(AMDBJGJAGKP, 0, num);
		}
		Array.Clear(AMDBJGJAGKP, 0, 4096);
		return JKGKBGCPPDN - num2;
	}

	protected internal abstract void ENGADFKMDHK();

	protected internal abstract void MLLJGOONJAF();

	protected internal abstract void NJDFOMMNMDG(long JKGKBGCPPDN);

	protected internal abstract int LNKDGOMIAMC();

	protected internal void KKOFLOEDLCF(Stream MLJAAIOBKGA, int JKGKBGCPPDN)
	{
		int num = 0;
		int num2 = JKGKBGCPPDN;
		while ((num = MLJAAIOBKGA.Read(AMDBJGJAGKP, 0, (num2 < 4096) ? num2 : 4096)) > 0)
		{
			num2 -= num;
			KKOFLOEDLCF(AMDBJGJAGKP, 0, num);
		}
		Array.Clear(AMDBJGJAGKP, 0, 4096);
	}
}
