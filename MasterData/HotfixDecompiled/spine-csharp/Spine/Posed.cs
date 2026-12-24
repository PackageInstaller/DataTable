namespace Spine
{
	public class Posed<D, P> : IPosed, IPosedInternal where D : PosedData<P> where P : IPose<P>
	{
		internal readonly D data;

		internal readonly P pose;

		internal readonly P constrainedPose;

		internal P appliedPose;

		bool IPosedInternal.PoseEqualsApplied => (object)pose == (object)appliedPose;

		public D Data => data;

		public P Pose => pose;

		public P AppliedPose => appliedPose;

		protected Posed(D data, P pose, P constrainedPose)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data", "data cannot be null.");
			}
			this.data = data;
			this.pose = pose;
			this.constrainedPose = constrainedPose;
			appliedPose = pose;
		}

		public virtual void SetupPose()
		{
			pose.Set(data.setupPose);
		}

		void IPosedInternal.Unconstrained()
		{
			appliedPose = pose;
		}

		void IPosedInternal.Constrained()
		{
			appliedPose = constrainedPose;
		}

		void IPosedInternal.ResetConstrained()
		{
			ref P reference = ref appliedPose;
			P val = pose;
			reference.Set(val);
		}

		public override string ToString()
		{
			return data.name;
		}
	}
}
