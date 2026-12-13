namespace BlackJack.BJFramework.Runtime.PlayerContext;

public class PlayerContextStateMachine : StateMachine
{
	public enum StateCode
	{
		Invalid = -1,
		None,
		Disconnected,
		AuthLoginStarted,
		RedirectWaitDisconnect,
		SessionLoginStarted,
		GameLoginDone,
		PlayerInitEnd
	}

	public enum EventCode
	{
		OnConnected = 1,
		OnDisconnected,
		OnAuthLoginStart,
		OnAuthLoginAckOk,
		OnAuthLoginAckOkRedirect,
		OnAuthLoginAckFail,
		OnSessionLoginStart,
		OnSessionLoginAckOk,
		OnSessionLoginAckFail,
		OnGameLogicMsgSend,
		OnPlayerInitEnd
	}

	public StateCode StateEnumValue => (StateCode)State;

	public PlayerContextStateMachine()
	{
		State = 0;
	}

	public override int SetStateCheck(int _1, int _1 = -1, bool _1 = false)
	{
		StateCode stateCode = StateCode.Invalid;
		switch ((StateCode)State)
		{
		case StateCode.Disconnected:
			switch ((EventCode)_1)
			{
			case EventCode.OnDisconnected:
				stateCode = (StateCode)State;
				break;
			case EventCode.OnAuthLoginStart:
				stateCode = StateCode.AuthLoginStarted;
				break;
			case EventCode.OnSessionLoginStart:
				stateCode = StateCode.SessionLoginStarted;
				break;
			case EventCode.OnSessionLoginAckOk:
				stateCode = (StateCode)State;
				break;
			}
			break;
		case StateCode.AuthLoginStarted:
			switch ((EventCode)_1)
			{
			case EventCode.OnConnected:
				stateCode = (StateCode)State;
				break;
			case EventCode.OnDisconnected:
				stateCode = StateCode.Disconnected;
				break;
			case EventCode.OnAuthLoginAckOk:
				stateCode = StateCode.GameLoginDone;
				break;
			case EventCode.OnAuthLoginAckOkRedirect:
				stateCode = StateCode.GameLoginDone;
				break;
			case EventCode.OnAuthLoginAckFail:
				stateCode = StateCode.Disconnected;
				break;
			}
			break;
		case StateCode.RedirectWaitDisconnect:
			if (_1 == 2)
			{
				stateCode = StateCode.Disconnected;
			}
			break;
		case StateCode.SessionLoginStarted:
			switch ((EventCode)_1)
			{
			case EventCode.OnConnected:
				stateCode = (StateCode)State;
				break;
			case EventCode.OnDisconnected:
				stateCode = StateCode.Disconnected;
				break;
			case EventCode.OnSessionLoginAckOk:
				stateCode = StateCode.GameLoginDone;
				break;
			case EventCode.OnSessionLoginAckFail:
				stateCode = StateCode.Disconnected;
				break;
			case EventCode.OnSessionLoginStart:
				stateCode = StateCode.SessionLoginStarted;
				break;
			}
			break;
		case StateCode.GameLoginDone:
			switch ((EventCode)_1)
			{
			case EventCode.OnDisconnected:
				stateCode = StateCode.Disconnected;
				break;
			case EventCode.OnPlayerInitEnd:
				stateCode = StateCode.PlayerInitEnd;
				break;
			}
			break;
		case StateCode.PlayerInitEnd:
			switch ((EventCode)_1)
			{
			case EventCode.OnDisconnected:
				stateCode = StateCode.Disconnected;
				break;
			case EventCode.OnGameLogicMsgSend:
				stateCode = (StateCode)State;
				break;
			}
			break;
		}
		if (_1 != -1 && stateCode != (StateCode)_1)
		{
			return -1;
		}
		if (!_1)
		{
			State = (int)stateCode;
		}
		return (int)stateCode;
	}

	public StateCode SetStateCheck(EventCode _1, StateCode _1 = StateCode.Invalid, bool _1 = false)
	{
		return (StateCode)SetStateCheck((int)_1, (int)_1, _1);
	}
}
