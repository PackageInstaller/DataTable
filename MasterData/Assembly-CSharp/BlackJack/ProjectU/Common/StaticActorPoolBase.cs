using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public abstract class StaticActorPoolBase : IStaticActorPool
{
	protected List<IStaticActor> m_staticActors = new List<IStaticActor>();

	public virtual IEnumerable<IStaticActor> _0024Lld()
	{
		return m_staticActors;
	}

	public bool _0024Nld(int _1)
	{
		return _0024old(_1) != null;
	}

	public IStaticActor _0024old(int _1)
	{
		foreach (IStaticActor item in _0024Lld())
		{
			if (item._0024QeC() == _1)
			{
				return item;
			}
		}
		return null;
	}

	protected void _0024bRb(IStaticActor _1)
	{
		if (_1 != null && !_0024Nld(_1._0024QeC()))
		{
			m_staticActors.Add(_1);
		}
	}

	public virtual bool _0024nld(out EquipSeparatorType _1)
	{
		_1 = EquipSeparatorType.EquipSeparatorType_PeakArenaPVP;
		return false;
	}

	public abstract bool _0024mld(StaticActorPoolType _1);

	public virtual IStaticActor _0024Mld(int _1)
	{
		return null;
	}
}
