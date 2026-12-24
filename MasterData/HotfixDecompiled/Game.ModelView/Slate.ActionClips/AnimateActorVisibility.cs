namespace Slate.ActionClips
{
	[Category("GameObject")]
	[Description("Set or animate the actor gameobject visibility.")]
	public class AnimateActorVisibility : ActorActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		[AnimatableParameter]
		public bool visible;

		private bool wasVisible;

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
			}
		}

		protected override void OnCreate()
		{
			visible = ((GameObject)(((Slate.ActionClip)(this)).actor)).activeSelf;
		}

		protected override void OnEnter()
		{
			wasVisible = ((GameObject)(((Slate.ActionClip)(this)).actor)).activeSelf;
		}

		protected override void OnUpdate(float time)
		{
			((GameObject)(((Slate.ActionClip)(this)).actor)).SetActive(((visible ? ((byte)1) : ((byte)0))) != 0);
		}

		protected override void OnReverse()
		{
			((GameObject)(((Slate.ActionClip)(this)).actor)).SetActive(((wasVisible ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
