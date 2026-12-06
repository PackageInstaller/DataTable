using System;
using System.Reflection;

internal class POKPKGNINHJ<TTarget, TValue> : global::PKMFJOPIJPH<TTarget, TValue>
{
	private Func<TTarget, TValue> ABENPANCNIE;

	public TValue GMBACJEEACH(TTarget IEELGIJIDAL)
	{
		return ABENPANCNIE(IEELGIJIDAL);
	}

	public POKPKGNINHJ(PropertyInfo OKDCDEBFPFA)
	{
		if (OKDCDEBFPFA == null)
		{
			throw new ArgumentNullException("propertyInfo");
		}
		if (!OKDCDEBFPFA.CanRead)
		{
			throw new InvalidOperationException("属性不支持读操作。");
		}
		MethodInfo getMethod = OKDCDEBFPFA.GetGetMethod(nonPublic: true);
		ABENPANCNIE = (Func<TTarget, TValue>)Delegate.CreateDelegate(typeof(Func<TTarget, TValue>), null, getMethod);
	}
}
