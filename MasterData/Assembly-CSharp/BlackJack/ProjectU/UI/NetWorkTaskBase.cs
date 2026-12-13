using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class NetWorkTaskBase : NetWorkTransactionTask
{
	public bool m_isDisableInput = true;

	protected ProjectUPlayerContext m_playerContext;

	protected int m_result;

	public int Result
	{
		get
		{
			return m_result;
		}
		protected set
		{
			m_result = value;
		}
	}

	public bool IsReloginSuccess { get; protected set; }

	public NetWorkTaskBase(float _1 = 10f, bool _1 = true, bool _1 = true)
		: base(_1, _1, _1)
	{
		Result = -99;
		IsReloginSuccess = false;
		m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
	}

	public void SetBlockUI(bool _1)
	{
		m_blockedUI = _1;
	}

	public void SetAutoRetry(bool _1)
	{
		m_autoRetry = _1;
	}

	public void SetDisableInput(bool _1)
	{
		m_isDisableInput = _1;
	}

	protected override bool OnStart(object _1, Action<bool> _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext))
		{
			return false;
		}
		m_blockedUI = false;
		if (m_isDisableInput)
		{
			LockUITask.ShowLockUI();
		}
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_isDisableInput)
		{
			LockUITask.HideLockUI();
		}
		if (Result != 0)
		{
			Debug.LogWarning($"{GetType().Name}.OnStop, result:{Result}");
		}
		base.OnStop();
	}

	protected override void OnTimeOut()
	{
		Debug.Log($"{GetType().Name}.OnTimeOut");
		base.OnTimeOut();
	}

	protected override void OnReLoginSuccess()
	{
		Debug.Log($"{GetType().Name}.OnReLoginSuccess");
		IsReloginSuccess = true;
		base.OnReLoginSuccess();
	}
}
public class NetWorkTaskBase<T> : NetWorkTaskBase where T : NetWorkTaskBase<T>
{
	private Action<T> m_actionOnEnd;

	protected virtual bool IsAutoShowErrorCode => true;

	public void Send(Action<T> _1)
	{
		m_actionOnEnd = _1;
		EventOnStop += StopCallback;
		Start();
	}

	private void StopCallback(Task _1)
	{
		if (IsNetworkError)
		{
			Debug.LogErrorFormat("{0} is Network Error", typeof(T).Name);
			return;
		}
		if (Result != 0 && IsAutoShowErrorCode)
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(Result);
		}
		if (m_actionOnEnd != null)
		{
			m_actionOnEnd(this as T);
		}
	}
}
