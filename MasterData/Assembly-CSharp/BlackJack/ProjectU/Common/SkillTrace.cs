using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class SkillTrace
{
	public List<FormulaTrace> FormulaTraceLst = new List<FormulaTrace>();

	public int SkillID;

	public SkillTrace(int _1)
	{
		SkillID = _1;
	}

	public FormulaTrace _0024QYA(string _1, BattleActorChar _1, BattleActorChar _1)
	{
		FormulaTrace formulaTrace = new FormulaTrace();
		formulaTrace._0024pYA(_1, _1, _1);
		FormulaTraceLst.Add(formulaTrace);
		return formulaTrace;
	}
}
