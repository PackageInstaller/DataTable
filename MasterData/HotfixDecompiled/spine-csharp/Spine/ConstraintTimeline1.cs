namespace Spine
{
	public abstract class ConstraintTimeline1 : CurveTimeline1, IConstraintTimeline
	{
		internal readonly int constraintIndex;

		public int ConstraintIndex => constraintIndex;

		public ConstraintTimeline1(int frameCount, int bezierCount, int constraintIndex, Property property)
			: base(frameCount, bezierCount, (ulong)(((long)property << 53) | (uint)constraintIndex))
		{
			this.constraintIndex = constraintIndex;
		}
	}
}
