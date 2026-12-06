using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class JCFHFONLOLF
{
	public GBOLMMHBEND DEFNBHAHBOM;

	public List<GJFGFJBNDPM> OLDCFFCHHMK = new List<GJFGFJBNDPM>();

	[CompilerGenerated]
	private bool JDBJPIEFOOM__BackingField;

	[CompilerGenerated]
	private string BLJJNFFMCIE__BackingField = string.Empty;

	public bool OJGNKHMKCDF
	{
		[CompilerGenerated]
		get
		{
			return JDBJPIEFOOM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JDBJPIEFOOM__BackingField = value;
		}
	}

	public string ALBPDBCKKAB
	{
		[CompilerGenerated]
		get
		{
			return BLJJNFFMCIE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BLJJNFFMCIE__BackingField = value;
		}
	}

	public void GBAHFMJDMEJ(string EFAOABPGIJN)
	{
		ALBPDBCKKAB = EFAOABPGIJN;
	}

	public void ELKDEPCOLGO(bool BNHIHLCBMGB)
	{
		OJGNKHMKCDF = BNHIHLCBMGB;
	}

	public bool LLKBMEJMKIG()
	{
		if (OLDCFFCHHMK.Count <= 0)
		{
			return false;
		}
		for (int i = 0; i < OLDCFFCHHMK.Count; i++)
		{
			if (OLDCFFCHHMK.get_Item(i).NNEFJKEMBGN < OLDCFFCHHMK.get_Item(i).FAKCKFNIDBM)
			{
				return false;
			}
		}
		return true;
	}

	public int HKCFLAEJPJI()
	{
		int num = 0;
		for (int i = 0; i < OLDCFFCHHMK.Count; i++)
		{
			num += OLDCFFCHHMK.get_Item(i).NNEFJKEMBGN;
		}
		return num;
	}
}
