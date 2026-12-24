namespace Animancer
{
	[AttributeUsage(AttributeTargets.All, AllowMultiple = false)]
	[Conditional("UNITY_ASSERTIONS")]
	public class AnimancerHelpUrlAttribute : HelpURLAttribute
	{
		public AnimancerHelpUrlAttribute(string url)
			: base(url)
		{
		}

		public AnimancerHelpUrlAttribute(Type type)
			: base(GetApiDocumentationUrl(type))
		{
		}

		public static string GetApiDocumentationUrl(Type type)
		{
			return GetApiDocumentationUrl("https://kybernetik.com.au/animancer/api/", type);
		}

		public static string GetApiDocumentationUrl(string prefix, Type type)
		{
			StringBuilder stringBuilder = StringBuilderPool.Instance.Acquire();
			stringBuilder.Append(prefix);
			if (!string.IsNullOrEmpty(type.Namespace))
			{
				stringBuilder.Append(type.Namespace).Append('/');
			}
			stringBuilder.Append(type.Name.Replace('`', '_'));
			return stringBuilder.ReleaseToString();
		}
	}
}
