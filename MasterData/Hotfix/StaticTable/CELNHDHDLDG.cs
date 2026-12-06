using System.Collections.Generic;

public class CELNHDHDLDG
{
	public uint KFKDFINFEKB;

	public uint CNEGIFAKANM;

	public int[] ENJJHGOCPOL;

	public CELNHDHDLDG(IReadOnlyList<string> FJOHFBDLKDH)
	{
		KFKDFINFEKB = uint.Parse(FJOHFBDLKDH.get_Item(0));
		CNEGIFAKANM = uint.Parse(FJOHFBDLKDH.get_Item(1));
		if (FJOHFBDLKDH.Count > 3 && !string.IsNullOrEmpty(FJOHFBDLKDH.get_Item(3)))
		{
			ENJJHGOCPOL = FJOHFBDLKDH.get_Item(3).MNPKAMFPDKC(FOLNGIKNDAM.DLOCGCPIOLD);
		}
	}
}
