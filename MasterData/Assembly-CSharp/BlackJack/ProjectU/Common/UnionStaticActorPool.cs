using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class UnionStaticActorPool : StaticActorPoolBase
{
	private readonly List<IStaticActorPool> _0024zZA = new List<IStaticActorPool>();

	public UnionStaticActorPool(IGamePlayerCharacterBase _1, IEnumerable<int> _1, int _1)
	{
		foreach (int item2 in _1)
		{
			IStaticActorPool item = _1._0024EMD(item2, _1);
			_0024zZA.Add(item);
		}
	}

	public override IEnumerable<IStaticActor> _0024OPd()
	{
		foreach (IStaticActorPool item in _0024zZA)
		{
			foreach (IStaticActor item2 in item._0024OPd())
			{
				yield return item2;
			}
		}
	}

	public override bool _0024qPd(out EquipSeparatorType _1)
	{
		foreach (IStaticActorPool item in _0024zZA)
		{
			if (item._0024qPd(out _1))
			{
				return true;
			}
		}
		return base._0024qPd(out _1);
	}

	public override bool _0024pPd(StaticActorPoolType _1)
	{
		foreach (IStaticActorPool item in _0024zZA)
		{
			if (item._0024pPd(_1))
			{
				return true;
			}
		}
		return false;
	}

	public override IStaticActor _0024PPd(int _1)
	{
		foreach (IStaticActorPool item in _0024zZA)
		{
			IStaticActor staticActor = item._0024PPd(_1);
			if (staticActor != null)
			{
				return staticActor;
			}
		}
		return null;
	}
}
