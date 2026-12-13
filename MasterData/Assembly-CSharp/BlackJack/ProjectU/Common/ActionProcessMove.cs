using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessMove : ActionProcess
{
	public List<BattleGrid> m_path = new List<BattleGrid>();

	public bool m_isBack;

	public int m_moveType;

	public ActionProcessMove(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_Move;
	}

	public override string ToString()
	{
		Grid2D grid2D = Grid2D.Null;
		Grid2D grid2D2 = Grid2D.Null;
		if (m_path.Any())
		{
			grid2D = m_path.First()._0024DH();
			grid2D2 = m_path.Last()._0024DH();
		}
		return $"{base.ToString()}, start:{grid2D}, end:{grid2D2}";
	}
}
