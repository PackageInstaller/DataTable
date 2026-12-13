using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class UnionStaticActorPool : StaticActorPoolBase
{
	private readonly List<IStaticActorPool> _0024EyA = new List<IStaticActorPool>();

	public UnionStaticActorPool(IGamePlayerCharacterBase _1, IEnumerable<int> _1, int _1)
	{
		foreach (int item2 in _1)
		{
			IStaticActorPool item = _1._0024OhD(item2, _1);
			_0024EyA.Add(item);
		}
	}

	public override IEnumerable<IStaticActor> _0024Lld()
	{
		foreach (IStaticActorPool item in _0024EyA)
		{
			foreach (IStaticActor item2 in item._0024Lld())
			{
				yield return item2;
			}
		}
	}

	public override bool _0024nld(out EquipSeparatorType _1)
	{
		foreach (IStaticActorPool item in _0024EyA)
		{
			if (item._0024nld(out _1))
			{
				return true;
			}
		}
		return base._0024nld(out _1);
	}

	public override bool _0024mld(StaticActorPoolType _1)
	{
		foreach (IStaticActorPool item in _0024EyA)
		{
			if (item._0024mld(_1))
			{
				return true;
			}
		}
		return false;
	}

	public override IStaticActor _0024Mld(int _1)
	{
		foreach (IStaticActorPool item in _0024EyA)
		{
			IStaticActor staticActor = item._0024Mld(_1);
			if (staticActor != null)
			{
				return staticActor;
			}
		}
		return null;
	}
}
