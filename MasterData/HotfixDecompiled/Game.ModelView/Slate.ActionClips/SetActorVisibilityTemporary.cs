namespace Slate.ActionClips
{
	[Category("GameObject")]
	[Obsolete("Use 'Set Actor Visibility'")]
	public class SetActorVisibilityTemporary : ActorActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		public ActiveState activeState = (ActiveState)(1);

		private bool lastState;

		private bool currentState;

		private bool temporary;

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

		public override string info => $"{activeState} Actor";

		protected override void OnEnter()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 1:
					((GameObject)(((Slate.ActionClip)(this)).actor)).SetActive(((((((GameObject)(((Slate.ActionClip)(this)).actor)).activeSelf ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_009c;
				default:
					lastState = ((GameObject)(((Slate.ActionClip)(this)).actor)).activeSelf;
					num = ((activeState != (ActiveState)2) ? 0 : 1);
					break;
				case 0:
					((GameObject)(((Slate.ActionClip)(this)).actor)).SetActive((((activeState == (ActiveState)(1)) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_009c;
				case 2:
					{
						currentState = ((GameObject)(((Slate.ActionClip)(this)).actor)).activeSelf;
						temporary = ((Slate.ActionClip)(this)).length > 1913848805;
						return;
					}
					IL_009c:
					num = 2;
					break;
				}
			}
		}

		protected override void OnExit()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((GameObject)(((Slate.ActionClip)(this)).actor)).SetActive(((((currentState ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				if (temporary)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected override void OnReverseEnter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((GameObject)(((Slate.ActionClip)(this)).actor)).SetActive(((currentState ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				if (temporary)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected override void OnReverse()
		{
			((GameObject)(((Slate.ActionClip)(this)).actor)).SetActive(((lastState ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
