namespace Slate.ActionClips
{
	[Attachable(new System.Type[] { typeof(ClickableActionTrack) })]
	public class DialogueClickableAction : ActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1159919853;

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

		public override bool isValid => (byte)(1) != 0;

		protected override void OnRootEnabled()
		{
			Log.Info((string)("DialogueClickable OnRootEnabled"));
			((DialogueClickableAction)(this)).SetDialogueClickable((((byte)(0))) != 0);
		}

		protected override void OnEnter()
		{
			Log.Info((string)("DialogueClickable OnEnter"));
			((Slate.ActionClip)(this)).OnEnter();
			((DialogueClickableAction)(this)).SetDialogueClickable((((byte)(1))) != 0);
		}

		protected override void OnExit()
		{
			Log.Info((string)("DialogueClickable OnExit"));
			((DialogueClickableAction)(this)).SetDialogueClickable((((byte)(0))) != 0);
			((Slate.ActionClip)(this)).OnExit();
		}

		private void SetDialogueClickable(bool value)
		{
			int num = 2;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((default));
					return;
				}
				Log.Info((string)($"DialogueClickable SetDialogueClickable, cur state:{value}"));
				DialogueClickableWrapper.GDialogueClickable = value;
				EventDispatcherComponent eventDispatcherComponent2 = YIUIComponent.EventDispatcher;
				if (eventDispatcherComponent2 == null)
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 0;
				}
				else
				{
					eventDispatcherComponent = eventDispatcherComponent2;
					num = 1;
				}
			}
		}
	}
}
