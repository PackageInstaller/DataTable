using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class PlayerStaticActorPool : StaticActorPoolBase
{
	private readonly IGamePlayerCharacterBase _0024byA;

	private readonly IEnumerable<int> _0024ByA;

	private readonly IEnumerable<int> _0024cyA;

	public PlayerStaticActorPool(IGamePlayerCharacterBase _1, IEnumerable<int> _1, IEnumerable<int> _1)
	{
		_0024byA = _1;
		_0024ByA = _1;
		_0024cyA = _1;
	}

	public override IEnumerable<IStaticActor> _0024Lld()
	{
		if (_0024ByA == null && _0024cyA == null)
		{
			return _0024byA._0024AhD();
		}
		List<IStaticActor> list = new List<IStaticActor>();
		if (_0024ByA != null)
		{
			foreach (IStaticActor item in _0024byA._0024AhD())
			{
				if (!_0024ByA.Contains(item._0024QeC()) && !list.Contains(item))
				{
					list.Add(item);
				}
			}
		}
		if (_0024cyA != null)
		{
			foreach (IStaticActor item2 in _0024byA._0024AhD())
			{
				if (_0024cyA.Contains(item2._0024QeC()) && !list.Contains(item2))
				{
					list.Add(item2);
				}
			}
		}
		return list;
	}

	public override bool _0024mld(StaticActorPoolType _1)
	{
		return _1 == StaticActorPoolType.StaticActorPoolType_Player;
	}
}
