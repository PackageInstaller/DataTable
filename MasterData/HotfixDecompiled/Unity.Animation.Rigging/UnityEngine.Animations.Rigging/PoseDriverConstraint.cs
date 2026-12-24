namespace UnityEngine.Animations.Rigging
{
	[DisallowMultipleComponent]
	[AddComponentMenu("Animation Rigging/Pose Driver Constraint")]
	public class PoseDriverConstraint : RigConstraint<PoseDriverConstraintJob, PoseDriverConstraintData, PoseDriverConstraintJobBinder<PoseDriverConstraintData>>
	{
		protected override void OnValidate()
		{
			base.OnValidate();
			WeightedTransformArray array = m_Data.targets;
			WeightedTransformArray.OnValidate(ref array);
			m_Data.targets = array;
		}
	}
}
