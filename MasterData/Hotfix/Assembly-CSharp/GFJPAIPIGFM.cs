using System;

internal sealed class GFJPAIPIGFM : CAGFEEEHBJD, LHFJKJEJEDN
{
	private readonly EAOHHMANHIO EMMBHOANCJO;

	public long BBGPDEPEEIN => EMMBHOANCJO.BBGPDEPEEIN;

	public event Action<GLMABCPIIJK> DMHBIJDDLPH;

	internal void IHEPCLHBMIM(GLMABCPIIJK FBEPNMGECPC)
	{
		if (FBEPNMGECPC == null)
		{
			throw new ArgumentNullException("changes");
		}
		DMHBIJDDLPH?.Invoke(FBEPNMGECPC);
	}

	public GFJPAIPIGFM(EAOHHMANHIO CGPDPNMJNGG)
	{
		EMMBHOANCJO = CGPDPNMJNGG ?? throw new ArgumentNullException("revision");
	}
}
