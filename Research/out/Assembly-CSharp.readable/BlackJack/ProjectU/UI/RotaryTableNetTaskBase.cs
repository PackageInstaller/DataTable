using System;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class RotaryTableNetTaskBase<T> : NetWorkTaskBase where T : RotaryTableNetTaskBase<T>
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
