namespace UnityEngine.Animations.Rigging
{
	internal sealed class RigIKRuntime
	{
		private abstract class Solver
		{
			public abstract bool IsValid();

			public abstract float GetWeight();

			public abstract void CollectBones(List<Transform> bones);

			public abstract void Solve(float rigWeight);
		}

		private sealed class TwoBoneIKSolver : Solver
		{
			private readonly TwoBoneIKConstraint m_Constraint;

			private readonly Vector3 m_OffsetTranslation;

			private readonly Quaternion m_OffsetRotation;

			private Transform m_CachedRoot;

			private Transform m_CachedHint;

			private bool m_HintFollowsChain;

			public TwoBoneIKSolver(TwoBoneIKConstraint constraint)
			{
				m_Constraint = constraint;
				ref TwoBoneIKConstraintData data = ref constraint.data;
				m_OffsetTranslation = (data.maintainTargetPositionOffset ? (data.tip.position - data.target.position) : Vector3.zero);
				m_OffsetRotation = (data.maintainTargetRotationOffset ? (Quaternion.Inverse(data.target.rotation) * data.tip.rotation) : Quaternion.identity);
			}

			public override bool IsValid()
			{
				if (m_Constraint == null)
				{
					return false;
				}
				ref TwoBoneIKConstraintData data = ref m_Constraint.data;
				if (data.root != null && data.mid != null && data.tip != null)
				{
					return data.target != null;
				}
				return false;
			}

			public override float GetWeight()
			{
				return m_Constraint.weight;
			}

			public override void CollectBones(List<Transform> bones)
			{
				ref TwoBoneIKConstraintData data = ref m_Constraint.data;
				bones.Add(data.root);
				bones.Add(data.mid);
				bones.Add(data.tip);
			}

			public override void Solve(float rigWeight)
			{
				ref TwoBoneIKConstraintData data = ref m_Constraint.data;
				float num = rigWeight * m_Constraint.weight;
				if (!(num <= 0f))
				{
					if (HintFollowsChain(data.root, data.hint))
					{
						SolveTwoBoneIKReference(data.root, data.mid, data.tip, data.target, data.hint, data.targetPositionWeight * num, data.targetRotationWeight * num, data.hintWeight * num, m_OffsetTranslation, m_OffsetRotation);
					}
					else
					{
						SolveTwoBoneIK(data.root, data.mid, data.tip, data.target, data.hint, data.targetPositionWeight * num, data.targetRotationWeight * num, data.hintWeight * num, m_OffsetTranslation, m_OffsetRotation);
					}
				}
			}

			private bool HintFollowsChain(Transform root, Transform hint)
			{
				if ((object)root != m_CachedRoot || (object)hint != m_CachedHint)
				{
					m_CachedRoot = root;
					m_CachedHint = hint;
					m_HintFollowsChain = hint != null && hint.IsChildOf(root);
				}
				return m_HintFollowsChain;
			}
		}

		private sealed class MultiParentSolver : Solver
		{
			private readonly MultiParentConstraint m_Constraint;

			private readonly Vector3[] m_OffsetTranslations;

			private readonly Quaternion[] m_OffsetRotations;

			private readonly Vector3 m_PositionAxesMask;

			private readonly Vector3 m_RotationAxesMask;

			public MultiParentSolver(MultiParentConstraint constraint)
			{
				m_Constraint = constraint;
				ref MultiParentConstraintData data = ref constraint.data;
				WeightedTransformArray sourceObjects = data.sourceObjects;
				m_OffsetTranslations = new Vector3[sourceObjects.Count];
				m_OffsetRotations = new Quaternion[sourceObjects.Count];
				AffineTransform transform = new AffineTransform(data.constrainedObject.position, data.constrainedObject.rotation);
				for (int i = 0; i < sourceObjects.Count; i++)
				{
					Transform transform2 = sourceObjects[i].transform;
					AffineTransform affineTransform = new AffineTransform(transform2.position, transform2.rotation).InverseMul(transform);
					m_OffsetTranslations[i] = (data.maintainPositionOffset ? affineTransform.translation : Vector3.zero);
					m_OffsetRotations[i] = (data.maintainRotationOffset ? affineTransform.rotation : Quaternion.identity);
				}
				m_PositionAxesMask = new Vector3(data.constrainedPositionXAxis ? 1f : 0f, data.constrainedPositionYAxis ? 1f : 0f, data.constrainedPositionZAxis ? 1f : 0f);
				m_RotationAxesMask = new Vector3(data.constrainedRotationXAxis ? 1f : 0f, data.constrainedRotationYAxis ? 1f : 0f, data.constrainedRotationZAxis ? 1f : 0f);
			}

