using System;
using System.Runtime.CompilerServices;

public sealed class IIIDPCEPPHA
{
	[CompilerGenerated]
	private readonly ENIHJNCLDMN HEGBCGJCBHO__BackingField;

	[CompilerGenerated]
	private readonly AGFEJLFFCDI IDPLGAANBHK__BackingField;

	[CompilerGenerated]
	private readonly ELAACOMKCBN IBNENELMFFF__BackingField;

	[CompilerGenerated]
	private readonly HAJNLCPBFBL EMLLIMNDBDG__BackingField;

	[CompilerGenerated]
	private readonly long PDDNKLCAPCL__BackingField;

	public ENIHJNCLDMN OFCHBADIANN
	{
		[CompilerGenerated]
		get
		{
			return HEGBCGJCBHO__BackingField;
		}
	}

	public AGFEJLFFCDI AKJBFLJOEOP
	{
		[CompilerGenerated]
		get
		{
			return IDPLGAANBHK__BackingField;
		}
	}

	public ELAACOMKCBN BNDEJBEBNNH
	{
		[CompilerGenerated]
		get
		{
			return IBNENELMFFF__BackingField;
		}
	}

	public HAJNLCPBFBL DLKNBDMOIAN
	{
		[CompilerGenerated]
		get
		{
			return EMLLIMNDBDG__BackingField;
		}
	}

	public long ILKIDKHGBLI
	{
		[CompilerGenerated]
		get
		{
			return PDDNKLCAPCL__BackingField;
		}
	}

	public OBCCCJMHHMF BKKELNGFJMF
	{
		get
		{
			if (BNDEJBEBNNH != null)
			{
				return BNDEJBEBNNH.BKKELNGFJMF;
			}
			return OBCCCJMHHMF.None;
		}
	}

	public static IIIDPCEPPHA DGFCIHCNDKP(ELAACOMKCBN OBEPKIONOOC, long CGPDPNMJNGG)
	{
		if (OBEPKIONOOC == null || OBEPKIONOOC.BKKELNGFJMF == OBCCCJMHHMF.None || OBEPKIONOOC.ADOPHNNLEOI.Count == 0)
		{
			throw new ArgumentException("Executable decision requires a complete operation plan", "plan");
		}
		return new IIIDPCEPPHA(ENIHJNCLDMN.Executable, AGFEJLFFCDI.GBAGCEGMLIF, OBEPKIONOOC, HAJNLCPBFBL.GBAGCEGMLIF, CGPDPNMJNGG);
	}

	public static IIIDPCEPPHA PNBKEKBEALL(ELAACOMKCBN OBEPKIONOOC, HAJNLCPBFBL EPFJCDPPKCA, long CGPDPNMJNGG)
	{
		if (OBEPKIONOOC == null || EPFJCDPPKCA.HPJHGCMDJAB == ELDAAGKAHNP.None || string.IsNullOrEmpty(EPFJCDPPKCA.OCNCJAOJOKJ))
		{
			throw new ArgumentException("Confirmation decision requires plan and token");
		}
		return new IIIDPCEPPHA(ENIHJNCLDMN.NeedConfirmation, AGFEJLFFCDI.GBAGCEGMLIF, OBEPKIONOOC, EPFJCDPPKCA, CGPDPNMJNGG);
	}

	public static IIIDPCEPPHA PBEMJPCJMOD(HMHABPDEHMH CLPIBAHMDDP, ALMNMNOGBOG IJFEJPCDBKJ, long CGPDPNMJNGG)
	{
		return new IIIDPCEPPHA(ENIHJNCLDMN.Rejected, new AGFEJLFFCDI(CLPIBAHMDDP, IJFEJPCDBKJ), null, HAJNLCPBFBL.GBAGCEGMLIF, CGPDPNMJNGG);
	}

	public static IIIDPCEPPHA AEMDJNIFMFJ(long CGPDPNMJNGG)
	{
		return new IIIDPCEPPHA(ENIHJNCLDMN.NoOp, AGFEJLFFCDI.GBAGCEGMLIF, null, HAJNLCPBFBL.GBAGCEGMLIF, CGPDPNMJNGG);
	}

	private IIIDPCEPPHA(ENIHJNCLDMN PKLHLHFFCLD, AGFEJLFFCDI FEIMEFLPJGM, ELAACOMKCBN OBEPKIONOOC, HAJNLCPBFBL EPFJCDPPKCA, long PLGDGKIKHMF)
	{
		HEGBCGJCBHO__BackingField = PKLHLHFFCLD;
		IDPLGAANBHK__BackingField = FEIMEFLPJGM;
		IBNENELMFFF__BackingField = OBEPKIONOOC;
		EMLLIMNDBDG__BackingField = EPFJCDPPKCA;
		PDDNKLCAPCL__BackingField = PLGDGKIKHMF;
	}
}
