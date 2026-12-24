namespace Animancer
{
	public static class FadeGroupExtensions
	{
		public static void SetEasing(this FadeGroup fade, Func<float, float> function)
		{
			if (fade != null)
			{
				fade.Easing = function;
			}
		}

		public static void SetEasing(this FadeGroup fade, Easing.Function function)
		{
			if (fade != null)
			{
				fade.Easing = function.GetDelegate();
			}
		}
	}
}
