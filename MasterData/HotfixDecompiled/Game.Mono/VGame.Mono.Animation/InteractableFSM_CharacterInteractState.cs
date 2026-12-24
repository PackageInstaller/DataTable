namespace VGame.Mono.Animation
{
	public class InteractableFSM_CharacterInteractState : CharacterAnimFSMState
	{
		private List<ClipTransition> _clipTransitions;

		private int _interactClipIndex = -1;

		public override bool CanEnterState => ((InteractableFSM_CharacterInteractState)(this)).IsInteractClipValid();

		public InteractableFSM_CharacterInteractState(List<ClipTransition> clipTransitions)
			: base((EAnimFSMStateKey)2)
		{
			_clipTransitions = clipTransitions;
		}

		public void SetInteractClipIndex(int index)
		{
			_interactClipIndex = index;
		}

		public bool IsInteractClipValid()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((_interactClipIndex < _clipTransitions.Count) ? 3 : 4);
					break;
				case 0:
					return (byte)(0) != 0;
				default:
					num = ((_interactClipIndex < 0) ? 0 : 2);
					break;
				case 4:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		protected override ClipTransition GetClipTransitionToPlay()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((InteractableFSM_CharacterInteractState)(this)).IsInteractClipValid())
					{
						return null;
					}
					break;
				case 0:
					return _clipTransitions[_interactClipIndex];
				}
				num = 0;
			}
		}

		public override void OnExitState()
		{
			_interactClipIndex = -1;
			((CharacterAnimFSMState)(this)).OnExitState();
		}
	}
}
