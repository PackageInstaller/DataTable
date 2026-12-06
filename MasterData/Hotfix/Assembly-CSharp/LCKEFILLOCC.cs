using System.Collections.Generic;
using CommonFrameWork;

public class LCKEFILLOCC : Singleton<LCKEFILLOCC>, EAMEBHHDPGF, GBGKODMIKAO, KFINOEEEPJJ
{
	private List<JPJAGOAAAGD> ENCNNGDIMKG = new List<JPJAGOAAAGD>(4);

	private List<JPJAGOAAAGD> EIKIAFPPOKN = new List<JPJAGOAAAGD>(4);

	private static object BLENLANKFOL = new object();

	public void Init(INNEPKDCCGK LBAGFFMFJLC)
	{
	}

	public void LDLOOKIHCMO(JPJAGOAAAGD OJBDKBJCOLC)
	{
		lock (BLENLANKFOL)
		{
			ENCNNGDIMKG.Add(OJBDKBJCOLC);
		}
	}

	public void Release()
	{
		lock (BLENLANKFOL)
		{
			ENCNNGDIMKG.Clear();
		}
	}

	public void Update()
	{
		lock (BLENLANKFOL)
		{
			EIKIAFPPOKN.AddRange(ENCNNGDIMKG);
			ENCNNGDIMKG.Clear();
		}
		for (int num = EIKIAFPPOKN.Count - 1; num >= 0; num--)
		{
			JPJAGOAAAGD jPJAGOAAAGD = EIKIAFPPOKN.get_Item(num);
			jPJAGOAAAGD.DGFCIHCNDKP();
			jPJAGOAAAGD.GCOIBHGFMOC();
			EIKIAFPPOKN.RemoveAt(num);
		}
	}
}
