using System;
using System.Runtime.CompilerServices;
using GF2.Data;
using GF2.FixedMath;

public struct OMDAMAAMNBL
{
	public readonly DevelopProperty MOLMKCBPIAH;

	[CompilerGenerated]
	private fix64 FODJFHMKJKP__BackingField;

	[CompilerGenerated]
	private fix64 PAOHMIJMEPF__BackingField;

	[CompilerGenerated]
	private fix64 HCAEMPOHPHD__BackingField;

	[CompilerGenerated]
	private fix64 LIKBENAEHEK__BackingField;

	private fix64 HIJAMLGJNKB;

	private Action<DevelopProperty, fix64> DKJHBEAGHAB;

	public fix64 DLKHDPHKFON
	{
		[CompilerGenerated]
		get
		{
			return FODJFHMKJKP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FODJFHMKJKP__BackingField = value;
		}
	}

	public fix64 CPBCCELOMJJ
	{
		[CompilerGenerated]
		get
		{
			return PAOHMIJMEPF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PAOHMIJMEPF__BackingField = value;
		}
	}

	public fix64 ECFJNJHLJDG
	{
		[CompilerGenerated]
		get
		{
			return HCAEMPOHPHD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HCAEMPOHPHD__BackingField = value;
		}
	}

	public fix64 OLCCKIFEKOG
	{
		[CompilerGenerated]
		get
		{
			return LIKBENAEHEK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LIKBENAEHEK__BackingField = value;
		}
	}

	public event Action<DevelopProperty, fix64> HEENGMEBCPP
	{
		add
		{
			DKJHBEAGHAB = (Action<DevelopProperty, fix64>)Delegate.Combine(DKJHBEAGHAB, value);
		}
		remove
		{
			DKJHBEAGHAB = (Action<DevelopProperty, fix64>)Delegate.Remove(DKJHBEAGHAB, value);
		}
	}

	private void KJFGMBOHNCK()
	{
		if (fix64.IBNIKKECHNI(HIJAMLGJNKB, CPBCCELOMJJ))
		{
			DKJHBEAGHAB?.Invoke(MOLMKCBPIAH, HIJAMLGJNKB);
		}
	}

	public void ONAFLJKJGBJ(fix64 JIPGGJONNPJ)
	{
		HGCKDPCMNGO();
		CPBCCELOMJJ = fix64.LIPKFHHPDOF(CPBCCELOMJJ, JIPGGJONNPJ);
		KJFGMBOHNCK();
	}

	public void FEPIFGODLBC(fix64 IMBDBDFDNLH)
	{
		HGCKDPCMNGO();
		CPBCCELOMJJ = IMBDBDFDNLH;
		KJFGMBOHNCK();
	}

	public OMDAMAAMNBL(DevelopProperty LOFOELMBDBM, fix64 FNFHKBHDLOJ, fix64 AHODKMPDNEP, fix64 HIDMHKCBMGC)
	{
		DLKHDPHKFON = FNFHKBHDLOJ;
		CPBCCELOMJJ = FNFHKBHDLOJ;
		ECFJNJHLJDG = HIDMHKCBMGC;
		OLCCKIFEKOG = AHODKMPDNEP;
		MOLMKCBPIAH = LOFOELMBDBM;
		HIJAMLGJNKB = FNFHKBHDLOJ;
		DKJHBEAGHAB = delegate
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		};
	}

	private void HGCKDPCMNGO()
	{
		HIJAMLGJNKB = CPBCCELOMJJ;
	}

	public void DPLMOCBDPDE(fix64 JIPGGJONNPJ)
	{
		HGCKDPCMNGO();
		CPBCCELOMJJ = fix64.PFGINIDOEPH(CPBCCELOMJJ, JIPGGJONNPJ);
		KJFGMBOHNCK();
	}
}
