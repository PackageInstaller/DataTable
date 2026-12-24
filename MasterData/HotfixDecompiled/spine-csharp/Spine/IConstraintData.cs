namespace Spine
{
	public interface IConstraintData : IPosedData
	{
		string Name { get; }

		IConstraint Create(Skeleton skeleton);
	}
}
