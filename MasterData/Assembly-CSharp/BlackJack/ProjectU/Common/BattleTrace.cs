using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleTrace
{
	private SkillTrace _0024bV;

	public List<SkillTrace> SkillTraceLst = new List<SkillTrace>();

	public PropertiesCaculateTrace PropertyTrace = new PropertiesCaculateTrace();

	public void _0024sYA(int _1)
	{
		_0024bV = new SkillTrace(_1);
		SkillTraceLst.Add(_0024bV);
	}

	public FormulaTrace _0024SYA(string _1, BattleActorChar _1, BattleActorChar _1)
	{
		if (_0024bV != null)
		{
			return _0024bV._0024PYA(_1, _1, _1);
		}
		return null;
	}
}
