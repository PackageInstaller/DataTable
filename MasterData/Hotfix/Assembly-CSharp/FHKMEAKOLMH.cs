using System;
using System.Collections.Generic;

public class FHKMEAKOLMH
{
	private Dictionary<Type, List<FCLKCDJPPHF>> JEKBCECGHJP = new Dictionary<Type, List<FCLKCDJPPHF>>();

	public void NDJJMMKBONO(FCLKCDJPPHF CALAGKJPPDG)
	{
		if (CALAGKJPPDG != null)
		{
			CALAGKJPPDG.GCOIBHGFMOC();
			if (!JEKBCECGHJP.TryGetValue(CALAGKJPPDG.GetType(), out var value))
			{
				value = new List<FCLKCDJPPHF>();
				JEKBCECGHJP.Add(CALAGKJPPDG.GetType(), value);
			}
			value.Add(CALAGKJPPDG);
		}
	}

	public FCLKCDJPPHF IKMNEAFHKNE(NHBONKELLDN DMLAAAJAFLL)
	{
		FCLKCDJPPHF fCLKCDJPPHF = null;
		if (JEKBCECGHJP.TryGetValue(DMLAAAJAFLL.HHAOMBCNEJN, out var value))
		{
			int num = value.Count - 1;
			if (num >= 0)
			{
				fCLKCDJPPHF = value.get_Item(num);
				value.RemoveAt(num);
			}
		}
		if (fCLKCDJPPHF == null)
		{
			fCLKCDJPPHF = DMLAAAJAFLL.HKLHANAMGJN();
		}
		return fCLKCDJPPHF;
	}
}
