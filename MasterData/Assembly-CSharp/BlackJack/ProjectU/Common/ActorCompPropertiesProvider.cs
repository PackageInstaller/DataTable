using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorCompPropertiesProvider(ICommonActorCompOwner _1) : CommonActorCompBase(_1), IPropertiesProvider
{
	protected List<IPropertiesProvider> m_basePropertiesProviderList = new List<IPropertiesProvider>();

	protected int m_propertiesGroupMask;

	protected int m_propertiesGroupIdMin;

	public void _0024NV()
	{
		foreach (IPropertiesProvider basePropertiesProvider in m_basePropertiesProviderList)
		{
			m_propertiesGroupMask |= basePropertiesProvider._0024fnC();
		}
	}

	public void _0024oV()
	{
		m_propertiesGroupIdMin = int.MaxValue;
		foreach (IPropertiesProvider basePropertiesProvider in m_basePropertiesProviderList)
		{
			if (((CommonPropertiesProvider)basePropertiesProvider)._0024Tbb() < m_propertiesGroupIdMin)
			{
				m_propertiesGroupIdMin = ((CommonPropertiesProvider)basePropertiesProvider)._0024Tbb();
			}
		}
	}

	public bool _0024enC(int _1)
	{
		foreach (IPropertiesProvider basePropertiesProvider in m_basePropertiesProviderList)
		{
			if (basePropertiesProvider._0024enC(_1))
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024EnC(PropertiesId _1)
	{
		foreach (IPropertiesProvider basePropertiesProvider in m_basePropertiesProviderList)
		{
			if (basePropertiesProvider._0024EnC(_1))
			{
				return true;
			}
		}
		return false;
	}

	public int _0024fnC()
	{
		return m_propertiesGroupMask;
	}

	public int _0024OV()
	{
		return m_propertiesGroupIdMin;
	}

	public bool _0024FnC(PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.Zero;
		bool result = false;
		foreach (IPropertiesProvider basePropertiesProvider in m_basePropertiesProviderList)
		{
			if (basePropertiesProvider._0024FnC(_1, out var _2))
			{
				result = true;
				_1 += _2;
			}
		}
		return result;
	}

	public bool _0024gnC(PropertiesId _1, out Fix64 _1)
	{
		bool flag = false;
		foreach (IPropertiesProvider basePropertiesProvider in m_basePropertiesProviderList)
		{
			if (basePropertiesProvider._0024EnC(_1))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			_1 = Fix64.Zero;
		}
		else
		{
			_1 = Fix64.MaxValue;
			foreach (IPropertiesProvider basePropertiesProvider2 in m_basePropertiesProviderList)
			{
				if (basePropertiesProvider2._0024FnC(_1, out var _2) && _2 < _1)
				{
					_1 = _2;
				}
			}
		}
		return flag;
	}

	public bool _0024GnC(PropertiesId _1, out Fix64 _1)
	{
		bool flag = false;
		foreach (IPropertiesProvider basePropertiesProvider in m_basePropertiesProviderList)
		{
			if (basePropertiesProvider._0024EnC(_1))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			_1 = Fix64.Zero;
		}
		else
		{
			_1 = Fix64.MinValue;
			foreach (IPropertiesProvider basePropertiesProvider2 in m_basePropertiesProviderList)
			{
				if (basePropertiesProvider2._0024FnC(_1, out var _2) && _2 > _1)
				{
					_1 = _2;
				}
			}
		}
		return flag;
	}

	public bool _0024hnC(PropertiesId _1, out Fix64 _1)
	{
		throw new NotImplementedException();
	}

	public bool _0024HnC(PropertiesId _1, out Fix64 _1)
	{
		throw new NotImplementedException();
	}

	public virtual void _0024inC(Action<int> _1)
	{
		foreach (IPropertiesProvider basePropertiesProvider in m_basePropertiesProviderList)
		{
			basePropertiesProvider._0024inC(_1);
		}
	}

	public virtual void _0024InC(Action<int> _1)
	{
		foreach (IPropertiesProvider basePropertiesProvider in m_basePropertiesProviderList)
		{
			basePropertiesProvider._0024InC(_1);
		}
	}

	public override void _0024LnC()
	{
		foreach (IPropertiesProvider basePropertiesProvider in m_basePropertiesProviderList)
		{
			if (basePropertiesProvider is CommonPropertiesProvider commonPropertiesProvider)
			{
				commonPropertiesProvider._0024ubb();
			}
			else
			{
				DebugUtility._0024rdb("遗漏类型：" + basePropertiesProvider.GetType().Name);
			}
		}
	}

	public void _0024pV(IPropertiesProvider _1)
	{
		m_basePropertiesProviderList.Add(_1);
	}

	public void _0024PV(IPropertiesProvider _1)
	{
		m_basePropertiesProviderList.Remove(_1);
	}
}
