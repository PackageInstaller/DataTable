using System;
using System.Runtime.CompilerServices;

public class FHCDFJLIBBP : HCJBDCOCNMO
{
	[CompilerGenerated]
	private int[] MFNKBADLGAD__BackingField;

	[CompilerGenerated]
	private ulong[] ELOLBMLNHDG__BackingField;

	[CompilerGenerated]
	private uint[] DCGMMNMCPGE__BackingField;

	[CompilerGenerated]
	private bool ENPBJJOMOHG__BackingField;

	public int[] GIJJHFENFML
	{
		[CompilerGenerated]
		get
		{
			return MFNKBADLGAD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MFNKBADLGAD__BackingField = value;
		}
	}

	public ulong[] AFKHHOFGAEI
	{
		[CompilerGenerated]
		get
		{
			return ELOLBMLNHDG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ELOLBMLNHDG__BackingField = value;
		}
	}

	public uint[] IBAAMOLIOGD
	{
		[CompilerGenerated]
		get
		{
			return DCGMMNMCPGE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DCGMMNMCPGE__BackingField = value;
		}
	}

	public bool GHFNAJCOONA
	{
		[CompilerGenerated]
		get
		{
			return ENPBJJOMOHG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ENPBJJOMOHG__BackingField = value;
		}
	}

	public override void MHNDHHHNDFB(string[] AGPGLEMOGIM, int BELBFACBIAH)
	{
		base.MHNDHHHNDFB(AGPGLEMOGIM, BELBFACBIAH);
		if (string.IsNullOrEmpty(AGPGLEMOGIM[1]))
		{
			GIJJHFENFML = Array.Empty<int>();
		}
		else
		{
			string[] array = AGPGLEMOGIM[1].Split(FOLNGIKNDAM.BBGAPLBKDPF);
			GIJJHFENFML = new int[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].Length > 0)
				{
					GIJJHFENFML[i] = int.Parse(array[i]);
				}
			}
		}
		if (string.IsNullOrEmpty(AGPGLEMOGIM[2]))
		{
			AFKHHOFGAEI = Array.Empty<ulong>();
		}
		else
		{
			string[] array2 = AGPGLEMOGIM[2].Split(FOLNGIKNDAM.BBGAPLBKDPF);
			AFKHHOFGAEI = new ulong[array2.Length];
			for (int j = 0; j < array2.Length; j++)
			{
				if (array2[j].Length > 0)
				{
					AFKHHOFGAEI[j] = ulong.Parse(array2[j]);
				}
			}
		}
		if (AGPGLEMOGIM.Length > 4)
		{
			GHFNAJCOONA = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(AGPGLEMOGIM[4].BBIDCLOJABF());
		}
		else
		{
			GHFNAJCOONA = false;
		}
		if (AGPGLEMOGIM.Length > 5)
		{
			string[] array3 = AGPGLEMOGIM[5].Split(FOLNGIKNDAM.BBGAPLBKDPF);
			IBAAMOLIOGD = new uint[array3.Length];
			for (int k = 0; k < array3.Length; k++)
			{
				if (array3[k].Length > 0)
				{
					IBAAMOLIOGD[k] = uint.Parse(array3[k]);
				}
			}
		}
		else
		{
			IBAAMOLIOGD = Array.Empty<uint>();
		}
	}

	public override void GCOIBHGFMOC()
	{
		AFKHHOFGAEI = null;
		GIJJHFENFML = null;
		IBAAMOLIOGD = null;
	}

	public FHCDFJLIBBP()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