			public override bool IsValid()
			{
				if (m_Constraint != null)
				{
					return m_Constraint.data.constrainedObject != null;
				}
				return false;
			}

			public override float GetWeight()
			{
				return m_Constraint.weight;
			}

			public override void CollectBones(List<Transform> bones)
			{
				bones.Add(m_Constraint.data.constrainedObject);
			}

			public override void Solve(float rigWeight)
			{
				float num = rigWeight * m_Constraint.weight;
				if (num <= 0f)
				{
					return;
				}
				ref MultiParentConstraintData data = ref m_Constraint.data;
				Transform constrainedObject = data.constrainedObject;
				WeightedTransformArray sourceObjects = data.sourceObjects;
				int num2 = Mathf.Min(sourceObjects.Count, m_OffsetTranslations.Length);
				float num3 = 0f;
				for (int i = 0; i < num2; i++)
				{
					num3 += sourceObjects[i].weight;
				}
				if (num3 < 1E-05f)
				{
					return;
				}
				float num4 = ((num3 > 1f) ? (1f / num3) : 1f);
				float num5 = 0f;
				AffineTransform affineTransform = new AffineTransform(Vector3.zero, QuaternionExt.zero);
				for (int j = 0; j < num2; j++)
				{
					WeightedTransform weightedTransform = sourceObjects[j];
					float num6 = weightedTransform.weight * num4;
					if (!(num6 < 1E-05f) && !(weightedTransform.transform == null))
					{
						AffineTransform affineTransform2 = new AffineTransform(weightedTransform.transform.position, weightedTransform.transform.rotation);
						affineTransform2 *= new AffineTransform(m_OffsetTranslations[j], m_OffsetRotations[j]);
						affineTransform.translation += affineTransform2.translation * num6;
						affineTransform.rotation = QuaternionExt.Add(affineTransform.rotation, QuaternionExt.Scale(affineTransform2.rotation, num6));
						num5 += num6;
					}
				}
				constrainedObject.GetPositionAndRotation(out var position, out var rotation);
				AffineTransform transform = new AffineTransform(position, rotation);
				affineTransform.rotation = QuaternionExt.NormalizeSafe(affineTransform.rotation);
				if (num5 < 1f)
				{
					affineTransform.translation += position * (1f - num5);
					affineTransform.rotation = Quaternion.Lerp(rotation, affineTransform.rotation, num5);
				}
				AffineTransform affineTransform3 = AffineTransform.identity;
				Transform parent = constrainedObject.parent;
				if (parent != null)
				{
					parent.GetPositionAndRotation(out var position2, out var rotation2);
					affineTransform3 = new AffineTransform(position2, rotation2);
					affineTransform = affineTransform3.InverseMul(affineTransform);
					transform = affineTransform3.InverseMul(transform);
				}
				if (Vector3.Dot(m_PositionAxesMask, m_PositionAxesMask) < 3f)
				{
					affineTransform.translation = AnimationRuntimeUtils.Lerp(transform.translation, affineTransform.translation, m_PositionAxesMask);
				}
				if (Vector3.Dot(m_RotationAxesMask, m_RotationAxesMask) < 3f)
				{
					affineTransform.rotation = Quaternion.Euler(AnimationRuntimeUtils.Lerp(transform.rotation.eulerAngles, affineTransform.rotation.eulerAngles, m_RotationAxesMask));
				}
				affineTransform = affineTransform3 * affineTransform;
				constrainedObject.SetPositionAndRotation(Vector3.Lerp(position, affineTransform.translation, num), Quaternion.Lerp(rotation, affineTransform.rotation, num));
			}
		}

		private sealed class TwistCorrectionSolver : Solver
		{
			private readonly TwistCorrection m_Constraint;

