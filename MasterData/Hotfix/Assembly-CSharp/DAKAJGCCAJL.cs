using System;

public class DAKAJGCCAJL : BPIGECPAGPF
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

	private void FBOEKLCOGGG(string GLGNFCLLIKL)
	{
		if (!JEKHLIHDHHH)
		{
			JEKHLIHDHHH = true;
			PHONDGJHHKF.CMHFCBLMKEL(AAILEJPJKEC.Error, "[Expr] evaluate failed. site=condition, expr='" + NEOKCBLEHBJ.FOGGPDJOKBP + "', " + GLGNFCLLIKL);
		}
	}

	internal DAKAJGCCAJL(AMEKGOKDMFO OCMDNBHCBEH, object BPNAMLNEDMJ, PHKIDNIIPKM EGGMLHAMKEM)
	{
		NEOKCBLEHBJ = OCMDNBHCBEH;
		MPKNKOHEBDC = BPNAMLNEDMJ;
		PHONDGJHHKF = EGGMLHAMKEM ?? FKDKHAPECOI.IMEHFOJFKKB;
	}

	public KJDPLLNIBGE AMAINBNGKAK(ENDHLKKDEPG JDNMKPCKAOB)
	{
		try
		{
			int num = NEOKCBLEHBJ.NNANHFAGKBI(MPKNKOHEBDC, out var IMBDBDFDNLH);
			if (num != 0)
			{
				FBOEKLCOGGG($"rc={num}({BELEAJNGHMK.LOBBEKICANH(num)}), pc={NEOKCBLEHBJ.EPKKLBHOFCC}, op={NEOKCBLEHBJ.FGEFLBCAAHL}");
				return KJDPLLNIBGE.FAIL;
			}
			return (IMBDBDFDNLH <= 0) ? KJDPLLNIBGE.FAIL : KJDPLLNIBGE.SUCC;
		}
		catch (Exception arg)
		{
			FBOEKLCOGGG($"rc={-10}({BELEAJNGHMK.LOBBEKICANH(-10)}), ex={arg}");
			return KJDPLLNIBGE.FAIL;
		}
	}
}
