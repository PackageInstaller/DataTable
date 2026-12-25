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

	public override int SetStateCheck(int p1, int p2 = -1, bool p3 = false)
	{
		StateCode stateCode = StateCode.Invalid;
		switch ((StateCode)State)
		{
		case StateCode.Disconnected:
			switch ((EventCode)p1)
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
			switch ((EventCode)p1)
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
			if (p1 == 2)
			{
				stateCode = StateCode.Disconnected;
			}
			break;
		case StateCode.SessionLoginStarted:
			switch ((EventCode)p1)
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
			switch ((EventCode)p1)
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
			switch ((EventCode)p1)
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
		if (p2 != -1 && stateCode != (StateCode)p2)
		{
			return -1;
		}
		if (!p3)
		{
			State = (int)stateCode;
		}
		return (int)stateCode;
	}

	public StateCode SetStateCheck(EventCode p1, StateCode p2 = StateCode.Invalid, bool p3 = false)
	{
		return (StateCode)SetStateCheck((int)p1, (int)p2, p3);
	}
}