			private readonly Transform m_Source;

			private readonly Quaternion m_SourceInverseBindRotation;

			private readonly Vector3 m_AxisMask;

			private readonly Transform[] m_TwistTransforms;

			private readonly Quaternion[] m_TwistBindRotations;

			public TwistCorrectionSolver(TwistCorrection constraint)
			{
				m_Constraint = constraint;
				ref TwistCorrectionData data = ref constraint.data;
				ITwistCorrectionData twistCorrectionData = data;
				m_Source = data.sourceObject;
				m_SourceInverseBindRotation = Quaternion.Inverse(m_Source.localRotation);
				m_AxisMask = twistCorrectionData.twistAxis;
				WeightedTransformArray twistNodes = data.twistNodes;
				m_TwistTransforms = new Transform[twistNodes.Count];
				m_TwistBindRotations = new Quaternion[twistNodes.Count];
				for (int i = 0; i < twistNodes.Count; i++)
				{
					m_TwistTransforms[i] = twistNodes.GetTransform(i);
					m_TwistBindRotations[i] = m_TwistTransforms[i].localRotation;
				}
			}

			public override bool IsValid()
			{
				if (m_Constraint == null || m_Source == null)
				{
					return false;
				}
				for (int i = 0; i < m_TwistTransforms.Length; i++)
				{
					if (m_TwistTransforms[i] == null)
					{
						return false;
					}
				}
				return true;
			}

			public override float GetWeight()
			{
				return m_Constraint.weight;
			}

			public override void CollectBones(List<Transform> bones)
			{
				bones.AddRange(m_TwistTransforms);
			}

			public override void Solve(float rigWeight)
			{
				float num = rigWeight * m_Constraint.weight;
				if (!(num <= 0f) && m_TwistTransforms.Length != 0)
				{
					WeightedTransformArray twistNodes = m_Constraint.data.twistNodes;
					int num2 = Mathf.Min(twistNodes.Count, m_TwistTransforms.Length);
					Quaternion quaternion = m_SourceInverseBindRotation * m_Source.localRotation;
					Quaternion quaternion2 = new Quaternion(m_AxisMask.x * quaternion.x, m_AxisMask.y * quaternion.y, m_AxisMask.z * quaternion.z, quaternion.w);
					Quaternion quaternion3 = Quaternion.Inverse(quaternion2);
					for (int i = 0; i < num2; i++)
					{
						float f = Mathf.Clamp(twistNodes.GetWeight(i), -1f, 1f);
						Quaternion b = Quaternion.Lerp(Quaternion.identity, (Mathf.Sign(f) < 0f) ? quaternion3 : quaternion2, Mathf.Abs(f));
						m_TwistTransforms[i].localRotation = Quaternion.Lerp(m_TwistBindRotations[i], b, num);
					}
				}
			}
		}

		private sealed class BendCorrectionSolver : Solver
		{
			private const float k_SoftRangeRatio = 0.1f;

			private readonly BendCorrectionConstraint m_Constraint;

			private readonly Transform m_Source;

			private readonly Quaternion m_SourceInverseBindRotation;

			private readonly Vector3 m_BoneAxis;

			private readonly Vector3 m_BendAxis1;

			private readonly Vector3 m_BendAxis2;

			private readonly float m_MaxAngle;

			private readonly float m_SoftRange;

			private readonly float m_BendFollow;

			private readonly bool m_TwistFollow;

			private readonly Transform[] m_Targets;

			private readonly Vector3[] m_TargetPushDirections;

			private readonly Vector3[] m_TargetBindPositions;

			private readonly Quaternion[] m_TargetBindRotations;

