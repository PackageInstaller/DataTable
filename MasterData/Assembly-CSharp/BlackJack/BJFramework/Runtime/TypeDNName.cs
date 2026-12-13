using System;

namespace BlackJack.BJFramework.Runtime;

[Serializable]
public class TypeDNName
{
	public string m_assemblyName;

	public string m_typeFullName;

	public TypeDNName(string _1)
	{
		int num = _1.IndexOf('@');
		if (num == -1)
		{
			m_assemblyName = "Assembly-CSharp";
			m_typeFullName = _1;
		}
		else
		{
			m_assemblyName = _1.Substring(0, num);
			m_typeFullName = _1.Substring(num + 1);
		}
	}

	public override string ToString()
	{
		return $"{m_assemblyName}@{m_typeFullName}";
	}
}
