namespace Slate.ActionClips
{
	[Category("Events")]
	[Description("Send a Unity Message to all actors of this Cutscene, including the Director Camera, as well as the Cutscene itself.")]
	public class SendGlobalMessage : DirectorActionClip, IEvent
	{
		[Required]
		public string message;

		public override string info => $"Global Message\n'{message}'";

		public override bool isValid => (string.IsNullOrEmpty(message) ? 1 : 0) == 0;

		string IEvent.name => message;

		void IEvent.Invoke()
		{
			((Slate.ActionClip)(this)).OnEnter();
		}

		protected override void OnEnter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!Application.isPlaying)
					{
						return;
					}
					break;
				case 1:
					((Slate.IDirector)(((Slate.ActionClip)(this)).root)).SendGlobalMessage((string)(message), (null));
					return;
				}
				num = 1;
			}
		}
	}
}
