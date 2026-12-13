using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufUpdateTargetCollectorRange(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufBase(_1, _1, _1, _1), IActorBufChangeableRange
{
	private readonly Dictionary<ActorBufActiveCondBase, int> _0024Qj = new Dictionary<ActorBufActiveCondBase, int>();

	protected override void _0024lFC()
	{
		base._0024lFC();
		for (int i = 0; i < m_confInfo.FuncParams.Count; i += 2)
		{
			int num = m_confInfo.FuncParams.get_Item(i);
			ConfigDataActorBufActiveCondInfo configDataActorBufActiveCondInfo = ConfigDataLoader.Instance.GetConfigDataActorBufActiveCondInfo(num);
			if (configDataActorBufActiveCondInfo != null)
			{
				ActorBufActiveCondBase key = ActorBufActiveCondFactory._0024pj(configDataActorBufActiveCondInfo);
				int value = m_confInfo.FuncParams.get_Item(i + 1);
				_0024Qj.Add(key, value);
			}
		}
	}

	public int _0024XiC()
	{
		foreach (KeyValuePair<ActorBufActiveCondBase, int> item in _0024Qj)
		{
			if (item.Key._0024vj(this))
			{
				return item.Value;
			}
		}
		return -1;
	}
}
