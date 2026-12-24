namespace Slate.ActionClips
{
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	public abstract class ActorActionClip<T> : ActionClip where T : UnityEngine.Component
	{
		[NonSerialized]
		private T _actorComponent;

		public new T actor
		{
			get
			{
				if ((UnityEngine.Object)(_actorComponent) != (UnityEngine.Object)(null))
				{
					return _actorComponent;
				}
				return _actorComponent = ((UnityEngine.Object)(((Slate.ActionClip)(this)).actor) != (UnityEngine.Object)(null) ? ((Slate.ActionClip)(this)).actor.GetComponentInChildren<T>() : null);
			}
		}

		public override bool isValid => (UnityEngine.Object)(actor) != (UnityEngine.Object)(null);
	}
}
