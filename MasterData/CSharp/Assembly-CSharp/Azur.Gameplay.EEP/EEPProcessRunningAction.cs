using System.Collections.Generic;
using Azur.Gameplay.CommonAction;

namespace Azur.Gameplay.EEP;

public class EEPProcessRunningAction : EEPProcessBaseAction
{
	private EEPProcessRunningData m_RunningData;

	private CommonActionExecutor m_Executor;

	private EEPProcessActionConfig m_Config;

	private bool m_IsCompleted;

	private ICommonBlackBoard m_BlackBoard;

	public void SetConfig(EEPProcessActionConfig config, ICommonBlackBoard blackBoard)
	{
		m_Config = config;
		m_BlackBoard = blackBoard;
	}

	protected override bool OnStart()
	{
		m_RunningData = GetData<EEPProcessRunningData>();
		if (m_RunningData == null)
		{
			return false;
		}
		if (m_Config == null || m_Config.actionDataList == null || m_Config.actionDataList.Count == 0)
		{
			m_IsCompleted = true;
			m_RunningData?.OnInitFinished?.Invoke(m_RunningData.processIndex, arg2: true);
			m_RunningData?.OnEndFinished?.Invoke(m_RunningData.processIndex, arg2: true);
			return false;
		}
		m_Executor = new CommonActionExecutor();
		List<ICommonActionData> list = new List<ICommonActionData>();
		foreach (EEPCommonActionDataBase actionData in m_Config.actionDataList)
		{
			list.Add(actionData);
		}
		m_Executor.Init(list, m_BlackBoard);
		m_Executor.Start();
		m_IsCompleted = false;
		m_RunningData?.OnInitFinished?.Invoke(m_RunningData.processIndex, arg2: true);
		return true;
	}

	protected override bool OnUpdate(float deltaTime)
	{
		if (m_IsCompleted)
		{
			return true;
		}
		if (m_Executor == null)
		{
			m_IsCompleted = true;
			return true;
		}
		m_Executor.Update(deltaTime);
		if (!m_Executor.IsRunning())
		{
			m_IsCompleted = true;
			m_RunningData?.OnEndFinished?.Invoke(m_RunningData.processIndex, arg2: true);
			return true;
		}
		return false;
	}

	protected override bool OnStop()
	{
		if (m_Executor != null)
		{
			m_Executor.Stop();
			m_Executor = null;
		}
		m_Config = null;
		m_RunningData = null;
		m_BlackBoard = null;
		m_IsCompleted = false;
		return true;
	}
}
