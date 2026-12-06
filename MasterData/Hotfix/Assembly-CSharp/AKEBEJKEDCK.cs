using System.Collections.Generic;

internal sealed class AKEBEJKEDCK
{
	public readonly List<ICAOPIMILOB> DBCOMAOLBOO = new List<ICAOPIMILOB>();

	public readonly List<HMNNDEOKFCD> DIKIAIPKKEG = new List<HMNNDEOKFCD>();

	public int DAAPGHMLJMH;

	public uint PPJCEALKHLD;

	public ICAOPIMILOB GNCAJBICPKP
	{
		get
		{
			if (DBCOMAOLBOO.Count == 0)
			{
				DAAPGHMLJMH = 0;
				PPJCEALKHLD = 0u;
				return null;
			}
			if (DAAPGHMLJMH < 0 || DAAPGHMLJMH >= DBCOMAOLBOO.Count)
			{
				DAAPGHMLJMH = 0;
			}
			if (PPJCEALKHLD != 0)
			{
				for (int i = 0; i < DBCOMAOLBOO.Count; i++)
				{
					if (DBCOMAOLBOO.get_Item(i).OMPKIALFHKL == PPJCEALKHLD)
					{
						DAAPGHMLJMH = i;
						break;
					}
				}
			}
			PPJCEALKHLD = DBCOMAOLBOO.get_Item(DAAPGHMLJMH).OMPKIALFHKL;
			return DBCOMAOLBOO.get_Item(DAAPGHMLJMH);
		}
	}
}
