namespace UnityEngine.Animations.Rigging
{
	[DisallowMultipleComponent]
	[AddComponentMenu("Animation Rigging/Bend Correction Constraint")]
	public class BendCorrectionConstraint : RigConstraint<BendCorrectionConstraintJob, BendCorrectionConstraintData, BendCorrectionConstraintJobBinder<BendCorrectionConstraintData>>
	{
		protected override void OnValidate()
		{
			base.OnValidate();
			BendCorrectionTargetArray array = m_Data.targets;
			BendCorrectionTargetArray.OnValidate(ref array);
			m_Data.targets = array;
			m_Data.maxAngle = m_Data.maxAngle;
			m_Data.bendFollow = m_Data.bendFollow;
		}
	}
}
