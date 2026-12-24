namespace Animancer
{
	public class DefaultFadeValueAttribute : DefaultValueAttribute
	{
		public override object Primary => AnimancerGraph.DefaultFadeDuration;

		public DefaultFadeValueAttribute()
		{
			Secondary = 0f;
		}
	}
}
