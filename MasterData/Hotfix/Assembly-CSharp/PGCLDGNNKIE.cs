using System.Collections.Generic;

public static class PGCLDGNNKIE
{
	public static List<AAINJJBBNDM> BIPPGFMJDIN(this AAINJJBBNDM IAODALOHIHI)
	{
		List<AAINJJBBNDM> list = new List<AAINJJBBNDM>();
		if (IAODALOHIHI == null || IAODALOHIHI.OAKHFBNLBDF == 0)
		{
			return list;
		}
		NIHGECKMCPF dataById = LKPKEOCIFAI.HOCKKHPDLDN.GetDataById(IAODALOHIHI.OAKHFBNLBDF);
		if (dataById == null)
		{
			return list;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			AAINJJBBNDM dataById2 = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(item, ignoreEmpty: true);
			if (dataById2 != null && dataById2.PAPJDGEPNMB == IAODALOHIHI.PAPJDGEPNMB)
			{
				list.Add(dataById2);
			}
		}
		return list;
	}
}
