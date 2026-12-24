namespace Spine.Unity
{
	[HelpURL("https://esotericsoftware.com/spine-unity-utility-components#BoneFollower")]
	[AddComponentMenu("Spine/BoneFollower")]
	[ExecuteAlways]
	public class BoneFollower : MonoBehaviour, IUpgradable
	{
		public enum AxisOrientation
		{
			XAxis = 1,
			YAxis
		}

		public SkeletonRenderer skeletonRenderer;

		[SpineBone("", "skeletonRenderer", true, false)]
		public string boneName;

		public bool followXYPosition = true;

		public bool followZPosition = true;

		public bool followAttachmentZSpacing;

		public bool followBoneRotation = true;

		[Tooltip("Follows the skeleton's flip state by controlling this Transform's local scale.")]
		public bool followSkeletonFlip = true;

		[Tooltip("Follows the target bone's local scale.")]
		[FormerlySerializedAs("followScale")]
		public bool followLocalScale;

		[Tooltip("Includes the parent bone's lossy world scale. BoneFollower cannot inherit rotated/skewed scale because of UnityEngine.Transform property limitations.")]
		public bool followParentWorldScale;

		[Tooltip("Applies when 'Follow Skeleton Flip' is disabled but 'Follow Bone Rotation' is enabled. When flipping the skeleton by scaling its Transform, this follower's rotation is adjusted instead of its scale to follow the bone orientation. When one of the axes is flipped,  only one axis can be followed, either the X or the Y axis, which is selected here.")]
		public AxisOrientation maintainedAxisOrientation = AxisOrientation.XAxis;

		[FormerlySerializedAs("resetOnAwake")]
		public bool initializeOnAwake = true;

		[NonSerialized]
		public bool valid;

		[NonSerialized]
		public Bone bone;

		private Transform skeletonTransform;

		private bool skeletonTransformIsParent;

		public SkeletonRenderer SkeletonRenderer
		{
			get
			{
				return skeletonRenderer;
			}
			set
			{
				skeletonRenderer = value;
				Initialize();
			}
		}

		public bool SetBone(string name)
		{
			bone = skeletonRenderer.skeleton.FindBone(name);
			if (bone == null)
			{
				UnityEngine.Debug.LogError("Bone not found: " + name, this);
				return false;
			}
			boneName = name;
			return true;
		}

		public void Awake()
		{
			if (initializeOnAwake)
			{
				Initialize();
			}
		}

		public void HandleRebuildRenderer(ISkeletonRenderer skeletonRenderer)
		{
			Initialize();
		}

		public virtual void Initialize()
		{
			bone = null;
			valid = skeletonRenderer != null && skeletonRenderer.valid;
			if (valid)
			{
				skeletonTransform = skeletonRenderer.transform;
				skeletonRenderer.OnRebuild -= HandleRebuildRenderer;
				skeletonRenderer.OnRebuild += HandleRebuildRenderer;
				skeletonTransformIsParent = (object)skeletonTransform == transform.parent;
				if (!string.IsNullOrEmpty(boneName))
				{
					bone = skeletonRenderer.skeleton.FindBone(boneName);
				}
			}
		}

		private void OnDestroy()
		{
			if (skeletonRenderer != null)
			{
				skeletonRenderer.OnRebuild -= HandleRebuildRenderer;
			}
		}

		public virtual void LateUpdate()
		{
			if (!valid)
			{
				Initialize();
				return;
			}
			Skeleton skeleton = skeletonRenderer.skeleton;
			if (this.bone == null)
			{
				if (string.IsNullOrEmpty(boneName))
				{
					return;
				}
				this.bone = skeleton.FindBone(boneName);
				if (!SetBone(boneName))
				{
					return;
				}
			}
			Transform transform = base.transform;
			float num = 1f;
			float num2 = 1f;
			float num3 = 1f;
			Bone parent = this.bone.Parent;
			if (followParentWorldScale || followLocalScale || followSkeletonFlip)
			{
				Vector3 localScale = new Vector3(1f, 1f, 1f);
				if (followParentWorldScale && parent != null)
				{
					float num4 = 1f;
					float num5 = 1f;
					for (Bone bone = parent; bone != null; bone = bone.Parent)
					{
						num4 *= bone.AppliedPose.ScaleX;
						num5 *= bone.AppliedPose.ScaleY;
					}
					num2 = Mathf.Sign(num4);
					num3 = Mathf.Sign(num5);
					localScale = new Vector3(parent.AppliedPose.WorldScaleX * num2, parent.AppliedPose.WorldScaleY * num3, 1f);
				}
				if (followLocalScale)
				{
					localScale.Scale(new Vector3(this.bone.AppliedPose.ScaleX, this.bone.AppliedPose.ScaleY, 1f));
				}
				if (followSkeletonFlip)
				{
					localScale.y *= Mathf.Sign(skeleton.ScaleX * skeleton.ScaleY) * num;
				}
				transform.localScale = localScale;
			}
			if (skeletonTransformIsParent)
			{
				float x = (followXYPosition ? this.bone.AppliedPose.WorldX : transform.localPosition.x);
				float y = (followXYPosition ? this.bone.AppliedPose.WorldY : transform.localPosition.y);
				float z;
				if (followZPosition)
				{
					z = (followAttachmentZSpacing ? GetAttachmentZPosition() : 0f);
				}
				else
				{
					z = transform.localPosition.z;
				}
				transform.localPosition = new Vector3(x, y, z);
				if (followBoneRotation)
				{
					float num6 = Mathf.Atan2(this.bone.AppliedPose.C, this.bone.AppliedPose.A) * 0.5f;
					if (followLocalScale && this.bone.AppliedPose.ScaleX < 0f)
					{
						num6 += MathF.PI / 2f;
					}
					if (followParentWorldScale && num2 < 0f)
					{
						num6 += MathF.PI / 2f;
					}
					transform.localRotation = new Quaternion
					{
						z = Mathf.Sin(num6),
						w = Mathf.Cos(num6)
					};
				}
			}
			else
			{
				if (!skeletonTransform)
				{
					return;
				}
				float z2 = ((followZPosition && followAttachmentZSpacing) ? GetAttachmentZPosition() : 0f);
				Vector3 position = skeletonTransform.TransformPoint(new Vector3(this.bone.AppliedPose.WorldX, this.bone.AppliedPose.WorldY, z2));
				if (!followZPosition)
				{
					position.z = transform.position.z;
				}
				if (!followXYPosition)
				{
					position.x = transform.position.x;
					position.y = transform.position.y;
				}
				Vector3 lossyScale = skeletonTransform.lossyScale;
				Transform parent2 = transform.parent;
				Vector3 vector = ((parent2 != null) ? parent2.lossyScale : Vector3.one);
				if (followBoneRotation)
				{
					float num7 = this.bone.AppliedPose.WorldRotationX;
					if (lossyScale.x * lossyScale.y < 0f)
					{
						num7 = 0f - num7;
					}
					if (followSkeletonFlip || maintainedAxisOrientation == AxisOrientation.XAxis)
					{
						if (lossyScale.x * vector.x < 0f)
						{
							num7 += 180f;
						}
					}
					else if (lossyScale.y * vector.y < 0f)
					{
						num7 += 180f;
					}
					if (followParentWorldScale && num2 < 0f)
					{
						num7 += 180f;
					}
					Vector3 eulerAngles = skeletonTransform.rotation.eulerAngles;
					if (followLocalScale && this.bone.AppliedPose.ScaleX < 0f)
					{
						num7 += 180f;
					}
					transform.SetPositionAndRotation(position, Quaternion.Euler(eulerAngles.x, eulerAngles.y, eulerAngles.z + num7));
				}
				else
				{
					transform.position = position;
				}
				num = Mathf.Sign(lossyScale.x * vector.x * lossyScale.y * vector.y);
			}
		}

		private float GetAttachmentZPosition()
		{
			int num = skeletonRenderer.Skeleton.DrawOrder.Pose.FindIndex((Slot slot) => slot.Bone == bone);
			if (num < 0)
			{
				return 0f;
			}
			return skeletonRenderer.zSpacing * (float)num;
		}
	}
}
