using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleTrace
{
	private SkillTrace _0024qV;

	public List<SkillTrace> SkillTraceLst = new List<SkillTrace>();

	public PropertiesCaculateTrace PropertyTrace = new PropertiesCaculateTrace();

	public void _0024ozA(int p1)
	{
		_0024qV = new SkillTrace(p1);
		SkillTraceLst.Add(_0024qV);
	}

	public FormulaTrace _0024OzA(string p1, BattleActorChar p2, BattleActorChar p3)
	{
		if (_0024qV != null)
		{
			return _0024qV._0024LzA(p1, p2, p3);
		}
		return null;
	}
}
