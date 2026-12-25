using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompBasicFabao(ICommonActorCompOwner p1, int p2) : CommonActorCompBasicFake(p1, p2), IPropertiesProvider
{
	private readonly Dictionary<PropertiesId, int> _0024Xj = new Dictionary<PropertiesId, int>(EqualityComparer.m_propertiesIdComparer);

	protected IPropertiesProvider m_propertiesProvider;

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		CharacterPresetPropertiesProvider characterPresetPropertiesProvider = new CharacterPresetPropertiesProvider();
		ConfigDataLoader.Instance.GetConfigDataCommonCharPropertiesTemplate(1)?.PropertiesList.ForEach((CommonPropertyInfo p1) =>
		{
			if (!_0024Xj.ContainsKey(p1.Id))
			{
				_0024Xj.Add(p1.Id, p1.Value);
			}
		});
		characterPresetPropertiesProvider._0024GBb(_0024Xj);
		m_propertiesProvider = characterPresetPropertiesProvider;
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		m_owner._0024SHd()._0024upC(this);
		m_owner._0024CgC()._0024upC(this);
		return true;
	}

	public bool _0024CoC(int p1)
	{
		return m_propertiesProvider._0024CoC(p1);
	}

	public bool _0024doC(PropertiesId p1)
	{
		return m_propertiesProvider._0024doC(p1);
	}

	public int _0024DoC()
	{
		return m_propertiesProvider._0024DoC();
	}

	public bool _0024eoC(PropertiesId p1, out Fix64 p2)
	{
		return m_propertiesProvider._0024eoC(p1, out p2);
	}

	public bool _0024EoC(PropertiesId p1, out Fix64 p2)
	{
		return m_propertiesProvider._0024EoC(p1, out p2);
	}

	public bool _0024foC(PropertiesId p1, out Fix64 p2)
	{
		return m_propertiesProvider._0024foC(p1, out p2);
	}

	public bool _0024FoC(PropertiesId p1, out Fix64 p2)
	{
		return m_propertiesProvider._0024FoC(p1, out p2);
	}

	public bool _0024goC(PropertiesId p1, out Fix64 p2)
	{
		return m_propertiesProvider._0024goC(p1, out p2);
	}

	public void _0024GoC(Action<int> p1)
	{
		m_propertiesProvider._0024GoC(p1);
	}

	public void _0024hoC(Action<int> p1)
	{
		m_propertiesProvider._0024hoC(p1);
	}
}
