internal class KPCJEAAFHHL : DELEADCNEEF
{
	public override DBCJAJJHMCP MMLBKJCAOIJ(uint FLAGOKDGNPL)
	{
		if (!uint.TryParse(LKPKEOCIFAI.FMCINKGIOOA.GetDataById(FLAGOKDGNPL).EIJHCFIFEOE, out var result))
		{
			return null;
		}
		StageSide eCPLMNIMDGH = StageSide.NAN;
		switch (result)
		{
		case 0u:
			eCPLMNIMDGH = StageSide.Player1 | StageSide.Player2 | StageSide.Player3 | StageSide.Player4;
			break;
		case 1u:
			eCPLMNIMDGH = StageSide.Player1;
			break;
		case 2u:
			eCPLMNIMDGH = StageSide.Player2;
			break;
		case 3u:
			eCPLMNIMDGH = StageSide.Player3;
			break;
		case 4u:
			eCPLMNIMDGH = StageSide.Player4;
			break;
		}
		return new OAOAHMBIMMM(eCPLMNIMDGH);
	}
}
