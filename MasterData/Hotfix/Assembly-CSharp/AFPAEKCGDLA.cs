using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class AFPAEKCGDLA
{
	private HashSet<uint> AEBEHOCAGCC = new HashSet<uint>();

	[CompilerGenerated]
	private int FNDDKMCFKFH__BackingField;

	[CompilerGenerated]
	private bool LDHNHDPCBMG__BackingField;

	public int PLOJGEPEHHL
	{
		[CompilerGenerated]
		get
		{
			return FNDDKMCFKFH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FNDDKMCFKFH__BackingField = value;
		}
	}

	public bool GCMBFEMJNCI
	{
		[CompilerGenerated]
		get
		{
			return LDHNHDPCBMG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LDHNHDPCBMG__BackingField = value;
		}
	}

	public float NAEJIDJEDKH
	{
		get
		{
			if (!GCMBFEMJNCI)
			{
				return 0f;
			}
			return (float)(PLOJGEPEHHL - AEBEHOCAGCC.Count) / (float)PLOJGEPEHHL;
		}
	}

	public event Action<float> FKPEAMADKAH;

	public event Action MGLGINFNNFJ;

	public void LNKGGAMBIDN()
	{
		if (!GCMBFEMJNCI && AEBEHOCAGCC.Count > 0)
		{
			GCMBFEMJNCI = true;
			PLOJGEPEHHL = AEBEHOCAGCC.Count;
		}
	}

	public void AMBJBFEAEEN(uint JAMKKMFGNAI)
	{
		if (!GCMBFEMJNCI)
		{
			AEBEHOCAGCC.Add(JAMKKMFGNAI);
		}
	}

	public void NIJCKENBIHJ()
	{
		AEBEHOCAGCC.Clear();
		PLOJGEPEHHL = 0;
		GCMBFEMJNCI = false;
		FKPEAMADKAH = null;
		MGLGINFNNFJ = null;
	}

	public void OBFLKFBICKD(uint JAMKKMFGNAI)
	{
		if (GCMBFEMJNCI)
		{
			AEBEHOCAGCC.Remove(JAMKKMFGNAI);
			FKPEAMADKAH?.Invoke(NAEJIDJEDKH);
			if (AEBEHOCAGCC.Count == 0)
			{
				MGLGINFNNFJ?.Invoke();
				NIJCKENBIHJ();
			}
		}
	}
}
