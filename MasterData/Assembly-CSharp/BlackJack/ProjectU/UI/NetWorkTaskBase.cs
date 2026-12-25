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

	public NetWorkTaskBase(float p1 = 10f, bool p2 = true, bool p3 = true)
		: base(p1, p2, p3)
	{
		Result = -99;
		IsReloginSuccess = false;
		m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
	}

	public void SetBlockUI(bool p1)
	{
		m_blockedUI = p1;
	}

	public void SetAutoRetry(bool p1)
	{
		m_autoRetry = p1;
	}

	public void SetDisableInput(bool p1)
	{
		m_isDisableInput = p1;
	}

	protected override bool OnStart(object p1, Action<bool> p2)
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
		return base.OnStart(p1, p2);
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

	public void Send(Action<T> p1)
	{
		m_actionOnEnd = p1;
		EventOnStop += StopCallback;
		Start();
	}

	private void StopCallback(Task p1)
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
