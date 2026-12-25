using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufUpdateTargetCollectorRange(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufBase(p1, p2, p3, p4), IActorBufChangeableRange
{
	private readonly Dictionary<ActorBufActiveCondBase, int> _0024rj = new Dictionary<ActorBufActiveCondBase, int>();

	protected override void _0024flC()
	{
		base._0024flC();
		for (int i = 0; i < m_confInfo.FuncParams.Count; i += 2)
		{
			int p = m_confInfo.FuncParams.get_Item(i);
			ConfigDataActorBufActiveCondInfo configDataActorBufActiveCondInfo = ConfigDataLoader.Instance.GetConfigDataActorBufActiveCondInfo(p);
			if (configDataActorBufActiveCondInfo != null)
			{
				ActorBufActiveCondBase key = ActorBufActiveCondFactory._0024pj(configDataActorBufActiveCondInfo);
				int value = m_confInfo.FuncParams.get_Item(i + 1);
				_0024rj.Add(key, value);
			}
		}
	}

	public int _0024SNC()
	{
		foreach (KeyValuePair<ActorBufActiveCondBase, int> item in _0024rj)
		{
			if (item.Key._0024vj(this))
			{
				return item.Value;
			}
		}
		return -1;
	}
}
