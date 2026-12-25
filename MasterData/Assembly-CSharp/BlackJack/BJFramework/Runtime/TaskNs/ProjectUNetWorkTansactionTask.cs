using System;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.BJFramework.Runtime.TaskNs;

public class ProjectUNetWorkTansactionTask : NetWorkTaskBase
{
	private Action m_actionOnTansactionEnd;

	public ProjectUPlayerContext playerContext => PlayerContextBase.GetInstance() as ProjectUPlayerContext;

	protected virtual bool needHandleErrorCode => true;

	public void Start(Action p1)
	{
		m_actionOnTansactionEnd = p1;
		Start();
	}

	protected override void OnTransactionComplete()
	{
		base.OnTransactionComplete();
		if (m_result != 0 && needHandleErrorCode)
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(m_result);
		}
		else if (m_actionOnTansactionEnd != null)
		{
			m_actionOnTansactionEnd();
		}
	}
}
