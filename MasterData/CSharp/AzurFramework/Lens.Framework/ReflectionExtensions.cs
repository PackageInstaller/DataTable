using System.Reflection;

namespace Lens.Framework;

internal static class ReflectionExtensions
{
	public static void SetAccessible(this FieldInfo field, bool accessible)
	{
		if (field != null)
		{
			typeof(FieldInfo).GetProperty("IsAccessible")?.SetValue(field, accessible);
		}
	}
}
