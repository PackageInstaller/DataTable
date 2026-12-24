namespace UnityEngine.Animations.Rigging
{
	[HelpURL("https://docs.unity3d.com/Packages/com.unity.animation.rigging@1.4/manual/constraints/DampedTransform.html")]
	[AddComponentMenu("Animation Rigging/Damped Transform")]
	[DisallowMultipleComponent]
	public class DampedTransform : RigConstraint<DampedTransformJob, DampedTransformData, DampedTransformJobBinder<DampedTransformData>>
	{
		protected override void OnValidate()
		{
			base.OnValidate();
			m_Data.dampPosition = Mathf.Clamp01(m_Data.dampPosition);
			m_Data.dampRotation = Mathf.Clamp01(m_Data.dampRotation);
		}
	}
}
