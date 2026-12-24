namespace VGame.Mono.RigConstraint
{
	internal struct RigIKColliderSnapshot
	{
		public RigIKColliderShape shape;

		public Vector3 boundCenter;

		public float boundRadius;

		public Vector3 worldCenter;

		public Quaternion worldRotation;

		public Quaternion invWorldRotation;

		public Vector3 segmentA;

		public Vector3 segmentB;

		public Vector3 axisDir;

		public Vector3 halfExtents;

		public float segmentLength;

		public float radiusA;

		public float radiusB;

		public float softMargin;

		public float upwardDepth;
	}
}
