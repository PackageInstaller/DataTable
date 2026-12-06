using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

public class ABDIOCCAKBK
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ODKFNAPFBJA
	{
		public ABDIOCCAKBK specPack;

		public HOOKCBGHHLC skillData;
	}

	public static readonly ABDIOCCAKBK KCACOICILOO = new ABDIOCCAKBK();

	[CompilerGenerated]
	private BNHJPKNHGOC MLOMDIEFLOF__BackingField;

	[CompilerGenerated]
	private FBFDFGNIIIO GNIALGECFOH__BackingField;

	[CompilerGenerated]
	private INNAPENIIEA APNLIMFHGBI__BackingField;

	[CompilerGenerated]
	private PPBPPDOLGAN MEDHKCAKOBL__BackingField;

	[CompilerGenerated]
	private CBEFMOADBJF PJHJGIAIHNK__BackingField;

	public BNHJPKNHGOC ICABIMMNLLL
	{
		[CompilerGenerated]
		get
		{
			return MLOMDIEFLOF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MLOMDIEFLOF__BackingField = value;
		}
	}

	public FBFDFGNIIIO IGALNPFNMAD
	{
		[CompilerGenerated]
		get
		{
			return GNIALGECFOH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GNIALGECFOH__BackingField = value;
		}
	}

	public INNAPENIIEA MNHHCPFKNBN
	{
		[CompilerGenerated]
		get
		{
			return APNLIMFHGBI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			APNLIMFHGBI__BackingField = value;
		}
	}

	public PPBPPDOLGAN PHJCCGCOLAH
	{
		[CompilerGenerated]
		get
		{
			return MEDHKCAKOBL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MEDHKCAKOBL__BackingField = value;
		}
	}

	public CBEFMOADBJF OADHEIPKCMH
	{
		[CompilerGenerated]
		get
		{
			return PJHJGIAIHNK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PJHJGIAIHNK__BackingField = value;
		}
	}

	[CompilerGenerated]
	internal static T MNLHILKLHJG<T>(ref ODKFNAPFBJA P_0) where T : LBMGEGBDLAJ
	{
		P_0.specPack.ICABIMMNLLL = P_0.skillData.IJIKJPIEEGG;
		T result = Activator.CreateInstance<T>();
		result.LPGHBBNLIFA(P_0.skillData);
		return result;
	}

	public static ABDIOCCAKBK FEFCMDCNIAL(HOOKCBGHHLC LKALAAJENMF)
	{
		ODKFNAPFBJA oDKFNAPFBJA = default;
		oDKFNAPFBJA.skillData = LKALAAJENMF;
		switch (oDKFNAPFBJA.skillData.IJIKJPIEEGG)
		{
		case BNHJPKNHGOC.OTS14NormalCharge:
			oDKFNAPFBJA.specPack = new ABDIOCCAKBK();
			oDKFNAPFBJA.specPack.IGALNPFNMAD = MNLHILKLHJG<FBFDFGNIIIO>(ref oDKFNAPFBJA);
			return oDKFNAPFBJA.specPack;
		case BNHJPKNHGOC.OTS14Passive:
			oDKFNAPFBJA.specPack = new ABDIOCCAKBK();
			oDKFNAPFBJA.specPack.MNHHCPFKNBN = MNLHILKLHJG<INNAPENIIEA>(ref oDKFNAPFBJA);
			return oDKFNAPFBJA.specPack;
		case BNHJPKNHGOC.VolleyFire:
			oDKFNAPFBJA.specPack = new ABDIOCCAKBK();
			oDKFNAPFBJA.specPack.PHJCCGCOLAH = MNLHILKLHJG<PPBPPDOLGAN>(ref oDKFNAPFBJA);
			return oDKFNAPFBJA.specPack;
		case BNHJPKNHGOC.Ricochet:
			oDKFNAPFBJA.specPack = new ABDIOCCAKBK();
			oDKFNAPFBJA.specPack.OADHEIPKCMH = MNLHILKLHJG<CBEFMOADBJF>(ref oDKFNAPFBJA);
			return oDKFNAPFBJA.specPack;
		default:
			return KCACOICILOO;
		}
	}
}
