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

	public void _0024oV()
	{
		foreach (IPropertiesProvider basePropertiesProvider in m_basePropertiesProviderList)
		{
			m_propertiesGroupMask |= basePropertiesProvider._0024IIC();
		}
	}

	public void _0024OV()
	{
		m_propertiesGroupIdMin = int.MaxValue;
		foreach (IPropertiesProvider basePropertiesProvider in m_basePropertiesProviderList)
		{
			if (((CommonPropertiesProvider)basePropertiesProvider)._0024sbb() < m_propertiesGroupIdMin)
			{
				m_propertiesGroupIdMin = ((CommonPropertiesProvider)basePropertiesProvider)._0024sbb();
			}
		}
	}

	public bool _0024HIC(int _1)
	{
		foreach (IPropertiesProvider basePropertiesProvider in m_basePropertiesProviderList)
		{
			if (basePropertiesProvider._0024HIC(_1))
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024iIC(PropertiesId _1)
	{
		foreach (IPropertiesProvider basePropertiesProvider in m_basePropertiesProviderList)
		{
			if (basePropertiesProvider._0024iIC(_1))
			{
				return true;
			}
		}
		return false;
	}

	public int _0024IIC()
	{
		return m_propertiesGroupMask;
	}

	public int _0024pV()
	{
		return m_propertiesGroupIdMin;
	}

	public bool _0024jIC(PropertiesId _1, out Fix64 _1)
	{
		_1 = Fix64.Zero;
		bool result = false;
		foreach (IPropertiesProvider basePropertiesProvider in m_basePropertiesProviderList)
		{
			if (basePropertiesProvider._0024jIC(_1, out var _2))
			{
				result = true;
				_1 += _2;
			}
		}
		return result;
	}

	public bool _0024JIC(PropertiesId _1, out Fix64 _1)
	{
		bool flag = false;
		foreach (IPropertiesProvider basePropertiesProvider in m_basePropertiesProviderList)
		{
			if (basePropertiesProvider._0024iIC(_1))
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
				if (basePropertiesProvider2._0024jIC(_1, out var _2) && _2 < _1)
				{
					_1 = _2;
				}
			}
		}
		return flag;
	}

	public bool _0024kIC(PropertiesId _1, out Fix64 _1)
	{
		bool flag = false;
		foreach (IPropertiesProvider basePropertiesProvider in m_basePropertiesProviderList)
		{
			if (basePropertiesProvider._0024iIC(_1))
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
				if (basePropertiesProvider2._0024jIC(_1, out var _2) && _2 > _1)
				{
					_1 = _2;
				}
			}
		}
		return flag;
	}

	public bool _0024KIC(PropertiesId _1, out Fix64 _1)
	{
		throw new NotImplementedException();
	}

	public bool _0024lIC(PropertiesId _1, out Fix64 _1)
	{
		throw new NotImplementedException();
	}

	public virtual void _0024LIC(Action<int> _1)
	{
		foreach (IPropertiesProvider basePropertiesProvider in m_basePropertiesProviderList)
		{
			basePropertiesProvider._0024LIC(_1);
		}
	}

	public virtual void _0024mIC(Action<int> _1)
	{
		foreach (IPropertiesProvider basePropertiesProvider in m_basePropertiesProviderList)
		{
			basePropertiesProvider._0024mIC(_1);
		}
	}

	public override void _0024pIC()
	{
		foreach (IPropertiesProvider basePropertiesProvider in m_basePropertiesProviderList)
		{
			if (basePropertiesProvider is CommonPropertiesProvider commonPropertiesProvider)
			{
				commonPropertiesProvider._0024Sbb();
			}
			else
			{
				DebugUtility._0024Pdb("遗漏类型：" + basePropertiesProvider.GetType().Name);
			}
		}
	}

	public void _0024PV(IPropertiesProvider _1)
	{
		m_basePropertiesProviderList.Add(_1);
	}

	public void _0024qV(IPropertiesProvider _1)
	{
		m_basePropertiesProviderList.Remove(_1);
	}
}
