namespace UnityEngine.Animations.Rigging
{
	public interface IBendCorrectionConstraintData
	{
		Transform source { get; }

		BendCorrectionTargetArray targets { get; }

		Vector3 boneAxis { get; }

		float maxAngle { get; }

		float bendFollow { get; }

		bool twistFollow { get; }

		string targetsProperty { get; }
	}
}
