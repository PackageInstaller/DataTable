namespace UnityEngine.Animations.Rigging
{
	[HelpURL("https://docs.unity3d.com/Packages/com.unity.animation.rigging@1.4/manual/constraints/TwoBoneIKConstraint.html")]
	[DisallowMultipleComponent]
	[AddComponentMenu("Animation Rigging/Two Bone IK Constraint")]
	public class TwoBoneIKConstraint : RigConstraint<TwoBoneIKConstraintJob, TwoBoneIKConstraintData, TwoBoneIKConstraintJobBinder<TwoBoneIKConstraintData>>
	{
		protected override void OnValidate()
		{
			base.OnValidate();
			m_Data.hintWeight = Mathf.Clamp01(m_Data.hintWeight);
			m_Data.targetPositionWeight = Mathf.Clamp01(m_Data.targetPositionWeight);
			m_Data.targetRotationWeight = Mathf.Clamp01(m_Data.targetRotationWeight);
		}
	}
}
