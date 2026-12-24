namespace Patch
{
	public readonly struct PatchStepWeight
	{
		public readonly float Base;

		public readonly float Span;

		public PatchStepWeight(float stepBase, float stepSpan)
		{
			Base = Mathf.Clamp01(stepBase);
			Span = Mathf.Clamp(stepSpan, 0f, 1f - Base);
		}
	}
}
