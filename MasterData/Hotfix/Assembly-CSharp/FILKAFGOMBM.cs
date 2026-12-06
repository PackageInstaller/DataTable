using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public sealed class FILKAFGOMBM : NKHLABCOKNA
{
	private readonly GGIAAFEAFKI BKLDODGEDNN;

	[CompilerGenerated]
	private readonly HBLOAPNMMHD HFOGJPCEKLK__BackingField;

	[CompilerGenerated]
	private readonly int BKCANCDOMFG__BackingField;

	public override uint JNIJENPAJPO => BKLDODGEDNN.JNIJENPAJPO;

	public override JAJPAGIEILM GADMABPMALH => BKLDODGEDNN.GADMABPMALH;

	public override IReadOnlyList<JAJPAGIEILM> ALBEAGNEHHG => BKLDODGEDNN.ALBEAGNEHHG;

	public override uint IPLEFPBPOLB => BKLDODGEDNN.IPLEFPBPOLB;

	public override uint FJEGIIJKDDE => BKLDODGEDNN.FJEGIIJKDDE;

	public override uint ADAMADEHEIE => BKLDODGEDNN.ADAMADEHEIE;

	public override HBLOAPNMMHD JNJPFNCPPEP
	{
		[CompilerGenerated]
		get
		{
			return HFOGJPCEKLK__BackingField;
		}
	}

	public override int BCPKHBFOPCD
	{
		[CompilerGenerated]
		get
		{
			return BKCANCDOMFG__BackingField;
		}
	}

	public override MHFHHPEONLH BJLEJMHIFGA
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public override IReadOnlyList<uint> EOKPNDLIHHL
	{
		get
		{
			//IL_0001: Invalid comparison between Unknown and I4
			if ((int)/*Error near IL_0003: Stack underflow*/ > 3)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Read out of bounds.*/;
		}
	}

	public override IReadOnlyList<GCENHIFKCIF> KDBMOGBEMLH
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0003: Invalid comparison between Unknown and I4
			if ((/*Error near IL_0002: Stack underflow*/ | 3) > -1)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Read out of bounds.*/;
		}
	}

	public override IReadOnlyList<GCENHIFKCIF> BOCMLDKPOAC
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0003: Invalid comparison between Unknown and I4
			if ((/*Error near IL_0002: Stack underflow*/ | 3) > -1)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Read out of bounds.*/;
		}
	}

	public override IReadOnlyList<long> KGAPNBNMOLH => Array.Empty<long>();

	public FILKAFGOMBM(NKHLABCOKNA IMJEPJKHLDA, GGIAAFEAFKI MELACGDKKMF)
		: base(IMJEPJKHLDA)
	{
		BKLDODGEDNN = MELACGDKKMF ?? throw new ArgumentNullException("clone");
		HFOGJPCEKLK__BackingField = new HBLOAPNMMHD(MELACGDKKMF.IKFMFCNICEE);
		int num = MELACGDKKMF.GADMABPMALH.JIGJBMGEHKN.Count;
		foreach (JAJPAGIEILM item in MELACGDKKMF.ALBEAGNEHHG)
		{
			num += item.JIGJBMGEHKN.Count;
		}
		BKCANCDOMFG__BackingField = num;
	}
}
