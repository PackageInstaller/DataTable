using System;

namespace BlackJack.BJFramework.Runtime.Prefab;

[AttributeUsage(AttributeTargets.Field)]
public class AutoBindWithParentAttribute : AutoBindAttribute
{
	public AutoBindWithParentAttribute(string p1, InitState p2 = InitState.NotInit, bool p3 = false)
		: base(p1, p2: true, p2, p3)
	{
	}
}
