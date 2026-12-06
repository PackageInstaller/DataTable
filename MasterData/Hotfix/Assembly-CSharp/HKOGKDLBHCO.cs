using System.Runtime.CompilerServices;
using Google.Protobuf.Collections;

public sealed class HKOGKDLBHCO
{
	[CompilerGenerated]
	private readonly KKDIJOBHDDC HBHDOKFAEME__BackingField;

	[CompilerGenerated]
	private readonly FOADDLDEPIB OOBFNBGJHBL__BackingField;

	[CompilerGenerated]
	private uint KKHOHECCIEE__BackingField;

	public KKDIJOBHDDC HHCCPINIOMA
	{
		[CompilerGenerated]
		get
		{
			return HBHDOKFAEME__BackingField;
		}
	}

	public FOADDLDEPIB EOAHDAGOFCK
	{
		[CompilerGenerated]
		get
		{
			return OOBFNBGJHBL__BackingField;
		}
	}

	public uint BOFHNLKECJF
	{
		[CompilerGenerated]
		get
		{
			return KKHOHECCIEE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KKHOHECCIEE__BackingField = value;
		}
	}

	public static HKOGKDLBHCO CPHAJOBJLKL(uint GLMHFKJLMDP, AFNLIALJFKH JOOKHJEKLLD, uint GCHNBFNAPFJ, NJEDNGHNLKB HHBFCFFGAPI, RepeatedField<NJEDNGHNLKB> LGKFKGOODHI)
	{
		if (JOOKHJEKLLD == null)
		{
			return null;
		}
		FOADDLDEPIB fOADDLDEPIB = new FOADDLDEPIB(GLMHFKJLMDP, JOOKHJEKLLD);
		uint num = HHBFCFFGAPI?.LPPNHNIELOA ?? 0;
		if (num == 0)
		{
			num = GCHNBFNAPFJ;
		}
		fOADDLDEPIB.IIJJPCODFOF(num, (uint)(HHBFCFFGAPI?.PLOJGEPEHHL ?? 0), HADLAONLANB.Create, GLMHFKJLMDP);
		return new HKOGKDLBHCO(new KKDIJOBHDDC(GLMHFKJLMDP, JOOKHJEKLLD, fOADDLDEPIB, LGKFKGOODHI), fOADDLDEPIB);
	}

	private HKOGKDLBHCO(KKDIJOBHDDC JFAPFGPBLIB, FOADDLDEPIB JGGBFMLCDFH)
	{
		HBHDOKFAEME__BackingField = JFAPFGPBLIB;
		OOBFNBGJHBL__BackingField = JGGBFMLCDFH;
	}

	public void NMEADODHGHG(uint JJDBINEHHEK)
	{
		BOFHNLKECJF = JJDBINEHHEK;
	}
}
