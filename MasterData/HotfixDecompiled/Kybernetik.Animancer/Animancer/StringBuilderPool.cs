namespace Animancer
{
	public class StringBuilderPool : ObjectPool<StringBuilder>
	{
		public static StringBuilderPool Instance = new StringBuilderPool();

		protected override StringBuilder New()
		{
			return new StringBuilder();
		}

		public override StringBuilder Acquire()
		{
			return base.Acquire();
		}

		public override void Release(StringBuilder text)
		{
			text.Length = 0;
			base.Release(text);
		}
	}
}
