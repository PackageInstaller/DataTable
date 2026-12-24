namespace Spine.Unity
{
	[HelpURL("https://esotericsoftware.com/spine-unity-utility-components#SkeletonUtilityConstraint")]
	[RequireComponent(typeof(SkeletonUtilityBone))]
	[ExecuteAlways]
	public abstract class SkeletonUtilityConstraint : MonoBehaviour
	{
		protected SkeletonUtilityBone bone;

		protected SkeletonUtility hierarchy;

		protected virtual void OnEnable()
		{
			bone = GetComponent<SkeletonUtilityBone>();
			hierarchy = transform.GetComponentInParent<SkeletonUtility>();
			hierarchy.RegisterBone(bone);
			hierarchy.RegisterConstraint(this);
		}

		protected virtual void OnDisable()
		{
			hierarchy.UnregisterConstraint(this);
		}

		public abstract void DoUpdate();
	}
}
