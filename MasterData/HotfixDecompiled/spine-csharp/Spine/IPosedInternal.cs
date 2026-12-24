namespace Spine
{
	internal interface IPosedInternal
	{
		bool PoseEqualsApplied { get; }

		void Unconstrained();

		void Constrained();

		void ResetConstrained();
	}
}
