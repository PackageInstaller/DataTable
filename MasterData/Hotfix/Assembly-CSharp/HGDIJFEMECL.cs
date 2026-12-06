using System;

public sealed class HGDIJFEMECL : MLDEKKGCFHG
{
	public const int IGNHJDNHOAG = 0;

	public const int PAEAPPFEIIM = -11;

	public const int BNGJMNIMPEM = -12;

	public const int CDPPAFIAPHF = -13;

	public const int BBDNLMAGEMP = -3;

	private readonly AMEKGOKDMFO NEOKCBLEHBJ;

	private readonly object MPKNKOHEBDC;

	private readonly PHKIDNIIPKM PHONDGJHHKF;

	private bool JEKHLIHDHHH;

	public long OOPCDMFNNIE(ENDHLKKDEPG JDNMKPCKAOB)
	{
		try
		{
			int num = NEOKCBLEHBJ.NNANHFAGKBI(MPKNKOHEBDC, out var IMBDBDFDNLH);
			if (num != 0)
			{
				FBOEKLCOGGG($"rc={num}({BELEAJNGHMK.LOBBEKICANH(num)}), pc={NEOKCBLEHBJ.EPKKLBHOFCC}, op={NEOKCBLEHBJ.FGEFLBCAAHL}");
				return 0L;
			}
			return IMBDBDFDNLH;
		}
		catch (Exception arg)
		{
			FBOEKLCOGGG($"rc={-10}({BELEAJNGHMK.LOBBEKICANH(-10)}), ex={arg}");
			return 0L;
		}
	}

	private void FBOEKLCOGGG(string GLGNFCLLIKL)
	{
		if (!JEKHLIHDHHH)
		{
			JEKHLIHDHHH = true;
			PHONDGJHHKF.CMHFCBLMKEL(AAILEJPJKEC.Error, "[Expr] evaluate failed. site=utility_scorer, expr='" + NEOKCBLEHBJ.FOGGPDJOKBP + "', " + GLGNFCLLIKL);
		}
	}

	internal HGDIJFEMECL(AMEKGOKDMFO OCMDNBHCBEH, object BPNAMLNEDMJ, PHKIDNIIPKM EGGMLHAMKEM)
	{
		NEOKCBLEHBJ = OCMDNBHCBEH;
		MPKNKOHEBDC = BPNAMLNEDMJ;
		PHONDGJHHKF = EGGMLHAMKEM ?? FKDKHAPECOI.IMEHFOJFKKB;
	}
}
