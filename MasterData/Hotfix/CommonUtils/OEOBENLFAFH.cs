using System;
using System.Reflection;

public static class OEOBENLFAFH
{
	public static global::PKMFJOPIJPH<TTarget, TValue> FIJPPBJPBFB<TTarget, TValue>(PropertyInfo OKDCDEBFPFA)
	{
		if (OKDCDEBFPFA.PropertyType != typeof(TValue))
		{
			return null;
		}
		if (OKDCDEBFPFA == null)
		{
			throw new ArgumentNullException("propertyInfo");
		}
		if (!OKDCDEBFPFA.CanRead)
		{
			throw new InvalidOperationException("属性不支持读操作。");
		}
		return (global::PKMFJOPIJPH<TTarget, TValue>)Activator.CreateInstance(typeof(global::POKPKGNINHJ<TTarget, TValue>).GetGenericTypeDefinition().MakeGenericType(OKDCDEBFPFA.DeclaringType, OKDCDEBFPFA.PropertyType), OKDCDEBFPFA);
	}
}
