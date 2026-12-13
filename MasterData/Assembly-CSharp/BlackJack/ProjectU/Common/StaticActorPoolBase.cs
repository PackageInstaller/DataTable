using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public abstract class StaticActorPoolBase : IStaticActorPool
{
	protected List<IStaticActor> m_staticActors = new List<IStaticActor>();

	public virtual IEnumerable<IStaticActor> _0024OPd()
	{
		return m_staticActors;
	}

	public bool _0024QPd(int _1)
	{
		return _0024rPd(_1) != null;
	}

	public IStaticActor _0024rPd(int _1)
	{
		foreach (IStaticActor item in _0024OPd())
		{
			if (item._0024MIC() == _1)
			{
				return item;
			}
		}
		return null;
	}

	protected void _0024eRb(IStaticActor _1)
	{
		if (_1 != null && !_0024QPd(_1._0024MIC()))
		{
			m_staticActors.Add(_1);
		}
	}

	public virtual bool _0024qPd(out EquipSeparatorType _1)
	{
		_1 = EquipSeparatorType.EquipSeparatorType_PeakArenaPVP;
		return false;
	}

	public abstract bool _0024pPd(StaticActorPoolType _1);

	public virtual IStaticActor _0024PPd(int _1)
	{
		return null;
	}
}