			public BendCorrectionSolver(BendCorrectionConstraint constraint)
			{
				m_Constraint = constraint;
				ref BendCorrectionConstraintData data = ref constraint.data;
				IBendCorrectionConstraintData bendCorrectionConstraintData = data;
				m_Source = data.sourceObject;
				m_SourceInverseBindRotation = Quaternion.Inverse(m_Source.localRotation);
				m_BoneAxis = bendCorrectionConstraintData.boneAxis.normalized;
				m_BendAxis1 = new Vector3(m_BoneAxis.z, m_BoneAxis.x, m_BoneAxis.y);
				m_BendAxis2 = Vector3.Cross(m_BoneAxis, m_BendAxis1);
				m_MaxAngle = Mathf.Max(data.maxAngle, 1f);
				m_SoftRange = Mathf.Min(m_MaxAngle * 0.1f, 180f - m_MaxAngle);
				m_BendFollow = Mathf.Clamp01(data.bendFollow);
				m_TwistFollow = data.twistFollow;
				BendCorrectionTargetArray targets = data.targets;
				int count = targets.Count;
				m_Targets = new Transform[count];
				m_TargetPushDirections = new Vector3[count];
				m_TargetBindPositions = new Vector3[count];
				m_TargetBindRotations = new Quaternion[count];
				for (int i = 0; i < count; i++)
				{
					Transform transform = targets[i].transform;
					m_Targets[i] = transform;
					transform.GetLocalPositionAndRotation(out m_TargetBindPositions[i], out m_TargetBindRotations[i]);
					m_TargetPushDirections[i] = BendCorrectionUtils.PushDirection(m_TargetBindPositions[i]);
				}
			}

			public override bool IsValid()
			{
				if (m_Constraint == null || m_Source == null)
				{
					return false;
				}
				for (int i = 0; i < m_Targets.Length; i++)
				{
					if (m_Targets[i] == null)
					{
						return false;
					}
				}
				return true;
			}

			public override float GetWeight()
			{
				return m_Constraint.weight;
			}

			public override void CollectBones(List<Transform> bones)
			{
				bones.AddRange(m_Targets);
			}

			public override void Solve(float rigWeight)
			{
				float num = rigWeight * m_Constraint.weight;
				if (num <= 0f || m_Targets.Length == 0)
				{
					return;
				}
				float angle = BendCorrectionUtils.ExtractBend(m_SourceInverseBindRotation * m_Source.localRotation, m_BoneAxis, out var bendAxis, out var twistAngle);
				angle = BendCorrectionUtils.SoftLimit(angle, m_MaxAngle, m_SoftRange);
				float num2 = (m_TwistFollow ? 0f : (0f - twistAngle));
				Vector3 lhs = BendCorrectionUtils.AxisAngle(m_BoneAxis, 0f - num2) * bendAxis;
				float num3 = Vector3.Dot(lhs, m_BendAxis1) * angle / m_MaxAngle;
				float num4 = Vector3.Dot(lhs, m_BendAxis2) * angle / m_MaxAngle;
				float num5 = (m_BendFollow - 1f) * angle;
				float num6 = Mathf.Max(num3, 0f);
				float num7 = Mathf.Max(0f - num3, 0f);
				float num8 = Mathf.Max(num4, 0f);
				float num9 = Mathf.Max(0f - num4, 0f);
				BendCorrectionTargetArray targets = m_Constraint.data.targets;
				int num10 = Mathf.Min(targets.Count, m_Targets.Length);
				for (int i = 0; i < num10; i++)
				{
					BendCorrectionTarget bendCorrectionTarget = targets[i];
					float num11 = num * Mathf.Clamp01(bendCorrectionTarget.weight);
					if (!(num11 <= 0f))
					{
						float num12 = bendCorrectionTarget.push1Positive * num6 + bendCorrectionTarget.push1Negative * num7 + bendCorrectionTarget.push2Positive * num8 + bendCorrectionTarget.push2Negative * num9;
						Quaternion quaternion = BendCorrectionUtils.AxisAngle(bendAxis, num5 * num11) * BendCorrectionUtils.AxisAngle(m_BoneAxis, num2 * num11);
						Vector3 vector = quaternion * m_TargetBindPositions[i];
						Vector3 vector2 = quaternion * m_TargetPushDirections[i];
						m_Targets[i].SetLocalPositionAndRotation(vector + vector2 * (num12 * num11), quaternion * m_TargetBindRotations[i]);
					}
				}
			}
		}

		private struct Layer
		{
			public RigLayer layer;

			public Solver[] solvers;
		}

		private const float k_SqrEpsilon = 1E-08f;

		private const float k_Epsilon = 1E-05f;

		private readonly Layer[] m_Layers;

		private readonly Transform[] m_Bones;

		private readonly Vector3[] m_PreLocalPositions;

