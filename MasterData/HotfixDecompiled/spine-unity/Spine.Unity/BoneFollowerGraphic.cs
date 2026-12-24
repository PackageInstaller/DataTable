namespace Spine.Unity
{
	[ExecuteAlways]
	[RequireComponent(typeof(RectTransform))]
	[DisallowMultipleComponent]
	[AddComponentMenu("Spine/UI/BoneFollowerGraphic")]
	[HelpURL("https://esotericsoftware.com/spine-unity-utility-components#BoneFollowerGraphic")]
	public class BoneFollowerGraphic : MonoBehaviour
	{
		public SkeletonGraphic skeletonGraphic;

		public bool initializeOnAwake = true;

		[SpineBone("", "skeletonGraphic", true, false)]
		public string boneName;

		public bool followBoneRotation = true;

		[Tooltip("Follows the skeleton's flip state by controlling this Transform's local scale.")]
		public bool followSkeletonFlip = true;

		[Tooltip("Follows the target bone's local scale.")]
		public bool followLocalScale;

		[Tooltip("Includes the parent bone's lossy world scale. BoneFollower cannot inherit rotated/skewed scale because of UnityEngine.Transform property limitations.")]
		public bool followParentWorldScale;

		public bool followXYPosition = true;

		public bool followZPosition = true;

		public bool followAttachmentZSpacing;

		[Tooltip("Applies when 'Follow Skeleton Flip' is disabled but 'Follow Bone Rotation' is enabled. When flipping the skeleton by scaling its Transform, this follower's rotation is adjusted instead of its scale to follow the bone orientation. When one of the axes is flipped,  only one axis can be followed, either the X or the Y axis, which is selected here.")]
		public BoneFollower.AxisOrientation maintainedAxisOrientation = BoneFollower.AxisOrientation.XAxis;

		[NonSerialized]
		public Bone bone;

		private Transform skeletonTransform;

		private bool skeletonTransformIsParent;

		[NonSerialized]
		public bool valid;

		public SkeletonGraphic SkeletonGraphic
		{
			get
			{
				return skeletonGraphic;
			}
			set
			{
				skeletonGraphic = value;
				Initialize();
			}
		}

		public bool SetBone(string name)
		{
			bone = skeletonGraphic.Skeleton.FindBone(name);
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

		public virtual void Initialize()
		{
			bone = null;
			valid = skeletonGraphic != null && skeletonGraphic.IsValid;
			if (valid)
			{
				skeletonTransform = skeletonGraphic.transform;
				skeletonTransformIsParent = (object)skeletonTransform == transform.parent;
				if (!string.IsNullOrEmpty(boneName))
				{
					bone = skeletonGraphic.Skeleton.FindBone(boneName);
				}
			}
		}

		public virtual void LateUpdate()
		{
			if (!valid)
			{
				Initialize();
				return;
			}
			Skeleton skeleton = skeletonGraphic.Skeleton;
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
			RectTransform rectTransform = transform as RectTransform;
			if (rectTransform == null)
			{
				return;
			}
			float meshScale = skeletonGraphic.MeshScale;
			Vector2 meshOffset = skeletonGraphic.MeshOffset;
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
				rectTransform.localScale = localScale;
			}
			if (skeletonTransformIsParent)
			{
				float x = (followXYPosition ? (this.bone.AppliedPose.WorldX * meshScale + meshOffset.x) : rectTransform.localPosition.x);
				float y = (followXYPosition ? (this.bone.AppliedPose.WorldY * meshScale + meshOffset.y) : rectTransform.localPosition.y);
				float z;
				if (followZPosition)
				{
					z = (followAttachmentZSpacing ? GetAttachmentZPosition() : 0f);
				}
				else
				{
					z = rectTransform.localPosition.z;
				}
				rectTransform.localPosition = new Vector3(x, y, z);
				if (followBoneRotation)
				{
					rectTransform.localRotation = this.bone.GetQuaternion();
				}
			}
			else
			{
				if (!skeletonTransform)
				{
					return;
				}
				float z2 = ((followZPosition && followAttachmentZSpacing) ? GetAttachmentZPosition() : 0f);
				Vector3 position = skeletonTransform.TransformPoint(new Vector3(this.bone.AppliedPose.WorldX * meshScale + meshOffset.x, this.bone.AppliedPose.WorldY * meshScale + meshOffset.y, z2));
				if (!followZPosition)
				{
					position.z = rectTransform.position.z;
				}
				if (!followXYPosition)
				{
					position.x = rectTransform.position.x;
					position.y = rectTransform.position.y;
				}
				Vector3 lossyScale = skeletonTransform.lossyScale;
				Transform parent2 = rectTransform.parent;
				Vector3 vector = ((parent2 != null) ? parent2.lossyScale : Vector3.one);
				if (followBoneRotation)
				{
					float num6 = this.bone.AppliedPose.WorldRotationX;
					if (lossyScale.x * lossyScale.y < 0f)
					{
						num6 = 0f - num6;
					}
					if (followSkeletonFlip || maintainedAxisOrientation == BoneFollower.AxisOrientation.XAxis)
					{
						if (lossyScale.x * vector.x < 0f)
						{
							num6 += 180f;
						}
					}
					else if (lossyScale.y * vector.y < 0f)
					{
						num6 += 180f;
					}
					if (followParentWorldScale && num2 < 0f)
					{
						num6 += 180f;
					}
					Vector3 eulerAngles = skeletonTransform.rotation.eulerAngles;
					if (followLocalScale && this.bone.AppliedPose.ScaleX < 0f)
					{
						num6 += 180f;
					}
					rectTransform.SetPositionAndRotation(position, Quaternion.Euler(eulerAngles.x, eulerAngles.y, eulerAngles.z + num6));
				}
				else
				{
					rectTransform.position = position;
				}
				num = Mathf.Sign(lossyScale.x * vector.x * lossyScale.y * vector.y);
			}
		}

		private float GetAttachmentZPosition()
		{
			int num = skeletonGraphic.Skeleton.DrawOrder.Pose.FindIndex((Slot slot) => slot.Bone == bone);
			if (num < 0)
			{
				return 0f;
			}
			return skeletonGraphic.MeshSettings.zSpacing * skeletonGraphic.MeshScale * (float)num;
		}
	}
}
