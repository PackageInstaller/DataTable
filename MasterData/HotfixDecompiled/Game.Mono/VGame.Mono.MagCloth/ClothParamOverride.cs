namespace VGame.Mono.MagCloth
{
	[Serializable]
	public struct ClothParamOverride
	{
		[Range(0f, 1f)]
		public float weight;

		public bool overrideEnabled;

		public bool enabled;

		public bool overrideBlendWeight;

		[Range(0f, 1f)]
		public float blendWeight;

		public bool overrideAnimationPoseRatio;

		[Range(0f, 1f)]
		public float animationPoseRatio;

		public bool overrideMaxDistanceScale;

		[Range(0f, 3f)]
		public float maxDistanceScale;

		public bool overrideRadius;

		[Range(0.002f, 0.1f)]
		public float radius;

		public bool overrideCollisionMode;

		public ColliderCollisionConstraint.Mode collisionMode;

		public bool overrideFriction;

		[Range(0f, 0.5f)]
		public float friction;

		public bool overrideWorldInertia;

		[Range(0f, 1f)]
		public float worldInertia;

		public bool overrideLocalInertia;

		[Range(0f, 1f)]
		public float localInertia;

		public bool overrideDamping;

		[Range(0f, 1f)]
		public float damping;

		public bool overrideWindScale;

		[Range(0f, 3f)]
		public float windScale;

		public bool overrideFollowWeight;

		[Range(0f, 1f)]
		public float followWeight;
	}
}
