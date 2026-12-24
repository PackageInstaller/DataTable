namespace Spine.Unity
{
	[AddComponentMenu("Spine/SkeletonUtilityBone")]
	[HelpURL("https://esotericsoftware.com/spine-unity-utility-components#SkeletonUtilityBone")]
	[ExecuteAlways]
	public class SkeletonUtilityBone : MonoBehaviour
	{
		public enum Mode
		{
			Follow,
			Override
		}

		public enum UpdatePhase
		{
			Local,
			World,
			Complete
		}

		public string boneName;

		public Transform parentReference;

		[FormerlySerializedAs("mode")]
		[SerializeField]
		private Mode boneMode;

		public bool position;

		public bool rotation;

		public bool scale;

		public bool zPosition = true;

		[Range(0f, 1f)]
		public float overrideAlpha = 1f;

		public SkeletonUtility hierarchy;

		[NonSerialized]
		public Bone bone;

		[NonSerialized]
		public bool valid;

		private Transform cachedTransform;

		private Transform skeletonTransform;

		public Mode mode
		{
			get
			{
				return boneMode;
			}
			set
			{
				if (boneMode != value)
				{
					boneMode = value;
					if (hierarchy != null)
					{
						hierarchy.OnUtilityBoneChanged();
					}
				}
			}
		}

		private Vector3 TransformLocalPosition => cachedTransform.localPosition;

		private Quaternion TransformLocalRotation => cachedTransform.localRotation;

		private Vector3 TransformLocalScale => cachedTransform.localScale;

		public void Reset()
		{
			bone = null;
			cachedTransform = transform;
			valid = hierarchy != null && hierarchy.IsValid;
			if (valid)
			{
				skeletonTransform = hierarchy.transform;
				hierarchy.OnReset -= HandleOnReset;
				hierarchy.OnReset += HandleOnReset;
				DoUpdate(UpdatePhase.Local);
			}
		}

		private void OnEnable()
		{
			if (hierarchy == null)
			{
				hierarchy = transform.GetComponentInParent<SkeletonUtility>();
			}
			if (!(hierarchy == null))
			{
				hierarchy.RegisterBone(this);
				hierarchy.OnReset += HandleOnReset;
			}
		}

		private void HandleOnReset()
		{
			Reset();
		}

		private void OnDisable()
		{
			if (hierarchy != null)
			{
				hierarchy.OnReset -= HandleOnReset;
				hierarchy.UnregisterBone(this);
			}
		}

		public void DoUpdate(UpdatePhase phase)
		{
			if (!valid)
			{
				Reset();
				return;
			}
			Skeleton skeleton = hierarchy.Skeleton;
			if (bone == null)
			{
				if (string.IsNullOrEmpty(boneName))
				{
					return;
				}
				bone = skeleton.FindBone(boneName);
				if (bone == null)
				{
					UnityEngine.Debug.LogError("Bone not found: " + boneName, this);
					return;
				}
			}
			if (!bone.Active)
			{
				return;
			}
			float positionScale = hierarchy.PositionScale;
			Transform transform = cachedTransform;
			float num = Mathf.Sign(skeleton.ScaleX * skeleton.ScaleY);
			if (mode == Mode.Follow)
			{
				BonePose pose = bone.Pose;
				switch (phase)
				{
				case UpdatePhase.Local:
					if (position)
					{
						transform.localPosition = new Vector3(pose.X * positionScale, pose.Y * positionScale, zPosition ? 0f : transform.localPosition.z);
					}
					if (rotation)
					{
						if (bone.Data.GetSetupPose().Inherit.InheritsRotation())
						{
							transform.localRotation = Quaternion.Euler(0f, 0f, pose.Rotation);
						}
						else
						{
							Vector3 eulerAngles2 = skeletonTransform.rotation.eulerAngles;
							transform.rotation = Quaternion.Euler(eulerAngles2.x, eulerAngles2.y, eulerAngles2.z + bone.AppliedPose.WorldRotationX * num);
						}
					}
					if (scale)
					{
						transform.localScale = new Vector3(pose.ScaleX, pose.ScaleY, 1f);
					}
					break;
				case UpdatePhase.World:
				case UpdatePhase.Complete:
				{
					BonePose appliedPose = bone.AppliedPose;
					appliedPose.ValidateLocalTransform(skeleton);
					if (position)
					{
						transform.localPosition = new Vector3(appliedPose.X * positionScale, appliedPose.Y * positionScale, zPosition ? 0f : transform.localPosition.z);
					}
					if (rotation)
					{
						if (bone.Data.GetSetupPose().Inherit.InheritsRotation())
						{
							transform.localRotation = Quaternion.Euler(0f, 0f, appliedPose.Rotation);
						}
						else
						{
							Vector3 eulerAngles = skeletonTransform.rotation.eulerAngles;
							transform.rotation = Quaternion.Euler(eulerAngles.x, eulerAngles.y, eulerAngles.z + appliedPose.WorldRotationX * num);
						}
					}
					if (scale)
					{
						transform.localScale = new Vector3(appliedPose.ScaleX, appliedPose.ScaleY, 1f);
					}
					break;
				}
				}
			}
			else
			{
				if (mode != Mode.Override || phase != UpdatePhase.Local)
				{
					return;
				}
				BonePose pose2 = bone.Pose;
				if (parentReference == null)
				{
					if (position)
					{
						Vector3 vector = TransformLocalPosition / positionScale;
						pose2.X = Mathf.Lerp(pose2.X, vector.x, overrideAlpha);
						pose2.Y = Mathf.Lerp(pose2.Y, vector.y, overrideAlpha);
					}
					if (rotation)
					{
						float num2 = (pose2.Rotation = Mathf.LerpAngle(pose2.Rotation, TransformLocalRotation.eulerAngles.z, overrideAlpha));
						bone.AppliedPose.Rotation = num2;
					}
					if (scale)
					{
						Vector3 transformLocalScale = TransformLocalScale;
						pose2.ScaleX = Mathf.Lerp(pose2.ScaleX, transformLocalScale.x, overrideAlpha);
						pose2.ScaleY = Mathf.Lerp(pose2.ScaleY, transformLocalScale.y, overrideAlpha);
					}
				}
				else
				{
					if (position)
					{
						Vector3 vector2 = parentReference.InverseTransformPoint(transform.position) / positionScale;
						pose2.X = Mathf.Lerp(pose2.X, vector2.x, overrideAlpha);
						pose2.Y = Mathf.Lerp(pose2.Y, vector2.y, overrideAlpha);
					}
					if (rotation)
					{
						float num4 = (pose2.Rotation = Mathf.LerpAngle(pose2.Rotation, Quaternion.LookRotation(Vector3.forward, parentReference.InverseTransformDirection(transform.up)).eulerAngles.z, overrideAlpha));
						bone.AppliedPose.Rotation = num4;
					}
					if (scale)
					{
						Vector3 transformLocalScale2 = TransformLocalScale;
						pose2.ScaleX = Mathf.Lerp(pose2.ScaleX, transformLocalScale2.x, overrideAlpha);
						pose2.ScaleY = Mathf.Lerp(pose2.ScaleY, transformLocalScale2.y, overrideAlpha);
					}
				}
			}
		}

		public static bool BoneTransformModeIncompatible(Bone bone)
		{
			return !bone.Data.GetSetupPose().Inherit.InheritsScale();
		}

		public void AddBoundingBox(Skeleton skeleton, string skinName, string slotName, string attachmentName)
		{
			SkeletonUtility.AddBoneRigidbody2D(transform.gameObject);
			SkeletonUtility.AddBoundingBoxGameObject(skeleton, skinName, slotName, attachmentName, transform);
		}
	}
}
