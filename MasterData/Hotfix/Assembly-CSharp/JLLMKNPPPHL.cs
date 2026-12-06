using System.Collections.Generic;
using System.Globalization;

internal sealed class JLLMKNPPPHL : CEMOOMEMLMF
{
	private readonly Dictionary<string, BJGJCOHLBAE> FMLFKLHMJJK = new Dictionary<string, BJGJCOHLBAE>();

	public void EMIPHNEDBMN(ulong OOBKKGPNJOK, uint PAPNJOHELJJ, BJGJCOHLBAE JJHIEGJDPCP)
	{
		if (PAPNJOHELJJ != 0 && JJHIEGJDPCP.AFFJPPPMDLD)
		{
			FMLFKLHMJJK.set_Item(MDMDEEPPIJM(OOBKKGPNJOK, PAPNJOHELJJ), JJHIEGJDPCP);
		}
	}

	public bool KLFOPOFAHDH(ulong OOBKKGPNJOK, uint PAPNJOHELJJ, out BJGJCOHLBAE JJHIEGJDPCP)
	{
		JJHIEGJDPCP = default;
		if (PAPNJOHELJJ != 0)
		{
			return FMLFKLHMJJK.TryGetValue(MDMDEEPPIJM(OOBKKGPNJOK, PAPNJOHELJJ), out JJHIEGJDPCP);
		}
		return false;
	}

	public void NIJCKENBIHJ()
	{
		FMLFKLHMJJK.Clear();
	}

	public bool JHMKOHKHPFB(ulong OOBKKGPNJOK, uint PAPNJOHELJJ)
	{
		if (PAPNJOHELJJ != 0)
		{
			return FMLFKLHMJJK.Remove(MDMDEEPPIJM(OOBKKGPNJOK, PAPNJOHELJJ));
		}
		return false;
	}

	private static string MDMDEEPPIJM(ulong OOBKKGPNJOK, uint PAPNJOHELJJ)
	{
		return OOBKKGPNJOK.ToString(CultureInfo.InvariantCulture) + "." + PAPNJOHELJJ.ToString(CultureInfo.InvariantCulture);
	}
}
