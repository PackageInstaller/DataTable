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

	public object CreateInstance(TypeDNName p1, params object[] p2)
	{
		Type type = LoadType(p1);
		if (type == null)
		{
			return null;
		}
		return Activator.CreateInstance(type, p2);
	}

	public Type LoadType(TypeDNName p1)
	{
		if (!m_typeDict.TryGetValue(p1.m_typeFullName, out var value))
		{
			Assembly value2;
			if (string.IsNullOrEmpty(p1.m_assemblyName))
			{
				value2 = m_assembleDict.get_Item("Assembly-CSharp");
			}
			else if (!m_assembleDict.TryGetValue(p1.m_assemblyName, out value2))
			{
				return null;
			}
			value = value2.GetType(p1.m_typeFullName);
			if (value == null)
			{
				Debug.LogError($"Can not find type {p1.m_typeFullName}");
				return null;
			}
			m_typeDict.set_Item(p1.m_typeFullName, value);
		}
		return value;
	}

	public void AddAssembly(Assembly p1)
	{
		m_assembleDict.set_Item(p1.GetName().Name, p1);
	}
}
