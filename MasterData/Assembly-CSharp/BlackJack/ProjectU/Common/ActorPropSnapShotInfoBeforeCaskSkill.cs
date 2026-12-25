using System.Collections.Generic;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorPropSnapShotInfoBeforeCaskSkill
{
	public Dictionary<int, Dictionary<CompareAttribute, Fix64>> m_actorPropDic = new Dictionary<int, Dictionary<CompareAttribute, Fix64>>();

	public void _0024oYA(int p1, CompareAttribute p2, Fix64 p3)
	{
		Dictionary<CompareAttribute, Fix64> value = null;
		if (!m_actorPropDic.TryGetValue(p1, out value))
		{
			value = new Dictionary<CompareAttribute, Fix64>();
			value.set_Item(p2, p3);
			m_actorPropDic.set_Item(p1, value);
		}
		else
		{
			value.set_Item(p2, p3);
		}
	}

	public Fix64 _0024OYA(int p1, CompareAttribute p2)
	{
		Dictionary<CompareAttribute, Fix64> value = null;
		if (!m_actorPropDic.TryGetValue(p1, out value))
		{
			return Fix64.Zero;
		}
		if (!value.TryGetValue(p2, out var value2))
		{
			return Fix64.Zero;
		}
		return value2;
	}

	public void _0024pYA()
	{
		m_actorPropDic.Clear();
	}
}
