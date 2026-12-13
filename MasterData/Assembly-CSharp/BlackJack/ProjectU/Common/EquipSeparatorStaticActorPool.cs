using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class EquipSeparatorStaticActorPool : StaticActorPoolBase
{
	private readonly IGamePlayerCompEquipSeparatorBase _0024NZA;

	private readonly IGamePlayerCharacterBase _0024oZA;

	private readonly EquipSeparatorType _0024OZA;

	private readonly List<int> _0024pZA;

	private bool _0024PZA;

	public EquipSeparatorStaticActorPool(IGamePlayerCompEquipSeparatorBase _1, IGamePlayerCharacterBase _1, EquipSeparatorType _1, IEnumerable<int> _1)
	{
		_0024NZA = _1;
		_0024oZA = _1;
		_0024OZA = _1;
		_0024pZA = new List<int>();
		if (_1 != null)
		{
			_0024pZA.AddRange(_1);
		}
	}

	public override bool _0024qPd(out EquipSeparatorType _1)
	{
		_1 = _0024OZA;
		return true;
	}

	public override bool _0024pPd(StaticActorPoolType _1)
	{
		return _1 == StaticActorPoolType.StaticActorPoolType_EquipSeparator;
	}

	public override IEnumerable<IStaticActor> _0024OPd()
	{
		if (!_0024PZA)
		{
			IEnumerable<IStaticActor> enumerable;
			if (_0024NZA._0024isD(_0024OZA))
			{
				enumerable = _0024NZA._0024IsD(_0024OZA);
			}
			else if (_0024OZA != EquipSeparatorType.EquipSeparatorType_PeakArenaPVP)
			{
				DebugUtility._0024Qdb("[ES] staticpool esEntity:{0} not initilized.", _0024OZA);
				enumerable = new List<IStaticActor>();
			}
			else
			{
				enumerable = _0024oZA._0024QmD();
			}
			foreach (IStaticActor item in enumerable)
			{
				if (_0024pZA.Contains(item._0024MIC()))
				{
					m_staticActors.Add(item);
				}
			}
			_0024PZA = true;
		}
		return m_staticActors;
	}

	public override IStaticActor _0024PPd(int _1)
	{
		IStaticActor staticActor = null;
		staticActor = ((!_0024NZA._0024isD(_0024OZA)) ? _0024oZA._0024qmD(_1) : _0024NZA._0024GsD(_0024OZA, _1));
		if (staticActor != null && _0024PZA)
		{
			IStaticActor staticActor2 = m_staticActors.Find((IStaticActor staticActor3) => staticActor3.GetCharacterId() == _1);
			if (staticActor2 != null)
			{
				m_staticActors.Remove(staticActor2);
			}
			if (_0024pZA.Contains(staticActor._0024MIC()))
			{
				m_staticActors.Add(staticActor);
			}
		}
		return staticActor;
	}
}
