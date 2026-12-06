using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class PHFCAHBBBNP<T> where T : struct
{
	private readonly T IAEKMBANGGP;

	public T DNKINNAGKKE;

	public T PFHDMJPLAED => IAEKMBANGGP;

	[SpecialName]
	public static T MEKONCAOKFG(global::PHFCAHBBBNP<T> JGKAHBPHPFO)
	{
		return JGKAHBPHPFO.DNKINNAGKKE;
	}

	public PHFCAHBBBNP(T KAAFOHMBJCA)
	{
		IAEKMBANGGP = KAAFOHMBJCA;
		DNKINNAGKKE = KAAFOHMBJCA;
	}

	public PHFCAHBBBNP(T KAAFOHMBJCA, T IMBDBDFDNLH)
	{
		IAEKMBANGGP = KAAFOHMBJCA;
		DNKINNAGKKE = IMBDBDFDNLH;
	}

	public void GGMBBFPLMHH()
	{
		DNKINNAGKKE = IAEKMBANGGP;
	}

	public bool FPPIDCLKIPC()
	{
		return !EqualityComparer<T>.Default.Equals(DNKINNAGKKE, IAEKMBANGGP);
	}
}
