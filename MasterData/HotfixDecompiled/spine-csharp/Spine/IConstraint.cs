namespace Spine
{
	public interface IConstraint : IPosedActive, IPosed
	{
		IConstraintData IData { get; }

		bool IsSourceActive { get; }

		IConstraint Copy(Skeleton skeleton);

		void Sort(Skeleton skeleton);

		void Update(Skeleton skeleton, Physics physics);
	}
}
