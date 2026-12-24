namespace VGame.FunctionView
{
	public interface IBattleTextData
	{
		PassiveSkill GetPassive(int id, int level);

		CNumericSkill GetNumeric(int id);

		CToken GetToken(ETokenType type);

		CChessNumericConf GetNumericType(EChessNumericType type);

		Numeric GetNumericFormat(ENumericId id);
	}
}
