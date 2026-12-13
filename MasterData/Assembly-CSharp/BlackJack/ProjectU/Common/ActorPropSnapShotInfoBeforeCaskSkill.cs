using System.Collections.Generic;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorPropSnapShotInfoBeforeCaskSkill
{
	public Dictionary<int, Dictionary<CompareAttribute, Fix64>> m_actorPropDic = new Dictionary<int, Dictionary<CompareAttribute, Fix64>>();

	public void _0024SyA(int _1, CompareAttribute _1, Fix64 _1)
	{
		Dictionary<CompareAttribute, Fix64> value = null;
		if (!m_actorPropDic.TryGetValue(_1, out value))
		{
			value = new Dictionary<CompareAttribute, Fix64>();
			value.set_Item(_1, _1);
			m_actorPropDic.set_Item(_1, value);
		}
		else
		{
			value.set_Item(_1, _1);
		}
	}

	public Fix64 _0024tyA(int _1, CompareAttribute _1)
	{
		Dictionary<CompareAttribute, Fix64> value = null;
		if (!m_actorPropDic.TryGetValue(_1, out value))
		{
			return Fix64.Zero;
		}
		if (!value.TryGetValue(_1, out var value2))
		{
			return Fix64.Zero;
		}
		return value2;
	}

	public void _0024TyA()
	{
		m_actorPropDic.Clear();
	}
}
