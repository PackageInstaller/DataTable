namespace Spine.Unity
{
	[DefaultExecutionOrder(1)]
	public abstract class SkeletonRootMotionBase : MonoBehaviour
	{
		public delegate void RootMotionDelegate(SkeletonRootMotionBase component, Vector2 translation, float rotation);

		public struct RootMotionInfo
		{
			public Vector2 start;

			public Vector2 current;

			public Vector2 mid;

			public Vector2 end;

			public bool timeIsPastMid;
		}

		[SpineBone("", "", true, false)]
		public string rootMotionBoneName = "root";

		public bool transformPositionX = true;

		public bool transformPositionY = true;

		public bool transformRotation;

		public float rootMotionScaleX = 1f;

		public float rootMotionScaleY = 1f;

		public float rootMotionScaleRotation = 1f;

		public float rootMotionTranslateXPerY;

		public float rootMotionTranslateYPerX;

		[Header("Optional")]
		public Rigidbody2D rigidBody2D;

		public bool applyRigidbody2DGravity;

		public Rigidbody rigidBody;

		public bool disableOnOverride = true;

		protected SkeletonAnimationBase animationComponent;

		protected Bone rootMotionBone;

		protected int rootMotionBoneIndex;

		protected List<int> transformConstraintIndices = new List<int>();

		protected List<Vector2> transformConstraintLastPos = new List<Vector2>();

		protected List<float> transformConstraintLastRotation = new List<float>();

		protected List<Bone> topLevelBones = new List<Bone>();

		protected Vector2 initialOffset = Vector2.zero;

		protected bool accumulatedUntilFixedUpdate;

		protected Vector2 tempSkeletonDisplacement;

		protected Vector3 rigidbodyDisplacement;

		protected Vector3 previousRigidbodyRootMotion = Vector2.zero;

		protected Vector2 additionalRigidbody2DMovement = Vector2.zero;

		protected Quaternion rigidbodyLocalRotation = Quaternion.identity;

		protected float rigidbody2DRotation;

		protected float initialOffsetRotation;

		protected float tempSkeletonRotation;

		public Bone RootMotionBone => rootMotionBone;

		public bool UsesRigidbody
		{
			get
			{
				if (!(rigidBody != null))
				{
					return rigidBody2D != null;
				}
				return true;
			}
		}

		public Vector2 PreviousRigidbodyRootMotion2D => new Vector2(previousRigidbodyRootMotion.x, previousRigidbodyRootMotion.y);

		public Vector3 PreviousRigidbodyRootMotion3D => previousRigidbodyRootMotion;

		public Vector2 AdditionalRigidbody2DMovement
		{
			get
			{
				return additionalRigidbody2DMovement;
			}
			set
			{
				additionalRigidbody2DMovement = value;
			}
		}

		protected bool SkeletonAnimationUsesFixedUpdate
		{
			get
			{
				if (animationComponent != null)
				{
					return animationComponent.UpdateTiming == UpdateTiming.InFixedUpdate;
				}
				return false;
			}
		}

		protected virtual float AdditionalScale => 1f;

		public ISkeletonComponent TargetSkeletonComponent => TargetSkeletonAnimation;

		public ISkeletonAnimation TargetSkeletonAnimationComponent => TargetSkeletonAnimation;

		public SkeletonAnimationBase TargetSkeletonAnimation
		{
			get
			{
				if (animationComponent == null)
				{
					animationComponent = GetComponent<SkeletonAnimationBase>();
				}
				return animationComponent;
			}
		}

		public event RootMotionDelegate ProcessRootMotionOverride;

		public event RootMotionDelegate PhysicsUpdateRootMotionOverride;

		protected virtual void Reset()
		{
			FindRigidbodyComponent();
		}

		protected virtual void Start()
		{
			Initialize();
		}

		protected void InitializeOnRebuild(ISkeletonAnimation animatedSkeletonComponent)
		{
			Initialize();
		}

		public virtual void Initialize()
		{
			animationComponent = GetComponent<SkeletonAnimationBase>();
			GatherTopLevelBones();
			SetRootMotionBone(rootMotionBoneName);
			if (rootMotionBone != null)
			{
				initialOffset = new Vector2(rootMotionBone.Pose.X, rootMotionBone.Pose.Y);
				initialOffsetRotation = rootMotionBone.Pose.Rotation;
			}
			if (animationComponent != null)
			{
				animationComponent.UpdateLocal -= HandleUpdateLocal;
				animationComponent.UpdateLocal += HandleUpdateLocal;
				animationComponent.OnAnimationRebuild -= InitializeOnRebuild;
				animationComponent.OnAnimationRebuild += InitializeOnRebuild;
				SkeletonUtility component = GetComponent<SkeletonUtility>();
				if (component != null)
				{
					component.ResubscribeEvents();
				}
			}
		}

		protected virtual void FixedUpdate()
		{
			if (isActiveAndEnabled && !SkeletonAnimationUsesFixedUpdate)
			{
				PhysicsUpdate(skeletonAnimationUsesFixedUpdate: false);
			}
		}

		protected virtual void PhysicsUpdate(bool skeletonAnimationUsesFixedUpdate)
		{
			Vector2 translation = tempSkeletonDisplacement;
			float rotation = tempSkeletonRotation;
			if (PhysicsUpdateRootMotionOverride == null || !disableOnOverride)
			{
				if (rigidBody2D != null)
				{
					Vector2 vector = Vector2.zero;
					if (applyRigidbody2DGravity)
					{
						float fixedDeltaTime = Time.fixedDeltaTime;
						float num = fixedDeltaTime * fixedDeltaTime;
						rigidBody2D.velocity += rigidBody2D.gravityScale * Physics2D.gravity * fixedDeltaTime;
						vector = 0.5f * rigidBody2D.gravityScale * Physics2D.gravity * num + rigidBody2D.velocity * fixedDeltaTime;
					}
					Vector2 vector2 = new Vector2(rigidbodyDisplacement.x, rigidbodyDisplacement.y);
					rigidBody2D.MovePosition(vector + new Vector2(rigidBody2D.position.x, rigidBody2D.position.y) + vector2 + additionalRigidbody2DMovement);
					rigidBody2D.MoveRotation(rigidbody2DRotation + rigidBody2D.rotation);
				}
				else if (rigidBody != null)
				{
					rigidBody.MovePosition(rigidBody.position + new Vector3(rigidbodyDisplacement.x, rigidbodyDisplacement.y, rigidbodyDisplacement.z));
					rigidBody.MoveRotation(rigidBody.rotation * rigidbodyLocalRotation);
				}
			}
			previousRigidbodyRootMotion = rigidbodyDisplacement;
			if (accumulatedUntilFixedUpdate)
			{
				GetScaleAffectingRootMotion(out var parentBoneScale);
				ClearEffectiveBoneOffsets(parentBoneScale);
				animationComponent.Skeleton.UpdateWorldTransform(Physics.Pose);
			}
			ClearRigidbodyTempMovement();
			if (PhysicsUpdateRootMotionOverride != null)
			{
				PhysicsUpdateRootMotionOverride(this, translation, rotation);
			}
		}

		protected virtual void OnDisable()
		{
			ClearRigidbodyTempMovement();
		}

		protected void FindRigidbodyComponent()
		{
			rigidBody2D = GetComponent<Rigidbody2D>();
			if (!rigidBody2D)
			{
				rigidBody = GetComponent<Rigidbody>();
			}
			if (!rigidBody2D && !rigidBody)
			{
				rigidBody2D = GetComponentInParent<Rigidbody2D>();
				if (!rigidBody2D)
				{
					rigidBody = GetComponentInParent<Rigidbody>();
				}
			}
		}

		protected abstract Vector2 CalculateAnimationsMovementDelta();

		protected virtual float CalculateAnimationsRotationDelta()
		{
			return 0f;
		}

		public abstract Vector2 GetRemainingRootMotion(int trackIndex = 0);

		public abstract RootMotionInfo GetRootMotionInfo(int trackIndex = 0);

		public void SetRootMotionBone(string name)
		{
			Skeleton skeleton = animationComponent.Skeleton;
			Bone bone = skeleton.FindBone(name);
			if (bone != null)
			{
				rootMotionBoneIndex = bone.Data.Index;
				rootMotionBone = bone;
				FindTransformConstraintsAffectingBone();
			}
			else
			{
				UnityEngine.Debug.Log("Bone named \"" + name + "\" could not be found. Set 'skeletonRootMotion.rootMotionBoneName' before calling 'skeletonAnimation.Initialize(true)'.");
				rootMotionBoneIndex = 0;
				rootMotionBone = skeleton.RootBone;
			}
		}

		public void AdjustRootMotionToDistance(Vector2 distanceToTarget, int trackIndex = 0, bool adjustX = true, bool adjustY = true, float minX = 0f, float maxX = float.MaxValue, float minY = 0f, float maxY = float.MaxValue, bool allowXTranslation = false, bool allowYTranslation = false)
		{
			Vector2 vector = transform.InverseTransformVector(distanceToTarget);
			Vector2 scaleAffectingRootMotion = GetScaleAffectingRootMotion();
			if (UsesRigidbody)
			{
				vector -= tempSkeletonDisplacement;
			}
			Vector2 remainingRootMotion = GetRemainingRootMotion(trackIndex);
			remainingRootMotion.Scale(scaleAffectingRootMotion);
			if (remainingRootMotion.x == 0f)
			{
				remainingRootMotion.x = 0.0001f;
			}
			if (remainingRootMotion.y == 0f)
			{
				remainingRootMotion.y = 0.0001f;
			}
			if (adjustX)
			{
				rootMotionScaleX = Math.Min(maxX, Math.Max(minX, vector.x / remainingRootMotion.x));
			}
			if (adjustY)
			{
				rootMotionScaleY = Math.Min(maxY, Math.Max(minY, vector.y / remainingRootMotion.y));
			}
			if (allowXTranslation)
			{
				rootMotionTranslateXPerY = (vector.x - remainingRootMotion.x * rootMotionScaleX) / remainingRootMotion.y;
			}
			if (allowYTranslation)
			{
				rootMotionTranslateYPerX = (vector.y - remainingRootMotion.y * rootMotionScaleY) / remainingRootMotion.x;
			}
		}

		public Vector2 GetAnimationRootMotion(Animation animation)
		{
			return GetAnimationRootMotion(0f, animation.Duration, animation);
		}

		public Vector2 GetAnimationRootMotion(float startTime, float endTime, Animation animation)
		{
			if (startTime == endTime)
			{
				return Vector2.zero;
			}
			TranslateTimeline translateTimeline = animation.FindTranslateTimelineForBone(rootMotionBoneIndex);
			TranslateXTimeline translateXTimeline = animation.FindTimelineForBone<TranslateXTimeline>(rootMotionBoneIndex);
			TranslateYTimeline translateYTimeline = animation.FindTimelineForBone<TranslateYTimeline>(rootMotionBoneIndex);
			Vector2 pos = Vector2.zero;
			Vector2 pos2 = Vector2.zero;
			if (translateTimeline != null)
			{
				pos = translateTimeline.Evaluate(endTime);
				pos2 = translateTimeline.Evaluate(startTime);
			}
			else if (translateXTimeline != null || translateYTimeline != null)
			{
				pos = TimelineExtensions.Evaluate(translateXTimeline, translateYTimeline, endTime);
				pos2 = TimelineExtensions.Evaluate(translateXTimeline, translateYTimeline, startTime);
			}
			IConstraint[] items = animationComponent.Skeleton.Constraints.Items;
			foreach (int transformConstraintIndex in transformConstraintIndices)
			{
				if (items[transformConstraintIndex] is TransformConstraint constraint)
				{
					ApplyConstraintToPos(animation, constraint, transformConstraintIndex, endTime, useLastConstraintPos: false, ref pos);
					ApplyConstraintToPos(animation, constraint, transformConstraintIndex, startTime, useLastConstraintPos: true, ref pos2);
				}
			}
			Vector2 result = pos - pos2;
			if (startTime > endTime)
			{
				Vector2 pos3 = Vector2.zero;
				Vector2 pos4 = Vector2.zero;
				if (translateTimeline != null)
				{
					pos3 = translateTimeline.Evaluate(animation.Duration);
					pos4 = translateTimeline.Evaluate(0f);
				}
				else if (translateXTimeline != null || translateYTimeline != null)
				{
					pos3 = TimelineExtensions.Evaluate(translateXTimeline, translateYTimeline, animation.Duration);
					pos4 = TimelineExtensions.Evaluate(translateXTimeline, translateYTimeline, 0f);
				}
				foreach (int transformConstraintIndex2 in transformConstraintIndices)
				{
					TransformConstraint constraint2 = (TransformConstraint)items[transformConstraintIndex2];
					ApplyConstraintToPos(animation, constraint2, transformConstraintIndex2, animation.Duration, useLastConstraintPos: false, ref pos3);
					ApplyConstraintToPos(animation, constraint2, transformConstraintIndex2, 0f, useLastConstraintPos: false, ref pos4);
				}
				result += pos3 - pos4;
			}
			UpdateLastConstraintPos(items);
			return result;
		}

		public float GetAnimationRootMotionRotation(Animation animation)
		{
			return GetAnimationRootMotionRotation(0f, animation.Duration, animation);
		}

		public float GetAnimationRootMotionRotation(float startTime, float endTime, Animation animation)
		{
			if (startTime == endTime)
			{
				return 0f;
			}
			RotateTimeline rotateTimeline = animation.FindTimelineForBone<RotateTimeline>(rootMotionBoneIndex);
			float rotation = 0f;
			float rotation2 = 0f;
			if (rotateTimeline != null)
			{
				rotation = rotateTimeline.Evaluate(endTime);
				rotation2 = rotateTimeline.Evaluate(startTime);
			}
			IConstraint[] items = animationComponent.Skeleton.Constraints.Items;
			foreach (int transformConstraintIndex in transformConstraintIndices)
			{
				if (items[transformConstraintIndex] is TransformConstraint constraint)
				{
					ApplyConstraintToRotation(animation, constraint, transformConstraintIndex, endTime, useLastConstraintRotation: false, ref rotation);
					ApplyConstraintToRotation(animation, constraint, transformConstraintIndex, startTime, useLastConstraintRotation: true, ref rotation2);
				}
			}
			float num = rotation - rotation2;
			if (startTime > endTime)
			{
				float rotation3 = 0f;
				float rotation4 = 0f;
				if (rotateTimeline != null)
				{
					rotation3 = rotateTimeline.Evaluate(animation.Duration);
					rotation4 = rotateTimeline.Evaluate(0f);
				}
				foreach (int transformConstraintIndex2 in transformConstraintIndices)
				{
					TransformConstraint constraint2 = (TransformConstraint)items[transformConstraintIndex2];
					ApplyConstraintToRotation(animation, constraint2, transformConstraintIndex2, animation.Duration, useLastConstraintRotation: false, ref rotation3);
					ApplyConstraintToRotation(animation, constraint2, transformConstraintIndex2, 0f, useLastConstraintRotation: false, ref rotation4);
				}
				num += rotation3 - rotation4;
			}
			UpdateLastConstraintRotation(items);
			return num;
		}

		private void ApplyConstraintToPos(Animation animation, TransformConstraint constraint, int constraintIndex, float time, bool useLastConstraintPos, ref Vector2 pos)
		{
			TransformConstraintTimeline transformConstraintTimeline = animation.FindTransformConstraintTimeline(constraintIndex);
			if (transformConstraintTimeline != null)
			{
				Vector2 vector = transformConstraintTimeline.EvaluateTranslateXYMix(time);
				Vector2 vector2 = transformConstraintTimeline.EvaluateTranslateXYMix(time);
				Vector2 vector3;
				if (useLastConstraintPos)
				{
					vector3 = transformConstraintLastPos[GetConstraintLastPosIndex(constraintIndex)];
				}
				else
				{
					Bone source = constraint.Source;
					vector3 = new Vector2(source.Pose.X, source.Pose.Y);
				}
				pos = new Vector2(pos.x * vector2.x + vector3.x * vector.x, pos.y * vector2.y + vector3.y * vector.y);
			}
		}

		private void ApplyConstraintToRotation(Animation animation, TransformConstraint constraint, int constraintIndex, float time, bool useLastConstraintRotation, ref float rotation)
		{
			TransformConstraintTimeline transformConstraintTimeline = animation.FindTransformConstraintTimeline(constraintIndex);
			if (transformConstraintTimeline != null)
			{
				float num = transformConstraintTimeline.EvaluateRotateMix(time);
				float num2 = transformConstraintTimeline.EvaluateRotateMix(time);
				float num3 = ((!useLastConstraintRotation) ? constraint.Source.Pose.Rotation : transformConstraintLastRotation[GetConstraintLastPosIndex(constraintIndex)]);
				rotation = rotation * num2 + num3 * num;
			}
		}

		private void UpdateLastConstraintPos(IConstraint[] constraintsItems)
		{
			foreach (int transformConstraintIndex in transformConstraintIndices)
			{
				Bone source = ((TransformConstraint)constraintsItems[transformConstraintIndex]).Source;
				transformConstraintLastPos[GetConstraintLastPosIndex(transformConstraintIndex)] = new Vector2(source.Pose.X, source.Pose.Y);
			}
		}

		private void UpdateLastConstraintRotation(IConstraint[] constraintsItems)
		{
			foreach (int transformConstraintIndex in transformConstraintIndices)
			{
				Bone source = ((TransformConstraint)constraintsItems[transformConstraintIndex]).Source;
				transformConstraintLastRotation[GetConstraintLastPosIndex(transformConstraintIndex)] = source.Pose.Rotation;
			}
		}

		public RootMotionInfo GetAnimationRootMotionInfo(Animation animation, float currentTime)
		{
			RootMotionInfo result = default;
			float duration = animation.Duration;
			float num = duration * 0.5f;
			result.timeIsPastMid = currentTime > num;
			TranslateTimeline translateTimeline = animation.FindTranslateTimelineForBone(rootMotionBoneIndex);
			if (translateTimeline != null)
			{
				result.start = translateTimeline.Evaluate(0f);
				result.current = translateTimeline.Evaluate(currentTime);
				result.mid = translateTimeline.Evaluate(num);
				result.end = translateTimeline.Evaluate(duration);
				return result;
			}
			TranslateXTimeline translateXTimeline = animation.FindTimelineForBone<TranslateXTimeline>(rootMotionBoneIndex);
			TranslateYTimeline translateYTimeline = animation.FindTimelineForBone<TranslateYTimeline>(rootMotionBoneIndex);
			if (translateXTimeline != null || translateYTimeline != null)
			{
				result.start = TimelineExtensions.Evaluate(translateXTimeline, translateYTimeline, 0f);
				result.current = TimelineExtensions.Evaluate(translateXTimeline, translateYTimeline, currentTime);
				result.mid = TimelineExtensions.Evaluate(translateXTimeline, translateYTimeline, num);
				result.end = TimelineExtensions.Evaluate(translateXTimeline, translateYTimeline, duration);
				return result;
			}
			return result;
		}

		private int GetConstraintLastPosIndex(int constraintIndex)
		{
			_ = animationComponent.Skeleton.Constraints;
			return transformConstraintIndices.FindIndex((int addedIndex) => addedIndex == constraintIndex);
		}

		private void FindTransformConstraintsAffectingBone()
		{
			ExposedList<IConstraint> constraints = animationComponent.Skeleton.Constraints;
			IConstraint[] items = constraints.Items;
			int i = 0;
			for (int count = constraints.Count; i < count; i++)
			{
				if (items[i] is TransformConstraint transformConstraint && transformConstraint.Bones.Contains(rootMotionBone.AppliedPose))
				{
					transformConstraintIndices.Add(i);
					Bone source = transformConstraint.Source;
					Vector2 item = new Vector2(source.Pose.X, source.Pose.Y);
					transformConstraintLastPos.Add(item);
					transformConstraintLastRotation.Add(source.Pose.Rotation);
				}
			}
		}

		private Vector2 GetTimelineMovementDelta(float startTime, float endTime, TranslateXTimeline xTimeline, TranslateYTimeline yTimeline, Animation animation)
		{
			if (startTime > endTime)
			{
				return TimelineExtensions.Evaluate(xTimeline, yTimeline, animation.Duration) - TimelineExtensions.Evaluate(xTimeline, yTimeline, startTime) + (TimelineExtensions.Evaluate(xTimeline, yTimeline, endTime) - TimelineExtensions.Evaluate(xTimeline, yTimeline, 0f));
			}
			if (startTime != endTime)
			{
				return TimelineExtensions.Evaluate(xTimeline, yTimeline, endTime) - TimelineExtensions.Evaluate(xTimeline, yTimeline, startTime);
			}
			return Vector2.zero;
		}

		private void GatherTopLevelBones()
		{
			topLevelBones.Clear();
			foreach (Bone bone in animationComponent.Skeleton.Bones)
			{
				if (bone.Parent == null)
				{
					topLevelBones.Add(bone);
				}
			}
		}

		private void HandleUpdateLocal(ISkeletonRenderer skeletonRenderer)
		{
			if (isActiveAndEnabled)
			{
				Vector2 boneLocalDelta = CalculateAnimationsMovementDelta();
				Vector2 skeletonSpaceMovementDelta = GetSkeletonSpaceMovementDelta(boneLocalDelta, out var parentBoneScale, out var totalScale);
				float skeletonRotationDelta = 0f;
				if (transformRotation)
				{
					float num = CalculateAnimationsRotationDelta();
					num *= rootMotionScaleRotation;
					skeletonRotationDelta = GetSkeletonSpaceRotationDelta(num, totalScale);
				}
				bool skeletonAnimationUsesFixedUpdate = SkeletonAnimationUsesFixedUpdate;
				ApplyRootMotion(skeletonSpaceMovementDelta, skeletonRotationDelta, parentBoneScale, skeletonAnimationUsesFixedUpdate);
				if (skeletonAnimationUsesFixedUpdate)
				{
					PhysicsUpdate(skeletonAnimationUsesFixedUpdate);
				}
			}
		}

		private void ApplyRootMotion(Vector2 skeletonTranslationDelta, float skeletonRotationDelta, Vector2 parentBoneScale, bool skeletonAnimationUsesFixedUpdate)
		{
			bool usesRigidbody = UsesRigidbody;
			bool flag = !usesRigidbody && (ProcessRootMotionOverride == null || !disableOnOverride);
			accumulatedUntilFixedUpdate = !flag && !skeletonAnimationUsesFixedUpdate;
			if (ProcessRootMotionOverride != null)
			{
				ProcessRootMotionOverride(this, skeletonTranslationDelta, skeletonRotationDelta);
			}
			if (usesRigidbody)
			{
				rigidbodyDisplacement += transform.TransformVector(skeletonTranslationDelta);
				if (skeletonRotationDelta != 0f)
				{
					if (rigidBody != null)
					{
						Quaternion quaternion = Quaternion.Euler(0f, 0f, skeletonRotationDelta);
						rigidbodyLocalRotation *= quaternion;
					}
					else if (rigidBody2D != null)
					{
						Vector3 lossyScale = transform.lossyScale;
						float num = ((lossyScale.x * lossyScale.y > 0f) ? 1 : (-1));
						rigidbody2DRotation += num * skeletonRotationDelta;
					}
				}
			}
			else if (flag)
			{
				transform.position += transform.TransformVector(skeletonTranslationDelta);
				if (skeletonRotationDelta != 0f)
				{
					Vector3 lossyScale2 = transform.lossyScale;
					float num2 = ((lossyScale2.x * lossyScale2.y > 0f) ? 1 : (-1));
					transform.Rotate(0f, 0f, num2 * skeletonRotationDelta);
				}
			}
			tempSkeletonDisplacement += skeletonTranslationDelta;
			tempSkeletonRotation += skeletonRotationDelta;
			if (accumulatedUntilFixedUpdate)
			{
				SetEffectiveBoneOffsetsTo(tempSkeletonDisplacement, tempSkeletonRotation, parentBoneScale);
			}
			else
			{
				ClearEffectiveBoneOffsets(parentBoneScale);
			}
		}

		private void ApplyTransformConstraints()
		{
			rootMotionBone.AppliedPose.X = rootMotionBone.Pose.X;
			rootMotionBone.AppliedPose.Y = rootMotionBone.Pose.Y;
			rootMotionBone.AppliedPose.Rotation = rootMotionBone.Pose.Rotation;
			IConstraint[] items = animationComponent.Skeleton.Constraints.Items;
			foreach (int transformConstraintIndex in transformConstraintIndices)
			{
				((TransformConstraint)items[transformConstraintIndex]).Update(animationComponent.Skeleton, Physics.None);
			}
		}

		private Vector2 GetScaleAffectingRootMotion()
		{
			Vector2 parentBoneScale;
			return GetScaleAffectingRootMotion(out parentBoneScale);
		}

		private Vector2 GetScaleAffectingRootMotion(out Vector2 parentBoneScale)
		{
			Skeleton skeleton = animationComponent.Skeleton;
			Vector2 one = Vector2.one;
			one.x *= skeleton.ScaleX;
			one.y *= skeleton.ScaleY;
			parentBoneScale = Vector2.one;
			Bone parent = rootMotionBone;
			while ((parent = parent.Parent) != null)
			{
				parentBoneScale.x *= parent.AppliedPose.ScaleX;
				parentBoneScale.y *= parent.AppliedPose.ScaleY;
			}
			one = Vector2.Scale(one, parentBoneScale);
			return one * AdditionalScale;
		}

		private Vector2 GetSkeletonSpaceMovementDelta(Vector2 boneLocalDelta, out Vector2 parentBoneScale, out Vector2 totalScale)
		{
			Vector2 result = boneLocalDelta;
			totalScale = GetScaleAffectingRootMotion(out parentBoneScale);
			result.Scale(totalScale);
			Vector2 vector = new Vector2(rootMotionTranslateXPerY * result.y, rootMotionTranslateYPerX * result.x);
			result.x *= rootMotionScaleX;
			result.y *= rootMotionScaleY;
			result.x += vector.x;
			result.y += vector.y;
			if (!transformPositionX)
			{
				result.x = 0f;
			}
			if (!transformPositionY)
			{
				result.y = 0f;
			}
			return result;
		}

		private float GetSkeletonSpaceRotationDelta(float boneLocalDelta, Vector2 totalScaleAffectingRootMotion)
		{
			return (float)((totalScaleAffectingRootMotion.x * totalScaleAffectingRootMotion.y > 0f) ? 1 : (-1)) * boneLocalDelta;
		}

		private void SetEffectiveBoneOffsetsTo(Vector2 displacementSkeletonSpace, float rotationSkeletonSpace, Vector2 parentBoneScale)
		{
			ApplyTransformConstraints();
			Skeleton skeleton = animationComponent.Skeleton;
			foreach (Bone topLevelBone in topLevelBones)
			{
				if (topLevelBone == rootMotionBone)
				{
					if (transformPositionX)
					{
						topLevelBone.Pose.X = displacementSkeletonSpace.x / skeleton.ScaleX;
					}
					if (transformPositionY)
					{
						topLevelBone.Pose.Y = displacementSkeletonSpace.y / skeleton.ScaleY;
					}
					if (transformRotation)
					{
						float num = ((skeleton.ScaleX * skeleton.ScaleY > 0f) ? 1 : (-1));
						topLevelBone.Pose.Rotation = num * rotationSkeletonSpace;
					}
					continue;
				}
				bool flag = transformConstraintIndices.Count > 0;
				float num2 = (flag ? rootMotionBone.AppliedPose.X : rootMotionBone.Pose.X);
				float num3 = (flag ? rootMotionBone.AppliedPose.Y : rootMotionBone.Pose.Y);
				float num4 = (initialOffset.x - num2) * parentBoneScale.x;
				float num5 = (initialOffset.y - num3) * parentBoneScale.y;
				if (transformPositionX)
				{
					topLevelBone.Pose.X = displacementSkeletonSpace.x / skeleton.ScaleX + num4;
				}
				if (transformPositionY)
				{
					topLevelBone.Pose.Y = displacementSkeletonSpace.y / skeleton.ScaleY + num5;
				}
				if (transformRotation)
				{
					float num6 = (flag ? rootMotionBone.AppliedPose.Rotation : rootMotionBone.Pose.Rotation);
					float num7 = ((parentBoneScale.x * parentBoneScale.y > 0f) ? 1 : (-1));
					float num8 = (initialOffsetRotation - num6) * num7;
					float num9 = ((skeleton.ScaleX * skeleton.ScaleY > 0f) ? 1 : (-1));
					topLevelBone.Pose.Rotation = rotationSkeletonSpace * num9 + num8;
				}
			}
		}

		private void ClearEffectiveBoneOffsets(Vector2 parentBoneScale)
		{
			SetEffectiveBoneOffsetsTo(Vector2.zero, 0f, parentBoneScale);
		}

		private void ClearRigidbodyTempMovement()
		{
			rigidbodyDisplacement = Vector2.zero;
			tempSkeletonDisplacement = Vector2.zero;
			rigidbodyLocalRotation = Quaternion.identity;
			rigidbody2DRotation = 0f;
			tempSkeletonRotation = 0f;
		}
	}
}
