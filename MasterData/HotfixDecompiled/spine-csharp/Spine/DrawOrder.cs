namespace Spine
{
	public class DrawOrder
	{
		internal readonly ExposedList<Slot> setupPose;

		internal readonly ExposedList<Slot> pose;

		internal readonly ExposedList<Slot> constrainedPose;

		internal ExposedList<Slot> appliedPose;

		public ExposedList<Slot> Pose => pose;

		public ExposedList<Slot> AppliedPose => appliedPose;

		public DrawOrder(ExposedList<Slot> setupPose)
		{
			this.setupPose = setupPose;
			pose = new ExposedList<Slot>(setupPose);
			constrainedPose = new ExposedList<Slot>();
			appliedPose = pose;
		}

		public void SetupPose()
		{
			pose.EnsureSize(setupPose.Count);
			Array.Copy(setupPose.Items, 0, pose.Items, 0, setupPose.Count);
		}

		internal void Unconstrained()
		{
			appliedPose = pose;
		}

		internal void Constrained()
		{
			appliedPose = constrainedPose;
		}

		internal void ResetConstrained()
		{
			constrainedPose.EnsureSize(pose.Count);
			Array.Copy(pose.Items, 0, constrainedPose.Items, 0, pose.Count);
		}
	}
}
