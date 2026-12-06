using System.Collections.Generic;
using System.Reflection;

[DefaultMember("Item")]
public class HDFDFFBGAEE<T1, T2, T3> : Dictionary<T1, Dictionary<T2, T3>>
{
	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public Dictionary<T2, T3> JOKJKBCBJAG(T1 JJHIEGJDPCP)
	{
		if (!ContainsKey(JJHIEGJDPCP))
		{
			Add(JJHIEGJDPCP, new Dictionary<T2, T3>());
		}
		TryGetValue(JJHIEGJDPCP, out var value);
		return value;
	}

	public bool HJIKLJHBBCE(T1 FJIEFLGFHPN, T2 LKPMNNJAEAN)
	{
		TryGetValue(FJIEFLGFHPN, out var value);
		return value?.ContainsKey(LKPMNNJAEAN) ?? false;
	}
}
