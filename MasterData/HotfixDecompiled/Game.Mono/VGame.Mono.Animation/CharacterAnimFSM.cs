namespace VGame.Mono.Animation
{
	public class CharacterAnimFSM : StateMachine<EAnimFSMStateKey, CharacterAnimFSMState>
	{
		public bool TryPlayInteract()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((StateMachine<EAnimFSMStateKey, CharacterAnimFSMState>)(this)).CurrentKey == (EAnimFSMStateKey)2) ? 3 : 0);
					break;
				default:
					num = ((((StateMachine<EAnimFSMStateKey, CharacterAnimFSMState>)(this)).CurrentKey != EAnimFSMStateKey.E_None) ? 4 : 2);
					break;
				case 3:
					Log.LogInfo((string)("TryPlayInteract succ=0, already in interact state"));
					return (byte)(0) != 0;
				case 2:
					Log.LogInfo((string)("TryPlayInteract succ=0, fsm is stop"));
					return (byte)(0) != 0;
				case 0:
				{
					CharacterAnimFSMState characterAnimFSMState = ((StateMachine<EAnimFSMStateKey, CharacterAnimFSMState>)(this)).TrySetState((EAnimFSMStateKey)(2));
					Log.LogInfo((string)("TryPlayInteract succ={0}"), (((characterAnimFSMState != null) ? ((byte)1) : ((byte)0))) != 0);
					return characterAnimFSMState != null;
				}
				}
			}
		}
	}
}
