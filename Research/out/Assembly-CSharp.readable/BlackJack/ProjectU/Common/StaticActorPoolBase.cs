using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public abstract class StaticActorPoolBase : IStaticActorPool
{
	protected List<IStaticActor> m_staticActors = new List<IStaticActor>();

	public virtual IEnumerable<IStaticActor> _0024QQd()
	{
		return m_staticActors;
	}

	public bool _0024SQd(int p1)
	{
		return _0024tQd(p1) != null;
	}

	public IStaticActor _0024tQd(int p1)
	{
		foreach (IStaticActor item in _0024QQd())
		{
			if (item._0024IJC() == p1)
			{
				return item;
			}
		}
		return null;
	}

	protected void _0024Lsb(IStaticActor p1)
	{
		if (p1 != null && !_0024SQd(p1._0024IJC()))
		{
			m_staticActors.Add(p1);
		}
	}

	public virtual bool _0024sQd(out EquipSeparatorType p1)
	{
		p1 = EquipSeparatorType.EquipSeparatorType_PeakArenaPVP;
		return false;
	}

	public abstract bool _0024rQd(StaticActorPoolType p1);

	public virtual IStaticActor _0024RQd(int p1)
	{
		return null;
	}
}
