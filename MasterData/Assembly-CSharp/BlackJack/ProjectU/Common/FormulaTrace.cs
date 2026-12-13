using System.Collections.Generic;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class FormulaTrace
{
	public Dictionary<string, Fix64> FormulaContext = new Dictionary<string, Fix64>();

	public string m_strFormulaName;

	public string m_strCastName;

	public int m_iCastID;

	public string m_strTargetName;

	public int m_iTargetID;

	public void _0024pYA(string _1, BattleActorChar _1, BattleActorChar _1)
	{
		m_strFormulaName = _1;
		m_strCastName = $"{ConfigDataUtils._0024MGb(_1._0024EI().NameStrKey)}({_1._0024AFC()})";
		m_iCastID = _1._0024AFC();
		m_strTargetName = $"{ConfigDataUtils._0024MGb(_1._0024EI().NameStrKey)}({_1._0024AFC()})";
		m_iTargetID = _1._0024AFC();
	}

	public void _0024PYA(string _1, Fix64 _1)
	{
		FormulaContext.Add(_1, _1);
	}

	public void _0024qYA(string _1, Fix64 _1)
	{
		FormulaContext.Remove(_1);
		FormulaContext.Add(_1, _1);
	}
}
