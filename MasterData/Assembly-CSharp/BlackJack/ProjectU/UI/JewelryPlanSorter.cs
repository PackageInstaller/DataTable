using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class JewelryPlanSorter : IComparer<JewelryPlanInfo>
{
	public int Compare(JewelryPlanInfo p1, JewelryPlanInfo p2)
	{
		return p1.m_index - p2.m_index;
	}
}
