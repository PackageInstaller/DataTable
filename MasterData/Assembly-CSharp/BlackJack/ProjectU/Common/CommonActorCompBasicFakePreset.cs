using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompBasicFakePreset : CommonActorCompBasicFake, IPropertiesProvider
{
	private readonly Dictionary<PropertiesId, int> _0024Yj = new Dictionary<PropertiesId, int>(EqualityComparer.m_propertiesIdComparer);

	protected IPropertiesProvider m_propertiesProvider;

	public CommonActorCompBasicFakePreset(ICommonActorCompOwner p1, int p2, Dictionary<PropertiesId, Fix64> p3)
		: base(p1, p2)
	{
		foreach (KeyValuePair<PropertiesId, Fix64> item in p3)
		{
			_0024Yj.Add(item.Key, (int)(long)item.Value);
		}
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		ConfigDataLoader.Instance.GetConfigDataCommonCharPropertiesTemplate(1)?.PropertiesList.ForEach((CommonPropertyInfo p1) =>
		{
			if (!_0024Yj.ContainsKey(p1.Id))
			{
				_0024Yj.Add(p1.Id, p1.Value);
			}
		});
		CharacterPresetPropertiesProvider characterPresetPropertiesProvider = new CharacterPresetPropertiesProvider();
		characterPresetPropertiesProvider._0024GBb(_0024Yj);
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
