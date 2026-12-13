using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class PropertiesCalculaterTiny : PropertiesCalculater
{
	[Serializable]
	protected class PropertiesCache
	{
		public Dictionary<PropertiesId, Fix64> m_id2ValueDict = new Dictionary<PropertiesId, Fix64>(EqualityComparer.m_propertiesIdComparer);
	}

	protected PropertiesCache[] m_propertiesCacheList;

	protected override void _0024uKC()
	{
		m_propertiesCacheList = new PropertiesCache[PropertiesHelper.Instance.GroupCount];
		for (int i = 0; i < PropertiesHelper.Instance.GroupCount; i++)
		{
			m_propertiesCacheList[i] = new PropertiesCache();
		}
	}

	public override void _0024rKC()
	{
		base._0024rKC();
		PropertiesCache[] propertiesCacheList = m_propertiesCacheList;
		for (int i = 0; i < propertiesCacheList.Length; i++)
		{
			propertiesCacheList[i].m_id2ValueDict.Clear();
		}
		m_propertiesGroupDirtyMask = 0;
	}

	public override PropertiesCalculaterType _0024QKC()
	{
		return PropertiesCalculaterType.PropertiesCalculaterType_Tiny;
	}

	public override Fix64 _0024ubC(PropertiesId _1, PropertieDependency _1 = null)
	{
		ConfigDataPropertiesInfo configDataPropertiesInfo = PropertiesHelper.Instance.PropertiesInfos[(int)_1];
		if (configDataPropertiesInfo == null)
		{
			return Fix64.Zero;
		}
		if (configDataPropertiesInfo.Group == 2)
		{
			return _0024pw(configDataPropertiesInfo);
		}
		PropertiesCache propertiesCache = m_propertiesCacheList[configDataPropertiesInfo.Group];
		Fix64 value;
		if (!_0024VKC())
		{
			if (propertiesCache.m_id2ValueDict.TryGetValue(_1, out value))
			{
				return value;
			}
		}
		else if (_0024vKC(configDataPropertiesInfo.Group))
		{
			_0024wKC(configDataPropertiesInfo.Group);
		}
		else if (propertiesCache.m_id2ValueDict.TryGetValue(_1, out value))
		{
			return value;
		}
		value = _0024pw(configDataPropertiesInfo);
		propertiesCache.m_id2ValueDict.set_Item(_1, value);
		return value;
	}

	protected override void _0024wKC(int _1)
	{
		m_propertiesCacheList[_1].m_id2ValueDict.Clear();
		m_propertiesGroupDirtyMask ^= 1 << _1;
	}
}
