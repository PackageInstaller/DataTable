using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class SkillTrace
{
	public List<FormulaTrace> FormulaTraceLst = new List<FormulaTrace>();

	public int SkillID;

	public SkillTrace(int p1)
	{
		SkillID = p1;
	}

	public FormulaTrace _0024LzA(string p1, BattleActorChar p2, BattleActorChar p3)
	{
		FormulaTrace formulaTrace = new FormulaTrace();
		formulaTrace._0024kzA(p1, p2, p3);
		FormulaTraceLst.Add(formulaTrace);
		return formulaTrace;
	}
}
