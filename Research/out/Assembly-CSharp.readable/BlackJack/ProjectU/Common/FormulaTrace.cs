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

	public void _0024kzA(string p1, BattleActorChar p2, BattleActorChar p3)
	{
		m_strFormulaName = p1;
		m_strCastName = $"{ConfigDataUtils._0024Shb(p2._0024EI().NameStrKey)}({p2._0024wgC()})";
		m_iCastID = p2._0024wgC();
		m_strTargetName = $"{ConfigDataUtils._0024Shb(p3._0024EI().NameStrKey)}({p3._0024wgC()})";
		m_iTargetID = p3._0024wgC();
	}

	public void _0024KzA(string p1, Fix64 p2)
	{
		FormulaContext.Add(p1, p2);
	}

	public void _0024lzA(string p1, Fix64 p2)
	{
		FormulaContext.Remove(p1);
		FormulaContext.Add(p1, p2);
	}
}
