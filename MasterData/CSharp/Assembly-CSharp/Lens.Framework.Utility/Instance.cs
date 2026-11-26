namespace Lens.Framework.Utility;

public static class Instance<T> where T : new()
{
	private static readonly T s_shared;

	public static T Shared => s_shared;

	static Instance()
	{
		s_shared = new T();
	}
}
