using System.Collections.Generic;

public abstract class MDCOPBEKDBP
{
	protected IList<int> FCBPBFMBPGL;

	public abstract bool DMJLOACCBPO(NOIBENINIII DKCCIKDMMLJ);

	public static MDCOPBEKDBP CPHAJOBJLKL(uint IHCHOJFOAAJ)
	{
		HGJFMDGFAEN dataById = LKPKEOCIFAI.NLMPLLHJECK.GetDataById(IHCHOJFOAAJ);
		if (dataById == null)
		{
			return null;
		}
		return dataById.PAPJDGEPNMB switch
		{
			1u => (MDCOPBEKDBP)new FMCEPFFEEGA(dataById.OHONBAIHFMB), 
			2u => new NBOKHLMCCKM(dataById.OHONBAIHFMB), 
			3u => new LFAPOPDLCEJ(dataById.OHONBAIHFMB), 
			_ => new NAAMFBABOJG(), 
		};
	}

	public MDCOPBEKDBP(IList<int> OIPNMIIEPGM)
	{
		FCBPBFMBPGL = OIPNMIIEPGM;
	}
}
