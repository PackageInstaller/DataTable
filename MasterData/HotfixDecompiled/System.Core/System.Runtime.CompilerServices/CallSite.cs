namespace System.Runtime.CompilerServices
{
	public class CallSite
	{
		private static volatile CacheDict<Type, Func<CallSiteBinder, CallSite>> s_siteCtors;

		internal readonly CallSiteBinder _binder;

		internal bool _match;

		public CallSiteBinder Binder => _binder;

		internal CallSite(CallSiteBinder binder)
		{
			_binder = binder;
		}

		public static CallSite Create(Type delegateType, CallSiteBinder binder)
		{
			ContractUtils.RequiresNotNull(delegateType, "delegateType");
			ContractUtils.RequiresNotNull(binder, "binder");
			if (!delegateType.IsSubclassOf(typeof(MulticastDelegate)))
			{
				throw System.Linq.Expressions.Error.TypeMustBeDerivedFromSystemDelegate();
			}
			CacheDict<Type, Func<CallSiteBinder, CallSite>> cacheDict = s_siteCtors;
			if (cacheDict == null)
			{
				cacheDict = (s_siteCtors = new CacheDict<Type, Func<CallSiteBinder, CallSite>>(100));
			}
			if (!cacheDict.TryGetValue(delegateType, out var value))
			{
				MethodInfo method = typeof(CallSite<>).MakeGenericType(delegateType).GetMethod("Create");
				if (delegateType.IsCollectible)
				{
					return (CallSite)method.Invoke(null, new object[1] { binder });
				}
				value = (Func<CallSiteBinder, CallSite>)method.CreateDelegate(typeof(Func<CallSiteBinder, CallSite>));
				cacheDict.Add(delegateType, value);
			}
			return value(binder);
		}
	}
}
