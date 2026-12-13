using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompStarCrystal : CommonActorCompBase, ICommonActorCompStarCrystal, ICommonActorComp, ICommonActorStarCrystal
{
	protected Dictionary<int, int> m_starCrystalSlot = new Dictionary<int, int>();

	protected ActorCompStarCrystalPropertiesProvider m_compStarCrystalPropertiesProvider;

	private Action _0024jk;

	public CommonActorCompStarCrystal(ICommonActorCompOwner _1, ICommonActorStarCrystalDataContainer _1)
		: base(_1)
	{
		m_starCrystalSlot = new Dictionary<int, int>(_1._0024YnC());
		m_compStarCrystalPropertiesProvider = new ActorCompStarCrystalPropertiesProvider(_1, m_starCrystalSlot);
	}

	public override bool _0024GIC()
	{
		base._0024GIC();
		if (m_compStarCrystalPropertiesProvider != null)
		{
			m_compStarCrystalPropertiesProvider._0024GIC();
			m_owner._0024Ocd()._0024zJC(m_compStarCrystalPropertiesProvider);
			m_owner._0024lAC()._0024zJC(m_compStarCrystalPropertiesProvider);
		}
		return true;
	}

	public Dictionary<int, int> _0024hkC()
	{
		return m_starCrystalSlot;
	}

	public int _0024HkC(int _1)
	{
		int value = 0;
		m_starCrystalSlot.TryGetValue(_1, out value);
		return value;
	}

	public int _0024ikC()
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

	public int _0024IkC(int _1, int _1)
	{
		int value = 0;
		if (m_starCrystalSlot.TryGetValue(_1, out value))
		{
			m_starCrystalSlot.set_Item(_1, _1);
		}
		else
		{
			m_starCrystalSlot.Add(_1, _1);
		}
		if (m_compStarCrystalPropertiesProvider != null)
		{
			m_compStarCrystalPropertiesProvider._0024ZV();
		}
		_0024gV();
		return 0;
	}

	public void _0024jkC(Action _1)
	{
		_0024jk = (Action)Delegate.Combine(_0024jk, _1);
	}

	protected void _0024gV()
	{
		if (_0024jk != null)
		{
			_0024jk();
		}
	}

	public override void _0024pIC()
	{
		base._0024pIC();
		m_compStarCrystalPropertiesProvider._0024pIC();
	}
}
