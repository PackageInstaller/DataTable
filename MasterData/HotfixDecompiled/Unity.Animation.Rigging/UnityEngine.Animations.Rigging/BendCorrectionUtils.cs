namespace UnityEngine.Animations.Rigging
{
	public static class BendCorrectionUtils
	{
		private const float k_Epsilon = 1E-06f;

		public static float ExtractBend(Quaternion rotation, Vector3 boneAxis, out Vector3 bendAxis, out float twistAngle)
		{
			Vector3 vector = Vector3.Dot(new Vector3(rotation.x, rotation.y, rotation.z), boneAxis) * boneAxis;
			float num = Mathf.Sqrt(vector.sqrMagnitude + rotation.w * rotation.w);
			Quaternion rotation2 = Quaternion.identity;
			twistAngle = 0f;
			if (num > 1E-06f)
			{
				float num2 = ((rotation.w < 0f) ? (-1f / num) : (1f / num));
				rotation2 = new Quaternion(vector.x * num2, vector.y * num2, vector.z * num2, rotation.w * num2);
				twistAngle = 2f * Mathf.Atan2(Vector3.Dot(new Vector3(rotation2.x, rotation2.y, rotation2.z), boneAxis), rotation2.w) * 57.29578f;
			}
			Quaternion quaternion = Quaternion.Inverse(rotation2) * rotation;
			if (quaternion.w < 0f)
			{
				quaternion = new Quaternion(0f - quaternion.x, 0f - quaternion.y, 0f - quaternion.z, 0f - quaternion.w);
			}
			Vector3 vector2 = new Vector3(quaternion.x, quaternion.y, quaternion.z);
			float magnitude = vector2.magnitude;
			if (magnitude < 1E-06f)
			{
				bendAxis = Vector3.zero;
				return 0f;
			}
			bendAxis = vector2 / magnitude;
			return 2f * Mathf.Atan2(magnitude, quaternion.w) * 57.29578f;
		}

		public static float SoftLimit(float angle, float maxAngle, float softRange)
		{
			float num = angle - maxAngle + softRange;
			if (num <= 0f)
			{
				return angle;
			}
			if (!(num < 2f * softRange))
			{
				return maxAngle;
			}
			return angle - num * num / (4f * softRange);
		}

		public static Vector3 PushDirection(Vector3 localPosition)
		{
			float magnitude = localPosition.magnitude;
			if (!(magnitude > 1E-06f))
			{
				return Vector3.zero;
			}
			return localPosition / magnitude;
		}

		public static Quaternion AxisAngle(Vector3 axis, float angle)
		{
			float f = 0.5f * angle * (MathF.PI / 180f);
			Vector3 vector = axis * Mathf.Sin(f);
			return new Quaternion(vector.x, vector.y, vector.z, (axis.sqrMagnitude > 0f) ? Mathf.Cos(f) : 1f);
		}
	}
}
