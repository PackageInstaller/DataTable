using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompStarCrystal : CommonActorCompBase, ICommonActorCompStarCrystal, ICommonActorComp, ICommonActorStarCrystal
{
	protected Dictionary<int, int> m_starCrystalSlot = new Dictionary<int, int>();

	protected ActorCompStarCrystalPropertiesProvider m_compStarCrystalPropertiesProvider;

	private Action _0024Jk;

	public CommonActorCompStarCrystal(ICommonActorCompOwner p1, ICommonActorStarCrystalDataContainer p2)
		: base(p1)
	{
		m_starCrystalSlot = new Dictionary<int, int>(p2._0024uSC());
		m_compStarCrystalPropertiesProvider = new ActorCompStarCrystalPropertiesProvider(p1, m_starCrystalSlot);
	}

	public override bool _0024BoC()
	{
		base._0024BoC();
		if (m_compStarCrystalPropertiesProvider != null)
		{
			m_compStarCrystalPropertiesProvider._0024BoC();
			m_owner._0024SHd()._0024upC(m_compStarCrystalPropertiesProvider);
			m_owner._0024CgC()._0024upC(m_compStarCrystalPropertiesProvider);
		}
		return true;
	}

	public Dictionary<int, int> _0024cPC()
	{
		return m_starCrystalSlot;
	}

	public int _0024CPC(int p1)
	{
		int value = 0;
		m_starCrystalSlot.TryGetValue(p1, out value);
		return value;
	}

	public int _0024dPC()
	{
		int num = 0;
		foreach (KeyValuePair<int, int> item in m_starCrystalSlot)
		{
			ConfigDataStarCrystalInfo configDataStarCrystalInfo = ConfigDataLoader.Instance.GetConfigDataStarCrystalInfo(item.Value);
			if (configDataStarCrystalInfo != null)
			{
				num += configDataStarCrystalInfo.Level;
			}
		}
		return num;
	}

	public int _0024DPC(int p1, int p2)
	{
		int value = 0;
		if (m_starCrystalSlot.TryGetValue(p1, out value))
		{
			m_starCrystalSlot.set_Item(p1, p2);
		}
		else
		{
			m_starCrystalSlot.Add(p1, p2);
		}
		if (m_compStarCrystalPropertiesProvider != null)
		{
			m_compStarCrystalPropertiesProvider._0024Aw();
		}
		_0024hV();
		return 0;
	}

	public void _0024ePC(Action p1)
	{
		_0024Jk = (Action)Delegate.Combine(_0024Jk, p1);
	}

	protected void _0024hV()
	{
		if (_0024Jk != null)
		{
			_0024Jk();
		}
	}

	public override void _0024koC()
	{
		base._0024koC();
		m_compStarCrystalPropertiesProvider._0024koC();
	}
}
