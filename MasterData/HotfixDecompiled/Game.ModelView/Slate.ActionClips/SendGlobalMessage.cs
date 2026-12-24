namespace Slate.ActionClips
{
	public abstract class SendGlobalMessage<T> : SendGlobalMessage
	{
		public T value;

		public override string info => string.Format("Global Message\n'{0}'({1})", message, (value != null) ? value.ToString() : "null");

		protected override void OnEnter()
		{
			if (Application.isPlaying)
			{
				((Slate.IDirector)(((Slate.ActionClip)(this)).root)).SendGlobalMessage((string)(message), (value));
			}
		}
	}
}
