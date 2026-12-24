namespace UnityEngine
{
	[Serializable]
	public struct Pose(Vector3 position, Quaternion rotation) : IEquatable<Pose>
	{
		public Vector3 position = position;

		public Quaternion rotation = rotation;

		private static readonly Pose k_Identity = new Pose(Vector3.zero, Quaternion.identity);

		public Vector3 forward => rotation * Vector3.forward;

		public Vector3 right => rotation * Vector3.right;

		public Vector3 up => rotation * Vector3.up;

		public static Pose identity => k_Identity;

		public override string ToString()
		{
			return UnityString.Format("({0}, {1})", position.ToString(), rotation.ToString());
		}

		public string ToString(string format)
		{
			return UnityString.Format("({0}, {1})", position.ToString(format), rotation.ToString(format));
		}

		public Pose GetTransformedBy(Pose lhs)
		{
			return new Pose
			{
				position = lhs.position + lhs.rotation * position,
				rotation = lhs.rotation * rotation
			};
		}

		public Pose GetTransformedBy(Transform lhs)
		{
			return new Pose
			{
				position = lhs.TransformPoint(position),
				rotation = lhs.rotation * rotation
			};
		}

		public override bool Equals(object obj)
		{
			if (!(obj is Pose))
			{
				return false;
			}
			return Equals((Pose)obj);
		}

		public bool Equals(Pose other)
		{
			return position.Equals(other.position) && rotation.Equals(other.rotation);
		}

		public override int GetHashCode()
		{
			return position.GetHashCode() ^ (rotation.GetHashCode() << 1);
		}

		public static bool operator ==(Pose a, Pose b)
		{
			return a.position == b.position && a.rotation.Equals(b.rotation);
		}

		public static bool operator !=(Pose a, Pose b)
		{
			return !(a == b);
		}
	}
}
