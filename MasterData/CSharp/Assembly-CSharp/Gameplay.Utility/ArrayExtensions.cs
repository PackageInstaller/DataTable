namespace Gameplay.Utility;

public static class ArrayExtensions
{
	public static T GetValueOrDefault<T>(this T[] array, int index)
	{
		if (array == null || index < 0 || index >= array.Length)
		{
			return default;
		}
		return array[index];
	}

	public static T GetValueOrDefault<T>(this T[] array, int index, T defaultValue)
	{
		if (array == null || index < 0 || index >= array.Length)
		{
			return defaultValue;
		}
		return array[index];
	}
}
