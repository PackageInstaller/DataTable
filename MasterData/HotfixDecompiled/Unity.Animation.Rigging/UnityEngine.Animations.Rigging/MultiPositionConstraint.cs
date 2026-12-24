namespace UnityEngine.Animations.Rigging
{
	[HelpURL("https://docs.unity3d.com/Packages/com.unity.animation.rigging@1.4/manual/constraints/MultiPositionConstraint.html")]
	[AddComponentMenu("Animation Rigging/Multi-Position Constraint")]
	[DisallowMultipleComponent]
	public class MultiPositionConstraint : RigConstraint<MultiPositionConstraintJob, MultiPositionConstraintData, MultiPositionConstraintJobBinder<MultiPositionConstraintData>>
	{
		protected override void OnValidate()
		{
			base.OnValidate();
			WeightedTransformArray array = m_Data.sourceObjects;
			WeightedTransformArray.OnValidate(ref array);
			m_Data.sourceObjects = array;
		}
	}
}
