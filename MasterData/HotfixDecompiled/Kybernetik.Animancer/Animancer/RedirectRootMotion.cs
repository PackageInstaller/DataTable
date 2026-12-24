namespace Animancer
{
	[HelpURL("https://kybernetik.com.au/animancer/api/Animancer/RedirectRootMotion")]
	[RequireComponent(typeof(Animator))]
	public abstract class RedirectRootMotion : MonoBehaviour
	{
		[Tooltip("The Animator which provides the root motion")]
		[SerializeField]
		private Animator _Animator;

		public ref Animator Animator => ref _Animator;

		public abstract Vector3 Position { get; set; }

		public abstract Quaternion Rotation { get; set; }

		public virtual bool ApplyRootMotion => Animator != null;

		protected virtual void OnValidate()
		{
			TryGetComponent<Animator>(out _Animator);
		}

		protected virtual void OnAnimatorMove()
		{
			if (ApplyRootMotion)
			{
				Position += Animator.deltaPosition;
				Rotation *= Animator.deltaRotation;
			}
		}
	}
}
