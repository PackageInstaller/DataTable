namespace Slate
{
	public interface IDynamicAnimatableRangeProvider
	{
		bool TryGetAnimatableRange(AnimatedParameter parameter, out float min, out float max);
	}
}