		private readonly Quaternion[] m_PreLocalRotations;

		private readonly Vector3[] m_PostLocalPositions;

		private readonly Quaternion[] m_PostLocalRotations;

		private bool m_HasPose;

		private RigIKRuntime(Layer[] layers, Transform[] bones)
		{
			m_Layers = layers;
			m_Bones = bones;
			m_PreLocalPositions = new Vector3[bones.Length];
			m_PreLocalRotations = new Quaternion[bones.Length];
			m_PostLocalPositions = new Vector3[bones.Length];
			m_PostLocalRotations = new Quaternion[bones.Length];
		}

		public static RigIKRuntime Create(IList<RigLayer> rigLayers)
		{
			if (rigLayers == null || rigLayers.Count == 0)
			{
				return null;
			}
			List<Layer> list = new List<Layer>(rigLayers.Count);
			List<Solver> list2 = new List<Solver>();
			List<Transform> list3 = new List<Transform>();
			for (int i = 0; i < rigLayers.Count; i++)
			{
				RigLayer rigLayer = rigLayers[i];
				if (rigLayer == null || rigLayer.rig == null)
				{
					continue;
				}
				IRigConstraint[] constraints = RigUtils.GetConstraints(rigLayer.rig);
				if (constraints == null)
				{
					continue;
				}
				list2.Clear();
				IRigConstraint[] array = constraints;
				foreach (IRigConstraint rigConstraint in array)
				{
					Solver solver = null;
					if (rigConstraint is TwoBoneIKConstraint constraint)
					{
						solver = new TwoBoneIKSolver(constraint);
					}
					else if (rigConstraint is MultiParentConstraint constraint2)
					{
						solver = new MultiParentSolver(constraint2);
					}
					else if (rigConstraint is TwistCorrection constraint3)
					{
						solver = new TwistCorrectionSolver(constraint3);
					}
					else if (rigConstraint is BendCorrectionConstraint constraint4)
					{
						solver = new BendCorrectionSolver(constraint4);
					}
					if (solver != null)
					{
						solver.CollectBones(list3);
						list2.Add(solver);
					}
				}
				if (list2.Count > 0)
				{
					list.Add(new Layer
					{
						layer = rigLayer,
						solvers = list2.ToArray()
					});
				}
			}
			if (list.Count == 0)
			{
				return null;
			}
			List<Transform> list4 = new List<Transform>(list3.Count);
			HashSet<Transform> hashSet = new HashSet<Transform>();
			foreach (Transform item in list3)
			{
				if (item != null && hashSet.Add(item))
				{
					list4.Add(item);
				}
			}
			return new RigIKRuntime(list.ToArray(), list4.ToArray());
		}

		public bool HasActiveConstraint()
		{
			for (int i = 0; i < m_Layers.Length; i++)
			{
				RigLayer layer = m_Layers[i].layer;
				if (layer == null || !layer.active || layer.rig == null || layer.rig.weight <= 0f)
				{
					continue;
				}
				Solver[] solvers = m_Layers[i].solvers;
				for (int j = 0; j < solvers.Length; j++)
				{
					if (solvers[j].IsValid() && solvers[j].GetWeight() > 0f)
					{
						return true;
					}
				}
			}
			return false;
		}

		public void Solve()
		{
			RestoreUntouchedBones();
			if (!HasActiveConstraint())
			{
				return;
			}
			CachePrePose();
			for (int i = 0; i < m_Layers.Length; i++)
			{
				RigLayer layer = m_Layers[i].layer;
				if (layer == null || !layer.active || layer.rig == null)
				{
					continue;
				}
				float weight = layer.rig.weight;
				if (weight <= 0f)
				{
					continue;
				}
				Solver[] solvers = m_Layers[i].solvers;
				for (int j = 0; j < solvers.Length; j++)
				{
					if (solvers[j].IsValid())
					{
						solvers[j].Solve(weight);
					}
				}
			}
			CachePostPose();
		}

		public void Reset()
		{
			RestoreUntouchedBones();
		}

