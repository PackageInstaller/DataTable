namespace UnityEngine.Animations.Rigging
{
	[HelpURL("https://docs.unity3d.com/Packages/com.unity.animation.rigging@1.4/manual/constraints/TwistCorrection.html")]
	[AddComponentMenu("Animation Rigging/Twist Correction")]
	[DisallowMultipleComponent]
	public class TwistCorrection : RigConstraint<TwistCorrectionJob, TwistCorrectionData, TwistCorrectionJobBinder<TwistCorrectionData>>
	{
		protected override void OnValidate()
		{
			base.OnValidate();
			WeightedTransformArray array = m_Data.twistNodes;
			WeightedTransformArray.OnValidate(ref array, -1f);
			m_Data.twistNodes = array;
		}
	}
}
