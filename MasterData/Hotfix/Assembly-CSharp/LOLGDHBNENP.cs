using System;
using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Auto)]
public struct LOLGDHBNENP
{
	private readonly string FLIMFFGBMFM;

	private readonly long DMGPHGFGBAN;

	private readonly int DLOOECOBGDA;

	public bool AFFJPPPMDLD
	{
		get
		{
			if (!string.IsNullOrEmpty(FLIMFFGBMFM) && DMGPHGFGBAN >= 0)
			{
				return DLOOECOBGDA >= 0;
			}
			return false;
		}
	}

	public string MOLMKCBPIAH => FLIMFFGBMFM;

	public long ADFJIOPPCGK => DMGPHGFGBAN;

	public int LFBGOBBCKDE => DLOOECOBGDA;

	public LOLGDHBNENP(string LOFOELMBDBM, long MKEMAJFGGCH, int JKGKBGCPPDN)
	{
		if (string.IsNullOrEmpty(LOFOELMBDBM))
		{
			throw new Exception("Name is invalid.");
		}
		if (MKEMAJFGGCH < 0)
		{
			throw new Exception("Offset is invalid.");
		}
		if (JKGKBGCPPDN < 0)
		{
			throw new Exception("Length is invalid.");
		}
		FLIMFFGBMFM = LOFOELMBDBM;
		DMGPHGFGBAN = MKEMAJFGGCH;
		DLOOECOBGDA = JKGKBGCPPDN;
	}
}
