namespace Azur.Gameplay;

public static class TagStateWrapExtension
{
	public static TagStateExecutor GetExecutor(this TagState state)
	{
		return new TagStateExecutor(state);
	}

	public static TagStateExecutor<T> GetExecutor<T>(this TagState state)
	{
		return new TagStateExecutor<T>(state);
	}
}
