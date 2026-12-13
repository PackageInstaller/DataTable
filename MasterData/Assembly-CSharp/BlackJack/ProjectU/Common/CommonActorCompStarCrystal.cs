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
		m_starCrystalSlot = new Dictionary<int, int>(_1._0024VRC());
		m_compStarCrystalPropertiesProvider = new ActorCompStarCrystalPropertiesProvider(_1, m_starCrystalSlot);
	}

	public override bool _0024dnC()
	{
		base._0024dnC();
		if (m_compStarCrystalPropertiesProvider != null)
		{
			m_compStarCrystalPropertiesProvider._0024dnC();
			m_owner._0024QGd()._0024VoC(m_compStarCrystalPropertiesProvider);
			m_owner._0024hfC()._0024VoC(m_compStarCrystalPropertiesProvider);
		}
		return true;
	}

	public Dictionary<int, int> _0024DOC()
	{
		return m_starCrystalSlot;
	}

	public int _0024eOC(int _1)
	{
		int value = 0;
		m_starCrystalSlot.TryGetValue(_1, out value);
		return value;
	}

	public int _0024EOC()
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

	public int _0024fOC(int _1, int _1)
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
			m_compStarCrystalPropertiesProvider._0024zV();
		}
		_0024FV();
		return 0;
	}

	public void _0024FOC(Action _1)
	{
		_0024jk = (Action)Delegate.Combine(_0024jk, _1);
	}

	protected void _0024FV()
	{
		if (_0024jk != null)
		{
			_0024jk();
		}
	}

	public override void _0024LnC()
	{
		base._0024LnC();
		m_compStarCrystalPropertiesProvider._0024LnC();
	}
}
