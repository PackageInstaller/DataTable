using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompBasicFabao(ICommonActorCompOwner _1, int _1) : CommonActorCompBasicFake(_1, _1), IPropertiesProvider
{
	private readonly Dictionary<PropertiesId, int> _0024xj = new Dictionary<PropertiesId, int>(EqualityComparer.m_propertiesIdComparer);

	protected IPropertiesProvider m_propertiesProvider;

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		CharacterPresetPropertiesProvider characterPresetPropertiesProvider = new CharacterPresetPropertiesProvider();
		ConfigDataLoader.Instance.GetConfigDataCommonCharPropertiesTemplate(1)?.PropertiesList.ForEach((CommonPropertyInfo commonPropertyInfo) =>
		{
			if (!_0024xj.ContainsKey(commonPropertyInfo.Id))
			{
				_0024xj.Add(commonPropertyInfo.Id, commonPropertyInfo.Value);
			}
		});
		characterPresetPropertiesProvider._0024abb(_0024xj);
		m_propertiesProvider = characterPresetPropertiesProvider;
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		m_owner._0024Ocd()._0024zJC(this);
		m_owner._0024lAC()._0024zJC(this);
		return true;
	}

	public bool _0024HIC(int _1)
	{
		return m_propertiesProvider._0024HIC(_1);
	}

	public bool _0024iIC(PropertiesId _1)
	{
		return m_propertiesProvider._0024iIC(_1);
	}

	public int _0024IIC()
	{
		return m_propertiesProvider._0024IIC();
	}

	public bool _0024jIC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesProvider._0024jIC(_1, out _1);
	}

	public bool _0024JIC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesProvider._0024JIC(_1, out _1);
	}

	public bool _0024kIC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesProvider._0024kIC(_1, out _1);
	}

	public bool _0024KIC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesProvider._0024KIC(_1, out _1);
	}

	public bool _0024lIC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesProvider._0024lIC(_1, out _1);
	}

	public void _0024LIC(Action<int> _1)
	{
		m_propertiesProvider._0024LIC(_1);
	}

	public void _0024mIC(Action<int> _1)
	{
		m_propertiesProvider._0024mIC(_1);
	}
}
