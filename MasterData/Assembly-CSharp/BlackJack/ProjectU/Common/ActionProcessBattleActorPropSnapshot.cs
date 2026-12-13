using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActionProcessBattleActorPropSnapshot : ActionProcess
{
	public class BattleActorPropSnapshot
	{
		public int m_actorId;

		public ActorSign m_actorSign;

		public List<KeyValuePair<PropertiesId, Fix64>> m_props = new List<KeyValuePair<PropertiesId, Fix64>>();

		public Fix64 _0024LZA(PropertiesId _1)
		{
			foreach (KeyValuePair<PropertiesId, Fix64> prop in m_props)
			{
				if (prop.Key == _1)
				{
					return prop.Value;
				}
			}
			return Fix64.Zero;
		}
	}

	public int m_step;

	public List<BattleActorPropSnapshot> m_actorPropSnapshots;

	public ActionProcessBattleActorPropSnapshot(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_BattleActorPropSnapshot;
	}
}
