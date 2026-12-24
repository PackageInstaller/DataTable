namespace UnityEngine.Animations.Rigging
{
	public struct PoseDriverSolver : IDisposable
	{
		private struct Delta
		{
			public Vector3 position;

			public Vector3 rotation;

			public Vector3 scale;
		}

		public const int k_MaxPoses = 8;

		private const float k_Regularization = 0.0001f;

		private const float k_Epsilon = 1E-06f;

		private const float k_MinScaleRatio = 0.0001f;

		private int m_PoseCount;

		private int m_TargetCount;

		private float m_InvSigma;

		private bool m_IgnoreTwist;

		private Vector3 m_TwistAxis;

		private Quaternion m_InverseRest;

		private NativeArray<Quaternion> m_Features;

		private NativeArray<float> m_Matrix;

		private NativeArray<Delta> m_Deltas;

		private NativeArray<PoseDriverTransform> m_Rest;

		private NativeArray<float> m_Scratch;

		public bool isCreated => m_Features.IsCreated;

		public int poseCount => m_PoseCount;

		public static bool TryCreate(Quaternion[] sourceRotations, PoseDriverTransform[] targetTransforms, int targetCount, bool ignoreTwist, Vector3 twistAxis, float radiusScale, Allocator allocator, out PoseDriverSolver solver, out string error)
		{
			solver = default;
			error = null;
			int num = sourceRotations?.Length ?? 0;
			int num2 = num - 1;
			if (num2 < 1)
			{
				error = "At least one pose besides the rest pose is required.";
				return false;
			}
			if (num2 > 8)
			{
				error = $"The number of poses exceeds the maximum of {8}.";
				return false;
			}
			if (targetCount < 1 || targetTransforms == null || targetTransforms.Length != num * targetCount)
			{
				error = "The target transforms do not match the number of poses and targets.";
				return false;
			}
			if (twistAxis.sqrMagnitude < 1E-06f)
			{
				ignoreTwist = false;
			}
			else
			{
				twistAxis.Normalize();
			}
			radiusScale = ((radiusScale > 0f) ? Mathf.Clamp(radiusScale, 0.25f, 4f) : 1f);
			Quaternion[] array = new Quaternion[num];
			Quaternion inverseRest = Quaternion.Inverse(sourceRotations[0]);
			array[0] = Quaternion.identity;
			for (int i = 1; i < num; i++)
			{
				array[i] = GetFeature(inverseRest, sourceRotations[i], ignoreTwist, twistAxis);
			}
			double num3 = 0.0;
			int num4 = 0;
			for (int j = 0; j < num; j++)
			{
				for (int k = j + 1; k < num; k++)
				{
					num3 += (double)Angle(array[j], array[k]);
					num4++;
				}
			}
			float num5 = (float)(num3 / (double)num4);
			if (num5 < 0.0001f)
			{
				error = "All poses are identical to the rest pose.";
				return false;
			}
			float num6 = 1f / (num5 * radiusScale);
			double[] array2 = new double[num * num];
			for (int l = 0; l < num; l++)
			{
				for (int m = 0; m < num; m++)
				{
					double num7 = (double)Angle(array[l], array[m]) * (double)num6;
					array2[l * num + m] = Math.Exp((0.0 - num7) * num7) + ((l == m) ? 9.999999747378752E-05 : 0.0);
				}
			}
			if (!TryInvert(array2, num, out var inverse))
			{
				error = "The poses are too close to each other to be solved.";
				return false;
			}
			solver.m_PoseCount = num2;
			solver.m_TargetCount = targetCount;
			solver.m_InvSigma = num6;
			solver.m_IgnoreTwist = ignoreTwist;
			solver.m_TwistAxis = twistAxis;
			solver.m_InverseRest = inverseRest;
			solver.m_Features = new NativeArray<Quaternion>(array, allocator);
			solver.m_Matrix = new NativeArray<float>(num2 * num, allocator, NativeArrayOptions.UninitializedMemory);
			solver.m_Deltas = new NativeArray<Delta>(num2 * targetCount, allocator, NativeArrayOptions.UninitializedMemory);
			solver.m_Rest = new NativeArray<PoseDriverTransform>(targetCount, allocator, NativeArrayOptions.UninitializedMemory);
			solver.m_Scratch = new NativeArray<float>(num + num2, allocator);
			for (int n = 0; n < targetCount; n++)
			{
				solver.m_Rest[n] = targetTransforms[n];
			}
			for (int num8 = 0; num8 < num2; num8++)
			{
				for (int num9 = 0; num9 < num; num9++)
				{
					solver.m_Matrix[num8 * num + num9] = (float)inverse[(num8 + 1) * num + num9];
				}
			}
			for (int num10 = 0; num10 < num2; num10++)
			{
				for (int num11 = 0; num11 < targetCount; num11++)
				{
					PoseDriverTransform poseDriverTransform = targetTransforms[num11];
					PoseDriverTransform poseDriverTransform2 = targetTransforms[(num10 + 1) * targetCount + num11];
					solver.m_Deltas[num10 * targetCount + num11] = new Delta
					{
						position = poseDriverTransform2.position - poseDriverTransform.position,
						rotation = RotationToVector(poseDriverTransform2.rotation * Quaternion.Inverse(poseDriverTransform.rotation)),
						scale = new Vector3(LogRatio(poseDriverTransform2.scale.x, poseDriverTransform.scale.x), LogRatio(poseDriverTransform2.scale.y, poseDriverTransform.scale.y), LogRatio(poseDriverTransform2.scale.z, poseDriverTransform.scale.z))
					};
				}
			}
			return true;
		}

		public void Dispose()
		{
			if (m_Features.IsCreated)
			{
				m_Features.Dispose();
			}
			if (m_Matrix.IsCreated)
			{
				m_Matrix.Dispose();
			}
			if (m_Deltas.IsCreated)
			{
				m_Deltas.Dispose();
			}
			if (m_Rest.IsCreated)
			{
				m_Rest.Dispose();
			}
			if (m_Scratch.IsCreated)
			{
				m_Scratch.Dispose();
			}
		}

		public void Evaluate(Quaternion sourceLocalRotation)
		{
			Quaternion feature = GetFeature(m_InverseRest, sourceLocalRotation, m_IgnoreTwist, m_TwistAxis);
			int num = m_PoseCount + 1;
			for (int i = 0; i < num; i++)
			{
				float num2 = Angle(feature, m_Features[i]) * m_InvSigma;
				m_Scratch[i] = Mathf.Exp((0f - num2) * num2);
			}
			float num3 = 0f;
			for (int j = 0; j < m_PoseCount; j++)
			{
				float num4 = 0f;
				int num5 = j * num;
				for (int k = 0; k < num; k++)
				{
					num4 += m_Matrix[num5 + k] * m_Scratch[k];
				}
				num4 = Mathf.Max(num4, 0f);
				m_Scratch[num + j] = num4;
				num3 += num4;
			}
			if (num3 > 1f)
			{
				float num6 = 1f / num3;
				for (int l = 0; l < m_PoseCount; l++)
				{
					m_Scratch[num + l] *= num6;
				}
			}
		}

		public float GetPoseWeight(int pose)
		{
			return m_Scratch[m_PoseCount + 1 + pose];
		}

		public void Apply(int target, float influence, out Vector3 position, out Quaternion rotation, out Vector3 scale)
		{
			PoseDriverTransform poseDriverTransform = m_Rest[target];
			int num = m_PoseCount + 1;
			Vector3 vector = default;
			Vector3 vector2 = default;
			Vector3 vector3 = default;
			for (int i = 0; i < m_PoseCount; i++)
			{
				float num2 = m_Scratch[num + i];
				if (!(num2 <= 0f))
				{
					Delta delta = m_Deltas[i * m_TargetCount + target];
					vector += delta.position * num2;
					vector2 += delta.rotation * num2;
					vector3 += delta.scale * num2;
				}
			}
			position = poseDriverTransform.position + vector * influence;
			rotation = VectorToRotation(vector2 * influence) * poseDriverTransform.rotation;
			scale = new Vector3(poseDriverTransform.scale.x * Mathf.Exp(vector3.x * influence), poseDriverTransform.scale.y * Mathf.Exp(vector3.y * influence), poseDriverTransform.scale.z * Mathf.Exp(vector3.z * influence));
		}

		public static Quaternion GetFeature(Quaternion inverseRest, Quaternion rotation, bool ignoreTwist, Vector3 twistAxis)
		{
			Quaternion quaternion = inverseRest * rotation;
			if (!ignoreTwist)
			{
				return quaternion;
			}
			return RemoveTwist(quaternion, twistAxis);
		}

		public static float Angle(Quaternion a, Quaternion b)
		{
			Quaternion quaternion = new Quaternion(0f - a.x, 0f - a.y, 0f - a.z, a.w) * b;
			float y = Mathf.Sqrt(quaternion.x * quaternion.x + quaternion.y * quaternion.y + quaternion.z * quaternion.z);
			return 2f * Mathf.Atan2(y, Mathf.Abs(quaternion.w));
		}

		private static Quaternion RemoveTwist(Quaternion q, Vector3 axis)
		{
			float num = q.x * axis.x + q.y * axis.y + q.z * axis.z;
			float num2 = axis.x * num;
			float num3 = axis.y * num;
			float num4 = axis.z * num;
			float num5 = num2 * num2 + num3 * num3 + num4 * num4 + q.w * q.w;
			if (num5 < 1E-12f)
			{
				return q;
			}
			float num6 = 1f / Mathf.Sqrt(num5);
			Quaternion quaternion = new Quaternion((0f - num2) * num6, (0f - num3) * num6, (0f - num4) * num6, q.w * num6);
			return q * quaternion;
		}

		private static Vector3 RotationToVector(Quaternion q)
		{
			if (q.w < 0f)
			{
				q = new Quaternion(0f - q.x, 0f - q.y, 0f - q.z, 0f - q.w);
			}
			float num = Mathf.Sqrt(q.x * q.x + q.y * q.y + q.z * q.z);
			if (num < 1E-06f)
			{
				return new Vector3(q.x, q.y, q.z) * 2f;
			}
			float num2 = 2f * Mathf.Atan2(num, q.w) / num;
			return new Vector3(q.x * num2, q.y * num2, q.z * num2);
		}

		private static Quaternion VectorToRotation(Vector3 v)
		{
			float num = Mathf.Sqrt(v.x * v.x + v.y * v.y + v.z * v.z);
			if (num < 1E-06f)
			{
				return new Quaternion(v.x * 0.5f, v.y * 0.5f, v.z * 0.5f, 1f);
			}
			float f = num * 0.5f;
			float num2 = Mathf.Sin(f) / num;
			return new Quaternion(v.x * num2, v.y * num2, v.z * num2, Mathf.Cos(f));
		}

		private static float LogRatio(float value, float rest)
		{
			if (Mathf.Abs(rest) < 1E-06f)
			{
				return 0f;
			}
			return Mathf.Log(Mathf.Max(value / rest, 0.0001f));
		}

		private static bool TryInvert(double[] source, int n, out double[] inverse)
		{
			int num = 2 * n;
			double[] array = new double[n * num];
			for (int i = 0; i < n; i++)
			{
				for (int j = 0; j < n; j++)
				{
					array[i * num + j] = source[i * n + j];
				}
				array[i * num + n + i] = 1.0;
			}
			for (int k = 0; k < n; k++)
			{
				int num2 = k;
				double num3 = Math.Abs(array[k * num + k]);
				for (int l = k + 1; l < n; l++)
				{
					double num4 = Math.Abs(array[l * num + k]);
					if (num4 > num3)
					{
						num3 = num4;
						num2 = l;
					}
				}
				if (num3 < 1E-12)
				{
					inverse = null;
					return false;
				}
				if (num2 != k)
				{
					for (int m = 0; m < num; m++)
					{
						ref double reference = ref array[k * num + m];
						ref double reference2 = ref array[num2 * num + m];
						double num5 = array[num2 * num + m];
						double num6 = array[k * num + m];
						reference = num5;
						reference2 = num6;
					}
				}
				double num7 = array[k * num + k];
				for (int num8 = 0; num8 < num; num8++)
				{
					array[k * num + num8] /= num7;
				}
				for (int num9 = 0; num9 < n; num9++)
				{
					if (num9 == k)
					{
						continue;
					}
					double num10 = array[num9 * num + k];
					if (num10 != 0.0)
					{
						for (int num11 = 0; num11 < num; num11++)
						{
							array[num9 * num + num11] -= num10 * array[k * num + num11];
						}
					}
				}
			}
			inverse = new double[n * n];
			for (int num12 = 0; num12 < n; num12++)
			{
				for (int num13 = 0; num13 < n; num13++)
				{
					inverse[num12 * n + num13] = array[num12 * num + n + num13];
				}
			}
			return true;
		}
	}
}