		private void RestoreUntouchedBones()
		{
			if (!m_HasPose)
			{
				return;
			}
			for (int i = 0; i < m_Bones.Length; i++)
			{
				Transform transform = m_Bones[i];
				if (!(transform == null))
				{
					transform.GetLocalPositionAndRotation(out var localPosition, out var localRotation);
					bool flag = localPosition.Equals(m_PostLocalPositions[i]);
					bool flag2 = localRotation.Equals(m_PostLocalRotations[i]);
					if (flag & flag2)
					{
						transform.SetLocalPositionAndRotation(m_PreLocalPositions[i], m_PreLocalRotations[i]);
					}
					else if (flag)
					{
						transform.localPosition = m_PreLocalPositions[i];
					}
					else if (flag2)
					{
						transform.localRotation = m_PreLocalRotations[i];
					}
				}
			}
			m_HasPose = false;
		}

		private void CachePrePose()
		{
			for (int i = 0; i < m_Bones.Length; i++)
			{
				Transform transform = m_Bones[i];
				if (transform != null)
				{
					transform.GetLocalPositionAndRotation(out m_PreLocalPositions[i], out m_PreLocalRotations[i]);
				}
			}
		}

		private void CachePostPose()
		{
			for (int i = 0; i < m_Bones.Length; i++)
			{
				Transform transform = m_Bones[i];
				if (transform != null)
				{
					transform.GetLocalPositionAndRotation(out m_PostLocalPositions[i], out m_PostLocalRotations[i]);
				}
			}
			m_HasPose = true;
		}

		private static void SolveTwoBoneIK(Transform root, Transform mid, Transform tip, Transform target, Transform hint, float posWeight, float rotWeight, float hintWeight, Vector3 offsetTranslation, Quaternion offsetRotation)
		{
			root.GetPositionAndRotation(out var position, out var rotation);
			mid.GetPositionAndRotation(out var position2, out var rotation2);
			tip.GetPositionAndRotation(out var position3, out var rotation3);
			target.GetPositionAndRotation(out var position4, out var rotation4);
			Vector3 vector = Vector3.Lerp(position3, position4 + offsetTranslation, posWeight);
			Quaternion rotation5 = Quaternion.Lerp(rotation3, rotation4 * offsetRotation, rotWeight);
			bool flag = hint != null && hintWeight > 0f;
			Vector3 vector2 = (flag ? hint.position : Vector3.zero);
			Vector3 vector3 = position2 - position;
			Vector3 vector4 = position3 - position2;
			Vector3 vector5 = position3 - position;
			Vector3 vector6 = vector - position;
			float magnitude = vector3.magnitude;
			float magnitude2 = vector4.magnitude;
			float magnitude3 = vector5.magnitude;
			float magnitude4 = vector6.magnitude;
			float num = TriangleAngle(magnitude3, magnitude, magnitude2);
			float num2 = TriangleAngle(magnitude4, magnitude, magnitude2);
			Vector3 value = Vector3.Cross(vector3, vector4);
			if (value.sqrMagnitude < 1E-08f)
			{
				value = (flag ? Vector3.Cross(vector2 - position, vector4) : Vector3.zero);
				if (value.sqrMagnitude < 1E-08f)
				{
					value = Vector3.Cross(vector6, vector4);
				}
				if (value.sqrMagnitude < 1E-08f)
				{
					value = Vector3.up;
				}
			}
			value = Vector3.Normalize(value);
			float f = 0.5f * (num - num2);
			float num3 = Mathf.Sin(f);
			float w = Mathf.Cos(f);
			Quaternion quaternion = new Quaternion(value.x * num3, value.y * num3, value.z * num3, w);
			Quaternion rotation6 = quaternion * rotation2;
			position3 = position2 + quaternion * vector4;
			vector5 = position3 - position;
			Quaternion quaternion2 = QuaternionExt.FromToRotation(vector5, vector6);
			if (flag)
			{
				float sqrMagnitude = vector5.sqrMagnitude;
				if (sqrMagnitude > 0f)
				{
					vector3 = quaternion2 * vector3;
					vector5 = quaternion2 * vector5;
					Vector3 vector7 = vector5 / Mathf.Sqrt(sqrMagnitude);
					Vector3 vector8 = vector2 - position;
					Vector3 vector9 = vector3 - vector7 * Vector3.Dot(vector3, vector7);
					Vector3 to = vector8 - vector7 * Vector3.Dot(vector8, vector7);
					float num4 = magnitude + magnitude2;
					if (vector9.sqrMagnitude > num4 * num4 * 0.001f && to.sqrMagnitude > 0f)
					{
						Quaternion q = QuaternionExt.FromToRotation(vector9, to);
						q.x *= hintWeight;
						q.y *= hintWeight;
						q.z *= hintWeight;
						q = QuaternionExt.NormalizeSafe(q);
						quaternion2 = q * quaternion2;
					}
				}
			}
			mid.rotation = rotation6;
			root.rotation = quaternion2 * rotation;
			tip.rotation = rotation5;
		}

