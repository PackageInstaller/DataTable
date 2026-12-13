using System;

namespace BlackJack.BJFramework.Runtime.Prefab;

[AttributeUsage(AttributeTargets.Field)]
public class AutoBindWithParentAttribute : AutoBindAttribute
{
	public AutoBindWithParentAttribute(string _1, InitState _1 = InitState.NotInit, bool _1 = false)
		: base(_1, _1: true, _1, _1)
	{
	}
}
