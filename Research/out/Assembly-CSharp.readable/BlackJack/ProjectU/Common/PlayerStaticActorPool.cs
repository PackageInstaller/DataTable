using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class PlayerStaticActorPool : StaticActorPoolBase
{
	private readonly IGamePlayerCharacterBase _0024Rab;

	private readonly IEnumerable<int> _0024sab;

	private readonly IEnumerable<int> _0024Sab;

	public PlayerStaticActorPool(IGamePlayerCharacterBase p1, IEnumerable<int> p2, IEnumerable<int> p3)
	{
		_0024Rab = p1;
		_0024sab = p2;
		_0024Sab = p3;
	}

	public override IEnumerable<IStaticActor> _0024QQd()
	{
		if (_0024sab == null && _0024Sab == null)
		{
			return _0024Rab._0024SnD();
		}
		List<IStaticActor> list = new List<IStaticActor>();
		if (_0024sab != null)
		{
			foreach (IStaticActor item in _0024Rab._0024SnD())
			{
				if (!_0024sab.Contains(item._0024IJC()) && !list.Contains(item))
				{
					list.Add(item);
				}
			}
		}
		if (_0024Sab != null)
		{
			foreach (IStaticActor item2 in _0024Rab._0024SnD())
			{
				if (_0024Sab.Contains(item2._0024IJC()) && !list.Contains(item2))
				{
					list.Add(item2);
				}
			}
		}
		return list;
	}

	public override bool _0024rQd(StaticActorPoolType p1)
	{
		return p1 == StaticActorPoolType.StaticActorPoolType_Player;
	}
}
