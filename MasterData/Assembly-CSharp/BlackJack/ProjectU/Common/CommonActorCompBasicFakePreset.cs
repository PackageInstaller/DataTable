using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompBasicFakePreset : CommonActorCompBasicFake, IPropertiesProvider
{
	private readonly Dictionary<PropertiesId, int> _0024yj = new Dictionary<PropertiesId, int>(EqualityComparer.m_propertiesIdComparer);

	protected IPropertiesProvider m_propertiesProvider;

	public CommonActorCompBasicFakePreset(ICommonActorCompOwner _1, int _1, Dictionary<PropertiesId, Fix64> _1)
		: base(_1, _1)
	{
		foreach (KeyValuePair<PropertiesId, Fix64> item in _1)
		{
			_0024yj.Add(item.Key, (int)(long)item.Value);
		}
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		ConfigDataLoader.Instance.GetConfigDataCommonCharPropertiesTemplate(1)?.PropertiesList.ForEach((CommonPropertyInfo commonPropertyInfo) =>
		{
			if (!_0024yj.ContainsKey(commonPropertyInfo.Id))
			{
				_0024yj.Add(commonPropertyInfo.Id, commonPropertyInfo.Value);
			}
		});
		CharacterPresetPropertiesProvider characterPresetPropertiesProvider = new CharacterPresetPropertiesProvider();
		characterPresetPropertiesProvider._0024Bbb(_0024yj);
		m_propertiesProvider = characterPresetPropertiesProvider;
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		m_owner._0024QGd()._0024VoC(this);
		m_owner._0024hfC()._0024VoC(this);
		return true;
	}

	public bool _0024enC(int _1)
	{
		return m_propertiesProvider._0024enC(_1);
	}

	public bool _0024EnC(PropertiesId _1)
	{
		return m_propertiesProvider._0024EnC(_1);
	}

	public int _0024fnC()
	{
		return m_propertiesProvider._0024fnC();
	}

	public bool _0024FnC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesProvider._0024FnC(_1, out _1);
	}

	public bool _0024gnC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesProvider._0024gnC(_1, out _1);
	}

	public bool _0024GnC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesProvider._0024GnC(_1, out _1);
	}

	public bool _0024hnC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesProvider._0024hnC(_1, out _1);
	}

	public bool _0024HnC(PropertiesId _1, out Fix64 _1)
	{
		return m_propertiesProvider._0024HnC(_1, out _1);
	}

	public void _0024inC(Action<int> _1)
	{
		m_propertiesProvider._0024inC(_1);
	}

	public void _0024InC(Action<int> _1)
	{
		m_propertiesProvider._0024InC(_1);
	}
}
