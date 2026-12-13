using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleTrace
{
	private SkillTrace _0024DV;

	public List<SkillTrace> SkillTraceLst = new List<SkillTrace>();

	public PropertiesCaculateTrace PropertyTrace = new PropertiesCaculateTrace();

	public void _0024tYA(int _1)
	{
		_0024DV = new SkillTrace(_1);
		SkillTraceLst.Add(_0024DV);
	}

	public FormulaTrace _0024TYA(string _1, BattleActorChar _1, BattleActorChar _1)
	{
		if (_0024DV != null)
		{
			return _0024DV._0024QYA(_1, _1, _1);
		}
		return null;
	}
}
