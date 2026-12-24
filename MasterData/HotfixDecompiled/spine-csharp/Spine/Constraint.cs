namespace Spine
{
	public abstract class Constraint<T, D, P> : PosedActive<D, P>, IUpdate, IConstraint, IPosedActive, IPosed where T : Constraint<T, D, P> where D : ConstraintData<T, P> where P : IPose<P>
	{
		public IConstraintData IData => data;

		public virtual bool IsSourceActive => true;

		public Constraint(D data, P pose, P constrained)
			: base(data, pose, constrained)
		{
		}

		public abstract IConstraint Copy(Skeleton skeleton);

		public abstract void Sort(Skeleton skeleton);

		public abstract void Update(Skeleton skeleton, Physics physics);
	}
}
