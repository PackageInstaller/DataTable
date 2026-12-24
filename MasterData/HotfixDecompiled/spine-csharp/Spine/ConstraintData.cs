namespace Spine
{
	public abstract class ConstraintData<T, P> : PosedData<P>, IConstraintData, IPosedData where T : IConstraint where P : IPose<P>
	{
		public ConstraintData(string name, P setup)
			: base(name, setup)
		{
		}

		public abstract IConstraint Create(Skeleton skeleton);
	}
}
