using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class UnionStaticActorPool : StaticActorPoolBase
{
	private readonly List<IStaticActorPool> _0024Wab = new List<IStaticActorPool>();

	public UnionStaticActorPool(IGamePlayerCharacterBase p1, IEnumerable<int> p2, int p3)
	{
		foreach (int item2 in p2)
		{
			IStaticActorPool item = p1._0024GND(item2, p3);
			_0024Wab.Add(item);
		}
	}

	public override IEnumerable<IStaticActor> _0024QQd()
	{
		foreach (IStaticActorPool item in _0024Wab)
		{
			foreach (IStaticActor item2 in item._0024QQd())
			{
				yield return item2;
			}
		}
	}

	public override bool _0024sQd(out EquipSeparatorType p1)
	{
		foreach (IStaticActorPool item in _0024Wab)
		{
			if (item._0024sQd(out p1))
			{
				return true;
			}
		}
		return base._0024sQd(out p1);
	}

	public override bool _0024rQd(StaticActorPoolType p1)
	{
		foreach (IStaticActorPool item in _0024Wab)
		{
			if (item._0024rQd(p1))
			{
				return true;
			}
		}
		return false;
	}

	public override IStaticActor _0024RQd(int p1)
	{
		foreach (IStaticActorPool item in _0024Wab)
		{
			IStaticActor staticActor = item._0024RQd(p1);
			if (staticActor != null)
			{
				return staticActor;
			}
		}
		return null;
	}
}