		private static void SolveTwoBoneIKReference(Transform root, Transform mid, Transform tip, Transform target, Transform hint, float posWeight, float rotWeight, float hintWeight, Vector3 offsetTranslation, Quaternion offsetRotation)
		{
			Vector3 position = root.position;
			Vector3 position2 = mid.position;
			Vector3 position3 = tip.position;
			target.GetPositionAndRotation(out var position4, out var rotation);
			Vector3 vector = Vector3.Lerp(position3, position4 + offsetTranslation, posWeight);
			Quaternion rotation2 = Quaternion.Lerp(tip.rotation, rotation * offsetRotation, rotWeight);
			bool flag = hint != null && hintWeight > 0f;
			Vector3 lhs = position2 - position;
			Vector3 rhs = position3 - position2;
			Vector3 vector2 = position3 - position;
			Vector3 vector3 = vector - position;
			float magnitude = lhs.magnitude;
			float magnitude2 = rhs.magnitude;
			float magnitude3 = vector2.magnitude;
			float magnitude4 = vector3.magnitude;
			float num = TriangleAngle(magnitude3, magnitude, magnitude2);
			float num2 = TriangleAngle(magnitude4, magnitude, magnitude2);
			Vector3 value = Vector3.Cross(lhs, rhs);
			if (value.sqrMagnitude < 1E-08f)
			{
				value = (flag ? Vector3.Cross(hint.position - position, rhs) : Vector3.zero);
				if (value.sqrMagnitude < 1E-08f)
				{
					value = Vector3.Cross(vector3, rhs);
				}
				if (value.sqrMagnitude < 1E-08f)
				{
					value = Vector3.up;
				}
			}
			value = Vector3.Normalize(value);
			float f = 0.5f * (num - num2);
			float num3 = Mathf.Sin(f);
			float w = Mathf.Cos(f);
			Quaternion quaternion = new Quaternion(value.x * num3, value.y * num3, value.z * num3, w);
			mid.rotation = quaternion * mid.rotation;
			vector2 = tip.position - position;
			root.rotation = QuaternionExt.FromToRotation(vector2, vector3) * root.rotation;
			if (flag)
			{
				float sqrMagnitude = vector2.sqrMagnitude;
				if (sqrMagnitude > 0f)
				{
					position2 = mid.position;
					Vector3 position5 = tip.position;
					lhs = position2 - position;
					vector2 = position5 - position;
					Vector3 vector4 = vector2 / Mathf.Sqrt(sqrMagnitude);
					Vector3 vector5 = hint.position - position;
					Vector3 vector6 = lhs - vector4 * Vector3.Dot(lhs, vector4);
					Vector3 to = vector5 - vector4 * Vector3.Dot(vector5, vector4);
					float num4 = magnitude + magnitude2;
					if (vector6.sqrMagnitude > num4 * num4 * 0.001f && to.sqrMagnitude > 0f)
					{
						Quaternion q = QuaternionExt.FromToRotation(vector6, to);
						q.x *= hintWeight;
						q.y *= hintWeight;
						q.z *= hintWeight;
						q = QuaternionExt.NormalizeSafe(q);
						root.rotation = q * root.rotation;
					}
				}
			}
			tip.rotation = rotation2;
		}

		private static float TriangleAngle(float aLen, float aLen1, float aLen2)
		{
			return Mathf.Acos(Mathf.Clamp((aLen1 * aLen1 + aLen2 * aLen2 - aLen * aLen) / (aLen1 * aLen2) / 2f, -1f, 1f));
		}
	}
}
