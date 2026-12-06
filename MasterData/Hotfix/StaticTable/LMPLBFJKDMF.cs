public class LMPLBFJKDMF
{
	public readonly bool LOILLEENKPO;

	public readonly ulong PAPJDGEPNMB;

	public readonly int FBAMHHCBKIJ;

	public readonly bool COKLENLLDNC;

	public readonly int ENPNIEMFOMP;

	public readonly int LGHOLDFCLEN;

	public readonly int GCDJLFDKKLN;

	public LMPLBFJKDMF(string[] EBMJIECJNJH)
	{
		LOILLEENKPO = EBMJIECJNJH.Length == 6;
		if (LOILLEENKPO)
		{
			PAPJDGEPNMB = ulong.Parse(EBMJIECJNJH[0]);
			FBAMHHCBKIJ = int.Parse(EBMJIECJNJH[1]);
			COKLENLLDNC = int.Parse(EBMJIECJNJH[2]) == 1;
			ENPNIEMFOMP = int.Parse(EBMJIECJNJH[3]);
			int.TryParse(EBMJIECJNJH[4], out LGHOLDFCLEN);
			int.TryParse(EBMJIECJNJH[5], out GCDJLFDKKLN);
		}
	}
}
