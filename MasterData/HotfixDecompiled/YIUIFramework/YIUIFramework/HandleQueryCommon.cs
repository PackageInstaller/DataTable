namespace YIUIFramework
{
	public class HandleQueryCommon<TKey, TResult> where TResult : class
	{
		public static TResult CreateNew(TKey key)
		{
			Type typeFromHandle = typeof(TResult);
			string text = $"{typeFromHandle.Name}{key}";
			string text2 = typeFromHandle.Namespace;
			if (!string.IsNullOrEmpty(text2))
			{
				text = text2 + "." + text;
			}
			Type type = Type.GetType(text);
			if (type == null)
			{
				return Activator.CreateInstance(typeof(TResult)) as TResult;
			}
			return Activator.CreateInstance(type) as TResult;
		}
	}
}
