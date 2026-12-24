namespace UnityEngine.Animations.Rigging
{
	public interface IPoseDriverConstraintData
	{
		Transform source { get; }

		WeightedTransformArray targets { get; }

		string targetsProperty { get; }

		bool ignoreTwist { get; }

		Vector3 twistAxis { get; }

		float radiusScale { get; }

		Quaternion[] sourceRotations { get; }

		PoseDriverTransform[] targetTransforms { get; }
	}
}
