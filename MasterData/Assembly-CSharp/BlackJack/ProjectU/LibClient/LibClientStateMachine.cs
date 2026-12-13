namespace BlackJack.ProjectU.LibClient;

public class LibClientStateMachine : StateMachine
{
	public const int STATE_IDLE = 0;

	public const int STATE_AUTHLOGIN_CONNECTING = 1;

	public const int STATE_AUTHLOGIN_CONNECTED = 2;

	public const int STATE_AUTHLOGIN_OK_NEED_REDIRECT = 3;

	public const int STATE_SESSIONLOGIN_CONNECTING = 4;

	public const int STATE_SESSIONLOGIN_CONNECTED = 5;

	public const int STATE_LOGIN_OK = 6;

	public const int STATE_DISCONNECTING = 99;

	public const int STATE_DISCONNECTED = 100;

	public const int EVENT_AUTHLOGIN_CONNECT = 1;

	public const int EVENT_ONCONNECTED = 2;

	public const int EVENT_DISCONNECT = 3;

	public const int EVENT_ONDISCONNECTED = 4;

	public const int EVENT_AUTHLOGIN_OK = 5;

	public const int EVENT_AUTHLOGIN_OK_REDRIECT = 6;

	public const int EVENT_AUTHLOGIN_FAIL = 7;

	public const int EVENT_SESSIONLOGIN_CONNECT = 8;

	public const int EVENT_SESSIONLOGIN_OK = 9;

	public const int EVENT_SESSIONLOGIN_FAIL = 10;

	public LibClientStateMachine()
	{
		State = 0;
	}

	public override int SetStateCheck(int _1, int _1 = -1, bool _1 = false)
	{
		int num = -1;
		switch (State)
		{
		case 0:
			switch (_1)
			{
			case 1:
				num = 1;
				break;
			case 8:
				num = 4;
				break;
			default:
				return -1;
			}
			break;
		case 99:
			if (_1 == 4)
			{
				num = 100;
				break;
			}
			return -1;
		case 100:
			switch (_1)
			{
			case 1:
				num = 1;
				break;
			case 8:
				num = 4;
				break;
			default:
				return -1;
			}
			break;
		case 1:
			switch (_1)
			{
			case 4:
				num = 100;
				break;
			case 2:
				num = 2;
				break;
			default:
				return -1;
			}
			break;
		case 2:
			switch (_1)
			{
			case 4:
				num = 100;
				break;
			case 3:
				num = 99;
				break;
			case 5:
				num = 6;
				break;
			case 6:
				num = 3;
				break;
			case 7:
				num = State;
				break;
			default:
				return -1;
			}
			break;
		case 3:
			switch (_1)
			{
			case 4:
				num = 100;
				break;
			case 3:
				num = 99;
				break;
			case 8:
				num = 4;
				break;
			default:
				return -1;
			}
			break;
		case 4:
			switch (_1)
			{
			case 4:
				num = 100;
				break;
			case 2:
				num = 5;
				break;
			default:
				return -1;
			}
			break;
		case 5:
			switch (_1)
			{
			case 4:
				num = 100;
				break;
			case 3:
				num = 99;
				break;
			case 9:
				num = 6;
				break;
			case 10:
				num = State;
				break;
			}
			break;
		case 6:
			switch (_1)
			{
			case 3:
				num = 99;
				break;
			case 4:
				num = 100;
				break;
			default:
				return -1;
			}
			break;
		default:
			return -1;
		}
		if (_1 != -1 && num != _1)
		{
			return -1;
		}
		if (!_1)
		{
			State = num;
		}
		return num;
	}
}
