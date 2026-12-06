using System;
using System.Runtime.CompilerServices;

public sealed class PHJLEMOKLFM : MHENBDMLMAE
{
	[CompilerGenerated]
	private int HJALMKGAEMO__BackingField;

	[CompilerGenerated]
	private int NEAMNDIIJNI__BackingField;

	public int MMHKHFFABBP
	{
		[CompilerGenerated]
		get
		{
			return HJALMKGAEMO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HJALMKGAEMO__BackingField = value;
		}
	}

	public int KIHBECLLEMO
	{
		[CompilerGenerated]
		get
		{
			return NEAMNDIIJNI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NEAMNDIIJNI__BackingField = value;
		}
	}

	public static PHJLEMOKLFM CPHAJOBJLKL(int PNCBNJPMABF, int CJKIMHCCNEJ)
	{
		if (PNCBNJPMABF <= 0)
		{
			throw new Exception("Delta length is invalid.");
		}
		PHJLEMOKLFM pHJLEMOKLFM = global::CBJBMMNFNCJ<PHJLEMOKLFM>.BPNNBLKPKGL();
		pHJLEMOKLFM.MMHKHFFABBP = PNCBNJPMABF;
		pHJLEMOKLFM.KIHBECLLEMO = CJKIMHCCNEJ;
		return pHJLEMOKLFM;
	}

	public PHJLEMOKLFM()
	{
		MMHKHFFABBP = 0;
	}

	public void Clear()
	{
		MMHKHFFABBP = 0;
	}
}
