namespace Animancer
{
	public abstract class AnimancerNodeBase
	{
		protected internal Playable _Playable;

		private float _Speed = 1f;

		public AnimancerGraph Graph { get; internal set; }

		public AnimancerNodeBase Parent { get; protected set; }

		public virtual AnimancerLayer Layer => Parent?.Layer;

		public virtual int ChildCount => 0;

		public virtual bool KeepChildrenConnected => true;

		public Playable Playable => _Playable;

		protected internal virtual float BaseWeight => 1f;

		public float Speed
		{
			get
			{
				return _Speed;
			}
			set
			{
				if (_Speed != value)
				{
					_Speed = value;
					if (_Playable.IsValid())
					{
						_Playable.SetSpeed(value);
					}
				}
			}
		}

		public float EffectiveSpeed
		{
			get
			{
				return Speed * ParentEffectiveSpeed;
			}
			set
			{
				Speed = value / ParentEffectiveSpeed;
			}
		}

		private float ParentEffectiveSpeed
		{
			get
			{
				AnimancerNodeBase parent = Parent;
				if (parent == null)
				{
					return 1f;
				}
				float num = parent.Speed;
				while ((parent = parent.Parent) != null)
				{
					num *= parent.Speed;
				}
				return num;
			}
		}

		public abstract bool ApplyAnimatorIK { get; set; }

		public abstract bool ApplyFootIK { get; set; }

		protected internal virtual AnimancerNode GetChildNode(int index)
		{
			throw new NotSupportedException(this?.ToString() + " can't have children.");
		}

		protected virtual void OnChildIsLoopingChanged(bool value)
		{
		}

		protected internal void OnIsLoopingChangedRecursive(bool value)
		{
			for (AnimancerNodeBase parent = Parent; parent != null; parent = parent.Parent)
			{
				parent.OnChildIsLoopingChanged(value);
			}
		}

		protected internal virtual void OnRemoveChild(AnimancerState state)
		{
			state.SetParentInternal(null);
			throw new NotSupportedException(this?.ToString() + " can't have children.");
		}

		protected internal virtual void ApplyChildActive(AnimancerState child, bool setActive)
		{
			child.ShouldBeActive = setActive;
		}

		[Conditional("UNITY_ASSERTIONS")]
		public static void MarkAsUsed(AnimancerNodeBase node)
		{
		}
	}
}
