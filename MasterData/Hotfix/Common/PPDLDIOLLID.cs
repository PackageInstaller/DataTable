internal sealed class PPDLDIOLLID : HKEDLGFAKOA
{
	public override ADBGGKDAPEN MMLBKJCAOIJ(uint PIFMPJDAIEN)
	{
		if (!uint.TryParse(LKPKEOCIFAI.LMEOOKKFJLL.GetDataById(PIFMPJDAIEN).EIJHCFIFEOE, out var result))
		{
			return null;
		}
		StageSide lNJPHPCOMNB = StageSide.NAN;
		switch (result)
		{
		case 0u:
			lNJPHPCOMNB = StageSide.Player1 | StageSide.Player2 | StageSide.Player3 | StageSide.Player4;
			break;
		case 1u:
			lNJPHPCOMNB = StageSide.Player1;
			break;
		case 2u:
			lNJPHPCOMNB = StageSide.Player2;
			break;
		case 3u:
			lNJPHPCOMNB = StageSide.Player3;
			break;
		case 4u:
			lNJPHPCOMNB = StageSide.Player4;
			break;
		}
		return new COCGMEFADDE(lNJPHPCOMNB);
	}
}
