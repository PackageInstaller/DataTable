using System;
using System.Collections.Generic;
using System.Reflection;

namespace BlackJack.BJFramework.Runtime;

public class ClassLoader
{
	private static ClassLoader m_instance;

	private Dictionary<string, Assembly> m_assembleDict = new Dictionary<string, Assembly>();

	private Dictionary<string, Type> m_typeDict = new Dictionary<string, Type>();

	public static ClassLoader Instance => m_instance;

	private ClassLoader()
	{
	}

	public static ClassLoader CreateClassLoader()
	{
		if (m_instance == null)
		{
			m_instance = new ClassLoader();
		}
		return m_instance;
	}

	public object CreateInstance(TypeDNName _1, params object[] _1)
	{
		Type type = LoadType(_1);
		if (type == null)
		{
			return null;
		}
		return Activator.CreateInstance(type, _1);
	}

	public Type LoadType(TypeDNName _1)
	{
		if (!m_typeDict.TryGetValue(_1.m_typeFullName, out var value))
		{
			Assembly value2;
			if (string.IsNullOrEmpty(_1.m_assemblyName))
			{
				value2 = m_assembleDict.get_Item("Assembly-CSharp");
			}
			else if (!m_assembleDict.TryGetValue(_1.m_assemblyName, out value2))
			{
				return null;
			}
			value = value2.GetType(_1.m_typeFullName);
			if (value == null)
			{
				Debug.LogError($"Can not find type {_1.m_typeFullName}");
				return null;
			}
			m_typeDict.set_Item(_1.m_typeFullName, value);
		}
		return value;
	}

	public void AddAssembly(Assembly _1)
	{
		m_assembleDict.set_Item(_1.GetName().Name, _1);
	}
}
