using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class NetLockModule : Singleton<NetLockModule>
{
	public const float NetLockDelayShow = 1f;

	public const float NetLockTimeout = 35f;

	private int _sendingMsgId;

	private NetLockModule()
	{
	}

	public void ClearLock()
	{
		_sendingMsgId = 0;
		RefreshLockingUI();
	}

	public void ClearAll()
	{
		ClearLock();
	}

	public void SetLockState(int msgId, int type)
	{
		switch ((NetLockType)type)
		{
		case NetLockType.Lock:
			_sendingMsgId = msgId;
			break;
		case NetLockType.Rlease:
			if (_sendingMsgId == msgId)
			{
				_sendingMsgId = 0;
			}
			break;
		}
		RefreshLockingUI();
	}

	private void RefreshLockingUI()
	{
		if (IsConnecting())
		{
			if (!ManagerCenter.UI.IsWindowShowing<UINetLock>())
			{
				ManagerCenter.UI.ShowWindowSync<UINetLock>();
			}
		}
		else
		{
			ManagerCenter.UI.CloseWindow<UINetLock>();
		}
	}

	public bool IsConnecting()
	{
		return _sendingMsgId != 0;
	}
}
