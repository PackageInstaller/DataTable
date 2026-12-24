namespace Spine.Unity
{
	[HelpURL("https://esotericsoftware.com/spine-unity-utility-components#PointFollower")]
	[AddComponentMenu("Spine/Point Follower")]
	[ExecuteAlways]
	public class PointFollower : MonoBehaviour, IHasSkeletonRenderer, ISpineComponent, IHasSkeletonComponent, IUpgradable
	{
		public SkeletonRenderer skeletonRenderer;

		[SpineSlot("", "skeletonRenderer", false, true, false)]
		public string slotName;

		[SpineAttachment(true, false, false, "slotName", "skeletonRenderer", "", true, true)]
		public string pointAttachmentName;

		public bool followRotation = true;

		public bool followSkeletonFlip = true;

		public bool followSkeletonZPosition;

		private Transform skeletonTransform;

		private bool skeletonTransformIsParent;

		private PointAttachment point;

		private Bone bone;

		private bool valid;

		public ISkeletonRenderer SkeletonRenderer => skeletonRenderer;

		public ISkeletonRenderer Renderer => skeletonRenderer;

		public ISkeletonComponent SkeletonComponent => skeletonRenderer;

		public bool IsValid => valid;

		public void Initialize()
		{
			valid = skeletonRenderer != null && skeletonRenderer.valid;
			if (valid)
			{
				UpdateReferences();
			}
		}

		private void HandleRebuildRenderer(ISkeletonRenderer skeletonRenderer)
		{
			Initialize();
		}

		private void UpdateReferences()
		{
			skeletonTransform = skeletonRenderer.transform;
			skeletonRenderer.OnRebuild -= HandleRebuildRenderer;
			skeletonRenderer.OnRebuild += HandleRebuildRenderer;
			skeletonTransformIsParent = (object)skeletonTransform == transform.parent;
			bone = null;
			point = null;
			if (!string.IsNullOrEmpty(pointAttachmentName))
			{
				Skeleton skeleton = skeletonRenderer.Skeleton;
				Slot slot = skeleton.FindSlot(slotName);
				if (slot != null)
				{
					int index = slot.Data.Index;
					bone = slot.Bone;
					point = skeleton.GetAttachment(index, pointAttachmentName) as PointAttachment;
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

		public void LateUpdate()
		{
			if (point == null)
			{
				if (string.IsNullOrEmpty(pointAttachmentName))
				{
					return;
				}
				UpdateReferences();
				if (point == null)
				{
					return;
				}
			}
			BonePose appliedPose = bone.AppliedPose;
			Vector2 vector = default;
			point.ComputeWorldPosition(appliedPose, out vector.x, out vector.y);
			float num = point.ComputeWorldRotation(appliedPose);
			Transform transform = base.transform;
			if (skeletonTransformIsParent)
			{
				transform.localPosition = new Vector3(vector.x, vector.y, followSkeletonZPosition ? 0f : transform.localPosition.z);
				if (followRotation)
				{
					float f = num * 0.5f * (MathF.PI / 180f);
					transform.localRotation = new Quaternion
					{
						z = Mathf.Sin(f),
						w = Mathf.Cos(f)
					};
				}
			}
			else
			{
				Vector3 position = skeletonTransform.TransformPoint(new Vector3(vector.x, vector.y, 0f));
				if (!followSkeletonZPosition)
				{
					position.z = transform.position.z;
				}
				Transform parent = transform.parent;
				if (parent != null)
				{
					Matrix4x4 localToWorldMatrix = parent.localToWorldMatrix;
					if (localToWorldMatrix.m00 * localToWorldMatrix.m11 - localToWorldMatrix.m01 * localToWorldMatrix.m10 < 0f)
					{
						num = 0f - num;
					}
				}
				if (followRotation)
				{
					Vector3 eulerAngles = skeletonTransform.rotation.eulerAngles;
					transform.SetPositionAndRotation(position, Quaternion.Euler(eulerAngles.x, eulerAngles.y, eulerAngles.z + num));
				}
				else
				{
					transform.position = position;
				}
			}
			if (followSkeletonFlip)
			{
				Vector3 localScale = transform.localScale;
				Skeleton skeleton = skeletonRenderer.Skeleton;
				localScale.y = Mathf.Abs(localScale.y) * Mathf.Sign(skeleton.ScaleX * skeleton.ScaleY);
				transform.localScale = localScale;
			}
		}
	}
}
