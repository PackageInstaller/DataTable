using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class PlayerStaticActorPool : StaticActorPoolBase
{
	private readonly IGamePlayerCharacterBase _0024uZA;

	private readonly IEnumerable<int> _0024UZA;

	private readonly IEnumerable<int> _0024vZA;

	public PlayerStaticActorPool(IGamePlayerCharacterBase _1, IEnumerable<int> _1, IEnumerable<int> _1)
	{
		_0024uZA = _1;
		_0024UZA = _1;
		_0024vZA = _1;
	}

	public override IEnumerable<IStaticActor> _0024OPd()
	{
		if (_0024UZA == null && _0024vZA == null)
		{
			return _0024uZA._0024QmD();
		}
		List<IStaticActor> list = new List<IStaticActor>();
		if (_0024UZA != null)
		{
			foreach (IStaticActor item in _0024uZA._0024QmD())
			{
				if (!_0024UZA.Contains(item._0024MIC()) && !list.Contains(item))
				{
					list.Add(item);
				}
			}
		}
		if (_0024vZA != null)
		{
			foreach (IStaticActor item2 in _0024uZA._0024QmD())
			{
				if (_0024vZA.Contains(item2._0024MIC()) && !list.Contains(item2))
				{
					list.Add(item2);
				}
			}
		}
		return list;
	}

	public override bool _0024pPd(StaticActorPoolType _1)
	{
		return _1 == StaticActorPoolType.StaticActorPoolType_Player;
	}
}
