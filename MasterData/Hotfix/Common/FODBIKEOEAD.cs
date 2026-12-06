using System;

public static class FODBIKEOEAD
{
	public static bool PEDLPPLLICJ(StageSide LAHPOBMHGAI, DFPALOMGKIL LJBNHLHIBMO)
	{
		return LJBNHLHIBMO switch
		{
			DFPALOMGKIL.Player1 => LAHPOBMHGAI == StageSide.Player1, 
			DFPALOMGKIL.Player2 => LAHPOBMHGAI == StageSide.Player2, 
			DFPALOMGKIL.Player3 => LAHPOBMHGAI == StageSide.Player3, 
			DFPALOMGKIL.Player4 => LAHPOBMHGAI == StageSide.Player4, 
			_ => throw new ArgumentOutOfRangeException("stageSide2", LJBNHLHIBMO, null), 
		};
	}

	public static StageSide NEKACAHONKA(DFPALOMGKIL JHFANBOIACB)
	{
		return JHFANBOIACB switch
		{
			DFPALOMGKIL.Player1 => StageSide.Player1, 
			DFPALOMGKIL.Player2 => StageSide.Player2, 
			DFPALOMGKIL.Player3 => StageSide.Player3, 
			DFPALOMGKIL.Player4 => StageSide.Player4, 
			_ => throw new ArgumentOutOfRangeException("side", JHFANBOIACB, null), 
		};
	}
}
