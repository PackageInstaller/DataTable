using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessPveWarFog : ActionProcess
{
	public List<BattleGrid> m_visualFieldGridListOld = new List<BattleGrid>();

	public List<BattleGrid> m_warFogGridListOld = new List<BattleGrid>();

	public List<BattleGrid> m_visualFieldGridListNow = new List<BattleGrid>();

	public List<BattleGrid> m_warFogGridListNow = new List<BattleGrid>();

	public List<BattleGrid> m_warFog2VisualField = new List<BattleGrid>();

	public List<BattleGrid> m_visualField2WarFog = new List<BattleGrid>();

	public bool m_flagPveWarFog = true;

	public BattleGrid m_actorFromPos;

	public BattleGrid m_actorToPos;

	public ActionProcessPveWarFog(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_PveWarFog;
	}

	public void _0024NZA(List<BattleGrid> _1)
	{
		m_visualFieldGridListOld = _1;
	}

	public void _0024oZA(List<BattleGrid> _1)
	{
		m_visualFieldGridListNow = _1;
	}

	public void _0024OZA()
	{
		List<BattleGrid> second = m_visualFieldGridListNow.Intersect(m_visualFieldGridListOld).ToList();
		m_warFog2VisualField = m_visualFieldGridListNow.Except(second).ToList();
		m_visualField2WarFog = m_visualFieldGridListOld.Except(second).ToList();
	}

	public void _0024pZA(List<BattleGrid> _1)
	{
		m_warFogGridListOld = _1.Except(m_visualFieldGridListOld).ToList();
	}

	public void _0024PZA(List<BattleGrid> _1)
	{
		m_warFogGridListNow = _1.Except(m_visualFieldGridListNow).ToList();
	}
}
