using System.Runtime.CompilerServices;

public class PECJFCLPNBP : HCJBDCOCNMO
{
	[CompilerGenerated]
	private short BBAMEEOIGDL__BackingField;

	[CompilerGenerated]
	private byte KHKADCNILMI__BackingField;

	[CompilerGenerated]
	private int[] KCLLDLDGODE__BackingField;

	[CompilerGenerated]
	private short DKEGDOMIEOO__BackingField;

	[CompilerGenerated]
	private bool APCEKOPEJOP__BackingField;

	public short DIOBJBBNJBL
	{
		[CompilerGenerated]
		get
		{
			return BBAMEEOIGDL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BBAMEEOIGDL__BackingField = value;
		}
	}

	public byte MGODEPNIGIM
	{
		[CompilerGenerated]
		get
		{
			return KHKADCNILMI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KHKADCNILMI__BackingField = value;
		}
	}

	public int[] FAHCDBGEAKH
	{
		[CompilerGenerated]
		get
		{
			return KCLLDLDGODE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KCLLDLDGODE__BackingField = value;
		}
	}

	public short PEMMECCHMIH
	{
		[CompilerGenerated]
		get
		{
			return DKEGDOMIEOO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DKEGDOMIEOO__BackingField = value;
		}
	}

	public bool KNBJHABFMAJ
	{
		[CompilerGenerated]
		get
		{
			return APCEKOPEJOP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			APCEKOPEJOP__BackingField = value;
		}
	}

	public PECJFCLPNBP()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public override void MHNDHHHNDFB(string[] AGPGLEMOGIM, int BELBFACBIAH)
	{
		base.MHNDHHHNDFB(AGPGLEMOGIM, BELBFACBIAH);
		DIOBJBBNJBL = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(AGPGLEMOGIM[1].BBIDCLOJABF());
		MGODEPNIGIM = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(AGPGLEMOGIM[2].BBIDCLOJABF());
		PEMMECCHMIH = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(AGPGLEMOGIM[3].BBIDCLOJABF());
		if (AGPGLEMOGIM.Length <= 4 || string.IsNullOrEmpty(AGPGLEMOGIM[4]))
		{
			return;
		}
		string[] array = AGPGLEMOGIM[4].Split(FOLNGIKNDAM.BBGAPLBKDPF);
		FAHCDBGEAKH = new int[array.Length];
		int num = 0;
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			if (int.TryParse(array2[i], out var result))
			{
				FAHCDBGEAKH[num] = result;
				num++;
			}
		}
	}
}
