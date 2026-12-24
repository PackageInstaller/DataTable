namespace Animancer
{
	[HelpURL("https://kybernetik.com.au/animancer/api/Animancer/RedirectRootMotion_1")]
	public abstract class RedirectRootMotion<T> : RedirectRootMotion where T : UnityEngine.Object
	{
		[SerializeField]
		[Tooltip("The object which the root motion will be applied to")]
		private T _Target;

		public ref T Target => ref _Target;

		public override bool ApplyRootMotion
		{
			get
			{
				if (Target != null)
				{
					return base.ApplyRootMotion;
				}
				return false;
			}
		}

		protected override void OnValidate()
		{
			base.OnValidate();
			if (_Target == null)
			{
				Transform parent = transform.parent;
				if (parent != null)
				{
					_Target = parent.GetComponentInParent<T>();
				}
				if (_Target == null)
				{
					TryGetComponent<T>(out _Target);
				}
			}
		}
	}
}
