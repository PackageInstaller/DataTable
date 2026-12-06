using UnityEngine;

public struct LMCGCNEBIEH
{
	public int OGCDMPENHOI;

	public Vector3 MAFGBGEHLBJ;

	public bool NMNMANOJHAG;

	public int ALEJALNOCKF;

	public FNMHMPMFIAE CBLHHMLLKCE;

	public bool NLFHNHPEALH;

	public LMCGCNEBIEH(string DCAPJGFNDFA, bool ODKFHPHOPCH = false, bool OJHDNPCFBLE = false)
	{
		this = default;
		string[] array = DCAPJGFNDFA.Split(FOLNGIKNDAM.JCPGMGCIBNJ);
		if (!int.TryParse(array[0], out OGCDMPENHOI))
		{
			NKPCJIMOOLG.HCACLDKOOCC("无法解析的出生点数据 " + DCAPJGFNDFA);
			OGCDMPENHOI = 0;
		}
		string text = array[1];
		if (text.DMILCPDEDKK("(") && text.DIANHIPDKNF(")"))
		{
			text = text.Substring(1, text.Length - 2);
		}
		string[] array2 = text.Split(FOLNGIKNDAM.DLOCGCPIOLD);
		MAFGBGEHLBJ = new Vector3(float.Parse(array2[0]), float.Parse(array2[1]), float.Parse(array2[2]));
		CBLHHMLLKCE = FNMHMPMFIAE.Normal;
		NMNMANOJHAG = false;
		ALEJALNOCKF = 0;
		if (ODKFHPHOPCH)
		{
			if (array.Length >= 3 && array[2].Length > 0 && array[2] != "")
			{
				int result2;
				if (bool.TryParse(array[2], out var result))
				{
					NMNMANOJHAG = result;
					ALEJALNOCKF = 1;
				}
				else if (int.TryParse(array[2], out result2) && result2 > 0)
				{
					NMNMANOJHAG = true;
					ALEJALNOCKF = result2;
				}
			}
		}
		else
		{
			NMNMANOJHAG = OJHDNPCFBLE;
		}
		if (array.Length >= 4)
		{
			bool.TryParse(array[3], out NLFHNHPEALH);
		}
	}

	public LMCGCNEBIEH(uint DCAPJGFNDFA)
	{
		this = default;
		OGCDMPENHOI = (int)DCAPJGFNDFA;
		MAFGBGEHLBJ = Vector3.zero;
		CBLHHMLLKCE = FNMHMPMFIAE.Normal;
		NMNMANOJHAG = false;
		ALEJALNOCKF = 0;
	}
}
