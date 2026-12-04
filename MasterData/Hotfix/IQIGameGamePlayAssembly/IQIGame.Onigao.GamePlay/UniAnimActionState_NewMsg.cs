using CfgTable;
using Cysharp.Threading.Tasks;

namespace IQIGame.Onigao.GamePlay;

public class UniAnimActionState_NewMsg : UniAnimActionFsmBaseState
{
	private bool _isPlaying;

	public override EUniAnimActionState stateId => EUniAnimActionState.NewMsg;

	public UniAnimActionState_NewMsg(UniAnim uniAnim)
		: base(uniAnim)
	{
	}

	public override void OnEnter(EUniAnimActionState prevStateId)
	{
		base.OnEnter(prevStateId);
		_isPlaying = false;
	}

	public override bool IsNextStateValid(EUniAnimActionState nextId)
	{
		if (nextId != EUniAnimActionState.Idle)
		{
			return nextId == EUniAnimActionState.Pause;
		}
		return true;
	}

	public override void OnEvent(EUniAnimActionEvent eventId, params object[] args)
	{
		base.OnEvent(eventId, args);
		if (!_isPlaying && eventId == EUniAnimActionEvent.NewMsg && args.Length != 0 && args[0] is int msgType)
		{
			OnEvent(msgType).Forget();
		}
	}

	private async UniTaskVoid OnEvent(int msgType)
	{
		if (msgType > 0)
		{
			UniAnimActionTag tag = msgType switch
			{
				1 => UniAnimActionTag.NewMsg_Friend, 
				2 => UniAnimActionTag.NewMsg_Mall, 
				3 => UniAnimActionTag.NewMsg_Story, 
				4 => UniAnimActionTag.NewMsg_FavorUp, 
				_ => UniAnimActionTag.None, 
			};
			_isPlaying = true;
			try
			{
				await PlayAction(tag);
			}
			finally
			{
				_isPlaying = false;
			}
		}
		ChangeState(EUniAnimActionState.Idle);
	}
}
