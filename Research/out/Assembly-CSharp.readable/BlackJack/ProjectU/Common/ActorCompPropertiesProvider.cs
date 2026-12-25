using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorCompPropertiesProvider(ICommonActorCompOwner p1) : CommonActorCompBase(p1), IPropertiesProvider
{
	protected List<IPropertiesProvider> m_basePropertiesProviderList = new List<IPropertiesProvider>();

	protected int m_propertiesGroupMask;

	protected int m_propertiesGroupIdMin;

	public void _0024pV()
	{
		foreach (IPropertiesProvider basePropertiesProvider in m_basePropertiesProviderList)
		{
			m_propertiesGroupMask |= basePropertiesProvider._0024DoC();
		}
	}

	public void _0024PV()
	{
		m_propertiesGroupIdMin = int.MaxValue;
		foreach (IPropertiesProvider basePropertiesProvider in m_basePropertiesProviderList)
		{
			if (((CommonPropertiesProvider)basePropertiesProvider)._0024YBb() < m_propertiesGroupIdMin)
			{
				m_propertiesGroupIdMin = ((CommonPropertiesProvider)basePropertiesProvider)._0024YBb();
			}
		}
	}

	public bool _0024CoC(int p1)
	{
		foreach (IPropertiesProvider basePropertiesProvider in m_basePropertiesProviderList)
		{
			if (basePropertiesProvider._0024CoC(p1))
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024doC(PropertiesId p1)
	{
		foreach (IPropertiesProvider basePropertiesProvider in m_basePropertiesProviderList)
		{
			if (basePropertiesProvider._0024doC(p1))
			{
				return true;
			}
		}
		return false;
	}

	public int _0024DoC()
	{
		return m_propertiesGroupMask;
	}

	public int _0024qV()
	{
		return m_propertiesGroupIdMin;
	}

	public bool _0024eoC(PropertiesId p1, out Fix64 p2)
	{
		p2 = Fix64.Zero;
		bool result = false;
		foreach (IPropertiesProvider basePropertiesProvider in m_basePropertiesProviderList)
		{
			if (basePropertiesProvider._0024eoC(p1, out var p3))
			{
				result = true;
				p2 += p3;
			}
		}
		return result;
	}

	public bool _0024EoC(PropertiesId p1, out Fix64 p2)
	{
		bool flag = false;
		foreach (IPropertiesProvider basePropertiesProvider in m_basePropertiesProviderList)
		{
			if (basePropertiesProvider._0024doC(p1))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			p2 = Fix64.Zero;
		}
		else
		{
			p2 = Fix64.MaxValue;
			foreach (IPropertiesProvider basePropertiesProvider2 in m_basePropertiesProviderList)
			{
				if (basePropertiesProvider2._0024eoC(p1, out var p3) && p3 < p2)
				{
					p2 = p3;
				}
			}
		}
		return flag;
	}

	public bool _0024foC(PropertiesId p1, out Fix64 p2)
	{
		bool flag = false;
		foreach (IPropertiesProvider basePropertiesProvider in m_basePropertiesProviderList)
		{
			if (basePropertiesProvider._0024doC(p1))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			p2 = Fix64.Zero;
		}
		else
		{
			p2 = Fix64.MinValue;
			foreach (IPropertiesProvider basePropertiesProvider2 in m_basePropertiesProviderList)
			{
				if (basePropertiesProvider2._0024eoC(p1, out var p3) && p3 > p2)
				{
					p2 = p3;
				}
			}
		}
		return flag;
	}

	public bool _0024FoC(PropertiesId p1, out Fix64 p2)
	{
		throw new NotImplementedException();
	}

	public bool _0024goC(PropertiesId p1, out Fix64 p2)
	{
		throw new NotImplementedException();
	}

	public virtual void _0024GoC(Action<int> p1)
	{
		foreach (IPropertiesProvider basePropertiesProvider in m_basePropertiesProviderList)
		{
			basePropertiesProvider._0024GoC(p1);
		}
	}

	public virtual void _0024hoC(Action<int> p1)
	{
		foreach (IPropertiesProvider basePropertiesProvider in m_basePropertiesProviderList)
		{
			basePropertiesProvider._0024hoC(p1);
		}
	}

	public override void _0024koC()
	{
		foreach (IPropertiesProvider basePropertiesProvider in m_basePropertiesProviderList)
		{
			if (basePropertiesProvider is CommonPropertiesProvider commonPropertiesProvider)
			{
				commonPropertiesProvider._0024zBb();
			}
			else
			{
				DebugUtility._0024WDb("遗漏类型：" + basePropertiesProvider.GetType().Name);
			}
		}
	}

	public void _0024QV(IPropertiesProvider p1)
	{
		m_basePropertiesProviderList.Add(p1);
	}

	public void _0024rV(IPropertiesProvider p1)
	{
		m_basePropertiesProviderList.Remove(p1);
	}
}
